using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using static Jianxia2.Client.SkillVisual.Weituo.WeituoEffectAssets;

namespace Jianxia2.Client.SkillVisual.Weituo;

// Exact existing source anchors only. In particular no monster10001 substitute,
// rabbit body offset or inferred all-monster support is admitted by this class.
internal static class WeituoImpactTargets
{
    internal static bool Supports(string model) => model is HumanoidImpactTargets.Model or NoviceHuntingAssets.Model;
    internal static void VerifyLoaded(ActorView target, Node3D socket)
    {
        if (target.ModelPath == HumanoidImpactTargets.Model) { HumanoidImpactTargets.VerifyLoaded(target, socket); return; }
        if (target.ModelPath != NoviceHuntingAssets.Model) throw new InvalidDataException("weituo_target_scope_unbound");
        bool ExactRoot(Node node) => node is Node3D model &&
            SourceModelLoader.HasExactLoadedSource(model, NoviceHuntingAssets.Model, NoviceHuntingAssets.Files) &&
            model.IsAncestorOf(socket) && model.GetParent()?.Name == "Facing" || node.GetChildren().Any(ExactRoot);
        if (!ExactRoot(target)) throw new InvalidDataException("weituo_original10025_socket_closure");
    }
    internal static void Validate(ActorView target, Node3D socket)
    {
        if (target.ModelPath == HumanoidImpactTargets.Model) { HumanoidImpactTargets.Validate(target, socket, WeituoHitSourceData.HitSocket); return; }
        if (target.ModelPath != NoviceHuntingAssets.Model || !Valid(target) || !Valid(socket) ||
            !target.IsAncestorOf(socket) || !ReferenceEquals(target.ResolveSourceSocket(WeituoHitSourceData.HitSocket), socket) ||
            socket.GetParent() is not Node3D parent || parent.Name != "$hit" || socket.Name != "0" ||
            socket.Position.DistanceTo(new Vector3(0, .0076f, -.0255f)) > .00001f || !socket.GlobalTransform.IsFinite() ||
            !Unit(socket.GlobalBasis) || Math.Abs(target.SourceModelScale - 1) > .0001f)
            throw new InvalidDataException("weituo_original10025_hit0_changed");
        var projection = target.GetNodeOrNull<Node3D>("SourceProjectionPose");
        var facing = projection?.GetNodeOrNull<Node3D>("Facing");
        if (!target.GlobalTransform.IsFinite() || !target.GlobalBasis.IsEqualApprox(Basis.Identity) ||
            parent.Position.DistanceTo(Vector3.Zero) > .00001f || !parent.Basis.IsEqualApprox(Basis.Identity) ||
            projection is null || projection.GetParent() != target || projection.Position != Vector3.Zero ||
            !projection.Basis.IsEqualApprox(new Basis(Vector3.Right, -Mathf.Pi / 3)) ||
            facing is null || facing.GetParent() != projection || !facing.IsAncestorOf(socket) ||
            facing.Position != Vector3.Zero || !Unit(facing.Basis) || facing.Basis.Y.DistanceTo(Vector3.Up) > .0001f)
            throw new InvalidDataException("weituo_original10025_ancestor_changed");
    }
    private static bool Unit(Basis basis) => basis.Scale.DistanceTo(Vector3.One) < .0001f &&
        Math.Abs(basis.Determinant() - 1) < .0001f && basis.IsEqualApprox(basis.Orthonormalized());
}
