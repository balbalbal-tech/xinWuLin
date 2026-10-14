using Godot;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
internal partial class AdventureView
{
    internal void ApplyMobileBootstrap(MobileBootstrapSnapshot snapshot)
    {
        if (_exiting) return;
        if (snapshot.Map is not { } map)
        {
            if (_mobileMode) Clear();
            return;
        }
        if (!_mobileMode || _mobileMap != map)
        {
            Clear(false);
            _mobileMode = true; _mobileMap = map; _mobileSnapshot = snapshot;
            _mobileBinding = new(map.FacadeId, map.ConnectionGeneration, map.ScopeEpoch,
                map.HeroGuid, map.InstanceGuid, _epoch);
            var cancellation = new CancellationTokenSource(); _loading = cancellation;
            Phase = "loading"; _activeLoads++;
            string project = ProjectSettings.GlobalizePath("res://");
            try { Changed?.Invoke(Phase, "正在载入泉州原场景…可按 Esc 返回角色列表"); }
            finally { _ = LoadMobileGeometry(_mobileBinding, map, project, cancellation); }
            return;
        }
        _mobileSnapshot = snapshot;
        if (GeometryReady) ReconcileMobileActors();
    }
    private bool MobileCurrent(MobileBootstrapViewBinding binding) => !_exiting && _mobileMode &&
        _epoch == binding.ViewEpoch && _mobileBinding == binding && _mobileMap is { } map &&
        map.FacadeId == binding.FacadeId && map.ConnectionGeneration == binding.ConnectionGeneration &&
        map.ScopeEpoch == binding.ScopeEpoch && map.HeroGuid == binding.HeroGuid && map.InstanceGuid == binding.InstanceGuid;
    private async Task LoadMobileGeometry(MobileBootstrapViewBinding binding, MobileMapPresentation map,
        string project, CancellationTokenSource cancellation)
    {
        Node3D? candidate = null; bool entered = false;
        try
        {
            var stop = cancellation.Token;
            await _serial.WaitAsync(stop); entered = true;
            string path = await Task.Run(() => MobileBootstrapAssets.VerifyGeometry(project, stop), stop);
            if (BeforeBuild is { } before) await before(stop);
            stop.ThrowIfCancellationRequested(); if (!MobileCurrent(binding)) return;
            candidate = new Node3D { Name = "MobileBootstrapCandidate", Visible = false };
            AddChild(candidate); CreatedScenes++;
            candidate.AddChild(new WorldEnvironment { Environment = new Godot.Environment {
                BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("203c3c"),
                AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
            var geometry = new MapLoader(); candidate.AddChild(geometry); geometry.LoadMap(path);
            if (geometry.MapId != 10025 || geometry.BatchCount <= 0)
                throw new InvalidDataException("mobile_geometry_identity");
            var camera = new Camera3D { Name = "MobileBootstrapCamera", Projection = Camera3D.ProjectionType.Orthogonal,
                Size = 7, Near = .001f, Far = 20.001f, RotationDegrees = new(-90, 0, 0), Current = false };
            candidate.AddChild(camera);
            Vector3 focus = geometry.RenderActorPosition(MobilePosition(map.LoadPosition));
            camera.Position = new(focus.X, focus.Y + 14.001f, focus.Z);
            if (BeforePublish is { } pending) await pending(stop);
            stop.ThrowIfCancellationRequested(); if (!MobileCurrent(binding) || !IsInsideTree()) return;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            stop.ThrowIfCancellationRequested(); if (!MobileCurrent(binding)) return;
            _held = candidate; candidate = null; _map = geometry; _camera = camera;
            _held.Name = "MobileBootstrapMap10025"; _held.Visible = true; camera.Current = true;
            _mobileGeometryReady = true; Phase = "ready";
            // The only geometry completion site. No Hero or NPC exists yet and
            // no legacy World, movement state or NPC receipt gates this event.
            MobileGeometryLoaded?.Invoke(binding);
            if (!MobileCurrent(binding)) return; // completion may synchronously retire this owner
            Changed?.Invoke(Phase, "泉州场景已载入，等待服务器进入确认");
            ReconcileMobileActors();
        }
        catch (OperationCanceledException) { }
        catch (Exception error) { FailMobilePresentation(binding, "mobile_geometry_failed", error); }
        finally
        {
            if (candidate is not null) { ReleaseScene(candidate); ReleasedScenes++; }
            if (entered) _serial.Release();
            if (ReferenceEquals(_loading, cancellation)) _loading = null;
            cancellation.Dispose(); _activeLoads--;
            if (_exiting && _activeLoads == 0) _serial.Dispose();
        }
    }
    private static Vec3 MobilePosition(Vector3f position)
    {
        if (!float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z))
            throw new InvalidDataException("mobile_render_position_nonfinite");
        return new(position.X, position.Y, position.Z);
    }
    private void FailMobilePresentation(MobileBootstrapViewBinding binding, string code, Exception error)
    {
        if (!MobileCurrent(binding)) return;
        DropHeld(); Phase = "failed";
        // Diagnostics intentionally contain no protocol body, account identity,
        // password or token, and no arbitrary exception-message payload.
        GD.Print($"MOBILE_PRESENTATION_FAILED code={code} kind={error.GetType().Name} epoch={binding.ViewEpoch}");
        Changed?.Invoke(Phase, "泉州原场景资源加载失败，请返回角色列表后重试");
    }
    private void DropMobileBootstrapActors()
    {
        _mobileGeometryReady = false;
        foreach (var pending in _mobileActorLoads.Values) pending.Cancellation.Cancel();
        _mobileActorLoads.Clear(); _mobileActors.Clear(); _mobileActorCreations.Clear();
    }
    private void RetireMobileBootstrapBinding()
    {
        _mobileMotion = null; _mobileMode = false; _mobileMap = null; _mobileSnapshot = null; _mobileBinding = null; _mobileNpcSeen = false;
    }
    internal void Clear(bool notify = true)
    {
        _epoch++; _binding = null; _latest = null; _world = null; _self = null;
        var cancellation = _loading; _loading = null; cancellation?.Cancel();
        DropHeld(); RetireMobileBootstrapBinding(); Phase = "hidden";
        if (notify && !_exiting) Changed?.Invoke(Phase, "");
    }
    private void DropHeld()
    {
        DropMobileBootstrapActors();
        if (!_mobileMode)
        {
        ClearCombatTestEquipment();
        ClearCombatTestVisual();
        ClearCombatTestActors();
        _npcAudio?.StopNpcInteraction();
        ClearStaticTransfers();
        _pathMovement?.Invalidate("view_retired");DetachPathMovement(); ClearPathAuthorityRecovery();_pathPresentationBinding=null;_pathResetCursor=null;_pathFatalPose=null;
        ClearActiveSkill();
        ClearStarterTraining(); ClearNoviceHunting();
        }
        _player = null; _map = null; _camera = null; _others.Clear(); _npcs.Clear();
        if (_held is not null) { ReleaseScene(_held); _held = null; ReleasedScenes++; }
    }
    private static void ForgetMeshes(Node node)
    {
        if (node is MeshInstance3D mesh) SourceRenderOrder.Forget(mesh);
        foreach (Node child in node.GetChildren()) ForgetMeshes(child);
    }
    private static void ReleaseScene(Node3D node)
    {
        if (!GodotObject.IsInstanceValid(node)) return;
        node.Visible = false; ForgetMeshes(node); node.GetParent()?.RemoveChild(node); node.QueueFree();
    }
    public override void _ExitTree()
    { _exiting = true; ForgetMeshes(this); Clear(false); if (_activeLoads == 0) _serial.Dispose(); }
    private void FinishActorForTest(ActorView? candidate, bool entered, ObjGuid guid, MobileActorLoad pending) {

            if (candidate is not null) ReleaseScene(candidate);
            if (_mobileActorLoads.TryGetValue(guid, out var current) && ReferenceEquals(current, pending)) _mobileActorLoads.Remove(guid);
            if (entered) _serial.Release();
            pending.Cancellation.Dispose(); _activeLoads--;
            if (_exiting && _activeLoads == 0) _serial.Dispose();
        
}
}
