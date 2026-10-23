using Godot;
using System.Text.Json;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

/// <summary>Exact original act_j2 body clips and skill_mj_1003 body clips; male-only skill_sl_1009/skill_sl_1005/skill_sl_1011/skill_gb_01 profiles.
/// The shared parser/sampler never substitutes one skill or body for another. Database stage defaults are evidence,
/// not an authority for GS damage, network arrivals, Lua overrides, or cast speed.</summary>
public sealed partial class ZhanmoSourceData
{
    public const string Root = "SkillVisual/Zhanmo/Source/";
    public const string MaleClipName = "act_j2_m1", FemaleClipName = "act_j2_w1";
    public const string MaleModelPath = "res://assets/characters/player_unity_1011.gltf";
    public const string FemaleModelPath = "res://assets/characters/player_unity_10212.gltf";
    public const int SourceSpellId = 11036, GsRootId = 24;
    public const double KeyExtent = 1, SerializedClipStopTime = 1;
    public const int DefaultChantMs = 0, DefaultChannelMs = 666, DefaultCastMs = 333, DefaultCleanupMs = 0;
    public const int DefaultNominalCastOffsetMs = 666, DefaultNominalEndMs = 999;
    public const bool RuntimeStageOverrideVerified = false;

    public sealed record Track(string Path, string Kind, UnitySourceCurve[] Components, JsonElement Original)
    {
        public string BoneName => Path.Split('/')[^1];
        public Vector3 Vector(double time)
        {
            var value = new Vector3((float)Components[0].Sample(time), (float)Components[1].Sample(time), (float)Components[2].Sample(time));
            if (!value.IsFinite()) throw new InvalidDataException("zhanmo_sample_vector");
            return value;
        }
        public Quaternion Rotation(double time)
        {
            var value = new Quaternion(-(float)Components[0].Sample(time), -(float)Components[1].Sample(time), (float)Components[2].Sample(time), (float)Components[3].Sample(time));
            if (!value.IsFinite() || value.LengthSquared() < 1e-12f) throw new InvalidDataException("zhanmo_sample_rotation");
            return value.Normalized();
        }
    }

    public bool IsRanmu { get; }
    public bool IsTumo { get; }
    public bool IsYangyan { get; }
    public bool IsShanbeng { get; }
    public bool IsFengmo { get; }
    public bool IsDaxumi { get; }
    public bool IsShiduren { get; }
    public bool IsQilin { get; }
    public bool IsYangu { get; }
    public bool IsTaying { get; }
    public bool IsWubu { get; }
    public bool IsYulong { get; }
    public int CastOffsetMilliseconds { get; }
    public Shixue.ShixuePresentationProfile? Presentation { get; }
    public double SourceKeyExtent { get; }
    public double PlaybackDurationSeconds { get; }
    public int AppearanceId { get; }
    public int UnitySizeId { get; }
    public string Gender { get; }
    public string ClipName { get; }
    public string ModelPath { get; }
    public string SkeletonName { get; }
    public IReadOnlyList<Track> Tracks { get; }
    // Explicit unsupported mesh channels remain available with their untouched source keys.
    public IReadOnlyList<SourceSingle.SourceSingleChannelBinding> BasePoseChannels { get; } = Array.Empty<SourceSingle.SourceSingleChannelBinding>();
    public IReadOnlyList<Track> ExcludedSourceTracks { get; } = Array.Empty<Track>();
    public JsonElement OriginalClipSettings { get; }

    public static bool SupportsAppearance(int appearanceId) => appearanceId is 1011 or 10212;
    public static string ModelPathFor(int appearanceId) => appearanceId switch
    { 1011 => MaleModelPath, 10212 => FemaleModelPath, _ => throw new ArgumentOutOfRangeException(nameof(appearanceId)) };

    private ZhanmoSourceData(JsonElement root, int appearanceId, bool ranmu = false, bool tumo = false, bool yangyan = false, bool shanbeng = false, bool fengmo = false, bool daxumi = false)
    {
        if (!SupportsAppearance(appearanceId) || (ranmu || tumo || shanbeng || fengmo || daxumi) && appearanceId != 1011 || (ranmu && tumo || yangyan && (ranmu || tumo) || shanbeng && (ranmu || tumo || yangyan) || fengmo && (ranmu || tumo || yangyan || shanbeng) || daxumi && (ranmu || tumo || yangyan || shanbeng || fengmo))) throw new ArgumentOutOfRangeException(nameof(appearanceId));
        IsRanmu = ranmu; IsTumo = tumo; IsYangyan = yangyan; IsShanbeng = shanbeng; IsFengmo = fengmo; IsDaxumi = daxumi;
        CastOffsetMilliseconds = daxumi ? Daxumi.DaxumiPresentationProfile.DefaultCastOffsetMilliseconds : fengmo ? Fengmo.FengmoPresentationProfile.DefaultCastOffsetMs : shanbeng ? Shanbeng.ShanbengPresentationProfile.DefaultCastOffsetMilliseconds : yangyan ? Yangyan.YangyanPresentationProfile.DefaultCastOffsetMilliseconds : DefaultNominalCastOffsetMs;
        SourceKeyExtent = daxumi ? Daxumi.DaxumiPresentationProfile.KeyExtent : fengmo ? Fengmo.FengmoPresentationProfile.KeyExtent : shanbeng ? Shanbeng.ShanbengPresentationProfile.KeyExtent : yangyan ? Yangyan.YangyanPresentationProfile.KeyExtent : tumo ? Tumo.TumoPresentationProfile.KeyExtent : ranmu ? Ranmu.RanmuPresentationProfile.KeyExtent : KeyExtent;
        PlaybackDurationSeconds = daxumi ? Daxumi.DaxumiPresentationProfile.PlaybackDurationSeconds : fengmo ? Fengmo.FengmoPresentationProfile.PlaybackDurationSeconds : shanbeng ? Shanbeng.ShanbengPresentationProfile.PlaybackDurationSeconds : yangyan ? Yangyan.YangyanPresentationProfile.PlaybackDurationSeconds : tumo ? Tumo.TumoPresentationProfile.PlaybackDurationSeconds : ranmu ? SourceKeyExtent : SerializedClipStopTime;
        AppearanceId = appearanceId;
        UnitySizeId = appearanceId == 1011 ? 1 : 2;
        Gender = appearanceId == 1011 ? "male" : "female";
        ClipName = daxumi ? Daxumi.DaxumiPresentationProfile.ClipName : fengmo ? Fengmo.FengmoPresentationProfile.ClipName : shanbeng ? Shanbeng.ShanbengPresentationProfile.ClipName : yangyan ? Yangyan.YangyanPresentationProfile.ClipNameFor(appearanceId) : tumo ? Tumo.TumoPresentationProfile.ClipName : ranmu ? Ranmu.RanmuPresentationProfile.ClipName : appearanceId == 1011 ? MaleClipName : FemaleClipName;
        ModelPath = ModelPathFor(appearanceId);
        SkeletonName = appearanceId == 1011 ? "skeleton_m1" : "skeleton_w1";
        if (root.GetProperty("Version").GetInt32() != 1 || root.GetProperty("UnitySpellId").GetInt32() != (daxumi ? 11075 : fengmo ? 11040 : shanbeng ? 11022 : yangyan ? 11926 : tumo ? 1038 : ranmu ? 11037 : SourceSpellId) ||
            root.GetProperty("GsRootId").GetInt32() != (daxumi ? 41 : fengmo ? 25 : shanbeng ? 2329 : yangyan ? 2458 : tumo ? 2359 : ranmu ? 27 : GsRootId) || root.GetProperty("AppearanceId").GetInt32() != AppearanceId ||
            root.GetProperty("UnitySizeId").GetInt32() != UnitySizeId || root.GetProperty("Gender").GetString() != Gender ||
            root.GetProperty("Clip").GetString() != ClipName || root.GetProperty("ModelPath").GetString() != ModelPath ||
            root.GetProperty("SkeletonName").GetString() != SkeletonName || root.GetProperty("ClipKeyExtent").GetDouble() != SourceKeyExtent ||
            root.GetProperty("SerializedClipStopTime").GetDouble() != SerializedClipStopTime || root.GetProperty("RuntimeStageOverrideVerified").GetBoolean())
            throw new InvalidDataException("zhanmo_profile_identity");
        if ((ranmu || tumo || yangyan || shanbeng || fengmo || daxumi) && root.GetProperty("PlaybackDurationSeconds").GetDouble() != PlaybackDurationSeconds)
            throw new InvalidDataException("ranmu_full_key_extent_playback");
        if (!root.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(daxumi ? new[] { 0, 433, 266, 0 } : fengmo ? new[] { 0, 600, 433, 0 } : shanbeng ? new[] { 0, 500, 567, 0 } : yangyan ? new[] { 0, 633, 366, 0 } : tumo ? new[] { 0, 666, 266, 0 } : new[] { 0, 666, 333, 0 }) ||
            root.GetProperty("DefaultNominalCastOffsetMs").GetInt32() != CastOffsetMilliseconds ||
            root.GetProperty("DefaultNominalEndMs").GetInt32() != (daxumi ? 699 : fengmo ? 1033 : shanbeng ? 1067 : tumo ? 932 : DefaultNominalEndMs))
            throw new InvalidDataException("zhanmo_default_stage_evidence");
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        if (OriginalClipSettings.GetProperty("m_StartTime").GetDouble() != 0 ||
            OriginalClipSettings.GetProperty("m_StopTime").GetDouble() != SerializedClipStopTime ||
            OriginalClipSettings.GetProperty("m_LoopTime").GetInt32() != 0 || root.GetProperty("OriginalEvents").GetArrayLength() != 0)
            throw new InvalidDataException("zhanmo_clip_settings");
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(ReadTrack).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("zhanmo_track_coverage");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Min() != 0 || times.Max() != SourceKeyExtent || daxumi && times.Length != 866) throw new InvalidDataException("zhanmo_clip_extent");
    }

    internal static ZhanmoSourceData ParseWuchang(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("wuchang_profile_bytes");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectSourceSingleDuplicateProperties(doc.RootElement);
        return new ZhanmoSourceData(doc.RootElement, new Wuchang.WuchangPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, Wuchang.WuchangPresentationProfile profile)
    {
        profile.Validate(root); CastOffsetMilliseconds = 600;
        SourceKeyExtent = Wuchang.WuchangPresentationProfile.KeyExtent;
        PlaybackDurationSeconds = Wuchang.WuchangPresentationProfile.PlaybackDurationSeconds;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = Wuchang.WuchangPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(t => ReadSourceSingleTrack(t, SourceKeyExtent)).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("wuchang_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 1261 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("wuchang_exact_keys");
    }

    internal static ZhanmoSourceData ParseDamo(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("damo_profile_bytes");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectSourceSingleDuplicateProperties(doc.RootElement);
        return new ZhanmoSourceData(doc.RootElement, new Damo.DamoPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, Damo.DamoPresentationProfile profile)
    {
        profile.Validate(root); CastOffsetMilliseconds = 466;
        SourceKeyExtent = Damo.DamoPresentationProfile.KeyExtent;
        PlaybackDurationSeconds = Damo.DamoPresentationProfile.PlaybackDurationSeconds;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = Damo.DamoPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(t => ReadSourceSingleTrack(t, SourceKeyExtent)).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("damo_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 1308 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("damo_exact_keys");
    }

    internal static ZhanmoSourceData ParseBladeBasic(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("blade_basic_profile_bytes");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectSourceSingleDuplicateProperties(doc.RootElement);
        return new ZhanmoSourceData(doc.RootElement, new BladeBasic.BladeBasicPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, BladeBasic.BladeBasicPresentationProfile profile)
    {
        profile.Validate(root); CastOffsetMilliseconds = 500;
        SourceKeyExtent = BladeBasic.BladeBasicPresentationProfile.KeyExtent;
        PlaybackDurationSeconds = BladeBasic.BladeBasicPresentationProfile.PlaybackDurationSeconds;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = BladeBasic.BladeBasicPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(t => ReadSourceSingleTrack(t, SourceKeyExtent)).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("blade_basic_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 1149 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("blade_basic_exact_keys");
    }

    internal static ZhanmoSourceData ParseStaffBasic(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("staff_basic_profile_bytes");
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectSourceSingleDuplicateProperties(doc.RootElement);
        return new ZhanmoSourceData(doc.RootElement, new StaffBasic.StaffBasicPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, StaffBasic.StaffBasicPresentationProfile profile)
    {
        profile.Validate(root); CastOffsetMilliseconds = 500;
        SourceKeyExtent = StaffBasic.StaffBasicPresentationProfile.KeyExtent;
        PlaybackDurationSeconds = StaffBasic.StaffBasicPresentationProfile.PlaybackDurationSeconds;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = StaffBasic.StaffBasicPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(t => ReadSourceSingleTrack(t, SourceKeyExtent)).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("staff_basic_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 781 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("staff_basic_exact_keys");
    }

    // NEW descriptor path only. The source object remains an independently validated curve asset;
    // no JSON skill relabeling, no new boolean, and no migration of existing skill profiles.
    internal ZhanmoSourceData(ZhanmoSourceData curves, Shixue.ShixuePresentationProfile presentation)
    {
        presentation.ValidateCurves(curves);
        Presentation = presentation;
        CastOffsetMilliseconds = presentation.CastOffsetMilliseconds;
        SourceKeyExtent = curves.SourceKeyExtent;
        PlaybackDurationSeconds = curves.PlaybackDurationSeconds;
        AppearanceId = curves.AppearanceId; UnitySizeId = curves.UnitySizeId; Gender = curves.Gender;
        ClipName = curves.ClipName; ModelPath = curves.ModelPath; SkeletonName = curves.SkeletonName;
        Tracks = curves.Tracks; OriginalClipSettings = curves.OriginalClipSettings;
    }

    // GS2429 only: original 136 curves preserved in JSON; exactly 8 non-skeleton mesh
    // channels remain explicitly unbound, as on the original merged SkeletonObj.
    internal static ZhanmoSourceData ParseShiduren(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("shiduren_profile_bytes");
        using var doc = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(doc.RootElement, new Shiduren.ShidurenPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, Shiduren.ShidurenPresentationProfile profile)
    {
        profile.Validate(root);
        IsShiduren = true; CastOffsetMilliseconds = 600;
        SourceKeyExtent = PlaybackDurationSeconds = 1.5000001;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = "skill_5d_01_m1"; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray()
            .Where(t => !t.GetProperty("Path").GetString()!.StartsWith("mod_m1_1004_", StringComparison.Ordinal))
            .Select(ReadTrack).ToArray();
        if (Tracks.Count != 128 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 128 ||
            Tracks.Select(t => t.Path).Distinct().Count() != 46 ||
            Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) != 2297)
            throw new InvalidDataException("shiduren_exact_skeleton_tracks");
    }

    internal static ZhanmoSourceData ParseQilin(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("qilin_profile_bytes");
        using var doc = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(doc.RootElement, new Qilin.QilinPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, Qilin.QilinPresentationProfile profile)
    {
        profile.Validate(root); IsQilin = true;
        CastOffsetMilliseconds = Qilin.QilinPresentationProfile.DefaultCastOffsetMilliseconds;
        SourceKeyExtent = PlaybackDurationSeconds = Qilin.QilinPresentationProfile.KeyExtent;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = Qilin.QilinPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(ReadTrack).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("qilin_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 1040 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("qilin_exact_keys");
    }

    internal static ZhanmoSourceData ParseYangu(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("yangu_profile_bytes");
        using var doc = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(doc.RootElement, new Yangu.YanguPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, Yangu.YanguPresentationProfile profile)
    {
        profile.Validate(root); IsYangu = true;
        // Existing scheduler property name: Yangu feedback follows effect Channel866,
        // while the original table Cast stage remains separately preserved as1732ms.
        CastOffsetMilliseconds = Yangu.YanguPresentationProfile.FeedbackOffsetMilliseconds;
        SourceKeyExtent = PlaybackDurationSeconds = Yangu.YanguPresentationProfile.KeyExtent;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = Yangu.YanguPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(ReadTrack).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("yangu_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 897 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("yangu_exact_keys");
    }

    internal static ZhanmoSourceData ParseTaying(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("taying_profile_bytes");
        using var doc = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(doc.RootElement, new Taying.TayingPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, Taying.TayingPresentationProfile profile)
    {
        profile.Validate(root); IsTaying = true;
        // Original effects838/839 both enter at Cast966ms, independently of Channel866 sound.
        CastOffsetMilliseconds = Taying.TayingPresentationProfile.FeedbackOffsetMilliseconds;
        SourceKeyExtent = PlaybackDurationSeconds = Taying.TayingPresentationProfile.KeyExtent;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = Taying.TayingPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(ReadTrack).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("taying_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 1201 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("taying_exact_keys");
    }

    internal static ZhanmoSourceData ParseWubu(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("wubu_profile_bytes");
        using var doc = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(doc.RootElement, new Wubu.WubuPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, Wubu.WubuPresentationProfile profile)
    {
        profile.Validate(root); IsWubu = true;
        // Original effect30 enters at Cast500ms, independently of Channel0 sound.
        CastOffsetMilliseconds = Wubu.WubuPresentationProfile.FeedbackOffsetMilliseconds;
        SourceKeyExtent = PlaybackDurationSeconds = Wubu.WubuPresentationProfile.KeyExtent;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = Wubu.WubuPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(ReadTrack).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("wubu_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 922 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("wubu_exact_keys");
    }

    internal static ZhanmoSourceData ParseYulong(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("yulong_profile_bytes");
        using var doc = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(doc.RootElement, new Yulong.YulongPresentationProfile());
    }
    private ZhanmoSourceData(JsonElement root, Yulong.YulongPresentationProfile profile)
    {
        profile.Validate(root); IsYulong = true;
        // Original effect77 enters at Cast566ms, independently of Channel0 sound.
        CastOffsetMilliseconds = Yulong.YulongPresentationProfile.FeedbackOffsetMilliseconds;
        SourceKeyExtent = PlaybackDurationSeconds = Yulong.YulongPresentationProfile.KeyExtent;
        AppearanceId = 1011; UnitySizeId = 1; Gender = "male";
        ClipName = Yulong.YulongPresentationProfile.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(ReadTrack).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("yulong_exact_skeleton_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length != 937 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("yulong_exact_keys");
    }

    // Mobile11001 foundation only. This wraps reviewed literal curves for the existing
    // actor lease/sampler; no SourceSingle proxy player, skill registry or gameplay timer.
    internal static ZhanmoSourceData FromUnarmed(Unarmed.UnarmedSourceData source) => new(source);
    private ZhanmoSourceData(Unarmed.UnarmedSourceData source)
    {
        ArgumentNullException.ThrowIfNull(source);
        CastOffsetMilliseconds = 667; // Original table evidence, never a receipt-producing timer.
        SourceKeyExtent = PlaybackDurationSeconds = Unarmed.UnarmedSourceData.KeyExtent;
        AppearanceId = Unarmed.UnarmedSourceData.AppearanceId; UnitySizeId = 1; Gender = "male";
        ClipName = Unarmed.UnarmedSourceData.ClipName; ModelPath = MaleModelPath; SkeletonName = "skeleton_m1";
        OriginalClipSettings = source.OriginalClipSettings;
        Tracks = Array.AsReadOnly(source.Tracks.Select(t => new Track(t.Path, t.Kind, t.Components, t.Original)).ToArray());
    }

    // Finite registry path only; all historical constructors, flags and parsers stay unchanged.
    // The same real sampler consumes these tracks, with semantic source identity rather than
    // hashes or an exact serialized byte count used as runtime playback gates.
    public static ZhanmoSourceData ParseSourceSingle(byte[] bytes,
        SourceSingle.SourceSinglePresentationProfile profile, int appearanceId = 1011)
    {
        ArgumentNullException.ThrowIfNull(bytes); ArgumentNullException.ThrowIfNull(profile);
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("source_single_profile_bytes");
        var body = profile.RequireBody(appearanceId);
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectSourceSingleDuplicateProperties(document.RootElement);
        return new ZhanmoSourceData(document.RootElement, profile, body);
    }

    private ZhanmoSourceData(JsonElement root, SourceSingle.SourceSinglePresentationProfile profile,
        SourceSingle.SourceSingleBodyVariant body)
    {
        profile.Validate(root, body);
        if (!profile.SupportsPlayback(body) ||
            body.SourcePaths.Count is < 1 or > 256 || body.SourcePaths.Distinct(StringComparer.Ordinal).Count() != body.SourcePaths.Count ||
            body.SourcePaths.Select(p => p.Split('/')[^1]).Distinct(StringComparer.Ordinal).Count() != body.SourcePaths.Count)
            throw new InvalidDataException("source_single_curve_descriptor_bounds");
        CastOffsetMilliseconds = profile.FeedbackOffsetMilliseconds;
        SourceKeyExtent = body.KeyExtent; PlaybackDurationSeconds = body.PlaybackDurationSeconds;
        AppearanceId = body.AppearanceId; UnitySizeId = body.UnitySizeId; Gender = body.Gender;
        ClipName = body.ClipName; ModelPath = body.ModelPath; SkeletonName = body.SkeletonName;
        OriginalClipSettings = root.GetProperty("OriginalClipSettings").Clone();
        var serializedTracks = root.GetProperty("Tracks");
        if (serializedTracks.GetArrayLength() is < 3 or > 768)
            throw new InvalidDataException("source_single_track_budget");
        var allTracks = serializedTracks.EnumerateArray().Select(t => ReadSourceSingleTrack(t, body.KeyExtent)).ToArray();
        if (allTracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != allTracks.Length)
            throw new InvalidDataException("source_single_duplicate_source_channel");
        body.ValidateChannelBindings();
        if (body.ChannelBindings.Count == 0)
        {
            Tracks = allTracks;
            if (Tracks.Count != body.SourcePaths.Count * 3 ||
                Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k, StringComparer.Ordinal)
                    .SequenceEqual(new[] { "Position", "Rotation", "Scale" }, StringComparer.Ordinal)))
                throw new InvalidDataException("source_single_complete_original_channels");
        }
        else
        {
            BasePoseChannels = body.ChannelBindings.Where(x => x.Disposition == SourceSingle.SourceSingleChannelDisposition.UseBasePose).ToArray();
            var bindings = body.ChannelBindings.Where(x => x.Disposition != SourceSingle.SourceSingleChannelDisposition.UseBasePose).ToDictionary(x => (x.Path, x.Kind));
            if (bindings.Count != allTracks.Length || allTracks.Any(t => !bindings.ContainsKey((t.Path, t.Kind))))
                throw new InvalidDataException("source_single_unaccounted_source_channel");
            Tracks = allTracks.Where(t => bindings[(t.Path, t.Kind)].Disposition == SourceSingle.SourceSingleChannelDisposition.Bind).ToArray();
            ExcludedSourceTracks = allTracks.Where(t => bindings[(t.Path, t.Kind)].Disposition == SourceSingle.SourceSingleChannelDisposition.ExcludeUnsupportedMesh).ToArray();
        }
        var paths = Tracks.Select(t => t.Path).Concat(BasePoseChannels.Select(x => x.Path)).Distinct(StringComparer.Ordinal).ToArray();
        if (Tracks.Count == 0 || Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != Tracks.Count ||
            !paths.OrderBy(p => p, StringComparer.Ordinal).SequenceEqual(body.SourcePaths.OrderBy(p => p, StringComparer.Ordinal), StringComparer.Ordinal))
            throw new InvalidDataException("source_single_unique_bound_paths");
        // Validate every source key, including explicit exclusions, before exposing any track.
        var times = allTracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length > 32768 || times.Min() != 0 || times.Max() != SourceKeyExtent)
            throw new InvalidDataException("source_single_key_extent_or_budget");
    }

    private static Track ReadSourceSingleTrack(JsonElement value, double keyExtent)
    {
        string path = value.GetProperty("Path").GetString() ?? "", kind = value.GetProperty("Kind").GetString() ?? "";
        int dimensions = kind switch { "Position" or "Scale" => 3, "Rotation" => 4, _ => 0 };
        var keys = value.GetProperty("Keys").EnumerateArray().ToArray();
        if (dimensions == 0 || path.Length is < 1 or > 2048 ||
            path.Split('/').Any(p => string.IsNullOrWhiteSpace(p) || p is "." or "..") ||
            keys.Length is < 1 or > 128 || value.GetProperty("PreInfinity").GetInt32() != 2 ||
            value.GetProperty("PostInfinity").GetInt32() != 2 || value.GetProperty("RotationOrder").GetInt32() != 4 ||
            keys.Any(k => k.GetArrayLength() != 8 || new[] { 1, 2, 3, 5, 6 }.Any(i => k[i].GetArrayLength() != dimensions) ||
                k[4].GetInt32() != 0 || k[7].GetInt32() != 0))
            throw new InvalidDataException("source_single_track_shape");
        var components = Enumerable.Range(0, dimensions).Select(i => new UnitySourceCurve(keys.Select(k =>
            new UnitySourceCurve.Key(k[0].GetDouble(), k[1][i].GetDouble(), k[2][i].GetDouble(), k[3][i].GetDouble(),
                k[4].GetInt32(), k[5][i].GetDouble(), k[6][i].GetDouble())), maximumKeyTime: keyExtent)).ToArray();
        return new Track(path, kind, components, value.Clone());
    }

    private static void RejectSourceSingleDuplicateProperties(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var properties = value.EnumerateObject().ToArray();
            if (properties.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count() != properties.Length)
                throw new InvalidDataException("source_single_duplicate_json_property");
            foreach (var property in properties) RejectSourceSingleDuplicateProperties(property.Value);
        }
        else if (value.ValueKind == JsonValueKind.Array)
            foreach (var item in value.EnumerateArray()) RejectSourceSingleDuplicateProperties(item);
    }

    private Track ReadTrack(JsonElement value)
    {
        string path = value.GetProperty("Path").GetString() ?? "", kind = value.GetProperty("Kind").GetString() ?? "";
        int dimensions = kind switch { "Position" or "Scale" => 3, "Rotation" => 4, _ => 0 };
        var keys = value.GetProperty("Keys").EnumerateArray().ToArray();
        if (dimensions == 0 || string.IsNullOrWhiteSpace(path) || path.Split('/').Any(p => string.IsNullOrWhiteSpace(p) || p is "." or "..") ||
            keys.Length is < 1 or > 128 || value.GetProperty("PreInfinity").GetInt32() != 2 || value.GetProperty("PostInfinity").GetInt32() != 2 ||
            keys.Any(k => k.GetArrayLength() != 8 || new[] { 1, 2, 3, 5, 6 }.Any(i => k[i].GetArrayLength() != dimensions) ||
                k[4].GetInt32() != 0 || k[7].GetInt32() != 0))
            throw new InvalidDataException("zhanmo_track_shape");
        var components = Enumerable.Range(0, dimensions).Select(i => new UnitySourceCurve(keys.Select(k =>
            new UnitySourceCurve.Key(k[0].GetDouble(), k[1][i].GetDouble(), k[2][i].GetDouble(), k[3][i].GetDouble(),
                k[4].GetInt32(), k[5][i].GetDouble(), k[6][i].GetDouble())),
                maximumKeyTime: IsYulong || IsWubu || IsTaying || IsYangu || IsQilin || IsShiduren || IsRanmu || IsTumo || IsYangyan || IsShanbeng || IsFengmo || IsDaxumi ? SourceKeyExtent : 1.00001)).ToArray();
        return new Track(path, kind, components, value.Clone());
    }

    public static ZhanmoSourceData Parse(byte[] bytes, int appearanceId = 1011)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("zhanmo_profile_bytes");
        using var document = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(document.RootElement, appearanceId);
    }

    internal static ZhanmoSourceData ParseRanmu(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("ranmu_profile_bytes");
        using var document = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(document.RootElement, 1011, ranmu: true);
    }

    internal static ZhanmoSourceData ParseTumo(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("tumo_profile_bytes");
        using var document = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(document.RootElement, 1011, tumo: true);
    }

    internal static ZhanmoSourceData ParseYangyan(byte[] bytes, int appearanceId)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("yangyan_profile_bytes");
        using var document = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(document.RootElement, appearanceId, yangyan: true);
    }

    internal static ZhanmoSourceData ParseShanbeng(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("shanbeng_profile_bytes");
        using var document = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(document.RootElement, 1011, shanbeng: true);
    }

    internal static ZhanmoSourceData ParseFengmo(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("fengmo_profile_bytes");
        using var document = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(document.RootElement, 1011, fengmo: true);
    }

    internal static ZhanmoSourceData ParseDaxumi(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("daxumi_profile_bytes");
        using var document = JsonDocument.Parse(bytes);
        return new ZhanmoSourceData(document.RootElement, 1011, daxumi: true);
    }

    public static ZhanmoSourceData Load(int appearanceId = 1011)
    {
        _ = ModelPathFor(appearanceId);
        string file = appearanceId == 1011 ? "zhanmo-m1.json" : "zhanmo-w1.json";
        return Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), Root + file, CancellationToken.None, 1_500_000), appearanceId);
    }

    internal static Vector3 Reflect(Vector3 value) => new(value.X, value.Y, -value.Z);
}
