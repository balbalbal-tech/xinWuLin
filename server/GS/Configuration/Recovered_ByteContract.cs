namespace Recovered.GS.Configuration;

/// <summary>NEW immutable result container. Status values come from recovered GS getters.</summary>
public sealed class Recovered_ByteResult
{
    private readonly byte[] _bytes;
    public int Status { get; }
    internal Recovered_ByteResult(int status, byte[] bytes)
    {
        Status = status;
        _bytes = (byte[])bytes.Clone();
    }
    /// <summary>Logical string bytes before terminating NUL. Always returns a defensive copy.</summary>
    public byte[] Recovered_CopyBytes() => (byte[])_bytes.Clone();
}

/// <summary>NEW result container; Status 1 is found (including invalid/blank numeric text).</summary>
public readonly record struct Recovered_IntegerResult(int Status, int Value);

/// <summary>NEW explicit caller contract; no heuristic detection or original KAes selector is implemented.</summary>
public enum Recovered_TableInputForm
{
    ConfirmedPlainBytes,
    RequiresOriginalPreTransformation,
    Unknown
}

internal static class Recovered_ByteContract
{
    internal const int MaxInput = 8 * 1024 * 1024; // NEW safety cap, not original GS data.
    internal const int MaxCells = 1_000_000;       // NEW dense-layout cap.

    internal static void ValidateRaw(ReadOnlySpan<byte> bytes)
    {
        if (bytes.IndexOf((byte)0) >= 0)
            throw new ArgumentException("Embedded NUL is outside the supported safe subset.");
    }

    internal static byte[] CopyInput(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length > MaxInput) throw new ArgumentException("NEW input-size limit exceeded.");
        var copy = (byte[])bytes.Clone();
        ValidateRaw(copy);
        return copy;
    }

    internal static void ValidateCapacity(int capacity)
    {
        if (capacity is < 1 or > MaxInput)
            throw new ArgumentOutOfRangeException(nameof(capacity), "NEW positive bounded output capacity required.");
    }

    internal static byte[] StringBytes(ReadOnlySpan<byte> bytes, int capacity)
    {
        ValidateCapacity(capacity);
        ValidateRaw(bytes);
        return bytes[..Math.Min(bytes.Length, capacity - 1)].ToArray();
    }

    internal static int AtoiDefined(ReadOnlySpan<byte> bytes)
    {
        int offset = 0;
        while (offset < bytes.Length && (bytes[offset] == 32 || bytes[offset] is >= 9 and <= 13)) offset++;
        bool negative = false;
        if (offset < bytes.Length && bytes[offset] is 43 or 45)
            negative = bytes[offset++] == 45;
        ulong value = 0;
        ulong limit = negative ? 2147483648UL : 2147483647UL;
        while (offset < bytes.Length && bytes[offset] is >= 48 and <= 57)
        {
            uint digit = (uint)(bytes[offset++] - 48);
            if (value > (limit - digit) / 10)
                throw new ArgumentException("atoi overflow is outside the supported safe subset.");
            value = value * 10 + digit;
        }
        return negative ? checked((int)-(long)value) : checked((int)value);
    }
}
