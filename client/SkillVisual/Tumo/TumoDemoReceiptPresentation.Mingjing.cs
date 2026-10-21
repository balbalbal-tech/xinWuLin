using Godot;
using Jianxia2.Client.SkillVisual.Mingjing;
namespace Jianxia2.Client.SkillVisual.Tumo;
internal partial class TumoDemoReceiptPresentation
{
    private AudioStreamPlayer? _mingjingChannel;
    private long _mingjingChannelOwner;
    private void PlayMingjingChannel(long owner)
    {
        ClearMingjingChannel();
        _mingjingChannel=PlaySound(MingjingPresentationProfile.ChannelSoundPath);
        _mingjingChannelOwner=owner;
    }
    private void CancelMingjingChannel(long owner)
    { if(owner==_mingjingChannelOwner)ClearMingjingChannel(); }
    private void ClearMingjingChannel()
    {
        var sound=_mingjingChannel;_mingjingChannel=null;_mingjingChannelOwner=0;
        if(sound is null||!GodotObject.IsInstanceValid(sound))return;
        sound.Stop();_sounds.Remove(sound);if(!sound.IsQueuedForDeletion())sound.QueueFree();
    }
}
