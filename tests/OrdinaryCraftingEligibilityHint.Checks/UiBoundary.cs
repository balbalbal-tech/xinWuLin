using Godot;
namespace Jianxia2.Client.UI;
// In-memory component map only. Does not implement or invoke the original constructor.
public sealed class SourcePrefabView:Control
{
    private readonly Dictionary<string,Control> objects=new(StringComparer.Ordinal);
    public readonly Dictionary<string,double> Fills=new(StringComparer.Ordinal);
    public SourcePrefabView()
    {
        foreach(string key in new[]{"$MakeBtn","$MakeAllBtn"})
        {
            var root=Add(key);root.AddChild(new Button{Name="button"});Named(root,"lab",new Label());
        }
        foreach(string key in new[]{"$JingliValue","jingli","$JingqianValue","jingqian","getexp","$jingliAndJingduValue"})
            Add(key).AddChild(new Label());
        Add("$JingliAndjingduSlider");
        var count=Add("$InputCountObj?");
        Named(count,"$countLbl",new Label());Named(count,"$addBtn",new Button());Named(count,"$subBtn",new Button());
        count.AddChild(new LineEdit());
    }
    private Control Add(string name){var c=new Control{Name=name};AddChild(c);objects.Add(name,c);return c;}
    private static void Named(Control parent,string name,Control leaf){var c=new Control{Name=name};parent.AddChild(c);c.AddChild(leaf);}
    public static IEnumerable<Control> Tree(Control root){yield return root;foreach(var c in root.GetChildren().OfType<Control>())foreach(var n in Tree(c))yield return n;}
    public Control? Object(string name)=>objects.GetValueOrDefault(name);
    public T? Component<T>(string name)where T:Control=>Object(name)is{} c?Tree(c).OfType<T>().FirstOrDefault():null;
    public static Control? ChildNamed(Control root,string name)=>Tree(root).Skip(1).FirstOrDefault(x=>x.Name==name);
    public static T? ChildComponent<T>(Control root,string name)where T:Control=>ChildNamed(root,name)is{} c?Tree(c).OfType<T>().FirstOrDefault():null;
    public IEnumerable<(string,Button)> Buttons()=>Tree(this).OfType<Button>().Select(b=>(b.Name,b));
    public IEnumerable<Control> Objects(string name)=>Object(name)is{} c?new[]{c}:Array.Empty<Control>();
    public Button? Bind(string name,Action action,string? qaName=null)
    {var b=Component<Button>(name);if(b is not null){b.Pressed+=action;if(qaName is not null)b.Name=qaName;}return b;}
    public void SetText(string name,string text){if(Component<Label>(name)is{} l)l.Text=text;}
    public string Text(string name)=>Component<Label>(name)?.Text??throw new InvalidOperationException("missing label "+name);
    public void SetVisible(string name,bool visible){if(Object(name)is{} c)c.Visible=visible;}
    public void SetFill(string name,double fill)=>Fills[name]=fill;
    public void SetLegacyLayerOffset(int offset)=>throw new InvalidOperationException("Open outside Show fixture");
    public Control? GridTemplate(Control grid)=>throw new InvalidOperationException("template outside Show fixture");
}
internal static class SourceIcons
{internal static Texture2D Get(string key)=>throw new InvalidOperationException("icons forbidden in Show fixture");}
public partial class GameUi:Control
{
    private SourcePrefabView? _sourcePanel;
    private SourcePrefabView? _adventureHud;
    private Control? _modal;
    private string _section="";
    private bool _lifeSkillList;
    public string Page {get;set;}="adventure";
    public bool WantedEnvelopeProbeOnly {get;set;}
    public event Action? OrdinarySkillsOpenRequested;
    private SourcePrefabView OpenRetainedPanel(string name,string section)=>throw new InvalidOperationException("original Open forbidden");
    private void BindLifeSkillJournal(SourcePrefabView p)=>throw new InvalidOperationException("life binding outside Show");
    private void OpenLifeSkillJournal()=>throw new InvalidOperationException("life open outside Show");
    private void ResetLifeSkillJournal()=>throw new InvalidOperationException("life reset outside Show");
    private void CloseModal()=>throw new InvalidOperationException("close outside Show");
    private static void SpriteIn(Control root,string name,Texture2D? texture)=>throw new InvalidOperationException("sprite outside Show");
    private static void TextIn(Control root,string name,string text){if(SourcePrefabView.ChildComponent<Label>(root,name)is{} l)l.Text=text;}
    private static void VisibleIn(Control root,string name,bool visible){if(SourcePrefabView.ChildNamed(root,name)is{} c)c.Visible=visible;}
    private static Button? FirstButton(Control root)=>SourcePrefabView.Tree(root).OfType<Button>().FirstOrDefault();
    // Read companion state that is otherwise used by the production Life partial.
    internal Control? FixtureRecipe=>_craftingRecipe;
    internal void MountForShow(int count)
    {
        _adventureHud=null;_lifeSkillList=false;
        _modal=new Control();AddChild(_modal);_section="ordinary-crafting";
        var p=new SourcePrefabView();_modal.AddChild(p);_craftingPanel=_sourcePanel=p;
        _craftingCount=count;
        // Production queue binding and count-update methods are retained, not reimplemented.
        BindOrdinaryCraftingQueueControls(p);
        _craftingFamily=new Control();p.AddChild(_craftingFamily);
        var holder=new Control{Name="$skillLevel"};holder.AddChild(new Label());_craftingFamily.AddChild(holder);
    }
}
