using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public enum New_StringReferenceInitializationPhase
{ NotEntered, Running, BorrowedRegistrationUnavailable, InputReferenceStopped, InputPayloadStopped, OutputPushStopped, OutputReferenceStopped, OutputPayloadStopped, PendingStdioAtF992cc, ManagedExceptionStopped, NewDisposed }
public sealed class Recovered_StringReferenceInitializationPrefix : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_ColdStartup, Recovered_StringReferenceInitializationPrefix> Claims = new();
    private Recovered_ColdStartup? _startup;
    private Recovered_UserdataLibraryRegistrationPrefix? _registration;
    private readonly long _referenceBudget, _stackStringBudget;
    private bool _entered;
    private readonly List<uint> _trace = new(8);
    public New_StringReferenceInitializationPhase Phase { get; private set; }
    public New_UserdataPayloadView? Payload { get; private set; }
    public New_StringReferenceResult? InputReference { get; private set; }
    public New_StringReferenceResult? OutputReference { get; private set; }
    public New_StringPushResult? OutputPush { get; private set; }
    public bool InputPayloadWritten { get; private set; }
    public bool OutputPayloadWritten { get; private set; }
    public uint? StoppedBeforeAddress { get; private set; }
    public string? NewManagedExceptionType { get; private set; }
    public bool OriginalLibraryReturnedNormally => false;
    public bool OriginalStdioInitializationExecuted => false;
    public bool NativeFunctionBodyExecuted => false;
    public uint[] NewCopyTrace() => _trace.ToArray();
    public Recovered_StringReferenceInitializationPrefix(Recovered_ColdStartup startup, Recovered_UserdataLibraryRegistrationPrefix registration,
        long maximumReferenceStringBackingBytes = 32, long maximumStackStringReferenceBytes = 16 * 1024 * 1024)
    {
        ArgumentNullException.ThrowIfNull(startup); ArgumentNullException.ThrowIfNull(registration);
        foreach (long budget in new[] { maximumReferenceStringBackingBytes, maximumStackStringReferenceBytes })
            if (budget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumReferenceStringBackingBytes));
        _startup = startup; _registration = registration; _referenceBudget = maximumReferenceStringBackingBytes; _stackStringBudget = maximumStackStringReferenceBytes;
        lock (ClaimLock) { if (Claims.TryGetValue(startup, out _)) throw new InvalidOperationException("NEW one-shot fixed string references already claimed."); Claims.Add(startup, this); }
    }
    private New_StringReferenceInitializationPhase Stop(New_StringReferenceInitializationPhase phase, uint at)
    { StoppedBeforeAddress = at; return Phase = phase; }
    public New_StringReferenceInitializationPhase Run()
    {
        if (_entered || Phase == New_StringReferenceInitializationPhase.NewDisposed) throw new InvalidOperationException("NEW terminal string reference prefix cannot retry.");
        _entered = true; var startup = _startup!;
        try
        {
            Payload = _registration!.NewPayloadForStringReferences(startup);
            if (Payload is null || startup.NewDisposed || !startup.Storage.NewAllResourcesLive || startup.Context is not { NewDisposed: false } ||
                startup.Storage.Tables.NewHasPendingTableRehash || startup.Frame.NewActive || startup.RecoveryAt28 is not null ||
                !startup.Storage.Buckets.NewOwnsLiveUserdata(Payload.Object))
                return Stop(New_StringReferenceInitializationPhase.BorrowedRegistrationUnavailable, 0xf99293);
            var storage = startup.Storage; var rows = storage.References.ArrayAt98.Rows; var top = storage.Stack.PositionAt00;
            if (rows is null || rows.Capacity != 4 || storage.References.CountAtA0.Value != 1 || storage.References.FreeHeadAtA4.Value != -1 ||
                rows.ObserveTable(0).Table != startup.ReferenceTableResult?.ProducedTable || rows.ObserveStatusAt10(0) != -4 ||
                !top.IsKnown || top.Position is not { CellIndex: 2 } current || current.Storage.NewObserveUserdataReference(0).Object != Payload.Object ||
                current.Storage.NewObserveStringReference(1).String != _registration.InputPush?.String)
                return Stop(New_StringReferenceInitializationPhase.BorrowedRegistrationUnavailable, 0xf99293);
            Phase = New_StringReferenceInitializationPhase.Running;
            InputReference = storage.References.Recovered_SaveStringAtF86477(storage.Buckets, _referenceBudget); _trace.Add(0xf99293);
            if (InputReference.Phase != New_StringReferencePhase.NormalReturn || InputReference.OriginalReferenceReturn is not int inputId)
                return Stop(New_StringReferenceInitializationPhase.InputReferenceStopped, InputReference.StoppedBeforeAddress ?? 0xf99298);
            if (Payload.NewStorageReleased || !ReferenceEquals(Payload.Object.PayloadAt08, Payload))
                return Stop(New_StringReferenceInitializationPhase.InputPayloadStopped, 0xf9929c);
            Payload.Recovered_ReferenceAtF9929c(inputId); InputPayloadWritten = true; _trace.Add(0xf9929c);
            OutputPush = storage.Stack.Recovered_PushStringAtF85aec(storage.Buckets, "_OUTPUT\0"u8, _stackStringBudget); _trace.Add(0xf992af);
            if (OutputPush.Value.Outcome != New_StringPushOutcome.NormalStringPushEffectsCompleted)
                return Stop(New_StringReferenceInitializationPhase.OutputPushStopped, OutputPush.Value.StoppedBeforeAddress ?? 0xf992b4);
            OutputReference = storage.References.Recovered_SaveStringAtF86477(storage.Buckets, _referenceBudget); _trace.Add(0xf992c0);
            if (OutputReference.Phase != New_StringReferencePhase.NormalReturn || OutputReference.OriginalReferenceReturn is not int outputId)
                return Stop(New_StringReferenceInitializationPhase.OutputReferenceStopped, OutputReference.StoppedBeforeAddress ?? 0xf992c5);
            if (Payload.NewStorageReleased || !ReferenceEquals(Payload.Object.PayloadAt08, Payload))
                return Stop(New_StringReferenceInitializationPhase.OutputPayloadStopped, 0xf992c9);
            Payload.Recovered_ReferenceAtF992c9(outputId); OutputPayloadWritten = true; _trace.Add(0xf992c9);
            return Stop(New_StringReferenceInitializationPhase.PendingStdioAtF992cc, 0xf992cc);
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        { NewManagedExceptionType = error.GetType().Name; return Phase = New_StringReferenceInitializationPhase.ManagedExceptionStopped; }
    }
    internal New_UserdataPayloadView? NewPayloadForStdio(Recovered_ColdStartup startup)
        => ReferenceEquals(_startup, startup) && Phase == New_StringReferenceInitializationPhase.PendingStdioAtF992cc &&
           InputPayloadWritten && OutputPayloadWritten && _registration?.NewPayloadForStringReferences(startup) == Payload ? Payload : null;
    public void Dispose()
    {
        if (Phase == New_StringReferenceInitializationPhase.NewDisposed) return;
        _startup = null; _registration = null; Payload = null; InputReference = null; OutputReference = null; OutputPush = null; _trace.Clear(); Phase = New_StringReferenceInitializationPhase.NewDisposed;
        // NEW receipts only; reference rows and interned strings remain with their actual owners.
    }
}
