using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using GsAiStaticRecovery.Ownership;

int checks = 0, operations = 0;
var rows = new List<object>();
void Eq<T>(T actual, T expected, string why)
{ checks++; if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new Exception($"{why}: {actual} != {expected}"); }
void Same(object? actual, object? expected, string why)
{ checks++; if (!ReferenceEquals(actual, expected)) throw new Exception(why + ": pointer-image identity mismatch"); }
void Done(string name, string group, Script s, Holder? h = null, object? value = null,
    string domain = "valid-access-observation-projection", string? exception = null)
{
    Eq(s.Remaining, 0, name + " exact trace completed"); operations += s.Trace.Count;
    string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n', s.Trace)))).ToLowerInvariant();
    rows.Add(new { name, group, operations = s.Trace.Count, traceSha256 = hash, trace = s.Trace,
        current = h is null ? null : Script.Name(h.Current), baseline = h is null ? null : Script.Name(h.Baseline),
        value = Script.Name(value), domain, managedException = exception });
}
// Expected scripts below are prescribed at the boundary, not extracted from the
// recovered wrapper or from its output. No original binary/code is invoked.
void NormalCallback(Script s, Strategy guard, Strategy owner, IOwnershipStrategy? receiver, Action? effect = null)
{
    var table = new VTable(s, "VT"); var callback = new Callback(s, "Fn");
    s.E("H.ReadA8", guard); s.E("H.ReadA8", owner); s.E(owner.Name + ".Vtable00", table);
    s.E("VT.Slot30", callback); s.E("H.ReadA8", receiver); s.E("Fn.Invoke(" + Script.Name(receiver) + ")", effect: effect);
}
foreach (int flag in new[] { 0, 1, -1, 2, int.MinValue, int.MaxValue })
foreach (bool oldPresent in new[] { false, true })
foreach (bool newPresent in new[] { false, true })
{
    var s = new Script(); var old = new Strategy(s, "Old"); var baseline = new Strategy(s, "Base");
    Strategy? replacement = newPresent ? new Strategy(s, "New") : null;
    var h = new Holder(s) { Current = oldPresent ? old : null, Baseline = baseline };
    if (oldPresent) NormalCallback(s, old, old, old); else s.E("H.ReadA8", null);
    s.E("H.WriteA8(" + Script.Name(replacement) + ")");
    if (flag != 0) s.E("H.WriteB0(" + Script.Name(replacement) + ")");
    OwnershipCore.SetCurrent58B1BC(h, replacement, flag);
    Same(h.Current, replacement, "Set current"); Same(h.Baseline, flag != 0 ? replacement : baseline, "Set baseline");
    Done($"set-flag{flag}-old{oldPresent}-new{newPresent}", "set", s, h);
}
foreach (string kind in new[] { "same-old-new-still-callback", "three-distinct-current-objects", "third-null-forwarded-to-required-callback" })
{
    var s = new Script(); var a = new Strategy(s, "A"); var b = new Strategy(s, "B"); var c = new Strategy(s, "C");
    var h = new Holder(s) { Current = a, Baseline = b };
    var owner = kind == "same-old-new-still-callback" ? a : b;
    IOwnershipStrategy? receiver = kind == "third-null-forwarded-to-required-callback" ? null : kind == "same-old-new-still-callback" ? a : c;
    NormalCallback(s, a, owner, receiver); s.E("H.WriteA8(A)");
    OwnershipCore.SetCurrent58B1BC(h, a, 0);
    Same(h.Current, a, kind); Same(h.Baseline, b, kind); Done(kind, "set", s, h,
        domain: kind == "same-old-new-still-callback" ? "valid-access-observation-projection" : "changing-pointer-observation-not-native-race-equivalence");
}
foreach (int flag in new[] { 0, 1 })
{
    var s = new Script(); var old = new Strategy(s, "Old"); var baseline = new Strategy(s, "Base");
    var replacement = new Strategy(s, "New"); var mutated = new Strategy(s, "Mutated");
    var h = new Holder(s) { Current = old, Baseline = baseline };
    NormalCallback(s, old, old, old, () => {
        Same(h.Current, old, "callback before A8 write"); Same(h.Baseline, baseline, "callback before B0 write");
        h.Current = mutated; h.Baseline = mutated;
    });
    s.E("H.WriteA8(New)"); if (flag != 0) s.E("H.WriteB0(New)");
    OwnershipCore.SetCurrent58B1BC(h, replacement, flag);
    Same(h.Current, replacement, "captured replacement after callback"); Same(h.Baseline, flag == 0 ? mutated : replacement, "callback baseline mutation");
    Done("callback-mutation-flag" + flag, "callback-effects", s, h, domain: "required-callback-test-double-not-recovered-callback-body");
}
foreach (int flag in new[] { 0, 1 })
{
    var s = new Script(); var old = new Strategy(s, "Old"); var baseline = new Strategy(s, "Base");
    var replacement = new Strategy(s, "New"); var nested = new Strategy(s, "Nested");
    var h = new Holder(s) { Current = old, Baseline = baseline };
    NormalCallback(s, old, old, old, () => {
        h.Current = null; // explicit scripted callback effect before nested Set
        OwnershipCore.SetCurrent58B1BC(h, nested, 1);
    });
    s.E("H.ReadA8", null); s.E("H.WriteA8(Nested)"); s.E("H.WriteB0(Nested)");
    s.E("H.WriteA8(New)"); if (flag != 0) s.E("H.WriteB0(New)");
    OwnershipCore.SetCurrent58B1BC(h, replacement, flag);
    Same(h.Current, replacement, "outer captured replacement wins A8"); Same(h.Baseline, flag == 0 ? nested : replacement, "outer baseline flag");
    Done("one-reentrant-callback-flag" + flag, "callback-effects", s, h, domain: "bounded-scripted-reentrancy-not-native-callback-body");
}
foreach (int index in new[] { int.MinValue, -1, 24, 25, int.MaxValue })
{
    var s = new Script(); var old = new Strategy(s, "Old"); var baseline = new Strategy(s, "Base");
    var h = new Holder(s) { Current = old, Baseline = baseline };
    OwnershipCore.SwitchCurrent58B248(h, index, new Roots(s));
    Same(h.Current, old, "invalid index no writes"); Same(h.Baseline, baseline, "invalid index no writes");
    Done("switch-outside-index" + index, "switch", s, h);
}
foreach (int index in new[] { 0, 23 })
{
    var s = new Script(); var baseline = new Strategy(s, "Base"); var h = new Holder(s) { Baseline = baseline };
    s.E("H.ReadA8", null); OwnershipCore.SwitchCurrent58B248(h, index, new Roots(s));
    Same(h.Current, null, "null guard"); Same(h.Baseline, baseline, "null guard baseline");
    Done("switch-current-null-index" + index, "switch", s, h);
}
foreach (int index in Enumerable.Range(0, 24))
{
    var s = new Script(); var old = new Strategy(s, "Old"); var baseline = new Strategy(s, "Base"); var replacement = new Strategy(s, "New");
    var h = new Holder(s) { Current = old, Baseline = baseline }; var global = new Global(s); var registry = new Registry(s);
    s.E("H.ReadA8", old); s.E("Root.ReadGlobal", global); s.E("Global.LEA(1247464)", registry);
    s.E("Registry.ReadQword(" + ((long)index * 8) + ")", replacement);
    NormalCallback(s, old, old, old); s.E("H.WriteA8(New)");
    OwnershipCore.SwitchCurrent58B248(h, index, new Roots(s));
    Same(h.Current, replacement, "switched"); Same(h.Baseline, baseline, "switch retains baseline");
    Done("switch-valid-index" + index, "switch", s, h);
}
foreach (string kind in new[] { "getter-entry-null-not-rejected", "guard-not-reused-first-set-read-null", "switch-all-four-current-observations-distinct" })
{
    var s = new Script(); var a = new Strategy(s, "A"); var b = new Strategy(s, "B"); var c = new Strategy(s, "C"); var d = new Strategy(s, "D"); var n = new Strategy(s, "New");
    var h = new Holder(s) { Current = a, Baseline = d }; var global = new Global(s); var registry = new Registry(s);
    var replacement = kind == "getter-entry-null-not-rejected" ? null : n;
    s.E("H.ReadA8", a); s.E("Root.ReadGlobal", global); s.E("Global.LEA(1247464)", registry); s.E("Registry.ReadQword(72)", replacement);
    if (kind == "guard-not-reused-first-set-read-null") s.E("H.ReadA8", null);
    else if (kind == "switch-all-four-current-observations-distinct") NormalCallback(s, b, c, d);
    else NormalCallback(s, a, a, a);
    s.E("H.WriteA8(" + Script.Name(replacement) + ")"); OwnershipCore.SwitchCurrent58B248(h, 9, new Roots(s));
    Same(h.Current, replacement, "entry including null"); Same(h.Baseline, d, "baseline retained");
    Done(kind, "switch", s, h, domain: "changing-pointer-observation-not-native-race-equivalence");
}
foreach (bool hasBaseline in new[] { false, true })
foreach (bool hasCurrent in new[] { false, true })
{
    var s = new Script(); var old = new Strategy(s, "Old"); var b = new Strategy(s, "Base"); IOwnershipStrategy? baseline = hasBaseline ? b : null;
    var h = new Holder(s) { Current = hasCurrent ? old : null, Baseline = baseline };
    s.E("H.ReadB0", baseline); if (hasCurrent) NormalCallback(s, old, old, old); else s.E("H.ReadA8", null);
    s.E("H.WriteA8(" + Script.Name(baseline) + ")"); OwnershipCore.RestoreBaseline58B2A4(h);
    Same(h.Current, baseline, "restore baseline captured"); Same(h.Baseline, baseline, "restore does not write baseline");
    Done($"restore-baseline{hasBaseline}-current{hasCurrent}", "restore", s, h);
}
{
    var s = new Script(); var old = new Strategy(s, "Old"); var captured = new Strategy(s, "Captured"); var mutation = new Strategy(s, "Mutation");
    var h = new Holder(s) { Current = old, Baseline = captured };
    s.E("H.ReadB0", captured); NormalCallback(s, old, old, old, () => h.Baseline = mutation); s.E("H.WriteA8(Captured)");
    OwnershipCore.RestoreBaseline58B2A4(h);
    Same(h.Current, captured, "not re-read baseline after callback"); Same(h.Baseline, mutation, "baseline mutation retained");
    Done("restore-baseline-captured-before-callback", "restore", s, h, domain: "required-callback-test-double-not-recovered-callback-body");
}
foreach (int index in new[] { int.MinValue, -1, 0, 23, 24, int.MaxValue })
{
    var s = new Script(); var actual = OwnershipCore.RegistryGet4F2EEE(null, index);
    Same(actual, null, "null registry any index"); Done("getter-null-table-index" + index, "getter", s, value: actual);
}
// Explicit long offsets, independent of library's multiplication, expose signed
// extension and the absence of the caller-only0..23 restriction in this getter.
foreach (var pair in new (int Index, long Offset)[] { (int.MinValue, -17179869184L), (-1, -8L), (0, 0L), (23, 184L), (24, 192L), (int.MaxValue, 17179869176L) })
{
    var s = new Script(); var replacement = new Strategy(s, "Value"); var registry = new Registry(s);
    s.E("Registry.ReadQword(" + pair.Offset + ")", replacement); var actual = OwnershipCore.RegistryGet4F2EEE(registry, pair.Index);
    Same(actual, replacement, "getter identity"); Done("getter-signed-index" + pair.Index, "getter", s, value: actual,
        domain: "address-projection-not-proof-of-backing-allocation-validity");
}
{
    var s = new Script(); var registry = new Registry(s); s.E("Registry.ReadQword(0)", null);
    var actual = OwnershipCore.RegistryGet4F2EEE(registry, 0); Same(actual, null, "null entry forwarded");
    Done("getter-null-entry", "getter", s, value: actual);
}
foreach (string fault in new[] { "second-current-null", "vtable-null", "callback-null", "callback-throws" })
{
    var s = new Script(); var old = new Strategy(s, "Old"); var baseline = new Strategy(s, "Base"); var replacement = new Strategy(s, "New");
    var h = new Holder(s) { Current = old, Baseline = baseline }; var table = new VTable(s, "VT"); var callback = new Callback(s, "Fn");
    s.E("H.ReadA8", old); s.E("H.ReadA8", fault == "second-current-null" ? null : old);
    if (fault != "second-current-null") s.E("Old.Vtable00", fault == "vtable-null" ? null : table);
    if (fault != "second-current-null" && fault != "vtable-null")
    {
        s.E("VT.Slot30", fault == "callback-null" ? null : callback); s.E("H.ReadA8", old);
        if (fault == "callback-throws") s.E("Fn.Invoke(Old)", effect: () => throw new TestCallbackException());
    }
    string? exception = null;
    try { OwnershipCore.SetCurrent58B1BC(h, replacement, 1); }
    catch (NullReferenceException) { exception = nameof(NullReferenceException); }
    catch (TestCallbackException) { exception = nameof(TestCallbackException); }
    Eq(exception, fault == "callback-throws" ? nameof(TestCallbackException) : nameof(NullReferenceException), "only new managed model exception");
    Same(h.Current, old, "no post-callback writes reached"); Same(h.Baseline, baseline, "no post-callback writes reached");
    Done(fault, "negative-domain", s, h, domain: "outside-normal-return-domain-no-native-fault-or-return-claim", exception: exception);
}
Console.WriteLine(JsonSerializer.Serialize(new {
    status = "PASS", source = "self-written-injected-observation-tests-not-original-execution", scenarios = rows.Count,
    checks, strictBoundaryOperations = operations, requiredSignatures = 10, unexpandedDynamicCallbacks = 1,
    originalExecuted = false, originalEmulated = false, nativeExceptionEquivalenceAsserted = false,
    productionAdapterProvided = false, cases = rows
}, new JsonSerializerOptions { WriteIndented = true }));
