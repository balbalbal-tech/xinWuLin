using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Text.Json;
namespace Jianxia2.Client.SkillVisual;

/// <summary>Independent GS36 source placement. No GS35 compensation is reused.
/// HealthComponent binds the defender's named $hit/1 and resets world rotation.
/// An eventual native-proven renderer correction must be named separately.</summary>
public sealed record JiayeImpactPlacement(string Id,Vector3 Offset)
{
    public const string RawId="jiaye-raw-source-hit1-v1";
    public const string RabbitId="new-gs36-rabbit-hit1-anchor-v1";
    public const string HumanoidId="gs36-monster10019-original-hit1-v1";
    public static readonly JiayeImpactPlacement Humanoid=new(HumanoidId,Vector3.Zero);
    private static readonly Vector3 RabbitOffset=new(0,-.30000004f,.208f);
    private static readonly Vector3 ProjectionUp=new(0,.5f,-.8660254f);
    public static readonly JiayeImpactPlacement Raw=new(RawId,Vector3.Zero);
    public static JiayeImpactPlacement ForRabbit()
    {
        byte[] bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
            "SkillVisual/Presentation/jiaye-rabbit-impact-placement-v1.json",CancellationToken.None,4096);
        return ParseRabbitConfiguration(System.Text.Encoding.UTF8.GetString(bytes));
    }
    internal static JiayeImpactPlacement ParseRabbitConfiguration(string text)
    {
        using var json=JsonDocument.Parse(text);var r=json.RootElement;
        if(r.GetProperty("Id").GetString()!=RabbitId||r.GetProperty("Effect").GetString()!=JiayeSourceData.EffectName||
            r.GetProperty("Model").GetString()!=NoviceHuntingAssets.Model||r.GetProperty("Socket").GetString()!=JiayeSourceData.HitSocket||
            r.GetProperty("CoordinateSpace").GetString()!="world-aligned-effect-root-local-unit-scale")
            throw new InvalidDataException("jiaye_rabbit_placement_config_identity");
        var p=r.GetProperty("RootTranslation");
        if(p.GetArrayLength()!=3)throw new InvalidDataException("jiaye_rabbit_placement_config_shape");
        var offset=new Vector3(p[0].GetSingle(),p[1].GetSingle(),p[2].GetSingle());
        if(!offset.IsFinite()||offset!=RabbitOffset)throw new InvalidDataException("jiaye_rabbit_placement_config_translation");
        return new(RabbitId,offset);
    }
    public void ValidateTarget(ActorView target,Node3D socket)
    {
        if(Id==HumanoidId)
        {
            if(Offset!=Vector3.Zero)throw new InvalidDataException("jiaye_humanoid_root_translation");
            HumanoidImpactTargets.Validate(target,socket,JiayeSourceData.HitSocket);
            return;
        }
        Vector3 expected=target.ModelPath switch {
            "res://assets/characters/monster_10025.gltf"=>new(0,.0394f,0),
            "res://assets/characters/monster_10001.gltf"=>new(0,-.065f,0),
            _=>throw new InvalidDataException("jiaye_unsupported_target_model")};
        bool known=Id==RawId?Offset==Vector3.Zero:Id==RabbitId&&Offset==RabbitOffset&&target.ModelPath==NoviceHuntingAssets.Model;
        if(!known||!target.IsInsideTree()||!socket.IsInsideTree()||
            !target.IsAncestorOf(socket)||!ReferenceEquals(target.ResolveSourceSocket(JiayeSourceData.HitSocket),socket)||
            socket.GetParent() is not Node3D parent||parent.Name!="$hit"||socket.Name!="1"||
            socket.Position.DistanceTo(expected)>.00001f||!socket.GlobalTransform.IsFinite()||
            socket.GlobalBasis.Scale.DistanceTo(Vector3.One)>.0001f||Math.Abs(target.SourceModelScale-1)>.0001f)
            throw new InvalidDataException("jiaye_source_target_anchor_mismatch");
        if(Id==RabbitId)
        {
            var projection=target.GetNodeOrNull<Node3D>("SourceProjectionPose");
            var facing=projection?.GetNodeOrNull<Node3D>("Facing");
            if(!target.GlobalTransform.IsFinite()||!target.GlobalBasis.IsEqualApprox(Basis.Identity)||
                !UnitRotation(socket.GlobalBasis)||!parent.GlobalTransform.IsFinite()||!UnitRotation(parent.GlobalBasis)||
                parent.Position.DistanceTo(Vector3.Zero)>.00001f||!parent.Basis.IsEqualApprox(Basis.Identity)||
                parent.GlobalPosition.DistanceTo(target.GlobalPosition)>.0001f||parent.GlobalBasis.Y.DistanceTo(ProjectionUp)>.0001f||
                projection is null||projection.GetParent()!=target||projection.Position!=Vector3.Zero||
                !projection.Basis.IsEqualApprox(new Basis(Vector3.Right,-Mathf.Pi/3))||facing is null||
                facing.GetParent()!=projection||!facing.IsAncestorOf(socket)||facing.Position!=Vector3.Zero||
                !UnitRotation(facing.Basis)||facing.Basis.Y.DistanceTo(Vector3.Up)>.0001f)
                throw new InvalidDataException("jiaye_rabbit_placement_unsupported_ancestor_basis_or_projection");
        }
    }
    internal static bool UnitRotation(Basis basis)=>basis.Scale.DistanceTo(Vector3.One)<.0001f&&
        Math.Abs(basis.Determinant()-1)<.0001f&&basis.IsEqualApprox(basis.Orthonormalized());

    internal void ValidateLoadedTarget(ActorView target, Node3D socket)
    {
        ValidateTarget(target, socket);
        if (Id == HumanoidId)
        {
            HumanoidImpactTargets.VerifyLoaded(target,socket);
        }
        else if (target.ModelPath == NoviceHuntingAssets.Model)
        {
            NoviceHuntingAssets.VerifyLoaded(target, false);
            bool ExactRoot(Node node)=>node is Node3D model&&SourceModelLoader.HasExactLoadedSource(model,NoviceHuntingAssets.Model,NoviceHuntingAssets.Files)&&
                model.IsAncestorOf(socket)&&model.GetParent()?.Name=="Facing"||node.GetChildren().Any(ExactRoot);
            if(!ExactRoot(target))throw new InvalidDataException("jiaye_rabbit_original_socket_ancestor_closure");
        }
        else ActiveSkillMonsterAssets.VerifyLoaded(target);
    }
}
