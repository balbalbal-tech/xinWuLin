// Engine-boundary doubles only; this test does not render animations.
namespace Godot {
 public sealed class AnimationPlayer {}
 public static class GD { public static void PushWarning(string message) {} }
}
namespace Jianxia2.Client.World {
 internal static class EquippedLocomotionClips {
  internal static string Ensure(Godot.AnimationPlayer player, string clip) => "source_equipped/" + clip;
 }
 public partial class ActorView {
  internal bool NativePresentation = true;
  internal string ModelPath = "res://assets/characters/player_unity_1011.gltf";
  private bool UsesSourceLocomotion;
  private string _playing = "idle";
  private Godot.AnimationPlayer? _anim = new();
  internal string Resolve(string name) => ResolveSourceLocomotion(name);
  internal void Equip(uint item) => SetLocomotionEquipment(item);
  internal string Clip { get => _playing; set => _playing = value; }
  internal void Buffered() => UsesSourceLocomotion = true;
  internal bool BufferedMode => UsesSourceLocomotion;
 }
}
