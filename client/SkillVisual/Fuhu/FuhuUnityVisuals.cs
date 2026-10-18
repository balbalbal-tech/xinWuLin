using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Fuhu;

/// <summary>Legacy actual195 or negotiated actual193 starts original curves. Actual positive176 admits damage audio only.
/// NEW finite audio choice uses the exact original bwqC.ogg, without claiming the original randomized catalogue.
/// The original Sprite19-null Hit emitter remains unresolved and produces no substitute FX.</summary>
public partial class FuhuUnityVisuals : Node
{
    private sealed record Active(long Cast, ActorView Caster, ActorView? Target, Node Node)
    { public Action? OwnerExit { get; set; } }
    private readonly List<Active> _active = [];
    private readonly HashSet<(long Cast, long Event, string Phase)> _seen = [];
    private readonly HashSet<long> _cancelled = [];
    private readonly HashSet<long> _chants = [];
    private SkillVisualFence _fence;
    private long _highestEpoch;
    private bool _enabled;
    private FuhuSourceData? _data;
    public string Diagnostic { get; private set; } = "inactive";
    public bool Activate(SkillVisualFence fence)
    {
        if (fence.CharacterId == 0 || fence.SelectionEpoch <= _highestEpoch || fence.LifecycleRevision < 0)
            return Reject("retired_context");
        Invalidate(); _fence = fence; _highestEpoch = fence.SelectionEpoch;
        _seen.Clear(); _cancelled.Clear(); _chants.Clear(); _enabled = true;
        Diagnostic = "ready;" + FuhuSourceData.HitDiagnostic; return true;
    }
    private bool Admit(SkillVisualFence fence, long cast, long sequence, ActorView actor, string phase)
    {
        Prune();
        if (!_enabled || fence != _fence || cast <= 0 || sequence <= 0 || !Valid(actor) ||
            _cancelled.Contains(cast) || _seen.Contains((cast, sequence, phase))) return Reject("stale_or_replayed_event");
        if (_seen.Count >= 4096 || _active.Count >= 32) return Reject("visual_capacity");
        // Consume even an asset-loading failure, never replay an old server event later.
        _seen.Add((cast, sequence, phase)); return true;
    }
    public bool PlayChant(SkillVisualFence fence, long cast, long sequence, ActorView caster, ActorView target)
        => PlayChantCore(fence, cast, sequence, caster, target, allowConfirmedCorpse: false);

    // An already-admitted actual195 belongs to this exact creation. Pump may have
    // projected its later171 before the ordered visual receipts are consumed.
    // Original SpellExhibitionMgr.PlayAnim owns the caster, not the target's life.
    // The AdventureView caller still owns connection/binding and monotonic receipt
    // admission; this narrow path repeats current scope/creation and cast proof.
    internal bool PlayConfirmedChant(SkillVisualFence fence, long cast, long sequence,
        ActorView caster, ActorView target, New_OrdinaryRenderScope scope, MobileCombatPracticeEvent receipt)
    {
        if (!MobileFuhuConfirmedCastAdmission.IsCurrent(scope, receipt, fence.CharacterId,
                fence.LifecycleRevision, cast, sequence, casterDead: !Valid(caster) || caster.Dead) ||
            !Valid(target) || caster.EntityId != receipt.CasterGuid.Uid ||
            target.EntityId != receipt.Target.Guid.Uid || target.ModelPath != HumanoidImpactTargets.Model)
            return Reject("confirmed_cast_owner_unavailable");
        return PlayChantCore(fence, cast, sequence, caster, target, allowConfirmedCorpse: true);
    }
    internal bool PlayConfirmedTimingChant(SkillVisualFence fence, long cast, long sequence,
        ActorView caster, ActorView target, New_OrdinaryRenderScope scope, MobileCombatPracticeEvent receipt)
    {
        if (!MobileFuhuConfirmedCastAdmission.IsCurrentChant(scope, receipt, fence.CharacterId,
                fence.LifecycleRevision, cast, sequence, casterDead: !Valid(caster) || caster.Dead) ||
            !Valid(target) || caster.EntityId != receipt.CasterGuid.Uid ||
            target.EntityId != receipt.Target.Guid.Uid || target.ModelPath != HumanoidImpactTargets.Model)
            return Reject("confirmed_chant_owner_unavailable");
        return PlayChantCore(fence, cast, sequence, caster, target, allowConfirmedCorpse: true);
    }
    internal void CancelConfirmedChant(SkillVisualFence fence, long cast)
    {
        if (!_enabled || fence != _fence || cast <= 0) return;
        Cancel(cast); Diagnostic = "authoritative_pending_cancelled_NEW_adapter";
    }
    private bool PlayChantCore(SkillVisualFence fence, long cast, long sequence, ActorView caster,
        ActorView target, bool allowConfirmedCorpse)
    {
        if (!Valid(target) || target.Dead && !allowConfirmedCorpse ||
            !Admit(fence, cast, sequence, caster, "Chant") || caster.Dead) return false;
        FuhuSourceAnimation? animation = null;
        try
        {
            _chants.Add(cast); _data ??= FuhuSourceData.Load();
            if (!caster.TryReserveFuhuAnimationOwner(out long lease)) return Reject("original_actor_unavailable");
            animation = new FuhuSourceAnimation { AutomaticAdvance = false }; caster.AddChild(animation);
            if (!animation.Initialize(caster, _data, lease))
            { animation.QueueFree(); return Reject("original_tracks_not_bound"); }
            Watch(new Active(cast, caster, target, animation));
            Diagnostic = "original123_tracks;NEW_full_key_endpoint;" + FuhuSourceData.HitDiagnostic;
            return true;
        }
        catch (Exception error)
        {
            if (animation is not null && GodotObject.IsInstanceValid(animation)) animation.Stop();
            return Reject("source_animation_failed:" + error.Message);
        }
    }
    public bool PlayImpact(SkillVisualFence fence, long cast, long sequence, ActorView caster, ActorView target)
    {
        if (!_chants.Contains(cast) || !Valid(caster) || caster.Dead ||
            !Admit(fence, cast, sequence, target, "Hurt")) return false;
        // No emitter is constructed: Shape19's null Sprite does not establish native emission semantics.
        // Source damage audio is admitted independently from the unresolved particle shape.
        AudioStreamPlayer? sound = null;
        try
        {
            if (target.ModelPath != HumanoidImpactTargets.Model)
                return Reject("original_humanoid_target_required");
            // Owner and remote callers reach PlayImpact only for a proved
            // positive176. Reporting does not block the original damage sound.
            OriginalParticleDiagnosticOnce.Process.TryReport(11046, message => GD.PushWarning(message));
            var stream = AudioStreamOggVorbis.LoadFromBuffer(FuhuSourceData.ReadVerified("bwqC.ogg", FuhuSourceData.DamageSoundHash, 20_000))
                ?? throw new InvalidDataException("original_damage_sound_decode");
            sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(sound);
            var current = sound; sound.Finished += () => { if (GodotObject.IsInstanceValid(current)) current.QueueFree(); };
            Watch(new Active(cast, caster, target, sound)); sound.Play();
            Diagnostic = "actual176_NEW_single_original_bwqC_audio;" + FuhuSourceData.HitDiagnostic; return true;
        }
        catch (Exception error)
        {
            if (sound is not null && GodotObject.IsInstanceValid(sound)) { sound.Stop(); sound.QueueFree(); }
            return Reject("source_audio_failed:" + error.Message);
        }
    }
    private void Watch(Active item)
    {
        Action retired = () => { if (_active.Contains(item)) Cancel(item.Cast); };
        item.OwnerExit = retired; item.Caster.TreeExiting += retired;
        if (item.Target is { } target && !ReferenceEquals(target, item.Caster)) target.TreeExiting += retired;
        _active.Add(item);
    }
    private static bool Valid(ActorView actor) => GodotObject.IsInstanceValid(actor) && actor.IsInsideTree() && !actor.IsQueuedForDeletion();
    public override void _Ready() => ProcessPriority = 25;
    public override void _Process(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0) return;
        foreach (var item in _active.ToArray())
        {
            if (!Valid(item.Caster) || item.Target is { } target && !Valid(target)) { Cancel(item.Cast); continue; }
            if (item.Node is FuhuSourceAnimation animation && GodotObject.IsInstanceValid(animation)) animation.Advance(delta);
        }
        Prune();
    }
    private void Cancel(long cast)
    {
        _cancelled.Add(cast);
        foreach (var item in _active.Where(item => item.Cast == cast).ToArray()) { Stop(item); _active.Remove(item); }
    }
    private static void Unwatch(Active item)
    {
        if (item.OwnerExit is not { } exit) return;
        item.OwnerExit = null;
        if (GodotObject.IsInstanceValid(item.Caster)) item.Caster.TreeExiting -= exit;
        if (item.Target is { } target && !ReferenceEquals(target, item.Caster) && GodotObject.IsInstanceValid(target)) target.TreeExiting -= exit;
    }
    private static void Stop(Active item)
    {
        Unwatch(item);
        if (!GodotObject.IsInstanceValid(item.Node)) return;
        if (item.Node is FuhuSourceAnimation animation) animation.Stop();
        if (item.Node is AudioStreamPlayer sound) { sound.Stop(); sound.QueueFree(); }
    }
    private void Prune()
    {
        foreach (var item in _active.Where(item => !GodotObject.IsInstanceValid(item.Node) || item.Node.IsQueuedForDeletion() ||
            item.Node is FuhuSourceAnimation { Finished: true }).ToArray())
        { Unwatch(item); _active.Remove(item); }
    }
    public void Invalidate()
    {
        foreach (var item in _active) Stop(item);
        _active.Clear(); _enabled = false; Diagnostic = "retired_context";
    }
    private bool Reject(string reason) { Diagnostic = reason; return false; }
    public override void _ExitTree() { Invalidate(); _data = null; }
}
