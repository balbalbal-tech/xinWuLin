using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual;

/// <summary>GS35/36 presentation-only binding to the original monster_10019
/// hit/0 and hit/1. No rabbit/body translation, HP authority or new audio asset.</summary>
internal static class HumanoidImpactTargets
{
    internal const string Model="res://assets/characters/monster_10019.gltf";
    // Digests document the source closure; the established runtime loader checks
    // exact paths/nonempty loaded bytes, not historical digest allowlists.
    private static readonly (string Name,int Bytes,string Hash)[] Files=
    [
        ("monster_10019.gltf",190395,"17332bbdc53ca9d41051d3a4e59034c0b2d017fbf43eed19b361d822e8121fac"),
        ("monster_10019.bin",301512,"fec2d1b1dc74b65c18bfef135df4f671977016364d0e26f8419f03623a326820"),
        ("textures/8de1104bbce1fa20.png",17560,"8de1104bbce1fa202606689d72fd4b7acfe83360cce5fb02079094b98481d7c8"),
    ];
    private static bool Live(Node? node)=>node is not null&&GodotObject.IsInstanceValid(node)&&node.IsInsideTree()&&!node.IsQueuedForDeletion();
    private static bool Unit(Basis basis)=>basis.Scale.DistanceTo(Vector3.One)<.0001f&&Math.Abs(basis.Determinant()-1)<.0001f&&basis.IsEqualApprox(basis.Orthonormalized());
    internal static void Validate(ActorView target,Node3D socket,string socketPath)
    {
        Vector3 expected=socketPath switch
        {
            "$hit/0"=>Vector3.Zero,
            "$hit/1"=>new(0,.642f,0),
            _=>throw new InvalidDataException("humanoid_original_hit_path")
        };
        if(!Live(target)||!Live(socket)||target.ModelPath!=Model||!target.IsAncestorOf(socket)||
            !ReferenceEquals(target.ResolveSourceSocket(socketPath),socket)||
            socket.GetParent() is not Node3D parent||parent.Name!="$hit"||socket.Name!=socketPath[^1..]||
            socket.Position.DistanceTo(expected)>.00001f||!socket.GlobalTransform.IsFinite()||!Unit(socket.GlobalBasis)||
            Math.Abs(target.SourceModelScale-1)>.0001f)
            throw new InvalidDataException("humanoid_original_hit_anchor_changed");
        var projection=target.GetNodeOrNull<Node3D>("SourceProjectionPose");
        var facing=projection?.GetNodeOrNull<Node3D>("Facing");
        if(!target.GlobalTransform.IsFinite()||!target.GlobalBasis.IsEqualApprox(Basis.Identity)||
            parent.Position.DistanceTo(Vector3.Zero)>.00001f||!parent.Basis.IsEqualApprox(Basis.Identity)||
            projection is null||projection.GetParent()!=target||projection.Position!=Vector3.Zero||
            !projection.Basis.IsEqualApprox(new Basis(Vector3.Right,-Mathf.Pi/3))||
            facing is null||facing.GetParent()!=projection||!facing.IsAncestorOf(socket)||
            facing.Position!=Vector3.Zero||!Unit(facing.Basis)||facing.Basis.Y.DistanceTo(Vector3.Up)>.0001f)
            throw new InvalidDataException("humanoid_original_hit_ancestor_changed");
    }
    internal static void VerifyLoaded(ActorView target,Node3D socket)
    {
        if(target.ModelPath!=Model)throw new InvalidDataException("humanoid_original_model_required");
        bool ExactRoot(Node node)=>node is Node3D model&&SourceModelLoader.HasExactLoadedSource(model,Model,Files)&&
            model.IsAncestorOf(socket)&&model.GetParent()?.Name=="Facing"||node.GetChildren().Any(ExactRoot);
        if(!ExactRoot(target))throw new InvalidDataException("humanoid_original_socket_asset_closure");
    }
}
