using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Wenshu;

/// <summary>Exact original defender hit/1 bindings. The humanoid uses its own
/// source anchor, without either rabbit compatibility translation. No HP or
/// receipt authority lives here; this only admits an already confirmed effect.</summary>
internal static class WenshuImpactTargets
{
    internal const string HumanoidModel="res://assets/characters/monster_10019.gltf";
    // Bytes/Hash are provenance metadata for parent tests only. The existing
    // loader API verifies names/nonempty loaded payloads, not historical digests.
    private static readonly (string Name,int Bytes,string Hash)[] HumanoidFiles=
    [
        ("monster_10019.gltf",190395,"17332bbdc53ca9d41051d3a4e59034c0b2d017fbf43eed19b361d822e8121fac"),
        ("monster_10019.bin",301512,"fec2d1b1dc74b65c18bfef135df4f671977016364d0e26f8419f03623a326820"),
        ("textures/8de1104bbce1fa20.png",17560,"8de1104bbce1fa202606689d72fd4b7acfe83360cce5fb02079094b98481d7c8"),
    ];
    internal static bool Supports(string model)=>model==NoviceHuntingAssets.Model||model==HumanoidModel;
    internal static Vector3 LocalAnchor(string model)=>model switch
    {
        NoviceHuntingAssets.Model=>new(0,.0394f,0),
        HumanoidModel=>new(0,.642f,0),
        _=>throw new InvalidDataException("wenshu_target_scope_not_verified")
    };
    private static bool Valid(Node? n)=>n is not null&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    internal static void VerifyLoadedPaths(ActorView target,Node3D socket)
    {
        if(!Supports(target.ModelPath))throw new InvalidDataException("wenshu_target_scope_not_verified");
        var files=target.ModelPath==NoviceHuntingAssets.Model?NoviceHuntingAssets.Files:HumanoidFiles;
        if(target.ModelPath==NoviceHuntingAssets.Model)NoviceHuntingAssets.VerifyLoaded(target,false);
        bool ExactRoot(Node n)=>n is Node3D model&&SourceModelLoader.HasExactLoadedSource(model,target.ModelPath,files)&&
            model.IsAncestorOf(socket)&&model.GetParent()?.Name=="Facing"||n.GetChildren().Any(ExactRoot);
        if(!ExactRoot(target))throw new InvalidDataException("wenshu_original_socket_asset_closure");
    }
    internal static void Validate(ActorView target,Node3D socket)
    {
        var expected=LocalAnchor(target.ModelPath);
        if(!Valid(target)||!Valid(socket)||!target.IsAncestorOf(socket)||
            !ReferenceEquals(target.ResolveSourceSocket(WenshuSourceData.HitSocket),socket)||
            socket.GetParent() is not Node3D parent||parent.Name!="$hit"||socket.Name!="1"||
            socket.Position.DistanceTo(expected)>.00001f||!socket.GlobalTransform.IsFinite()||
            socket.GlobalBasis.Scale.DistanceTo(Vector3.One)>.0001f||Math.Abs(target.SourceModelScale-1)>.0001f)
            throw new InvalidDataException("wenshu_original_target_hit1_changed");
        var projection=target.GetNodeOrNull<Node3D>("SourceProjectionPose");
        var facing=projection?.GetNodeOrNull<Node3D>("Facing");
        bool Unit(Basis b)=>b.Scale.DistanceTo(Vector3.One)<.0001f&&Math.Abs(b.Determinant()-1)<.0001f&&b.IsEqualApprox(b.Orthonormalized());
        if(!target.GlobalTransform.IsFinite()||!target.GlobalBasis.IsEqualApprox(Basis.Identity)||
            parent.Position.DistanceTo(Vector3.Zero)>.00001f||!parent.Basis.IsEqualApprox(Basis.Identity)||
            projection is null||projection.GetParent()!=target||projection.Position!=Vector3.Zero||
            !projection.Basis.IsEqualApprox(new Basis(Vector3.Right,-Mathf.Pi/3))||
            facing is null||facing.GetParent()!=projection||!facing.IsAncestorOf(socket)||
            facing.Position!=Vector3.Zero||!Unit(facing.Basis)||facing.Basis.Y.DistanceTo(Vector3.Up)>.0001f)
            throw new InvalidDataException("wenshu_original_target_ancestor_changed");
    }
}
