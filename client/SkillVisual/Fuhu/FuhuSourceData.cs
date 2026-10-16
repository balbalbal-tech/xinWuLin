using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Fuhu;

/// <summary>Exact original male1 transform curves. The unresolved Sprite19 hit emitter stays closed.</summary>
public sealed class FuhuSourceData
{
    public const string Root = "SkillVisual/Fuhu/Source/", ClipName = "skill_sl_2001_m1";
    public const double KeyExtent = 1.0666667, SerializedClipStopTime = 1;
    public const string ProfileHash = "7be59374ac8f1882fe12021e3d3b4e5e8bcfd583ccf6371a076641acaf25bc30";
    public const string DamageSoundHash = "62c3a0ecc787b01e9216c5ef40c5d65798450c585bcffb77c0822e8d70410617";
    public const string HitDiagnostic = "original_hit_unresolved_sprite_shape19_null_reference";
    public sealed record Track(string Path, string Kind, UnitySourceCurve[] Components)
    {
        public string BoneName => Path.Split('/')[^1];
        public Vector3 Vector(double time) => new((float)Components[0].Sample(time), (float)Components[1].Sample(time), (float)Components[2].Sample(time));
        public Quaternion Rotation(double time) => new Quaternion(-(float)Components[0].Sample(time), -(float)Components[1].Sample(time),
            (float)Components[2].Sample(time), (float)Components[3].Sample(time)).Normalized();
    }
    public IReadOnlyList<Track> Tracks { get; }
    private FuhuSourceData(JsonElement root)
    {
        if (root.GetProperty("Version").GetInt32() != 1 || root.GetProperty("GsRootId").GetInt32() != 46 ||
            root.GetProperty("UnitySpellId").GetInt32() != 11046 || root.GetProperty("Clip").GetString() != ClipName ||
            root.GetProperty("ClipKeyExtent").GetDouble() != KeyExtent || root.GetProperty("SerializedClipStopTime").GetDouble() != SerializedClipStopTime ||
            root.GetProperty("HitStatus").GetString() != "UnresolvedSpriteShape19NullReference")
            throw new InvalidDataException("fuhu_original_profile_identity");
        Tracks = root.GetProperty("Tracks").EnumerateArray().Select(t =>
        {
            string path = t.GetProperty("Path").GetString() ?? "", kind = t.GetProperty("Kind").GetString() ?? "";
            int dims = kind switch { "Rotation" => 4, "Position" or "Scale" => 3, _ => 0 };
            var keys = t.GetProperty("Keys").EnumerateArray().ToArray();
            if (dims == 0 || string.IsNullOrWhiteSpace(path) || keys.Length is < 1 or > 128 ||
                keys.Any(k => k.GetArrayLength() != 4 || Enumerable.Range(1, 3).Any(i => k[i].GetArrayLength() != dims)))
                throw new InvalidDataException("fuhu_original_track_shape");
            return new Track(path, kind, Enumerable.Range(0, dims).Select(i => new UnitySourceCurve(keys.Select(k =>
                new UnitySourceCurve.Key(k[0].GetDouble(), k[1][i].GetDouble(), k[2][i].GetDouble(), k[3][i].GetDouble())))).ToArray());
        }).ToArray();
        if (Tracks.Count != 123 || Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.BoneName, t.Kind)).Distinct().Count() != 123 || Tracks.Select(t => t.Path).Distinct().Count() != 41)
            throw new InvalidDataException("fuhu_original_track_coverage");
    }
    public static FuhuSourceData Load()
    {
        using var doc = JsonDocument.Parse(ReadVerified("fuhu-source.json", ProfileHash, 250_000));
        return new FuhuSourceData(doc.RootElement);
    }
    internal static byte[] ReadVerified(string path, string hash, int bound)
    {
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), Root + path, CancellationToken.None, bound);
        if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != hash)
            throw new InvalidDataException("fuhu_original_asset_digest:" + path);
        return bytes;
    }
    internal static Vector3 Reflect(Vector3 value) => new(value.X, value.Y, -value.Z);
}
