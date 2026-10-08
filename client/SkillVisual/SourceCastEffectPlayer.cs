using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual;

/// <summary>Presentation-only cast adapter. Main-thread API. Factories must return a fresh detached
/// known-supported asset, never a substitute for an unresolved source resource. No gameplay IDs.
/// No shared timers: each request owns its delay, root lifetime, transform and cancellation.</summary>
public partial class SourceCastEffectPlayer : Node
{
    // Nonzero scale is admitted only when the registry proves no EffectInstance component-scale
    // work is needed (absent component or m_UseSelfScale=true). Other component paths stay closed.
    public sealed record Asset(Func<Node3D> Create, double RootLifetimeSeconds, bool DependencyClosed = true,
        bool RootOnlyScaleVerified = false, Vector3? SourceRootScale = null);
    // Source pose is sampled at load finish, independently of the captured socket position.
    // Values are Unity source coordinates, BEFORE LocatableController.AmendQuat.
    public sealed record Pose(Quaternion UnityRotationReal, Vector3 UnityDirectionReal);
    public sealed record Actor(Node3D Root, Func<string?, Node3D?> ResolveSocket, Func<Pose>? ReadSourcePose = null);
    private sealed class Instance
    {
        public required long Cast;
        public required SourceCastEffectBinding Binding;
        public required Actor Self;
        public required Actor Bound;
        public required Node3D Socket;
        public required Vector3 CapturedPosition;
        public required Asset Asset;
        public required SourceCastEffectPlayer Player;
        public void OnOwnerExit() => Player.Cancel(Cast);
        public Node3D? Visual;
        public double Age;
        public double LiveAge;
        public Vector3 LocalScale;
    }
    private readonly Dictionary<string, Asset> _assets = new(StringComparer.Ordinal);
    private readonly List<Instance> _active = new();
    private readonly HashSet<long> _receipts = new();
    private readonly HashSet<long> _cancelled = new();
    private long _epoch;
    private bool _enabled;
    public bool AutomaticAdvance { get; set; } = true;
    public string Diagnostic { get; private set; } = "inactive";
    public int ActiveCount => _active.Count;
    public Node3D[] Visuals => _active.Where(x => x.Visual is not null).Select(x => x.Visual!).ToArray();
    public void Register(string name, Asset asset)
    {
        // This unresolved live emitter may not be overridden with an invented primitive.
        if (name == "sfx_sl_skr3001_sf") throw new InvalidOperationException("unresolved_mesh:" + SourceCastEffectBinding.MissingSkill34Mesh);
        if (string.IsNullOrWhiteSpace(name) || !double.IsFinite(asset.RootLifetimeSeconds) || asset.RootLifetimeSeconds <= 0)
            throw new ArgumentException("bounded_asset_required");
        _assets.Add(name, asset);
    }
    public bool Activate(long epoch)
    {
        if (epoch <= _epoch) return Reject("stale_context");
        Invalidate(); _epoch = epoch; _enabled = true; _receipts.Clear(); _cancelled.Clear(); return true;
    }
    public bool PlayBeforeAnimation(long epoch, long cast, IReadOnlyList<SourceCastEffectBinding> bindings,
        Actor self, Actor? target, Action playAnimation, int comboIndex = 0)
    {
        if (!_enabled || epoch != _epoch) return Reject("stale_context");
        if (cast <= 0 || _cancelled.Contains(cast) || _receipts.Contains(cast)) return Reject("replayed_or_cancelled_cast");
        if (_receipts.Count >= 4096 || _active.Count + bindings.Count > 32 || bindings.Count == 0) return Reject("capacity_or_empty");
        var pending = new List<Instance>();
        // Preflight every descriptor before any node or animation is created; no partial skill34.
        foreach (var b in bindings)
        {
            if (comboIndex < 0 || comboIndex >= b.Names.Length) return Reject("unsupported_combo_index");
            string name = b.Names[comboIndex];
            if (name == "sfx_sl_skr3001_sf") return Reject("unresolved_mesh:" + SourceCastEffectBinding.MissingSkill34Mesh);
            if (!_assets.TryGetValue(name, out var asset) || !asset.DependencyClosed) return Reject("unsupported_asset:" + name);
            if (!SourceCastEffectTransform.Finite(b)) return Reject("invalid_sfx_number");
            if (b.Scale != 0 && !asset.RootOnlyScaleVerified) return Reject("unverified_effect_instance_scale");
            var bound = b.Target == "self" ? self : b.Target is "target" or "targetpos" ? target : null;
            if (bound is null || !Valid(self.Root) || !Valid(bound.Root)) return Reject("missing_actor_or_unsupported_world_target");
            if (SourceCastEffectTransform.NeedsPose(b) && bound.ReadSourcePose is null)
                return Reject("missing_unamended_source_pose");
            var socket = bound.ResolveSocket(b.Socket);
            // Fail closed rather than silently replacing a named socket with a guessed mesh root.
            if (socket is null || !Valid(socket)) return Reject("missing_source_socket");
            pending.Add(new Instance { Cast = cast, Binding = b, Self = self, Bound = bound, Socket = socket,
                CapturedPosition = socket.GlobalPosition, Asset = asset, Player = this });
        }
        _receipts.Add(cast);
        foreach (var p in pending)
        {
            _active.Add(p); p.Self.Root.TreeExiting += p.OnOwnerExit;
            if (p.Bound.Root != p.Self.Root) p.Bound.Root.TreeExiting += p.OnOwnerExit;
            WatchSocket(p, true);
        }
        try
        {
            Advance(0); // zero-delay instantiation and all launch captures precede PlayAnim
            if (!_enabled || epoch != _epoch || _cancelled.Contains(cast)) return false;
            playAnimation(); Diagnostic = "playing"; return true;
        }
        catch { Cancel(cast); throw; }
    }
    public override void _Ready() => ProcessPriority = 25;
    public override void _Process(double delta) { if (AutomaticAdvance) Advance(delta); }
    public void Advance(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0) throw new ArgumentOutOfRangeException(nameof(delta));
        foreach (var p in _active.ToArray())
        {
            if (!_active.Contains(p)) continue;
            if (!Valid(p.Self.Root) || !Valid(p.Bound.Root) || !Valid(p.Socket)) { Cancel(p.Cast); continue; }
            p.Age += delta;
            if (p.Visual is null)
            {
                if (p.Age < p.Binding.DelayMs / 1000d) continue;
                if (p.Binding.DelayTimeGetPos)
                {
                    var current = p.Bound.ResolveSocket(p.Binding.Socket);
                    if (current is null || !Valid(current)) { Cancel(p.Cast); continue; }
                    WatchSocket(p, false); p.Socket = current; WatchSocket(p, true);
                    p.CapturedPosition = current.GlobalPosition;
                }
                try
                {
                    var visual = p.Asset.Create();
                    if (!GodotObject.IsInstanceValid(visual) || visual.GetParent() is not null) throw new InvalidOperationException("fresh_detached_asset_required");
                    if (visual.TopLevel) { visual.QueueFree(); throw new InvalidOperationException("unsupported_top_level_asset"); }
                    if (!_active.Contains(p) || !_enabled) { visual.QueueFree(); continue; }
                    p.Visual = visual;
                    (p.Binding.Follow ? p.Socket : GetParent()).AddChild(visual);
                    if (!_active.Contains(p) || !_enabled) continue;
                    var pose = SourceCastEffectTransform.NeedsPose(p.Binding) ? p.Bound.ReadSourcePose!() : null;
                    if (!_active.Contains(p) || !_enabled) continue;
                    p.LocalScale = p.Binding.Scale == 0 ? SourceCastEffectTransform.ReadFactoryScale(visual, p.Asset.SourceRootScale) : Vector3.One * p.Binding.Scale;
                    SourceCastEffectTransform.Apply(visual, p.Binding, p.CapturedPosition, pose, p.LocalScale);
                    foreach (var mesh in Descendants(visual).OfType<MeshInstance3D>())
                        SourceRenderOrder.Track(mesh, 8, SourceCastEffectBinding.SortingOrder, 3000, -mesh.GlobalPosition.Z, boundsCenter: true);
                    // Source lifetime begins in OnSfxLoadFinish / EffectInstance.OnEnable,
                    // not at the scheduled delay deadline when a frame overshoots it.
                    p.LiveAge = 0;
                }
                catch { Cancel(p.Cast); Diagnostic = "asset_instantiation_failed"; throw; }
            }
            else p.LiveAge += delta;
            if (!Valid(p.Visual!)) { Retire(p); continue; }
            double duration = p.Binding.DurationMs == 0 ? p.Asset.RootLifetimeSeconds : Math.Min(p.Asset.RootLifetimeSeconds, p.Binding.DurationMs / 1000d);
            if (p.LiveAge >= duration) { Retire(p); continue; }
            if (p.Binding.NoRotation)
            {
                try { SourceCastEffectTransform.SetWorldRotation(p.Visual!, Basis.Identity, p.LocalScale); }
                catch { Cancel(p.Cast); Diagnostic = "unsupported_parent_transform"; throw; }
            }
        }
    }
    public void Cancel(long cast)
    {
        if (_cancelled.Count >= 4096) { Invalidate(); return; }
        _cancelled.Add(cast);
        foreach (var p in _active.Where(p => p.Cast == cast).ToArray()) Retire(p);
    }
    public void Invalidate() { foreach (var p in _active.ToArray()) Retire(p); _enabled = false; }
    private void Retire(Instance p)
    {
        if (!_active.Remove(p)) return;
        WatchSocket(p, false);
        if (GodotObject.IsInstanceValid(p.Self.Root)) p.Self.Root.TreeExiting -= p.OnOwnerExit;
        if (p.Bound.Root != p.Self.Root && GodotObject.IsInstanceValid(p.Bound.Root)) p.Bound.Root.TreeExiting -= p.OnOwnerExit;
        if (p.Visual is { } v && GodotObject.IsInstanceValid(v))
        {
            foreach (var mesh in Descendants(v).OfType<MeshInstance3D>()) SourceRenderOrder.Forget(mesh);
            v.Visible = false; v.QueueFree();
        }
    }
    private static void WatchSocket(Instance p, bool subscribe)
    {
        if (!GodotObject.IsInstanceValid(p.Socket) || p.Socket == p.Self.Root || p.Socket == p.Bound.Root) return;
        if (subscribe) p.Socket.TreeExiting += p.OnOwnerExit;
        else p.Socket.TreeExiting -= p.OnOwnerExit;
    }
    private static IEnumerable<Node> Descendants(Node n) { yield return n; foreach (Node child in n.GetChildren()) foreach (var d in Descendants(child)) yield return d; }
    private static bool Valid(Node n) => GodotObject.IsInstanceValid(n) && n.IsInsideTree() && !n.IsQueuedForDeletion();
    private bool Reject(string reason) { Diagnostic = reason; return false; }
    public override void _ExitTree() => Invalidate();
}
