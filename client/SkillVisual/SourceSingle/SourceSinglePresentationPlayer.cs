using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Shared;

namespace Jianxia2.Client.SkillVisual.SourceSingle;

// Finite, compiled-registry-only source presentation. Admission, Saved receipts,
// generations and old/new-controller supersession belong to the adapter. This
// class never calculates damage, mutates HP, or interprets arbitrary FX scripts.
// A failed optional resource is attempted once and cannot cancel the feedback
// clock. GS2336's missing original Hit mesh remains unresolved: no substitute FX.
internal partial class SourceSinglePresentationPlayer : Node
{
    private SourceSinglePresentationProfile? _profile;
    private SourceSingleBodyVariant? _body;
    private ActorView? _caster, _target;
    private Node? _casterParent, _targetParent;
    private uint _casterId, _targetId;
    private string _casterModel = "", _targetModel = "";
    private ZhanmoSourceAnimation? _animation;
    private AudioStreamPlayer? _channelSound, _damageSound;
    private Action? _ownerExit;
    private Action<long>? _feedback, _retired;
    private long _highWater, _animationLease;
    private bool _ownLethalFeedback, _channelHandled, _dispatchingFeedback;
    private ulong _channelStartedAt, _damageStartedAt;
    private double _channelTimeoutMilliseconds, _damageTimeoutMilliseconds;

    internal bool Active { get; private set; }
    internal long CastOwner { get; private set; }
    internal bool FeedbackDue { get; private set; }
    internal double Age { get; private set; }
    internal bool CastPlayed { get; private set; }
    internal bool AnimationActive => Active && Valid(_animation) && !_animation!.Finished;
    internal ZhanmoSourceAnimation? SamplerForInspection => Valid(_animation) ? _animation : null;
    internal string Diagnostic { get; private set; } = "inactive";
    internal string Coverage => _profile?.Coverage ?? "source_single_inactive";
    internal int ActiveNodeCount => AnimationActive ? 1 : 0;
    internal bool ChannelAttempted { get; private set; }
    internal bool DamageAttempted { get; private set; }
    internal bool ChannelSoundPlaying => Valid(_channelSound) && _channelSound!.Playing;
    internal bool DamageSoundPlaying => Valid(_damageSound) && _damageSound!.Playing;
    internal int ChannelSoundCount { get; private set; }
    internal int DamageSoundCount { get; private set; }
    internal int ChannelNaturalFinishCount { get; private set; }
    internal int DamageNaturalFinishCount { get; private set; }
    internal int ChannelTimeoutCount { get; private set; }
    internal int DamageTimeoutCount { get; private set; }

    private static bool Valid(Node? node) => node is not null && GodotObject.IsInstanceValid(node) &&
        !node.IsQueuedForDeletion() && node.IsInsideTree();
    private bool BindingValid => Valid(_caster) && Valid(_target) &&
        ReferenceEquals(_caster!.GetParent(), _casterParent) && ReferenceEquals(_target!.GetParent(), _targetParent) &&
        _caster.EntityId == _casterId && _target.EntityId == _targetId &&
        _caster.ModelPath == _casterModel && _target.ModelPath == _targetModel;
    private bool LifeValid => BindingValid && !_caster!.Dead && (!_target!.Dead || _ownLethalFeedback);
    private double ChannelAt => (_profile!.ChannelOffsetMilliseconds + (double)_body!.ChannelLocalDelayMilliseconds) / 1000d;

    // True means a valid owner/clock was established. CastPlayed independently
    // reports whether every source curve bound; lack of assets is never authority
    // to suppress a Saved target result. Adapter may choose immediate fallback.
    internal bool Begin(long owner, SourceSinglePresentationProfile profile, ActorView caster, ActorView target,
        Action<long> feedbackDue, Action<long> retired)
    {
        if (!Valid(this) || owner <= 0 || owner <= _highWater || profile is null ||
            !SourceSinglePresentationRegistry.TryGet(profile.GsRootId, profile.SourceClientSkillId, out var registered) ||
            !ReferenceEquals(profile, registered) || profile.GsRootId == 2439 ||
            profile.ExecutionKind != "test-proxy-single-impact" ||
            !Valid(caster) || !Valid(target) || ReferenceEquals(caster, target) ||
            caster.Dead || target.Dead || feedbackDue is null || retired is null)
            return Reject("source_single_actor_profile_or_owner_unavailable");
        if (!profile.TryGetBody(caster.ModelPath, out var body))
            return Reject("source_single_body_unsupported");
        Clear(true, "superseded");
        // A retirement callback can establish a newer owner. Never overwrite it.
        if (Active || owner <= _highWater) return Reject("source_single_reentrant_owner_superseded");
        CastOwner = _highWater = owner; _profile = profile; _body = body;
        _caster = caster; _target = target; _casterParent = caster.GetParent(); _targetParent = target.GetParent();
        _casterId = caster.EntityId; _targetId = target.EntityId;
        _casterModel = caster.ModelPath; _targetModel = target.ModelPath;
        _feedback = feedbackDue; _retired = retired;
        Age = 0; FeedbackDue = CastPlayed = ChannelAttempted = DamageAttempted = false;
        _ownLethalFeedback = _channelHandled = _dispatchingFeedback = false;
        Active = true;
        Diagnostic = profile.Coverage + ";NEW_default_table_feedback_1x_full_key_tail;original_hit_" + profile.HitStatus;
        _ownerExit = () => {
            if (Active && CastOwner == owner && ReferenceEquals(_caster, caster) && ReferenceEquals(_target, target))
                Clear(true, "actor_exiting");
        };
        caster.TreeExiting += _ownerExit; target.TreeExiting += _ownerExit;
        try
        {
            var data = profile.Load(body.AppearanceId);
            if (!caster.TryReserveZhanmoAnimationOwner(out _animationLease))
                throw new InvalidOperationException("source_actor_lease_unavailable");
            _animation = new ZhanmoSourceAnimation { AutomaticAdvance = false };
            caster.AddChild(_animation);
            if (!_animation.Initialize(caster, data, _animationLease))
                throw new InvalidOperationException("source_animation_binding");
            CastPlayed = true;
            Diagnostic += ";original_action_tracks_" + _animation.BoundTrackCount;
        }
        catch (Exception error)
        {
            StopAnimation();
            Diagnostic += ";action_unavailable_once:" + error.GetType().Name + ":" + error.Message;
        }
        AdvanceChannel();
        return Active && CastOwner == owner;
    }

    internal void Advance(long owner, double delta)
    {
        if (!Active || owner != CastOwner || !double.IsFinite(delta) || delta < 0 || delta > 60) return;
        if (!LifeValid) { Clear(true, "actor_binding_or_life_changed"); return; }
        if (CastPlayed)
        {
            // Natural completion can precede feedback in a coarse frame. A lost
            // or superseded lease cannot emit an old owner's delayed feedback.
            if (_animation is null || !_animation.Completed && (!Valid(_animation) || _animation.Finished))
            { Clear(true, "animation_owner_lost"); return; }
            try { if (!_animation.Finished) _animation.Advance(delta); }
            catch (Exception error)
            { Diagnostic += ";animation_failed:" + error.GetType().Name; Clear(true, "animation_failed"); return; }
            if (_animation.Finished && !_animation.Completed)
            { Clear(true, "animation_owner_lost"); return; }
        }
        Age += delta;
        AdvanceChannel();
        if (!Active || owner != CastOwner) return;
        if (!FeedbackDue && Age >= _profile!.FeedbackOffsetMilliseconds / 1000d)
        {
            FeedbackDue = true;
            var callback = _feedback; _feedback = null; // One attempt, including exceptions.
            _dispatchingFeedback = true;
            try { callback?.Invoke(owner); }
            catch (Exception error)
            {
                if (Active && CastOwner == owner)
                { Diagnostic += ";feedback_failed:" + error.GetType().Name; Clear(true, "feedback_failed"); }
            }
            finally { if (CastOwner == owner) _dispatchingFeedback = false; }
        }
        if (!Active || owner != CastOwner) return;
        if (!LifeValid) { Clear(true, "actor_binding_or_life_changed_after_feedback"); return; }
        CompleteTail();
    }

    private void AdvanceChannel()
    {
        if (!Active || _channelHandled) return;
        if (string.IsNullOrEmpty(_body!.ChannelSoundKey))
        { _channelHandled = true; Diagnostic += ";original_channel_empty"; return; }
        if (Age < ChannelAt) return;
        _channelHandled = ChannelAttempted = true;
        try
        {
            var bytes = _profile!.LoadChannelSound(_body!.AppearanceId);
            StartSound(bytes, false);
            Diagnostic += ";original_channel_once_NEW_Master_mix";
        }
        catch (Exception error)
        { StopSound(false); Diagnostic += ";channel_unavailable_once:" + error.GetType().Name; }
    }

    // Only the strict Saved adapter calls this at the selected feedback point,
    // before Hurt/Death. Neither Miss, snapshot HP, nor an unbound life can start
    // catalog audio. A valid lethal receipt keeps ONLY its original target tail.
    internal bool PlayDamageSound(long owner, CombatTestVisualBatch batch, int targetGeneration)
    {
        if (!Active || owner != CastOwner || !FeedbackDue || DamageAttempted || !LifeValid || _target!.Dead ||
            batch is null || batch.SkillId != _profile!.GsRootId || batch.SourceClientSkillId != _profile.SourceClientSkillId ||
            batch.ExecutionKind != _profile.ExecutionKind || batch.AreaTargets.Count != 0 ||
            batch.SkillLevel < _profile.MinimumSkillLevel || batch.SkillLevel > _profile.MaximumSkillLevel ||
            batch.Binding.CharacterId != _casterId || batch.TargetId != _targetId ||
            batch.TargetModelPath != _targetModel || targetGeneration <= 0 || batch.TargetGeneration != targetGeneration ||
            !PositiveDamageReceipt(batch)) return false;
        DamageAttempted = true;
        _ownLethalFeedback = batch.TargetDied; // Preserve legitimate death even if decoding fails.
        if (string.IsNullOrEmpty(_profile.DamageSoundKey))
        { Diagnostic += ";original_damage_catalog_empty"; return false; }
        try
        {
            StartSound(_profile.LoadDamageSound(), true);
            Diagnostic += ";original_positive_Damage_Hurt_catalog_once_NEW_Master_mix";
            return true;
        }
        catch (Exception error)
        { StopSound(true); Diagnostic += ";damage_unavailable_once:" + error.GetType().Name; return false; }
    }

    private static bool PositiveDamageReceipt(CombatTestVisualBatch batch)
    {
        if (batch.OperationId is not { Length: 32 } || !batch.OperationId.All(char.IsAsciiHexDigit) ||
            batch.Events.Count is < 4 or > 6 || batch.Events.Any(e => e is null)) return false;
        var events = batch.Events; var cast = events[0]; var damage = events[1];
        if (cast.EventId <= 0 || events.Any(e => e.OperationId != batch.OperationId || e.SkillId != batch.SkillId ||
            e.SkillLevel != batch.SkillLevel || e.TargetId != batch.TargetId || e.TargetGeneration != batch.TargetGeneration ||
            e.ServerTimeMs != cast.ServerTimeMs || e.ServerTimeMs < 0 || e.ManaBefore != cast.ManaBefore ||
            e.ManaAfter != cast.ManaAfter || e.ManaAfter < 0 || e.ManaBefore < e.ManaAfter)) return false;
        for (int i = 0; i < events.Count; i++) if (events[i].EventId != cast.EventId + i) return false;
        if (damage.Kind != "Damage" || damage.Damage <= 0 || damage.HpBefore <= 0 || damage.HpAfter < 0 ||
            (long)damage.HpBefore - damage.HpAfter != damage.Damage || cast.PlayerHpBefore <= 0 ||
            !Stationary(cast, "Cast", damage.HpBefore, cast.PlayerHpBefore) ||
            damage.PlayerHpBefore != cast.PlayerHpBefore || damage.PlayerHpAfter != cast.PlayerHpBefore ||
            !Stationary(events[2], "Hurt", damage.HpAfter, cast.PlayerHpBefore)) return false;
        int next = 3;
        if (damage.HpAfter == 0)
        {
            if (next >= events.Count || !Stationary(events[next++], "Death", 0, cast.PlayerHpBefore)) return false;
        }
        int playerHp = cast.PlayerHpBefore;
        if (next < events.Count && events[next].Kind == "Retaliation")
        {
            var reaction = events[next++];
            if (damage.HpAfter <= 0 || reaction.HpBefore != damage.HpAfter || reaction.HpAfter != damage.HpAfter ||
                reaction.PlayerHpBefore != playerHp || reaction.PlayerHpAfter <= 0 || reaction.Damage <= 0 ||
                (long)reaction.PlayerHpBefore - reaction.PlayerHpAfter != reaction.Damage) return false;
            playerHp = reaction.PlayerHpAfter;
        }
        // PlayerDeath is deliberately not a sound-producing path: the adapter
        // retires the caster immediately for a terminal counterattack receipt.
        return next == events.Count - 1 && Stationary(events[next], "Completed", damage.HpAfter, playerHp);
    }
    private static bool Stationary(CombatTestCombatEvent e, string kind, int hp, int playerHp) =>
        e.Kind == kind && e.Damage == 0 && e.HpBefore == hp && e.HpAfter == hp &&
        e.PlayerHpBefore == playerHp && e.PlayerHpAfter == playerHp;

    private void StartSound(byte[]? bytes, bool damage)
    {
        // Runtime proof is bounded format/decoder validation; byte counts and
        // content hashes are offline provenance checks, never playback gates.
        if (bytes is null || bytes.Length < 4 || bytes.Length > 1_048_576 ||
            bytes[0] != (byte)'O' || bytes[1] != (byte)'g' || bytes[2] != (byte)'g' || bytes[3] != (byte)'S')
            throw new InvalidDataException("source_single_ogg_format_or_budget");
        var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("source_single_ogg_decode");
        double length = stream.GetLength();
        if (!double.IsFinite(length) || length <= 0 || length > 30)
            throw new InvalidDataException("source_single_ogg_duration");
        var sound = new AudioStreamPlayer {
            Name = damage ? "SourceSingleOriginalDamageSound" : "SourceSingleOriginalChannelSound",
            Stream = stream, Bus = "Master"
        };
        if (damage) _damageSound = sound; else _channelSound = sound;
        AddChild(sound);
        long soundOwner = CastOwner;
        if (damage) { _damageStartedAt = Time.GetTicksMsec(); _damageTimeoutMilliseconds = (length + .5) * 1000; }
        else { _channelStartedAt = Time.GetTicksMsec(); _channelTimeoutMilliseconds = (length + .5) * 1000; }
        sound.Finished += () => {
            bool current = Active && CastOwner == soundOwner && ReferenceEquals(damage ? _damageSound : _channelSound, sound);
            if (current)
            {
                if (damage) { _damageSound = null; DamageNaturalFinishCount++; }
                else { _channelSound = null; ChannelNaturalFinishCount++; }
            }
            if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree();
            if (current) CompleteTail();
        };
        sound.Play();
        if (damage) DamageSoundCount++; else ChannelSoundCount++;
    }

    private void CompleteTail()
    {
        if (!Active || _dispatchingFeedback) return;
        // Never use presentation delta as audio age: a coarse crossing may have
        // started a brand-new sound after the entire source action was sampled.
        ulong now = Time.GetTicksMsec();
        if (Valid(_channelSound) && now - _channelStartedAt >= _channelTimeoutMilliseconds)
        { ChannelTimeoutCount++; StopSound(false); }
        if (Valid(_damageSound) && now - _damageStartedAt >= _damageTimeoutMilliseconds)
        { DamageTimeoutCount++; StopSound(true); }
        if (!FeedbackDue || !_channelHandled || Age < _body!.PlaybackDurationSeconds ||
            Valid(_channelSound) || Valid(_damageSound)) return;
        Clear(true, "completed");
    }

    internal void Retire(long owner) { if (Active && CastOwner == owner) Clear(true, "cancelled"); }
    private void StopAnimation()
    {
        var animation = _animation; _animation = null;
        if (animation is not null && GodotObject.IsInstanceValid(animation)) animation.Stop();
        _animationLease = 0;
    }
    private void StopSound(bool damage)
    {
        var sound = damage ? _damageSound : _channelSound;
        if (damage) _damageSound = null; else _channelSound = null;
        if (sound is not null && GodotObject.IsInstanceValid(sound))
        { sound.Stop(); if (!sound.IsQueuedForDeletion()) sound.QueueFree(); }
    }
    private void Clear(bool notify, string reason)
    {
        if (!Active) return;
        var retired = _retired; long owner = CastOwner;
        Active = false; _retired = null; _feedback = null;
        var exit = _ownerExit; _ownerExit = null;
        if (exit is not null)
        {
            if (_caster is not null && GodotObject.IsInstanceValid(_caster)) _caster.TreeExiting -= exit;
            if (_target is not null && GodotObject.IsInstanceValid(_target)) _target.TreeExiting -= exit;
        }
        StopAnimation(); StopSound(false); StopSound(true);
        _caster = null; _target = null; _casterParent = null; _targetParent = null;
        _ownLethalFeedback = false;
        Diagnostic += ";source_single_owner_" + reason;
        if (notify) retired?.Invoke(owner);
    }
    private bool Reject(string reason) { if (!Active) Diagnostic = reason; return false; }
    public override void _ExitTree() => Clear(true, "player_exiting");
}
