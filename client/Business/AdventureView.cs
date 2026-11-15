using Godot;
using Jianxia2.Client.Business.StaticTransfer;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Original-art view. Snapshots own authority; an explicitly attached, negotiated
// QA path session may own presentation. Input never writes authoritative state.
internal partial class AdventureView : Node3D
{
    // Actors update at priority 0; follow their same-frame rendered transform.
    public AdventureView(){ProcessPriority=100;}
    internal event Action<string, string>? Changed;
    internal Func<CancellationToken, Task>? BeforeBuild { get; set; }
    internal Func<CancellationToken, Task>? BeforePublish { get; set; }
    private sealed record Binding(long Authentication, uint Character, int Generation, string Session, uint Appearance, string Gender, int GsMap, int ClientMap, string Policy, int PolicyVersion, string Navigation, string MapEpoch);
    private Binding? _binding;
    private AdventureMovementState? _latest;
    private AdventureWorldState? _world;
    private AdventurePlayerSummary? _self;
    private readonly Dictionary<uint, (int Generation, ActorView Actor)> _others = [];
    private readonly Dictionary<string, ActorView> _npcs = [];
    private long _epoch;
    private CancellationTokenSource? _loading;
    private readonly SemaphoreSlim _serial = new(1, 1);
    private bool _exiting;
    private int _activeLoads;
    private Node3D? _held;
    private MapLoader? _map;
    private ActorView? _player;
    private Camera3D? _camera;
    private string _adventureDisplayName="";
    internal string Phase { get; private set; } = "hidden";
    internal bool IsReady => !_exiting && Phase == "ready" && _held is { Visible: true };
    internal uint Character => _binding?.Character ?? 0;
    internal int ActiveLoads => _activeLoads;
    internal int CreatedScenes { get; private set; }
    internal int ReleasedScenes { get; private set; }
    internal ActorView? Player => _player;
    internal Vector2? PlayerScreenPoint => IsReady && _camera is not null && _player is not null ? _camera.UnprojectPosition(_player.GlobalPosition) : null;
    internal MapLoader? Map => _map;
    internal long LoadEpoch => _epoch;
    internal bool ReadyFor(AdventureMovementState state, long authentication, string? mapEpoch = null) => IsReady && WorldActorsReady && _binding is { } binding &&
        binding.Authentication == authentication && binding.Character == state.CharacterId && binding.Generation == state.CharacterGeneration &&
        binding.Session == state.Session && binding.GsMap == state.GsMap && binding.ClientMap == state.ClientMap &&
        binding.Policy == state.PolicyId && binding.PolicyVersion == state.PolicyVersion && binding.Navigation == state.NavigationSha256 && (mapEpoch is null || binding.MapEpoch == mapEpoch);
    // Geometry may be shown while waiting for the current World. Map Ready is a
    // stronger barrier: every described NPC and the required travel actors must
    // have been constructed by the real native loader under this view binding.
    private bool WorldActorsReady => _latest is { } movement && _world is { } world &&
        AdventureMapProfiles.Matches(world, movement) && world.Movement is { } observed && observed.Session == movement.Session &&
        world.CharacterId == movement.CharacterId && world.CharacterGeneration == movement.CharacterGeneration &&
        world.Npcs.All(n => _npcs.TryGetValue(n.Key, out var native) && native.NativePresentation && native.SourceMeshCount > 0 &&
            native.ModelPath == "res://assets/characters/" + n.ModelResource + ".gltf") &&
        (movement.GsMap == 100 ? _npcs.ContainsKey(CombatTestWorldContract.RequiredTownNpc(world.CombatTestPolicy)) :
            movement.GsMap == 105 ? CombatTestWorldContract.Enabled(world.CombatTestPolicy) && world.Npcs.Count == 0 && CombatTestActorsReady :
            movement.GsMap == 204 && _npcs.ContainsKey(FactionTravelAssets.ReturnKey) && _npcs.ContainsKey(FactionTravelAssets.XuanciKey));

    internal void Apply(BusinessActorState actor, AdventureMovementState state, long authentication, string mapEpoch = "")
    {
        if (_exiting) return;
        var key = new Binding(authentication, actor.CharacterId, actor.Generation, state.Session, actor.Adventure!.AppearanceId, actor.Adventure.Gender, state.GsMap, state.ClientMap, state.PolicyId, state.PolicyVersion, state.NavigationSha256, mapEpoch);
        if (_binding == key)
        {
            _latest = state; if (_world is null || actor.Adventure!.Revision >= _world.Self.Revision) _self = actor.Adventure; ApplyPosition(); return;
        }
        Clear(false); _binding = key; _latest = state; _self = actor.Adventure; _adventureDisplayName=actor.Name;
        long epoch = _epoch;
        var cancellation = new CancellationTokenSource(); _loading = cancellation;
        Phase = "loading"; _activeLoads++;
        string project = ProjectSettings.GlobalizePath("res://");
        try { Changed?.Invoke(Phase, "正在载入" + AdventureMapProfiles.Find(state.GsMap, state.ClientMap)?.Name + "…可按 Esc 返回角色列表"); }
        finally { _ = Load(key, epoch, actor.Name, project, cancellation); }
    }
    private bool Current(Binding key, long epoch) => !_exiting && _epoch == epoch && _binding == key;
    private async Task Load(Binding key, long epoch, string name, string project, CancellationTokenSource cancellation)
    {
        Node3D? candidate = null; bool entered = false;
        try
        {
            var stop = cancellation.Token;
            await _serial.WaitAsync(stop); entered = true;
            var profile = AdventureMapProfiles.Find(key.GsMap, key.ClientMap) ?? throw new InvalidDataException("adventure_unknown_map");
            if (!AdventureMapProfiles.Matches(key.GsMap, key.ClientMap, key.Policy, key.PolicyVersion, key.Navigation)) throw new InvalidDataException("adventure_profile_mismatch");
            var mapAssets = await Task.Run(() => {
                CombatTestMapSnapshot? combat=key.GsMap==105?CombatTestMapAssets.VerifyMapSnapshot(project,stop):null;
                combat?.RequireNavigation(key.Navigation);
                string path = combat?.MapPath??FactionTravelAssets.VerifyMap(project, profile, stop);
                AdventureAvatarAssets.Verify(project,key.Appearance,key.Gender,stop); AdventureAvatarAssets.Verify(project,1011,"male",stop); AdventureAvatarAssets.Verify(project,10212,"female",stop);
                if (key.GsMap == 100) AdventureNpcAssets.Verify(project, stop);
                FactionTravelAssets.VerifyNpcs(project, key.GsMap, stop);
                return (Path: path, Combat:combat, Transfers: StaticTransferAssets.Load(project, key.GsMap, key.ClientMap, stop));
            }, stop);
            if (BeforeBuild is { } before) await before(stop);
            stop.ThrowIfCancellationRequested(); if (!Current(key, epoch)) return;
            candidate = new Node3D { Name = "AdventureCandidate", Visible = false }; AddChild(candidate); CreatedScenes++;
            candidate.AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("203c3c"), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
            var map = new MapLoader(); candidate.AddChild(map);
            if(mapAssets.Combat is{} combatSnapshot)map.LoadCombatTestMap(mapAssets.Path,combatSnapshot);else map.LoadMap(mapAssets.Path);
            if (map.MapId != key.ClientMap) throw new InvalidDataException("adventure_map_mismatch");
            var player = new ActorView(); candidate.AddChild(player);
            player.Initialize(key.Character, name, AdventureAvatarAssets.Model(key.Appearance,key.Gender), Colors.White, nativePresentation: true);
            AdventureAvatarAssets.VerifyLoaded(player,key.Appearance,key.Gender);
            AddName(player, name, Colors.White);
            var camera = new Camera3D { Name = "AdventureCamera", Projection = Camera3D.ProjectionType.Orthogonal, Size = 7, Near = .001f, Far = 20.001f, RotationDegrees = new(-90, 0, 0), Current = false }; candidate.AddChild(camera);
            if (BeforePublish is { } pending) await pending(stop);
            stop.ThrowIfCancellationRequested(); if (!Current(key, epoch) || !IsInsideTree()) return;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            stop.ThrowIfCancellationRequested(); if (!Current(key, epoch)) return;
            _held = candidate; candidate = null; _map = map; _player = player; _camera = camera;
            MountStaticTransfers(mapAssets.Transfers, key.GsMap, key.ClientMap);
            _held.Name = "AdventureMap" + key.ClientMap; ApplyPosition(snap: true); _held.Visible = true; camera.Current = true; Phase = "ready"; SyncWorldActors(); SyncStarterTraining(); SyncNoviceHunting(); SyncCombatTestActors(); SyncCombatTestEquipment();
            Changed?.Invoke(Phase, profile.Name + " · 点击地面寻路行走；Esc 返回角色列表");
        }
        catch (OperationCanceledException) { }
        catch (Exception error)
        {
            if (Current(key, epoch))
            {
                DropHeld(); Phase = "failed";
                Changed?.Invoke(Phase, (AdventureMapProfiles.Find(key.GsMap, key.ClientMap)?.Name ?? "当前地图") + "原场景加载失败。请重试或按 Esc 返回角色列表");
                GD.Print("ADVENTURE_PRESENTATION_FAILED " + error.GetType().Name + " " + error.Message);
            }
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
    private static void AddName(ActorView actor, string name, Color color) => actor.AddChild(new Label3D
    { Text = name, Font = Jianxia2.Client.UI.SourceFonts.Load(TrainingAssets.Font), FontSize = 25, PixelSize = ActorOverheadHealthBar.SourcePixelSize,
        Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true, RenderPriority = CombatTestWorldContract.NameRenderPriority, OutlineRenderPriority = CombatTestWorldContract.NameOutlineRenderPriority, Modulate = color, OutlineSize = 2, VerticalAlignment = VerticalAlignment.Bottom, Position = ActorOverheadHealthBar.NameAnchor });
    private void ApplyPosition(bool snap = false)
    {
        if (_latest is not { } state || _player is null || _map is null || _camera is null) return;
        SyncOverheadSelfHealth();
        if (HoldPathResetPosition(state)) return;
        _player.ConfigureSnapshotMotion((float)state.Speed);
        _player.UpdateState(_map.RenderActorPosition(state.Position), state.Moving, _self?.Hp <= 0, snap);
        if (snap) { Vector3 focus=ActiveSkillCameraFocus(_player.Position);
            _camera.Position = new(focus.X, focus.Y + 14.001f, focus.Z); }
    }
    internal void ApplyWorld(AdventureWorldState world)
    {
        if (_latest is not { } movement || !AdventureMapProfiles.Matches(world, movement) || world.Movement is not { } observed || observed.Session != movement.Session) return;
        _world = world; _self = world.Self;
        try { ApplyPosition(); SyncWorldActors(); SyncCombatTestActors(); }
        catch (Exception error)
        {
            DropHeld(); Phase = "failed";
            Changed?.Invoke(Phase, "原角色资源加载失败。按 Esc 返回角色列表后重试");
            GD.Print("ADVENTURE_ACTOR_PRESENTATION_FAILED " + error.GetType().Name + " " + error.Message);
        }
    }
    private void SyncWorldActors()
    {
        if (!IsReady || _world is not { } world || _held is null || _map is null) return;
        var live = world.Players.Where(p => p.CharacterId != Character).Select(p => p.CharacterId).ToHashSet();
        foreach (var id in _others.Keys.Where(id => !live.Contains(id)).ToArray())
        { ReleaseScene(_others[id].Actor); _others.Remove(id); }
        foreach (var state in world.Players.Where(p => p.CharacterId != Character))
        {
            if (_others.TryGetValue(state.CharacterId, out var old) && (old.Generation != state.CharacterGeneration || old.Actor.ModelPath != AdventureAvatarAssets.Model(state.AppearanceId,state.Gender)))
            { ReleaseScene(old.Actor); _others.Remove(state.CharacterId); }
            if (!_others.TryGetValue(state.CharacterId, out var shown))
            {
                var actor = new ActorView(); _held.AddChild(actor);
                actor.Initialize(state.CharacterId, state.Name, AdventureAvatarAssets.Model(state.AppearanceId,state.Gender), Colors.White, nativePresentation: true);
                AdventureAvatarAssets.VerifyLoaded(actor,state.AppearanceId,state.Gender);
                AddName(actor, state.Name, Colors.White); shown = (state.CharacterGeneration, actor); _others.Add(state.CharacterId, shown);
            }
            // Remote summaries share the current server movement policy (4); no local speed override.
            shown.Actor.ConfigureSnapshotMotion((float)(_latest?.Speed??4));
            shown.Actor.UpdateState(_map.RenderActorPosition(state.Position), state.Moving, state.Hp <= 0);
            // The admitted World supplies remote HP/maxHp; PositionRevision is not an HP revision.
            shown.Actor.SetOverheadHealth(state.CharacterGeneration, world.Sequence, state.Hp, state.MaxHp);
        }
        var npcKeys = world.Npcs.Select(n => n.Key).ToHashSet(StringComparer.Ordinal);
        foreach (string key in _npcs.Keys.Where(k => !npcKeys.Contains(k)).ToArray()) { ReleaseScene(_npcs[key]); _npcs.Remove(key); }
        foreach (var state in world.Npcs)
        {
            if (!_npcs.TryGetValue(state.Key, out var npc))
            {
                npc = new ActorView(); _held.AddChild(npc);
                uint sourceId = state.Key == CombatTestContract.NpcKey ? CombatTestWorldContract.DisplaySourceId : state.ModelResource switch { "npc_10045" => 24849u, "npc_10069" => 24834u, "npc_10075" => 24859u, "npc_10124" => 24836u, "npc_10088" => 24860u, _ => FactionTravelAssets.SourceSpawnId(state) is > 0 and var travelId ? travelId : StarterTownNpcAssets.IsTownModel(state.ModelResource) ? StarterTownNpcAssets.SourceSpawnId(state) : CityTourNpcAssets.SourceSpawnId(state.ModelResource) };
                npc.Initialize(sourceId, state.Name, "res://assets/characters/" + state.ModelResource + ".gltf", Colors.LightGreen, nativePresentation: true);
                if (state.ModelResource == "npc_10045") npc.SetSourceProps(null, new NativeModelState { ModelId = 3035, ResourceName = "wea_npc_10040_spear", ModelPath = "res://assets/characters/wea_npc_10040_spear.gltf" });
                if (state.ModelResource == "npc_10093") npc.SetSourceProps(null, new NativeModelState { ModelId = 3069, ResourceName = "wea_npc_10093_spear", ModelPath = "res://assets/characters/wea_npc_10093_spear.gltf" });
                AddName(npc, state.Name, Colors.LightGreen); _npcs.Add(state.Key, npc);
            }
            npc.UpdateState(_map.RenderActorPosition(state.Position), false, false, snap: true); npc.SetSourceHeading(state.HeadingDegrees);
        }
    }
    public override void _Process(double delta)
    {
        if (_mobileMode) { RenderOrdinarySparringVisual(); ProcessMobileCamera(); return; }
        if (!IsReady || _camera is null || _player is null) { RenderOrdinarySparringVisual(); return; }
        Vector3 focus=ActiveSkillCameraFocus(_player.Position);
        _camera.Position = new(focus.X, focus.Y + 14.001f, focus.Z);
        UpdateActiveSkillLabelPosition();
        RenderOrdinarySparringVisual();
        ProcessStarterTrainingVisual(delta); ProcessNoviceHuntingVisual(delta);
    }
    internal Vector2? ScreenPoint(Vec3 position) => IsReady && _camera is not null && _map is not null ? _camera.UnprojectPosition(_map.RenderActorPosition(position)) : null;
    internal bool TryDestination(Vector2 screen, out Vec3 destination)
    {
        destination = default;
        if (!IsReady || _camera is null || _map is null) return false;
        Vector3 from = _camera.ProjectRayOrigin(screen), direction = _camera.ProjectRayNormal(screen);
        if (Math.Abs(direction.Y) < .000001f) return false;
        float distance = -from.Y / direction.Y; if (!float.IsFinite(distance) || distance < 0) return false;
        var hit = from + direction * distance;
        destination = new(hit.X, 0, -hit.Z);
        return float.IsFinite(hit.X) && float.IsFinite(hit.Z);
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
        ClearOrdinarySparring();
        DropMobileBootstrapActors();
        ClearStaticTransfers();
        if (!_mobileMode)
        {
        ClearCombatTestEquipment();
        ClearCombatTestVisual();
        ClearCombatTestActors();
        _npcAudio?.StopNpcInteraction();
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
}
