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
    public const string Setting = "jianxia/presentation/luohan_impact_mode";
    public static readonly LuohanImpactPlacement Raw = new(RawId, Vector3.Zero);
    private static readonly Vector3 ExpectedParentDelta = new(0, .328f, -.56811266f);

    public static LuohanImpactPlacement FromProject()
    {
        string mode = ProjectSettings.GetSetting(Setting, RawId).AsString();
        if (mode == RawId) return Raw;
        if (mode != FixedId) throw new InvalidDataException("luohan_placement_unknown_mode");
        return ParseConfiguration(File.ReadAllText(ProjectSettings.GlobalizePath("res://SkillVisual/Presentation/luohan-impact-placement-v1.json")));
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
            || (Id != FixedId && Id != RawId) || (Id == RawId && Offset != Vector3.Zero))
            throw new InvalidDataException("luohan_placement_config_bounds_or_mode");
    }

    public void ValidateTarget(ActorView target, Node3D socket)
    {
        ValidateValue();
        if (Id == RawId) return;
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
