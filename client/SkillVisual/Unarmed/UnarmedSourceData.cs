using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.Unarmed;

/// <summary>Original mobile11001 male1011 source data only; no GS root or damage clock.</summary>
public sealed class UnarmedSourceData
{
    public const int DisplaySkillId = 11001, AppearanceId = 1011;
    public const string ClipName = "act_k1_m1", Root = "SkillVisual/Unarmed/Source/";
    public const string ModelPath = "res://assets/characters/player_unity_1011.gltf";
    public const double KeyExtent = 1.0666667, SerializedStopTime = 1;
    public const string ChannelSoundPath = "SkillVisual/Yulong/Source/quan.ogg";
    public const string HurtSoundPath = "SkillVisual/SourceSingle/Source/yjpfqB.ogg";
    public sealed record Track(string Path, string Kind, UnitySourceCurve[] Components, JsonElement Original);
    public IReadOnlyList<Track> Tracks { get; }
    public JsonElement OriginalClipSettings { get; }
    public static UnarmedSourceData Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length is < 1 or > 1_500_000) throw new InvalidDataException("unarmed_source_bytes");
        using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 24 });
        RejectDuplicateProperties(document.RootElement);
        return new(document.RootElement);
    }
    private UnarmedSourceData(JsonElement r)
    {
        if (r.GetProperty("Version").GetInt32() != 1 || r.GetProperty("UnitySpellId").GetInt32() != DisplaySkillId ||
            r.GetProperty("AppearanceId").GetInt32() != AppearanceId || r.GetProperty("Clip").GetString() != ClipName ||
            r.GetProperty("SourceKeyExtent").GetDouble() != KeyExtent || r.GetProperty("SerializedStopTime").GetDouble() != SerializedStopTime ||
            r.GetProperty("SampleRate").GetInt32() != 30 || r.GetProperty("OriginalGameplayRestored").GetBoolean() ||
            !r.GetProperty("DefaultStageDurationsMs").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(new[] { 0, 667, 400, 0 }) ||
            r.GetProperty("ChannelSound").GetString() != "quan" || r.GetProperty("PositiveHurtSound").GetString() != "yjpfqB" ||
            r.GetProperty("OriginalEvents").GetArrayLength() != 0)
            throw new InvalidDataException("unarmed_source_identity");
        OriginalClipSettings = r.GetProperty("OriginalClipSettings").Clone();
        if (OriginalClipSettings.GetProperty("m_StartTime").GetDouble() != 0 ||
            OriginalClipSettings.GetProperty("m_StopTime").GetDouble() != SerializedStopTime ||
            OriginalClipSettings.GetProperty("m_LoopTime").GetInt32() != 0) throw new InvalidDataException("unarmed_clip_settings");
        if (r.GetProperty("Tracks").GetArrayLength() != 123) throw new InvalidDataException("unarmed_track_count");
        Tracks = Array.AsReadOnly(r.GetProperty("Tracks").EnumerateArray().Select(ReadTrack).ToArray());
        if (Tracks.Select(t => (t.Path, t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => (t.Path.Split('/')[^1], t.Kind)).Distinct().Count() != 123 ||
            Tracks.Select(t => t.Path).Distinct().Count() != 41 ||
            Tracks.GroupBy(t => t.Path).Any(g => !g.Select(t => t.Kind).OrderBy(k => k).SequenceEqual(new[] { "Position", "Rotation", "Scale" })))
            throw new InvalidDataException("unarmed_complete_source_tracks");
        var times = Tracks.SelectMany(t => t.Original.GetProperty("Keys").EnumerateArray().Select(k => k[0].GetDouble())).ToArray();
        if (times.Length > 32768 || times.Min() != 0 || times.Max() != KeyExtent) throw new InvalidDataException("unarmed_full_key_tail");
    }
    private static Track ReadTrack(JsonElement value)
    {
        string path = value.GetProperty("Path").GetString() ?? "", kind = value.GetProperty("Kind").GetString() ?? "";
        int dims = kind switch { "Rotation" => 4, "Position" or "Scale" => 3, _ => 0 };
        var keys = value.GetProperty("Keys").EnumerateArray().ToArray();
        if (dims == 0 || path.Length is < 1 or > 2048 || path.Split('/').Any(p => string.IsNullOrEmpty(p) || p is "." or "..") ||
            keys.Length is < 1 or > 128 || value.GetProperty("PreInfinity").GetInt32() != 2 ||
            value.GetProperty("PostInfinity").GetInt32() != 2 || value.GetProperty("RotationOrder").GetInt32() != 4 ||
            keys.Any(k => k.GetArrayLength() != 8 || new[] { 1, 2, 3, 5, 6 }.Any(i => k[i].GetArrayLength() != dims) ||
                k[4].GetInt32() != 0 || k[7].GetInt32() != 0)) throw new InvalidDataException("unarmed_track_shape");
        var curves = Enumerable.Range(0, dims).Select(i => new UnitySourceCurve(keys.Select(k => new UnitySourceCurve.Key(
            k[0].GetDouble(), k[1][i].GetDouble(), k[2][i].GetDouble(), k[3][i].GetDouble(), k[4].GetInt32(), k[5][i].GetDouble(), k[6][i].GetDouble())), maximumKeyTime: KeyExtent)).ToArray();
        return new(path, kind, curves, value.Clone());
    }
    private static void RejectDuplicateProperties(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var properties = value.EnumerateObject().ToArray();
            if (properties.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count() != properties.Length)
                throw new InvalidDataException("unarmed_duplicate_property");
            foreach (var property in properties) RejectDuplicateProperties(property.Value);
        }
        else if (value.ValueKind == JsonValueKind.Array)
            foreach (var item in value.EnumerateArray()) RejectDuplicateProperties(item);
    }
}
