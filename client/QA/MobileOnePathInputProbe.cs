using Godot;
namespace Jianxia2.Client.QA;
// Observer only: never handles, mutates, forwards or synthesizes an input event.
internal partial class MobileOnePathInputProbe : Node
{
    internal Action<string, InputEventMouseButton>? Observed;
    public override void _Input(InputEvent e) { if (e is InputEventMouseButton mouse) Observed?.Invoke("input", mouse); }
    public override void _UnhandledInput(InputEvent e) { if (e is InputEventMouseButton mouse) Observed?.Invoke("unhandled", mouse); }
}
