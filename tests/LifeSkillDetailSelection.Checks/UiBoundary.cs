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
        public readonly List<Button> RegisteredButtons=new();
        private readonly Dictionary<string,Control> objects=new(StringComparer.Ordinal);
        public readonly Control Template;
        public SourcePrefabView()
        {
            Add("$fuSkillGrid?");Template=new Control{Name="template"};objects["$fuSkillGrid?"].AddChild(Template);
            var details=Add("$ShengHuoFuskillPage?");Named(details,"$titleName",new Label());
            Add("$SkiiShengcanPage?");Add("$SkiiCaijiPage?");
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
            CloneCalls++;var row=new Control{Name="row"};(parent??(Control)template.GetParent()).AddChild(row);
            var button=new Button{Name="row-button"};row.AddChild(button);RegisteredButtons.Add(button);
            foreach(string name in new[]{"$skillName","$skillLevel","$skillValue"})Named(row,name,new Label());
            Named(row,"$ShulianSlider",new Control());Named(row,"$skillIcon",new Control());return row;
        }
        public void SetVisible(string name,bool value){if(Object(name)is{} c)c.Visible=value;}
        public Button? Bind(string name,Action action,string? qaName=null)
        {var b=Component<Button>(name);if(b is not null){b.Pressed+=action;if(qaName is not null)b.Name=qaName;}return b;}
        public static IEnumerable<Control> Descendants(Control root)=>root.GetChildren().OfType<Control>().SelectMany(c=>new[]{c}.Concat(Descendants(c)));
        public static Control? ChildNamed(Control root,string name)=>Descendants(root).FirstOrDefault(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==name);
        public static T? ChildComponent<T>(Control root,string name)where T:Control=>ChildNamed(root,name)?.GetChildren().OfType<T>().FirstOrDefault();
        public static void SetSourceText(Label label,string value)=>label.Text=value;
    }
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
        // Explicit boundary for the unchanged production recipe-opening chain.
        // This method neither verifies crafting permissions nor creates resources.
        public void OpenOrdinaryCrafting()
        {
            RecipeOpenCalls++;CloseModal();_section="ordinary-crafting";ModalOpen=true;
            var p=new SourcePrefabView();AddChild(p);_sourcePanel=_craftingPanel=p;_craftingFamily=p.Template;
            BindLifeSkillJournal(p);
        }
        public void CloseModal()
        {
            _section="";ModalOpen=false;_sourcePanel=null;
            foreach(var child in GetChildren().ToArray()){RemoveChild(child);child.QueueFree();}
            // Do not clear journal selections, rows or revision here.
        }
        private static void TextIn(Control root,string name,string value)
        {if(SourcePrefabView.ChildComponent<Label>(root,name)is{} label)SourcePrefabView.SetSourceText(label,value);}
        private static void VisibleIn(Control root,string name,bool value)
        {foreach(var c in new[]{root}.Concat(SourcePrefabView.Descendants(root)).Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==name))c.Visible=value;}
        private static Button? FirstButton(Control root)=>root.GetChildren().OfType<Button>().FirstOrDefault()??SourcePrefabView.Descendants(root).OfType<Button>().FirstOrDefault();
    }
}
