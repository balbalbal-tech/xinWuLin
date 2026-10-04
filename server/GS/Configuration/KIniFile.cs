namespace Recovered.GS.Configuration;

/// <summary>
/// Original class identity: vtable 0x1c265c0. NEW safe, read-only plain-byte subset.
/// Recovered_ method names are semantic aliases, not claimed original method names.
/// No filesystem, encoding conversion, original code execution, or save operation.
/// </summary>
public sealed partial class KIniFile : Recovered_IIniRead
{
    private readonly Dictionary<uint, Dictionary<uint, byte[]>> _sections = new();

    public KIniFile(byte[] rawPlainBytes)
    {
        var data = Recovered_ByteContract.CopyInput(rawPlainBytes);
        byte[] section = [(byte)'[', (byte)'M', (byte)'A', (byte)'I', (byte)'N', (byte)']'];
        int offset = 0;
        while (offset < data.Length)
        {
            int begin = offset;
            while (offset < data.Length && data[offset] is not (10 or 13)) offset++;
            ReadOnlySpan<byte> line = data.AsSpan(begin, offset - begin);
            if (offset < data.Length) offset++;
            if (line.IsEmpty) continue;
            byte first = line[0];
            if (first is >= 65 and <= 90 or >= 97 and <= 122 or >= 48 and <= 57 or 36 or 46 or 95 or 45)
            {
                int equals = line.IndexOf((byte)'=');
                if (equals < 0) throw new ArgumentException("Accepted key line without '=' is unsafe in GS.");
                uint sectionHash = Recovered_Hash(section);
                if (!_sections.TryGetValue(sectionHash, out var values))
                    _sections.Add(sectionHash, values = new Dictionary<uint, byte[]>());
                values[Recovered_Hash(line[..equals])] = line[(equals + 1)..].ToArray();
            }
            else if (first == (byte)'[')
                section = line[..Math.Min(63, line.Length)].ToArray();
        }
    }

    /// <summary>0xf5744e: signed byte, uint32 wrap, no ASCII/path normalization.</summary>
    public static uint Recovered_Hash(ReadOnlySpan<byte> value)
    {
        Recovered_ByteContract.ValidateRaw(value);
        uint hash = 0;
        unchecked
        {
            for (int i = 0; i < value.Length; i++)
            {
                hash += (uint)((i + 1) * (sbyte)value[i]);
                if (hash >= 0x8000000bU) hash -= 0x8000000bU;
                hash = 0U - 17U * hash;
            }
            return hash ^ 0x12345678U;
        }
    }

    private static uint SectionHash(ReadOnlySpan<byte> section)
    {
        Recovered_ByteContract.ValidateRaw(section);
        bool bracketed = !section.IsEmpty && section[0] == (byte)'[';
        if (section.Length > (bracketed ? 63 : 61))
            throw new ArgumentException("NEW guard for original fixed-size section buffer.");
        if (bracketed) return Recovered_Hash(section);
        Span<byte> normalized = stackalloc byte[section.Length + 2];
        normalized[0] = (byte)'[';
        section.CopyTo(normalized[1..]);
        normalized[^1] = (byte)']';
        return Recovered_Hash(normalized);
    }

    /// <summary>Vtable +0x48, 0xf57d70. Found=1, missing=0, default capacity rule preserved.</summary>
    public Recovered_ByteResult Recovered_GetString(ReadOnlySpan<byte> section, ReadOnlySpan<byte> key,
        byte[]? defaultValue = null, int capacity = 4096)
    {
        if (_ownedState is not null) return _ownedState.GetString(section, key, defaultValue, capacity);
        Recovered_ByteContract.ValidateCapacity(capacity);
        uint keyHash = Recovered_Hash(key);
        if (_sections.TryGetValue(SectionHash(section), out var values) && values.TryGetValue(keyHash, out var value))
            return new(1, Recovered_ByteContract.StringBytes(value, capacity));
        if (defaultValue is null || capacity > 4096) return new(0, []);
        return new(0, Recovered_ByteContract.StringBytes(defaultValue, capacity));
    }

    /// <summary>Vtable +0x50, 0xf57e12: 31 data bytes then defined signed-32 atoi subset.</summary>
    public Recovered_IntegerResult Recovered_GetInteger(ReadOnlySpan<byte> section, ReadOnlySpan<byte> key,
        int defaultValue = 0)
    {
        var result = Recovered_GetString(section, key, null, 32);
        return result.Status == 1
            ? new(1, Recovered_ByteContract.AtoiDefined(result.Recovered_CopyBytes()))
            : new(0, defaultValue);
    }

    // BEGIN recovered momentum getter additions (0xf574d0 / 0xf57f06).
    /// <summary>
    /// Vtable +0x30, 0xf574d0. Compare section hash identities; return 1 or 0.
    /// A heading without an accepted key never creates a section node in this plain parser.
    /// </summary>
    public int Recovered_SectionExists(ReadOnlySpan<byte> section)
        => _ownedState is not null ? _ownedState.SectionExists(section)
                                  : _sections.ContainsKey(SectionHash(section)) ? 1 : 0;

    /// <summary>
    /// Vtable +0x60, 0xf57f06. Caller supplies real prior values; no output defaults.
    /// Found data is limited to 63 bytes. Missing preserves both and returns 0.
    /// No comma writes only first and returns 0. A comma writes second, then first, and returns 1.
    /// Equal output references are supported; first is the final value. Unsafe partial overlap is not.
    /// NEW ASCII/signed-32 guards execute per conversion: an earlier second write survives a
    /// rejected first conversion. An exception is not an original function return.
    /// No required managed allocation follows an output write on a successful path.
    /// </summary>
    public int Recovered_GetIntegerPair(ReadOnlySpan<byte> section, ReadOnlySpan<byte> key,
        ref int first, ref int second)
    {
        var result = Recovered_GetString(section, key, null, 64);
        if (result.Status != 1) return 0;
        ReadOnlySpan<byte> bytes = result.Recovered_CopyBytes();
        int comma = bytes.IndexOf((byte)',');
        if (comma >= 0)
            second = Recovered_ParsePairIntegerAtF57f06(bytes[(comma + 1)..],
                "NEW second conversion (0xf57f81) rejected before either output write");
        first = Recovered_ParsePairIntegerAtF57f06(comma >= 0 ? bytes[..comma] : bytes,
            comma >= 0 ? "NEW first conversion (0xf57f96) rejected after second output write (0xf57f8d)"
                       : "NEW first conversion (0xf57f96) rejected before either output write");
        return comma >= 0 ? 1 : 0;
    }

    private static int Recovered_ParsePairIntegerAtF57f06(ReadOnlySpan<byte> bytes, string rejectionContext)
    {
        // NEW narrow domain: do not infer the original process locale/provider for high bytes.
        foreach (byte value in bytes)
            if (value >= 128) throw new ArgumentException(rejectionContext + ": non-ASCII numeric segment.");
        try { return Recovered_ByteContract.AtoiDefined(bytes); }
        catch (ArgumentException error)
        {
            throw new ArgumentException(rejectionContext + ": signed-32 atoi domain exceeded.", error);
        }
    }
    // END recovered momentum getter additions.
}
