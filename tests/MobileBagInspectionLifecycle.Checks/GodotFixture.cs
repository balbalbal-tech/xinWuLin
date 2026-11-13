using System;
using System.Collections.Generic;
using System.Linq;
namespace Godot
{
    // Explicit deterministic managed collaborators, not Godot implementation.
    public class GodotObject
    {
        public bool Valid { get; set; } = true;
        public static bool IsInstanceValid(GodotObject? value) => value is { Valid: true };
    }
    public class Node : GodotObject
    {
        private Node? parent;
        private readonly List<Node> children = new();
        private readonly Dictionary<string, object> meta = new(StringComparer.Ordinal);
        private Action? treeExiting;
        private bool inside, queued;
        public string Name { get; set; } = "";
        public int QueueCalls { get; private set; }
        public event Action TreeExiting { add => treeExiting += value; remove => treeExiting -= value; }
        public Node GetParent() => parent!; // Official API annotation; null at runtime for a root.
        public IReadOnlyList<Node> GetChildren() => children;
        public bool IsInsideTree() => inside;
        public bool IsQueuedForDeletion() => queued;
        protected void EnterRoot() => SetInside(true);
        private void SetInside(bool value) { inside = value; foreach (var c in children) c.SetInside(value); }
        public void AddChild(Node child)
        {
            if (child.parent is not null) throw new InvalidOperationException("already_parented");
            children.Add(child); child.parent = this; child.SetInside(inside);
        }
        public void RemoveChild(Node child)
        {
            if (!ReferenceEquals(child.parent, this)) throw new InvalidOperationException("not_child");
            if (child.inside) child.EmitTreeExit();
            children.Remove(child); child.parent = null;
        }
        public void EmitTreeExit()
        {
            foreach (var c in children.ToArray()) c.EmitTreeExit();
            treeExiting?.Invoke(); inside = false;
        }
        public void Reparent(Node next, bool keepGlobalTransform = false)
        { parent?.RemoveChild(this); next.AddChild(this); }
        public void QueueFree() { QueueCalls++; queued = true; }
        public bool HasMeta(string key) => meta.ContainsKey(key);
        public void SetMeta(string key, object value) => meta[key] = value;
        public Viewport GetViewport()
        {
            for (Node? p = this; p is not null; p = p.parent) if (p is Viewport v) return v;
            throw new InvalidOperationException("no_viewport");
        }
    }
    public class Control : Node
    {
        public enum MouseFilterEnum { Stop, Ignore }
        public enum FocusModeEnum { None }
        public bool Visible { get; set; } = true;
        public int ShowCalls { get; private set; }
        public int HideCalls { get; private set; }
        public MouseFilterEnum MouseFilter { get; set; }
        public FocusModeEnum FocusMode { get; set; }
        public Vector2 Position { get; set; }
        public Vector2 Size { get; set; }
        public string TooltipText { get; set; } = "";
        public Theme? Theme { get; set; }
        public void Show() { ShowCalls++; Visible = true; }
        public void Hide() { HideCalls++; Visible = false; }
        public bool IsVisibleInTree()
        {
            if (!IsInsideTree()) return false;
            for (Node? p = this; p is not null; p = p.GetParent()) if (p is Control c && !c.Visible) return false;
            return true;
        }
    }
    public class Viewport : Control
    {
        private Action? resized;
        private Vector2 visibleSize = new(800, 600);
        public Viewport() => EnterRoot();
        public event Action SizeChanged { add => resized += value; remove => resized -= value; }
        public int ResizeSubscribers => resized?.GetInvocationList().Length ?? 0;
        public Rect2 GetVisibleRect() => new(Vector2.Zero, visibleSize);
        public void Resize(float width) { visibleSize = new(width, 600); resized?.Invoke(); }
    }
    public class Button : Control
    {
        private Action? pressed;
        public bool Disabled { get; set; }
        public event Action Pressed { add => pressed += value; remove => pressed -= value; }
        public int Subscribers => pressed?.GetInvocationList().Length ?? 0;
        public Action CapturePressed() => pressed ?? throw new InvalidOperationException("unbound_button");
        public void Click() { if (!Disabled && !IsQueuedForDeletion() && IsVisibleInTree()) pressed?.Invoke(); }
    }
    public class Label : Control
    {
        public string Text { get; set; } = "";
        public TextServer.AutowrapMode AutowrapMode { get; set; }
        public void AddThemeFontSizeOverride(string name, int size) { }
    }
    public static class TextServer { public enum AutowrapMode { WordSmart } }
    public enum HorizontalAlignment { Left }
    public class Theme { public Font DefaultFont { get; } = new(); public int DefaultFontSize { get; set; } = 18; }
    public class Font
    {
        public int MeasureCalls { get; private set; }
        public Vector2 GetStringSize(string text, HorizontalAlignment alignment, float width, int size)
        { MeasureCalls++; return new(text.Length * 9, 18); }
    }
    public readonly record struct Vector2(float X, float Y) { public static Vector2 Zero => new(0, 0); }
    public readonly record struct Rect2(Vector2 Position, Vector2 Size);
    public static class Mathf { public static float Max(float a, float b) => Math.Max(a,b); public static float Min(float a, float b) => Math.Min(a,b); }
}
