using Godot;
namespace Jianxia2.Client.World
{
    public partial class ActorView : Node3D
    {
        public string ModelPath => "";
        public float SourceModelScale => 1;
        public Node3D? ResolveSourceSocket(string path) => null;
    }
    internal static class SourceModelLoader
    {
        internal static bool HasExactLoadedSource(Node3D model, string path, object files) => false;
    }
    internal static class ActiveSkillMonsterAssets
    {
        internal static void VerifyLoaded(ActorView target) { }
    }
}
namespace Jianxia2.Client.Business
{
    internal static class NoviceHuntingAssets
    {
        public const string Model = "res://assets/characters/monster_10025.gltf";
        public static readonly object Files = new();
        internal static void VerifyLoaded(Jianxia2.Client.World.ActorView target, bool player) { }
    }
}
