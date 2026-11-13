using System;
using System.Collections.Generic;
namespace Godot
{
    // Explicit managed controls: not Godot, layout, native events or rendering.
    public readonly record struct Vector2(float X,float Y);
    public enum HorizontalAlignment { Left }
    public class Control
    {
        public string Name {get;set;}="";
        public string TooltipText {get;set;}="";
        public Vector2 CustomMinimumSize {get;set;}
        public enum CursorShape { PointingHand }
        public CursorShape MouseDefaultCursorShape {get;set;}
        public readonly List<Control> Children=new();
        public void AddChild(Control child)=>Children.Add(child);
        public int GetChildCount()=>Children.Count;
        public virtual string _GetTooltip(Vector2 atPosition)=>TooltipText;
    }
    public class VBoxContainer:Control {}
    public class Label:Control {public string Text{get;set;}="";}
    public class LineEdit:Control {public string Text{get;set;}="";}
    public class Button:Label
    {
        public bool Disabled{get;set;}
        public bool ClipText{get;set;}
        public HorizontalAlignment Alignment{get;set;}
        public event Action? Pressed;
        public void AddThemeFontSizeOverride(string name,int size){}
        // Direct callback injection deliberately does not honor Disabled.
        public void EmitPressed()=>Pressed?.Invoke();
    }
}
namespace Jianxia2.Client.UI
{
    public static class Ui
    {
        public static object Muted=new();
        public static void Clear(Godot.Control target)=>target.Children.Clear();
        public static Godot.Label Label(string text,int size,object color)=>new(){Text=text};
    }
}
