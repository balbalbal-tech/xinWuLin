using System;
using System.Collections.Generic;
namespace Godot
{
 public readonly record struct Vector2(float X,float Y)
 {
  public static Vector2 Zero=>new(0,0);
  public static Vector2 operator -(Vector2 a,Vector2 b)=>new(a.X-b.X,a.Y-b.Y);
  public static Vector2 operator /(Vector2 a,float b)=>new(a.X/b,a.Y/b);
 }
 public class Node
 {
  public string Name {get;set;}="";
  public bool Valid=true,InTree=true;
  public Node? Parent;
  public readonly List<Node> Children=new();
  public void AddChild(Node n){Children.Add(n);n.Parent=this;}
  public void MoveChild(Node n,int i){Children.Remove(n);Children.Insert(i,n);}
  public Node? GetParent()=>Parent;
  public bool IsInsideTree()=>InTree;
 }
 public class Control:Node
 {
  public enum SizeFlags { ShrinkBegin }
  public SizeFlags SizeFlagsVertical;
  public bool Visible=true;
  public string TooltipText="";
  public Vector2 Size=new(10,10);
  private Vector2 position;
  public int PositionWrites,VisibilityWrites;
  public Vector2 Position{get=>position;set{position=value;PositionWrites++;}}
  public bool IsVisibleInTree()=>Visible&&InTree;
 }
 public class Container:Control {}
 public class VBoxContainer:Container {}
 public class Label:Control {public string Text="";}
 public class Button:Control
 {
  public string Text="";public bool Disabled;
  public event Action? Pressed;
  // Explicit injection, not an engine event; deliberately does not honor Disabled.
  public void EmitPressed()=>Pressed?.Invoke();
  public void Bind(Action a)=>Pressed+=a;
 }
 public sealed class ScrollBar {public double Page=80;}
 public class ScrollContainer:Container
 {
  private int h,v;public int Writes;
  public int ScrollHorizontal{get=>h;set{h=value;Writes++;}}
  public int ScrollVertical{get=>v;set{v=value;Writes++;}}
  private readonly ScrollBar hb=new(),vb=new();
  public ScrollBar GetHScrollBar()=>hb;public ScrollBar GetVScrollBar()=>vb;
  public void EnsureControlVisible(Control c){}
 }
 public static class GodotObject {public static bool IsInstanceValid(Node n)=>n.Valid;}
 public sealed class Callable
 {
  readonly Action action;private Callable(Action a)=>action=a;
  public static Callable From(Action a)=>new(a);
  public void CallDeferred()=>Deferred.Queue.Enqueue(action);
 }
 public static class Deferred
 {
  public static readonly Queue<Action> Queue=new();
  public static void Reset()=>Queue.Clear();
  public static Action Take()=>Queue.Dequeue();
 }
}
namespace Jianxia2.Client.UI
{
 public static class Ui
 {
  public static readonly object Muted=new();
  public static Godot.Label Wrap(string t,int size,object color)=>new(){Text=t};
  public static Godot.Button Button(string t,Action a){var b=new Godot.Button{Text=t};b.Bind(a);return b;}
  public static void Clear(Godot.Node n)=>n.Children.Clear();
 }
}
