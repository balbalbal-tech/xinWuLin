using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Wuying;

/// <summary>NEW configurable cue for an already confirmed Wuying three-stage hit.
/// It is temporary client feedback only; it is not a reconstruction of GS42 Go particles.</summary>
internal partial class WuyingThreeImpactCue : Node3D
{
    internal const string EnabledSetting = "jianxia/presentation/wuying_three_temporary_hit_cue";
    internal const double DurationSeconds = .22;
    internal const float InnerRadius = .13f;
    internal const float OuterRadius = .20f;
    internal const float StartScale = .65f;
    internal const float EndScale = 1.35f;

    private double _age;
    private MeshInstance3D? _ring;
    private StandardMaterial3D? _material;

    internal static bool Enabled => ProjectSettings.GetSetting(EnabledSetting, true).AsBool();
    internal bool Retired { get; private set; }
    internal MeshInstance3D? RingForInspection => GodotObject.IsInstanceValid(_ring) && !_ring!.IsQueuedForDeletion() ? _ring : null;

    internal bool Initialize(ActorView target, int ordinal)
    {
        if (ordinal is < 1 or > 3 || !GodotObject.IsInstanceValid(target) || !target.IsInsideTree() ||
            target.IsQueuedForDeletion() || target.Dead || !target.NativePresentation || target.SourceMeshCount == 0)
            return false;

        Name = "NEW_WuyingThreeConfirmedImpact_" + ordinal;
        Color stage = ordinal switch
        {
            1 => new Color(1f, .72f, .24f),
            2 => new Color(1f, .48f, .18f),
            _ => new Color(1f, .88f, .50f)
        };
        var material = new StandardMaterial3D
        {
            AlbedoColor = new Color(stage.R, stage.G, stage.B, .86f),
            EmissionEnabled = true,
            Emission = stage,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            NoDepthTest = false
        };
        var ring = new MeshInstance3D
        {
            Name = "NEW_WuyingThreeImpactRing",
            Mesh = new TorusMesh { InnerRadius = InnerRadius, OuterRadius = OuterRadius, Rings = 20, RingSegments = 6 },
            Position = new Vector3(0, .78f, 0),
            MaterialOverride = material,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
        };
        AddChild(ring);
        target.AddChild(this);
        _ring = ring;
        _material = material;
        SetProcess(true);
        UpdateVisual();
        return true;
    }

    public override void _Process(double delta) => Advance(delta);

    internal void Advance(double delta)
    {
        if (Retired) return;
        if (!double.IsFinite(delta) || delta < 0) { Retire(); return; }
        _age += Math.Min(delta, .1);
        if (_age >= DurationSeconds) { Retire(); return; }
        UpdateVisual();
    }

    internal void Retire()
    {
        if (Retired) return;
        Retired = true;
        SetProcess(false);
        if (GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion()) QueueFree();
    }

    private void UpdateVisual()
    {
        if (_ring is null || _material is null || !GodotObject.IsInstanceValid(_ring) || _ring.IsQueuedForDeletion() ||
            !GodotObject.IsInstanceValid(_material))
        { Retire(); return; }
        float progress = (float)Math.Clamp(_age / DurationSeconds, 0, 1);
        float scale = StartScale + (EndScale - StartScale) * progress;
        _ring.Scale = new Vector3(scale, 1, scale);
        Color color = _material.AlbedoColor;
        color.A = .86f * (1 - progress);
        _material.AlbedoColor = color;
    }
}
