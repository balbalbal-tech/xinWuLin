using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;
internal partial class AdventureView
{
    internal GameAudio? NpcAudioForQa => _npcAudio;
    internal ActorView? NpcTargetForQa(string key) => _npcs.GetValueOrDefault(key);
}
