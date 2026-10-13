using Godot;
namespace Jianxia2.Client.SkillVisual.Zhanmo;

internal partial class ZhanmoUnityVisuals
{
    private bool _tayingActive, _tayingChannelAttempted;
    private ulong _tayingSoundStartedAt;
    private double _tayingSoundTimeoutMilliseconds;
    internal int TayingNaturalFinishCount { get; private set; }
    internal int TayingTailTimeoutCount { get; private set; }
    internal bool TayingChannelAttempted => _tayingChannelAttempted;
    // Called only after owner/binding/animation validation, before the966ms feedback pulse.
    // Channel audio precedes feedback even when a coarse step crosses the entire clip.
    private void AdvanceTayingChannel(double nextAge)
    {
        if (!_tayingActive || _tayingChannelAttempted || nextAge < Taying.TayingPresentationProfile.ChannelOffsetMilliseconds / 1000d) return;
        _tayingChannelAttempted = true;
        try
        {
            var bytes = Taying.TayingPresentationProfile.LoadChannelSound();
            var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("wgstA_decode");
            _sound = new AudioStreamPlayer { Stream = stream, Bus = "Master" }; AddChild(_sound);
            var sound = _sound;
            double length = stream.GetLength();
            if (!double.IsFinite(length) || length <= 0) throw new InvalidDataException("wgstA_duration");
            _tayingSoundStartedAt = Time.GetTicksMsec();
            _tayingSoundTimeoutMilliseconds = (length + .5) * 1000;
            long soundOwner = _owner;
            sound.Finished += () => {
                bool current = _tayingActive && Active && _owner == soundOwner && ReferenceEquals(_sound, sound);
                if (ReferenceEquals(_sound, sound)) _sound = null;
                if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree();
                if (current) { TayingNaturalFinishCount++; CompleteTayingTail(); }
            };
            sound.Play(); SoundCount++; Diagnostic += ";original_channel_wgstA866ms_dispatched";
        }
        catch (Exception e) { StopSound(); Diagnostic += ";channel_wgstA_unavailable:" + e.GetType().Name; }
    }
    // Animation ownership ends at the exact key tail. Audio owns no pose and may finish
    // afterward. Real playback time bounds a stalled decoder without truncating a newly
    // started sound when one synthetic/coarse animation step crosses both stage points.
    private void CompleteTayingTail()
    {
        if (!_tayingActive || !Active || Age < Taying.TayingPresentationProfile.KeyExtent) return;
        if (_sound is not null && GodotObject.IsInstanceValid(_sound) && !_sound.IsQueuedForDeletion())
        {
            if (Time.GetTicksMsec() - _tayingSoundStartedAt < _tayingSoundTimeoutMilliseconds) return;
            TayingTailTimeoutCount++;
        }
        Clear(true);
    }
}
