namespace Recovered.GS.Configuration;

/// <summary>
/// Original class identity: vtable 0x1c265c0. NEW safe, read-only plain-byte subset.
/// Recovered_ method names are semantic aliases, not claimed original method names.
/// No filesystem, encoding conversion, original code execution, or save operation.
/// </summary>
public sealed class KIniFile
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
}
