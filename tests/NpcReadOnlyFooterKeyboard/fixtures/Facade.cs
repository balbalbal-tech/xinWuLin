// Explicit managed Godot/layout facade. No native object, input dispatcher, asset or renderer.
namespace Godot
{
 public class GodotObject
 {
  public bool Alive {get;private set;}=true;
  public static bool IsInstanceValid(GodotObject? x)=>x is {Alive:true};
  public void FreeForTest()=>Alive=false;
  protected void RequireAlive(){if(!Alive)throw new InvalidOperationException("FACADE_FREED_MEMBER");}
 }
 public enum MouseButton { Left } public enum HorizontalAlignment { Left }
 public enum Key { Pageup,Pagedown,Home,End,Enter,Space }
 public class InputEvent {}
 public class InputEventKey:InputEvent {public bool Pressed,CtrlPressed,AltPressed,MetaPressed,ShiftPressed;public Key Keycode;}
 public static class Input {public static bool LeftDown;public static bool IsMouseButtonPressed(MouseButton button)=>LeftDown;}
 public static class Colors {public static object Gray {get;}=new();}
 public static class TextServer {public enum OverrunBehavior {TrimEllipsis}}
 public readonly record struct Vector2(float X,float Y)
 {public static Vector2 Zero=>new(0,0);public static Vector2 operator+(Vector2 a,Vector2 b)=>new(a.X+b.X,a.Y+b.Y);public static Vector2 operator-(Vector2 a,Vector2 b)=>new(a.X-b.X,a.Y-b.Y);}
 public readonly record struct Rect2(Vector2 Position,Vector2 Size)
 {public Rect2(float x,float y,float w,float h):this(new(x,y),new(w,h)){}public Vector2 End=>Position+Size;}
 public class Font:GodotObject
 {public Vector2 GetMultilineStringSize(string text,HorizontalAlignment alignment,int width,int size)=>new(text.Length*5,20);public Vector2 GetStringSize(string text,HorizontalAlignment alignment,int width,int size)=>new(text.Length*5,20);}
 public class Viewport:GodotObject
 {
  public Control? Focus;public int Handled;public event Action? SizeChanged;
  public Control? GuiGetFocusOwner()=>Focus;public void SetInputAsHandled()=>Handled++;
  public Rect2 GetVisibleRect()=>new(0,0,1000,700);public void EmitSizeChanged()=>SizeChanged?.Invoke();
 }
 public class Control:GodotObject
 {
  public enum FocusModeEnum {None,All} public enum MouseFilterEnum {Stop,Ignore}
  static readonly Viewport viewport=new();readonly List<Control> children=[];readonly Dictionary<string,object> meta=new();
  Control? parent;bool queued;string name="";
  public string Name {get{RequireAlive();return name;}set{RequireAlive();name=value;}}
  public string TooltipText="",FocusNext="",FocusPrevious="";public bool Visible=true,ZAsRelative=true;
  public int ZIndex;public Vector2 Position,Size=new(200,40);public FocusModeEnum FocusMode;public MouseFilterEnum MouseFilter;public object? Modulate;
  public event Action? FocusEntered,MouseEntered,TreeExiting;
  public virtual void _Ready(){}public virtual void _Process(double delta){}public virtual void _ExitTree(){}public virtual void _UnhandledKeyInput(InputEvent input){}
  public void Show()=>Visible=true;public void Hide()=>Visible=false;
  public void AddChild(Control c){c.parent?.RemoveChild(c);children.Add(c);c.parent=this;}
  public void RemoveChild(Control c){if(children.Remove(c)){c.TreeExiting?.Invoke();c.parent=null;}}
  public void Reparent(Control p,bool keepGlobalTransform=true){parent?.RemoveChild(this);p.AddChild(this);}
  public Control GetParent()=>parent!;public IEnumerable<Control> GetChildren()=>children.ToArray();
  public void MoveChild(Control c,int i){if(children.Remove(c))children.Insert(i<0?children.Count:i,c);}
  public void QueueFree()=>queued=true;public bool IsQueuedForDeletion()=>queued;
  // Queued-but-not-freed nodes remain valid and in-tree until the facade explicitly detaches them.
  public bool IsInsideTree()=>Alive&&(parent?.IsInsideTree()??true);
  public bool IsVisibleInTree()=>Alive&&Visible&&(parent?.IsVisibleInTree()??true);
  public bool IsAncestorOf(Control c){for(var p=c.parent;p is not null;p=p.parent)if(ReferenceEquals(p,this))return true;return false;}
  public Viewport GetViewport()=>viewport;public string GetPathTo(Control c)=>c.Name;
  public void GrabFocus(){RequireAlive();viewport.Focus=this;FocusEntered?.Invoke();}
  public void EmitFocusEntered()=>FocusEntered?.Invoke();public void EmitMouseEntered()=>MouseEntered?.Invoke();
  public void RemoveThemeStyleboxOverride(string key){}public Font GetThemeFont(string name,string type)=>new();public int GetThemeFontSize(string name,string type)=>20;
  public void SetMeta(string key,object value)=>meta[key]=value;public bool HasMeta(string key)=>meta.ContainsKey(key);
 }
 public class Label:Control {public string Text="";public bool ClipText;public TextServer.OverrunBehavior TextOverrunBehavior;}
 public class RichTextLabel:Label {}
 public class Button:Control
 {
  public bool Disabled;public event Action? Pressed;
  // Intentionally delivers even when Disabled: only the REAL production callback may reject it.
  public void EmitPressed()=>Pressed?.Invoke();
 }
}
namespace Jianxia2.Client.UI
{
 using Godot;
 public static class Ui {public static void Fill(Control c){}}
 public static class NewConfiguredNpcReadAssets {public static string ReadPrefabJson()=>"{\"facade\":true}";}
 public class NewConfiguredNpcReadAssetException:Exception {public NewConfiguredNpcReadAssetException(string message,Exception inner):base(message,inner){}}
 public class SourceScrollRegion:Control
 {
  public float Offset,Maximum=1000;public int RefreshCalls,SetCalls;
  public void RefreshBounds()=>RefreshCalls++;
  public void SetOffset(float value){SetCalls++;Offset=Math.Clamp(value,0,Maximum);}
  public void BindOptionButtonDrag(){}
 }
 public class SourcePrefabView:Control
 {
  readonly Dictionary<string,Control> objects=new();Control template=null!;Control owner=null!;
  public static SourcePrefabView CreateFromJson(Control root,string key,string json,bool flag)
  {
   if(key!="LegacyNpcMainWindow"||json!="{\"facade\":true}"||!flag)throw new InvalidDataException("FACADE_LAYOUT_CONTRACT");
   var p=new SourcePrefabView();root.AddChild(p);
   p.owner=new Control{Name="body-owner"};p.AddChild(p.owner);
   var grid=new Control{Name="$selectGrid?",Position=new(0,200)};p.objects[grid.Name]=grid;p.AddChild(grid);
   p.template=new Control{Name="template"};p.template.SetMeta("unity_file_id","template");grid.AddChild(p.template);
   return p;
  }
  public void ShowRoot()=>Show();public void SetLegacyLayerOffset(int layer){}
  public Button Bind(string key,Action callback,string name="background")
  {var b=new Button{Name=name,FocusMode=FocusModeEnum.None};b.Pressed+=callback;AddChild(b);return b;}
  public Control? Object(string name)=>objects.GetValueOrDefault(name);public Control? GridTemplate(Control grid)=>template;
  public RichTextLabel SetRichText(string key,string text,params string[] tokens)
  {var rich=new RichTextLabel{Text=text,Size=new(400,600)};owner.AddChild(rich);return rich;}
  public Rect2? PanelClip(Control grid)=>new Rect2(0,0,400,300);public Vector2 GridCell(Control grid)=>new(400,30);
  public Control CloneSubtree(Control original,Control grid)
  {
   var row=new Control{Name="row"};row.SetMeta("unity_file_id","row");grid.AddChild(row);
   row.AddChild(new Label{Name="$nameLbl",Size=new(300,30)});
   row.AddChild(new Button{Name="source",Size=new(360,30),FocusMode=FocusModeEnum.None});
   return row;
  }
  public SourceScrollRegion MakeScroll(Control parent,Rect2 bounds,Control content,string name)
  {var s=new SourceScrollRegion{Name=name,Position=bounds.Position,Size=bounds.Size};parent.AddChild(s);content.Reparent(s,false);return s;}
  public static IEnumerable<Control> Descendants(Control c){yield return c;foreach(var child in c.GetChildren())foreach(var d in Descendants(child))yield return d;}
  public static T? ChildComponent<T>(Control c,string name)where T:Control=>Descendants(c).OfType<T>().FirstOrDefault(x=>x.Name==name);
  public static void SetSourceText(Label label,string text)=>label.Text=text;
  public static Rect2 BoundsIn(Control c,Control owner)
  {var p=c.Position;for(var n=c.GetParent();n is not null&&!ReferenceEquals(n,owner);n=n.GetParent())p+=n.Position;return new(p,c.Size);}
 }
}
