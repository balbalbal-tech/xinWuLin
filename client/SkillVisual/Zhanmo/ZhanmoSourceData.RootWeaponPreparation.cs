// Source digests are legacy provenance metadata only; local resource admission uses bounds and parsing.
using Godot;
using System.Text.Json;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

// Preparation only. No entry in the ordinary/shared executable catalog: actual
// Root inventory, named cost, persistence and receipts must be closed separately.
public sealed partial class ZhanmoSourceData
{
    private sealed record RootWeaponPreparationSpec(int Gs,int Client,string File,string Sha,string Clip,int Keys,double Tail,int[] Stages);
    private static RootWeaponPreparationSpec PreparedWeapon(int gs)=>gs switch
    {
        116=>new(116,11806,"stick116-m1.json","01ba87be5ce8f9a2000532a31caaad3b706996f1757341e3353f503709f1b32d","skill_gb_2001_m1",788,.70000005,[0,333,366,0]),
        722=>new(722,11026,"spear722-m1.json","8b70921586f349cd10d5a575256792f6c1dbfaa939d041deb6a4202b87c9a3ab","skill_ym_01_m1",1846,1.5333334,[0,267,833,433]),
        _=>throw new NotSupportedException("root_weapon_preparation_only116_722")
    };
    internal static ZhanmoSourceData LoadPreparedWeapon(int gs)
    {
        var spec=PreparedWeapon(gs);
        return ParsePreparedWeapon(gs,AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"SkillVisual/RootWeapons/Source/"+spec.File,default,1_500_000));
    }
    internal static ZhanmoSourceData ParsePreparedWeapon(int gs,byte[] bytes)
    {
        var spec=PreparedWeapon(gs);
        if(bytes.Length is <1 or >1_500_000)
            throw new InvalidDataException("root_weapon_preparation_profile_size");
        using var doc=JsonDocument.Parse(bytes.AsMemory(bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?3:0),new JsonDocumentOptions{MaxDepth=24});
        RejectSourceSingleDuplicateProperties(doc.RootElement);return new(doc.RootElement,spec);
    }
    private ZhanmoSourceData(JsonElement r,RootWeaponPreparationSpec s)
    {
        if(r.GetProperty("Version").GetInt32()!=1 || r.GetProperty("GsRootId").GetInt32()!=s.Gs ||
            r.GetProperty("UnitySpellId").GetInt32()!=s.Client || r.GetProperty("AppearanceId").GetInt32()!=1011 ||
            r.GetProperty("UnitySizeId").GetInt32()!=1 || r.GetProperty("Gender").GetString()!="male" ||
            r.GetProperty("Clip").GetString()!=s.Clip || r.GetProperty("ModelPath").GetString()!=MaleModelPath ||
            r.GetProperty("SkeletonName").GetString()!="skeleton_m1" || r.GetProperty("ClipKeyExtent").GetDouble()!=s.Tail ||
            r.GetProperty("PlaybackDurationSeconds").GetDouble()!=s.Tail || r.GetProperty("SerializedClipStopTime").GetDouble()!=1 ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(s.Stages) ||
            r.GetProperty("OriginalSampleRate").GetDouble()!=30 || r.GetProperty("RuntimeStageOverrideVerified").GetBoolean() ||
            r.GetProperty("OriginalEvents").GetArrayLength()!=0 || r.GetProperty("OriginalClipSettings").GetProperty("m_LoopTime").GetInt32()!=0)
            throw new InvalidDataException("root_weapon_preparation_source_identity");
        CastOffsetMilliseconds=s.Stages[0]+s.Stages[1];SourceKeyExtent=PlaybackDurationSeconds=s.Tail;
        AppearanceId=1011;UnitySizeId=1;Gender="male";ClipName=s.Clip;ModelPath=MaleModelPath;SkeletonName="skeleton_m1";
        OriginalClipSettings=r.GetProperty("OriginalClipSettings").Clone();
        Tracks=r.GetProperty("Tracks").EnumerateArray().Select(t=>ReadSourceSingleTrack(t,SourceKeyExtent)).ToArray();
        if(Tracks.Count!=123 || Tracks.Select(t=>(t.Path,t.Kind)).Distinct().Count()!=123 ||
            Tracks.Select(t=>(t.BoneName,t.Kind)).Distinct().Count()!=123 || Tracks.Select(t=>t.Path).Distinct().Count()!=41 ||
            Tracks.GroupBy(t=>t.Path).Any(g=>!g.Select(t=>t.Kind).OrderBy(x=>x).SequenceEqual(new[]{"Position","Rotation","Scale"})))
            throw new InvalidDataException("root_weapon_preparation_all_paths");
        var times=Tracks.SelectMany(t=>t.Original.GetProperty("Keys").EnumerateArray().Select(k=>k[0].GetDouble())).ToArray();
        if(times.Length!=s.Keys || times.Min()!=0 || times.Max()!=s.Tail)throw new InvalidDataException("root_weapon_preparation_all_keys");
    }
}
