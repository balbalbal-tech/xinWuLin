using System.Buffers.Binary;
using System.Globalization;
using System.Text;

namespace Jianxia2.Server.GS.NativeSkill701;

public readonly record struct NewSkill701QueryObservation(int Category, string CategoryName, int Index, int Level,
    bool OriginalNumericMinusOne, string? OriginalString);

public sealed partial class NewOwnedOriginalSkill701
{
    private readonly List<NewSkill701QueryObservation> luaQueries = [];
    private const int Level2Base = 2 * 0x160;
    private const int DamageCountAtLevel2 = 0x1d84 + 2 * 4;
    private const int DamageFirstAtLevel2 = 0x1dd8 + 2 * 0x5a0;

    /// <summary>Explicit NEW Lua5.5 execution adaptation at the previous script lookup stop.
    /// Preserves recovered query order and immediate field writes. No original VM/cache is claimed.</summary>
    public NewSkill701LoadStop NewContinueOriginal701Level2WithLua55()
    {
        lock (gate)
        {
            RequireHeld();
            if (state != NewSkill701LoadState.UnsupportedOriginalLuaScriptLookup)
                throw new InvalidOperationException("Expected original 701 pending Lua lookup.");
            if (pendingScript is null || !pendingScript.AsSpan().SequenceEqual(Convert.FromHexString(
                "5c7363726970745c736b696c6c5cc6d5cda8b9a5bbf75c6e7063c6d5cda8b9a5bbf72e6c7561")))
                throw new InvalidDataException("Held original script identity mismatch.");
            try
            {
                using var lua = new NewSkill701Lua55();
                // 6a6cdf / 6a6f6f: six source categories, each begins at index1 (6a6ceb).
                for (int category = 0; category <= 5; category++)
                {
                    bool terminated = false;
                    for (int index = 1; index <= 2; index++) // NEW bounded original 701 domain
                    {
                        byte[] reply = lua.Query(category, index); // 6a6d65: (category, index, level2), one result
                        bool end = NewSkill701Lua55.IsOriginalMinusOne(reply);
                        string? value = end ? null : StrictAscii(reply);
                        luaQueries.Add(new(category, NewSkill701Lua55.Categories[category], index, 2, end, value));
                        if (end) { terminated = true; break; } // 6a6dd6..6a6e1d original numeric -1 branch
                        if (category != 3 || index != 1 || value is null)
                            throw new NotSupportedException("Unproved original 701 attribute branch.");
                        RecoveredWriteOnly701DamageRecord(value); // 6a6f5d -> 6a7396, before next query
                    }
                    if (!terminated) throw new NotSupportedException("Finite original 701 category did not terminate.");
                }
                int range = ReadHeld(Level2Base + 0xa4); // 6a6fac: original UseRange
                if (range > 0) WriteHeld(Level2Base + 0xa4, unchecked(range + 32)); // 6a7015
                int fieldE0 = ReadHeld(Level2Base + 0xe0);
                if (fieldE0 > 0) WriteHeld(Level2Base + 0xe0, unchecked(fieldE0 - 6)); // 6a70af
                if (ReadHeld(Level2Base + 0xe0) < 0) WriteHeld(Level2Base + 0xe0, 0); // 6a7115
                state = NewSkill701LoadState.UnsupportedOriginalLevelNormalization;
                // Stop before 6a712e -> 69dbec, whose first gate reads the global SkillManager.
                // Thus 6aa828 loaded=1 and 6c0645 original cache admission still cannot execute.
                return new(state, 0x6a712e, false, false);
            }
            catch
            {
                // NEW fail-closed lifetime latch: partial original writes are observable, never
                // replayed as success after a VM/bounds failure. Dispose remains supported.
                state = NewSkill701LoadState.FailedModernLuaAdapter; throw;
            }
        }
    }

    public NewSkill701QueryObservation[] NewCopyLuaQueryObservations()
    {
        lock (gate) { RequireHeld(); return luaQueries.ToArray(); }
    }
    private void RecoveredWriteOnly701DamageRecord(string value)
    {
        string[] tokens = value.Split(',');
        if (tokens.Length != 16 || tokens[0] != "damage_life" || ReadHeld(DamageCountAtLevel2) != 0)
            throw new NotSupportedException("Only original 701 first damage_life record is admitted.");
        int[] factors = tokens.Skip(1).Select(ParseExactInt32).ToArray();
        // 6a748c: original damage-name table at 13b5c60, stride32, damage_life index10.
        WriteHeld(DamageFirstAtLevel2 + 0x3c, 10);
        WriteHeld(DamageCountAtLevel2, 1); // 6a74c4, before factor parsing/writes
        for (int i = 0; i <= 9; i++) WriteHeld(DamageFirstAtLevel2 + 0x14 + i * 4, factors[i]); // 6a76e6
        for (int i = 0; i <= 4; i++) WriteHeld(DamageFirstAtLevel2 + i * 4, factors[10 + i]); // 6a7745
    }
    private static int ParseExactInt32(string text)
    {
        if (text.Length == 0 || text.Any(c => c is not (>= '0' and <= '9') and not '-'))
            throw new NotSupportedException("Finite original script emitted a non-decimal factor.");
        return int.Parse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
    }
    private static string StrictAscii(byte[] value)
    {
        if (value.Length is < 1 or > 319 || value.Any(b => b == 0 || b >= 128))
            throw new NotSupportedException("Original 701 result string outside finite ASCII domain.");
        return Encoding.ASCII.GetString(value);
    }
    private int ReadHeld(int offset) => BinaryPrimitives.ReadInt32LittleEndian(storage!.AsSpan(offset, 4));
    private void WriteHeld(int offset, int value) => BinaryPrimitives.WriteInt32LittleEndian(storage!.AsSpan(offset, 4), value);
}
