using Godot;
using System.Globalization;

namespace Jianxia2.Client.SkillVisual;

/// <summary>Original ParserCache SfxCfg contract, independently implemented from pinned jian2Code.
/// Numbers are source units; transforms are converted only at the Godot presentation boundary.</summary>
public sealed record SourceCastEffectBinding(string[] Names, bool Follow, string? Target, string? Socket,
    int DurationMs, float Scale, bool NoRotation, int DelayMs, Vector3 Offset, Vector3 Rotation,
    float DirectionalOffset, bool DelayTimeGetPos)
{
    public const string CodePin = "28a9d045635b830e32b03ef55364de13c1c4f6d8";
    public const string SortingLayer = "modle";
    public const int SortingOrder = 0;
    public const string Skill34 = "sfx_sl_skr3001_sf|false|self|$zuoshou;sfx_sl_skr3001_sf|false|self|$youshou";
    public const string MissingSkill34Mesh = "0000000deadbeef15deadf00d0000000";
    public static SourceCastEffectBinding[] Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new FormatException("empty_sfx_cfg");
        return text.Split(';').Select(row =>
        {
            var f = row.Split('|');
            if (f.Length > 12 || string.IsNullOrWhiteSpace(f[0])) throw new FormatException("invalid_sfx_cfg");
            string? Field(int i) => i < f.Length && f[i] != "null" ? f[i] : null;
            int Int(int i) => Field(i) is { } v ? int.Parse(v, CultureInfo.InvariantCulture) : 0;
            float Float(int i) => Field(i) is { } v ? float.Parse(v, CultureInfo.InvariantCulture) : 0;
            Vector3 Vec(int i)
            {
                if (Field(i) is not { } v) return Vector3.Zero;
                var p = v.Split(','); if (p.Length != 3) throw new FormatException("invalid_sfx_vector");
                return new(float.Parse(p[0], CultureInfo.InvariantCulture), float.Parse(p[1], CultureInfo.InvariantCulture), float.Parse(p[2], CultureInfo.InvariantCulture));
            }
            var names = f[0].Split('&');
            if (names.Any(string.IsNullOrWhiteSpace)) throw new FormatException("empty_sfx_name");
            var result = new SourceCastEffectBinding(names, Field(1) == "true", Field(2), Field(3), Int(4), Float(5),
                Field(6) is null || Field(6) == "NoRotation", Int(7), Vec(8), Vec(9), Float(10), Field(11) == "true");
            if (result.DurationMs < 0 || result.DelayMs < 0 || !float.IsFinite(result.Scale) || !result.Offset.IsFinite()
                || !result.Rotation.IsFinite() || !float.IsFinite(result.DirectionalOffset)) throw new FormatException("invalid_sfx_number");
            return result;
        }).ToArray();
    }
}
