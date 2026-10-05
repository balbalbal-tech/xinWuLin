namespace Jianxia2.Server.GS.LuaFreshTable;

public enum New_StackInspectionOutcome
{
    ValueReturned, OriginalNoValue, SourcePositionUnavailable, NewPositionOutsideOwnedStorage,
    SourceTypeUnavailable, SourceClosureUnavailable, SourceClosureKindUnavailable, NewTypeOutsideNameTable
}

public readonly record struct New_StackIndexInspection(New_StackInspectionOutcome Outcome,
    New_StackPosition? Position, uint? StoppedBeforeAddress = null);
public readonly record struct New_StackScalarInspection(New_StackInspectionOutcome Outcome,
    int? OriginalReturn, New_StackPosition? Position = null, uint? StoppedBeforeAddress = null)
{
    public bool NativeExecutionOccurred => false;
}
public readonly record struct New_StackTypeNameInspection(New_StackInspectionOutcome Outcome,
    string? Name, uint? SourceLiteralAddress)
{
    public ulong? OriginalRuntimePointerReturn => null;
}

/// <summary>Fixed original exported data. The static managed strings are NEW immutable observations.</summary>
public static class Recovered_LuaTypeNames
{
    private static readonly string[] Names = { "userdata", "nil", "number", "string", "table", "function", "", "lightuserdata" };
    public static ReadOnlySpan<string> luaO_typenames => Names;

    // Upstream semantic correspondence: lua_typename. This function has no exact ELF name.
    public static New_StackTypeNameInspection Recovered_TypeNameAtF85413(int type)
    {
        if (type == -1) return new(New_StackInspectionOutcome.OriginalNoValue, "no value", 0x157f0f6);
        // NEW bounded table-read domain. Source otherwise indexes directly, without this guard.
        if (type < 0 || type >= Names.Length) return new(New_StackInspectionOutcome.NewTypeOutsideNameTable, null, null);
        uint address = type switch { 0 => 0x157f480, 1 => 0x157f489, 2 => 0x157f48d, 3 => 0x157f494,
            4 => 0x157f49b, 5 => 0x157f4a1, 6 => 0x157f4aa, _ => 0x157f4ab };
        return new(New_StackInspectionOutcome.ValueReturned, Names[type], address);
    }
}

public sealed partial class Recovered_StackStorageOwner
{
    // No receiver/stack/global writes, producer advancement or cached ready state.
    // One-past positions are admitted for arithmetic; dereferences still require a held cell.
    private New_StackInspectionOutcome NewReadInspectionPosition(New_StackPositionObservation observation,
        out New_StackPosition position)
    {
        position = default;
        if (!observation.IsKnown || observation.Position is not New_StackPosition value || _cells is null || _cells.NewStorageReleased)
            return New_StackInspectionOutcome.SourcePositionUnavailable;
        if (!ReferenceEquals(value.Storage, _cells) || value.CellIndex < 0 || value.CellIndex > _cells.Capacity)
            return New_StackInspectionOutcome.NewPositionOutsideOwnedStorage;
        position = value; return New_StackInspectionOutcome.ValueReturned;
    }

    // luaA_indexAcceptable semantic correspondence. Exact signed branch/read order is retained.
    public New_StackIndexInspection Recovered_AcceptableIndexAtF84c0e(int index)
    {
        RequireLive();
        long candidate; New_StackInspectionOutcome outcome;
        if (index >= 0)
        {
            outcome = NewReadInspectionPosition(_position20, out var cbase);
            if (outcome != New_StackInspectionOutcome.ValueReturned) return new(outcome, null, 0xf84c23);
            candidate = (long)cbase.CellIndex + index - 1;
            outcome = NewReadInspectionPosition(_position00, out var top);
            if (outcome != New_StackInspectionOutcome.ValueReturned) return new(outcome, null, 0xf84c40);
            if (candidate >= top.CellIndex) return new(New_StackInspectionOutcome.OriginalNoValue, null);
        }
        else
        {
            outcome = NewReadInspectionPosition(_position00, out var top);
            if (outcome != New_StackInspectionOutcome.ValueReturned) return new(outcome, null, 0xf84c5a);
            candidate = (long)top.CellIndex + index;
        }
        // NEW typed-memory admission, not the source's upper-index null branch.
        if (candidate < 0 || candidate >= _cells!.Capacity)
            return new(New_StackInspectionOutcome.NewPositionOutsideOwnedStorage, null);
        return new(New_StackInspectionOutcome.ValueReturned, _cells.GetPosition((int)candidate));
    }

    // lua_stackspace semantic correspondence: source reads limit first, then top.
    public New_StackScalarInspection Recovered_StackSpaceAtF84cce()
    {
        RequireLive();
        var outcome = NewReadInspectionPosition(_limit10, out var limit);
        if (outcome != New_StackInspectionOutcome.ValueReturned) return new(outcome, null, null, 0xf84cda);
        outcome = NewReadInspectionPosition(_position00, out var top);
        if (outcome != New_StackInspectionOutcome.ValueReturned) return new(outcome, null, null, 0xf84ce5);
        return new(New_StackInspectionOutcome.ValueReturned, unchecked(limit.CellIndex - top.CellIndex));
    }

    // lua_gettop semantic correspondence: source reads top first, then Cbase.
    public New_StackScalarInspection Recovered_GetTopAtF84cf7()
    {
        RequireLive();
        var outcome = NewReadInspectionPosition(_position00, out var top);
        if (outcome != New_StackInspectionOutcome.ValueReturned) return new(outcome, null, null, 0xf84d03);
        outcome = NewReadInspectionPosition(_position20, out var cbase);
        if (outcome != New_StackInspectionOutcome.ValueReturned) return new(outcome, null, null, 0xf84d0d);
        return new(New_StackInspectionOutcome.ValueReturned, unchecked(top.CellIndex - cbase.CellIndex));
    }

    // lua_type semantic correspondence. Unknown stored bytes never become source LUA_TNONE.
    public New_StackScalarInspection Recovered_TypeAtF853d9(int index)
    {
        var located = Recovered_AcceptableIndexAtF84c0e(index);
        if (located.Outcome == New_StackInspectionOutcome.OriginalNoValue) return new(located.Outcome, -1);
        if (located.Outcome != New_StackInspectionOutcome.ValueReturned) return new(located.Outcome, null, null, located.StoppedBeforeAddress);
        var position = located.Position!.Value; uint bits = 0;
        for (int offset = 0; offset < 4; offset++)
        {
            var observed = position.Storage.NewObserveCellByte(position.CellIndex, offset);
            if (observed.Value is not byte value) return new(New_StackInspectionOutcome.SourceTypeUnavailable, null, position, 0xf85408);
            bits |= (uint)value << (8 * offset);
        }
        return new(New_StackInspectionOutcome.ValueReturned, unchecked((int)bits), position);
    }

    // lua_iscfunction semantic correspondence. Only a real held closure is dereferenced; never invoked.
    public New_StackScalarInspection Recovered_IsCFunctionAtF85440(int index)
    {
        var type = Recovered_TypeAtF853d9(index);
        if (type.Outcome == New_StackInspectionOutcome.OriginalNoValue) return new(type.Outcome, 0);
        if (type.Outcome != New_StackInspectionOutcome.ValueReturned)
            return type with { StoppedBeforeAddress = type.Outcome == New_StackInspectionOutcome.SourceTypeUnavailable ? 0xf8546fU : type.StoppedBeforeAddress };
        if (type.OriginalReturn != 5) return new(type.Outcome, 0, type.Position);
        var position = type.Position!.Value; var reference = position.Storage.NewObserveClosureReference(position.CellIndex);
        if (!reference.IsKnown || reference.Closure is not { NewStorageReleased: false } closure)
            return new(New_StackInspectionOutcome.SourceClosureUnavailable, null, position, 0xf8547a);
        // Observe both bytes; a partially unknown ushort must not be promoted to known.
        var low = closure.ObserveByte(24).Value; var high = closure.ObserveByte(25).Value;
        if (low is null || high is null) return new(New_StackInspectionOutcome.SourceClosureKindUnavailable, null, position, 0xf8547e);
        int kind = low.Value | (high.Value << 8);
        return new(type.Outcome, kind != 0 ? 1 : 0, position);
    }

    // lua_isstring semantic correspondence: this includes numbers and performs no conversion.
    public New_StackScalarInspection Recovered_IsStringAtF854f9(int index)
    {
        var type = Recovered_TypeAtF853d9(index);
        if (type.Outcome == New_StackInspectionOutcome.OriginalNoValue) return new(type.Outcome, 0);
        if (type.Outcome != New_StackInspectionOutcome.ValueReturned) return type;
        return new(type.Outcome, type.OriginalReturn is 2 or 3 ? 1 : 0, type.Position);
    }
}
