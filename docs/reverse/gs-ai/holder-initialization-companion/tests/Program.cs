using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using GsAiStaticRecovery.HolderInitialization;

int checks = 0, operations = 0; var rows = new List<object>();
void Eq<T>(T actual, T expected, string why)
{ checks++; if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new Exception($"{why}: {actual} != {expected}"); }
void Same(object? actual, object? expected, string why)
{ checks++; if (!ReferenceEquals(actual, expected)) throw new Exception(why + ": reference identity mismatch"); }
void Bytes(byte[] actual, byte[] expected, string why)
{
    checks++;
    if (!actual.SequenceEqual(expected)) throw new Exception(why + ": byte mismatch at " + Enumerable.Range(0, expected.Length).First(i => actual[i] != expected[i]));
}
void Done(string name, string group, Script s, Holder h, int remaining = 0, string? exception = null,
    string domain = "valid-access-required-callee-observation-projection")
{
    Eq(s.Remaining, remaining, name + " exact script position"); operations += s.Trace.Count;
    rows.Add(new { name, group, operations = s.Trace.Count, traceSha256 = Hash(Encoding.UTF8.GetBytes(string.Join('\n', s.Trace))),
        trace = s.Trace, bytesSha256 = Hash(h.Bytes), owner = Script.Name(h.Owner), current = Script.Name(h.Current), baseline = Script.Name(h.Baseline), domain, managedException = exception });
}
string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
byte[] Pattern(int kind) => Enumerable.Range(0, 0xd0).Select(i => kind switch { 0 => (byte)0, 1 => (byte)255, 2 => (byte)0x5a, _ => unchecked((byte)(i ^ 0xa5)) }).ToArray();
var oldCurrent = new Owner("OldCurrent", 0x1111222233334444); var oldBaseline = new Owner("OldBaseline", 0x5555666677778888);
var oldOwner = new Owner("OldOwner", 0x9999aaaabbbbcccc); var newOwner = new Owner("NewOwner", 0xddddeeeeffff0001);
var other = new Owner("Other", 0x0102030405060708);
Holder Make(Script s, int pattern)
{ var h = new Holder(s, Pattern(pattern)); h.RawPointer(0xa8, oldCurrent); h.RawPointer(0xb0, oldBaseline); h.RawPointer(0xb8, oldOwner); return h; }
// Test oracle is a direct byte-mask description of the prefix, independent of
// the recovered wrapper and independent of ordering checked by the script.
byte[] PrefixExpected(byte[] initial)
{
    byte[] b = (byte[])initial.Clone();
    b.AsSpan(0x00, 0x30).Clear(); b.AsSpan(0x14, 4).Fill(255); b[0x30] = 0;
    b.AsSpan(0x34, 0x10).Fill(255); b.AsSpan(0x54, 0x50).Clear(); b[0x8a] = 100;
    b.AsSpan(0xa8, 0x10).Clear(); return b; // preserve31..33,44..53,A4..A7,B8..CF
}
void OwnerExpected(byte[] b, IInitializationOwnerImage? owner) => BinaryPrimitives.WriteUInt64LittleEndian(b.AsSpan(0xb8, 8), Holder.Bits(owner));
// Prescribed instruction order. Each plan step also has a separate expected
// prefix write used only in managed-stop negative tests, not as native emulation.
List<Action<byte[]>> Plan(Script s, Holder h, IInitializationOwnerImage? owner, Action? unknownEffect = null)
{
    var mutations = new List<Action<byte[]>>();
    void E(string call, object? value, Action<byte[]> mutation, Action? effect = null)
    { s.E(call, value, effect); mutations.Add(mutation); }
    void W32(int offset, int value) => E($"H.W32({offset:x},{value})", null, b => BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(offset, 4), value));
    void W8(int offset, byte value) => E($"H.W8({offset:x},{value})", null, b => b[offset] = value);
    void Fill(int offset, int value, int count)
    {
        E("H.LEA(" + offset + ")", new Address(h, offset), _ => { });
        E($"Memset(H+{offset:x},{value},{count})", null, b => b.AsSpan(offset, count).Fill(unchecked((byte)value)));
    }
    // This order is deliberately NOT sorted by address.
    foreach (int offset in new[] { 0x00, 0x04, 0x08, 0x0c, 0x10 }) W32(offset, 0);
    W32(0x14, -1);
    foreach (int offset in new[] { 0x18, 0x1c, 0x2c, 0x20, 0x24, 0x28, 0x6c, 0x68 }) W32(offset, 0);
    W8(0x30, 0); Fill(0x34, -1, 0x10); Fill(0x54, 0, 0x10);
    E("H.WNull64(a8)", null, b => b.AsSpan(0xa8, 8).Clear()); E("H.WNull64(b0)", null, b => b.AsSpan(0xb0, 8).Clear());
    W32(0x64, 0); W32(0x70, 0); Fill(0x74, 0, 0x1c); W8(0x8a, 100); Fill(0x90, 0, 0x14);
    E("Unknown591C22(H)", null, _ => { }, unknownEffect);
    E("H.WOwnerB8(" + Script.Name(owner) + ")", null, b => OwnerExpected(b, owner));
    return mutations;
}
foreach (int pattern in new[] { 0, 1, 2, 3 })
foreach (string kind in new[] { "null", "old", "new", "holder-alias" })
{
    var s = new Script(); var h = Make(s, pattern); byte[] initial = (byte[])h.Bytes.Clone(); byte[] expected = PrefixExpected(initial);
    IInitializationOwnerImage? owner = kind switch { "null" => null, "old" => oldOwner, "new" => newOwner, _ => h };
    Plan(s, h, owner, () => {
        Bytes(h.Bytes, expected, "exact prefix before required callee"); Same(h.Owner, oldOwner, "new owner not written before unknown");
        Same(h.Current, null, "A8 cleared before callee"); Same(h.Baseline, null, "B0 cleared before callee");
    });
    HolderInitializationCore.Initialize58B040(h, owner, new Native(s)); OwnerExpected(expected, owner);
    Bytes(h.Bytes, expected, "prefix plus final owner only"); Same(h.Owner, owner, "captured owner identity");
    Done($"initialize-pattern{pattern}-{kind}", "initialize", s, h);
}
foreach (IInitializationOwnerImage? owner in new IInitializationOwnerImage?[] { null, oldOwner, newOwner })
{
    var s = new Script(); var h = Make(s, 3); byte[] expected = PrefixExpected(h.Bytes);
    Plan(s, h, owner, () => {
        Bytes(h.Bytes, expected, "prefix before mutating unknown"); Same(h.Owner, oldOwner, "old owner visible to unknown");
        h.Bytes[0] = 77; h.Bytes[0x31] = 88; h.Bytes[0x8a] = 99;
        h.RawPointer(0xa8, other); h.RawPointer(0xb0, other); h.RawPointer(0xb8, other);
    });
    HolderInitializationCore.Initialize58B040(h, owner, new Native(s));
    expected[0] = 77; expected[0x31] = 88; expected[0x8a] = 99;
    BinaryPrimitives.WriteUInt64LittleEndian(expected.AsSpan(0xa8, 8), other.Token); BinaryPrimitives.WriteUInt64LittleEndian(expected.AsSpan(0xb0, 8), other.Token); OwnerExpected(expected, owner);
    Bytes(h.Bytes, expected, "unknown mutations survive except captured final owner"); Same(h.Current, other, "no A8 re-clear"); Same(h.Baseline, other, "no B0 re-clear"); Same(h.Owner, owner, "captured owner overwrites unknown owner");
    Done("unknown-mutates-then-owner-" + Script.Name(owner), "unknown-effects", s, h,
        domain: "scripted-unknown-callee-effects-not-recovered-native-body");
}
// Same token, different managed image: require pointer-image identity, not values.
{
    var s = new Script(); var h = Make(s, 2); var sameBitsOtherObject = new Owner("SameBitsDifferentObject", oldOwner.Token);
    Plan(s, h, sameBitsOtherObject); HolderInitializationCore.Initialize58B040(h, sameBitsOtherObject, new Native(s));
    Same(h.Owner, sameBitsOtherObject, "captured object not equivalent old-owner object");
    Done("same-token-does-not-justify-skip-owner-write", "initialize", s, h,
        domain: "managed-pointer-image-identity-test-not-native-address-alias-equivalence");
}
foreach (string kind in new[] { "null", "old", "new", "holder-alias" })
{
    var s = new Script(); var h = Make(s, 3); byte[] expected = (byte[])h.Bytes.Clone();
    IInitializationOwnerImage? owner = kind switch { "null" => null, "old" => oldOwner, "new" => newOwner, _ => h };
    s.E("H.WOwnerB8(" + Script.Name(owner) + ")"); HolderInitializationCore.SetOwner58B22A(h, owner); OwnerExpected(expected, owner);
    Bytes(h.Bytes, expected, "direct setter touches only B8"); Same(h.Owner, owner, "direct setter identity");
    Same(h.Current, oldCurrent, "direct setter does not clear current"); Same(h.Baseline, oldBaseline, "direct setter does not clear baseline");
    Done("direct-owner-" + kind, "owner-setter", s, h);
}
// Every boundary can stop the NEW managed projection. No native exception/fault
// claim, and no original instruction/CPU is interpreted. Prefix is not rolled back.
int stepCount;
{ var s = new Script(); var h = Make(s, 3); stepCount = Plan(s, h, newOwner).Count; }
for (int stop = 0; stop < stepCount; stop++)
{
    var s = new Script { StopAt = stop }; var h = Make(s, 3); byte[] expected = (byte[])h.Bytes.Clone(); var mutations = Plan(s, h, newOwner);
    for (int i = 0; i < stop; i++) mutations[i](expected);
    string? exception = null;
    try { HolderInitializationCore.Initialize58B040(h, newOwner, new Native(s)); }
    catch (TestBoundaryStop) { exception = nameof(TestBoundaryStop); }
    Eq(exception, nameof(TestBoundaryStop), "scripted stop propagated"); Bytes(h.Bytes, expected, "partial prefix no rollback/post-stop write");
    Same(h.Owner, oldOwner, "final owner store not completed after stop");
    Done("managed-stop-before-step" + stop, "negative-domain", s, h, stepCount - stop - 1, exception,
        "outside-normal-return-domain-managed-test-stop-only-no-native-fault-or-unwind-equivalence");
}
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", source = "self-written-injected-tests-not-original-execution",
    scenarios = rows.Count, checks, strictBoundaryOperations = operations, normalInitializationBoundaryOperations = stepCount,
    requiredSignatures = 7, identifiedRequiredImports = 1, unknownNativeCallees = 1,
    originalExecuted = false, originalEmulated = false, nativeExceptionEquivalenceAsserted = false,
    schedulerReimplemented = false, productionAdapterProvided = false, cases = rows
}, new JsonSerializerOptions { WriteIndented = true }));
