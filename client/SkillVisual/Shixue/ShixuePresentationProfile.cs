using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Shixue;

// Thin allowlisted descriptor for NEW GS2452 only. Curve resource identity and skill identity
// are deliberately separate: original client12077 -> level12095 -> cast1035 references
// skill_mj_1003, also used by GS2458, but timing, sound and equipment are not inherited.
public sealed class ShixuePresentationProfile
{
    public const int GsRootId = 2452, SourceClientSkillId = 12077, OriginalLevelId = 12095, OriginalCastId = 1035;
    public const int WeaponMask = 2048, WeaponType = 11;
    public int CastOffsetMilliseconds => 366;
    public int NominalEndMilliseconds => 999;
    public string ChannelSoundKey => "lyza";
    public int ChannelSoundBytes => 8779;
    public int ChannelOffsetMilliseconds => 0;
    public const string DescriptorPath = "SkillVisual/Shixue/shixue.json";
    internal const string Coverage = "original_shixue_chant_channel_ready_go_hit_missile_empty";
    private ShixuePresentationProfile() { }

    public static ShixuePresentationProfile ParseDescriptor(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 8192) throw new InvalidDataException("shixue_descriptor_bytes");
        using var doc = JsonDocument.Parse(bytes); var r = doc.RootElement;
        if (r.GetProperty("Version").GetInt32() != 1 ||
            r.GetProperty("GsRootId").GetInt32() != GsRootId || r.GetProperty("SourceClientSkillId").GetInt32() != SourceClientSkillId ||
            r.GetProperty("OriginalLevelId").GetInt32() != OriginalLevelId || r.GetProperty("OriginalCastId").GetInt32() != OriginalCastId ||
            r.GetProperty("CurveIdentity").GetString() != "skill_mj_1003" ||
            !r.GetProperty("AppearanceIds").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(new[] { 1011, 10212 }) ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(new[] { 0, 366, 633, 0 }) ||
            r.GetProperty("CastOffsetMs").GetInt32() != 366 || r.GetProperty("NominalEndMs").GetInt32() != 999 ||
            r.GetProperty("ChannelOffsetMs").GetInt32() != 0 || r.GetProperty("ChannelLocalDelayMs").GetInt32() != 0 ||
            r.GetProperty("ChannelSoundKey").GetString() != "lyza" || r.GetProperty("ChannelSoundBytes").GetInt32() != 8779 ||
            r.GetProperty("WeaponMask").GetInt32() != WeaponMask || r.GetProperty("WeaponType").GetInt32() != WeaponType ||
            r.GetProperty("PlaybackSeconds").GetDouble() != 1 || r.GetProperty("FeedbackEvidence").GetString() != "default_Cast_Attack1989_NEW_saved_proxy_feedback" ||
            r.GetProperty("EmptyRootLayers").GetString() != "Ready,Go,Hit,Missile,HitAudio" ||
            r.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("shixue_descriptor_identity");
        return new ShixuePresentationProfile();
    }
    internal void ValidateCurves(ZhanmoSourceData curves)
    {
        if (!curves.IsYangyan || curves.Presentation is not null ||
            !ZhanmoSourceData.SupportsAppearance(curves.AppearanceId) ||
            curves.ClipName != Yangyan.YangyanPresentationProfile.ClipNameFor(curves.AppearanceId) ||
            curves.ModelPath != ZhanmoSourceData.ModelPathFor(curves.AppearanceId) ||
            curves.SourceKeyExtent != 1 || curves.PlaybackDurationSeconds != 1 ||
            curves.OriginalClipSettings.GetProperty("m_StopTime").GetDouble() != 1 ||
            curves.Tracks.Count != 123 || curves.Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) != (curves.AppearanceId == 1011 ? 1128 : 1107))
            throw new InvalidDataException("shixue_exact_curve_identity");
    }
    public ZhanmoSourceData BindCurves(ZhanmoSourceData curves) => new(curves, this);
    public static ZhanmoSourceData Load(int appearanceId = 1011)
    {
        var descriptor = ParseDescriptor(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), DescriptorPath, default, 8192));
        // This loader validates the unchanged existing curve resource. Its2458 metadata never
        // becomes the2452 descriptor or the new presentation clock.
        return descriptor.BindCurves(Yangyan.YangyanPresentationProfile.Load(appearanceId));
    }
}
