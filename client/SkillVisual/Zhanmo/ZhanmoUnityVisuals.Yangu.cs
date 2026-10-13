using Godot;
namespace Jianxia2.Client.SkillVisual.Zhanmo;

internal partial class ZhanmoUnityVisuals
{
    private bool _yanguActive, _yanguChannelAttempted;
    private ulong _yanguSoundStartedAt;
    private double _yanguSoundTimeoutMilliseconds;
    internal int YanguNaturalFinishCount { get; private set; }
    internal int YanguTailTimeoutCount { get; private set; }
    internal bool YanguChannelAttempted => _yanguChannelAttempted;
    // Called only after owner/binding/animation validation, before the866ms feedback pulse.
    // Channel audio precedes feedback even when a coarse step crosses the entire clip.
    private void AdvanceYanguChannel(double nextAge)
    {
        if (!_yanguActive || _yanguChannelAttempted || nextAge < Yangu.YanguPresentationProfile.ChannelOffsetMilliseconds / 1000d) return;
        _yanguChannelAttempted = true;
        try
        {
            var bytes = Yangu.YanguPresentationProfile.LoadChannelSound();
            var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("fgA_decode");
            _sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(_sound);
            var sound = _sound;
            double length = stream.GetLength();
            if (!double.IsFinite(length) || length <= 0 || length > 5) throw new InvalidDataException("fgA_duration");
            _yanguSoundStartedAt = Time.GetTicksMsec();
            _yanguSoundTimeoutMilliseconds = (length + .5) * 1000;
            long soundOwner = _owner;
            sound.Finished += () => {
                bool current = _yanguActive && Active && _owner == soundOwner && ReferenceEquals(_sound, sound);
                if (ReferenceEquals(_sound, sound)) _sound = null;
                if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree();
                if (current) { YanguNaturalFinishCount++; CompleteYanguTail(); }
            };
            sound.Play(); SoundCount++; Diagnostic += ";original_channel_fgA866ms_dispatched";
        }
        catch (Exception e) { StopSound(); Diagnostic += ";channel_fgA_unavailable:" + e.GetType().Name; }
    }
    // Animation ownership ends at the exact key tail. Audio owns no pose and may finish
    // afterward. Real playback time bounds a stalled decoder without truncating a newly
    // started sound when one synthetic/coarse animation step crosses both stage points.
    private void CompleteYanguTail()
    {
        if (!_yanguActive || !Active || Age < Yangu.YanguPresentationProfile.KeyExtent) return;
        if (_sound is not null && GodotObject.IsInstanceValid(_sound) && !_sound.IsQueuedForDeletion())
        {
            if (Time.GetTicksMsec() - _yanguSoundStartedAt < _yanguSoundTimeoutMilliseconds) return;
            YanguTailTimeoutCount++;
        }
        Clear(true);
    }
}
