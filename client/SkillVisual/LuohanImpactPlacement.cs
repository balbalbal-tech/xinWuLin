using Godot;
using Jianxia2.Client.World;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual;

/// <summary>NEW, opt-in fixed presentation translation. It is not an original Unity rule.
/// Source emitters, mesh, animation, authority and source socket ownership remain unchanged.</summary>
public sealed record LuohanImpactPlacement(string Id, Vector3 Offset)
{
    public const string RawId = "raw-source-v1";
    public const string FixedId = "new-monster10001-body-anchor-v1";
    public const string RabbitId = "new-monster10025-hit-anchor-v1";
    public const string HumanoidId = "gs35-monster10019-original-hit0-v1";
    public static readonly LuohanImpactPlacement Humanoid = new(HumanoidId, Vector3.Zero);
    public const string Setting = "jianxia/presentation/luohan_impact_mode";
    public static readonly LuohanImpactPlacement Raw = new(RawId, Vector3.Zero);
    private static readonly Vector3 ExpectedParentDelta = new(0, .328f, -.56811266f);
    private static readonly Vector3 RabbitSocketLocal = new(0, .0076f, -.0255f);
    private static readonly Vector3 RabbitOffset = new(-.7100001f, -.37f, .050000012f);
    private static readonly Vector3 RabbitProjectionUp = new(0, .5f, -.8660254f);

    // A separately named NEW port adaptation, never the monster10001 body correction.
    public static LuohanImpactPlacement ForRabbit()
    {
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
            "SkillVisual/Presentation/luohan-rabbit-impact-placement-v1.json", CancellationToken.None, 4096);
        return ParseRabbitConfiguration(System.Text.Encoding.UTF8.GetString(bytes));
    }

    internal static LuohanImpactPlacement ParseRabbitConfiguration(string text)
    {
        using var json = JsonDocument.Parse(text);
        var root = json.RootElement;
        if (root.GetProperty("Id").GetString() != RabbitId || root.GetProperty("Effect").GetString() != LuohanSourceData.EffectName
            || root.GetProperty("Model").GetString() != "res://assets/characters/monster_10025.gltf"
            || root.GetProperty("Socket").GetString() != LuohanSourceData.HitSocket
            || root.GetProperty("CoordinateSpace").GetString() != "world-aligned-effect-root-local-unit-scale")
            throw new InvalidDataException("luohan_rabbit_placement_config_identity");
        var values = root.GetProperty("RootTranslation");
        if (values.GetArrayLength() != 3) throw new InvalidDataException("luohan_rabbit_placement_config_shape");
        var placement = new LuohanImpactPlacement(RabbitId, new(values[0].GetSingle(), values[1].GetSingle(), values[2].GetSingle()));
        placement.ValidateValue();
        return placement;
    }

    public static LuohanImpactPlacement FromProject()
    {
        string mode = ProjectSettings.GetSetting(Setting, RawId).AsString();
        if (mode == RawId) return Raw;
        if (mode != FixedId) throw new InvalidDataException("luohan_placement_unknown_mode");
        return ParseConfiguration(System.Text.Encoding.UTF8.GetString(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
            "SkillVisual/Presentation/luohan-impact-placement-v1.json", CancellationToken.None, 4096)));
    }

    internal static LuohanImpactPlacement ParseConfiguration(string text)
    {
        using var json = JsonDocument.Parse(text);
        var root = json.RootElement;
        if (root.GetProperty("Id").GetString() != FixedId || root.GetProperty("Effect").GetString() != LuohanSourceData.EffectName
            || root.GetProperty("Model").GetString() != "res://assets/characters/monster_10001.gltf"
            || root.GetProperty("CoordinateSpace").GetString() != "world-aligned-effect-root-local-unit-scale")
            throw new InvalidDataException("luohan_placement_config_identity");
        var values = root.GetProperty("RootTranslation");
        if (values.GetArrayLength() != 3) throw new InvalidDataException("luohan_placement_config_shape");
        var offset = new Vector3(values[0].GetSingle(), values[1].GetSingle(), values[2].GetSingle());
        var placement = new LuohanImpactPlacement(FixedId, offset);
        placement.ValidateValue();
        return placement;
    }

    private void ValidateValue()
    {
        if (!Offset.IsFinite() || Offset.Length() > 2
            || (Id != FixedId && Id != RawId && Id != RabbitId && Id != HumanoidId) || ((Id == RawId || Id == HumanoidId) && Offset != Vector3.Zero)
            || (Id == RabbitId && Offset.DistanceTo(RabbitOffset) > .0000001f))
            throw new InvalidDataException("luohan_placement_config_bounds_or_mode");
    }

    public void ValidateTarget(ActorView target, Node3D socket)
    {
        ValidateValue();
        if (Id == HumanoidId)
        {
            HumanoidImpactTargets.Validate(target, socket, LuohanSourceData.HitSocket);
            return;
        }
        if (Id == RawId) return;
        if (Id == RabbitId)
        {
            // Validate the actual loaded chain, both before the world-rotation reset
            // and throughout its lifetime. Heading may change around source Y; its
            // projected Up remains fixed. The original child rotation is intentionally
            // not required after Initialize resets it, as HealthComponent does.
            if (target.ModelPath != "res://assets/characters/monster_10025.gltf"
                || !target.IsInsideTree() || !socket.IsInsideTree() || !target.IsAncestorOf(socket)
                || !ReferenceEquals(target.ResolveSourceSocket(LuohanSourceData.HitSocket), socket)
                || !target.GlobalTransform.IsFinite() || !target.GlobalBasis.IsEqualApprox(Basis.Identity)
                || Math.Abs(target.SourceModelScale - 1) > .0001f
                || !socket.GlobalTransform.IsFinite() || socket.Position.DistanceTo(RabbitSocketLocal) > .00001f
                || socket.GlobalBasis.Scale.DistanceTo(Vector3.One) > .0001f
                || Math.Abs(socket.GlobalBasis.Determinant() - 1) > .0001f
                || !socket.GlobalBasis.IsEqualApprox(socket.GlobalBasis.Orthonormalized())
                || socket.GetParent() is not Node3D rabbitParent || rabbitParent.Name != "$hit"
                || !rabbitParent.GlobalTransform.IsFinite()
                || rabbitParent.GlobalPosition.DistanceTo(target.GlobalPosition) > .0001f
                || rabbitParent.GlobalBasis.Scale.DistanceTo(Vector3.One) > .0001f
                || Math.Abs(rabbitParent.GlobalBasis.Determinant() - 1) > .0001f
                || !rabbitParent.GlobalBasis.IsEqualApprox(rabbitParent.GlobalBasis.Orthonormalized())
                || rabbitParent.GlobalBasis.Y.DistanceTo(RabbitProjectionUp) > .0001f)
                throw new InvalidDataException("luohan_rabbit_placement_unsupported_model_socket_scale_or_projection");
            return;
        }
        // Admission and lifetime eligibility only, never used to recenter the effect.
        // Other models, scale/projection changes and edited anchors are unsupported.
        if (Id != FixedId || target.ModelPath != "res://assets/characters/monster_10001.gltf"
            || !socket.GlobalTransform.IsFinite()
            || socket.GlobalBasis.Scale.DistanceTo(Vector3.One) > .0001f
            || socket.GetParent() is not Node3D parent
            || !parent.GlobalTransform.IsFinite()
            || (parent.GlobalPosition - socket.GlobalPosition).DistanceTo(ExpectedParentDelta) > .0001f)
            throw new InvalidDataException("luohan_fixed_placement_unsupported_model_scale_or_projection");
    }
}
