using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Jianxia2.Client.Business;
using RowFixture;
namespace Jianxia2.Client.UI
{
    // These classes are explicitly managed collaborators, not the production
    // SourcePrefabView constructor, Image/GetImage, native widgets or decoder.
    public sealed class SourcePrefabImage:Control {public Texture2D? Texture {get;set;}}
    public static class SourceIcons {public static Texture2D Get(string key)=>new();}
    public sealed class MobileCombatHudHint:Control
    {
        public Func<bool>? PresentationBlocked {get;init;}
        public bool ShowWhenDisabled {get;init;}
        public string Raw {get;private set;}="";
        public int PresentCalls {get;private set;}
        public int RetireCalls {get;private set;}
        public void Present(string raw,bool retire)
        {
            Raw=raw;PresentCalls++;if(retire||raw.Length==0)RetireCalls++;
            Trace.Add(this,raw.Length==0?"hint-clear":retire?"hint-refresh-retire":"hint-present");
        }
        public bool WouldPresentInDouble()=>Raw.Length>0&&IsVisibleInTree()&&PresentationBlocked?.Invoke()!=true&&
            (GetParent() is not Button b||!b.Disabled||ShowWhenDisabled);
    }
    public sealed class SourceScrollRegion:Control
    {
        public Control? Content {get;set;}
        public float Offset {get;private set;}
        public float Maximum {get;private set;}
        public int RefreshCalls {get;private set;}
        public event Action? Changed;
        public void SetOffset(float value){Offset=Math.Clamp(value,0,Maximum);Changed?.Invoke();}
        public void RefreshBounds()
        {
            RefreshCalls++;
            if(Content is not null)
            {
                var active=Content.GetChildren().OfType<Control>().Where(c=>c.Visible&&c.HasMeta("mobile_combat_skill_id")).ToArray();
                Maximum=active.Length==0?0:Math.Max(0,active.Max(c=>c.Position.Y+80)-Size.Y);
            }
            SetOffset(Offset);
        }
    }
    public sealed class SourcePrefabView:Control
    {
        public readonly Control Page,Grid,Template,Choice,List;
        public readonly List<Control> AttachedCloneRoots=new();
        public int CloneCalls {get;private set;}
        public int GraphicRegistrationCalls {get;private set;}
        public int HitRegistrationCalls {get;private set;}
        public int FailCloneOrdinal {get;set;}=-1;
        public bool PartialCloneFailure {get;set;}
        public Exception CloneFailure {get;set;}=new InvalidOperationException("injected_clone");
        public SourcePrefabView()
        {
            Page=Named(this,"$jiBenPage?");List=Named(Page,"ItemsView");Grid=Named(List,"$skillGrid?");
            Template=Row(Grid);Template.Visible=false;
            var status=Named(Page,"status");status.Position=new(0,0);
            var info=Named(status,"$info");info.AddChild(new Label{Name="Label",Size=new(180,20)});
            Choice=Named(Page,"$SpellChoseForm?");Choice.Visible=false;
            Named(Choice,"$CloseBtn").AddChild(new Button());
            Named(Choice,"$canUseSkillGrid?");
            var destinations=Named(Choice,"$equipSkillGrid?");
            for(int i=0;i<10;i++)
            {
                var cell=Named(destinations,"BaseSkill"+i);cell.AddChild(new Button());
                Named(cell,"$Icon").AddChild(new SourcePrefabImage());
                Named(cell,"$level").AddChild(new Label());
            }
            var tips=Named(Page,"$Tips");tips.Visible=false;
            var table=Named(tips,"$infoTable");
            foreach(string name in new[]{"$SpellName","$SpellDesc","$SpellUseLevel","$SpellDetail","$UpdataNeed"})
                Named(table,name).AddChild(new Label{Size=new(180,20)});
            Named(tips,"$SpellSkillTable");Named(tips,"$NextDetail");Named(Page,"$icon");
            Named(this,"$closeBtn").AddChild(new Button());
        }
        public static Control Named(Node parent,string name)
        {var c=new Control{Name=name};c.SetMeta("unity_name",name);parent.AddChild(c);return c;}
        private static Control Row(Control grid)
        {
            var row=Named(grid,"$skill");row.AddChild(new Button());
            Named(row,"$skillIcon").AddChild(new SourcePrefabImage());
            Named(row,"$skillName").AddChild(new Label());
            Named(row,"$skillInfo").AddChild(new Label());return row;
        }
        public Control CloneSubtree(Control template,Control? parent=null)
        {
            CloneCalls++;
            if(CloneCalls==FailCloneOrdinal&&!PartialCloneFailure)throw CloneFailure;
            var row=Row(parent??Grid);AttachedCloneRoots.Add(row);GraphicRegistrationCalls++;HitRegistrationCalls++;
            if(CloneCalls==FailCloneOrdinal)throw CloneFailure;
            return row;
        }
        public static IEnumerable<Control> Descendants(Control root)
        {foreach(var c in root.GetChildren().OfType<Control>()){yield return c;foreach(var d in Descendants(c))yield return d;}}
        public static Control? ChildNamed(Control root,string name)=>Descendants(root).FirstOrDefault(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==name);
        public static T? ChildComponent<T>(Control root,string name) where T:Control=>ChildNamed(root,name)?.GetChildren().OfType<T>().FirstOrDefault();
        public Control? Object(string name)=>ChildNamed(this,name);
        public IReadOnlyList<Control> Objects(string name)=>Descendants(this).Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==name).ToArray();
        public IEnumerable<(string Name,Button Button)> Buttons()=>Descendants(this).SelectMany(c=>c.GetChildren().OfType<Button>().Select(b=>(c.Name,b)));
        public void SetVisible(string name,bool value){foreach(var c in Objects(name))c.Visible=value;}
        public void SetLegacyLayerOffset(int value){}
        public Control? GridTemplate(Control grid)=>Template;
        public Vector2 GridCell(Control grid)=>new(100,100);
        public static Rect2 BoundsIn(Control item,Control ancestor)=>new(item.Position,item.Size);
        public RichTextLabel? SetRichTextWithin(Control root,string name,string text)
        {
            var owner=ChildNamed(root,name);if(owner is null)return null;
            var rich=owner.GetChildren().OfType<RichTextLabel>().FirstOrDefault();
            if(rich is null){rich=new RichTextLabel{Size=new(180,20)};owner.AddChild(rich);}
            rich.Text=text;return rich;
        }
        public SourceScrollRegion? MakePanelScroll(Control list,string name)
        {
            var scroll=new SourceScrollRegion{Name=name,Position=new(0,100),Size=new(180,100),Content=Grid};
            list.AddChild(scroll);Grid.Reparent(scroll,false);scroll.RefreshBounds();return scroll;
        }
        public SourceScrollRegion MakeScroll(Control parent,Rect2 rect,Control content,string name)
        {
            var scroll=new SourceScrollRegion{Name=name,Position=rect.Position,Size=rect.Size};
            parent.AddChild(scroll);content.Reparent(scroll,false);return scroll;
        }
        private static readonly JsonDocument Shape=JsonDocument.Parse("{\"components\":[{\"kind\":\"text\",\"rect\":[0,0,180,20],\"fontSize\":16}]}");
        public JsonElement SerializedNode(Control owner)=>Shape.RootElement;
    }
    public partial class GameUi:Control
    {
        internal string Page="adventure";
        internal bool ModalOpen;
        private string _section="";
        private SourcePrefabView? _sourcePanel;
        private object? _mobileCombatHudOwner;
        private readonly MobileCombatShortcutBook _mobileCombatShortcuts=new();
        private SourcePrefabView? _mobileCombatHud=null;
        private readonly Dictionary<int,Control> _mobileCombatSlots=new();
        internal readonly Viewport TestViewport=new();
        internal SourcePrefabView? LastPanel;
        internal Action<SourcePrefabView>? ConfigurePanel=null;
        internal Exception? CloseFailure=null;
        internal string ResourceSuffix=" resource-A";
        internal int CloseCalls,FitCalls;
        internal GameUi(){TestViewport.AddChild(this);}
        private string MobileCombatSkillsStatusText=>"fixture status";
        private string MobileCombatResourceSummary(int id)=>ResourceSuffix;
        private string MobileCombatResourceDetail(int id)=>ResourceSuffix;
        private void FitMobileCombatHud()=>FitCalls++;
        private static void FitCombatTestChoice(Control choice){}
        private static void BindMobileCombatSkillSlider(SourcePrefabView panel,Control basic,Control list,SourceScrollRegion scroll){}
        private static IEnumerable<Control> Tree(Control root)=>new[]{root}.Concat(SourcePrefabView.Descendants(root));
        private static Button? FirstButton(Control root)=>Tree(root).OfType<Button>().FirstOrDefault();
        private static void VisibleIn(Control root,string name,bool value)
        {foreach(var c in Tree(root).Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==name))c.Visible=value;}
        private static void TextIn(Control root,string name,string text)
        {if(SourcePrefabView.ChildComponent<Label>(root,name) is {} label)label.Text=text;}
        private static void SpriteIn(Control root,string name,Texture2D? texture)
        {if(SourcePrefabView.ChildComponent<SourcePrefabImage>(root,name) is {} image)image.Texture=texture;}
        private SourcePrefabView OpenRetainedPanel(string form,string section,bool exclusiveTextureLifetime=false)
        {
            CloseModal();_section=section;ModalOpen=true;
            var panel=new SourcePrefabView();LastPanel=panel;_sourcePanel=panel;AddChild(panel);
            ConfigurePanel?.Invoke(panel);return panel;
        }
        public void CloseModal()
        {
            CloseCalls++;if(CloseFailure is {} failure)throw failure;
            var old=_sourcePanel;_sourcePanel=null;_section="";ModalOpen=false;
            // This collaborator only emits tree exit/removal. It MUST NOT
            // clear production pool/click/tooltip fields on behalf of methods.
            if(old is not null){old.GetParent()?.RemoveChild(old);old.QueueFree();}
        }
    }
}
