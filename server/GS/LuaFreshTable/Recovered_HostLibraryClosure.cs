using System.Buffers.Binary;
namespace Jianxia2.Server.GS.LuaFreshTable;

/// <summary>Exact fixed original 11-record table. Function identities are data and never executable.</summary>
internal static class Recovered_HostEntriesAt1c1e080
{
    internal static Recovered_StartupFunctionIdentity Identity(int index) => index switch
    {
        0 => Recovered_StartupFunctionIdentity.HostErrorMessageAtF98d65,
        1 => Recovered_StartupFunctionIdentity.HostClockAtF9887e,
        2 => Recovered_StartupFunctionIdentity.HostDateAtF98ad8,
        3 => Recovered_StartupFunctionIdentity.HostDebugAtF98cb1,
        4 => Recovered_StartupFunctionIdentity.HostExecuteAtF98725,
        5 => Recovered_StartupFunctionIdentity.HostExitAtF98c7a,
        6 => Recovered_StartupFunctionIdentity.HostGetEnvAtF9883b,
        7 => Recovered_StartupFunctionIdentity.HostRemoveAtF98766,
        8 => Recovered_StartupFunctionIdentity.HostRenameAtF987a8,
        9 => Recovered_StartupFunctionIdentity.HostSetLocaleAtF98bce,
        10 => Recovered_StartupFunctionIdentity.HostTmpNameAtF9880c,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
    internal static ReadOnlySpan<byte> Name(int index) => index switch
    {
        0 => "_ERRORMESSAGE"u8, 1 => "clock"u8, 2 => "date"u8, 3 => "debug"u8, 4 => "execute"u8,
        5 => "exit"u8, 6 => "getenv"u8, 7 => "remove"u8, 8 => "rename"u8, 9 => "setlocale"u8, 10 => "tmpname"u8,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
}
public sealed partial class Recovered_ClosureAtF89ce4
{
    internal void Recovered_HostFunctionAtF924c8(int index)
    {
        _function = Recovered_HostEntriesAt1c1e080.Identity(index);
        Array.Fill(_known!, (byte)New_ClosureByteKind.SymbolicFunction, 0, 8);
        Recovered_KindAtF924cf();
    }
    internal bool NewHasHostZeroUpvalueIdentity => !NewStorageReleased && _bytes!.Length == 32 && UpvalueCountAt1A == 0 && KindAt18 == 1 &&
        _function is >= Recovered_StartupFunctionIdentity.HostErrorMessageAtF98d65 and <= Recovered_StartupFunctionIdentity.HostTmpNameAtF9880c;
}
public sealed partial class Recovered_StartupClosureOwner
{
    // Internal fixed-table caller only. Original error-reporter initialization body stays unchanged.
    internal New_StartupClosureResult Recovered_PushHostFunctionAtF9fb8f(int index)
    {
        _ = Recovered_HostEntriesAt1c1e080.Identity(index); // NEW fixed-entry admission before effects.
        RequireLive();
        if (_stopped) return Result(New_StartupClosureOutcome.PreviousCallIncomplete);
        if (Stack.NewDisposed || Tables.NewTagMutationUnavailable) return Result(New_StartupClosureOutcome.SharedOwnerUnavailable);
        if (!_rootKnown) return Result(New_StartupClosureOutcome.RootNotInitialized);
        if (!Stack.NewClosureStackAdmission(out var initial)) return Result(New_StartupClosureOutcome.StackUnavailable);
        if (_count >= _limits.MaximumHeldClosures || NewOwnedBackingBytes + 64 > _limits.MaximumOwnedBackingBytes)
            return Result(New_StartupClosureOutcome.ClosureBudgetRejected);
        long referenceBytes = checked((long)initial.Storage.Capacity * (2 * IntPtr.Size + 1));
        if (referenceBytes > _limits.MaximumStackReferenceBackingBytes) return Result(New_StartupClosureOutcome.MetadataBudgetRejected);
        ulong priorB0 = Tables.LastSourceAccountedAtB0; var priorTableRoot = Tables.RootAt50;
        Recovered_ClosureAtF89ce4 closure;
        try { initial.Storage.NewAllocateClosureReferenceBacking(); closure = new(); }
        catch (OutOfMemoryException) { return Result(New_StartupClosureOutcome.ManagedAllocationFailed); }
        if (Stack.NewDisposed || Tables.NewTagMutationUnavailable || Tables.LastSourceAccountedAtB0 != priorB0 ||
            !ReferenceEquals(Tables.RootAt50, priorTableRoot) || !Stack.NewClosureStackAdmission(out var current) || current != initial)
        { closure.NewRelease(); return Result(New_StartupClosureOutcome.SharedStateChanged); }
        closure.Recovered_SetNextAtF89d29(_head);
        _head = closure; _rootStore = 0xf89d35; _count++;
        closure.Recovered_MarkAtF89d41(); closure.Recovered_ZeroUpvaluesAtF89d4e();
        Tables.Recovered_ClosureChargeAtF89d68();
        var push = Stack.Recovered_PushZeroUpvalueClosureAtF923d3(closure);
        if (push.Outcome != New_StartupClosureOutcome.NormalClosurePushEffectsCompleted)
        { _stopped = true; return push; }
        closure.Recovered_HostFunctionAtF924c8(index);
        return push with { FunctionWritten = true, KindWritten = true };
    }
}

public sealed partial class Recovered_StartupClosureOwner
{
    internal bool NewOwnsHostZeroUpvalue(Recovered_ClosureAtF89ce4 closure)
    {
        if (_disposed || !closure.NewHasHostZeroUpvalueIdentity) return false;
        var node = _head;
        for (int i = 0; i < _count && node is not null; i++, node = node.NextAt08)
            if (ReferenceEquals(node, closure)) return true;
        return false;
    }
}
public static partial class Recovered_TableNodeStrings
{
    internal static New_TableNodeResult Recovered_WriteHostClosureAtF92d36(Recovered_TableOwner owner, Recovered_TableAtF8f6e8 table,
        Recovered_StringAtF8ed61 key, Recovered_StartupClosureOwner closures, New_TableNodePosition? existing, long referenceBudget, long linkBudget)
    {
        var admission = Admit(owner, table, key, out var nodes, out int main);
        if (admission.HasValue) return new(admission.Value, null);
        if (key.Owner.NewHasPendingStringResizeForNodeWrite) return new(New_TableNodeOutcome.StringProducerIncomplete, null);
        if (nodes!.NewStringWriteIncomplete) return new(New_TableNodeOutcome.PreviousWriteIncomplete, null);
        if (!ReferenceEquals(closures.Tables, owner) || closures.NewDisposed) return new(New_TableNodeOutcome.ForeignClosureOwner, null);
        New_TableNodeResult placement;
        if (existing is { } expected)
        {
            placement = Lookup(nodes, main, key);
            if (placement.Outcome != New_TableNodeOutcome.ValuePositionReturned || placement.Node != expected || !nodes.NewHasStringValueReferences)
                return new(New_TableNodeOutcome.TableStateUnavailable, null);
        }
        else
        {
            placement = PlaceKeyAtF8f9bc(owner, table, New_RehashKeySource.Global(key), closures, referenceBudget, linkBudget, 8 * 1024 * 1024).Result;
            if (placement.Outcome != New_TableNodeOutcome.NewKeyPositionReturned) return placement;
        }
        var position = placement.Node!.Value;
        if (!closures.Stack.NewClosureStackAdmission(out var top) || top.CellIndex < 1) return Stop(New_TableNodeOutcome.StackValueUnavailable, existing is null ? 0xf92d3bU : 0xf92cc2U);
        var source = top.Storage.GetPosition(top.CellIndex - 1);
        for (int i = 0; i < 4; i++)
        { var b = source.Storage.NewObserveCellByte(source.CellIndex, i); if (b.Kind != New_StackCellByteKind.SourceScalar || b.Value != (i == 0 ? 5 : 0)) return Stop(New_TableNodeOutcome.StackValueUnavailable, existing is null ? 0xf92d46U : 0xf92cd1U); }
        source.Storage.Recovered_CompatibilityValueWordAtF92d49(source.CellIndex, position);
        var value = source.Storage.NewObserveClosureReference(source.CellIndex);
        if (!value.IsKnown || value.Closure is not { } closure || !closures.NewOwnsHostZeroUpvalue(closure))
            return Stop(New_TableNodeOutcome.ClosureUnavailable, existing is null ? 0xf92d4cU : 0xf92cd7U, true);
        position.Storage.Recovered_ValueReferenceAtF92d50(position.Index, closure);
        return placement with { Outcome = existing is not null || !placement.KeyReferenceWritten ? New_TableNodeOutcome.NormalExistingValueCopied : placement.PredecessorNextWritten ? New_TableNodeOutcome.NormalRelocatedValueCopied : placement.ChainHeadWritten ? New_TableNodeOutcome.NormalChainValueCopied : New_TableNodeOutcome.NormalNilMainValueCopied, ValueFirstWordWritten = true, ValueReferenceWritten = true };
        New_TableNodeResult Stop(New_TableNodeOutcome outcome, uint address, bool word = false)
        { nodes.NewStopStringWrite(); return placement with { Outcome = outcome, StoppedBeforeAddress = address, ValueFirstWordWritten = word }; }
    }
}
