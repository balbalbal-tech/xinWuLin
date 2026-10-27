// Source digests are legacy provenance metadata only; local resource admission uses bounds and parsing.
using System.Text.Json;
namespace Jianxia2.Client.SkillVisual.Zhanmo;

public sealed partial class ZhanmoSourceData
{
    internal static ZhanmoSourceData ParseLiuhe(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >2_000_000)
            throw new InvalidDataException("liuhe_original_curve_bytes");
        using var doc=JsonDocument.Parse(bytes.AsMemory(bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?3:0),new JsonDocumentOptions{MaxDepth=24});
        RejectSourceSingleDuplicateProperties(doc.RootElement);return new(doc.RootElement,new LiuheSourceTag());
    }
    private readonly struct LiuheSourceTag{}
    private ZhanmoSourceData(JsonElement r,LiuheSourceTag _)
    {
        ClipName="skill_gb_1008_m1";SourceKeyExtent=.86666673;PlaybackDurationSeconds=1;CastOffsetMilliseconds=566;
        AppearanceId=1011;UnitySizeId=1;Gender="male";ModelPath=MaleModelPath;SkeletonName="skeleton_m1";
        OriginalClipSettings=r.GetProperty("OriginalClipSettings").Clone();
        if(r.GetProperty("SourceSkill").GetInt32()!=110||r.GetProperty("Clip").GetString()!=ClipName||
            r.GetProperty("SourceKeyExtent").GetDouble()!=SourceKeyExtent||r.GetProperty("SerializedClipStopTime").GetDouble()!=1||
            r.GetProperty("OriginalWrapMode").GetInt32()!=0||r.GetProperty("OriginalSampleRate").GetInt32()!=30||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0||OriginalClipSettings.GetProperty("m_StopTime").GetDouble()!=1)
            throw new InvalidDataException("liuhe_original_clip_settings");
        // Reuse the exact bounded curve reader, not another root's source data.
        // All126 tracks/831 keys are retained with their original tangents.
        Tracks=r.GetProperty("Tracks").EnumerateArray().Select(t=>RecoveredTrack(t,SourceKeyExtent,23)).ToArray();
        if(Tracks.Count!=126||Tracks.Select(t=>(t.Path,t.Kind)).Distinct().Count()!=126||
            Tracks.Select(t=>(t.BoneName,t.Kind)).Distinct().Count()!=126||Tracks.Select(t=>t.Path).Distinct(StringComparer.Ordinal).Count()!=42||
            Tracks.GroupBy(t=>t.Path).Any(g=>!g.Select(t=>t.Kind).OrderBy(k=>k,StringComparer.Ordinal).SequenceEqual(new[]{"Position","Rotation","Scale"})))
            throw new InvalidDataException("liuhe_original_track_closure");
        var keys=Tracks.SelectMany(t=>t.Original.GetProperty("Keys").EnumerateArray().Select(k=>k[0].GetDouble())).ToArray();
        if(keys.Length!=831||keys.Min()!=0||keys.Max()!=SourceKeyExtent||Tracks.Max(t=>t.Original.GetProperty("Keys").GetArrayLength())!=23)
            throw new InvalidDataException("liuhe_original_key_closure");
    }
}
