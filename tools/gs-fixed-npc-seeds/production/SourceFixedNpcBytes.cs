using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.Shared.SourceWorld.FixedNpcs;

internal static class SourceFixedNpcBytes
{
    internal static readonly Encoding Gbk = MakeEncoding();
    private static Encoding MakeEncoding() { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback); }
    internal static void Require(bool okay, string code) { if (!okay) throw new SourceFixedNpcException(code); }
    internal static string Sha(ReadOnlySpan<byte> b) => Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    internal static string Hex(ReadOnlySpan<byte> b) => Convert.ToHexString(b).ToLowerInvariant();
    internal static string GitBlob(byte[] b) => Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes("blob " + b.Length.ToString(CultureInfo.InvariantCulture) + "\0").Concat(b).ToArray())).ToLowerInvariant();
    internal static string Digest(Action<BinaryWriter> write)
    {
        using var stream = new MemoryStream(); using (var writer = new BinaryWriter(stream, new UTF8Encoding(false, true), true)) write(writer);
        return Sha(stream.ToArray());
    }
    internal static string Text(ReadOnlySpan<byte> bytes)
    {
        try { string s = Gbk.GetString(bytes); Require(Gbk.GetBytes(s).AsSpan().SequenceEqual(bytes), "non_roundtripping_gbk"); return s; }
        catch (DecoderFallbackException) { throw new SourceFixedNpcException("invalid_gbk"); }
        catch (EncoderFallbackException) { throw new SourceFixedNpcException("invalid_gbk"); }
    }
    internal static int LoadInteger(string raw, int emptyDefault)
    {
        if (raw.Length == 0) return emptyDefault;
        int start = raw[0] is '+' or '-' ? 1 : 0;
        Require(start < raw.Length && !raw.AsSpan(start).ContainsAnyExceptInRange('0', '9') &&
            int.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _), "invalid_integer");
        return int.Parse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
    }
    internal static uint NativeHash(ReadOnlySpan<byte> bytes)
    {
        if (bytes.IsEmpty) return 0; uint value = 0;
        for (int i = 0; i < bytes.Length; i++) { byte c = bytes[i]; if (c is >= 65 and <= 90) c += 32;
            int signed = c < 128 ? c : c - 256; value = unchecked(value + (uint)((i + 1) * signed));
            if (value >= 0x8000000b) value -= 0x8000000b; value = unchecked(0U - 17U * value); }
        return value ^ 0x12345678;
    }
    internal sealed record Row(int Line, byte[] Bytes, string[] Cells, uint KeyHash);
    internal static (string[] Headers, Row[] Rows) ParseTable(byte[] table)
    {
        var lines = new List<byte[]>(); int start = 0;
        for (int i = 0; i < table.Length; i++) if (table[i] == 10) {
            Require(i > start && table[i - 1] == 13, "table_crlf"); lines.Add(table.AsSpan(start, i - start - 1).ToArray()); start = i + 1;
        }
        if (start < table.Length) lines.Add(table.AsSpan(start).ToArray());
        Require(lines.Count == 4953, "table_row_count");
        Require(Sha(lines[0]) == SourceFixedNpcPlanner.PinnedHeaderSha256, "table_header");
        string[] headers = Text(lines[0]).Split('\t'); Require(headers.Length == 54, "header_shape");
        var rows = new Row[lines.Count - 1];
        for (int i = 1; i < lines.Count; i++) { string text = Text(lines[i]);
            Require(text.IndexOfAny(['\0', '\r', '\n']) < 0, "table_row_control"); string[] cells = text.Split('\t');
            Require(cells.Length == 54, "table_row_shape"); rows[i - 1] = new(i + 1, lines[i], cells, NativeHash(Gbk.GetBytes(cells[0]))); }
        return (headers, rows);
    }
    private static string CString(ReadOnlySpan<byte> bytes, bool allowEmpty, string field)
    {
        int zero = bytes.IndexOf((byte)0); Require(zero >= (allowEmpty ? 0 : 1), field + "_unterminated_or_empty");
        Require(!bytes[zero..].ContainsAnyExcept((byte)0), field + "_nonzero_padding"); return Text(bytes[..zero]);
    }
    internal sealed record RecordData(string Key, uint KeyHash, string Name, string NameHex, uint NameHash,
        int X, int Y, ushort Raw72, ushort Raw74, ushort Raw76, ushort ScriptLength, string Script, string ScriptHex);
    internal static RecordData ParseRecord(ReadOnlySpan<byte> b)
    {
        Require(b.Length >= 80, "record_truncated_prefix"); ushort scriptLength = BinaryPrimitives.ReadUInt16LittleEndian(b[78..]);
        Require(b.Length == 80 + scriptLength, "record_length");
        // NEW conservative profile matching the audited source, not emulation of native >127 read branching.
        Require(scriptLength is > 0 and <= 79, "script_new_profile_length");
        string key = CString(b[..32], false, "template"), name = CString(b.Slice(32, 32), false, "name");
        var scriptBytes = b[80..]; Require(scriptBytes[^1] == 0 && scriptBytes[..^1].IndexOf((byte)0) < 0, "script_terminator");
        string script = Text(scriptBytes[..^1]); Require(script.Length > 0, "script_empty");
        byte[] keyBytes = Gbk.GetBytes(key), nameBytes = Gbk.GetBytes(name);
        return new(key, NativeHash(keyBytes), name, Hex(nameBytes), NativeHash(nameBytes),
            BinaryPrimitives.ReadInt32LittleEndian(b[64..]), BinaryPrimitives.ReadInt32LittleEndian(b[68..]),
            BinaryPrimitives.ReadUInt16LittleEndian(b[72..]), BinaryPrimitives.ReadUInt16LittleEndian(b[74..]),
            BinaryPrimitives.ReadUInt16LittleEndian(b[76..]), scriptLength, script, Hex(scriptBytes[..^1]));
    }
    internal sealed record RegionRecord(int Index, int Offset, byte[] Bytes, RecordData Data);
    internal sealed record RegionData(uint[] Directory, uint[] Header, RegionRecord[] Records);
    internal static RegionData ParseRegion(byte[] b)
    {
        Require(b.Length >= 52 && b.Length <= 128 * 1024, "region_size");
        uint count = BinaryPrimitives.ReadUInt32LittleEndian(b); Require(count is >= 6 and <= 64, "region_directory_count");
        int headerBytes = 4 + (int)count * 8; Require(headerBytes <= b.Length, "region_directory_truncated");
        var directory = new uint[count * 2]; var ranges = new List<(long Start, long End)>();
        for (int i = 0; i < directory.Length; i++) directory[i] = BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(4 + i * 4));
        for (int i = 0; i < count; i++) { long begin = headerBytes + (long)directory[i * 2], end = begin + directory[i * 2 + 1];
            Require(begin <= b.Length && end <= b.Length, "region_section_bounds"); if (begin != end) ranges.Add((begin, end)); }
        ranges.Sort((a, z) => a.Start.CompareTo(z.Start));
        for (int i = 1; i < ranges.Count; i++) Require(ranges[i - 1].End <= ranges[i].Start, "region_section_overlap");
        int offset = headerBytes + (int)directory[4], size = (int)directory[5]; Require(size >= 12, "region_fixed_header"); int endOffset = offset + size;
        uint[] header = [BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(offset)), BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(offset + 4)), BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(offset + 8))];
        Require(header[0] is > 0 and <= 1000, "region_fixed_count"); var records = new RegionRecord[header[0]]; offset += 12;
        for (int i = 0; i < records.Length; i++) { Require(offset <= endOffset - 80, "region_record_prefix_truncated");
            int length = 80 + BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(offset + 78)); Require(length <= endOffset - offset, "region_record_tail_truncated");
            byte[] record = b.AsSpan(offset, length).ToArray(); records[i] = new(i, offset, record, ParseRecord(record)); offset += length; }
        Require(offset == endOffset, "region_fixed_trailing_bytes"); return new(directory, header, records);
    }
}
