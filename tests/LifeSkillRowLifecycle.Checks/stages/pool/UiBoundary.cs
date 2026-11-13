using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Jianxia2.Client.UI
{
    // Managed collaborator only. Never loads the actual JSON or constructs a
    // production SourcePrefabView. Registration counters are not native leaks.
    public sealed class SourcePrefabView:Control
    {
        public int CloneCalls {get;private set;}
        public bool CloneRootButton {get;set;}
        public Exception? CloneFailure {get;set;}
        public bool CloneFailureAfterAttach {get;set;}
        public Action? BeforeCloneFailure {get;set;}
        public static Exception? TextFailure {get;set;}
        public readonly List<Button> RegisteredButtons=new();
        private readonly Dictionary<string,Control> objects=new(StringComparer.Ordinal);
        public readonly Control Template;
        public SourcePrefabView()
        {
            Add("$fuSkillGrid?");Template=new Control{Name="template"};objects["$fuSkillGrid?"].AddChild(Template);
            var details=Add("$ShengHuoFuskillPage?");Named(details,"$titleName",new Label());
            Add("$SkiiShengcanPage?");Add("$SkiiCaijiPage?");
            Add("$shengHuoBtn").AddChild(new Button{Name="life-tab"});
            Add("$jiBenBtn").AddChild(new Button{Name="basic-tab"});
            Add("$lastBtn").AddChild(new Button{Name="previous"});
            Add("$nextBtn").AddChild(new Button{Name="next"});
        }
        private Control Add(string name){var c=new Control{Name=name};c.SetMeta("unity_name",name);AddChild(c);objects.Add(name,c);return c;}
        private static Control Named(Control parent,string name,Control leaf)
        {var c=new Control{Name=name};c.SetMeta("unity_name",name);parent.AddChild(c);c.AddChild(leaf);return c;}
        public Control? Object(string name)=>objects.GetValueOrDefault(name);
        public T? Component<T>(string name)where T:Control=>Object(name)?.GetChildren().OfType<T>().FirstOrDefault();
        public Control? GridTemplate(Control grid)=>ReferenceEquals(grid,Object("$fuSkillGrid?"))?Template:null;
        public Vector2 GridCell(Control grid)=>new(100,60);
        public Control CloneSubtree(Control template,Control? parent=null)
        {
            if(!ReferenceEquals(template,Template))throw new InvalidOperationException("wrong_template");
            CloneCalls++;
            if(CloneFailure is {} early&&!CloneFailureAfterAttach){BeforeCloneFailure?.Invoke();throw early;}
            Control row=CloneRootButton?new Button{Name="row"}:new Control{Name="row"};(parent??(Control)template.GetParent()).AddChild(row);
            var button=row as Button??new Button{Name="row-button"};if(!ReferenceEquals(row,button))row.AddChild(button);RegisteredButtons.Add(button);
            if(CloneFailure is {} late){BeforeCloneFailure?.Invoke();throw late;}
            foreach(string name in new[]{"$skillName","$skillLevel","$skillValue"})Named(row,name,new Label());
            Named(row,"$ShulianSlider",new Control());Named(row,"$skillIcon",new Control());return row;
        }
        public int LegacyLayerOffset {get;private set;}
        public void SetLegacyLayerOffset(int offset)=>LegacyLayerOffset=offset;
        public IEnumerable<(string,Button)> Buttons()=>Descendants(this).OfType<Button>().Select(b=>(b.Name,b));
        public IEnumerable<Control> Objects(string name)=>Object(name)is{} c?new[]{c}:Array.Empty<Control>();
        public void SetText(string name,string value){if(Component<Label>(name)is{} label)label.Text=value;}
        public void SetVisible(string name,bool value){if(Object(name)is{} c)c.Visible=value;}
        public Button? Bind(string name,Action action,string? qaName=null)
        {var b=Component<Button>(name);if(b is not null){b.Pressed+=action;if(qaName is not null)b.Name=qaName;}return b;}
        public static IEnumerable<Control> Descendants(Control root)=>root.GetChildren().OfType<Control>().SelectMany(c=>new[]{c}.Concat(Descendants(c)));
        public static Control? ChildNamed(Control root,string name)=>Descendants(root).FirstOrDefault(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==name);
        public static T? ChildComponent<T>(Control root,string name)where T:Control=>ChildNamed(root,name)?.GetChildren().OfType<T>().FirstOrDefault();
        public static void SetSourceText(Label label,string value)
        {if(TextFailure is {} failure)throw failure;RowFixture.Trace.Add(label,"text:"+value);label.Text=value;}
    }
    // No icon bytes, decoder, GetImage, loader or production source cache.
    internal static class SourceIcons {internal static Texture2D Get(string key)=>new();}
    public partial class GameUi:Control
    {
        private SourcePrefabView? _craftingPanel;
        private SourcePrefabView? _sourcePanel {get;set;}
        private Control? _craftingFamily;
        private string _section="";
        public string Page="adventure";
        public bool ModalOpen;
        public int RecipeOpenCalls {get;private set;}
        public bool OrdinaryCraftingOpen=>_section=="ordinary-crafting"&&ModalOpen;
        // The complete production OpenOrdinaryCrafting method is compiled
        // separately. These are its explicit, non-native collaborators.
        private int _craftingCount;
        private Control? _craftingRecipe;
        public int OrdinaryCraftingCount=>_craftingCount;
        internal Control? RecipeBoundary=>_craftingRecipe;
        public long OrdinaryCraftingViewEpoch {get;private set;}
        public bool WantedEnvelopeProbeOnly {get;set;}
        public event Action? OrdinarySkillsOpenRequested;
        public int QueueControlBindingCalls {get;private set;}
        private SourcePrefabView OpenRetainedPanel(string name,string section)
        {
            if(name!="LegacySkillForm"||section!="ordinary-crafting")throw new InvalidOperationException("wrong_panel_request");
            RecipeOpenCalls++;CloseModal();_section=section;ModalOpen=true;
            var p=new SourcePrefabView();AddChild(p);_sourcePanel=p;return p;
        }
        private void BindOrdinaryCraftingQueueControls(SourcePrefabView panel)
        {if(!ReferenceEquals(_craftingPanel,panel))throw new InvalidOperationException("wrong_queue_panel");QueueControlBindingCalls++;}
        private static void SpriteIn(Control root,string name,Texture2D? texture){}
        public Exception? CloseFailure {get;set;}
        public void CloseModal()
        {
            if(CloseFailure is {} failure)throw failure;
            _section="";ModalOpen=false;_sourcePanel=null;
            foreach(var child in GetChildren().ToArray()){RemoveChild(child);child.QueueFree();}
            // Do not clear journal selections, rows or revision here.
        }
        private static void TextIn(Control root,string name,string value)
        {if(SourcePrefabView.ChildComponent<Label>(root,name)is{} label)SourcePrefabView.SetSourceText(label,value);}
        private static void VisibleIn(Control root,string name,bool value)
        {foreach(var c in new[]{root}.Concat(SourcePrefabView.Descendants(root)).Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==name))c.Visible=value;}
        private static IEnumerable<Control> Tree(Control root)=>new[]{root}.Concat(SourcePrefabView.Descendants(root));
        private static Button? FirstButton(Control root){var button=root.GetChildren().OfType<Button>().FirstOrDefault()??Tree(root).OfType<Button>().FirstOrDefault();if(button!=null)button.MouseFilter=MouseFilterEnum.Stop;return button;}
    }
}
