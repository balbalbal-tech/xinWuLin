
namespace Godot;
// Managed API double. No native handles, rendering, textures, resource loader or Godot assembly.
public class GodotObject
{
    public bool Valid=true;
    public static bool IsInstanceValid(GodotObject? value)=>value is {Valid:true};
}
public readonly record struct Vector2(float X,float Y);
public enum HorizontalAlignment { Left }
public readonly record struct Variant(object Value) { public string AsString()=>Value.ToString()??""; }
public class Node:GodotObject
{
    public string Name {get;set;}="";
    public event Action? TreeExiting;
    public Node GetParent()=>null!;
    public IEnumerable<Node> GetChildren()=>Array.Empty<Node>();
    public bool IsInsideTree()=>Valid;
    public void EmitTreeExit()=>TreeExiting?.Invoke();
}
public class Control:Node
{
    public enum MouseFilterEnum { Stop,Ignore }
    public enum FocusModeEnum { None }
    public bool Visible=true;
    public Vector2 Position;
    public MouseFilterEnum MouseFilter;
    public FocusModeEnum FocusMode;
    private readonly Dictionary<string,object> metadata=new();
    public bool HasMeta(string key)=>metadata.ContainsKey(key);
    public void SetMeta(string key,object value)=>metadata[key]=value;
    public Variant GetMeta(string key)=>new(metadata[key]);
    public void Hide()=>Visible=false;
    public void Show()=>Visible=true;
}
public class Font
{
    public Vector2 GetStringSize(string value,HorizontalAlignment alignment,int width,int size)=>new(value.Length*size, size);
}
public sealed class Viewport:Node
{
    public event Action? SizeChanged;
    public readonly record struct Rect(Vector2 Size);
    public Rect GetVisibleRect()=>new(new(800,600));
    public void Resize()=>SizeChanged?.Invoke();
}
public class Button:Control
{
    public bool Disabled;
    public string TooltipText="";
    public event Action? Pressed;
    public void EmitPressed()=>Pressed?.Invoke();
    public Font GetThemeDefaultFont()=>new();
    public int GetThemeDefaultFontSize()=>16;
    public Viewport GetViewport()=>new();
}
public static class Mathf {public static float Max(float a,float b)=>Math.Max(a,b);public static float Min(float a,float b)=>Math.Min(a,b);}
