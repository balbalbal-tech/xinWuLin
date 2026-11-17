using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Yangyan;

/// <summary>
/// Adjustable NEW compatibility effect for a server-confirmed Yangyan primary
/// hit. GS2458's recovered client row has no Hit effect; this ring is not
/// presented as original art or as evidence about the 2481/2465 child chain.
/// </summary>
internal partial class YangyanPrimaryImpactEffect : Node3D
{
    internal const double DurationSeconds = .24;
    internal const float InnerRadius = .19f;
    internal const float OuterRadius = .27f;
    internal const float StartScale = .72f;
    internal const float EndScale = 1.18f;
    private double _age;
    private MeshInstance3D? _ring;
    private StandardMaterial3D? _material;

    internal bool Initialize(ActorView target)
    {
        if (!GodotObject.IsInstanceValid(target) || !target.IsInsideTree() ||
            target.IsQueuedForDeletion() || target.Dead || !target.NativePresentation || target.SourceMeshCount == 0)
            return false;

        Name = "NEW_YangyanPrimaryHitRing";
        var material = new StandardMaterial3D
        {
            AlbedoColor = new Color(1f, .62f, .16f, .84f),
            EmissionEnabled = true,
            Emission = new Color(.9f, .28f, .035f),
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            NoDepthTest = false
        };
        var ring = new MeshInstance3D
        {
            Name = "NEW_AdjustableGoldHitRing",
            Mesh = new TorusMesh { InnerRadius = InnerRadius, OuterRadius = OuterRadius, Rings = 24, RingSegments = 6 },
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

    public override void _Process(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0) { Retire(); return; }
        _age += Math.Min(delta, .1);
        if (_age >= DurationSeconds) { Retire(); return; }
        UpdateVisual();
    }

    internal void Retire()
    {
        SetProcess(false);
        if (GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion()) QueueFree();
    }

    private void UpdateVisual()
    {
        if (_ring is null || _material is null || !GodotObject.IsInstanceValid(_ring) ||
            _ring.IsQueuedForDeletion() || !GodotObject.IsInstanceValid(_material))
        { Retire(); return; }
        float progress = (float)Math.Clamp(_age / DurationSeconds, 0, 1);
        float scale = StartScale + (EndScale - StartScale) * progress;
        _ring.Scale = new Vector3(scale, 1, scale);
        Color color = _material.AlbedoColor;
        color.A = .84f * (1 - progress);
        _material.AlbedoColor = color;
    }
}
