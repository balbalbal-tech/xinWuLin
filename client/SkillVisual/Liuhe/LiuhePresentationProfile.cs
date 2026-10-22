using Godot;
using System.Security.Cryptography;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.SkillVisual.Liuhe;

public static class LiuhePresentationProfile
{
    public const string GoStatus="original_dual_hand_Go_disabled_unclosed_mesh_texture_no_substitute";
    public const string HitStatus="original_aq_Hit_disabled_unclosed_mesh_material_no_substitute";
    public const string ReadyStatus="original_Ready_null";
    public const string ChannelSoundPath="SkillVisual/Liuhe/Source/lhqfA.ogg";
    public const string DamageSoundPath="SkillVisual/Liuhe/Source/lhqfC.ogg";
    public static ZhanmoSourceData Load(MobileBladeActionDefinition definition)
    {
        if(!MobileLiuheRootContract.MatchesExecutionDefinition(definition))throw new InvalidDataException("liuhe_exact_receipt_definition");
        return ZhanmoSourceData.ParseLiuhe(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"SkillVisual/Liuhe/Source/110-curves.json",default,2_000_000));
    }
    internal static string RequireSound(bool channel)
    {
        string path=channel?ChannelSoundPath:DamageSoundPath;
        string sha=channel?"dcc5c3e7289b7eb4a5537181fec219481b8d83104bf68a42b0fe9bf402e000fe":"0c108d5197ae686b334ed356897ee854184b3803ea080318847971aadaca501d";
        var bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),path,default,100_000);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=sha)throw new InvalidDataException("liuhe_original_audio_pin");
        return path;
    }
}
