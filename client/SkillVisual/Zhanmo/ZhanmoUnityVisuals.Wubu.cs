using Godot;
namespace Jianxia2.Client.SkillVisual.Zhanmo;

internal partial class ZhanmoUnityVisuals
{
    private bool _wubuActive, _wubuChannelAttempted;
    private ulong _wubuSoundStartedAt;
    private double _wubuSoundTimeoutMilliseconds;
    internal int WubuNaturalFinishCount { get; private set; }
    internal int WubuTailTimeoutCount { get; private set; }
    internal bool WubuChannelAttempted => _wubuChannelAttempted;
    // Channel0 is dispatched during Begin, after owner/binding/animation validation.
    // Subsequent coarse steps cannot duplicate audio or truncate a newly started sound.
    private void AdvanceWubuChannel(double nextAge)
    {
        if (!_wubuActive || _wubuChannelAttempted || nextAge < Wubu.WubuPresentationProfile.ChannelOffsetMilliseconds / 1000d) return;
        _wubuChannelAttempted = true;
        try
        {
            var bytes = Wubu.WubuPresentationProfile.LoadChannelSound();
            var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("zmdf_decode");
            _sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(_sound);
            var sound = _sound;
            double length = stream.GetLength();
            if (!double.IsFinite(length) || length <= 0) throw new InvalidDataException("zmdf_duration");
            _wubuSoundStartedAt = Time.GetTicksMsec();
            _wubuSoundTimeoutMilliseconds = (length + .5) * 1000;
            long soundOwner = _owner;
            sound.Finished += () => {
                bool current = _wubuActive && Active && _owner == soundOwner && ReferenceEquals(_sound, sound);
                if (ReferenceEquals(_sound, sound)) _sound = null;
                if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree();
                if (current) { WubuNaturalFinishCount++; CompleteWubuTail(); }
            };
            sound.Play(); SoundCount++; Diagnostic += ";original_channel_zmdf0ms_dispatched";
        }
        catch (Exception e) { StopSound(); Diagnostic += ";channel_zmdf_unavailable:" + e.GetType().Name; }
    }
    // Animation ownership ends at the exact key tail. Audio owns no pose and may finish
    // afterward. Real playback time bounds a stalled decoder without truncating a newly
    // started sound when one synthetic/coarse animation step crosses both stage points.
    private void CompleteWubuTail()
    {
        if (!_wubuActive || !Active || Age < Wubu.WubuPresentationProfile.KeyExtent) return;
        if (_sound is not null && GodotObject.IsInstanceValid(_sound) && !_sound.IsQueuedForDeletion())
        {
            if (Time.GetTicksMsec() - _wubuSoundStartedAt < _wubuSoundTimeoutMilliseconds) return;
            WubuTailTimeoutCount++;
        }
        Clear(true);
    }
}
