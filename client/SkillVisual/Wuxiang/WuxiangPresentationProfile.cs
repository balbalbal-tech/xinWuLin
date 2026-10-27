// Source digests are legacy provenance metadata only; local resource admission uses bounds and parsing.
using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Wuxiang;

// Original curves are untouched. Their key extent0.625, serialized StopTime1,
// and source Go500ms are different quantities. NEW1.25x is explicit adaptation.
public sealed class WuxiangPresentationProfile
{
    public const string ClipName="skill_sl_2006_m1",ProfilePath="SkillVisual/Wuxiang/Source/wuxiang-m1.json";
    public const string GoSoundPath="assets/audio/bdmwz.ogg";
    public const double KeyExtent=0.625,PlaybackDurationSeconds=KeyExtent,NewPlaybackRate=1.25;
    internal WuxiangPresentationProfile(){}
    public static ZhanmoSourceData Load()
    {
        var bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),ProfilePath,default,1_500_000);
        return ZhanmoSourceData.ParseWuxiang(bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?bytes[3..]:bytes);
    }
    internal void Validate(JsonElement r)
    {
        if(r.GetProperty("Version").GetInt32()!=1||r.GetProperty("GsRootId").GetInt32()!=53||r.GetProperty("UnitySpellId").GetInt32()!=11057||
            r.GetProperty("AppearanceId").GetInt32()!=1011||r.GetProperty("UnitySizeId").GetInt32()!=1||r.GetProperty("Gender").GetString()!="male"||
            r.GetProperty("Clip").GetString()!=ClipName||r.GetProperty("ModelPath").GetString()!=ZhanmoSourceData.MaleModelPath||
            r.GetProperty("SkeletonName").GetString()!="skeleton_m1"||r.GetProperty("ClipKeyExtent").GetDouble()!=KeyExtent||
            r.GetProperty("PlaybackDurationSeconds").GetDouble()!=PlaybackDurationSeconds||r.GetProperty("SerializedClipStopTime").GetDouble()!=1||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,0,500,0})||
            r.GetProperty("OriginalSampleRate").GetDouble()!=24||r.GetProperty("OriginalClipSettings").GetProperty("m_StartTime").GetDouble()!=0||
            r.GetProperty("OriginalClipSettings").GetProperty("m_StopTime").GetDouble()!=1||r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0||r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("wuxiang_profile_identity");
    }
}
