using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private OrdinaryObjectActorAdapter? ordinaryObjects;
    internal string OrdinaryNpcStatus => ordinaryObjects is not { } adapter || !adapter.Scope.Registry.Active ? "absent" :
        adapter.ActorCount > 0 ? "rendered" : adapter.Scope.Registry.Count > 0 ? "loading" : "absent";
    // Explicit caller-owned opt-in. Default bootstrap never invokes this API.
    internal OrdinaryObjectActorAdapter AttachOrdinaryObjects(int capacity)
    {
        if (!GeometryReady || _mobileBinding is not { } binding || _held is null || _map is null)
            throw new InvalidOperationException("ordinary_geometry_not_ready");
        return AttachOrdinaryObjects(new New_OrdinaryRenderScope(binding.HeroGuid, binding.InstanceGuid, capacity), () => true);
    }
    // Production ingress is facade-owned: the view never drains a queue or creates a second registry.
    internal OrdinaryObjectActorAdapter AttachOrdinaryObjects(New_OrdinaryRenderScope scope, Func<bool> ownerCurrent)
    {
        if (!GeometryReady || _mobileBinding is not { } binding || _held is null || _map is null ||
            !scope.Registry.Active || scope.Hero != binding.HeroGuid || scope.Instance != binding.InstanceGuid || !ownerCurrent())
            throw new InvalidOperationException("ordinary_scope_binding_invalid");
        if (ordinaryObjects is { } attached)
        {
            if (ReferenceEquals(attached.Scope, scope)) return attached;
            throw new InvalidOperationException("ordinary_adapter_already_attached");
        }
        var adapter = new OrdinaryObjectActorAdapter { Name = "OrdinaryObjects" };
        adapter.Initialize(scope, () => GeometryReady && MobileCurrent(binding) && ownerCurrent(),
            position => _map!.RenderActorPosition(MobilePosition(position)), ProjectSettings.GlobalizePath("res://"));
        _held.AddChild(adapter); ordinaryObjects = adapter; return adapter;
    }
    internal string? ReconcileOrdinaryObjects(New_OrdinaryRenderScope scope)
    {
        if (ordinaryObjects is not { } adapter || !ReferenceEquals(adapter.Scope, scope))
            throw new InvalidOperationException("ordinary_scope_not_attached");
        adapter.Reconcile(); return adapter.Failure;
    }
    private void DetachOrdinaryObjects()
    {
        DetachRemotePlayers();
        if (ordinaryObjects is not { } adapter) return;
        ordinaryObjects = null; adapter.Retire();
        if (GodotObject.IsInstanceValid(adapter)) { adapter.GetParent()?.RemoveChild(adapter); adapter.QueueFree(); }
    }
    private OrdinaryObjectActorAdapter? remotePlayers;
    // Production ingress is facade-owned: the view never drains a queue or creates a second registry.
    internal OrdinaryObjectActorAdapter AttachRemotePlayers(New_OrdinaryRenderScope scope, Func<bool> ownerCurrent)
    {
        if (!GeometryReady || _mobileBinding is not { } binding || _held is null || _map is null ||
            !scope.Registry.Active || scope.Hero != binding.HeroGuid || scope.Instance != binding.InstanceGuid || !ownerCurrent())
            throw new InvalidOperationException("ordinary_scope_binding_invalid");
        if (remotePlayers is { } attached)
        {
            if (ReferenceEquals(attached.Scope, scope)) return attached;
            throw new InvalidOperationException("ordinary_adapter_already_attached");
        }
        var adapter = new OrdinaryObjectActorAdapter { Name = "RemotePlayers" };
        adapter.Initialize(scope, () => GeometryReady && MobileCurrent(binding) && ownerCurrent(),
            position => _map!.RenderActorPosition(MobilePosition(position)), ProjectSettings.GlobalizePath("res://"));
        _held.AddChild(adapter); remotePlayers = adapter; return adapter;
    }
    internal string? ReconcileRemotePlayers(New_OrdinaryRenderScope scope)
    {
        if (remotePlayers is not { } adapter || !ReferenceEquals(adapter.Scope, scope))
            throw new InvalidOperationException("ordinary_scope_not_attached");
        adapter.Reconcile(); return adapter.Failure;
    }
    private void DetachRemotePlayers()
    {
        ClearRemoteCombatPreview();
        if (remotePlayers is not { } adapter) return;
        remotePlayers = null; adapter.Retire();
        if (GodotObject.IsInstanceValid(adapter)) { adapter.GetParent()?.RemoveChild(adapter); adapter.QueueFree(); }
    }
}
