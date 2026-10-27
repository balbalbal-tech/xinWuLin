// Source digests are legacy provenance metadata only; local resource admission uses bounds and parsing.
using Godot;
using System.Text.Json;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

// Strict reconstructed source candidate. All123 original tracks/41 paths are
// preserved. No ordinary admission, invented effect or child dispatch.
public sealed partial class ZhanmoSourceData
{
    private sealed record MingjingSourceIdentity;
    internal const string MingjingProfileSha256="77b0b8fada5a4ac920a1a7c7591d02bf92405809b6dfae4d5c79ccd519004c40";
    internal static ZhanmoSourceData LoadMingjingCandidate()
    {
        return ParseMingjingCandidate(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"SkillVisual/Mingjing/Source/mingjing-m1.json",default,1_500_000));
    }
    internal static ZhanmoSourceData ParseMingjingCandidate(byte[] bytes)
    {
        if(bytes.Length is <1 or >1_500_000)
            throw new InvalidDataException("mingjing_candidate_profile_size");
        using var doc=JsonDocument.Parse(bytes.AsMemory(bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?3:0),new JsonDocumentOptions{MaxDepth=24});
        RejectSourceSingleDuplicateProperties(doc.RootElement);return new(doc.RootElement,new MingjingSourceIdentity());
    }
    private ZhanmoSourceData(JsonElement r,MingjingSourceIdentity _)
    {
        if(r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=2367 ||
            r.GetProperty("UnitySpellId").GetInt32()!=11049 || r.GetProperty("AppearanceId").GetInt32()!=1011 ||
            r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!="skill_sl_2003_m1" || r.GetProperty("ModelPath").GetString()!=MaleModelPath ||
            r.GetProperty("SkeletonName").GetString()!="skeleton_m1" || r.GetProperty("ClipKeyExtent").GetDouble()!=1.3333334 ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble()!=1.3333334 || r.GetProperty("SerializedClipStopTime").GetDouble()!=1 ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,501,466,366}) ||
            r.GetProperty("OriginalSampleRate").GetDouble()!=30 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean() ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0)
            throw new InvalidDataException("mingjing_candidate_source_identity");
        CastOffsetMilliseconds=501;SourceKeyExtent=PlaybackDurationSeconds=1.3333334;
        AppearanceId=1011;UnitySizeId=1;Gender="male";ClipName="skill_sl_2003_m1";ModelPath=MaleModelPath;SkeletonName="skeleton_m1";
        OriginalClipSettings=r.GetProperty("OriginalClipSettings").Clone();
        Tracks=r.GetProperty("Tracks").EnumerateArray().Select(t=>ReadSourceSingleTrack(t,SourceKeyExtent)).ToArray();
        if(Tracks.Count!=123 || Tracks.Select(t=>(t.Path,t.Kind)).Distinct().Count()!=123 ||
            Tracks.Select(t=>(t.BoneName,t.Kind)).Distinct().Count()!=123 || Tracks.Select(t=>t.Path).Distinct().Count()!=41 ||
            Tracks.GroupBy(t=>t.Path).Any(g=>!g.Select(t=>t.Kind).OrderBy(x=>x).SequenceEqual(new[]{"Position","Rotation","Scale"})))
            throw new InvalidDataException("mingjing_candidate_all_paths");
        var times=Tracks.SelectMany(t=>t.Original.GetProperty("Keys").EnumerateArray().Select(k=>k[0].GetDouble())).ToArray();
        if(times.Length!=1147 || times.Min()!=0 || times.Max()!=1.3333334)throw new InvalidDataException("mingjing_candidate_all_keys");
    }
}
