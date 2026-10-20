using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.SkillVisual.Indra;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

// Exact source data extension, using the same leased original-curve sampler.
// The main declaration must be partial; no other existing parser is changed.
public sealed partial class ZhanmoSourceData
{
    internal static ZhanmoSourceData ParseIndra(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("indra_profile_bytes");
        if (!string.Equals(Convert.ToHexString(SHA256.HashData(bytes)), IndraPresentationProfile.ProfileSha256,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("indra_profile_source_hash");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectSourceSingleDuplicateProperties(doc.RootElement);
        return new ZhanmoSourceData(doc.RootElement, new IndraPresentationProfile());
    }

    private ZhanmoSourceData(JsonElement root, IndraPresentationProfile profile)
    {
        profile.Validate(root);
        CastOffsetMilliseconds = 1166;
        SourceKeyExtent = IndraPresentationProfile.KeyExtent;
        PlaybackDurationSeconds = IndraPresentationProfile.PlaybackDurationSeconds;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = IndraPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(t => ReadSourceSingleTrack(t, SourceKeyExtent)).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k)
                .SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("indra_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 1237 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("indra_exact_keys");
    }
}
