using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.SkillVisual.Bawang;

public static class BawangPresentationProfile
{
    public const string DamageSoundPath="SkillVisual/Bawang/Source/bwqC.ogg";
    public const string ReadyStatus="original_dual_hand_Ready_disabled_unclosed_mesh_material_no_substitute";
    public const string HitStatus="original_Sphere_layer_only_three_nullSprite_layers_disabled_NEW_visual_random_and_view_plane_policy";
    public static ZhanmoSourceData Load(MobileBladeActionDefinition definition)
    {
        if(!MobileBawangRootContract.MatchesExecutionDefinition(definition))throw new InvalidDataException("bawang_exact_receipt_definition");
        return ZhanmoSourceData.ParseRecoveredUnarmed(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
            "SkillVisual/RecoveredUnarmed/Source/107-curves.json",default,2_000_000),107);
    }
}
