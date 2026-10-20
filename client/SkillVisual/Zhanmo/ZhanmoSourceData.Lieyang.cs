using System.Text.Json;
using Jianxia2.Client.SkillVisual.Lieyang;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

// Independent partial avoids modifying existing skill identities or public registries.
public sealed partial class ZhanmoSourceData
{
    internal static ZhanmoSourceData ParseLieyang(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("lieyang_profile_bytes");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectSourceSingleDuplicateProperties(doc.RootElement);
        return new ZhanmoSourceData(doc.RootElement, new LieyangPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, LieyangPresentationProfile profile)
    {
        profile.Validate(root);
        CastOffsetMilliseconds = LieyangPresentationProfile.FirstImpactOffsetMilliseconds;
        SourceKeyExtent = LieyangPresentationProfile.KeyExtent;
        PlaybackDurationSeconds = LieyangPresentationProfile.PlaybackDurationSeconds;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = LieyangPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        if (root.GetProperty("Tracks").GetArrayLength() != 123) throw new InvalidDataException("lieyang_exact_skeleton_tracks");
        Tracks = Array.AsReadOnly(root.GetProperty("Tracks").EnumerateArray()
            .Select(t => ReadSourceSingleTrack(t, SourceKeyExtent)).ToArray());
        if (Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 ||
            !Tracks.Select(t => t.Path).Distinct(StringComparer.Ordinal).OrderBy(p => p, StringComparer.Ordinal)
                .SequenceEqual(LieyangPresentationProfile.SourcePaths, StringComparer.Ordinal) ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k, StringComparer.Ordinal)
                .SequenceEqual(new[] { "Position", "Rotation", "Scale" }, StringComparer.Ordinal)))
            throw new InvalidDataException("lieyang_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 1004 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("lieyang_exact_keys");
    }
}
