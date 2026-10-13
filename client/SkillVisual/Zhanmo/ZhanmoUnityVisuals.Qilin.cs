using Godot;
namespace Jianxia2.Client.SkillVisual.Zhanmo;

internal partial class ZhanmoUnityVisuals
{
    private bool _qilinActive, _qilinChannelAttempted;
    private ulong _qilinSoundStartedAt;
    private double _qilinSoundTimeoutMilliseconds;
    internal int QilinNaturalFinishCount { get; private set; }
    internal int QilinTailTimeoutCount { get; private set; }
    internal bool QilinChannelAttempted => _qilinChannelAttempted;
    // Called only after owner/binding/animation validation, before the1000ms pulse.
    // Crossing800 and1000 in one coarse step still produces Channel before Cast, once.
    private void AdvanceQilinChannel(double nextAge)
    {
        if (!_qilinActive || _qilinChannelAttempted || nextAge < Qilin.QilinPresentationProfile.ChannelOffsetMilliseconds / 1000d) return;
        _qilinChannelAttempted = true;
        try
        {
            var bytes = Qilin.QilinPresentationProfile.LoadChannelSound();
            var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("fgA_decode");
            _sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(_sound);
            var sound = _sound;
            double length = stream.GetLength();
            if (!double.IsFinite(length) || length <= 0 || length > 5) throw new InvalidDataException("fgA_duration");
            _qilinSoundStartedAt = Time.GetTicksMsec();
            _qilinSoundTimeoutMilliseconds = (length + .5) * 1000;
            long soundOwner = _owner;
            sound.Finished += () => {
                bool current = _qilinActive && Active && _owner == soundOwner && ReferenceEquals(_sound, sound);
                if (ReferenceEquals(_sound, sound)) _sound = null;
                if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree();
                if (current) { QilinNaturalFinishCount++; CompleteQilinTail(); }
            };
            sound.Play(); SoundCount++; Diagnostic += ";original_channel_fgA800ms_dispatched";
        }
        catch (Exception e) { StopSound(); Diagnostic += ";channel_fgA_unavailable:" + e.GetType().Name; }
    }
    // Animation ownership ends at the exact key tail. Audio owns no pose and may finish
    // afterward. Real playback time bounds a stalled decoder without truncating a newly
    // started sound when one synthetic/coarse animation step crosses both stage points.
    private void CompleteQilinTail()
    {
        if (!_qilinActive || !Active || Age < Qilin.QilinPresentationProfile.KeyExtent) return;
        if (_sound is not null && GodotObject.IsInstanceValid(_sound) && !_sound.IsQueuedForDeletion())
        {
            if (Time.GetTicksMsec() - _qilinSoundStartedAt < _qilinSoundTimeoutMilliseconds) return;
            QilinTailTimeoutCount++;
        }
        Clear(true);
    }
}
