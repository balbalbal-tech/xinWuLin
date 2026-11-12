// Test-only in-memory node/geometry doubles. Not Godot or a prefab/resource loader.
namespace Godot
{
    public class GodotObject { public bool Valid=true; public static bool IsInstanceValid(GodotObject? o)=>o?.Valid==true; }
    public class Node:GodotObject
    {
        private Node? parent; private readonly List<Node> children=[];
        public string Name {get;set;}="";
        public Node GetParent()=>parent ?? throw new InvalidOperationException("double_unparented_node");
        public IEnumerable<Node> GetChildren()=>children.ToArray();
        public void AddChild(Node n) { n.parent?.RemoveChild(n);children.Add(n);n.parent=this; }
        public void RemoveChild(Node n) { children.Remove(n);n.parent=null; }
        public void Reparent(Node p,bool keepGlobalTransform) { p.AddChild(this); }
        public void MoveChild(Node n,int index) { if(!children.Contains(n))throw new InvalidOperationException("double_missing_child"); }
        public void QueueFree()=>Valid=false;
        public bool IsQueuedForDeletion()=>!Valid;
        public bool HasMeta(string key)=>false;
        public T? GetNodeOrNull<T>(string name) where T:Node=>children.OfType<T>().FirstOrDefault(n=>n.Name==name);
    }
    public class CanvasItem:Node { public int ZIndex{get;set;} public bool ZAsRelative{get;set;} public Color Modulate{get;set;} }
    public class Control:CanvasItem
    {
        public enum MouseFilterEnum{Ignore,Stop} public enum FocusModeEnum{None} public enum LayoutPreset{TopLeft}
        public bool Visible{get;set;}=true;
        public Vector2 Position{get;set;} public Vector2 Size{get;set;}=new(400,40);
        public Vector2 Scale{get;set;}=Vector2.One;public float Rotation{get;set;}
        public MouseFilterEnum MouseFilter{get;set;} public FocusModeEnum FocusMode{get;set;}
        public string TooltipText{get;set;}="";
        public void SetAnchorsPreset(LayoutPreset value) { }
        public bool IsVisibleInTree()=>Visible&&Valid;
        public Transform2D GetGlobalTransform()=>new(Position);
    }
    public class Button:Control
    { public bool Disabled{get;set;} public event Action? Pressed; public void PressForChecks()=>Pressed?.Invoke(); }
    public class Label:Control { public string Text{get;set;}=""; }
    public class RichTextLabel:Label { }
    public readonly record struct Color(float R,float G,float B,float A);
    public static class Colors { public static Color White=>new(1,1,1,1); }
    public readonly record struct Vector2(float X,float Y)
    { public static Vector2 Zero=>new(0,0);public static Vector2 One=>new(1,1);public static Vector2 operator +(Vector2 a,Vector2 b)=>new(a.X+b.X,a.Y+b.Y); }
    public readonly record struct Rect2(Vector2 Position,Vector2 Size)
    { public Rect2(float x,float y,float w,float h):this(new(x,y),new(w,h)){} public Vector2 End=>Position+Size; }
    public readonly record struct Transform2D(Vector2 Origin)
    { public Transform2D AffineInverse()=>new(new(-Origin.X,-Origin.Y));public static Transform2D operator *(Transform2D a,Transform2D b)=>new(a.Origin+b.Origin); }
}
namespace Jianxia2.Client.UI
{
    using Godot;
    public sealed class SourcePrefabImage:Control { public float Fill; public void QueueRedraw(){} }
    public sealed class SourceScrollRegion:Control { }
    public static class SourceIcons { public static object Get(string key)=>key; }
    public static class Ui
    {
        public static Color Gold=>new(1,1,0,1);
        public static Button Button(string text,Action action,Vector2 size) { var b=new Button{TooltipText=text,Size=size};b.Pressed+=action;return b; }
        public static Label Label(string text,int size,Color color)=>new(){Text=text};
    }
    public sealed class SourcePrefabView:Control
    {
        public string LastText="";
        public static SourcePrefabView Create(Control page,string kind,bool exclusiveTextureLifetime)
        {
            var p=new SourcePrefabView();page.AddChild(p);
            if(kind=="LegacyMainWindow")
            {
                var root=new Control{Name="MainWindow"};p.AddChild(root);
                foreach(string name in new[]{"BaseSkill1","BaseSkill2","BaseSkill3","BaseSkill4","BaseSkill5","BaseSkillT1"})
                { var slot=new Control{Name=name};root.AddChild(slot);slot.AddChild(new Button());foreach(string label in new[]{"$level","$CDTime"})slot.AddChild(new Label{Name=label});slot.AddChild(new SourcePrefabImage{Name="$Icon"});slot.AddChild(new SourcePrefabImage{Name="$SpellCD"}); }
            }
            else if(kind=="LegacyNpcMainWindow")
            { var grid=new Control{Name="$selectGrid?"};p.AddChild(grid);var item=new Control{Name="template"};grid.AddChild(item);item.AddChild(new Button());item.AddChild(new Label{Name="$nameLbl"}); }
            else if(kind=="LegacySkillForm")
            { var basic=new Control{Name="$jiBenPage?"};p.AddChild(basic);basic.AddChild(new Control{Name="ItemsView",Position=new(0,200)}); }
            else throw new InvalidOperationException("unmodeled_prefab:"+kind);
            return p;
        }
        public static IEnumerable<Node> Descendants(Node n) { yield return n;foreach(var c in n.GetChildren())foreach(var d in Descendants(c))yield return d; }
        public Control? Object(string name)=>Descendants(this).OfType<Control>().FirstOrDefault(x=>x.Name==name);
        public IEnumerable<Control> Objects(string name)=>Descendants(this).OfType<Control>().Where(x=>x.Name==name);
        public IEnumerable<(string,Button)> Buttons()=>Descendants(this).OfType<Button>().Select(x=>(x.Name,x));
        public void RetainOnlySubtrees(params string[] names){} public void Bind(string name,Action callback){} public void SetLegacyLayerOffset(int value){}
        public void SetVisible(string name,bool visible) { if(Object(name) is {} c)c.Visible=visible; }
        public Control? GridTemplate(Control grid)=>grid.GetChildren().OfType<Control>().FirstOrDefault();
        public Vector2 GridCell(Control grid)=>new(400,40);
        public Rect2? PanelClip(Control grid)=>null; // Layout branch explicitly excluded, not a production clip.
        public Control CloneSubtree(Control template,Control parent)
        { var c=new Control();parent.AddChild(c);c.AddChild(new Button());c.AddChild(new Label{Name="$nameLbl"});return c; }
        public RichTextLabel SetRichText(string name,string text,params string[] context)=>SetRichTextWithin(this,name,text);
        public RichTextLabel SetRichTextWithin(Control owner,string name,string text)
        {
            LastText=text;var old=Descendants(owner).OfType<RichTextLabel>().FirstOrDefault(x=>x.Name==name);
            if(old is not null){old.Text=text;return old;}
            var holder=new Control();owner.AddChild(holder);var rich=new RichTextLabel{Name=name,Text=text};holder.AddChild(rich);return rich;
        }
        public static Rect2 BoundsIn(Control child,Control parent)=>new(child.Position,child.Size);
        public SourceScrollRegion MakeScroll(Control owner,Rect2 bounds,Control content,string name)
        { var s=new SourceScrollRegion{Name=name,Position=bounds.Position,Size=bounds.Size};owner.AddChild(s);return s; }
        public SourceScrollRegion MakePanelScroll(Control list,string name)=>MakeScroll((Control)list.GetParent(),new(list.Position,list.Size),list,name);
        public static T? ChildComponent<T>(Control root,string name) where T:Control=>Descendants(root).OfType<T>().FirstOrDefault(x=>x.Name==name);
        public static Control? ChildNamed(Control root,string name)=>Descendants(root).OfType<Control>().FirstOrDefault(x=>x.Name==name);
    }
}
