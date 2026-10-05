using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Main-thread owner of a finite, presentation-only scene. No networking or
// gameplay position writes live here. Every asynchronous result has an owner.
internal partial class StationView : Node3D
{
    internal event Action<string, string>? Changed;
    internal Func<CancellationToken, Task>? BeforeBuild;
    internal Func<CancellationToken, Task>? BeforePublish;
    internal Func<string, CancellationToken, Task<StationAssets>>? VerifyOverride;
    private sealed record Binding(long Authentication, uint Character, int Generation, string Station, string Hash);
    private Binding? _binding;
    private long _generation;
    private CancellationTokenSource? _loading;
    private readonly SemaphoreSlim _serial = new(1, 1);
    private int _activeLoads;
    private bool _exiting;
    private Node3D? _held;
    private ActorView? _npc;
    private Camera3D? _camera;
    internal string Phase { get; private set; } = "hidden";
    internal bool IsReady => !_exiting && Phase == "ready" && _held is not null && _held.Visible;
    internal int ActiveLoads => _activeLoads;
    internal int CreatedScenes { get; private set; }
    internal int ReleasedScenes { get; private set; }
    internal uint Character => _binding?.Character ?? 0;
    internal Vector2? NpcScreenPoint => NpcBounds()?.GetCenter();

    internal void Bind(BusinessActorState state, long authentication)
    {
        if (_exiting) return;
        if (!StationAssets.Eligible(state))
        {
            bool hadView = _binding is not null || Phase != "hidden";
            Clear(false);
            if (hadView || state.PresentationStation is not null) Changed?.Invoke("hidden", "当前位置没有已验证的站点展示绑定，保留真实业务状态界面");
            return;
        }
        var descriptor = state.PresentationStation!;
        var key = new Binding(authentication, state.CharacterId, state.Generation, descriptor.Id, descriptor.ConfigurationSha256);
        if (_binding == key) return;
        Clear(false); _binding = key; long generation = _generation;
        var cancellation = new CancellationTokenSource(); _loading = cancellation;
        Phase = "loading";
        string project = ProjectSettings.GlobalizePath("res://"); _activeLoads++;
        // Register ownership before callbacks; a synchronous retire may cancel it.
        // Notify before starting a possibly synchronously completing dependency.
        try { Changed?.Invoke("loading", "正在加载原泉州站点素材…可返回或退出取消"); }
        finally { _ = Load(key, generation, project, cancellation); }
    }
    private bool Current(Binding key, long generation) => !_exiting && generation == _generation && _binding == key;
    private async Task Load(Binding key, long generation, string project, CancellationTokenSource cancellation)
    {
        Node3D? candidate = null; bool entered = false;
        try
        {
            var stop = cancellation.Token;
            await _serial.WaitAsync(stop); entered = true;
            StationAssets assets = await (VerifyOverride?.Invoke(project, stop) ?? Task.Run(() => StationAssets.Verify(project, stop), stop));
            if (BeforeBuild is { } before) await before(stop);
            stop.ThrowIfCancellationRequested(); if (!Current(key, generation)) return;
            candidate = new Node3D { Name = "PrivateStationCandidate", Visible = false }; AddChild(candidate); CreatedScenes++;
            candidate.AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("203c3c"), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
            var map = new MapLoader(); candidate.AddChild(map); map.LoadMap(assets.MapPath);
            if (map.MapId != 10025) throw new InvalidDataException("presentation_map_mismatch");
            var point = map.RenderActorPosition(new Vec3(assets.X, assets.Y, assets.Z));
            var camera = new Camera3D { Name = "StationCamera", Projection = Camera3D.ProjectionType.Orthogonal, Size = 7, Near = .001f, Far = 20.001f, RotationDegrees = new(-90, 0, 0), Position = new(point.X, point.Y + 14.001f, point.Z), Current = false }; candidate.AddChild(camera);
            var npc = new ActorView(); candidate.AddChild(npc); npc.Initialize(24860, assets.Title, assets.ModelPath, Colors.LightGreen, nativePresentation: true); npc.UpdateState(point, false, false, snap: true); npc.SetSourceHeading(assets.Heading); npc.SetSourceScale(assets.Scale);
            npc.AddChild(new Label3D { Text = assets.Title, Font = Jianxia2.Client.UI.SourceFonts.Load(StationAssets.SourceFont), FontSize = 36, PixelSize = .007f, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true, Modulate = Colors.LightGreen, OutlineSize = 8, Position = new(0, .08f, -1.12f) });
            if (BeforePublish is { } pending) await pending(stop);
            stop.ThrowIfCancellationRequested(); if (!Current(key, generation) || !IsInsideTree()) return;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            stop.ThrowIfCancellationRequested(); if (!Current(key, generation)) return;
            _held = candidate; candidate = null; _npc = npc; _camera = camera; _held.Name = "HeldStationPresentation";
            _held.Visible = true; camera.Current = true; Phase = "ready";
            Changed?.Invoke(Phase, "泉州 · 李丰收站点展示。可点击NPC交谈；当前未开放移动。");
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            if (Current(key, generation))
            {
                DropHeld(); Phase = "failed";
                Changed?.Invoke(Phase, "原场景展示失败，已清理旧场景和菜单；业务状态保留，可在状态界面继续操作");
                GD.Print("STATION_PRESENTATION_FAILED " + ex.GetType().Name);
            }
        }
        finally
        {
            if (candidate is not null) { if (GodotObject.IsInstanceValid(candidate)) { ReleaseScene(candidate); } ReleasedScenes++; }
            if (entered) _serial.Release();
            if (ReferenceEquals(_loading, cancellation)) _loading = null;
            cancellation.Dispose(); _activeLoads--;
            if (_exiting && _activeLoads == 0) _serial.Dispose();
        }
    }
    internal void Clear(bool notify = true)
    {
        _generation++; _binding = null;
        var cancel = _loading; _loading = null; cancel?.Cancel();
        DropHeld(); Phase = "hidden";
        if (notify && !_exiting) Changed?.Invoke(Phase, "");
    }
    private void DropHeld()
    {
        var held = _held; _held = null; _npc = null; _camera = null;
        if (held is not null && GodotObject.IsInstanceValid(held)) { ReleaseScene(held); ReleasedScenes++; }
    }
    private static void ForgetMeshes(Node node)
    {
        // Explicit ownership cleanup: no later SourceRenderOrder frame is required.
        if (node is MeshInstance3D mesh) SourceRenderOrder.Forget(mesh);
        foreach (Node child in node.GetChildren()) ForgetMeshes(child);
    }
    private static void ReleaseScene(Node3D node)
    { node.Visible = false; ForgetMeshes(node); node.GetParent()?.RemoveChild(node); node.QueueFree(); }
    internal bool HitNpc(Vector2 mouse) => NpcBounds() is Rect2 rect && rect.Grow(10).HasPoint(mouse);
    private Rect2? NpcBounds()
    {
        if (!IsReady || _npc is null || _camera is null) return null;
        Rect2? bounds = null;
        foreach (var mesh in Meshes(_npc))
        {
            var box = mesh.GetAabb();
            for (int n = 0; n < 8; n++)
            {
                Vector3 vertex = box.Position + new Vector3((n & 1) != 0 ? box.Size.X : 0, (n & 2) != 0 ? box.Size.Y : 0, (n & 4) != 0 ? box.Size.Z : 0);
                vertex = mesh.GlobalTransform * vertex; if (_camera.IsPositionBehind(vertex)) continue;
                Vector2 screen = _camera.UnprojectPosition(vertex); bounds = bounds is Rect2 old ? old.Expand(screen) : new Rect2(screen, Vector2.Zero);
            }
        }
        // NEW screen-space pointer affordance, never a GS interaction radius.
        return bounds;
    }
    private static IEnumerable<MeshInstance3D> Meshes(Node node)
    { if (node is MeshInstance3D mesh && mesh.Visible) yield return mesh; foreach (Node child in node.GetChildren()) foreach (var item in Meshes(child)) yield return item; }
    public override void _ExitTree()
    { _exiting = true; ForgetMeshes(this); Clear(false); if (_activeLoads == 0) _serial.Dispose(); }
}
