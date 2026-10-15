using Godot;
namespace Jianxia2.Client.Business.StaticTransfer;

// NEW, deliberately plain source-name labels. These are not recovered Script16
// FX, character NPCs, original trigger volumes, or transport authorization.
internal partial class StaticTransferLayer : Node3D
{
    private readonly Dictionary<string, Label3D> _labels = new(StringComparer.Ordinal);
    private readonly StaticTransferSession _session = new();
    private long _epoch;
    internal int ObjectCount => _labels.Count;

    internal void Mount(StaticTransferCatalog? catalog, int gsMap, int clientMap, long epoch,
        Func<StaticTransferPoint, Vector3> renderPosition, Font font)
    {
        Clear(); _epoch = epoch; _session.Mount(catalog, gsMap, clientMap, epoch);
        foreach (var source in _session.Objects.Where(row => !row.ClientInvisible))
        {
            Vector3 point = renderPosition(source.Position);
            if (!point.IsFinite()) throw new InvalidDataException("static_transfer_render_position");
            var label = new Label3D
            {
                Name = "StaticTransfer" + source.SpawnId,
                Text = source.Name + "\n目的地暂未开放", Font = font, FontSize = 28, PixelSize = .006f,
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true, RenderPriority = 110, OutlineRenderPriority = 109,
                Modulate = new Color("f5d884"), OutlineSize = 6, Position = point + new Vector3(0, .08f, -.24f)
            };
            AddChild(label); _labels.Add(source.Key, label);
        }
    }

    // NEW text-only affordance for the paired walk-trigger profile. It does
    // not instantiate an original effect, NPC, click action or transport packet.
    internal void MountWalkPortal(uint spawnId, string name, Vector3 position, Font font)
    {
        Clear();
        if (!position.IsFinite()) throw new InvalidDataException("mobile_portal_marker_position");
        var label = new Label3D {
            Name = "WalkPortal" + spawnId, Text = name + "\n走近此处传送", Font = font,
            FontSize = 28, PixelSize = .006f, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            NoDepthTest = true, RenderPriority = 110, OutlineRenderPriority = 109,
            Modulate = new Color("f5d884"), OutlineSize = 6,
            Position = position + new Vector3(0, .08f, -.24f)
        };
        AddChild(label); _labels.Add("walk-portal-" + spawnId, label);
    }

    internal void Clear()
    {
        _session.Clear(); _epoch = 0;
        foreach (var label in _labels.Values)
        { if (GodotObject.IsInstanceValid(label)) { label.Visible = false; RemoveChild(label); label.QueueFree(); } }
        _labels.Clear();
    }

    internal Vector2? ScreenPoint(uint spawnId, Camera3D camera)
    {
        var row = _session.Objects.FirstOrDefault(row => row.SpawnId == spawnId);
        return row is not null && _labels.TryGetValue(row.Key, out var label) && !camera.IsPositionBehind(label.GlobalPosition)
            ? camera.UnprojectPosition(label.GlobalPosition) : null;
    }

    internal bool TryHit(Vector2 screen, Camera3D camera, out string key)
    {
        key = "";
        if (!screen.IsFinite() || !IsVisibleInTree() || !camera.IsInsideTree() || !GetViewport().GetVisibleRect().HasPoint(screen)) return false;
        float nearest = float.PositiveInfinity;
        foreach (var (identity, label) in _labels)
        {
            if (!label.IsVisibleInTree() || camera.IsPositionBehind(label.GlobalPosition)) continue;
            Vector2 anchor = camera.UnprojectPosition(label.GlobalPosition);
            // NEW pointer target, in screen pixels. It is intentionally unrelated
            // to the source's two unresolved trigger-radius fields.
            if (!new Rect2(anchor - new Vector2(90, 24), new Vector2(180, 48)).HasPoint(screen)) continue;
            float distance = anchor.DistanceSquaredTo(screen);
            if (distance < nearest) { nearest = distance; key = identity; }
        }
        return key.Length != 0;
    }

    internal bool TrySelect(string key, long epoch, out StaticTransferSelection? selection)
    {
        selection = null;
        if (epoch != _epoch || !IsVisibleInTree() || !_labels.ContainsKey(key) || !_session.TrySelect(key, epoch, out selection)) return false;
        foreach (var (identity, label) in _labels) label.Modulate = identity == key ? Colors.White : new Color("f5d884");
        return true;
    }
    public override void _ExitTree() => Clear();
}
