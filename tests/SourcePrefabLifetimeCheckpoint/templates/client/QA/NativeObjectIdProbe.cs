using Godot;
namespace Jianxia2.Client.QA;

// GodotSharp IsInstanceIdValid calls InstanceFromId and can recreate a managed
// peer after Dispose, retaining a native RefCounted under test. Use the native
// GDScript scalar utility instead. This probe never receives the tested Object.
internal sealed class NativeObjectIdProbe : IDisposable
{
    private readonly RefCounted _probe;
    internal NativeObjectIdProbe()
    {
        var script=GD.Load<GDScript>("res://QA/NativeObjectIdProbe.gd");
        using var created=script.New();_probe=(RefCounted)created.AsGodotObject();
    }
    internal bool Alive(ulong id)
    {
        // Variant's signed int keeps the complete ObjectID bit pattern.
        using var result=_probe.Call("exists_id",unchecked((long)id));
        return result.AsBool();
    }
    internal ulong EmptyThemeStyleId(Control control,string name)
    {
        using var result=_probe.Call("empty_theme_style_id",control,name);
        return unchecked((ulong)result.AsInt64());
    }
    public void Dispose()=>_probe.Dispose();
}
