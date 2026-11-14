using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business.ConfiguredWorld;

// NEW animated visible placeholder, NOT a recovered original portal effect.
// Cached source metadata says playScript16/373, modelId0, modelSfx=null; neither
// supplied code tree proves the script->effect resource binding. Keep the honest
// classification until that binding and its asset closure are recovered.
public partial class NewConfiguredPortalCarrier : Node3D
{
    private readonly List<MeshInstance3D> _rings = new();
    private double _time;
    private bool _stagedResourceOwnership;
    internal bool OwnsStagedResources=>_stagedResourceOwnership;
    private NewConfiguredPortalPresentation? _row;
    private Label3D? _destination;
    public bool CanConfirm { get; private set; }
    public string OriginalEffectBindingStatus => NewConfiguredPortalFeedback.OriginalEffectStatus;
    public string EffectClassification => NewConfiguredPresentationPolicy.PortalEffectClassification;
    public string OriginalEffectStatus => NewConfiguredPresentationPolicy.OriginalPortalEffectStatus;
    public void Initialize(NewConfiguredPortalPresentation row, Vector3 position, Font font, bool multipleDestinations = false, NewConfiguredPortalFeedbackView? initialFeedback = null, bool stagedResourceOwnership = false)
    {
        if (_rings.Count != 0 || !position.IsFinite()) throw new InvalidDataException("configured_portal_carrier");
        Position = position; _row = row; _stagedResourceOwnership=stagedResourceOwnership;
        // An NPC interaction carrier with no mandatory human/body mesh.
        AddToGroup("ConfiguredPortalNpcPresentation");
        Color color = row.TravelAvailable ? new Color("72dfff") : new Color("e1b36b");
        for (int i = 0; i < 3; i++)
        {
            var ring = new MeshInstance3D { Name = "NEW_ProvisionalPulse_" + i,
                Mesh = new TorusMesh { InnerRadius = .43f, OuterRadius = .47f, Rings = 32, RingSegments = 6 },
                Position = new Vector3(0, .035f + .015f * i, 0),
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                MaterialOverride = new StandardMaterial3D { AlbedoColor = color,
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    Transparency = BaseMaterial3D.TransparencyEnum.Alpha, NoDepthTest = false } };
            AddChild(ring); _rings.Add(ring);
        }
        _destination = new Label3D { Name = "PortalDestination", Font = font,
            FontSize = 26, PixelSize = .006f, Position = new Vector3(0, .08f, -.65f),
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true,
            RenderPriority = 110, OutlineRenderPriority = 109, OutlineSize = 3, Modulate = color };
        AddChild(_destination);
        SetFeedback(true, initialFeedback ?? NewConfiguredPortalFeedback.Read(true, row.TravelAvailable, row.BlockedReason, false, false, multipleDestinations));
    }
    internal void ReleaseStagedResources()
    {
        if(!_stagedResourceOwnership)return;_stagedResourceOwnership=false;
        foreach(var ring in _rings)if(GodotObject.IsInstanceValid(ring))
        {var mesh=ring.Mesh;var material=ring.MaterialOverride;ring.Mesh=null;ring.MaterialOverride=null;mesh?.Dispose();material?.Dispose();}
        _rings.Clear();
    }
    public override void _ExitTree()=>ReleaseStagedResources();
    public void SetFeedback(bool current, NewConfiguredPortalFeedbackView feedback)
    {
        if (_row is null || _destination is null) return;
        // Availability/reason belongs to the selected option or entire group,
        // never the first row retained only for the original carrier name.
        CanConfirm = current && feedback.CanConfirm;
        string text = current ? _row.Name + "\n" + feedback.Text + "\n" + NewConfiguredPortalFeedback.PlaceholderCaption : "";
        if (_destination.Text != text) _destination.Text = text;
        _destination.Modulate = new Color(feedback.Color);
        Visible = current;
    }
    public override void _Process(double delta)
    {
        _time += Math.Clamp(delta, 0, .25);
        for (int i = 0; i < _rings.Count; i++)
        {
            float phase = (float)((_time * .55 + i / 3.0) % 1.0);
            float scale = .6f + phase * 1.4f;
            _rings[i].Scale = new Vector3(scale, 1, scale);
            if (_rings[i].MaterialOverride is StandardMaterial3D material)
            { Color color = material.AlbedoColor; color.A = (1 - phase) * .8f; material.AlbedoColor = color; }
        }
    }

    // NEW pointer affordances follow the visible label anchors, not only the
    // ground pivot. The guide body reuses the actual source-mesh picking path.
    // These bounds are not original trigger radii and never authorize travel.
    internal bool TryScreenHit(Camera3D camera, Vector2 screen, out float screenDistance, out float meshDistance)
    {
        screenDistance = meshDistance = float.PositiveInfinity;
        if (!IsVisibleInTree() || IsQueuedForDeletion() || camera.IsPositionBehind(GlobalPosition)) return false;
        float nearestLabel = float.PositiveInfinity;
        ScreenAnchor(GlobalPosition, new Vector2(80, 35));
        foreach (Node child in GetChildren())
        {
            if (child is Label3D label && label.IsVisibleInTree())
                ScreenLabel(label);
            if (child is ActorView guide && guide.IsVisibleInTree() && !guide.Dead)
            {
                if (guide.TrySourceMeshHit(camera.ProjectRayOrigin(screen), camera.ProjectRayNormal(screen), float.MaxValue, out float hit))
                    meshDistance = Math.Min(meshDistance, hit);
                foreach (Node actorChild in guide.GetChildren())
                    if (actorChild is Label3D name && name.IsVisibleInTree())
                        ScreenLabel(name);
            }
        }
        screenDistance = nearestLabel;
        return float.IsFinite(screenDistance) || float.IsFinite(meshDistance);

        void ScreenLabel(Label3D label)
        {
            // Label3D.GetAabb() is a billboard bounding cube, not its visible text quad.
            // Use the current generated text geometry, with a disclosed NEW four-pixel
            // pointer margin. No fixed 200x64 invisible name hotspot over nearby ground.
            if (!label.IsVisibleInTree() || label.IsQueuedForDeletion() || string.IsNullOrEmpty(label.Text) ||
                label.Modulate.A <= 0 || label.Transparency >= 1 || label.FixedSize ||
                camera.IsPositionBehind(label.GlobalPosition)) return;
            if (label.Billboard is not (BaseMaterial3D.BillboardModeEnum.Disabled or BaseMaterial3D.BillboardModeEnum.Enabled)) return;
            using var geometry = label.GenerateTriangleMesh();
            if (geometry is null) return;
            var vertices = geometry.GetFaces();
            if (vertices.Length == 0 || vertices.Length > 4096) return;
            Vector2 lower = new(float.PositiveInfinity, float.PositiveInfinity);
            Vector2 upper = new(float.NegativeInfinity, float.NegativeInfinity);
            var scale = label.GlobalTransform.Basis.Scale;
            foreach (Vector3 vertex in vertices)
            {
                if (!vertex.IsFinite()) return;
                Vector3 world = label.Billboard == BaseMaterial3D.BillboardModeEnum.Enabled
                    ? label.GlobalPosition + camera.GlobalBasis.X * (vertex.X * scale.X) +
                        camera.GlobalBasis.Y * (vertex.Y * scale.Y) + camera.GlobalBasis.Z * (vertex.Z * scale.Z)
                    : label.GlobalTransform * vertex;
                if (!world.IsFinite() || camera.IsPositionBehind(world)) return;
                Vector2 projected = camera.UnprojectPosition(world);
                if (!projected.IsFinite()) return;
                lower = lower.Min(projected); upper = upper.Max(projected);
            }
            var visibleBounds = new Rect2(lower, upper - lower).Grow(4).Intersection(GetViewport().GetVisibleRect());
            if (visibleBounds.Size.X > 0 && visibleBounds.Size.Y > 0 && visibleBounds.HasPoint(screen))
                nearestLabel = Math.Min(nearestLabel, screen.DistanceSquaredTo(camera.UnprojectPosition(label.GlobalPosition)));
        }

        void ScreenAnchor(Vector3 point, Vector2 halfSize)
        {
            if (camera.IsPositionBehind(point)) return;
            Vector2 anchor = camera.UnprojectPosition(point);
            if (new Rect2(anchor - halfSize, halfSize * 2).HasPoint(screen))
                nearestLabel = Math.Min(nearestLabel, screen.DistanceSquaredTo(anchor));
        }
    }
}
