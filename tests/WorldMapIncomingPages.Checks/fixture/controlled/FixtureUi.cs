using System;
using System.Collections.Generic;
namespace Godot
{
    // Controlled managed spies, not Godot and not a native UI simulation.
    public static class FixtureSignals { public static bool Building; public static int DuringBuild; }
    public static class GodotObject { public static bool IsInstanceValid(Control value)=>value.Valid; }
    public readonly record struct Vector2(float X,float Y);
    public class Control
    {
        public string Name { get; set; }=""; public bool Visible { get; set; }=true;
        public bool Valid=true; public bool InTree=true; public Control? Parent;
        public bool Queued; public bool IsQueuedForDeletion()=>Queued;
        public void QueueFree()=>Queued=true;
        public readonly List<Control> Children=new();
        public Vector2 CustomMinimumSize { get; set; }
        public enum CursorShape { PointingHand }
        public CursorShape MouseDefaultCursorShape { get; set; }
        public string TooltipText { get; set; }="";
        public void AddChild(Control child){child.Parent=this;Children.Add(child);}
        public void MoveChild(Control child,int index){Children.Remove(child);Children.Insert(Math.Clamp(index,0,Children.Count),child);}
        public int GetIndex()=>Parent?.Children.IndexOf(this)??0;
        public bool IsInsideTree()=>InTree&&(Parent?.IsInsideTree()??true);
        public bool IsVisibleInTree()=>Visible&&(Parent?.IsVisibleInTree()??true);
        public bool IsAncestorOf(Control child){for(var p=child.Parent;p is not null;p=p.Parent)if(ReferenceEquals(this,p))return true;return false;}
        public void Retire(){Valid=false;InTree=false;foreach(var child in Children)child.Retire();}
    }
    public sealed class HFlowContainer:Control {}
    public sealed class VBoxContainer:Control {}
    public sealed class ScrollContainer:Control { public int RefreshPasses;private int scrollVertical;public int ScrollVertical{get=>scrollVertical;set{scrollVertical=value;RefreshPasses++;}} }
    public class Label:Control {public string Text{get;set;}="";}
    public sealed class LineEdit:Control
    {
        private string text=""; public int MaxLength{get;set;}
        public event Action<string>? TextChanged;public event Action? FocusExited;
        // Deliberately emit even equal programmatic assignments. This probes
        // binding order, not a claim about Godot's actual signal behavior.
        public string Text{get=>text;set{text=value;if(TextChanged is not null){if(FixtureSignals.Building)FixtureSignals.DuringBuild++;TextChanged(value);}}}
        public void LoseFocus()=>FocusExited?.Invoke();
    }
    public sealed class Button:Label {public bool Disabled{get;set;}public event Action? Pressed;public void Press()=>Pressed?.Invoke();}
}
namespace Jianxia2.Client.UI
{
    public static class Ui
    {
        public static object Muted=new();
        public static Godot.LineEdit Input(string placeholder)=>new();
        public static Godot.Label Label(string text,int size,object color)=>new(){Text=text};
        public static Godot.Label Wrap(string text,int size,object color)=>new(){Text=text};
    }
}
