using System.Buffers.Binary;
using System.Globalization;
using Jianxia2.Server.GS.PlayerCallbackBinding;

namespace Jianxia2.Server.GS.PlayerPreCheckerSegments;

/// Real system-local date provider for the existing three-call Player boundary.
/// It also routes its owned tm date fields through the SAME segment memory;
/// all other addresses remain in the supplied authoritative external store.
/// The caller reserves a disjoint opaque tm address. It is not a native pointer.
/// Serialized lifetime only: the next localtime call overwrites the same fields.
/// NEW policy: capture the selected host time zone for this provider lifetime;
/// do not change or dynamically follow TZ, and never silently substitute UTC.
/// Managed representable dates, ASCII decimal and non-overflow atoi only.
public sealed class New_PlayerSystemDate : IExternal_PlayerSegmentDate,
    IExternal_PlayerSegmentStorage, IExternal_PlayerBindingMemory
{
    // Only the source-consumed day/month/year fields are materialized. Other
    // bytes in this reserved tm envelope remain unknown, including libc extras.
    public const int ReservedTmExtent = 0x38;
    public ulong TmAddress { get; }
    public TimeZoneInfo TimeZone { get; }
    private readonly ulong end;
    private readonly byte[] dateFields = new byte[12];
    private readonly IExternal_PlayerSegmentStorage outside;
    private readonly IExternal_PlayerBindingMemory outside64;
    private bool hasDate;

    public New_PlayerSystemDate(ulong reservedTmAddress,
        IExternal_PlayerSegmentStorage authoritativeOutside, TimeZoneInfo? timeZone = null)
    {
        if (reservedTmAddress == 0) throw new ArgumentOutOfRangeException(nameof(reservedTmAddress));
        outside = authoritativeOutside ?? throw new ArgumentNullException(nameof(authoritativeOutside));
        outside64 = authoritativeOutside as IExternal_PlayerBindingMemory
            ?? throw new ArgumentException("NEW date memory must preserve the existing Write64 store.", nameof(authoritativeOutside));
        TmAddress = reservedTmAddress;
        end = checked(reservedTmAddress + ReservedTmExtent);
        TimeZone = timeZone ?? TimeZoneInfo.Local;
    }

    internal void RequireDisjoint(ulong address, ulong extent)
    {
        if (address < end && TmAddress < checked(address + extent))
            throw new ArgumentException("NEW tm address overlaps owned task/config memory.");
    }

    public ulong Localtime44b868(long savedRegionTime)
    {
        // The Region timestamp is the input. No GetUtcNow/second clock sample.
        var utc = DateTimeOffset.FromUnixTimeSeconds(savedRegionTime);
        TimeSpan offset = TimeZone.GetUtcOffset(utc);
        long ticks = checked(utc.UtcTicks + offset.Ticks);
        if (ticks < DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks)
            throw new ArgumentOutOfRangeException(nameof(savedRegionTime), "NEW local calendar is outside the managed supported range.");
        var local = new DateTime(ticks, DateTimeKind.Unspecified);
        // Commit only after successful conversion, retaining the previous tm
        // on NEW range failure. Such failure stops the caller; no date0 fallback.
        BinaryPrimitives.WriteInt32LittleEndian(dateFields, local.Day);
        BinaryPrimitives.WriteInt32LittleEndian(dateFields.AsSpan(4), local.Month - 1);
        BinaryPrimitives.WriteInt32LittleEndian(dateFields.AsSpan(8), local.Year - 1900);
        hasDate = true;
        return TmAddress;
    }

    public int Snprintf44b588(Span<byte> buffer, int capacity, ulong format, int year, int month, int day)
    {
        if (format != Recovered_PlayerPreCheckerSegments.DateFormatAddress || capacity != 9 || buffer.Length < capacity)
            throw new ArgumentException("NEW date provider supports the reached nine-byte %d%02d%02d call only.");
        // ELF136351d is "%d%02d%02d\0": year is NOT a four-place field.
        string text = year.ToString(CultureInfo.InvariantCulture) + Width2(month) + Width2(day);
        int copied = Math.Min(text.Length, capacity - 1);
        for (int i = 0; i < copied; i++) buffer[i] = checked((byte)text[i]);
        buffer[copied] = 0;
        return text.Length; // snprintf returns untruncated size excluding NUL.
    }

    private static string Width2(int value)
    {
        string text = value.ToString(CultureInfo.InvariantCulture);
        return text.Length < 2 ? "0" + text : text;
    }

    public int Atoi44b298(ReadOnlySpan<byte> buffer)
    {
        int nul = buffer.IndexOf((byte)0);
        if (nul < 0) throw new ArgumentException("NEW finite atoi requires a terminated input.", nameof(buffer));
        int i = 0;
        while (i < nul && buffer[i] is 9 or 10 or 11 or 12 or 13 or 32) i++;
        bool negative = i < nul && buffer[i] == (byte)'-';
        if (i < nul && buffer[i] is (byte)'+' or (byte)'-') i++;
        long value = 0, limit = negative ? 2147483648L : int.MaxValue;
        while (i < nul && buffer[i] is >= (byte)'0' and <= (byte)'9')
        {
            int digit = buffer[i++] - (byte)'0';
            if (value > (limit - digit) / 10)
                throw new ArgumentOutOfRangeException(nameof(buffer), "NEW atoi overflow is outside the supported C normal domain.");
            value = value * 10 + digit;
        }
        return checked((int)(negative ? -value : value));
    }

    private bool Touches(ulong address, int width)
        => address < end && TmAddress < checked(address + (ulong)width);

    private bool TryRead(ulong address, int width, out ulong value)
    {
        value = 0;
        if (!Touches(address, width)) return false;
        if (!hasDate || address < TmAddress + 0xc || checked(address + (ulong)width) > TmAddress + 0x18)
            throw new InvalidOperationException("NEW tm byte is unknown or crosses its known date fields.");
        int offset = checked((int)(address - TmAddress - 0xc));
        for (int i = 0; i < width; i++) value |= (ulong)dateFields[offset + i] << (8 * i);
        return true;
    }
    private void RequireExternalWrite(ulong address, int width)
    {
        if (Touches(address, width)) throw new InvalidOperationException("NEW tm projection is read-only outside localtime.");
    }
    public byte Read8(ulong a) => TryRead(a, 1, out ulong v) ? checked((byte)v) : outside.Read8(a);
    public ushort Read16(ulong a) => TryRead(a, 2, out ulong v) ? checked((ushort)v) : outside.Read16(a);
    public uint Read32(ulong a) => TryRead(a, 4, out ulong v) ? checked((uint)v) : outside.Read32(a);
    public ulong Read64(ulong a) => TryRead(a, 8, out ulong v) ? v : outside.Read64(a);
    public void Write8(ulong a, byte v) { RequireExternalWrite(a, 1); outside.Write8(a, v); }
    public void Write32(ulong a, uint v) { RequireExternalWrite(a, 4); outside.Write32(a, v); }
    public void Write64(ulong a, ulong v) { RequireExternalWrite(a, 8); outside64.Write64(a, v); }
}
