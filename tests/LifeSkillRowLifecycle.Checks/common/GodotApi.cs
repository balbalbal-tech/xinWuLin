using System;
using System.Collections.Generic;
using System.Linq;
namespace RowFixture
{
    internal static class Trace
    {
        internal static readonly List<string> Events = new();
        internal static void Add(Godot.GodotObject obj,string kind) => Events.Add(obj.Identity+":"+kind);
    }
}
namespace Godot
{
    public class GodotObject
    {
        private static int next;
        public int Identity {get;}=++next;
        public bool Valid {get;set;}=true;
        public static bool IsInstanceValid(GodotObject? value)=>value is {Valid:true};
    }
    public readonly struct Variant
    {
        private readonly object value;
        public Variant(object value){this.value=value;}
        public string AsString()=>Convert.ToString(value)!;
        public int AsInt32()=>Convert.ToInt32(value);
        public Vector2 AsVector2()=>(Vector2)value;
    }
    public class Node:GodotObject
    {
        private readonly List<Node> children=new();
        private readonly Dictionary<string,object> meta=new(StringComparer.Ordinal);
        private Node? parent;
        private Action? treeExiting;
        private bool inside,queued;
        public string Name {get;set;}="";
        public event Action TreeExiting {add=>treeExiting+=value;remove=>treeExiting-=value;}
        public Action? CaptureTreeExiting()=>treeExiting;
        public Node GetParent()=>parent!;
        public bool IsAncestorOf(Node node)
        {for(Node? p=node.GetParent();p is not null;p=p.GetParent())if(ReferenceEquals(p,this))return true;return false;}
        public IReadOnlyList<Node> GetChildren()=>children;
        public bool IsInsideTree()=>inside;
        public bool IsQueuedForDeletion()=>queued;
        public void SetRootInside(){SetInside(true);}
        private void SetInside(bool value){inside=value;foreach(var c in children)c.SetInside(value);}
        public void AddChild(Node child)
        {
            if(child.parent is not null)throw new InvalidOperationException("already_parented");
            children.Add(child);child.parent=this;child.SetInside(inside);
        }
        private void ExitSubtree()
        {
            // Deliberate deterministic collaborator order, not Godot timing proof.
            foreach(var c in children.ToArray())c.ExitSubtree();
            treeExiting?.Invoke();inside=false;
        }
        public void RemoveChild(Node child)
        {
            if(!ReferenceEquals(child.parent,this))throw new InvalidOperationException("not_child");
            if(child.inside)child.ExitSubtree();
            children.Remove(child);child.parent=null;
        }
        public void Reparent(Node next,bool keepGlobalTransform=false)
        {parent?.RemoveChild(this);next.AddChild(this);}
        public void QueueFree(){queued=true;foreach(var c in children)c.QueueFree();}
        public void SetMeta(string key,object value)=>meta[key]=value;
        public bool HasMeta(string key)=>meta.ContainsKey(key);
        public Variant GetMeta(string key)=>new(meta[key]);
        public T? GetNodeOrNull<T>(string name) where T:Node=>children.OfType<T>().FirstOrDefault(n=>n.Name==name);
        public Viewport GetViewport()
        {for(Node? p=this;p is not null;p=p.parent)if(p is Viewport v)return v;throw new InvalidOperationException("no_viewport");}
    }
    public class Viewport:Control
    {
        private Action? sizeChanged;
        public Viewport(){SetRootInside();}
        public event Action SizeChanged {add=>sizeChanged+=value;remove=>sizeChanged-=value;}
        public int SizeChangedSubscribers=>sizeChanged?.GetInvocationList().Length??0;
        public Action? CaptureSizeChanged()=>sizeChanged;
        public void Resize()=>sizeChanged?.Invoke();
    }
    public class Control:Node
    {
        public enum MouseFilterEnum {Stop,Ignore}
        public enum FocusModeEnum {None}
        public const int NotificationScrollBegin=47;
        private bool visible=true;
        public bool Visible {get=>visible;set{visible=value;RowFixture.Trace.Add(this,value?"show":"hide");}}
        public MouseFilterEnum MouseFilter {get;set;}
        public FocusModeEnum FocusMode {get;set;}
        public Vector2 Position {get;set;}
        public Vector2 Size {get;set;}
        public string TooltipText {get;set;}="";
        public bool IsVisibleInTree()
        {
            if(!IsInsideTree())return false;
            for(Node? p=this;p is not null;p=p.GetParent())if(p is Control c&&!c.Visible)return false;
            return true;
        }
        public Transform2D GetGlobalTransform()
        {var p=Position;for(Node? n=GetParent();n is Control c;n=n.GetParent())p+=c.Position;return new(p);}
        public virtual void Notification(int what){RowFixture.Trace.Add(this,"notification:"+what);}
    }
    public class Button:Control
    {
        private Action? pressed;
        private bool disabled;
        public event Action Pressed
        {
            add{pressed+=value;RowFixture.Trace.Add(this,"subscribe");}
            remove{pressed-=value;RowFixture.Trace.Add(this,"unsubscribe");}
        }
        public bool Disabled {get=>disabled;set{disabled=value;RowFixture.Trace.Add(this,value?"disable":"enable");}}
        public bool ButtonPressed {get;set;}
        public int Subscribers=>pressed?.GetInvocationList().Length??0;
        public Action? CapturePressed()=>pressed;
        public void EmitPressed(){if(!Disabled&&IsVisibleInTree())pressed?.Invoke();}
        public override void Notification(int what)
        {
            base.Notification(what);
            // Model choice only. Assertions about cancellation rely on request
            // order, never this flag as evidence of native pointer behavior.
            if(what==NotificationScrollBegin)ButtonPressed=false;
        }
    }
    public readonly struct Vector2
    {
        public readonly float X,Y;
        public Vector2(float x,float y){X=x;Y=y;}
        public static Vector2 operator+(Vector2 a,Vector2 b)=>new(a.X+b.X,a.Y+b.Y);
        public static Vector2 operator-(Vector2 a,Vector2 b)=>new(a.X-b.X,a.Y-b.Y);
    }
    public readonly struct Transform2D
    {
        public Vector2 Origin {get;}
        public Transform2D(Vector2 p){Origin=p;}
        public Transform2D AffineInverse()=>new(new Vector2(-Origin.X,-Origin.Y));
        public static Transform2D operator*(Transform2D a,Transform2D b)=>new(a.Origin+b.Origin);
    }
    public readonly struct Rect2
    {
        public Vector2 Position {get;}
        public Vector2 Size {get;}
        public Rect2(Vector2 p,Vector2 s){Position=p;Size=s;}
    }
    public enum HorizontalAlignment {Left}
    public enum VerticalAlignment {Top}
    public class Font
    {
        public Vector2 GetMultilineStringSize(string text,HorizontalAlignment align,float width,int size)=>new(width,20);
    }
    public class Label:Control
    {
        public string Text {get;set;}="";
        public VerticalAlignment VerticalAlignment {get;set;}
        public Font GetThemeFont(string name)=>new();
        public void AddThemeFontSizeOverride(string name,int size){}
    }
    public class RichTextLabel:Control
    {public string Text {get;set;}="";public void AddThemeFontSizeOverride(string name,int size){}}
    public class Texture2D {}
    public sealed class Callable
    {
        public static readonly Queue<Action> Pending=new();
        private readonly Action action;
        private Callable(Action action){this.action=action;}
        public static Callable From(Action action)=>new(action);
        public void CallDeferred()=>Pending.Enqueue(action);
        public static void Drain(){while(Pending.TryDequeue(out var action))action();}
    }
}
