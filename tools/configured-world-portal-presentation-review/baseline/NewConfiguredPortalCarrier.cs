using Godot;
namespace Jianxia2.Client.Business.ConfiguredWorld;

// NEW animated visible placeholder, NOT a recovered original portal effect.
// Cached source metadata says playScript16/373, modelId0, modelSfx=null; neither
// supplied code tree proves the script->effect resource binding. Keep the honest
// classification until that binding and its asset closure are recovered.
public partial class NewConfiguredPortalCarrier : Node3D
{
    private readonly List<MeshInstance3D> _rings = new();
    private double _time;
    public string EffectClassification => NewConfiguredPresentationPolicy.PortalEffectClassification;
    public string OriginalEffectStatus => NewConfiguredPresentationPolicy.OriginalPortalEffectStatus;
    public void Initialize(NewConfiguredPortalPresentation row, Vector3 position, Font font, bool multipleDestinations = false)
    {
        if (_rings.Count != 0 || !position.IsFinite()) throw new InvalidDataException("configured_portal_carrier");
        Position = position;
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
        AddChild(new Label3D { Name = "PortalDestination", Text = row.Name + "\n" +
            (row.TravelAvailable ? multipleDestinations ? "点击选择目的地" : "点击靠近传送点" : "目的地暂不可用"), Font = font,
            FontSize = 26, PixelSize = .006f, Position = new Vector3(0, .08f, -.65f),
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true,
            RenderPriority = 110, OutlineRenderPriority = 109, OutlineSize = 3, Modulate = color });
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
}
