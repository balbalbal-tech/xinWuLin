using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessScripts;

var checks = new List<object>();
var failures = new List<string>();
int assertions = 0;
void Require(bool condition, string detail)
{
    assertions++;
    if (!condition) throw new InvalidOperationException(detail);
}
void Check(string name, Action test)
{
    try { test(); checks.Add(new { name, passed = true }); Console.WriteLine("PASS " + name); }
    catch (Exception error) { failures.Add(name + ": " + error.Message); checks.Add(new { name, passed = false, error = error.ToString() }); Console.WriteLine("FAIL " + name + ": " + error.Message); }
}
void Throws<T>(Action action, string? fragment = null) where T : Exception
{
    try { action(); }
    catch (T error) { Require(fragment is null || error.Message.Contains(fragment, StringComparison.Ordinal), "wrong exception: " + error.Message); return; }
    throw new InvalidOperationException("expected " + typeof(T).Name);
}
void Success(LuaResult result) => Require(result.Success, "unexpected Lua failure: " + result.Status + " " + result.Error);
void Rejected(LuaResult result, string? error = null) => Require(!result.Success && (error is null || result.Error.Contains(error, StringComparison.Ordinal)), "expected rejection " + error + ", got " + result.Status + " " + result.Error);
byte[] Text(string source) => Encoding.ASCII.GetBytes(source);
string Literal(byte[] bytes) => "\"" + string.Concat(bytes.Select(b => "\\" + b.ToString("D3"))) + "\"";
void Same(IReadOnlyList<WantedValue> actual, IReadOnlyList<WantedValue> expected)
{
    Require(actual.Count == expected.Count, "scalar count differs");
    for (int i = 0; i < actual.Count; i++)
    {
        Require(actual[i].Kind == expected[i].Kind, "scalar tag differs at " + i);
        if (actual[i].Kind is 1 or 3) Require(actual[i].Integer == expected[i].Integer, "integer/boolean differs at " + i);
        if (actual[i].Kind == 2) Require(BitConverter.DoubleToInt64Bits(actual[i].Number) == BitConverter.DoubleToInt64Bits(expected[i].Number), "double bits differ at " + i);
        if (actual[i].Kind == 4) Require(actual[i].RequireBytes().SequenceEqual(expected[i].RequireBytes()), "raw bytes differ at " + i);
    }
}
WantedValue[] Scalars() => [WantedValue.Nil, WantedValue.Int(0), WantedValue.Int(long.MinValue), WantedValue.Int(long.MaxValue), WantedValue.Num(1.25), WantedValue.Num(-0.0), WantedValue.Bool(false), WantedValue.Bool(true), WantedValue.String([0xd6, 0xd0, 0xce, 0xc4, 0, 0xff]), WantedValue.String([]), WantedValue.Nil];
WantedValue[] FullFrame(int lastLength = 4052) => Enumerable.Range(0, 8).Select(i => WantedValue.String(Enumerable.Repeat((byte)(0xa0 + i), i == 7 ? lastLength : 4096).ToArray())).ToArray();
WantedLuaVm New(Func<WantedHostCall, WantedValue[]>? callback = null, nuint limit = 2097152, int budget = 100000) => new(callback ?? (_ => []), limit, budget);

Check("codec: bit-exact scalar and raw GBK round trip", () =>
{
    var values = Scalars(); Same(WantedLuaVm.Decode(WantedLuaVm.Encode(values)), values);
    Require(WantedLuaVm.Encode([WantedValue.Int(0x0102030405060708)]).SequenceEqual(new byte[] { 1, 0, 0, 0, 1, 8, 7, 6, 5, 4, 3, 2, 1 }), "integer frame must be little endian");
});
Check("codec: count, string, and exact 32768-byte boundaries", () =>
{
    Same(WantedLuaVm.Decode(WantedLuaVm.Encode([])), []);
    var sixteen = Enumerable.Repeat(WantedValue.Nil, 16).ToArray(); Same(WantedLuaVm.Decode(WantedLuaVm.Encode(sixteen)), sixteen);
    Throws<InvalidDataException>(() => WantedLuaVm.Encode(Enumerable.Repeat(WantedValue.Nil, 17).ToArray()), "value_count");
    var full = FullFrame(); var frame = WantedLuaVm.Encode(full); Require(frame.Length == 32768, "exact-cap fixture"); Same(WantedLuaVm.Decode(frame), full);
    Throws<InvalidDataException>(() => WantedLuaVm.Encode(FullFrame(4053)), "frame_limit");
    Throws<InvalidDataException>(() => WantedLuaVm.Encode([WantedValue.String(new byte[4097])]), "string_limit");
});
Check("codec: all truncations and malformed scalar domains", () =>
{
    var valid = WantedLuaVm.Encode(Scalars());
    for (int i = 0; i < valid.Length; i++) { var truncated = valid[..i]; Throws<InvalidDataException>(() => WantedLuaVm.Decode(truncated)); }
    List<byte[]> malformed = [[17, 0, 0, 0], [1, 0, 0, 0, 255], [1, 0, 0, 0, 3, 2], [0, 0, 0, 0, 0], [1, 0, 0, 0, 4, 1, 16, 0, 0], [1, 0, 0, 0, 4, 255, 255, 255, 255], new byte[32769]];
    foreach (double number in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
    {
        byte[] frame = new byte[13]; frame[0] = 1; frame[4] = 2; BinaryPrimitives.WriteInt64LittleEndian(frame.AsSpan(5), BitConverter.DoubleToInt64Bits(number)); malformed.Add(frame);
        Throws<InvalidDataException>(() => WantedLuaVm.Encode([WantedValue.Num(number)]));
    }
    foreach (var frame in malformed) Throws<InvalidDataException>(() => WantedLuaVm.Decode(frame));
    Throws<InvalidDataException>(() => WantedLuaVm.Encode(null!));
    Throws<InvalidDataException>(() => WantedLuaVm.Encode([null!]));
    Throws<InvalidDataException>(() => WantedLuaVm.Encode([new(99)]));
    Throws<InvalidDataException>(() => WantedLuaVm.Encode([new(3, Integer: 2)]));
    Throws<InvalidDataException>(() => WantedLuaVm.Encode([new(4)]));
});
Check("codec: strict integer conversions", () =>
{
    Require(WantedValue.Int(long.MaxValue).RequireInteger() == long.MaxValue, "integer max");
    Require(WantedValue.Num(-9223372036854775808d).RequireInteger() == long.MinValue, "double integer min");
    Require(WantedValue.Num(23).RequireInteger() == 23, "integral double");
    foreach (double d in new[] { 9223372036854775808d, double.NaN, double.PositiveInfinity, -1.5 }) Throws<InvalidDataException>(() => WantedValue.Num(d).RequireInteger());
    Throws<InvalidDataException>(() => WantedValue.Nil.RequireInteger());
    Throws<InvalidDataException>(() => WantedValue.Bool(false).RequireInteger());
});
Check("real ABI: official version and scalar reply-to-argument round trip", () =>
{
    Require(LuaVm.Version == "Lua 5.5.1", "official runtime version"); var expected = Scalars(); int calls = 0;
    using var vm = New(call => { Require(call.Player == 1234567890123, "64-bit player context"); calls++; if (call.Name == "GetTask") { Require(call.Arguments.Count == 0, "empty argument frame"); return expected; } Require(call.Name == "SetTask", "API name"); Same(call.Arguments, expected); return []; });
    Success(vm.Load(Text("function WantedTargetMain() SetTask(GetTask()) end")));
    Success(vm.Invoke(1234567890123, "WantedTargetMain")); Require(calls == 2, "both sides of ABI reached"); Require(vm.Memory is > 0 and <= 2097152, "bounded native memory");
});
Check("real ABI: native argument caps and exact-cap reply", () =>
{
    foreach (int count in new[] { 16, 17 })
    {
        int calls = 0; using var vm = New(call => { calls++; Require(call.Arguments.Count == count, "count"); return []; });
        Success(vm.Load(Text("function WantedTargetMain() GetTask(" + string.Join(',', Enumerable.Repeat("nil", count)) + ") end")));
        var result = vm.Invoke(1, "WantedTargetMain"); if (count == 16) { Success(result); Require(calls == 1, "16 args dispatched"); } else { Rejected(result, "argument_limit"); Require(calls == 0, "17 args rejected before callback"); }
    }
    foreach (int length in new[] { 4096, 4097 })
    {
        int calls = 0; using var vm = New(call => { calls++; Require(call.Arguments.Single().RequireBytes().Length == length, "string size"); return []; });
        Success(vm.Load(Text("function WantedTargetMain() GetTask('" + new string('a', length) + "') end")));
        var result = vm.Invoke(1, "WantedTargetMain"); if (length == 4096) Success(result); else { Rejected(result, "string_limit"); Require(calls == 0, "oversize string reached callback"); }
    }
    foreach (int extra in new[] { 0, 1 })
    {
        int calls = 0; var full = FullFrame(4052 + extra); using var vm = New(call => { calls++; Same(call.Arguments, full); return []; });
        Success(vm.Load(Text("function WantedTargetMain() GetTask(" + string.Join(',', full.Select(v => Literal(v.RequireBytes()))) + ") end")));
        var result = vm.Invoke(1, "WantedTargetMain"); if (extra == 0) { Success(result); Require(calls == 1, "exact-cap callback"); } else { Rejected(result, "frame_limit"); Require(calls == 0, "over-cap callback"); }
    }
    using var reply = New(call => { if (call.Name == "GetTask") return FullFrame(); Same(call.Arguments, FullFrame()); return []; });
    Success(reply.Load(Text("function WantedTargetMain() SetTask(GetTask()) end"))); Success(reply.Invoke(1, "WantedTargetMain"));
    var sixteenResults = Enumerable.Range(0, 16).Select(i => WantedValue.Int(i)).ToArray();
    using var sixteenReply = New(call => { if (call.Name == "GetTask") { Require(call.Arguments.Count == 16, "full input stack"); return sixteenResults; } Same(call.Arguments, sixteenResults); return []; });
    Success(sixteenReply.Load(Text("function WantedTargetMain() SetTask(GetTask(" + string.Join(',', Enumerable.Repeat("nil", 16)) + ")) end"))); Success(sixteenReply.Invoke(1, "WantedTargetMain"));
});
Check("real ABI: invalid managed replies are caught before native return", () =>
{
    WantedValue[][] replies = [null!, [null!], [new(99)], [new(3, Integer: 4)], [new(4)], [WantedValue.Num(double.NaN)], [WantedValue.String(new byte[4097])], Enumerable.Repeat(WantedValue.Nil, 17).ToArray(), FullFrame(4053)];
    foreach (var bad in replies)
    {
        bool broken = true; using var vm = New(_ => broken ? bad : []); Success(vm.Load(Text("function WantedTargetMain() GetTask() end")));
        Rejected(vm.Invoke(1, "WantedTargetMain"), "host_failed_1"); Require(!string.IsNullOrEmpty(vm.LastHostError), "missing managed callback error"); broken = false; Success(vm.Invoke(1, "WantedTargetMain")); Require(vm.LastHostError is null, "last error must reset");
    }
});
Check("real ABI: thrown callbacks and throwing Message getter remain contained", () =>
{
    foreach (Exception error in new Exception[] { new InvalidOperationException("fixture callback failure"), new ThrowingMessageException() })
    {
        bool broken = true; using var vm = New(_ => { if (broken) throw error; return []; }); Success(vm.Load(Text("function WantedTargetMain() GetTask() end")));
        Rejected(vm.Invoke(1, "WantedTargetMain"), "host_failed_1"); Require(vm.LastHostError == (error is ThrowingMessageException ? "wanted_host_callback_exception" : "InvalidOperationException: fixture callback failure"), "safe diagnostic fallback");
        broken = false; Success(vm.Invoke(1, "WantedTargetMain"));
    }
});
Check("real ABI: callback reentry, active disposal, and disposed guards", () =>
{
    for (int mode = 0; mode < 3; mode++)
    {
        int selected = mode; bool attack = true; WantedLuaVm? captured = null;
        using var vm = New(_ => { if (attack) { if (selected == 0) captured!.Invoke(1, "WantedTargetMain"); else if (selected == 1) captured!.Load(Text("")); else captured!.Dispose(); } return []; }); captured = vm;
        Success(vm.Load(Text("function WantedTargetMain() GetTask() end"))); Rejected(vm.Invoke(1, "WantedTargetMain"), "host_failed_1");
        Require(vm.LastHostError!.Contains(mode == 2 ? "dispose_active" : "reentry", StringComparison.Ordinal), "lifecycle diagnostic"); attack = false; Success(vm.Invoke(1, "WantedTargetMain"));
    }
    var disposed = New(); disposed.Dispose(); disposed.Dispose();
    Throws<ObjectDisposedException>(() => disposed.Load(Text(""))); Throws<ObjectDisposedException>(() => disposed.Invoke(1, "WantedTargetMain")); Throws<ObjectDisposedException>(() => _ = disposed.Memory);
});
Check("sandbox: complete entry and host API allowlists", () =>
{
    string[] entries = ["WantedTargetMain", "Killer_Fight", "Killer_Exit", "WantedOfficerMain", "Task_Confirm", "Task_Finish", "Task_Cancel", "Task_CancelConfirm", "Task_Show", "Task_Backdrop", "Taks_Exit", "Task_Exit", "CreateKiller", "TimeOut"];
    string[] names = ["GetTask", "SetTask", "GetLevel", "GetWorldPos", "GetTime", "date", "random", "GetTargetNpcName", "GetTargetNpc", "GetPlayerSex", "Say", "Talk", "TaskTip", "GetTrigger", "RemoveTrigger", "CreateTrigger", "ContinueTimer", "CreateNpc", "SetNpcScript", "SetNpcLifeTime", "ChangeNpcToFight", "GetItemCount", "AddItem", "DelItem", "GetReputation", "ModifyReputation", "Msg2Player", "IsSSstemOpen", "gf_Judge_Room_Weight", "gf_Modify", "Earn", "ModifyExp", "GetName", "__WantedTableCell", "__WantedTableRows", "__WantedTableSelectRow", "__WantedDailyGet", "__WantedDailyAdd", "__WantedGiveClause"];
    var seen = new List<string>(); using var vm = New(call => { seen.Add(call.Name); return []; });
    Success(vm.Load(Text(string.Join('\n', entries.Select(entry => "function " + entry + "() " + string.Join(' ', names.Select(name => name + "()")) + " end")) + "\nfunction Unauthorized() GetTask() end")));
    foreach (var entry in entries) { seen.Clear(); Success(vm.Invoke(1, entry)); Require(seen.SequenceEqual(names), "allowlisted host dispatch names"); }
    foreach (var entry in new[] { "Unauthorized", "", "wantedtargetmain", "WantedTargetMain ", "../WantedTargetMain" }) Rejected(vm.Invoke(1, entry));
    Rejected(vm.Invoke(0, entries[0])); Rejected(vm.Invoke(-1, entries[0]));
});
Check("sandbox: embedded NUL cannot alias an allowed entry", () =>
{
    int calls = 0; using var vm = New(_ => { calls++; return []; }); Success(vm.Load(Text("function WantedTargetMain() GetTask() end")));
    try { Rejected(vm.Invoke(1, "WantedTargetMain\0Unauthorized")); }
    catch (ArgumentException) { }
    Require(calls == 0, "NUL-suffixed entry dispatched an allowed prefix");
});
Check("sandbox: unavailable libraries and non-scalar API arguments", () =>
{
    foreach (var expression in new[] { "os", "io", "require", "debug", "coroutine", "string", "table", "load", "loadfile", "dofile", "collectgarbage", "pcall", "xpcall", "getmetatable", "setmetatable", "rawget", "rawset", "pairs", "next", "_G", "_VERSION" })
    {
        using var vm = New(); Success(vm.Load(Text("function WantedTargetMain() local blocked = " + expression + " end"))); Rejected(vm.Invoke(1, "WantedTargetMain"), "unknown_global");
    }
    foreach (var expression in new[] { "{}", "function() end", "0/0", "1/0" })
    {
        int calls = 0; using var vm = New(_ => { calls++; return []; }); Success(vm.Load(Text("function WantedTargetMain() GetTask(" + expression + ") end"))); Rejected(vm.Invoke(1, "WantedTargetMain")); Require(calls == 0, "invalid argument crossed callback");
    }
    using var strings = New(); Success(strings.Load(Text("function WantedTargetMain() local escaped = ('hello').sub end"))); Rejected(strings.Invoke(1, "WantedTargetMain"));
});
Check("sandbox: context tampering and load-time host call rejection", () =>
{
    foreach (string changed in new[] { "0", "2", "nil", "'1'", "1.0" })
    {
        int calls = 0; using var vm = New(_ => { calls++; return []; }); Success(vm.Load(Text("function WantedTargetMain() PlayerIndex=" + changed + "; GetTask() end\nfunction Task_Show() GetTask() end")));
        Rejected(vm.Invoke(1, "WantedTargetMain"), changed == "nil" ? "unknown_global: PlayerIndex" : "context_changed"); Require(calls == 0, "tampered context crossed callback"); Success(vm.Invoke(1, "Task_Show")); Require(calls == 1, "context reset on next invocation");
    }
    using var top = New(_ => throw new InvalidOperationException("must not reach callback")); Rejected(top.Load(Text("GetTask()")), "missing_context"); Rejected(top.Invoke(1, "WantedTargetMain")); Rejected(top.Load(Text("function WantedTargetMain() end")));
});
Check("sandbox: text-only loading, source cap, and one-shot load", () =>
{
    using (var vm = New()) { Rejected(vm.Load([0x1b, 0x4c, 0x75, 0x61, 0x55, 0, 0x19, 0x93, 13, 10, 26, 10]), "binary"); Rejected(vm.Load(Text("function WantedTargetMain() end"))); }
    using (var vm = New()) { Success(vm.Load(Text("function WantedTargetMain() end"))); Rejected(vm.Load(Text(""))); Success(vm.Invoke(1, "WantedTargetMain")); }
    using (var vm = New()) { Rejected(vm.Load(new byte[1048577])); Success(vm.Load(Text("function WantedTargetMain() end"))); }
    using (var vm = New()) { Rejected(vm.Load(Text("function broken("))); Rejected(vm.Invoke(1, "WantedTargetMain")); }
});
Check("budgets: infinite load/run and bounded memory exhaustion", () =>
{
    using (var vm = New(budget: 1000)) Rejected(vm.Load(Text("while true do end")), "instruction_budget");
    using (var vm = New(budget: 1000)) { Success(vm.Load(Text("function WantedTargetMain() while true do end end\nfunction Task_Show() end"))); Rejected(vm.Invoke(1, "WantedTargetMain"), "instruction_budget"); Success(vm.Invoke(1, "Task_Show")); }
    using (var vm = New(limit: 65536, budget: 1000000)) { Success(vm.Load(Text("function WantedTargetMain() local t={} for i=1,100000 do t[i]=i end end\nfunction Task_Show() end"))); Rejected(vm.Invoke(1, "WantedTargetMain"), "memory"); Require(vm.Memory <= 65536, "memory exceeded limit"); Success(vm.Invoke(1, "Task_Show")); }
    Throws<InvalidOperationException>(() => { using var vm = New(limit: 65535); }, "create_failed");
    Throws<InvalidOperationException>(() => { using var vm = New(limit: 16777217); }, "create_failed");
    Throws<InvalidOperationException>(() => { using var vm = New(budget: 99); }, "create_failed");
    Throws<InvalidOperationException>(() => { using var vm = New(budget: 10000001); }, "create_failed");
});
Check("lifetime: callback survives GC and concurrent calls serialize", () =>
{
    int calls = 0; using var vm = New(_ => { calls++; if (calls == 1) { GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); } return []; }); Success(vm.Load(Text("function WantedTargetMain() GetTask() end")));
    Parallel.For(0, 100, _ => { var result = vm.Invoke(1, "WantedTargetMain"); if (!result.Success) throw new InvalidOperationException(result.Error); }); Require(calls == 100, "concurrent callbacks lost or repeated");
});

string report = JsonSerializer.Serialize(new { suite = "WantedLuaBridge", runtime = LuaVm.Version, scope = "New official Lua scalar bridge only; no original GS runtime", passed = failures.Count == 0, assertions, checks, failures }, new JsonSerializerOptions { WriteIndented = true });
if (args.Length == 2 && args[0] == "--report") { string path = Path.GetFullPath(args[1]); Directory.CreateDirectory(Path.GetDirectoryName(path)!); File.WriteAllText(path, report + "\n"); }
Console.WriteLine(report);
return failures.Count == 0 ? 0 : 1;

sealed class ThrowingMessageException : Exception
{
    public override string Message => throw new InvalidOperationException("diagnostic getter deliberately throws");
}
