using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW fixed presentation positions and floor, deliberately unrelated to GS maps.
// Animation is a frame-driven replay of an already-authoritative server exchange;
// it neither owns HP nor leaves timer/tasks behind after navigation.
internal partial class TrainingView : Node3D
{
    internal event Action<string, string>? Changed;
    internal event Action<string>? ReplayChanged;
    internal Func<CancellationToken, Task>? BeforeBuild, BeforePublish;
    internal Func<string, CancellationToken, Task>? VerifyOverride;
    private readonly SemaphoreSlim _serial = new(1, 1);
    private CancellationTokenSource? _loading;
    private long _generation;
    private bool _exiting;
    private Node3D? _held;
    private ActorView? _player, _mirror;
    private TrainingRoundView? _snapshot;
    private TrainingStrikeView[] _exchange = [];
    private int _index, _step;
    private double _remaining;
    internal string Phase { get; private set; } = "hidden";
    internal bool IsReady => !_exiting && Phase == "ready" && _held?.Visible == true;
    internal bool Replaying { get; private set; }
    internal int ActiveLoads { get; private set; }
    internal int CreatedScenes { get; private set; }
    internal int ReleasedScenes { get; private set; }
    internal ActorView? Player => _player;
    internal ActorView? Mirror => _mirror;
    internal IReadOnlyDictionary<string, double> ClipLengths { get; private set; } = new Dictionary<string, double>();

    internal void Bind()
    {
        if (_exiting) return;
        Clear(false); long generation = _generation;
        var cancellation = new CancellationTokenSource(); _loading = cancellation;
        Phase = "loading"; ActiveLoads++;
        string project = ProjectSettings.GlobalizePath("res://");
        try { Changed?.Invoke(Phase, "正在核验并加载原角色素材，可随时返回"); }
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
            candidate = new Node3D { Name = "PrivateTrainingCandidate", Visible = false }; AddChild(candidate); CreatedScenes++;
            candidate.AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("15252b"), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
            candidate.AddChild(new SourceRenderOrder());
            candidate.AddChild(new MeshInstance3D { Name = "NewTrainingFloor", Mesh = new PlaneMesh { Size = new(12, 8) }, Position = new(0, -.025f, 0), MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color("314047"), ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded } });
            var camera = new Camera3D { Name = "TrainingCamera", Projection = Camera3D.ProjectionType.Orthogonal, Size = 6.5f, Near = .001f, Far = 30, RotationDegrees = new(-90, 0, 0), Position = new(0, 14, -.3f), Current = false }; candidate.AddChild(camera);
            ActorView Make(uint id, string label, float x, float heading, Color color)
            {
                var actor = new ActorView(); candidate.AddChild(actor); actor.Initialize(id, label, TrainingAssets.Model, color, nativePresentation: true);
                actor.UpdateState(new(x, 0, .3f), false, false, snap: true); actor.SetSourceScale(1.5f); actor.SetSourceHeading(heading); actor.PlayTrainingClip("idle");
                actor.AddChild(new Label3D { Text = label + "\nNEW测试外观", Font = Jianxia2.Client.UI.SourceFonts.Load(TrainingAssets.Font), FontSize = 29, PixelSize = .0065f, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true, Modulate = color, OutlineSize = 8, Position = new(0, .1f, -1.7f) });
                return actor;
            }
            var player = Make(1, "本人测试角色", .7f, 270, new Color("9cdbc8"));
            var mirror = Make(2, "训练镜像", 3.05f, 90, new Color("f0cc8c"));
            var lengths = new Dictionary<string, double>();
            foreach (string clip in new[] { "idle", "attack", "hurt", "death" })
            { lengths[clip] = player.TrainingClipLength(clip); if (mirror.TrainingClipLength(clip) != lengths[clip]) throw new InvalidDataException("training_actor_clips_differ"); }
            if (BeforePublish is { } publish) await publish(stop);
            stop.ThrowIfCancellationRequested(); if (!Current(generation)) return;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            stop.ThrowIfCancellationRequested(); if (!Current(generation)) return;
            _held = candidate; candidate = null; _held.Name = "HeldTrainingPresentation"; _player = player; _mirror = mirror; ClipLengths = lengths;
            _held.Visible = true; camera.Current = true; Phase = "ready"; ApplyFinalPose();
            Changed?.Invoke(Phase, "NEW训练地板与展示位置 · 原角色素材 · 不代表GS地图或坐标");
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            if (Current(generation))
            {
                CancelReplay(); DropHeld(); Phase = "failed";
                Changed?.Invoke(Phase, "训练展示加载失败，旧场景已清理。请返回后重试；服务器HP未由客户端改变。");
                GD.Print("TRAINING_PRESENTATION_FAILED " + ex.GetType().Name);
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
    internal void Apply(TrainingRoundView? snapshot, bool replay)
    {
        CancelReplay(); _snapshot = snapshot;
        if (!IsReady) return;
        if (!replay || snapshot?.LastExchange.Count is not > 0) { ApplyFinalPose(); return; }
        _exchange = snapshot.LastExchange.ToArray(); _index = _step = 0; _remaining = 0; Replaying = true;
        _player!.PlayTrainingClip("idle"); _mirror!.PlayTrainingClip("idle"); AdvanceReplay();
    }
    internal void CancelReplay()
    { Replaying = false; _exchange = []; _index = _step = 0; _remaining = 0; if (IsReady) ApplyFinalPose(); }
    private void ApplyFinalPose()
    {
        if (!IsReady) return;
        if (_snapshot?.PlayerHp != 0 || _player!.CurrentClip != "death") _player!.PlayTrainingClip(_snapshot?.PlayerHp == 0 ? "death" : "idle");
        if (_snapshot?.MirrorHp != 0 || _mirror!.CurrentClip != "death") _mirror!.PlayTrainingClip(_snapshot?.MirrorHp == 0 ? "death" : "idle");
    }
    public override void _Process(double delta)
    {
        if (!Replaying || !IsReady) return;
        _remaining -= delta;
        if (_remaining <= 0) AdvanceReplay();
    }
    private void AdvanceReplay()
    {
        if (_index >= _exchange.Length)
        {
            CancelReplay(); ApplyFinalPose(); ReplayChanged?.Invoke("动作回放结束；上方HP始终为服务器当前值"); return;
        }
        var hit = _exchange[_index]; var attacker = hit.Attacker == 1 ? _player! : _mirror!; var target = hit.Attacker == 1 ? _mirror! : _player!;
        string who = hit.Attacker == 1 ? "本人测试角色" : "训练镜像";
        if (_step == 0)
        {
            attacker.PlayTrainingClip("attack"); _remaining = attacker.TrainingClipLength("attack"); _step = 1;
            ReplayChanged?.Invoke($"动作回放：{who}出手；服务器已结算本轮HP");
        }
        else if (_step == 1)
        {
            attacker.PlayTrainingClip("idle");
            ReplayChanged?.Invoke($"{who}：{(hit.Hit ? $"命中 · 伤害 {hit.Damage} · 对方HP {hit.HpBefore}→{hit.HpAfter}" : "未命中 · 伤害0")}");
            if (hit.Hit) { target.PlayTrainingClip("hurt"); _remaining = target.TrainingClipLength("hurt"); } else _remaining = .35;
            _step = 2;
        }
        else if (_step == 2 && hit.HpAfter == 0)
        {
            target.PlayTrainingClip("death"); _remaining = target.TrainingClipLength("death"); _step = 3;
        }
        else
        {
            if (hit.HpAfter > 0) target.PlayTrainingClip("idle");
            _index++; _step = 0; AdvanceReplay();
        }
    }
    internal void Clear(bool notify = true)
    {
        _generation++; var old = _loading; _loading = null; old?.Cancel(); CancelReplay(); _snapshot = null;
        DropHeld(); Phase = "hidden"; ClipLengths = new Dictionary<string, double>();
        if (notify && !_exiting) Changed?.Invoke(Phase, "");
    }
    private void DropHeld()
    {
        var held = _held; _held = null; _player = _mirror = null;
        if (held is not null && GodotObject.IsInstanceValid(held)) { ReleaseScene(held); ReleasedScenes++; }
    }
    private static void ForgetMeshes(Node node)
    { if (node is MeshInstance3D mesh) SourceRenderOrder.Forget(mesh); foreach (Node child in node.GetChildren()) ForgetMeshes(child); }
    private static void ReleaseScene(Node3D node)
    { node.Visible = false; ForgetMeshes(node); node.GetParent()?.RemoveChild(node); node.QueueFree(); }
    public override void _ExitTree()
    { _exiting = true; ForgetMeshes(this); Clear(false); if (ActiveLoads == 0) _serial.Dispose(); }
}
