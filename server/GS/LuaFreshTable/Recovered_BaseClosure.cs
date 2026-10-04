using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.LuaContextArrayOwned")]
namespace Jianxia2.Server.GS.LuaFreshTable;

/// <summary>The fixed thirty-five actual entries of the fixed 35-entry table at 1c1dd80. No function is executable here.</summary>
internal static class Recovered_BaseEntriesAt1c1dd80
{
    internal static Recovered_StartupFunctionIdentity Identity(int index) => index switch
    {
        0 => Recovered_StartupFunctionIdentity.BaseAlertAtF950f4,
        1 => Recovered_StartupFunctionIdentity.BaseErrorMessageAtF95143,
        2 => Recovered_StartupFunctionIdentity.BaseCallAtF95ce0,
        3 => Recovered_StartupFunctionIdentity.BaseCollectGarbageAtF95a5a,
        4 => Recovered_StartupFunctionIdentity.BaseCopyTagMethodsAtF956f1,
        5 => Recovered_StartupFunctionIdentity.BaseDoFileAtF95c7e,
        6 => Recovered_StartupFunctionIdentity.BaseDoStringAtF95bdd,
        7 => Recovered_StartupFunctionIdentity.BaseErrorAtF95559,
        8 => Recovered_StartupFunctionIdentity.BaseForEachAtF96181,
        9 => Recovered_StartupFunctionIdentity.BaseForEachIAtF9609b,
        10 => Recovered_StartupFunctionIdentity.BaseGcInfoAtF959d5,
        11 => Recovered_StartupFunctionIdentity.BaseGetGlobalAtF955e5,
        12 => Recovered_StartupFunctionIdentity.BaseGetTagMethodAtF95951,
        13 => Recovered_StartupFunctionIdentity.BaseGlobalsAtF95754,
        14 => Recovered_StartupFunctionIdentity.BaseNewTagAtF956c2,
        15 => Recovered_StartupFunctionIdentity.BaseNextAtF95aef,
        16 => Recovered_StartupFunctionIdentity.BasePrintAtF952cf,
        17 or 19 => Recovered_StartupFunctionIdentity.BaseRawGetAtF957bc,
        18 or 20 => Recovered_StartupFunctionIdentity.BaseRawSetAtF95807,
        21 => Recovered_StartupFunctionIdentity.BaseSetGlobalAtF95599,
        22 => Recovered_StartupFunctionIdentity.BaseSetTagAtF95665,
        23 => Recovered_StartupFunctionIdentity.BaseSetTagMethodAtF95863,
        24 => Recovered_StartupFunctionIdentity.BaseTagAtF95620,
        25 => Recovered_StartupFunctionIdentity.BaseToNumberAtF953e8,
        26 => Recovered_StartupFunctionIdentity.BaseToStringAtF95ebd,
        27 => Recovered_StartupFunctionIdentity.BaseTypeAtF95a98,
        28 => Recovered_StartupFunctionIdentity.BaseAssertAtF9625f,
        29 => Recovered_StartupFunctionIdentity.BaseGetNAtF962d1,
        30 => Recovered_StartupFunctionIdentity.BaseSortAtF96a7e,
        31 => Recovered_StartupFunctionIdentity.BaseTInsertAtF9631b,
        32 => Recovered_StartupFunctionIdentity.BaseTRemoveAtF96428,
        33 => Recovered_StartupFunctionIdentity.BaseUsePackAtF96539,
        34 => Recovered_StartupFunctionIdentity.BaseCurPackAtF965c4,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
    internal static ReadOnlySpan<byte> Name(int index) => index switch
    {
        0 => "_ALERT"u8, 1 => "_ERRORMESSAGE"u8, 2 => "call"u8, 3 => "collectgarbage"u8,
        4 => "copytagmethods"u8, 5 => "dofile"u8, 6 => "dostring"u8, 7 => "error"u8, 8 => "foreach"u8,
        9 => "foreachi"u8, 10 => "gcinfo"u8, 11 => "getglobal"u8, 12 => "gettagmethod"u8,
        13 => "globals"u8, 14 => "newtag"u8, 15 => "next"u8, 16 => "print"u8,
        17 => "rawget"u8, 18 => "rawset"u8, 19 => "rawgettable"u8, 20 => "rawsettable"u8,
        21 => "setglobal"u8, 22 => "settag"u8, 23 => "settagmethod"u8, 24 => "tag"u8, 25 => "tonumber"u8,
        26 => "tostring"u8, 27 => "type"u8, 28 => "assert"u8, 29 => "getn"u8,
        30 => "sort"u8, 31 => "tinsert"u8, 32 => "tremove"u8, 33 => "usepack"u8, 34 => "curpack"u8,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
}
public sealed partial class Recovered_ClosureAtF89ce4
{
    internal bool NewHasProvedZeroUpvalueFunctionIdentity => _function is >= Recovered_StartupFunctionIdentity.ErrorReporterAtF8e328 and <= Recovered_StartupFunctionIdentity.BaseCurPackAtF965c4;
    private void Recovered_BaseFunctionAtF924c8(Recovered_StartupFunctionIdentity identity)
    { _function = identity; Array.Fill(_known!, (byte)New_ClosureByteKind.SymbolicFunction, 0, 8); }
    internal void Recovered_FinishBaseFunctionAtF924c8(int index)
    { Recovered_BaseFunctionAtF924c8(Recovered_BaseEntriesAt1c1dd80.Identity(index)); Recovered_KindAtF924cf(); }
}
public sealed partial class Recovered_StartupClosureOwner
{
    // Internal fixed-table caller only. Original error-reporter initialization body stays unchanged.
    internal New_StartupClosureResult Recovered_PushBaseFunctionAtF9fb8f(int index)
    {
        _ = Recovered_BaseEntriesAt1c1dd80.Identity(index); // NEW fixed-entry admission before effects.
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
        closure.Recovered_FinishBaseFunctionAtF924c8(index);
        return push with { FunctionWritten = true, KindWritten = true };
    }
}
