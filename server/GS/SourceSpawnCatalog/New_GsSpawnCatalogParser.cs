using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.Server.GS.SourceSpawnCatalog;

internal sealed class New_GsSpawnCatalogParser
{
    internal static readonly Encoding Gbk = MakeEncoding();
    private static Encoding MakeEncoding()
    { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback); }
    internal static void Require(bool condition, string code)
    { if (!condition) throw new New_GsCatalogException(code); }
    internal static string Sha(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static string Text(ReadOnlySpan<byte> bytes)
    {
        try
        {
            string text = Gbk.GetString(bytes);
            // strcmp/hash must never change because a noncanonical byte sequence round-trips differently.
            Require(Gbk.GetBytes(text).AsSpan().SequenceEqual(bytes), "non_roundtripping_gbk"); return text;
        }
        catch (DecoderFallbackException) { throw new New_GsCatalogException("invalid_gbk"); }
    }
    internal static byte[] Encode(string value)
    { try { return Gbk.GetBytes(value); } catch (EncoderFallbackException) { throw new New_GsCatalogException("invalid_gbk_text"); } }
    internal static int Integer(string value, int min = 0, int max = 1_000_000)
    { Require(int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) && n >= min && n <= max, "integer_out_of_range"); return n; }
    internal sealed record IniValue(string Value, int Line);
    internal static Dictionary<string, Dictionary<string, IniValue>> Ini(byte[] bytes)
    {
        Require(bytes.Length <= 1_000_000, "ini_budget"); string text = Text(bytes);
        Require(!text.Contains('\0'), "ini_nul");
        var sections = new Dictionary<string, Dictionary<string, IniValue>>(StringComparer.Ordinal);
        Dictionary<string, IniValue>? current = null; int number = 0;
        foreach (string raw in text.Split('\n'))
        {
            number++; string line = raw.Trim(); if (line.Length == 0 || line.StartsWith(';')) continue;
            if (line.StartsWith('[') && line.EndsWith(']'))
            { current = new(StringComparer.Ordinal); Require(sections.TryAdd(line[1..^1], current), "ini_duplicate_section"); continue; }
            int split = line.IndexOf('='); Require(current is not null && split > 0, "ini_line");
            Require(current!.TryAdd(line[..split].Trim(), new(line[(split + 1)..].Trim(), number)), "ini_duplicate_key");
        }
        return sections;
    }
    internal static IniValue Value(Dictionary<string, Dictionary<string, IniValue>> ini, string section, string key)
    {
        if (!ini.TryGetValue(section, out var values) || !values.TryGetValue(key, out var value))
            throw new New_GsCatalogException("ini_missing:" + section + "/" + key);
        return value;
    }
    internal static uint U32(ReadOnlySpan<byte> bytes, int offset) => BinaryPrimitives.ReadUInt32LittleEndian(bytes[offset..]);
    internal static ushort U16(ReadOnlySpan<byte> bytes, int offset) => BinaryPrimitives.ReadUInt16LittleEndian(bytes[offset..]);
    internal static int I32(ReadOnlySpan<byte> bytes, int offset) => BinaryPrimitives.ReadInt32LittleEndian(bytes[offset..]);
    private static string CString(ReadOnlySpan<byte> bytes, bool allowEmpty = false)
    {
        int end = bytes.IndexOf((byte)0);
        Require(end >= (allowEmpty ? 0 : 1), "unterminated_or_empty_cstring");
        Require(!bytes[end..].ContainsAnyExcept((byte)0), "cstring_trailing_nonzero");
        return Text(bytes[..end]);
    }
    private static string Script(ReadOnlySpan<byte> bytes)
    { int zero = bytes.IndexOf((byte)0); return Text(zero < 0 ? bytes : bytes[..zero]); }
    internal static uint TemplateHash(ReadOnlySpan<byte> bytes)
    {
        if (bytes.IsEmpty) return 0;
        uint value = 0;
        for (int i = 0; i < bytes.Length; i++)
        {
            byte c = bytes[i]; if (c is >= 65 and <= 90) c += 32;
            int signed = c < 128 ? c : c - 256;
            value = unchecked(value + (uint)((i + 1) * signed));
            if (value >= 0x8000000B) value -= 0x8000000B;
            value = unchecked(0U - 17U * value);
        }
        return value ^ 0x12345678;
    }
    internal string[] Headers { get; }
    internal New_GsTemplateRow[] Rows { get; }
    private readonly Dictionary<uint, New_GsTemplateRow[]> byHash;
    private readonly bool identityReplacement;
    internal List<New_GsCatalogDiagnostic> Diagnostics { get; } = [];
    internal void Note(string code, string subject) => Diagnostics.Add(new(code, subject));
    internal New_GsSpawnCatalogParser(byte[] table, bool identityReplacement)
    {
        Require(table.Length is > 0 and <= 1_000_000, "template_table_budget");
        this.identityReplacement = identityReplacement;
        var rawRows = new List<byte[]>(); int start = 0;
        for (int i = 0; i < table.Length; i++)
        {
            if (table[i] != 10) continue;
            Require(i > start && table[i - 1] == 13, "template_crlf_required");
            rawRows.Add(table.AsSpan(start, i - start - 1).ToArray()); start = i + 1;
        }
        if (start < table.Length) rawRows.Add(table.AsSpan(start).ToArray());
        Require(rawRows.Count is >= 2 and <= 10001, "template_row_budget");
        Headers = Text(rawRows[0]).Split('\t');
        Require(Headers.Length == 54 && Sha(rawRows[0]) == "f50f41c33444a4a1dd9549d0100bb61a3b48566421d4d88dbaa498cf5a5a175a", "template_schema_unknown");
        Rows = new New_GsTemplateRow[rawRows.Count - 1];
        for (int i = 1; i < rawRows.Count; i++)
        {
            string row = Text(rawRows[i]); Require(row.IndexOfAny(['\0', '\r', '\n']) < 0, "template_row_control");
            string[] cells = row.Split('\t'); Require(cells.Length == Headers.Length, "template_row_shape");
            Rows[i - 1] = new(i + 1, Sha(rawRows[i]), cells, TemplateHash(Encode(cells[0])));
        }
        byHash = Rows.GroupBy(r => r.NativeLookupHash).ToDictionary(g => g.Key, g => g.ToArray());
        if (!identityReplacement) Note("name_replacement_unknown", "old/new replacement tables differ; no remapping synthesized");
    }
    private New_GsTemplateReference Resolve(string key)
    {
        uint hash = TemplateHash(Encode(key)); var candidates = byHash.GetValueOrDefault(hash) ?? [];
        var state = !identityReplacement ? New_GsTemplateResolution.NameReplacementUnknown : candidates.Length switch {
            0 => New_GsTemplateResolution.Unknown, 1 => New_GsTemplateResolution.Unique, _ => New_GsTemplateResolution.AmbiguousHash };
        if (state != New_GsTemplateResolution.Unique) Note("template_" + state, key);
        return new(key, hash, state, candidates);
    }
    internal (uint[] Header, New_GsDynamicRecord[] Records) Dynamic(byte[] bytes)
    {
        Require(bytes.Length is >= 12 and <= 8 * 1024 * 1024, "dat_size");
        uint[] header = [U32(bytes, 0), U32(bytes, 4), U32(bytes, 8)];
        Require(header[0] <= 10000, "dat_sort_budget");
        var records = new New_GsDynamicRecord[header[0]]; int offset = 12;
        for (int i = 0; i < records.Length; i++)
        {
            Require(offset <= bytes.Length - 72, "dat_truncated_header"); int recordOffset = offset;
            string key = CString(bytes.AsSpan(offset, 32)), name = CString(bytes.AsSpan(offset + 32, 32));
            byte raw64 = bytes[offset + 64], raw65 = bytes[offset + 65]; ushort raw66 = U16(bytes, offset + 66);
            short count = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(offset + 68)); int scriptLength = U16(bytes, offset + 70);
            Require(count >= 0, "dat_negative_signed_point_count");
            Require(offset + 72L + scriptLength + count * 8L <= bytes.Length, "dat_truncated_payload"); offset += 72;
            string script = Script(bytes.AsSpan(offset, scriptLength));
            string scriptHex = Convert.ToHexString(bytes.AsSpan(offset, scriptLength));
            if (scriptLength > 127) Note("script_native_length_branch_not_replayed", scriptHex);
            offset += scriptLength;
            var points = new New_GsSourcePoint[count];
            for (int p = 0; p < points.Length; p++, offset += 8) points[p] = new(p, offset, I32(bytes, offset), I32(bytes, offset + 4));
            if (count == 0) Note("dat_zero_anchors", i.ToString(CultureInfo.InvariantCulture));
            records[i] = new(i, recordOffset, Sha(bytes.AsSpan(recordOffset, offset - recordOffset)), name,
                Resolve(key), raw64, raw65, raw66, script, scriptHex, points);
        }
        Require(offset == bytes.Length, "dat_trailing_bytes"); return (header, records);
    }
    internal New_GsRegionCatalog Region(int x, int y, string path, New_GsCatalogSource source, byte[] bytes)
    {
        Require(bytes.Length is >= 52 and <= 8 * 1024 * 1024, "region_size");
        uint count = U32(bytes, 0); Require(count is >= 6 and <= 64, "region_directory_count");
        int headerBytes = 4 + checked((int)count * 8); Require(headerBytes <= bytes.Length, "region_directory_truncated");
        uint[] directory = new uint[count * 2]; var ranges = new List<(long Start, long End)>();
        for (int i = 0; i < directory.Length; i++) directory[i] = U32(bytes, 4 + i * 4);
        for (int i = 0; i < count; i++)
        {
            long begin = headerBytes + (long)directory[i * 2], end = begin + directory[i * 2 + 1];
            Require(begin <= bytes.Length && end <= bytes.Length, "region_section_bounds");
            if (begin != end) ranges.Add((begin, end));
        }
        ranges.Sort((a, b) => a.Start.CompareTo(b.Start));
        for (int i = 1; i < ranges.Count; i++) Require(ranges[i - 1].End <= ranges[i].Start, "region_sections_overlap");
        int offset = headerBytes + checked((int)directory[4]), size = checked((int)directory[5]);
        if (size == 0) return new(x, y, path, source, directory, [], []);
        Require(size >= 12, "region_npc_header_truncated"); int endOffset = offset + size;
        uint[] npcHeader = [U32(bytes, offset), U32(bytes, offset + 4), U32(bytes, offset + 8)];
        Require(npcHeader[0] <= 10000, "region_npc_count_unsupported"); offset += 12;
        var npcs = new New_GsFixedNpc[npcHeader[0]];
        for (int i = 0; i < npcs.Length; i++)
        {
            Require(offset <= endOffset - 80, "region_npc_record_truncated"); int recordOffset = offset;
            string key = CString(bytes.AsSpan(offset, 32)), name = CString(bytes.AsSpan(offset + 32, 32));
            int px = I32(bytes, offset + 64), py = I32(bytes, offset + 68);
            ushort raw72 = U16(bytes, offset + 72), raw74 = U16(bytes, offset + 74), raw76 = U16(bytes, offset + 76);
            int scriptLength = U16(bytes, offset + 78); offset += 80;
            Require(scriptLength <= endOffset - offset, "region_npc_script_truncated");
            string script = Script(bytes.AsSpan(offset, scriptLength));
            string scriptHex = Convert.ToHexString(bytes.AsSpan(offset, scriptLength));
            if (scriptLength > 127) Note("script_native_length_branch_not_replayed", scriptHex);
            offset += scriptLength;
            npcs[i] = new(i, recordOffset, Sha(bytes.AsSpan(recordOffset, offset - recordOffset)), Resolve(key), name,
                px, py, raw72, raw74, raw76, script, scriptHex);
        }
        Require(offset == endOffset, "region_npc_trailing_bytes"); return new(x, y, path, source, directory, npcHeader, npcs);
    }
}
