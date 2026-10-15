using System.Runtime.InteropServices;

namespace Jianxia2.BusinessScripts;

/// <summary>Optional original E5CCCA scalar conversion, using the actual host CRT.
/// Windows CRT range/timezone rules differ from glibc; no original deployed TZ is assumed.
/// Does not install any Lua callback or change process timezone.</summary>
public static class LocalCalendarMkTime
{
    /// <summary>Input numbers must already come from the Lua numeric conversion.
    /// Null represents the original zero-result branch for an arity other than3/6.
    /// Native -1 is returned as -1, never replaced by a fabricated timestamp.</summary>
    public static double? FromLuaNumbers(ReadOnlySpan<double> numbers)
    {
        if (numbers.Length is not (3 or 6)) return null;
        int year = TruncateOriginalI32(numbers[0]);
        int month = TruncateOriginalI32(numbers[1]);
        int day = TruncateOriginalI32(numbers[2]);
        int hour = 0, minute = 0, second = 0;
        if (numbers.Length == 6)
        {
            hour = TruncateOriginalI32(numbers[3]);
            minute = TruncateOriginalI32(numbers[4]);
            second = TruncateOriginalI32(numbers[5]);
        }
        try
        {
            if (Native.Version() != 1) throw new InvalidOperationException("local_calendar_api_version");
            // The source SUB instructions wrap in32 bits before storing tm fields.
            return (double)Native.Convert(unchecked(year - 1900), unchecked(month - 1),
                day, hour, minute, second);
        }
        catch (Exception error) when (error is EntryPointNotFoundException or DllNotFoundException)
        {
            throw new InvalidOperationException("local_calendar_optional_native_api_unavailable", error);
        }
    }

    // E5CD0D et seq: x86 CVTTSD2SI truncates; masked invalid yields I32 indefinite.
    public static int TruncateOriginalI32(double value)
    {
        double integral = Math.Truncate(value);
        return !double.IsFinite(integral) || integral < int.MinValue || integral > int.MaxValue
            ? int.MinValue : (int)integral;
    }

    private static class Native
    {
        [DllImport("business_lua", EntryPoint = "local_calendar_api_version", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int Version();
        [DllImport("business_lua", EntryPoint = "local_calendar_mktime", CallingConvention = CallingConvention.Cdecl)]
        internal static extern long Convert(int year, int month, int day, int hour, int minute, int second);
    }
}
