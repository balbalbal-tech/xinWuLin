using System.Text.Json;
using Jianxia2.Client.SkillVisual.Jingang;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

public sealed partial class ZhanmoSourceData
{
    internal static ZhanmoSourceData ParseJingang(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("jingang_profile_bytes");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectSourceSingleDuplicateProperties(doc.RootElement);
        return new ZhanmoSourceData(doc.RootElement, new JingangPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, JingangPresentationProfile profile)
    {
        profile.Validate(root);
        CastOffsetMilliseconds = JingangPresentationProfile.DefaultCastOffsetMilliseconds;
        SourceKeyExtent = JingangPresentationProfile.KeyExtent;
        PlaybackDurationSeconds = JingangPresentationProfile.PlaybackDurationSeconds;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = JingangPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        var serialized = root.GetProperty("Tracks");
        if (serialized.GetArrayLength() != 123) throw new InvalidDataException("jingang_track_budget");
        Tracks = serialized.EnumerateArray().Select(t => ReadSourceSingleTrack(t, SourceKeyExtent)).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 ||
            !Tracks.Select(t => t.Path).Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal)
                .SequenceEqual(JingangPresentationProfile.SourcePaths.OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal) ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k, StringComparer.Ordinal)
                .SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("jingang_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 981 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("jingang_exact_keys");
    }
}
