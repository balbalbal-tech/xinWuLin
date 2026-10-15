namespace Recovered.GS.Configuration;

/// <summary>Owned 172C48/172C4C state initialized by 4B0609/4B061A.
/// Serialized managed ownership is NEW. This is not the AntiPlug photo config,
/// an installed Lua callback, or a complete WorldSet prefix.</summary>
public sealed class Recovered_GlobalPunishCountdown
{
    public int Flag { get; private set; }
    public int Countdown { get; private set; }

    public Recovered_GlobalPunishCountdown()
    {
        Flag = 0; // 4B0609
        Countdown = 0; // 4B061A
    }

    /// <summary>E5E3E8 after Lua numeric conversion. Original returns zero Lua
    /// values; caller must not turn this void result into numeric zero.</summary>
    public void SetPunishFlagEnable(double luaNumber)
    {
        int argument = ConvertLuaNumberToI32(luaNumber);
        Flag = argument > 0 ? 1 : 0;
        if (Flag != 0) Countdown = 270;
        // Disabling does not reset an existing countdown.
    }

    /// <summary>6E8049..6E8099: one reached WorldSet frame, not wall-clock time.
    /// No automatic scheduling, catch, retry or synthetic sender is installed.</summary>
    public void AdvanceAt6e8049()
    {
        if (Countdown > 0)
        {
            Countdown = unchecked(Countdown - 1);
            if (Countdown == 0) Flag = 0;
        }
    }

    // Masked x86 CVTTSD2SI result: truncate toward zero; invalid is INT_MIN.
    // Lua string/nil conversion belongs to the actual Lua binding, not this leaf.
    public static int ConvertLuaNumberToI32(double value)
    {
        double truncated = Math.Truncate(value);
        return double.IsFinite(truncated) && truncated >= int.MinValue && truncated <= int.MaxValue
            ? unchecked((int)truncated) : int.MinValue;
    }
}
