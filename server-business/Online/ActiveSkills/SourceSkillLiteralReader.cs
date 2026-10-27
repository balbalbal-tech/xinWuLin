// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Parses data, never runs Lua. Bounded literal tables follow the pinned helper's
// Line/default-factor/sentinel behavior; versioned methods preserve older fences.
// Reading a record cannot admit a skill, target, effect, or additional runtime level.
internal static class SourceSkillLiteralReader
{
    private static readonly string[] Categories = ["SKILL_LEVEL_BASE_ATTRIB", "SKILL_LEVEL_COST_ATTRIB", "SKILL_LEVEL_MISSLE_ATTRIB", "SKILL_MAGIC_DAMAGE_ATTRIB", "SKILL_MAGIC_STATE_ATTRIB", "SKILL_MAGIC_IMME_ATTRIB"];
    // Exact order/defaults from pinned GetSkillLevelData MAGIC_FACTORS, including M before X.
    private static readonly string[] Factors = ["damage_factor_a", "damage_factor_b", "damage_factor_c", "damage_factor_d", "damage_factor_e", "damage_factor_f", "damage_factor_m", "damage_factor_x", "damage_factor_y", "damage_factor_z", "probability_factor_a", "probability_factor_b", "probability_factor_c", "probability_factor_d", "probability_factor_x"];

    internal static int QueryMana(byte[] helper, byte[] script, int level, int sourceMaximumLevel)
    {
        var records = ReadLevel(helper, script, level, sourceMaximumLevel).Where(r => r.Category == Categories[1]).ToArray();
        if (records.Length != 1) throw new InvalidDataException("literal_skill_mana_record_count");
        var fields = records[0].Value.Split(',');
        if (fields.Length != 2 || fields[0] != "cost_mana_point" ||
            !int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out int value) || value is < 1 or > 1000000)
            throw new InvalidDataException("literal_skill_mana_shape");
        return value;
    }

    internal static IReadOnlyList<(string Category, int Index, string Value)> ReadLevel(byte[] helper, byte[] script, int level, int sourceMaximumLevel)
        => ReadLevelCore(helper,script,level,sourceMaximumLevel,false,true,true);

    // Preserve all helper-v3 output/rejection bytes; v4 only resolves bounded
    // comma-separated record constructors using byte-verified native SETMAP order.
    internal static IReadOnlyList<(string Category,int Index,string Value)> ReadLevelHelperV3(byte[] helper,byte[] script,int level,int sourceMaximumLevel)
        => ReadLevelCore(helper,script,level,sourceMaximumLevel,false,true,false);

    // Reproduce historical v1 canonical artifacts without rewriting their statuses.
    internal static IReadOnlyList<(string Category,int Index,string Value)> ReadLevelMillionV1(byte[] helper,byte[] script,int level,int sourceMaximumLevel)
        => ReadLevelCore(helper,script,level,sourceMaximumLevel,true,false,false);

    // Reproduce the signed-Int32 v2 cohorts with their original shape gates.
    internal static IReadOnlyList<(string Category,int Index,string Value)> ReadLevelInt32V2(byte[] helper,byte[] script,int level,int sourceMaximumLevel)
        => ReadLevelCore(helper,script,level,sourceMaximumLevel,false,false,false);

    private static IReadOnlyList<(string Category,int Index,string Value)> ReadLevelCore(byte[] helper,byte[] script,int level,int sourceMaximumLevel,bool millionV1,bool helperV3,bool lua4MapV4)
    {
        ArgumentNullException.ThrowIfNull(helper); ArgumentNullException.ThrowIfNull(script);
        if (sourceMaximumLevel is < 1 or > 1000 || level < 1 || level > sourceMaximumLevel)
            throw new ArgumentOutOfRangeException(nameof(level), "literal_skill_level_domain");
        if (helper.Length is < 1 or > 65536 || script.Length is < 1 or > 262144)
            throw new InvalidDataException("literal_skill_byte_budget");
        // This finite evaluator uses its versioned C# semantics, not arbitrary helper code.
        // Helper bytes are bounded provenance input; they are never executed or hash-attested.
        // Latin1 is a byte-preserving view. Original GB18030 is allowed in skipped comments only.
        var root = new Parser(Encoding.Latin1.GetString(SourceAssetBytes.WithoutBom(script)),millionV1,lua4MapV4).Read();
        if (root.Values.Count != 0 || root.Named.Count != Categories.Length || root.Named.Keys.Except(Categories, StringComparer.Ordinal).Any())
            throw Unsupported("category_set");
        var result = new List<(string Category, int Index, string Value)>();
        for (int category = 0; category < Categories.Length; category++)
        {
            var records = AsTable(root.Named[Categories[category]]);
            // Native helper queries ordinal records only; named category fields
            // do not become a repaired positional record in v3.
            if ((!helperV3 && records.Named.Count != 0) || records.Values.Count > 63) throw Unsupported("record_shape_or_budget");
            for (int i = 0; i < records.Values.Count; i++)
            {
                var record = AsTable(records.Values[i]); string value;
                if (category < 3)
                {
                    if (record.Named.Count != 0 || record.Values.Count != 2) throw Unsupported("numeric_record_shape");
                    value = Name(record.Values[0]) + "," + Curve(record.Values[1], level,helperV3).ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    if (record.Values.Count != 0 || !record.Named.ContainsKey("magic") || (!helperV3 && record.Named.Keys.Any(k => k != "magic" && !Factors.Contains(k, StringComparer.Ordinal))))
                        throw Unsupported("magic_record_shape");
                    // Pinned MAGIC_FACTORS queries only these names. V3 ignores
                    // other parsed literal fields, never promotes them to factors.
                    var values = new List<string> { Name(record.Named["magic"]) };
                    for (int factor = 0; factor < Factors.Length; factor++)
                        values.Add((record.Named.TryGetValue(Factors[factor], out var points) ? Curve(points, level,helperV3) : factor >= 13 ? 100 : 0).ToString(CultureInfo.InvariantCulture));
                    value = string.Join(',', values);
                }
                if (value.Length > 319) throw Unsupported("record_byte_budget");
                result.Add((Categories[category], i + 1, value));
            }
        }
        return result.AsReadOnly();
    }

    private static int Curve(object value, int level,bool helperV3)
    {
        var table = AsTable(value);
        if (table.Named.Count != 0 || table.Values.Count > 64 || (!helperV3 && table.Values.Count < 2)) throw Unsupported("curve_point_count");
        // Pinned Link returns -1 immediately when getn(points)<2; do not
        // invent a singleton constant or inspect a point the helper never reads.
        if(helperV3 && table.Values.Count<2)return -1;
        var points = new List<(int X, int Y)>();
        foreach (var item in table.Values)
        {
            var point = AsTable(item);
            if (point.Named.Count != 0 || point.Values.Count is < 2 or > 3 ||
                point.Values[0] is not int x || x is < 1 or > 1000 || point.Values[1] is not int y ||
                (point.Values.Count == 3 && point.Values[2] is not LineMarker) ||
                (points.Count > 0 && (x < points[^1].X || (!helperV3 && x == points[^1].X && y != points[^1].Y)))) throw Unsupported("curve_point_or_function");
            points.Add((x, y));
        }
        // Link selects the first enclosing segment, first segment below the domain,
        // and last above it. Every accepted segment is exactly helper Line.
        // V3 allows unselected repeated X values; selected division by zero
        // still fails the unchanged finite/result-domain check below.
        int end = points.Count - 1;
        for (int i = 1; i < points.Count; i++) if (level <= points[i].X) { end = i; break; }
        var a = points[end - 1]; var b = points[end];
        double actual = a.Y == b.Y ? b.Y : ((double)b.Y - a.Y) * (level - a.X) / (b.X - a.X) + a.Y;
        actual = Math.Floor(actual);
        if (!double.IsFinite(actual) || actual < int.MinValue || actual > int.MaxValue) throw Unsupported("curve_result_domain");
        return checked((int)actual);
    }
    private static Table AsTable(object value) => value as Table ?? throw Unsupported("expected_table");
    private static string Name(object value) => value is string s && s.Length is > 0 and <= 128 &&
        s.All(c => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '_')
        ? s : throw Unsupported("attribute_name");
    private static NotSupportedException Unsupported(string reason) => new("literal_skill_unsupported:" + reason);
    private sealed class Table
    {
        internal readonly List<object> Values = [];
        internal readonly Dictionary<string, object> Named = new(StringComparer.Ordinal);
    }
    private sealed class LineMarker { internal static readonly LineMarker Value = new(); }
    private sealed class Parser(string text,bool millionV1,bool lua4MapV4)
    {
        private int position, nodes;
        internal Table Read()
        {
            Identifier("Include"); Punctuation('(');
            if (String() != "\\script\\skill\\skillfunctions.lua") throw Unsupported("include");
            Punctuation(')'); Optional(';'); Identifier("SKILL"); Punctuation('=');
            var root = TableValue(0); Optional(';'); Skip();
            if (position != text.Length) throw Unsupported("trailing_code");
            return root;
        }
        private Table TableValue(int depth)
        {
            if (depth > 12 || ++nodes > 8192) throw Unsupported("parse_budget");
            Punctuation('{'); var result = new Table();
            var authored = new List<(string Key,object Value)>();
            int fieldCount = 0; bool duplicate = false, semicolon = false;
            Table Finish()
            {
                if (!duplicate) return result;
                // Native Lua4 separates record/list constructor parts with ';'.
                // V4 deliberately resolves only all-named, comma-separated parts;
                // do not guess precedence for mixed or multiple constructor parts.
                if (result.Values.Count != 0 || semicolon) throw Unsupported("duplicate_constructor_shape");
                result.Named.Clear();
                // GS recfields 0xf8ca13 flushes 31 pairs; SETMAP 0xf93f81
                // writes each batch backwards. Earlier key wins within a batch,
                // later batches overwrite earlier batches (not global first/last).
                for (int start = 0; start < authored.Count; start += 31)
                    for (int i = Math.Min(start + 31, authored.Count) - 1; i >= start; i--)
                        result.Named[authored[i].Key] = authored[i].Value;
                return result;
            }
            while (true)
            {
                Skip(); if (Optional('}')) return Finish();
                // Count authored fields, including overwritten entries, so duplicate
                // collapse never evades the existing 64-field construction budget.
                if ((lua4MapV4 ? fieldCount : result.Values.Count + result.Named.Count) >= 64) throw Unsupported("table_budget");
                fieldCount++;
                if (position < text.Length && IsStart(text[position]))
                {
                    int saved = position; string key = Identifier(); Skip();
                    if (Optional('='))
                    {
                        object value = Value(depth + 1);
                        if (!result.Named.TryAdd(key, value))
                        {
                            if (!lua4MapV4) throw Unsupported("duplicate_key");
                            duplicate = true;
                        }
                        authored.Add((key,value));
                    }
                    else { position = saved; result.Values.Add(Value(depth + 1)); }
                }
                else result.Values.Add(Value(depth + 1));
                Skip(); if (Optional('}')) return Finish();
                if (!Optional(','))
                {
                    if (!Optional(';')) throw Unsupported("table_separator");
                    semicolon = true;
                }
            }
        }
        private object Value(int depth)
        {
            if (++nodes > 8192) throw Unsupported("parse_budget");
            Skip(); if (position >= text.Length) throw Unsupported("unexpected_end");
            char c = text[position];
            if (c == '{') return TableValue(depth);
            if (c is '"' or '\'') return String();
            if (c == '-' || char.IsAsciiDigit(c))
            {
                int start = position++; while (position < text.Length && char.IsAsciiDigit(text[position])) position++;
                if (!int.TryParse(text.AsSpan(start, position - start), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int number) || (millionV1 && (number is < -1000000 or > 1000000)))
                    throw Unsupported("integer_domain");
                return number;
            }
            if (IsStart(c) && Identifier() == "Line") return LineMarker.Value;
            throw Unsupported("nonliteral_value");
        }
        private string String()
        {
            Skip(); if (position >= text.Length || text[position] is not ('"' or '\'')) throw Unsupported("expected_string");
            char quote = text[position++]; var output = new StringBuilder();
            while (position < text.Length)
            {
                char c = text[position++]; if (c == quote) return output.ToString();
                if (c == '\\')
                {
                    if (position >= text.Length) throw Unsupported("string_escape");
                    c = text[position++]; if (c is not ('\\' or '"' or '\'')) throw Unsupported("string_escape");
                }
                if (c < 32 || c > 126 || output.Length >= 256) throw Unsupported("string_domain");
                output.Append(c);
            }
            throw Unsupported("unterminated_string");
        }
        private void Identifier(string expected) { if (Identifier() != expected) throw Unsupported("statement"); }
        private string Identifier()
        {
            Skip(); int start = position;
            if (position >= text.Length || !IsStart(text[position])) throw Unsupported("identifier");
            position++; while (position < text.Length && (IsStart(text[position]) || char.IsAsciiDigit(text[position]))) position++;
            return text[start..position];
        }
        private static bool IsStart(char c) => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or '_';
        private void Punctuation(char c) { if (!Optional(c)) throw Unsupported("expected_" + c); }
        private bool Optional(char c) { Skip(); if (position < text.Length && text[position] == c) { position++; return true; } return false; }
        private void Skip()
        {
            while (position < text.Length)
            {
                if (text[position] is ' ' or '\t' or '\r' or '\n') { position++; continue; }
                if (position + 1 < text.Length && text[position] == '-' && text[position + 1] == '-')
                {
                    position += 2;
                    if (position < text.Length && text[position] == '[') throw Unsupported("long_comment");
                    while (position < text.Length && text[position] != '\n') position++;
                    continue;
                }
                break;
            }
        }
    }
}

// Text artifacts may differ by newline style or optional UTF8 BOM. These helpers
// enforce resource budgets only; they never compare historical length/digest pins.
internal static class SourceAssetBytes
{
    internal static byte[] ReadBounded(string path,int maximum)
    {
        if(maximum<1)throw new ArgumentOutOfRangeException(nameof(maximum));
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        long length=stream.Length;
        if(length is <1||length>maximum)throw new InvalidDataException("source_asset_file_size");
        var bytes=new byte[checked((int)length)];
        try{stream.ReadExactly(bytes);}
        catch(EndOfStreamException e){throw new InvalidDataException("source_asset_file_changed",e);}
        if(stream.ReadByte()!=-1)throw new InvalidDataException("source_asset_file_changed");
        Require(bytes,maximum,"source_asset_file_size");
        return bytes;
    }
    internal static void Require(ReadOnlySpan<byte> bytes,int maximum,string reason)
    {
        if(WithoutBom(bytes).Length is <1 || bytes.Length>maximum)throw new InvalidDataException(reason);
    }
    internal static ReadOnlySpan<byte> WithoutBom(ReadOnlySpan<byte> bytes)=>
        bytes.StartsWith(new byte[]{0xef,0xbb,0xbf})?bytes[3..]:bytes;
    internal static ReadOnlyMemory<byte> Json(byte[] bytes)=>
        bytes.AsMemory(bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?3:0);
    // Every property is unique throughout resource JSON, before any last-wins lookup.
    // JsonElement property names are case-sensitive; escaped spellings decode first.
    internal static void RejectDuplicateJsonProperties(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {
            var names=new HashSet<string>(StringComparer.Ordinal);
            foreach(var property in value.EnumerateObject())
            {
                if(!names.Add(property.Name))throw new InvalidDataException("source_asset_duplicate_json_property");
                RejectDuplicateJsonProperties(property.Value);
            }
        }
        else if(value.ValueKind==JsonValueKind.Array)
            foreach(var item in value.EnumerateArray())RejectDuplicateJsonProperties(item);
    }

}
