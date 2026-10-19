using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

namespace Jianxia2.Client.Business;

// A local render token, not a protocol generation. The facade UUID prevents a
// replacement connection whose numeric scope happens to match from publishing.
internal sealed record MobileBootstrapViewBinding(Guid FacadeId, long ConnectionGeneration,
    long ScopeEpoch, ObjGuid HeroGuid, InstGuid InstanceGuid, long ViewEpoch);

internal partial class AdventureView
{
    private MobileMotionPresentation? _mobileMotion;
    private bool _mobileMode, _mobileGeometryReady, _mobileNpcSeen;
    private MobileMapPresentation? _mobileMap;
    private MobileBootstrapSnapshot? _mobileSnapshot;
    private MobileBootstrapViewBinding? _mobileBinding;
    private readonly Dictionary<ObjGuid, ActorView> _mobileActors = [];
    private readonly Dictionary<ObjGuid, object> _mobileActorCreations = [];
    private readonly Dictionary<ObjGuid, MobileActorLoad> _mobileActorLoads = [];
    private sealed record MobileActorLoad(CancellationTokenSource Cancellation, object Projection);

    internal event Action<MobileBootstrapViewBinding>? MobileGeometryLoaded;
    internal MobileBootstrapViewBinding? MobileBinding => _mobileBinding;
    internal bool GeometryReady => _mobileMode && _mobileGeometryReady && !_exiting &&
        Phase == "ready" && _held is { Visible: true } && _map is not null && _camera is not null;
    internal bool HeroReady => GeometryReady && _mobileBinding is { } key &&
        _mobileActors.TryGetValue(key.HeroGuid, out var hero) && ReferenceEquals(hero, _player);
    internal int MobileActorCount => _mobileActors.Count;
    internal string MobileNpcStatus => !_mobileMode ? "absent" :
        _mobileActors.Keys.Any(guid => guid != _mobileBinding?.HeroGuid) ? "rendered" :
        _mobileActorLoads.Keys.Any(guid => guid != _mobileBinding?.HeroGuid) ? "loading" :
        _mobileNpcSeen ? "removed" : "absent";
    internal bool MobileReadyFor(MobileBootstrapViewBinding binding) => GeometryReady && MobileCurrent(binding);

    // Called only with the facade's committed immutable projection, after Pump.
    // This view has no socket, receive queue, packet decoder or request sender.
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
            try { Changed?.Invoke(Phase, map.ResourceMapId == 10025 ? "正在载入泉州原场景…可按 Esc 返回角色列表" : $"正在载入场景{map.ResourceMapId}…可按 Esc 返回角色列表"); }
            finally { _ = LoadMobileGeometry(_mobileBinding, map, project, cancellation); }
            return;
        }
        _mobileSnapshot = snapshot;
        if (GeometryReady) ReconcileMobileActors();
    }

    private MobileBootstrapViewBinding? _mobilePortalBinding;
    internal void ApplyMobileWalkPortal(bool enabled)
    {
        if (!enabled || !_mobileGeometryReady || _mobileBinding is not { } binding ||
            _mobileMap is not { } map || !MobileCurrent(binding) || _held is null || _map is null)
        {
            if (_mobilePortalBinding is not null) { ClearStaticTransfers(); _mobilePortalBinding = null; }
            return;
        }
        if (_mobilePortalBinding == binding) return; // No per-frame label recreation.
        ClearStaticTransfers();
        var portal = MobileWalkPortal.ForMap(map.InstanceGuid.MapId);
        var layer = new Jianxia2.Client.Business.StaticTransfer.StaticTransferLayer { Name = "MobileWalkPortalSourceLabel" };
        _held.AddChild(layer); _staticTransfers = layer;
        layer.MountWalkPortal(portal.SpawnId, portal.Name,
            _map.RenderActorPosition(new Vec3((float)portal.X, 0, (float)portal.Z)),
            Jianxia2.Client.UI.SourceFonts.Load(TrainingAssets.Font));
        _mobilePortalBinding = binding;
    }

    private bool MobileCurrent(MobileBootstrapViewBinding binding) => !_exiting && _mobileMode &&
        _epoch == binding.ViewEpoch && _mobileBinding == binding && _mobileMap is { } map &&
        map.FacadeId == binding.FacadeId && map.ConnectionGeneration == binding.ConnectionGeneration &&
        map.ScopeEpoch == binding.ScopeEpoch && map.HeroGuid == binding.HeroGuid && map.InstanceGuid == binding.InstanceGuid;

    private async Task LoadMobileGeometry(MobileBootstrapViewBinding binding, MobileMapPresentation map,
        string project, CancellationTokenSource cancellation)
    {
        Node3D? candidate = null; bool entered = false;
        var stage = MobileGeometryStage.Wait;
        int entryThread = System.Environment.CurrentManagedThreadId;
        try
        {
            var stop = cancellation.Token;
            await _serial.WaitAsync(stop); entered = true;
            stage = MobileGeometryStage.Verify;
            string path = await Task.Run(() => MobileBootstrapAssets.VerifyGeometry(project, stop, map.Definition), stop);
            stage = MobileGeometryStage.BeforeBuild;
            if (BeforeBuild is { } before) await before(stop);
            stop.ThrowIfCancellationRequested(); if (!MobileCurrent(binding)) return;
            stage = MobileGeometryStage.Build;
            candidate = new Node3D { Name = "MobileBootstrapCandidate", Visible = false };
            AddChild(candidate); CreatedScenes++;
            candidate.AddChild(new WorldEnvironment { Environment = new Godot.Environment {
                BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("203c3c"),
                AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
            var geometry = new MapLoader(); candidate.AddChild(geometry);
            stage = MobileGeometryStage.MapLoad; geometry.LoadMap(path);
            stage = MobileGeometryStage.GeometryIdentity;
            if (geometry.MapId != map.ResourceMapId || geometry.BatchCount <= 0)
                throw new InvalidDataException("mobile_geometry_identity");
            stage = MobileGeometryStage.Camera;
            var camera = new Camera3D { Name = "MobileBootstrapCamera", Projection = Camera3D.ProjectionType.Orthogonal,
                Size = 7, Near = .001f, Far = 20.001f, RotationDegrees = new(-90, 0, 0), Current = false };
            candidate.AddChild(camera);
            Vector3 focus = geometry.RenderActorPosition(MobilePosition(map.LoadPosition));
            camera.Position = new(focus.X, focus.Y + 14.001f, focus.Z);
            stage = MobileGeometryStage.BeforePublish;
            if (BeforePublish is { } pending) await pending(stop);
            stop.ThrowIfCancellationRequested(); if (!MobileCurrent(binding) || !IsInsideTree()) return;
            stage = MobileGeometryStage.AwaitFrame;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            stop.ThrowIfCancellationRequested(); if (!MobileCurrent(binding)) return;
            stage = MobileGeometryStage.Publish;
            _held = candidate; candidate = null; _map = geometry; _camera = camera;
            _held.Name = "MobileBootstrapMap" + map.ResourceMapId; _held.Visible = true; camera.Current = true;
            _mobileGeometryReady = true; Phase = "ready";
            // The only geometry completion site. No Hero or NPC exists yet and
            // no legacy World, movement state or NPC receipt gates this event.
            stage = MobileGeometryStage.GeometryEvent;
            MobileGeometryLoaded?.Invoke(binding);
            if (!MobileCurrent(binding)) return; // completion may synchronously retire this owner
            stage = MobileGeometryStage.ChangedEvent;
            Changed?.Invoke(Phase, map.ResourceMapId == 10025 ? "泉州场景已载入，等待服务器进入确认" : $"场景{map.ResourceMapId}已载入，等待服务器进入确认");
            stage = MobileGeometryStage.Reconcile;
            ReconcileMobileActors();
        }
        catch (OperationCanceledException) { }
        catch (Exception error)
        {
            if (MobileCurrent(binding))
                GD.Print(MobileGeometryDiagnostic(stage, error, binding.ViewEpoch, map.ResourceMapId, entryThread));
            FailMobilePresentation(binding, "mobile_geometry_failed", error);
        }
        finally
        {
            if (candidate is not null) { ReleaseScene(candidate); ReleasedScenes++; }
            if (entered) _serial.Release();
            if (ReferenceEquals(_loading, cancellation)) _loading = null;
            cancellation.Dispose(); _activeLoads--;
            if (_exiting && _activeLoads == 0) _serial.Dispose();
        }
    }

    // These diagnostics never include an exception's arbitrary message/body, full
    // filesystem paths, protocol data or account fields. Unknown text is withheld.
    internal enum MobileGeometryStage
    { Wait, Verify, BeforeBuild, Build, MapLoad, GeometryIdentity, Camera, BeforePublish, AwaitFrame, Publish, GeometryEvent, ChangedEvent, Reconcile }
    internal static string MobileGeometryDiagnostic(MobileGeometryStage stage, Exception error, long epoch, uint mapId, int entryThread)
    {
        string message = error.Message;
        string reason = message switch
        {
            "Unsupported converted-map schema" => "unsupported_converted_map_schema",
            "ordinary_geometry_not_ready" or "ordinary_scope_binding_invalid" or "ordinary_adapter_already_attached" or
            "ordinary_scope_not_attached" or "mobile_presentation_not_enabled" or "mobile_geometry_identity" or
            "mobile_map_identity" or "mobile_map_texture_path" or "mobile_map_resource_budget" or "mobile_map_resource_closure" or
            "mobile_render_position_nonfinite" or "source_ground_owner_unavailable" => message,
            _ when message.StartsWith("PNG decode failed: ", StringComparison.Ordinal) => "map_png_decode_failed",
            _ when message.StartsWith("Map texture is missing from export: ", StringComparison.Ordinal) => "map_export_texture_missing",
            _ when message.StartsWith("The requested operation requires an element of type ", StringComparison.Ordinal) => "json_element_kind_mismatch",
            _ => "unclassified_message_withheld"
        };
        static string Token(string? value) => new((value ?? "unknown").Take(180)
            .Select(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '.' or '+' or '<' or '>' or '`' ? c : '_').ToArray());
        var frames = new System.Diagnostics.StackTrace(error, true).GetFrames() ?? [];
        string locations = string.Join(";", frames.Take(8).Select(frame =>
        {
            var method = frame.GetMethod();
            return Token(method?.DeclaringType?.FullName) + "." + Token(method?.Name) + ":" +
                Token(Path.GetFileName(frame.GetFileName())) + ":" + frame.GetFileLineNumber();
        }));
        if (locations.Length == 0) locations = "unavailable";
        return $"MOBILE_GEOMETRY_DIAGNOSTIC stage={stage} kind={Token(error.GetType().Name)} reason={reason} epoch={epoch} map={mapId} entry_thread={entryThread} current_thread={System.Environment.CurrentManagedThreadId} context={Token(SynchronizationContext.Current?.GetType().FullName)} locations={locations}";
    }

    private void ReconcileMobileActors()
    {
        if (!GeometryReady || _mobileBinding is not { } binding || _mobileSnapshot is not { } snapshot) return;
        var live = new HashSet<ObjGuid>();
        // Entered is committed only by42. The Hero projection is committed only
        // by82 for that exact full HeroGuid and instance.44 never creates it.
        if (snapshot.Entered)
        {
            if (snapshot.Hero is { } hero) live.Add(hero.Guid);
            foreach (var npc in snapshot.Npcs.Values) live.Add(npc.Guid);
        }
        foreach (var guid in _mobileActorLoads.Keys.Where(guid => !live.Contains(guid) || !snapshot.ContainsCreation(guid, _mobileActorLoads[guid].Projection)).ToArray())
        { var old = _mobileActorLoads[guid]; _mobileActorLoads.Remove(guid); old.Cancellation.Cancel(); }
        foreach (var guid in _mobileActors.Keys.Where(guid => !live.Contains(guid) || !_mobileActorCreations.TryGetValue(guid, out var creation) || !snapshot.ContainsCreation(guid, creation)).ToArray())
        {
            var actor = _mobileActors[guid]; _mobileActors.Remove(guid); _mobileActorCreations.Remove(guid);
            if (ReferenceEquals(actor, _player)) _player = null;
            ReleaseScene(actor);
        }
        if (!snapshot.Entered) return;
        if (snapshot.Hero is { } player) EnsureMobileActor(binding, player.Guid, player);
        foreach (var npc in snapshot.Npcs.Values)
        { _mobileNpcSeen = true; EnsureMobileActor(binding, npc.Guid, npc); }
        SyncMobileNames(binding, snapshot);
    }

    private void SyncMobileNames(MobileBootstrapViewBinding binding, MobileBootstrapSnapshot snapshot)
    {
        if (!MobileCurrent(binding) || !snapshot.Entered) return;
        foreach (var (guid, actor) in _mobileActors)
        {
            if (!_mobileActorCreations.TryGetValue(guid, out var creation) || !snapshot.ContainsCreation(guid, creation)) continue;
            var label = actor.GetChildren().OfType<Label3D>().FirstOrDefault();
            string name = snapshot.CurrentName(guid);
            if (label is not null && label.Text != name) label.Text = name;
        }
    }

    private void EnsureMobileActor(MobileBootstrapViewBinding binding, ObjGuid guid, object projection)
    {
        if (_mobileActors.ContainsKey(guid) || _mobileActorLoads.ContainsKey(guid)) return;
        var pending = new MobileActorLoad(new CancellationTokenSource(), projection);
        _mobileActorLoads.Add(guid, pending); _activeLoads++;
        _ = LoadMobileActor(binding, guid, pending, ProjectSettings.GlobalizePath("res://"));
    }

    private bool MobileActorCurrent(MobileBootstrapViewBinding binding, ObjGuid guid, MobileActorLoad pending) =>
        MobileCurrent(binding) && GeometryReady && _mobileActorLoads.TryGetValue(guid, out var current) &&
        ReferenceEquals(current, pending) && _mobileSnapshot is { Entered: true } snapshot &&
        (pending.Projection is not MobileHeroPresentation || guid == binding.HeroGuid) &&
        snapshot.ContainsCreation(guid, pending.Projection);

    private async Task LoadMobileActor(MobileBootstrapViewBinding binding, ObjGuid guid, MobileActorLoad pending, string project)
    {
        ActorView? candidate = null; bool entered = false;
        try
        {
            var stop = pending.Cancellation.Token;
            await _serial.WaitAsync(stop); entered = true;
            bool hero = pending.Projection is MobileHeroPresentation;
            var closure = await Task.Run(() => MobileBootstrapAssets.VerifyActor(project, hero, stop, femaleHero: pending.Projection is MobileHeroPresentation { AppearanceId: 10212, Gender: "female" }), stop);
            stop.ThrowIfCancellationRequested(); if (!MobileActorCurrent(binding, guid, pending)) return;
            candidate = new ActorView { Visible = false }; _held!.AddChild(candidate);
            if (pending.Projection is MobileHeroPresentation player)
            {
                candidate.Initialize(player.Guid.Uid, player.Name, AdventureAvatarAssets.Model(player.AppearanceId, player.Gender), Colors.White, nativePresentation: true);
                candidate.UpdateState(_map!.RenderActorPosition(MobilePosition(player.Position)), moving: false, dead: MobileHeroRenderedDead(player), snap: true);
                candidate.SetSourceHeading(player.HeadingDegrees); // explicitly NEW static Godot display facing
                AddName(candidate, player.Name, Colors.White);
            }
            else if (pending.Projection is MobileNpcPresentation npc)
            {
                candidate.Initialize(npc.Guid.Uid, npc.Name, MobileBootstrapAssets.NpcModel, Colors.LightGreen, nativePresentation: true);
                candidate.SetSourceProps(null, new NativeModelState { ModelId = 3035,
                    ResourceName = "wea_npc_10040_spear", ModelPath = MobileBootstrapAssets.SpearModel });
                candidate.UpdateState(_map!.RenderActorPosition(MobilePosition(npc.Position)), moving: false, dead: false, snap: true);
                candidate.SetSourceHeading(npc.HeadingDegrees); candidate.SetSourceScale(npc.ModelScale);
                AddName(candidate, npc.Name, Colors.LightGreen);
            }
            else throw new InvalidDataException("mobile_actor_projection_type");
            // ActorView's legacy EntityId remains UID, but scene and cache identity
            // use all64 bits so type/server collisions cannot alias one another.
            candidate.Name = "MobileActor_" + guid.Raw.ToString("x16");
            MobileBootstrapAssets.VerifyLoaded(candidate, closure);
            if (!IsInsideTree()) return;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            stop.ThrowIfCancellationRequested(); if (!MobileActorCurrent(binding, guid, pending)) return;
            _mobileActors.Add(guid, candidate); _mobileActorCreations.Add(guid, pending.Projection); candidate.Visible = true;
            if (hero) _player = candidate;
            candidate = null;
            if (_mobileSnapshot is { } currentNames) SyncMobileNames(binding, currentNames);
            ProcessMobileCamera();
        }
        catch (OperationCanceledException) { }
        catch (Exception error)
        {
            // An obsolete asset task may fail without observing cancellation.
            // Only the still-current creation may fail this map presentation.
            if (MobileActorCurrent(binding, guid, pending))
                FailMobilePresentation(binding, "mobile_actor_failed", error);
        }
        finally
        {
            if (candidate is not null) ReleaseScene(candidate);
            if (_mobileActorLoads.TryGetValue(guid, out var current) && ReferenceEquals(current, pending)) _mobileActorLoads.Remove(guid);
            if (entered) _serial.Release();
            pending.Cancellation.Dispose(); _activeLoads--;
            if (_exiting && _activeLoads == 0) _serial.Dispose();
        }
    }

    private static Vec3 MobilePosition(Vector3f position)
    {
        if (!float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z))
            throw new InvalidDataException("mobile_render_position_nonfinite");
        return new(position.X, position.Y, position.Z);
    }
    internal bool TryMobileDestination(Vector2 screen, out Vec3 destination)
    {
        destination = default;
        if (!HeroReady || _camera is null) return false;
        Vector3 origin = _camera.ProjectRayOrigin(screen), direction = _camera.ProjectRayNormal(screen);
        if (Math.Abs(direction.Y) < .000001f) return false;
        float distance = -origin.Y / direction.Y;
        if (!float.IsFinite(distance) || distance < 0) return false;
        Vector3 hit = origin + direction * distance;
        destination = new(hit.X, 0, -hit.Z); // undo renderer reflection exactly once
        return float.IsFinite(hit.X) && float.IsFinite(hit.Z);
    }
    internal void ApplyMobileMotion(MobileMotionPresentation? motion)
    {
        _mobileMotion = motion;
        if (motion is null || !HeroReady || _player is null || _map is null || _mobileSnapshot?.Hero is not { } hero) return;
        _player.ConfigureDirectSourceLocomotion();
        _player.UpdateState(_map.RenderActorPosition(MobilePosition(motion.Position)), motion.Moving && !MobileHeroRenderedDead(hero), MobileHeroRenderedDead(hero), snap: true);
        _player.SetMobileMotionHeading(Mathf.RadToDeg(Mathf.Atan2(motion.Direction.X, motion.Direction.Z)), motion.Moving && !MobileHeroRenderedDead(hero));
    }
    private void ProcessMobileCamera()
    {
        if (!HeroReady || _player is null || _camera is null) return;
        ApplyMobileMotion(_mobileMotion);
        SyncMobileSelfHealth();
        Vector3 focus = _player.Position;
        _camera.Position = new(focus.X, focus.Y + 14.001f, focus.Z);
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
        DetachOrdinaryObjects();
        _mobilePortalBinding = null;
        _mobileGeometryReady = false;
        foreach (var pending in _mobileActorLoads.Values) pending.Cancellation.Cancel();
        _mobileActorLoads.Clear(); _mobileActors.Clear(); _mobileActorCreations.Clear();
    }
    private void RetireMobileBootstrapBinding()
    {
        ClearMobileHeroLife();
        _mobileMotion = null; _mobileMode = false; _mobileMap = null; _mobileSnapshot = null; _mobileBinding = null; _mobileNpcSeen = false;
    }
}
