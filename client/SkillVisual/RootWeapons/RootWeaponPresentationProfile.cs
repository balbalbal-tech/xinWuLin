using Jianxia2.Shared;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.RootWeapons;

// The v3 source profile remains byte-pinned provenance. This wrapper supplies
// the NEW ordinary-receipt admission; it does not reinterpret its source curves.
public static class RootWeaponPresentationProfile
{
    public const string StickChannelSoundPath="SkillVisual/RootWeapons/Source/qsgf.ogg";
    public const string SpearChannelSoundPath="SkillVisual/RootWeapons/Source/ympfqA.ogg";
    public const string SpearDamageSoundPath="SkillVisual/RootWeapons/Source/yjpfqB.ogg";
    public static ZhanmoSourceData Load(MobileBladeActionDefinition definition)
    {
        if(!MobilePlayerRootWeaponContract.MatchesDefinition(definition))throw new InvalidDataException("root_weapon_visual_requires_exact_definition");
        return ZhanmoSourceData.LoadPreparedWeapon(definition.SourceSkillId);
    }
    public static string ChannelSound(int client)=>client switch
    {11806=>StickChannelSoundPath,11026=>SpearChannelSoundPath,_=>throw new InvalidDataException("root_weapon_channel_source")};
    // Original SpellExhibitionMgr Channel calls PlayAudio(soundGo), selecting
    // size1's first semicolon token once, each with source delay0. SoundGo is
    // a source field name, not permission to move playback to opcode195.
}
