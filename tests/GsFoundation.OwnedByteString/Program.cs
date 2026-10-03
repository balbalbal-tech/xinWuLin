using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Adaptations;
int checks = 0;
void Check(bool test, string why) { checks++; if (!test) throw new Exception(why); }
void Throws<T>(Action action, string why) where T : Exception
{
    checks++;
    try { action(); }
    catch (T) { return; }
    throw new Exception("missing " + typeof(T).Name + ": " + why);
}
void VerifyState(New_OwnedByteString state, long commits)
{
    Check(!state.IsDisposed, "live managed state");
    Check(state.ByteLength == 0 && state.IsEmpty, "actual owned empty sequence");
    Check(state.NewManagedBackingByteCount == 1, "NEW one-byte backing");
    Check(state.CopyValueBytes().Length == 0, "no logical bytes");
    Check(state.CopyZeroTerminatedBytes().SequenceEqual(new byte[] { 0 }), "actual terminal byte");
    Check(state.NewManagedCommitVersion == commits, "actual distinct commits");
}
using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "adapter-contract.json")));
var contract = doc.RootElement; var c = contract.GetProperty("sourceDefault"); var a = contract.GetProperty("sourceAssignment");
Check(New_ByteStringProfile.ProfileId == contract.GetProperty("profileId").GetString(), "explicit profile identity");
Check(New_ByteStringProfile.SourceDefaultCall == c.GetProperty("call").GetInt32(), "default site");
Check(New_ByteStringProfile.SourceDefaultPlt == c.GetProperty("plt").GetInt32(), "default PLT");
Check(New_ByteStringProfile.SourceDefaultGot == c.GetProperty("got").GetInt32(), "default GOT");
Check(New_ByteStringProfile.SourceDefaultSymbol == c.GetProperty("symbol").GetString(), "default symbol");
Check(New_ByteStringProfile.SourceAssignmentCall == a.GetProperty("call").GetInt32(), "assignment site");
Check(New_ByteStringProfile.SourceAssignmentPlt == a.GetProperty("plt").GetInt32(), "assignment PLT");
Check(New_ByteStringProfile.SourceAssignmentGot == a.GetProperty("got").GetInt32(), "assignment GOT");
Check(New_ByteStringProfile.SourceAssignmentSymbol == a.GetProperty("symbol").GetString(), "assignment symbol");
Check(New_ByteStringProfile.SourceAssignmentArgument == a.GetProperty("argument").GetInt32(), "source argument address");
Check(New_ByteStringProfile.SourceAssignmentFirstByte == a.GetProperty("firstByte").GetByte(), "source empty C string");
Check(New_ByteStringProfile.SourcePlayerOffset == c.GetProperty("playerOffset").GetInt32() && New_ByteStringProfile.SourcePlayerOffset == a.GetProperty("playerOffset").GetInt32(), "same original placement");
Check(New_ByteStringProfile.SourceVersion == c.GetProperty("version").GetString() && New_ByteStringProfile.SourceVersion == a.GetProperty("version").GetString(), "version");
Check(New_ByteStringProfile.SourceVersionProvider == c.GetProperty("versionProvider").GetString(), "provider requirement");
Check(!New_ByteStringProfile.OriginalDefaultBodyRecovered && !New_ByteStringProfile.OriginalAssignmentBodyRecovered, "native bodies remain missing");
Check(!c.GetProperty("originalBodyImplemented").GetBoolean() && !a.GetProperty("originalBodyImplemented").GetBoolean(), "original evidence not relabeled");
Check(!New_ByteStringProfile.NativeRepresentationEquivalent && !New_ByteStringProfile.NativeAllocationEquivalent && !New_ByteStringProfile.NativeExceptionEquivalent && !New_ByteStringProfile.NativeGlobalEffectsRecovered, "no equivalence claims");
Check(New_ByteStringProfile.NativeObjectSize is null && New_ByteStringProfile.NativeCapacity is null, "native dimensions unknown");
Check(contract.GetProperty("adapterImplemented").GetBoolean() && !contract.GetProperty("originalNativeImplementationRecovered").GetBoolean(), "NEW implementation distinct");
Check(a.GetProperty("returnsSameObject").GetBoolean(), "assignment return contract");
Check(typeof(New_OwnedByteString).GetConstructors().Length == 0, "only explicit factory");
Check(!typeof(New_OwnedByteString).GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static).Any(m => m.GetParameters().Any(p => typeof(Delegate).IsAssignableFrom(p.ParameterType))), "no success callback/allocator API");

using var state = New_OwnedByteString.New_DefaultAt4d90aa();
using var second = New_OwnedByteString.New_DefaultAt4d90aa();
VerifyState(state, 1); VerifyState(second, 1);
Check(!ReferenceEquals(state, second) && !ReferenceEquals(state.New_TestBackingIdentity, second.New_TestBackingIdentity), "distinct object and owned storage");
for (int n = 0; n < 128; n++)
{
    byte[] source = new byte[1 + (n % 17)];
    for (int i = 1; i < source.Length; i++) source[i] = (byte)((i * 13 + n) & 255);
    byte[] beforeInput = (byte[])source.Clone(); object prior = state.New_TestBackingIdentity;
    var result = state.New_AssignEmptyAt4d9b7e(source);
    Check(ReferenceEquals(result, state), "returns same object");
    Check(!ReferenceEquals(prior, state.New_TestBackingIdentity), "equal empty value still executes new backing commit");
    Check(source.SequenceEqual(beforeInput), "source never mutated");
    Array.Fill(source, (byte)0xfe);
    VerifyState(state, n + 2);
    var snapshot = state.CopyZeroTerminatedBytes(); snapshot[0] = (byte)(n + 1);
    Check(state.CopyZeroTerminatedBytes()[0] == 0, "snapshot mutation isolated");
    Check(!ReferenceEquals(snapshot, state.CopyZeroTerminatedBytes()), "defensive snapshot copy");
    VerifyState(second, 1);
}
foreach (int index in new[] { int.MinValue, -1, 0, 1, int.MaxValue })
    Throws<ArgumentOutOfRangeException>(() => state.ReadValueByte(index), "empty has no valid value index");
long stableVersion = state.NewManagedCommitVersion; object stableBacking = state.New_TestBackingIdentity;
Throws<ArgumentException>(() => state.New_AssignEmptyAt4d9b7e(ReadOnlySpan<byte>.Empty), "missing bounded terminator");
for (int first = 1; first < 256; first++)
{
    byte[] source = [(byte)first, 0];
    Throws<NotSupportedException>(() => state.New_AssignEmptyAt4d9b7e(source), "nonempty outside profile");
    Check(ReferenceEquals(stableBacking, state.New_TestBackingIdentity), "rejection preserves backing");
    Check(state.NewManagedCommitVersion == stableVersion, "rejection preserves commits");
}
VerifyState(state, stableVersion);

foreach (var point in new[] { New_ByteStringFailurePoint.BeforeBackingAllocation, New_ByteStringFailurePoint.AfterBackingAllocationBeforeCommit })
{
    var ctorFaults = new New_ByteStringTestFaults { Armed = point };
    New_OwnedByteString? unpublished = null;
    Throws<New_ByteStringInjectedFailureException>(() => unpublished = New_OwnedByteString.New_TestDefault(ctorFaults), "constructor failure propagates");
    Check(unpublished is null, "no partially initialized publication");
    Check(ctorFaults.AllocationCount == (point == New_ByteStringFailurePoint.BeforeBackingAllocation ? 0 : 1), "actual default allocation boundary");
    using var recovered = New_OwnedByteString.New_TestDefault(ctorFaults); VerifyState(recovered, 1);
    for (int round = 0; round < 32; round++)
    {
        var faults = new New_ByteStringTestFaults(); using var target = New_OwnedByteString.New_TestDefault(faults);
        Check(faults.AllocationCount == 1, "actual first allocation");
        object oldStorage = target.New_TestBackingIdentity; byte[] oldBytes = target.CopyZeroTerminatedBytes();
        faults.Armed = point;
        Throws<New_ByteStringInjectedFailureException>(() => target.New_AssignEmptyAt4d9b7e(new byte[] { 0 }), "assignment fault must propagate");
        Check(ReferenceEquals(oldStorage, target.New_TestBackingIdentity), "failed assignment preserves original storage identity");
        Check(oldBytes.SequenceEqual(target.CopyZeroTerminatedBytes()), "failed assignment preserves every byte");
        VerifyState(target, 1);
        Check(faults.AllocationCount == (point == New_ByteStringFailurePoint.BeforeBackingAllocation ? 1 : 2), "assignment allocation boundary");
        Check(ReferenceEquals(target, target.New_AssignEmptyAt4d9b7e(new byte[] { 0 })), "retry returns original object");
        Check(!ReferenceEquals(oldStorage, target.New_TestBackingIdentity), "retry performs real replacement");
        VerifyState(target, 2);
        // Only a retired array is mutated through the friend-test identity accessor.
        ((byte[])oldStorage)[0] = 0x99;
        Check(target.CopyZeroTerminatedBytes()[0] == 0, "retired storage detached");
    }
}
var guardFaults = new New_ByteStringTestFaults();
using (var guarded = New_OwnedByteString.New_TestDefault(guardFaults))
{
    int checkpoints = guardFaults.CheckpointCount;
    guardFaults.Armed = New_ByteStringFailurePoint.BeforeBackingAllocation;
    Throws<ArgumentException>(() => guarded.New_AssignEmptyAt4d9b7e(ReadOnlySpan<byte>.Empty), "invalid input checked before allocation");
    Throws<NotSupportedException>(() => guarded.New_AssignEmptyAt4d9b7e(new byte[] { 1, 0 }), "unsupported input checked before allocation");
    Check(guardFaults.CheckpointCount == checkpoints && guardFaults.AllocationCount == 1, "invalid input does not enter preparation");
    Check(guardFaults.Armed == New_ByteStringFailurePoint.BeforeBackingAllocation, "invalid input leaves pending NEW fault intact");
    Throws<New_ByteStringInjectedFailureException>(() => guarded.New_AssignEmptyAt4d9b7e(new byte[] { 0 }), "subsequent valid input reaches preparation");
    VerifyState(guarded, 1);
}
var overflowFaults = new New_ByteStringTestFaults();
using (var overflow = New_OwnedByteString.New_TestDefault(overflowFaults))
{
    // A test-only extreme NEW counter state; no original native state is invented.
    typeof(New_OwnedByteString).GetField("_managedCommitVersion", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(overflow, long.MaxValue);
    object prior = overflow.New_TestBackingIdentity;
    Throws<OverflowException>(() => overflow.New_AssignEmptyAt4d9b7e(new byte[] { 0 }), "NEW diagnostic counter overflow before allocation");
    Check(ReferenceEquals(prior, overflow.New_TestBackingIdentity) && overflowFaults.AllocationCount == 1, "overflow preserves storage without allocation");
    VerifyState(overflow, long.MaxValue);
}
var lifetimeFaults = new New_ByteStringTestFaults(); var lifetime = New_OwnedByteString.New_TestDefault(lifetimeFaults);
var detached = lifetime.CopyZeroTerminatedBytes(); lifetime.Dispose(); lifetime.Dispose();
Check(lifetime.IsDisposed, "idempotent lifetime end");
Check(lifetimeFaults.AllocationCount == 1, "dispose allocates nothing");
Throws<ObjectDisposedException>(() => _ = lifetime.ByteLength, "length after disposal");
Throws<ObjectDisposedException>(() => _ = lifetime.IsEmpty, "empty after disposal");
Throws<ObjectDisposedException>(() => _ = lifetime.NewManagedBackingByteCount, "backing count after disposal");
Throws<ObjectDisposedException>(() => _ = lifetime.NewManagedCommitVersion, "commit observation after disposal");
Throws<ObjectDisposedException>(() => lifetime.CopyValueBytes(), "value snapshot after disposal");
Throws<ObjectDisposedException>(() => lifetime.CopyZeroTerminatedBytes(), "terminated snapshot after disposal");
Throws<ObjectDisposedException>(() => lifetime.ReadValueByte(0), "read after disposal");
Throws<ObjectDisposedException>(() => lifetime.New_AssignEmptyAt4d9b7e(new byte[] { 0 }), "assignment after disposal");
Throws<ObjectDisposedException>(() => lifetime.New_AssignEmptyAt4d9b7e(ReadOnlySpan<byte>.Empty), "lifetime guard before input validation");
Check(lifetimeFaults.AllocationCount == 1, "invalid lifetime never allocates");
detached[0] = 0xf3; Check(lifetime.IsDisposed, "snapshot cannot revive lifetime"); VerifyState(second, 1);
Console.WriteLine($"PASS: {checks} assertions; concrete NEW owned default/independent empty assignment, identity/defensive copies, atomic failures, guards/lifetime, native unknowns retained");
