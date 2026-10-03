using System.Buffers.Binary;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Recovered.GS.Configuration;

namespace Jianxia2.Server.GS.Maps;

public sealed class Recovered_MapInputException(string message) : FormatException(message);

/// <summary>Original region indices, with inclusive right/bottom; not Unity coordinates.</summary>
public readonly record struct Recovered_RegionRect(int Left, int Top, int Right, int Bottom)
{
    public int Width => checked(Right - Left + 1);
    public int Height => checked(Bottom - Top + 1);
    public int Count => checked(Width * Height);
}

public readonly record struct Recovered_RegionCoordinate(int X, int Y)
{
    // 0x6cde2a / 0x6cde3c: original region origin uses X<<9 and Y<<10.
    public long GsOriginX => (long)X * 512;
    public long GsOriginY => (long)Y * 1024;
    // 0x6d9afc..0x6d9b21: signed division truncates toward zero, not floor.
    public static Recovered_RegionCoordinate FromGsPosition(int x, int y) => new(x / 512, y / 1024);
}

/// <summary>Read-only, caller-selected map description; does not create a KSubWorld or NPC.</summary>
public sealed class Recovered_MapDescriptor
{
    private readonly byte[] _stem;
    private readonly byte[] _rawRect;
    public int MapId { get; }
    public Recovered_RegionRect Rect { get; }
    public ReadOnlyCollection<int> WorldAssignments { get; }
    public ReadOnlyCollection<int> MatchingServerIndices { get; }

    internal Recovered_MapDescriptor(int mapId, byte[] stem, byte[] rawRect, Recovered_RegionRect rect,
                                     int[] assignments, int[] matches)
    {
        MapId = mapId; _stem = (byte[])stem.Clone(); _rawRect = (byte[])rawRect.Clone(); Rect = rect;
        WorldAssignments = Array.AsReadOnly((int[])assignments.Clone());
        MatchingServerIndices = Array.AsReadOnly((int[])matches.Clone());
    }
    public byte[] CopyMapStemBytes() => (byte[])_stem.Clone();
    public byte[] CopyRawRectBytes() => (byte[])_rawRect.Clone();
    public byte[] GetWorPath() => [.. "\\maps\\"u8, .. _stem, .. ".wor"u8];
    public IEnumerable<Recovered_RegionCoordinate> EnumerateRegions()
    {
        for (int y = Rect.Top; y <= Rect.Bottom; y++)
            for (int x = Rect.Left; x <= Rect.Right; x++) yield return new(x, y);
    }
    public byte[] GetRegionPath(Recovered_RegionCoordinate region)
    {
        if (region.X < Rect.Left || region.X > Rect.Right || region.Y < Rect.Top || region.Y > Rect.Bottom)
            throw new Recovered_MapInputException("region outside inclusive map rectangle");
        byte[] suffix = Encoding.ASCII.GetBytes(string.Create(CultureInfo.InvariantCulture,
            $"\\v_{region.Y:D3}\\{region.X:D3}_Region_S.dat"));
        return [.. "\\maps\\"u8, .. _stem, .. suffix];
    }
}

public readonly record struct Recovered_RegionSection(int Index, uint RelativeOffset, uint Length, int AbsoluteOffset);

/// <summary>Exact pre-AddNpc fixed record, retaining unnamed fields and script payload.</summary>
public sealed class Recovered_FixedNpcRecord
{
    private readonly byte[] _raw80, _script;
    public int Index { get; }
    public int FileOffset { get; }
    public int GsPositionX => BinaryPrimitives.ReadInt32LittleEndian(_raw80.AsSpan(64));
    public int GsPositionY => BinaryPrimitives.ReadInt32LittleEndian(_raw80.AsSpan(68));
    public ushort RawUInt16At72 => BinaryPrimitives.ReadUInt16LittleEndian(_raw80.AsSpan(72));
    public ushort RawUInt16At74 => BinaryPrimitives.ReadUInt16LittleEndian(_raw80.AsSpan(74));
    public ushort RawUInt16At76 => BinaryPrimitives.ReadUInt16LittleEndian(_raw80.AsSpan(76));
    public ushort ScriptPayloadLength => BinaryPrimitives.ReadUInt16LittleEndian(_raw80.AsSpan(78));
    internal Recovered_FixedNpcRecord(int index, int fileOffset, ReadOnlySpan<byte> raw, ReadOnlySpan<byte> script)
    {
        Index = index; FileOffset = fileOffset; _raw80 = raw.ToArray(); _script = script.ToArray();
        if (raw[..32].IndexOf((byte)0) < 0 || raw.Slice(32, 32).IndexOf((byte)0) < 0)
            throw new Recovered_MapInputException("unterminated fixed-width NPC key/name is outside safe subset");
    }
    public byte[] CopyRaw80() => (byte[])_raw80.Clone();
    public byte[] CopyTemplateKeyBytes() => CString(_raw80.AsSpan(0, 32));
    public byte[] CopyDisplayNameBytes() => CString(_raw80.AsSpan(32, 32));
    public byte[] CopyScriptPayload() => (byte[])_script.Clone();
    public byte[] CopyScriptPathBytes() => CString(_script);
    private static byte[] CString(ReadOnlySpan<byte> data)
    {
        int end = data.IndexOf((byte)0);
        return (end < 0 ? data : data[..end]).ToArray();
    }
}

/// <summary>Descriptor for a supplied present member. Missing members are a caller observation.</summary>
public sealed class Recovered_RegionDescriptor
{
    private readonly byte[] _bytes;
    public bool LegacyShortFile { get; }
    public int HeaderBytes { get; }
    public uint NpcHeaderRaw4 { get; }
    public uint NpcHeaderRaw8 { get; }
    public ReadOnlyCollection<Recovered_RegionSection> Sections { get; }
    public ReadOnlyCollection<Recovered_FixedNpcRecord> FixedNpcRecords { get; }

    internal Recovered_RegionDescriptor(ReadOnlySpan<byte> data)
    {
        if (data.Length > Recovered_MapInputs.MaxRegionBytes)
            throw new Recovered_MapInputException("region exceeds byte budget");
        _bytes = data.ToArray(); data = _bytes;
        if (data.Length <= 51) // Original 0x6ce038 compares length <= 0x33.
        {
            LegacyShortFile = true;
            Sections = Array.AsReadOnly(Array.Empty<Recovered_RegionSection>());
            FixedNpcRecords = Array.AsReadOnly(Array.Empty<Recovered_FixedNpcRecord>());
            return;
        }
        uint count = U32(data, 0);
        Require(count >= 6 && count <= 64, "unsupported/unsafe region section count");
        Require(4UL + count * 8UL <= (ulong)data.Length, "truncated region directory");
        HeaderBytes = checked(4 + (int)count * 8);
        var sections = new Recovered_RegionSection[count];
        var occupied = new List<(int Start, int End)>();
        for (int i = 0; i < sections.Length; i++)
        {
            uint off = U32(data, 4 + i * 8), size = U32(data, 8 + i * 8);
            Require((ulong)off + size <= (ulong)(data.Length - HeaderBytes), "region section outside payload");
            int absolute = checked(HeaderBytes + (int)off);
            sections[i] = new(i, off, size, absolute);
            if (size != 0) occupied.Add((absolute, checked(absolute + (int)size)));
        }
        occupied.Sort((a, b) => a.Start.CompareTo(b.Start));
        for (int i = 1; i < occupied.Count; i++) Require(occupied[i - 1].End <= occupied[i].Start, "overlapping region sections");
        Sections = Array.AsReadOnly(sections);
        var records = new List<Recovered_FixedNpcRecord>();
        var section = sections[2]; // 0x6ce1d1..0x6ce20d selects directory pair #2.
        if (section.Length != 0)
        {
            Require(section.Length >= 12, "truncated fixed NPC section header");
            var bytes = data.Slice(section.AbsoluteOffset, (int)section.Length);
            int n = BinaryPrimitives.ReadInt32LittleEndian(bytes);
            Require(n >= 0 && n <= Recovered_MapInputs.MaxNpcRecords && n <= (bytes.Length - 12) / 80,
                    "invalid fixed NPC record count");
            NpcHeaderRaw4 = U32(bytes, 4); NpcHeaderRaw8 = U32(bytes, 8);
            int position = 12;
            for (int i = 0; i < n; i++)
            {
                Require(position <= bytes.Length - 80, "truncated fixed NPC 80-byte record");
                var record = bytes.Slice(position, 80);
                int length = BinaryPrimitives.ReadUInt16LittleEndian(record[78..]);
                Require(length <= 127, "script payload exceeds original 127-byte buffer limit");
                Require(length <= bytes.Length - position - 80, "truncated NPC script payload");
                records.Add(new(i, section.AbsoluteOffset + position, record, bytes.Slice(position + 80, length)));
                position += 80 + length;
            }
            Require(position == bytes.Length, "unconsumed fixed NPC section bytes");
        }
        FixedNpcRecords = Array.AsReadOnly(records.ToArray());
    }
    public byte[] CopyRawBytes() => (byte[])_bytes.Clone();
    public byte[] CopySectionBytes(int index)
    {
        var section = Sections[index];
        return _bytes.AsSpan(section.AbsoluteOffset, (int)section.Length).ToArray();
    }
    private static uint U32(ReadOnlySpan<byte> data, int at) => BinaryPrimitives.ReadUInt32LittleEndian(data[at..]);
    private static void Require(bool condition, string message)
    { if (!condition) throw new Recovered_MapInputException(message); }
}

public static class Recovered_MapInputs
{
    public const int MaxRegions = 100_000; // NEW bounded offline parsing limits.
    public const int MaxRegionBytes = 8 * 1024 * 1024;
    public const int MaxNpcRecords = 65_536;

    public static byte[] WorldsetPath(int serverCount)
    {
        if (serverCount is < 1 or > 16) throw new Recovered_MapInputException("original ServerCount range is 1..16");
        return Encoding.ASCII.GetBytes(string.Create(CultureInfo.InvariantCulture, $"\\maps\\worldset_{serverCount}.ini"));
    }

    /// <summary>Explicit caller-supplied plain bytes; selected server indices are not read from disk.</summary>
    public static Recovered_MapDescriptor DescribeMap(int mapId, byte[] mapList, byte[] worldset, byte[] wor,
                                                     int serverCount, ReadOnlySpan<int> selectedServerIndices)
    {
        _ = WorldsetPath(serverCount);
        if (mapId < 0 || selectedServerIndices.Length is < 1 or > 16)
            throw new Recovered_MapInputException("invalid map ID/server-index subset");
        var list = new KIniFile(mapList); var worlds = new KIniFile(worldset); var world = new KIniFile(wor);
        byte[] key = Encoding.ASCII.GetBytes(mapId.ToString(CultureInfo.InvariantCulture));
        var stemResult = list.Recovered_GetString("List"u8, key, capacity: 80);
        byte[] stem = stemResult.Recovered_CopyBytes();
        if (stemResult.Status != 1 || stem.Length == 0 || stem.Length >= 79)
            throw new Recovered_MapInputException("missing/empty/possibly truncated map stem");
        ValidateRelativeStem(stem);
        var assignmentResult = worlds.Recovered_GetString("WorldList"u8, [.. "World_"u8, .. key], capacity: 256);
        int[] assignments = assignmentResult.Status == 1
            ? ParseDefinedDecimalList(assignmentResult.Recovered_CopyBytes(), serverCount) : [];
        // Preserve duplicate assignment matches. Original loop can load a map more than once.
        int[] selected = selectedServerIndices.ToArray();
        int[] matches = assignments.Where(value => selected.Contains(value)).ToArray();
        var rawRect = world.Recovered_GetString("MAIN"u8, "rect"u8, capacity: 384);
        if (rawRect.Status != 1) throw new Recovered_MapInputException("missing MAIN/rect");
        byte[] rectBytes = rawRect.Recovered_CopyBytes();
        int[] r = ParseDefinedDecimalList(rectBytes, 4);
        if (r.Length != 4) throw new Recovered_MapInputException("rect requires four initialized integer values");
        if (r.Any(value => value is < 0 or > 65535) || r[2] < r[0] || r[3] < r[1])
            throw new Recovered_MapInputException("unsafe region rectangle bounds");
        var rect = new Recovered_RegionRect(r[0], r[1], r[2], r[3]);
        if ((long)rect.Width * rect.Height > MaxRegions) throw new Recovered_MapInputException("region count exceeds budget");
        return new(mapId, stem, rectBytes, rect, assignments, matches);
    }

    /// <summary>
    /// Safe decimal subset of original comma integer getters. Comma split/count
    /// evidenced at 0xf58ba6; original atol overflow/trailing junk is not emulated.
    /// At most the requested number of values is consumed, as in the source.
    /// </summary>
    public static int[] ParseDefinedDecimalList(ReadOnlySpan<byte> bytes, int maximum)
    {
        if (maximum is < 1 or > 16 || bytes.Length > 383 || bytes.IndexOf((byte)0) >= 0)
            throw new Recovered_MapInputException("invalid bounded decimal-list input");
        var values = new List<int>(); int start = 0;
        while (values.Count < maximum)
        {
            int delimiter = bytes[start..].IndexOf((byte)',');
            var item = delimiter < 0 ? bytes[start..] : bytes.Slice(start, delimiter);
            int a = 0, z = item.Length;
            while (a < z && IsSpace(item[a])) a++;
            while (z > a && IsSpace(item[z - 1])) z--;
            item = item[a..z];
            if (item.IsEmpty) throw new Recovered_MapInputException("empty decimal-list field outside safe subset");
            bool negative = item[0] == 45; int p = item[0] is 43 or 45 ? 1 : 0;
            if (p == item.Length) throw new Recovered_MapInputException("sign without integer digits");
            long value = 0;
            for (; p < item.Length; p++)
            {
                if (item[p] is < 48 or > 57) throw new Recovered_MapInputException("non-decimal list field");
                value = value * 10 + item[p] - 48;
                if (value > (negative ? 2147483648L : int.MaxValue)) throw new Recovered_MapInputException("decimal integer overflow");
            }
            values.Add((int)(negative ? -value : value));
            if (delimiter < 0) break;
            start += delimiter + 1;
        }
        return values.ToArray();
    }

    public static Recovered_RegionDescriptor ParseRegion(ReadOnlySpan<byte> originalRegionBytes) => new(originalRegionBytes);

    private static void ValidateRelativeStem(ReadOnlySpan<byte> stem)
    {
        int start = 0;
        for (int i = 0; i <= stem.Length; i++)
        {
            if (i < stem.Length && stem[i] is not (47 or 92)) continue;
            var part = stem[start..i];
            if (part.IsEmpty || part.SequenceEqual("."u8) || part.SequenceEqual(".."u8) || part.IndexOf((byte)':') >= 0)
                throw new Recovered_MapInputException("unsafe map stem component");
            start = i + 1;
        }
    }
    private static bool IsSpace(byte value) => value == 32 || value is >= 9 and <= 13;
}
