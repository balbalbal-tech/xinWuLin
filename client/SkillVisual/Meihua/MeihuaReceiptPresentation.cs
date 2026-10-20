using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Meihua;

// These are existing controller/scope/creation objects, not IDs guessed from an
// animation. The caller must already have admitted the real 188/176/197 receipt.
public sealed record MeihuaVisualIdentity(object Session, object Scope, object TargetCreation,
    uint CasterId, uint TargetId, long CastSequence, uint Serial);

// Dedicated source2374/11063 adapter. No local clock, curve, particle, audio or
// callback can apply damage or Recovery. Public catalog/ordinary-Host wiring is
// a separate integration step and is deliberately not asserted by this class.
public partial class MeihuaReceiptPresentation : Node
{
    private sealed class Tail(long owner, ActorView target, Func<bool> current)
    {
        internal readonly long Owner = owner;
        internal readonly ActorView Target = target;
        internal readonly Func<bool> Current = current;
        internal LuohanMeshImpact? Impact;
        internal AudioStreamPlayer? Sound;
    }
    private MeihuaVisualIdentity? _identity;
    private ActorView? _caster;
    private ZhanmoSourceAnimation? _action;
    private ZhanmoSourceData? _source;
    private LuohanSourceData? _sharedHit;
    private readonly List<Tail> _tails = [];
    private long _highWater, _lastEvent;
    private int _phase;
    private bool _damageConsumed;
    public bool AutomaticAdvance { get; set; } = true;
    public bool Active { get; private set; }
    public int ActionCount { get; private set; }
    public int HitCount { get; private set; }
    public int HitSoundCount { get; private set; }
    public int CurrentTailCount => _tails.Count;
    public string Diagnostic { get; private set; } = "inactive";
    public ZhanmoSourceAnimation? ActionForInspection => _action;

    public bool BindAccepted188(MeihuaVisualIdentity identity, ActorView caster)
    {
        if (identity is null || identity.Session is null || identity.Scope is null ||
            identity.TargetCreation is null || identity.CasterId == 0 || identity.TargetId == 0 ||
            identity.CasterId == identity.TargetId || identity.CastSequence <= _highWater ||
            identity.Serial == 0 || !Valid(caster) || caster.Dead ||
            caster.EntityId != identity.CasterId || caster.ModelPath != ZhanmoSourceData.MaleModelPath)
            return Reject("meihua_invalid_accepted188");
        bool differentScope = _identity is { } old &&
            (!ReferenceEquals(old.Session, identity.Session) || !ReferenceEquals(old.Scope, identity.Scope) ||
                !ReferenceEquals(_caster, caster));
        if (differentScope) Retire();
        else if (Active) CancelCurrent();
        _identity = identity; _caster = caster; _highWater = identity.CastSequence;
        _lastEvent = 0; _phase = 188; _damageConsumed = false; Active = true;
        Diagnostic = "accepted188_no_predicted_visual"; return true;
    }
    private bool Matches(MeihuaVisualIdentity identity) =>
        Active && _identity is { } current && current == identity &&
        ReferenceEquals(current.Session, identity.Session) &&
        ReferenceEquals(current.Scope, identity.Scope) &&
        ReferenceEquals(current.TargetCreation, identity.TargetCreation) &&
        Valid(_caster) && !_caster!.Dead && _caster.EntityId == current.CasterId;
    public bool Observe(MeihuaVisualIdentity identity, long eventSequence, int opcode, bool cancelled = false)
    {
        if (!Matches(identity) || eventSequence <= _lastEvent || eventSequence <= 0)
            return Reject("meihua_stale_receipt");
        if (opcode == 197)
        {
            if (!cancelled && _phase != 195) return Reject("meihua_out_of_order197");
            _lastEvent = eventSequence; Active = false; StopAction();
            if (cancelled) ReleaseCast(identity.CastSequence);
            Diagnostic = cancelled ? "actual197_cancelled_all_owned" : "actual197_normal_preserves_confirmed_tails";
            return true;
        }
        if (cancelled || (opcode, _phase) is not ((193, 188) or (194, 193) or (195, 194)))
            return Reject("meihua_out_of_order_stage");
        _lastEvent = eventSequence; _phase = opcode;
        if (opcode == 193)
        {
            try
            {
                _source ??= MeihuaPresentationProfile.Load();
                if (!_caster!.TryReserveZhanmoAnimationOwner(out long lease))
                    throw new InvalidOperationException("meihua_actor_animation_lease");
                _action = new ZhanmoSourceAnimation { AutomaticAdvance = false };
                _caster.AddChild(_action);
                if (!_action.Initialize(_caster, _source, lease))
                    throw new InvalidDataException("meihua_original123_track_binding");
                ActionCount++;
            }
            catch (Exception error)
            {
                StopAction();
                Diagnostic = "meihua_original_action_unavailable:" + error.Message;
                return false; // The receipt remains consumed; never replay it.
            }
        }
        Diagnostic = opcode switch
        {
            193 => "actual193_original_skill_sl_3004_123tracks",
            194 => "actual194_original_channel_sound_empty",
            _ => "actual195_original_Go_empty_no_local_damage_or_Recovery"
        };
        return true;
    }
    public bool ObserveDamage176(MeihuaVisualIdentity identity, long eventSequence, bool hit, long amount,
        ActorView target, Func<bool> sameTargetCreation)
    {
        if (!Matches(identity) || _phase != 195 || eventSequence <= _lastEvent || _damageConsumed ||
            eventSequence <= 0 || amount < 0 || !Valid(target) || ReferenceEquals(target, _caster) ||
            sameTargetCreation is null || !sameTargetCreation() ||
            target.EntityId != identity.TargetId || target.ModelPath != HumanoidImpactTargets.Model)
            return Reject("meihua_invalid_actual176");
        // A lethal target may already be projected dead. Current creation proof,
        // not positive target HP, admits the last actual hit's presentation.
        _lastEvent = eventSequence; _damageConsumed = true;
        if (!hit || amount == 0) { Diagnostic = "actual176_miss_or_zero_consumed_silently"; return false; }
        if (_tails.Count >= 32) return Reject("meihua_visual_capacity");
        var tail = new Tail(identity.CastSequence, target, sameTargetCreation); _tails.Add(tail);
        bool shown = false;
        try
        {
            // Both original casts name exactly sfx_sl_skr3003_hit. Only the
            // existing original mesh/material/timeline are reused, never the
            // Luohan action, damage, state, receipt identity or spell name.
            _sharedHit ??= LuohanSourceData.Load();
            tail.Impact = new LuohanMeshImpact
            { AutomaticAdvance = false, Placement = LuohanImpactPlacement.Humanoid };
            AddChild(tail.Impact); tail.Impact.Initialize(_sharedHit, target, true);
            HitCount++; shown = true;
        }
        catch (Exception error)
        {
            tail.Impact?.Stop(); tail.Impact = null;
            GD.PushWarning("meihua_original_shared_hit_unavailable:" + error.Message);
        }
        try
        {
            var bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                MeihuaPresentationProfile.DamageSoundPath, default, 32_768);
            var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ??
                throw new InvalidDataException("meihua_original_wtq_decode");
            var sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" };
            AddChild(sound); tail.Sound = sound;
            sound.Finished += () => { if (Valid(sound)) sound.QueueFree(); };
            sound.Play(); HitSoundCount++; shown = true;
        }
        catch (Exception error) { GD.PushWarning("meihua_original_wtq_unavailable:" + error.Message); }
        Diagnostic = "actual176_original_shared_sfx_sl_skr3003_hit_and_NEW_single_wtq_selection";
        return shown;
    }
    public override void _Process(double delta) { if (AutomaticAdvance) Advance(delta); }
    public void Advance(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0 || delta > 60) throw new ArgumentOutOfRangeException(nameof(delta));
        if (_caster is not null && (!Valid(_caster) || _caster.Dead)) { Retire(); return; }
        if (Valid(_action) && !_action!.Finished) _action.Advance(delta);
        foreach (var tail in _tails.ToArray())
        {
            if (!Valid(tail.Target) || !tail.Current()) { Release(tail); continue; }
            if (Valid(tail.Impact) && !tail.Impact!.Finished) tail.Impact.Advance(delta);
            if ((!Valid(tail.Impact) || tail.Impact!.Finished) && !Valid(tail.Sound)) Release(tail);
        }
    }
    private void StopAction()
    {
        if (GodotObject.IsInstanceValid(_action)) _action!.Stop();
        _action = null;
    }
    private void Release(Tail tail)
    {
        _tails.Remove(tail);
        if (GodotObject.IsInstanceValid(tail.Impact)) tail.Impact!.Stop();
        if (GodotObject.IsInstanceValid(tail.Sound))
        { tail.Sound!.Stop(); if (!tail.Sound.IsQueuedForDeletion()) tail.Sound.QueueFree(); }
        tail.Impact = null; tail.Sound = null;
    }
    private void ReleaseCast(long cast)
    { foreach (var tail in _tails.Where(x => x.Owner == cast).ToArray()) Release(tail); }
    private void CancelCurrent()
    {
        Active = false; StopAction();
        if (_identity is { } current) ReleaseCast(current.CastSequence);
    }
    public void Retire()
    {
        CancelCurrent();
        foreach (var tail in _tails.ToArray()) Release(tail);
        _identity = null; _caster = null; Diagnostic = "scope_retired";
        // The sequence high-water is intentionally retained for stale rebinding.
    }
    private bool Reject(string reason) { Diagnostic = reason; return false; }
    private static bool Valid(GodotObject? value) => value is Node n &&
        GodotObject.IsInstanceValid(n) && n.IsInsideTree() && !n.IsQueuedForDeletion();
    public override void _ExitTree() => Retire();
}
