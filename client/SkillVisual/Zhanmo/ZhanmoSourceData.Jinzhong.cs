using System.Text.Json;
namespace Jianxia2.Client.SkillVisual.Zhanmo;

public sealed partial class ZhanmoSourceData
{
    internal static ZhanmoSourceData ParseJinzhong(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("jinzhong_profile_bytes");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectSourceSingleDuplicateProperties(doc.RootElement);
        return new ZhanmoSourceData(doc.RootElement, new Jinzhong.JinzhongPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, Jinzhong.JinzhongPresentationProfile profile)
    {
        profile.Validate(root); CastOffsetMilliseconds = 0;
        SourceKeyExtent = Jinzhong.JinzhongPresentationProfile.KeyExtent;
        PlaybackDurationSeconds = Jinzhong.JinzhongPresentationProfile.PlaybackDurationSeconds;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = Jinzhong.JinzhongPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(t => ReadSourceSingleTrack(t, SourceKeyExtent)).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("jinzhong_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 1333 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("jinzhong_exact_keys");
    }

}
