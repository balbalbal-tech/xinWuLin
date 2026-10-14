using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private OrdinaryObjectActorAdapter? ordinaryObjects;
    // Explicit caller-owned opt-in. Default bootstrap never invokes this API.
    internal OrdinaryObjectActorAdapter AttachOrdinaryObjects(int capacity)
    {
        if (!GeometryReady || _mobileBinding is not { } binding || _held is null || _map is null)
            throw new InvalidOperationException("ordinary_geometry_not_ready");
        if (ordinaryObjects is not null) throw new InvalidOperationException("ordinary_adapter_already_attached");
        var scope = new New_OrdinaryRenderScope(binding.HeroGuid, binding.InstanceGuid, capacity);
        var adapter = new OrdinaryObjectActorAdapter { Name = "OrdinaryObjects" };
        adapter.Initialize(scope, () => GeometryReady && MobileCurrent(binding),
            position => _map!.RenderActorPosition(MobilePosition(position)), ProjectSettings.GlobalizePath("res://"));
        _held.AddChild(adapter); ordinaryObjects = adapter; return adapter;
    }
    private void DetachOrdinaryObjects()
    {
        if (ordinaryObjects is not { } adapter) return;
        ordinaryObjects = null; adapter.Retire();
        if (GodotObject.IsInstanceValid(adapter)) { adapter.GetParent()?.RemoveChild(adapter); adapter.QueueFree(); }
    }
}
