using Godot;
namespace Jianxia2.Client.QA;

// Passive test observer. It neither marks input handled nor submits movement.
internal partial class AdventureLiveInputProbe : Node
{
    internal Action<InputEvent>? InputObserved { get; set; }
    internal Action? FrameObserved { get; set; }
    public override void _Input(InputEvent input) => InputObserved?.Invoke(input);
    public override void _Process(double delta) => FrameObserved?.Invoke();
}
