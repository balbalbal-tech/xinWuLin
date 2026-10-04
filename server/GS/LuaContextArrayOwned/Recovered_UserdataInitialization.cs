using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public enum New_UserdataInitializationPhase
{ NotEntered, Running, BorrowedRegistrationUnavailable, ProducerStopped, FirstTagStopped, FirstTagStoreStopped, SecondTagStopped, SecondTagStoreStopped, PendingUserdataCopyAtF99210, ManagedExceptionStopped, NewDisposed }
public sealed class Recovered_UserdataInitializationPrefix : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_ColdStartup, Recovered_UserdataInitializationPrefix> Claims = new();
    private Recovered_ColdStartup? _startup;
    private Recovered_HostLibraryRegistrationPrefix? _registration;
    private readonly long _bodyBudget, _bucketBudget, _stackBudget;
    private readonly List<uint> _trace = new(8);
    private bool _entered;
    public New_UserdataInitializationPhase Phase { get; private set; }
    public New_UserdataProducerResult? Producer { get; private set; }
    public New_UserdataPayloadView? Payload { get; private set; }
    public New_TagResult? FirstTag { get; private set; }
    public New_TagResult? SecondTag { get; private set; }
    public bool FirstTagStored { get; private set; }
    public bool SecondTagStored { get; private set; }
    public uint? StoppedBeforeAddress { get; private set; }
    public string? NewManagedExceptionType { get; private set; }
    public bool OriginalLibraryReturnedNormally => false;
    public bool NativeFunctionBodyExecuted => false;
    public bool OriginalGcReleaseExecuted => false;
    public uint[] NewCopyTrace() => _trace.ToArray();
    public Recovered_UserdataInitializationPrefix(Recovered_ColdStartup startup, Recovered_HostLibraryRegistrationPrefix registration,
        long maximumBodyBackingBytes = 112, long maximumBucketReferenceBytes = 9, long maximumStackReferenceBytes = 16 * 1024 * 1024)
    {
        ArgumentNullException.ThrowIfNull(startup); ArgumentNullException.ThrowIfNull(registration);
        foreach (long budget in new[] { maximumBodyBackingBytes, maximumBucketReferenceBytes, maximumStackReferenceBytes })
            if (budget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumBodyBackingBytes));
        _startup = startup; _registration = registration; _bodyBudget = maximumBodyBackingBytes; _bucketBudget = maximumBucketReferenceBytes; _stackBudget = maximumStackReferenceBytes;
        lock (ClaimLock) { if (Claims.TryGetValue(startup, out _)) throw new InvalidOperationException("NEW one-shot userdata initialization already claimed."); Claims.Add(startup, this); }
    }
    internal bool NewStoppedForUserdataLibrary(Recovered_ColdStartup startup)
        => ReferenceEquals(_startup, startup) && _registration is not null && _registration.NewStoppedForUserdata(startup) &&
           Phase == New_UserdataInitializationPhase.PendingUserdataCopyAtF99210 && FirstTagStored && SecondTagStored &&
           Producer is { Phase: New_UserdataPhase.NormalProducerReturn } && Payload is not null && ReferenceEquals(Payload.Object, Producer.Object);
    private New_UserdataInitializationPhase Stop(New_UserdataInitializationPhase phase, uint at)
    { StoppedBeforeAddress = at; return Phase = phase; }
    public New_UserdataInitializationPhase Run()
    {
        if (_entered || Phase == New_UserdataInitializationPhase.NewDisposed) throw new InvalidOperationException("NEW terminal userdata prefix cannot retry.");
        _entered = true; var startup = _startup!;
        try
        {
            if (!_registration!.NewStoppedForUserdata(startup) || startup.NewDisposed || !startup.Storage.NewAllResourcesLive || startup.Context is not { NewDisposed: false } ||
                startup.Storage.Tables.NewHasPendingTableRehash || startup.Frame.NewActive || startup.RecoveryAt28 is not null || startup.Storage.Stack.PositionAt00.Position is not { CellIndex: 0 })
                return Stop(New_UserdataInitializationPhase.BorrowedRegistrationUnavailable, 0xf991cc);
            Phase = New_UserdataInitializationPhase.Running;
            Producer = startup.Storage.Buckets.Recovered_FirstUserdataAtF869de(startup.Storage.Stack, _bodyBudget, _bucketBudget, _stackBudget); _trace.Add(0xf991cc);
            if (Producer.Phase != New_UserdataPhase.NormalProducerReturn) return Stop(New_UserdataInitializationPhase.ProducerStopped, Producer.StoppedBeforeAddress ?? 0xf991d1);
            Payload = Producer.ReturnedPayload; _trace.Add(0xf991d1);
            var first = startup.Storage.Tags.Recovered_AppendAtF8fef3(); FirstTag = first; _trace.Add(0xf991dc);
            if (first.Outcome != New_TagOutcome.NormalAppendReturnedTag) return Stop(New_UserdataInitializationPhase.FirstTagStopped, 0xf991e1);
            if (first.OriginalTagReturn != 6 || Payload is null || Payload.NewStorageReleased || !ReferenceEquals(Payload.Object, Producer.Object))
                return Stop(New_UserdataInitializationPhase.FirstTagStoreStopped, 0xf991e5);
            Payload.Recovered_TagAtF991e5(first.OriginalTagReturn.Value); FirstTagStored = true; _trace.Add(0xf991e5);
            var second = startup.Storage.Tags.Recovered_AppendAtF8fef3(); SecondTag = second; _trace.Add(0xf991ef);
            if (second.Outcome != New_TagOutcome.NormalAppendReturnedTag) return Stop(New_UserdataInitializationPhase.SecondTagStopped, 0xf991f4);
            if (second.OriginalTagReturn != 7 || Payload.NewStorageReleased) return Stop(New_UserdataInitializationPhase.SecondTagStoreStopped, 0xf991f8);
            Payload.Recovered_TagAtF991f8(second.OriginalTagReturn.Value); SecondTagStored = true; _trace.Add(0xf991f8);
            return Stop(New_UserdataInitializationPhase.PendingUserdataCopyAtF99210, 0xf99210);
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        { NewManagedExceptionType = error.GetType().Name; return Phase = New_UserdataInitializationPhase.ManagedExceptionStopped; }
    }
    public void Dispose()
    {
        if (Phase == New_UserdataInitializationPhase.NewDisposed) return;
        _startup = null; _registration = null; Producer = null; Payload = null; FirstTag = null; SecondTag = null; _trace.Clear(); Phase = New_UserdataInitializationPhase.NewDisposed;
        // NEW receipts only. Bucket/stack owners retain all produced and failed-prefix backing.
    }
}
