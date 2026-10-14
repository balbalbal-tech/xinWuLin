using System.Buffers.Binary;
using System.Collections.ObjectModel;

namespace Jianxia2.GS;

/// <summary>Malformed/unsupported static package data. No original executable is loaded.</summary>
public sealed class Recovered_KapkException(string message) : FormatException(message);

/// <summary>Exact 16-byte directory fields. Method names are inferred, not recovered symbols.</summary>
public readonly record struct Recovered_KapkEntry(uint FileId, uint Offset, uint DecodedSize, uint SizeFlags)
{
    public uint StoredSize => SizeFlags & Recovered_KapkArchive.SizeMask;
    public uint Method => SizeFlags & Recovered_KapkArchive.MethodMask;
}

/// <summary>
/// Original KAPK byte reader. Actual ELF class symbols include KPackList, KPackFile,
/// XPackFile, but individual recovered method names/ownership are not proven.
/// See ADDRESS_MAP.md; the Recovered_ prefix avoids claiming original method names.
/// This class selects no loose-file/package precedence and performs no text decoding.
/// </summary>
public sealed class Recovered_KapkArchive
{
    public const uint SizeMask = 0x07FFFFFF; // 0xf82b4b and 0xf8397d
    public const uint MethodMask = 0xF0000000;
    public const uint StoredMethod = 0;
    public const uint FragmentedMethod = 0x10000000;
    public const uint CompressedMethod = 0x20000000;
    public const int MaxArchiveBytes = 512 * 1024 * 1024;
    public const int MaxEntryBytes = 32 * 1024 * 1024;
    public const int MaxEntries = 1_000_000;
    public const ulong MaxTotalOutputBytes = 512 * 1024 * 1024;
    public const int MaxFragments = 65536;

    private readonly byte[] _bytes;
    private readonly Recovered_KapkEntry[] _entries;
    public ReadOnlyCollection<Recovered_KapkEntry> Entries { get; }
    public uint IndexOffset { get; }
    public uint DataOffset { get; }
    public uint DirectoryCrc32 { get; }
    public uint OpaqueHeaderWord20 { get; }
    public uint OpaqueHeaderWord24 { get; }
    public uint OpaqueHeaderWord28 { get; }
    public ulong TotalDecodedBytes { get; }

    /// <summary>Copies bounded input bytes so later caller mutation cannot alter validation.</summary>
    public Recovered_KapkArchive(ReadOnlySpan<byte> bytes)
    {
        Require(bytes.Length >= 32 && bytes.Length <= MaxArchiveBytes, "archive size outside supported bounds");
        _bytes = bytes.ToArray();
        bytes = _bytes; // Validate the private copy, including concurrent caller mutation.
        Require(bytes[..4].SequenceEqual("KAPK"u8), "invalid KAPK signature");
        uint count = U32(bytes, 4);
        Require(count > 0 && count <= MaxEntries, "invalid directory entry count");
        IndexOffset = U32(bytes, 8);
        DataOffset = U32(bytes, 12);
        Require(DataOffset >= 32 && DataOffset <= IndexOffset &&
                (ulong)IndexOffset + (ulong)count * 16 == (ulong)bytes.Length,
                "directory/data bounds or trailing bytes invalid");
        DirectoryCrc32 = U32(bytes, 16);
        // Empirically equals CRC32 in both original packages. Original 0xf81bc4
        // does not verify it; this is the documented offline safety hardening.
        Require(Crc32(bytes[(int)IndexOffset..]) == DirectoryCrc32,
                "directory CRC32 differs from header +0x10");
        OpaqueHeaderWord20 = U32(bytes, 20);
        OpaqueHeaderWord24 = U32(bytes, 24);
        OpaqueHeaderWord28 = U32(bytes, 28);
        _entries = new Recovered_KapkEntry[count];
        var ranges = new List<(uint Start, uint End)>((int)count);
        for (int i = 0; i < _entries.Length; i++)
        {
            int index = (int)IndexOffset + i * 16;
            var entry = new Recovered_KapkEntry(U32(bytes, index), U32(bytes, index + 4),
                                               U32(bytes, index + 8), U32(bytes, index + 12));
            Require(i == 0 || entry.FileId > _entries[i - 1].FileId, "directory IDs are not strictly increasing");
            Require((entry.SizeFlags & 0x08000000) == 0, "unresolved size flag bit 27");
            Require(entry.Method is StoredMethod or FragmentedMethod or CompressedMethod,
                    "unsupported entry method flags");
            Require(entry.DecodedSize <= MaxEntryBytes, "entry output size exceeds limit");
            Require(entry.Offset >= DataOffset && entry.Offset <= IndexOffset &&
                    entry.StoredSize <= IndexOffset - entry.Offset, "entry data outside archive data area");
            Require(entry.Method != StoredMethod || entry.DecodedSize == entry.StoredSize,
                    "stored entry size mismatch");
            TotalDecodedBytes += entry.DecodedSize;
            Require(TotalDecodedBytes <= MaxTotalOutputBytes, "aggregate declared output exceeds limit");
            if (entry.StoredSize != 0)
                ranges.Add((entry.Offset, entry.Offset + entry.StoredSize));
            _entries[i] = entry;
        }
        RequireNoOverlap(ranges, "overlapping entry ranges");
        Entries = Array.AsReadOnly(_entries);
    }

    /// <summary>Optional bounded file adapter. Reads only package bytes, never loads code.</summary>
    public static Recovered_KapkArchive Open(string filename)
    {
        using var stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
        Require(stream.Length >= 32 && stream.Length <= MaxArchiveBytes, "archive size outside supported bounds");
        byte[] bytes = new byte[(int)stream.Length];
        stream.ReadExactly(bytes);
        Require(stream.ReadByte() == -1, "archive changed length while reading");
        return new Recovered_KapkArchive(bytes);
    }

    /// <summary>Exact uint32/signed-char hash at 0xf5680b; caller supplies original bytes.</summary>
    public static uint FilenameHash(ReadOnlySpan<byte> path)
    {
        Require(path.Length is > 0 and <= 259 && path.IndexOf((byte)0) < 0,
                "path must contain 1..259 non-NUL bytes");
        uint value = 0;
        for (int i = 0; i < path.Length; i++)
        {
            byte current = path[i];
            if (current is >= 65 and <= 90) current += 32;
            else if (current == 47) current = 92;
            int signed = current < 128 ? current : current - 256;
            value = unchecked(value + (uint)((i + 1) * signed));
            if (value >= 0x8000000B) value -= 0x8000000B;
            value = unchecked(0U - 17U * value);
        }
        return value ^ 0x12345678;
    }

    /// <summary>
    /// Explicit archive-absolute paths only. Relative paths depend on mutable GS
    /// cwd state; empty/dot segments fail rather than invent that engine state.
    /// This subset and the byte hash exactly match the frozen Python adapter.
    /// </summary>
    public static void ValidateAbsolutePath(ReadOnlySpan<byte> path)
    {
        _ = FilenameHash(path); // Bound work before scanning components.
        Require(path.Length > 0 && IsSeparator(path[0]), "archive lookup requires an explicit leading separator");
        int start = 1;
        for (int i = 1; i <= path.Length; i++)
        {
            if (i < path.Length && !IsSeparator(path[i])) continue;
            ReadOnlySpan<byte> component = path[start..i];
            Require(component.Length > 0 && !component.SequenceEqual("."u8) && !component.SequenceEqual(".."u8),
                    "empty/dot path components are unsupported");
            start = i + 1;
        }
    }

    public bool TryFind(ReadOnlySpan<byte> originalPathBytes, out Recovered_KapkEntry entry)
    {
        ValidateAbsolutePath(originalPathBytes);
        return TryFind(FilenameHash(originalPathBytes), out entry);
    }

    /// <summary>Unsigned ID binary search, as seen at 0xf82890.</summary>
    public bool TryFind(uint fileId, out Recovered_KapkEntry entry)
    {
        int lo = 0, hi = _entries.Length - 1;
        while (lo <= hi)
        {
            int mid = lo + (hi - lo) / 2;
            uint id = _entries[mid].FileId;
            if (id == fileId) { entry = _entries[mid]; return true; }
            if (id < fileId) lo = mid + 1;
            else hi = mid - 1;
        }
        entry = default;
        return false;
    }

    public byte[] Read(ReadOnlySpan<byte> originalPathBytes)
    {
        if (!TryFind(originalPathBytes, out var entry))
            throw new Recovered_KapkException("path hash absent from archive");
        return Extract(entry);
    }

    public byte[] Extract(Recovered_KapkEntry entry)
    {
        Require(TryFind(entry.FileId, out var owned) && owned == entry, "entry does not belong to this archive");
        ReadOnlySpan<byte> payload = _bytes.AsSpan((int)entry.Offset, (int)entry.StoredSize);
        if (entry.Method != FragmentedMethod)
            return Decode(payload, (int)entry.DecodedSize, entry.Method);
        Require(payload.Length >= 8, "truncated fragment header");
        uint count = U32(payload, 0), table = U32(payload, 4);
        Require(count > 0 && count <= MaxFragments && table >= 8 &&
                (ulong)table + (ulong)count * 12 == (ulong)payload.Length,
                "invalid fragment directory bounds");
        var fragments = new (uint Offset, uint Size, uint Flags)[count];
        var ranges = new List<(uint Start, uint End)>((int)count);
        ulong sum = 0;
        for (int i = 0; i < fragments.Length; i++)
        {
            int at = (int)table + i * 12;
            uint offset = U32(payload, at), size = U32(payload, at + 4), flags = U32(payload, at + 8);
            uint stored = flags & SizeMask, method = flags & MethodMask;
            Require((flags & 0x08000000) == 0 && offset >= 8 && offset <= table && stored <= table - offset,
                    "invalid fragment data range/flags");
            Require(method is StoredMethod or CompressedMethod, "unsupported fragment method");
            Require(method != StoredMethod || size == stored, "stored fragment size mismatch");
            sum += size;
            Require(sum <= entry.DecodedSize, "fragment output exceeds entry output");
            ranges.Add((offset, offset + stored));
            fragments[i] = (offset, size, flags);
        }
        RequireNoOverlap(ranges, "overlapping fragments");
        Require(sum == entry.DecodedSize, "fragment output sum differs from entry output");
        byte[] result = new byte[(int)entry.DecodedSize];
        int written = 0;
        foreach (var fragment in fragments)
        {
            byte[] decoded = Decode(payload.Slice((int)fragment.Offset, (int)(fragment.Flags & SizeMask)),
                                    (int)fragment.Size, fragment.Flags & MethodMask);
            decoded.CopyTo(result, written);
            written += decoded.Length;
        }
        return result;
    }

    private static byte[] Decode(ReadOnlySpan<byte> data, int size, uint method)
    {
        if (method == CompressedMethod) return DecompressMethod2(data, size);
        Require(method == StoredMethod, "unsupported fragment method");
        Require(data.Length == size, "stored fragment size mismatch");
        return data.ToArray();
    }

    /// <summary>
    /// Direct safe translation of 0xf83c78..0xf84062. Byte-refilled MSB-first
    /// NRV2B-style stream; exact original symbol name is not known. Requires EOF,
    /// exact compressed consumption/output length and valid overlapping copies.
    /// </summary>
    public static byte[] DecompressMethod2(ReadOnlySpan<byte> data, int expectedSize)
    {
        Require(expectedSize >= 0 && expectedSize <= MaxEntryBytes, "decoded size exceeds limit");
        var input = new BitReader(data);
        byte[] output = new byte[expectedSize];
        int written = 0;
        uint lastOffset = 1;
        while (true)
        {
            while (input.Bit() != 0)
            {
                Require(written < expectedSize, "literal exceeds declared output");
                output[written++] = input.Byte();
            }
            uint offset = 1;
            do
            {
                offset = offset * 2 + input.Bit();
                Require(offset <= 0x1000002, "invalid backreference prefix");
            } while (input.Bit() == 0);
            if (offset == 2) offset = lastOffset;
            else
            {
                offset = unchecked((offset - 3) * 256 + input.Byte());
                if (offset == uint.MaxValue) break;
                lastOffset = ++offset;
            }
            int length = (int)(input.Bit() * 2 + input.Bit());
            if (length == 0)
            {
                length = 1;
                do
                {
                    length = length * 2 + (int)input.Bit();
                    Require(length <= expectedSize, "backreference length exceeds output limit");
                } while (input.Bit() == 0);
                length += 2;
            }
            length += (offset > 0xD00 ? 1 : 0) + 1;
            Require(offset > 0 && offset <= (uint)written, "backreference before start of output");
            Require(length <= expectedSize - written, "backreference exceeds declared output");
            for (int i = 0; i < length; i++, written++)
                output[written] = output[written - (int)offset];
        }
        Require(input.Position == data.Length, "compressed stream has trailing data");
        Require(written == expectedSize, "decoded output differs from declared size");
        return output;
    }

    private ref struct BitReader(ReadOnlySpan<byte> data)
    {
        private readonly ReadOnlySpan<byte> _data = data;
        private uint _bits;
        public int Position { get; private set; }
        public byte Byte()
        {
            Require(Position < _data.Length, "truncated compressed stream");
            return _data[Position++];
        }
        public uint Bit()
        {
            _bits = (_bits & 0x7F) != 0 ? unchecked(_bits * 2) : (uint)Byte() * 2 + 1;
            return (_bits >> 8) & 1;
        }
    }

    /// <summary>IEEE CRC32, polynomial 0xedb88320, no external/native dependencies.</summary>
    public static uint Crc32(ReadOnlySpan<byte> data)
    {
        uint crc = uint.MaxValue;
        foreach (byte value in data)
        {
            crc ^= value;
            for (int i = 0; i < 8; i++)
                crc = (crc >> 1) ^ ((crc & 1) == 0 ? 0U : 0xEDB88320U);
        }
        return ~crc;
    }

    private static uint U32(ReadOnlySpan<byte> data, int offset) => BinaryPrimitives.ReadUInt32LittleEndian(data[offset..]);
    private static bool IsSeparator(byte value) => value is 47 or 92;
    private static void Require(bool condition, string error)
    {
        if (!condition) throw new Recovered_KapkException(error);
    }
    private static void RequireNoOverlap(List<(uint Start, uint End)> ranges, string error)
    {
        ranges.Sort((a, b) => a.Start.CompareTo(b.Start));
        for (int i = 1; i < ranges.Count; i++)
            Require(ranges[i - 1].End <= ranges[i].Start, error);
    }
}
