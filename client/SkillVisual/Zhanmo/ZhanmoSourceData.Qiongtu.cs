// Source digests are legacy provenance metadata only; local resource admission uses bounds and parsing.
using Godot;
using System.Text.Json;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

// Strict candidate loader, no ordinary admission. Preserve all126 tracks including
// the original PUA-named real mesh node; never silently trim to the usual123.
public sealed partial class ZhanmoSourceData
{
    private sealed record QiongtuSourceIdentity;
    internal const string QiongtuProfileSha256="047c65c5a688946f2ff5db79e72b3088e43813fc760828d3c73dfff3f4fc063c";
    internal static ZhanmoSourceData LoadQiongtuCandidate()
    {
        return ParseQiongtuCandidate(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"SkillVisual/Qiongtu/Source/qiongtu-m1.json",default,1_500_000));
    }
    internal static ZhanmoSourceData ParseQiongtuCandidate(byte[] bytes)
    {
        if(bytes.Length is <1 or >1_500_000)
            throw new InvalidDataException("qiongtu_candidate_profile_size");
        using var doc=JsonDocument.Parse(bytes.AsMemory(bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?3:0),new JsonDocumentOptions{MaxDepth=24});
        RejectSourceSingleDuplicateProperties(doc.RootElement);return new(doc.RootElement,new QiongtuSourceIdentity());
    }
    private ZhanmoSourceData(JsonElement r,QiongtuSourceIdentity _)
    {
        if(r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=2336 ||
            r.GetProperty("UnitySpellId").GetInt32()!=11802 || r.GetProperty("AppearanceId").GetInt32()!=1011 ||
            r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!="skill_gb_2004_m1" || r.GetProperty("ModelPath").GetString()!=MaleModelPath ||
            r.GetProperty("SkeletonName").GetString()!="skeleton_m1" || r.GetProperty("ClipKeyExtent").GetDouble()!=.8333334 ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble()!=.8333334 || r.GetProperty("SerializedClipStopTime").GetDouble()!=1 ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,166,166,266}) ||
            r.GetProperty("OriginalSampleRate").GetDouble()!=30 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean() ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0)
            throw new InvalidDataException("qiongtu_candidate_source_identity");
        CastOffsetMilliseconds=166;SourceKeyExtent=PlaybackDurationSeconds=.8333334;
        AppearanceId=1011;UnitySizeId=1;Gender="male";ClipName="skill_gb_2004_m1";ModelPath=MaleModelPath;SkeletonName="skeleton_m1";
        OriginalClipSettings=r.GetProperty("OriginalClipSettings").Clone();
        Tracks=r.GetProperty("Tracks").EnumerateArray().Select(t=>ReadSourceSingleTrack(t,SourceKeyExtent)).ToArray();
        if(Tracks.Count!=126 || Tracks.Select(t=>(t.Path,t.Kind)).Distinct().Count()!=126 ||
            Tracks.Select(t=>(t.BoneName,t.Kind)).Distinct().Count()!=126 || Tracks.Select(t=>t.Path).Distinct().Count()!=42 ||
            Tracks.GroupBy(t=>t.Path).Any(g=>!g.Select(t=>t.Kind).OrderBy(x=>x).SequenceEqual(new[]{"Position","Rotation","Scale"})))
            throw new InvalidDataException("qiongtu_candidate_all_paths");
        if(!Tracks.Where(t=>t.Path=="\u3000\ue813\ue811").Select(t=>t.Kind).OrderBy(k=>k).SequenceEqual(new[]{"Position","Rotation","Scale"}))
            throw new InvalidDataException("qiongtu_candidate_original_PUA_node_required");
        var times=Tracks.SelectMany(t=>t.Original.GetProperty("Keys").EnumerateArray().Select(k=>k[0].GetDouble())).ToArray();
        if(times.Length!=973 || times.Min()!=0 || times.Max()!=.8333334)throw new InvalidDataException("qiongtu_candidate_all_keys");
    }
}
