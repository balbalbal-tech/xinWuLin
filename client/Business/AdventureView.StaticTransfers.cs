using Godot;
using Jianxia2.Client.Business.StaticTransfer;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private StaticTransferLayer? _staticTransfers;
    internal long StaticTransferEpoch => _epoch;
    internal int StaticTransferObjectCount => _staticTransfers?.ObjectCount ?? 0;

    // Call after _held/_map assignment and before ready publication. The loader
    // may run alongside map verification; it has no dependency on world.Npcs.
    private void MountStaticTransfers(StaticTransferCatalog? catalog, int gsMap, int clientMap)
    {
        ClearStaticTransfers();
        if (_held is null || _map is null || !StaticTransferCatalog.MatchesMap(gsMap, clientMap) || catalog is null) return;
        var layer = new StaticTransferLayer { Name = "StaticTransferSourceLabels" };
        _held.AddChild(layer); _staticTransfers = layer;
        layer.Mount(catalog, gsMap, clientMap, _epoch,
            point => _map.RenderActorPosition(new Vec3((float)point.X, (float)point.Y, (float)point.Z)),
            Jianxia2.Client.UI.SourceFonts.Load(TrainingAssets.Font));
    }
    private void ClearStaticTransfers()
    {
        var layer = _staticTransfers; _staticTransfers = null;
        if (layer is null || !GodotObject.IsInstanceValid(layer)) return;
        layer.Visible = false; layer.Clear(); layer.GetParent()?.RemoveChild(layer); layer.QueueFree();
    }
    internal bool TryStaticTransfer(Vector2 screen, out string key)
    {
        key = "";
        return IsReady && _camera is not null && _latest is { } movement &&
            StaticTransferCatalog.MatchesMap(movement.GsMap, movement.ClientMap) && _staticTransfers is not null &&
            _staticTransfers.TryHit(screen, _camera, out key);
    }
    internal bool SelectStaticTransfer(string key, long epoch, out string message)
    {
        message = "";
        if (!IsReady || epoch != _epoch || _latest is not { } movement || !StaticTransferCatalog.MatchesMap(movement.GsMap, movement.ClientMap) ||
            _staticTransfers is null || !_staticTransfers.TrySelect(key, epoch, out var selected) || selected is null) return false;
        message = selected.Message; return true;
    }
    internal Vector2? StaticTransferScreenPoint(uint spawnId) => IsReady && _camera is not null ? _staticTransfers?.ScreenPoint(spawnId, _camera) : null;
}
