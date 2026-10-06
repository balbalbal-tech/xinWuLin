using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW anchored encounter presentation. Neither these anchors nor player1011 are
// recovered GS target positions/models. No display movement is sent to the host.
// A target model is created only after the host names its actual owned entity.
internal partial class WantedCombatView : Node3D
{
    internal const string PresentationContract = "NEW-anchored-owned-wanted-encounter-player1011-provisional-v1";
    internal event Action<string, string>? Changed;
    internal event Action<string>? ReplayChanged;
    internal Func<CancellationToken, Task>? BeforeBuild, BeforePublish;
    internal Func<string, CancellationToken, Task>? VerifyOverride;
    private readonly SemaphoreSlim _serial = new(1, 1);
    private CancellationTokenSource? _loading;
    private long _generation, _lastEventSequence;
    private bool _exiting;
    private uint _characterId;
    private Node3D? _held;
    private ActorView? _player;
    private readonly Dictionary<(long Id, long Generation), ActorView> _targets = [];
    private WantedCombatSnapshot? _snapshot;
    private WantedCombatEventView[] _exchange = [];
    private int _index, _step;
    private double _remaining;
    internal string Phase { get; private set; } = "hidden";
    internal bool IsReady => !_exiting && Phase == "ready" && _held?.Visible == true;
    internal bool Replaying { get; private set; }
    internal int ActiveLoads { get; private set; }
    internal int CreatedScenes { get; private set; }
    internal int ReleasedScenes { get; private set; }
    internal ActorView? Player => _player;
    internal IReadOnlyDictionary<(long Id, long Generation), ActorView> Targets => _targets;
    internal WantedCombatSnapshot? Snapshot => _snapshot;
    internal IReadOnlyDictionary<string, double> ClipLengths { get; private set; } = new Dictionary<string, double>();

    internal void Bind(uint characterId)
    {
        if (_exiting) return;
        Clear(false); _characterId = characterId; long generation = _generation;
        var cancellation = new CancellationTokenSource(); _loading = cancellation;
        Phase = "loading"; ActiveLoads++;
        string project = ProjectSettings.GlobalizePath("res://");
        try { Changed?.Invoke(Phase, "正在核验原角色素材；目标外观为NEW临时映射"); }
        finally { _ = Load(generation, project, cancellation); }
    }
    private bool Current(long generation) => !_exiting && generation == _generation && IsInsideTree();
    private async Task Load(long generation, string project, CancellationTokenSource cancellation)
    {
        Node3D? candidate = null; bool entered = false;
        try
        {
            var stop = cancellation.Token; await _serial.WaitAsync(stop); entered = true;
            await (VerifyOverride?.Invoke(project, stop) ?? Task.Run(() => TrainingAssets.Verify(project, stop), stop));
            if (BeforeBuild is { } before) await before(stop);
            stop.ThrowIfCancellationRequested(); if (!Current(generation)) return;
            candidate = new Node3D { Name = "NewWantedEncounterCandidate", Visible = false }; AddChild(candidate); CreatedScenes++;
            candidate.AddChild(new WorldEnvironment { Environment = new Godot.Environment {
                BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("15252b"),
                AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
            candidate.AddChild(new SourceRenderOrder());
            // Neutral background only: no claim of original terrain or traversable floor.
            var camera = new Camera3D { Name = "NewWantedEncounterCamera", Projection = Camera3D.ProjectionType.Orthogonal,
                Size = 6.5f, Near = .001f, Far = 30, RotationDegrees = new(-90, 0, 0), Position = new(0, 14, -.3f), Current = false };
            candidate.AddChild(camera);
            if (BeforePublish is { } publish) await publish(stop);
            stop.ThrowIfCancellationRequested(); if (!Current(generation)) return;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            stop.ThrowIfCancellationRequested(); if (!Current(generation)) return;
            _held = candidate; candidate = null; _held.Name = "HeldNewWantedEncounter";
            _held.Visible = true; camera.Current = true; Phase = "ready";
            SyncActors(); ApplyFinalPose();
            Changed?.Invoke(Phase, "NEW固定展示位置与临时player1011外观；不是GS坐标投影或原NPC模型对应");
        }
        catch (OperationCanceledException) { }
        catch (Exception error)
        {
            if (Current(generation))
            {
                CancelReplay(); DropHeld(); Phase = "failed";
                Changed?.Invoke(Phase, "目标展示加载失败，已清理旧模型。HP与任务仍以服务器快照为准。");
                GD.Print("WANTED_COMBAT_PRESENTATION_FAILED " + error.GetType().Name);
            }
        }
        finally
        {
            if (candidate is not null) { if (GodotObject.IsInstanceValid(candidate)) ReleaseScene(candidate); ReleasedScenes++; }
            if (entered) _serial.Release();
            if (ReferenceEquals(_loading, cancellation)) _loading = null;
            cancellation.Dispose(); ActiveLoads--;
            if (_exiting && ActiveLoads == 0) _serial.Dispose();
        }
    }
    private ActorView MakeActor(uint displayId, string label, float x, float heading)
    {
        var actor = new ActorView(); _held!.AddChild(actor);
        actor.Initialize(displayId, "", TrainingAssets.Model, Colors.White, nativePresentation: true);
        actor.Name = label;
        actor.UpdateState(new(x, 0, .3f), false, false, snap: true);
        actor.SetSourceScale(1.5f); actor.SetSourceHeading(heading); actor.PlayTrainingClip("idle");
        if (actor.SourceMeshCount != 4) throw new InvalidDataException("wanted_combat_original_mesh_closure");
        var lengths = new Dictionary<string, double>();
        foreach (string clip in new[] { "idle", "attack", "hurt", "death" }) lengths[clip] = actor.TrainingClipLength(clip);
        ClipLengths = lengths; return actor;
    }
    private void SyncActors()
    {
        if (!IsReady) return;
        if (_snapshot?.Player is null) ReleaseActor(ref _player);
        else _player ??= MakeActor(_characterId, "KnownPlayerNewAnchor", -.9f, 270);
        var entities = (_snapshot?.Entities ?? []).Where(entity => entity.Status is not ("expired" or "despawned")).ToArray();
        var known = entities.Select(entity => (entity.EntityId, entity.EntityGeneration)).ToHashSet();
        foreach (var stale in _targets.Keys.Where(key => !known.Contains(key)).ToArray())
        { var actor = _targets[stale]; ReleaseScene(actor); _targets.Remove(stale); }
        int index = 0;
        foreach (var entity in entities.OrderBy(entity => entity.Kind == "main" ? 0 : 1).ThenBy(entity => entity.EntityId))
        {
            var key = (entity.EntityId, entity.EntityGeneration);
            if (!_targets.ContainsKey(key))
            {
                // IDs are the host-owned positive int32 world IDs. These are
                // NEW object identities, not recovered GS slots.
                var actor = MakeActor(checked((uint)entity.EntityId), "OwnedTarget_" + entity.EntityId + "_" + entity.EntityGeneration,
                    .65f + index % 3 * .95f, 90);
                actor.UpdateState(new(.65f + index % 3 * .95f, 0, .3f + index / 3 * 1.25f), false, false, snap: true);
                _targets.Add(key, actor);
            }
            index++;
        }
    }
    internal void Apply(WantedCombatSnapshot? snapshot, IReadOnlyList<WantedCombatEventView> events, bool replay)
    {
        try { ApplyChecked(snapshot, events, replay); }
        catch (Exception error)
        {
            CancelReplay(); DropHeld(); Phase = "failed";
            Changed?.Invoke(Phase, "目标展示更新失败，已清理模型；服务器HP保持不变");
            GD.Print("WANTED_COMBAT_PRESENTATION_FAILED " + error.GetType().Name);
        }
    }
    private void ApplyChecked(WantedCombatSnapshot? snapshot, IReadOnlyList<WantedCombatEventView> events, bool replay)
    {
        bool replaced = _snapshot?.ProfileGeneration != snapshot?.ProfileGeneration;
        if (replaced || !replay) CancelReplay();
        if (replaced)
        {
            _lastEventSequence = 0;
            foreach (var actor in _targets.Values) ReleaseScene(actor);
            _targets.Clear(); ReleaseActor(ref _player);
        }
        _snapshot = snapshot;
        var fresh = events.Where(entry => entry.Sequence > _lastEventSequence).OrderBy(entry => entry.Sequence).ToArray();
        _lastEventSequence = Math.Max(_lastEventSequence, snapshot?.LastEventSequence ?? 0);
        if (!IsReady) return;
        SyncActors();
        if (!replay || _player is null) { CancelReplay(); ApplyFinalPose(); return; }
        var strikes = fresh.Where(entry => entry.Kind is ("attack" or "miss") &&
            _targets.ContainsKey((entry.EntityId, entry.EntityGeneration)) &&
            (entry.Actor == "player" && entry.Target == "target" || entry.Actor == "target" && entry.Target == "player")).ToArray();
        if (Replaying)
        {
            // SyncActors can retire any future combatant in the backlog, not
            // only the one whose clip is currently playing. Abandon the stale
            // cosmetic suffix as soon as its full entity identity disappears.
            if (_exchange.Skip(_index).Any(entry => !_targets.ContainsKey((entry.EntityId, entry.EntityGeneration))))
            { CancelReplay(); ReplayChanged?.Invoke("目标已更新，动作展示已同步最新服务器状态"); return; }
                // Authoritative updates do not restart an in-flight source
                // clip. A bounded cosmetic backlog may fast-forward to the
                // already displayed authoritative state; gameplay never waits.
                if (_exchange.Length - _index + strikes.Length > 64)
                { CancelReplay(); ApplyFinalPose(); ReplayChanged?.Invoke("动作事件密集，展示已同步最新服务器状态"); return; }
                _exchange = _exchange.Skip(_index).Concat(strikes).ToArray(); _index = 0; return;
        }
        if (strikes.Length == 0) { ApplyFinalPose(); return; }
        _exchange = strikes.TakeLast(64).ToArray();
        _index = _step = 0; _remaining = 0; Replaying = true;
        _player.PlayTrainingClip("idle");
        foreach (var key in _exchange.Select(entry => (entry.EntityId, entry.EntityGeneration)).Distinct()) _targets[key].PlayTrainingClip("idle");
        AdvanceReplay();
    }
    internal void CancelReplay()
    { Replaying = false; _exchange = []; _index = _step = 0; _remaining = 0; ApplyFinalPose(); }
    private void ApplyFinalPose()
    {
        if (!IsReady) return;
        if (_player is not null && (_snapshot?.Player?.Hp != 0 || _player.CurrentClip != "death"))
            _player.PlayTrainingClip(_snapshot?.Player?.Hp == 0 ? "death" : "idle");
        foreach (var entity in _snapshot?.Entities ?? [])
            if (_targets.TryGetValue((entity.EntityId, entity.EntityGeneration), out var actor) &&
                (entity.Hp != 0 || actor.CurrentClip != "death")) actor.PlayTrainingClip(entity.Hp == 0 ? "death" : "idle");
    }
    public override void _Process(double delta)
    {
        if (!Replaying || !IsReady) return;
        _remaining -= delta; if (_remaining <= 0) AdvanceReplay();
    }
    private void AdvanceReplay()
    {
        if (_index >= _exchange.Length)
        {
            CancelReplay(); SyncActors(); ApplyFinalPose(); ReplayChanged?.Invoke("动作回放结束；HP始终为服务器当前值"); return;
        }
        var hit = _exchange[_index];
        if (_player is null || !_targets.TryGetValue((hit.EntityId, hit.EntityGeneration), out var entity))
        { CancelReplay(); ReplayChanged?.Invoke("目标已更新，动作展示已同步最新服务器状态"); return; }
        var attacker = hit.Actor == "player" ? _player! : entity;
        var target = hit.Target == "player" ? _player! : entity;
        if (_step == 0)
        {
            attacker.PlayTrainingClip("attack"); _remaining = attacker.TrainingClipLength("attack"); _step = 1;
            ReplayChanged?.Invoke("回放服务器已结算的攻击 #" + hit.Sequence);
        }
        else if (_step == 1)
        {
            attacker.PlayTrainingClip("idle");
            if (hit.Hit) { target.PlayTrainingClip("hurt"); _remaining = target.TrainingClipLength("hurt"); } else _remaining = .15;
            _step = 2;
        }
        else if (_step == 2 && hit.HpAfter == 0 && hit.Hit)
        { target.PlayTrainingClip("death"); _remaining = target.TrainingClipLength("death"); _step = 3; }
        else { if (hit.HpAfter > 0) target.PlayTrainingClip("idle"); _index++; _step = 0; AdvanceReplay(); }
    }
    internal void Clear(bool notify = true)
    {
        _generation++; var old = _loading; _loading = null; old?.Cancel(); CancelReplay(); _snapshot = null;
        _lastEventSequence = 0; DropHeld(); Phase = "hidden"; ClipLengths = new Dictionary<string, double>();
        if (notify && !_exiting) Changed?.Invoke(Phase, "");
    }
    private static void ReleaseActor(ref ActorView? actor)
    { var held = actor; actor = null; if (held is not null && GodotObject.IsInstanceValid(held)) ReleaseScene(held); }
    private void DropHeld()
    {
        var held = _held; _held = null; _player = null; _targets.Clear();
        if (held is not null && GodotObject.IsInstanceValid(held)) { ReleaseScene(held); ReleasedScenes++; }
    }
    private static void ForgetMeshes(Node node)
    { if (node is MeshInstance3D mesh) SourceRenderOrder.Forget(mesh); foreach (Node child in node.GetChildren()) ForgetMeshes(child); }
    private static void ReleaseScene(Node3D node)
    { node.Visible = false; ForgetMeshes(node); node.GetParent()?.RemoveChild(node); node.QueueFree(); }
    public override void _ExitTree()
    { _exiting = true; ForgetMeshes(this); Clear(false); if (ActiveLoads == 0) _serial.Dispose(); }
}
