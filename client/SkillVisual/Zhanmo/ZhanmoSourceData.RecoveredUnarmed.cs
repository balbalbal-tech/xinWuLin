using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

// Recovered, pinned full source actions only. This parser cannot admit a root,
// schedule damage, emit a missile, charge momentum or dispatch a control state.
public sealed partial class ZhanmoSourceData
{
    internal static ZhanmoSourceData ParseRecoveredUnarmed(byte[] bytes, int root)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        string hash = root switch
        {
            44 => "b25dcd54cff8be6b2d0b2b38e9d9ab945b353396f5d9909bf0b342d0b7167319",
            107 => "927537e3fa2c5071e91469ff6abddb0f056e3ff278ea7e4402377223dfd2f0f2",
            _ => throw new InvalidDataException("recovered_unarmed_unknown_root")
        };
        if (bytes.Length < 1 || bytes.Length > 2_000_000 ||
            Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != hash)
            throw new InvalidDataException("recovered_unarmed_pinned_source_bytes");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectSourceSingleDuplicateProperties(doc.RootElement);
        return new ZhanmoSourceData(doc.RootElement, root, new RecoveredUnarmedTag());
    }

    private readonly struct RecoveredUnarmedTag { }
    private ZhanmoSourceData(JsonElement r, int root, RecoveredUnarmedTag _)
    {
        bool rulai = root == 44;
        ClipName = rulai ? "skill_sl_3005_m1" : "skill_gb_1010_m1";
        SourceKeyExtent = rulai ? 6.7333336 : .90000004;
        // NEW presentation consumes every original key at 1x. Serialized stop=1
        // remains separate evidence, not an excuse to crop the 44 source clip.
        PlaybackDurationSeconds = rulai ? SourceKeyExtent : 1;
        CastOffsetMilliseconds = rulai ? 6000 : 566;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = r.GetProperty("OriginalClipSettings").Clone();
        if (r.GetProperty("SourceSkill").GetInt32() != root || r.GetProperty("Clip").GetString() != ClipName ||
            r.GetProperty("SourceKeyExtent").GetDouble() != SourceKeyExtent ||
            r.GetProperty("SerializedClipStopTime").GetDouble() != 1 ||
            r.GetProperty("OriginalWrapMode").GetInt32() != 0 || r.GetProperty("OriginalSampleRate").GetInt32() != 30 ||
            r.GetProperty("OriginalEvents").GetArrayLength() != 0 || OriginalClipSettings.GetProperty("m_StopTime").GetDouble() != 1)
            throw new InvalidDataException("recovered_unarmed_source_identity");
        // This budget is a compile-time source decision, never an input property.
        int budget = rulai ? 179 : 28;
        Tracks = r.GetProperty("Tracks").EnumerateArray().Select(t => RecoveredTrack(t, SourceKeyExtent, budget)).ToArray();
        int count = rulai ? 123 : 126, paths = rulai ? 41 : 42, keys = rulai ? 7859 : 1035;
        if (Tracks.Count != count || Tracks.Select(t => (t.Path,t.Kind)).Distinct().Count() != count ||
            Tracks.Select(t => (t.BoneName,t.Kind)).Distinct().Count() != count ||
            Tracks.Select(t => t.Path).Distinct(StringComparer.Ordinal).Count() != paths ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k,StringComparer.Ordinal).SequenceEqual(new[]{"Position","Rotation","Scale"})))
            throw new InvalidDataException("recovered_unarmed_source_tracks");
        var all = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (all.Length != keys || all.Min() != 0 || all.Max() != SourceKeyExtent ||
            Tracks.Max(t => t.Original.GetProperty("Keys").GetArrayLength()) != budget ||
            !rulai && !Tracks.Any(t => t.Path == "\u3000\ue813\ue811"))
            throw new InvalidDataException("recovered_unarmed_source_keys");
    }

    private static Track RecoveredTrack(JsonElement t, double extent, int budget)
    {
        string path=t.GetProperty("Path").GetString()??"", kind=t.GetProperty("Kind").GetString()??"";
        int dimensions=kind switch {"Position" or "Scale"=>3,"Rotation"=>4,_=>0};
        var keys=t.GetProperty("Keys").EnumerateArray().ToArray();
        if (dimensions==0 || path.Length is <1 or >2048 || path.Split('/').Any(p=>string.IsNullOrWhiteSpace(p)||p is "." or "..") ||
            keys.Length<1 || keys.Length>budget || t.GetProperty("PreInfinity").GetInt32()!=2 ||
            t.GetProperty("PostInfinity").GetInt32()!=2 || t.GetProperty("RotationOrder").GetInt32()!=4 ||
            keys.Any(k=>k.GetArrayLength()!=8 || new[]{1,2,3,5,6}.Any(i=>k[i].GetArrayLength()!=dimensions)||k[4].GetInt32()!=0||k[7].GetInt32()!=0))
            throw new InvalidDataException("recovered_unarmed_track_shape");
        var components=Enumerable.Range(0,dimensions).Select(i=>new UnitySourceCurve(keys.Select(k=>new UnitySourceCurve.Key(
            k[0].GetDouble(),k[1][i].GetDouble(),k[2][i].GetDouble(),k[3][i].GetDouble(),k[4].GetInt32(),k[5][i].GetDouble(),k[6][i].GetDouble())),maximumKeyTime:extent,maximumKeys:budget)).ToArray();
        return new Track(path,kind,components,t.Clone());
    }
}
