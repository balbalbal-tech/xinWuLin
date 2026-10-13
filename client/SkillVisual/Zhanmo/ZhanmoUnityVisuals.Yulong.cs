using Godot;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

internal partial class ZhanmoUnityVisuals
{
    private AudioStreamPlayer? _yulongDamageSound;
    private bool _yulongActive, _yulongChannelAttempted, _yulongDamageAttempted, _yulongOwnLethalFeedback;
    private ulong _yulongChannelStartedAt, _yulongDamageStartedAt;
    private double _yulongChannelTimeoutMilliseconds, _yulongDamageTimeoutMilliseconds;
    internal bool YulongChannelAttempted => _yulongChannelAttempted;
    internal bool YulongDamageAttempted => _yulongDamageAttempted;
    internal int YulongDamageSoundCount { get; private set; }
    internal bool YulongDamageSoundPlaying => Valid(_yulongDamageSound) && _yulongDamageSound!.Playing;
    internal int YulongChannelNaturalFinishCount { get; private set; }
    internal int YulongDamageNaturalFinishCount { get; private set; }
    internal int YulongChannelTimeoutCount { get; private set; }
    internal int YulongDamageTimeoutCount { get; private set; }
    internal int YulongNaturalFinishCount => YulongChannelNaturalFinishCount + YulongDamageNaturalFinishCount;
    internal int YulongTailTimeoutCount => YulongChannelTimeoutCount + YulongDamageTimeoutCount;

    // Channel0 belongs to this validated presentation and starts during Begin. It
    // has a separate player/deadline from the catalog audio at Damage566ms.
    private void AdvanceYulongChannel(double nextAge)
    {
        if (!_yulongActive || _yulongChannelAttempted || nextAge < Yulong.YulongPresentationProfile.ChannelOffsetMilliseconds / 1000d) return;
        _yulongChannelAttempted = true;
        try
        {
            var stream = AudioStreamOggVorbis.LoadFromBuffer(Yulong.YulongPresentationProfile.LoadChannelSound())
                ?? throw new InvalidDataException("yulong_quan_decode");
            double length = stream.GetLength();
            if (!double.IsFinite(length) || length <= 0 || length > 30) throw new InvalidDataException("yulong_quan_duration");
            var sound = new AudioStreamPlayer { Name = "YulongOriginalChannelQuan", Stream = stream, Bus = "Master" };
            _sound = sound; AddChild(sound);
            _yulongChannelStartedAt = Time.GetTicksMsec();
            _yulongChannelTimeoutMilliseconds = (length + .5) * 1000;
            long soundOwner = _owner;
            sound.Finished += () => {
                bool current = _yulongActive && Active && _owner == soundOwner && ReferenceEquals(_sound, sound);
                if (ReferenceEquals(_sound, sound)) _sound = null;
                if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree();
                if (current) { YulongChannelNaturalFinishCount++; CompleteYulongTail(); }
            };
            sound.Play(); SoundCount++; Diagnostic += ";original_channel_quan0ms_dispatched";
        }
        catch (Exception error) { StopSound(); Diagnostic += ";channel_quan_unavailable:" + error.GetType().Name; }
    }

    // The strict Saved-receipt adapter calls this once at its Cast566ms feedback
    // point, before target terminal-pose feedback. A click, Chant, Miss, HP snapshot,
    // or nonpositive Damage cannot play the original spellSoundCatalog=bwqC.
    // This method never creates damage or retries a failed resource load.
    internal bool PlayYulongDamageSound(long owner, CombatTestVisualBatch batch, int targetGeneration)
    {
        if (!Active || !_yulongActive || owner != _owner || !CastDue || _yulongDamageAttempted ||
            !BindingValid || _caster!.Dead || _target!.Dead || batch.SkillId != Yulong.YulongPresentationProfile.GsRootId ||
            batch.SourceClientSkillId != Yulong.YulongPresentationProfile.SourceClientSkillId || batch.ExecutionKind != "test-proxy-single-impact" ||
            batch.TargetId != _target.EntityId || targetGeneration <= 0 || batch.TargetGeneration != targetGeneration ||
            batch.TargetModelPath != _target.ModelPath || batch.Binding.CharacterId != _caster.EntityId ||
            batch.OperationId is not { Length: 32 } || !batch.OperationId.All(char.IsAsciiHexDigit) ||
            batch.Events.Count is < 4 or > 6 || batch.Events[0].Kind != "Cast" || batch.Events[^1].Kind != "Completed" ||
            batch.Events.Count(e => e.Kind == "Damage") != 1 || batch.Events.Count(e => e.Kind == "Hurt") != 1 ||
            batch.Events.Any(e => e.Kind == "Miss" || e.OperationId != batch.OperationId || e.SkillId != batch.SkillId ||
                e.SkillLevel != batch.SkillLevel || e.TargetId != batch.TargetId || e.TargetGeneration != targetGeneration)) return false;
        var damage = batch.Events[1];
        var hurt = batch.Events[2];
        if (damage.Kind != "Damage" || damage.Damage <= 0 || damage.HpBefore <= 0 || damage.HpAfter < 0 ||
            (long)damage.HpBefore - damage.HpAfter != damage.Damage || hurt.Kind != "Hurt" || hurt.Damage != 0 ||
            hurt.HpBefore != damage.HpAfter || hurt.HpAfter != damage.HpAfter ||
            batch.TargetDied != (damage.HpAfter == 0) ||
            batch.Events.Count(e => e.Kind == "Death") != (damage.HpAfter == 0 ? 1 : 0) ||
            damage.HpAfter == 0 && (batch.Events[3].Kind != "Death" || batch.Events[3].Damage != 0 ||
                batch.Events[3].HpBefore != 0 || batch.Events[3].HpAfter != 0)) return false;
        _yulongDamageAttempted = true;
        // The same validated lethal receipt may now select target death without
        // truncating this owner's action/audio, even if audio decoding fails.
        _yulongOwnLethalFeedback = batch.TargetDied;
        try
        {
            var stream = AudioStreamOggVorbis.LoadFromBuffer(Yulong.YulongPresentationProfile.LoadDamageSound())
                ?? throw new InvalidDataException("yulong_bwqC_decode");
            double length = stream.GetLength();
            if (!double.IsFinite(length) || length <= 0 || length > 30) throw new InvalidDataException("yulong_bwqC_duration");
            var sound = new AudioStreamPlayer { Name = "YulongOriginalDamageBwqC", Stream = stream, Bus = "Master" };
            _yulongDamageSound = sound; AddChild(sound);
            _yulongDamageStartedAt = Time.GetTicksMsec();
            _yulongDamageTimeoutMilliseconds = (length + .5) * 1000;
            long soundOwner = _owner;
            sound.Finished += () => {
                bool current = _yulongActive && Active && _owner == soundOwner && ReferenceEquals(_yulongDamageSound, sound);
                if (ReferenceEquals(_yulongDamageSound, sound)) _yulongDamageSound = null;
                if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree();
                if (current) { YulongDamageNaturalFinishCount++; CompleteYulongTail(); }
            };
            sound.Play(); YulongDamageSoundCount++; Diagnostic += ";original_nonzero_damage_bwqC_once_NEW_Master_mix";
            return true;
        }
        catch (Exception error)
        { StopYulongDamageSound(); Diagnostic += ";damage_bwqC_unavailable:" + error.GetType().Name; return false; }
    }

    // Audio owns no pose. The source sampler releases at .90000004s; each stream
    // then finishes naturally or reaches its own decoded-length+.5s real deadline.
    // A coarse/synthetic clock step must not consume a newly started damage tail.
    private void CompleteYulongTail()
    {
        if (!_yulongActive || !Active) return;
        ulong now = Time.GetTicksMsec();
        if (_sound is not null && GodotObject.IsInstanceValid(_sound) && !_sound.IsQueuedForDeletion() &&
            now - _yulongChannelStartedAt >= _yulongChannelTimeoutMilliseconds)
        { YulongChannelTimeoutCount++; StopSound(); }
        if (_yulongDamageSound is not null && GodotObject.IsInstanceValid(_yulongDamageSound) && !_yulongDamageSound.IsQueuedForDeletion() &&
            now - _yulongDamageStartedAt >= _yulongDamageTimeoutMilliseconds)
        { YulongDamageTimeoutCount++; StopYulongDamageSound(); }
        if (Age < Yulong.YulongPresentationProfile.KeyExtent || Valid(_sound) || Valid(_yulongDamageSound)) return;
        Clear(true);
    }

    private void StopYulongDamageSound()
    {
        if (_yulongDamageSound is not null && GodotObject.IsInstanceValid(_yulongDamageSound))
        { _yulongDamageSound.Stop(); if (!_yulongDamageSound.IsQueuedForDeletion()) _yulongDamageSound.QueueFree(); }
        _yulongDamageSound = null;
    }
    private void ResetYulong()
    {
        StopYulongDamageSound(); _yulongActive = false;
        _yulongChannelAttempted = _yulongDamageAttempted = _yulongOwnLethalFeedback = false;
        _yulongChannelStartedAt = _yulongDamageStartedAt = 0;
        _yulongChannelTimeoutMilliseconds = _yulongDamageTimeoutMilliseconds = 0;
    }
}
