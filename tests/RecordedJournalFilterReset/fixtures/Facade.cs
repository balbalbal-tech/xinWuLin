// Controlled managed UI facade only. No Godot reference, native object, pixels or engine timing.
namespace Godot
{
 public class GodotObject { public static bool IsInstanceValid(GodotObject? value)=>value is not null; }
 public enum FocusModeEnum { None, All } public enum MouseFilterEnum { Stop, Ignore }
 public enum HorizontalAlignment { Left } public enum LayoutPreset { FullRect }
 public enum Key { Pageup, Pagedown, Home, End, Backspace }
 public static class TextServer { public enum AutowrapMode { Off } public enum OverrunBehavior { TrimEllipsis } }
 public class InputEvent {}
 public class InputEventKey:InputEvent { public bool Pressed,Echo,CtrlPressed,AltPressed,MetaPressed,ShiftPressed;public Key Keycode; }
 public readonly record struct Vector2(float X,float Y)
 { public static Vector2 Zero=>new(0,0);public static Vector2 operator+(Vector2 a,Vector2 b)=>new(a.X+b.X,a.Y+b.Y); }
 public readonly record struct Rect2(Vector2 Position,Vector2 Size);
 public readonly record struct Transform2D
 { public Transform2D AffineInverse()=>this;public static Transform2D operator*(Transform2D a,Transform2D b)=>a;public static Rect2 operator*(Transform2D a,Rect2 b)=>b; }
 public class Viewport { public Control? Focus;public int Handled;public Control? GuiGetFocusOwner()=>Focus;public void SetInputAsHandled()=>Handled++; }
 public class Control:GodotObject
 {
  static readonly Viewport viewport=new();readonly List<Control> children=[];Control? parent;bool queued;
  public string Name="",TooltipText="",FocusNext="",FocusPrevious="";public bool Visible=true;
  public Vector2 Position,Size=new(200,40);public FocusModeEnum FocusMode;public MouseFilterEnum MouseFilter;
  public virtual void _Ready(){}public virtual void _ExitTree(){}public virtual void _UnhandledKeyInput(InputEvent input){}
  public void SetAnchorsAndOffsetsPreset(LayoutPreset p){}public void Show()=>Visible=true;public void Hide()=>Visible=false;
  public void AddChild(Control c){c.parent?.RemoveChild(c);children.Add(c);c.parent=this;}public void RemoveChild(Control c){children.Remove(c);c.parent=null;}
  public Control GetParent()=>parent!;public IEnumerable<Control> GetChildren()=>children.ToArray();public void QueueFree()=>queued=true;
  public bool IsQueuedForDeletion()=>queued;public bool IsInsideTree()=>!queued;
  public bool IsVisibleInTree()=>Visible&&(parent?.IsVisibleInTree()??true);
  public bool IsAncestorOf(Control c){for(var p=c.parent;p is not null;p=p.parent)if(ReferenceEquals(p,this))return true;return false;}
  public Viewport GetViewport()=>viewport;public Transform2D GetGlobalTransform()=>new();public string GetPathTo(Control c)=>c.Name;
  public void GrabFocus()=>viewport.Focus=this;public void RemoveThemeStyleboxOverride(string s){}public void AddThemeFontOverride(string s,object font){}public void AddThemeFontSizeOverride(string s,int size){}
 }
 public class Button:Control { public bool Disabled;public string Text="";public event Action? Pressed;public void EmitPressed()=>Pressed?.Invoke(); }
 public class Label:Control
 {public string Text="";public TextServer.AutowrapMode AutowrapMode;public bool ClipText;public TextServer.OverrunBehavior TextOverrunBehavior;public HorizontalAlignment HorizontalAlignment;
 public object GetThemeFont(string name)=>new();public int GetThemeFontSize(string name)=>20;public void SetMeta(string k,bool v){}}
}
namespace Jianxia2.Client.UI
{
 using Godot;
 public class SourceScrollRegion:Control {public float Offset,Maximum=1000;public void RefreshBounds(){}public void SetOffset(float value)=>Offset=value;}
 public class SourcePrefabView:Control
 {
  readonly Dictionary<string,Control> objects=new();readonly Dictionary<Control,Control> templates=new();readonly Dictionary<string,string> texts=new();
  public static SourcePrefabView Create(Control parent,string key,bool exclusiveTextureLifetime=false)
  {
   var p=new SourcePrefabView();parent.AddChild(p);
   foreach(string name in new[]{"$questListTable?","$Grid?","Scroll View","$rightScrollView","$questInfo"}){var c=new Control{Name=name};p.objects[name]=c;p.AddChild(c);}
   var group=new Control{Name="group"};p.objects["$questListTable?"].AddChild(group);group.AddChild(new Label{Name="$name"});p.templates[p.objects["$questListTable?"]]=group;
   var template=new Control{Name="template"};p.objects["$Grid?"].AddChild(template);p.templates[p.objects["$Grid?"]]=template;return p;
  }
  public void ShowRoot()=>Show();public void SetLegacyLayerOffset(int n){}
  public IEnumerable<(string,Button)> Buttons()=>Descendants(this).OfType<Button>().Select(b=>(b.Name,b));
  public void SetVisible(string key,bool visible){if(Object(key)is{} c)c.Visible=visible;}
  public Control? Object(string key)=>objects.GetValueOrDefault(key);public Control? GridTemplate(Control c)=>templates.GetValueOrDefault(c);
  public void SetText(string key,string text)=>texts[key]=text;public string TextAt(string key)=>texts.GetValueOrDefault(key,"");
  public Button Bind(string key,Action handler,string name){var b=new Button{Name=name};b.Pressed+=handler;AddChild(b);return b;}
  public SourceScrollRegion MakePanelScroll(Control parent,string name,bool flag=false){var s=new SourceScrollRegion{Name=name};parent.AddChild(s);return s;}
  public Control CloneSubtree(Control template,Control grid){var row=new Control{Name="row"};grid.AddChild(row);row.AddChild(new Label{Name="$name"});row.AddChild(new Button{Name="base-row"});row.AddChild(new Control{Name="$SelectOnObj"});return row;}
  public static IEnumerable<Control> Descendants(Control root){yield return root;foreach(var c in root.GetChildren())foreach(var x in Descendants(c))yield return x;}
  public static T? ChildComponent<T>(Control root,string name)where T:Control=>Descendants(root).OfType<T>().FirstOrDefault(x=>x.Name==name);
  public static Control? ChildNamed(Control root,string name)=>Descendants(root).FirstOrDefault(x=>x.Name==name);
  public static void SetSourceText(Label label,string text)=>label.Text=text;public void ReflowSourceTable(Control info){}
 }
}
