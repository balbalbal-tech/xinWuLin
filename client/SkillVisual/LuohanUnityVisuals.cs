using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual;

public readonly record struct SkillVisualFence(uint CharacterId, long SelectionEpoch, long LifecycleRevision);

/// <summary>Opt-in presentation seam for an already validated server event. No timers infer a
/// hit, no HP values enter this class, and no GS35/Unity11069 identity is asserted by this module.
/// The caller owns authority validation and supplies a monotonic local selection epoch.</summary>
public partial class LuohanUnityVisuals : Node
{
    private sealed record Active(long Cast, ActorView Caster, ActorView? Target, Node Node)
    { public Action? OwnerExit { get; set; } }
    private readonly List<Active> _active = new();
    private readonly HashSet<(long Cast, long Event, uint Actor, string Phase)> _seen = new();
    private readonly HashSet<long> _cancelled = new();
    private LuohanSourceData? _data;
    public int HitSoundCount { get; private set; }
    private SkillVisualFence _fence;
    private bool _enabled;
    private long _highestEpoch;
    public const int MaximumEventsPerContext = 4096;
    public const int MaximumActiveVisuals = 32;
    public bool AutomaticAdvance { get; set; } = true;
    // NEW world compositor dispatch of original EffectInstance.RestOrder values.
    public bool ApplyWorldOrderCompatibility { get; set; }
    public LuohanImpactPlacement ImpactPlacement { get; set; } = LuohanImpactPlacement.Raw;
    public string Diagnostic { get; private set; } = "inactive";
    public int ActiveCount { get { Prune(); return _active.Count; } }
    public int AcceptedEventCount => _seen.Count;
    public SkillVisualFence CurrentFence => _fence;
    public bool Activate(SkillVisualFence fence)
    {
        if (fence.CharacterId == 0 || fence.SelectionEpoch <= 0 || fence.LifecycleRevision < 0 || fence.SelectionEpoch < _highestEpoch)
            return Reject("stale_or_invalid_context");
        if (fence.SelectionEpoch == _highestEpoch)
        {
            if (!_enabled || fence.CharacterId != _fence.CharacterId || fence.LifecycleRevision < _fence.LifecycleRevision) return Reject("retired_context");
            if (fence == _fence) return true;
        }
        ClearActive(); _seen.Clear(); _cancelled.Clear();
        _fence = fence; _highestEpoch = fence.SelectionEpoch; _enabled = true; Diagnostic = "ready"; return true;
    }
    public bool PlayChant(SkillVisualFence fence, long castId, long eventId, ActorView caster)
    {
        if (!Admit(fence, castId, eventId, caster, "Chant")) return false;
        LuohanSourceAnimation? animation = null;
        try
        {
            _data ??= LuohanSourceData.Load();
            animation = new LuohanSourceAnimation { AutomaticAdvance = false }; caster.AddChild(animation);
            if (!animation.Initialize(caster, _data)) { animation.QueueFree(); return Reject("unsupported_original_actor_clip_binding"); }
            _active.Add(new Active(castId, caster, null, animation));
            _seen.Add((castId, eventId, caster.EntityId, "Chant")); Diagnostic = "original_unity_chant_playing"; return true;
        }
        catch (Exception error)
        {
            if (animation is not null && GodotObject.IsInstanceValid(animation)) animation.Stop();
            return Reject("source_animation_failed:" + error.Message);
        }
    }
    public bool PlayImpact(SkillVisualFence fence, long castId, long eventId, ActorView caster, ActorView target)
    {
        // The mesh and its sound reserve capacity together; no half-admitted hit.
        if (!Admit(fence, castId, eventId, target, "Hurt", 2) || !Valid(caster)) return false;
        LuohanMeshImpact? impact = null;
        AudioStreamPlayer? sound = null;
        try
        {
            _data ??= LuohanSourceData.Load();
            // Preserve the published path-based asset policy: source hashes belong
            // to offline provenance tests, not runtime content gates.
            var stream = AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                "SkillVisual/Source/lhq.ogg", CancellationToken.None, 20_000))
                ?? throw new InvalidDataException("luohan_original_hit_sound_decode");
            impact = new LuohanMeshImpact { AutomaticAdvance = false, Placement = ImpactPlacement }; AddChild(impact); impact.Initialize(_data, target, ApplyWorldOrderCompatibility);
            // HealthComponent.OnNetDamage invokes the skill catalog for nonzero
            // damage. This port's existing paired Hurt ingress owns that one play.
            // Listener-local Master output is a bounded NEW mixer adaptation.
            sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" };
            AddChild(sound);
            var finishedSound = sound;
            sound.Finished += () => finishedSound.QueueFree();
            sound.Play();
            // Watch the full impact lifetime, not the shorter original sound.
            // A stale callback cannot cancel another context or replacement record.
            Active? impactOwner = null;
            Action ownerExit = () =>
            {
                if (_fence == fence && _active.Any(item => ReferenceEquals(item, impactOwner))) CancelCast(castId);
            };
            impactOwner = new Active(castId, caster, target, impact) { OwnerExit = ownerExit };
            _active.Add(impactOwner);
            _active.Add(new Active(castId, caster, target, sound));
            caster.TreeExiting += ownerExit;
            if (target != caster) target.TreeExiting += ownerExit;
            HitSoundCount++;
            _seen.Add((castId, eventId, target.EntityId, "Hurt")); Diagnostic = "original_unity_hurt_playing"; return true;
        }
        catch (Exception error)
        {
            if (impact is not null && GodotObject.IsInstanceValid(impact)) impact.Stop();
            if (sound is not null && GodotObject.IsInstanceValid(sound)) { sound.Stop(); sound.QueueFree(); }
            return Reject("source_effect_failed:" + error.Message);
        }
    }
    private bool Admit(SkillVisualFence fence, long cast, long eventId, ActorView actor, string phase, int requiredNodes = 1)
    {
        Diagnostic = ""; Prune();
        if (!_enabled || fence != _fence) return Reject("stale_context");
        if (cast <= 0 || eventId <= 0 || !Valid(actor)) return Reject("invalid_event_actor");
        if (_cancelled.Contains(cast)) return Reject("cancelled_cast");
        if (_seen.Contains((cast, eventId, actor.EntityId, phase))) return Reject("duplicate_event");
        // Never evict receipts and let a late duplicate replay. A new selected context resets this bound.
        if (_seen.Count >= MaximumEventsPerContext || _active.Count + requiredNodes > MaximumActiveVisuals) return Reject("visual_capacity");
        return true;
    }
    public override void _Ready() => ProcessPriority = 25;
    public override void _Process(double delta) { if (AutomaticAdvance) Advance(delta); }
    public void Advance(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0) throw new ArgumentOutOfRangeException(nameof(delta));
        foreach (var item in _active.ToArray())
        {
            if (!Valid(item.Caster) || (item.Target is not null && !Valid(item.Target))) { CancelCast(item.Cast); continue; }
            if (!GodotObject.IsInstanceValid(item.Node)) continue;
            if (item.Node is LuohanSourceAnimation animation) animation.Advance(delta);
            if (item.Node is LuohanMeshImpact impact) impact.Advance(delta);
        }
        Prune();
    }
    public void CancelCast(long castId)
    {
        if (castId <= 0) return;
        if (_cancelled.Count >= MaximumEventsPerContext) { Invalidate(); return; }
        _cancelled.Add(castId);
        foreach (var item in _active.Where(a => a.Cast == castId).ToArray()) Stop(item);
        Prune();
    }
    // NEW test-result seam: a server PlayerDeath receipt retires only this
    // cast's original caster sampler; its already-confirmed impact may finish.
    internal void RetireChant(long castId)
    {
        foreach (var item in _active.Where(a => a.Cast == castId && a.Node is LuohanSourceAnimation).ToArray()) Stop(item);
        Prune();
    }
    public void Despawn(ActorView actor)
    {
        foreach (var item in _active.Where(a => a.Caster == actor || a.Target == actor).ToArray()) CancelCast(item.Cast);
    }
    /// <summary>Logout, disconnect, menu replacement, profile change or actor generation retirement.
    /// Reactivation requires a strictly newer selection epoch; an old Changed cannot unlock it.</summary>
    public void Invalidate() { ClearActive(); _enabled = false; Diagnostic = "retired_context"; }
    private void ClearActive() { foreach (var item in _active) Stop(item); _active.Clear(); }
    private static void Unwatch(Active item)
    {
        if (item.OwnerExit is not { } exit) return;
        item.OwnerExit = null; // Stop and Prune can both retire the same record.
        if (GodotObject.IsInstanceValid(item.Caster)) item.Caster.TreeExiting -= exit;
        if (item.Target is { } target && target != item.Caster && GodotObject.IsInstanceValid(target)) target.TreeExiting -= exit;
    }
    private static void Stop(Active item)
    {
        Unwatch(item);
        var node = item.Node;
        if (!GodotObject.IsInstanceValid(node)) return;
        if (node is AudioStreamPlayer audio) { audio.Stop(); audio.QueueFree(); }
        if (node is LuohanMeshImpact impact) impact.Stop();
        if (node is LuohanSourceAnimation animation) animation.Stop();
    }
    private void Prune()
    {
        foreach (var item in _active.Where(a => !GodotObject.IsInstanceValid(a.Node) || a.Node.IsQueuedForDeletion()
            || a.Node is LuohanMeshImpact { Finished: true } || a.Node is LuohanSourceAnimation { Finished: true }).ToArray())
        { Unwatch(item); _active.Remove(item); }
    }
    private static bool Valid(ActorView actor) => GodotObject.IsInstanceValid(actor) && actor.IsInsideTree() && !actor.IsQueuedForDeletion();
    private bool Reject(string reason) { Diagnostic = reason; return false; }
    public override void _ExitTree() { Invalidate(); _data = null; }
}
