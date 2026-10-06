using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;

if (args.Length == 1 && args[0] == "--probe-warrant-api")
{
    try { WantedLuaVm.RequireWarrantApi(); Console.WriteLine("wanted_warrant_api_v1"); return 0; }
    catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); return 2; }
}
string Argument(string name)
{
    int i = Array.IndexOf(args, name);
    return i >= 0 && i + 1 < args.Length ? args[i + 1] : throw new ArgumentException(name + " required");
}
string sourceRoot = Path.GetFullPath(Argument("--source-root"));
string reportFile = Path.GetFullPath(Argument("--report"));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Encoding gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
byte[] module = WantedWarrantSource.BuildBytes(sourceRoot);
List<object> checks = []; List<string> failures = []; int assertions = 0;
void Require(bool condition, string detail) { assertions++; if (!condition) throw new InvalidOperationException(detail); }
void Check(string name, Action test)
{
    try { test(); checks.Add(new { name, passed = true }); Console.WriteLine("PASS " + name); }
    catch (Exception ex) { failures.Add(name + ": " + ex.Message); checks.Add(new { name, passed = false, error = ex.ToString() }); Console.WriteLine("FAIL " + name + ": " + ex.Message); }
}
void Good(LuaResult result) => Require(result.Success, result.Error);
void Bad(LuaResult result, string? fragment = null) => Require(!result.Success && (fragment is null || result.Error.Contains(fragment, StringComparison.Ordinal)), "expected error " + fragment + ": " + result.Error);
void Throws<T>(Action action, string? fragment = null) where T : Exception
{
    try { action(); }
    catch (T ex) { Require(fragment is null || ex.Message.Contains(fragment, StringComparison.Ordinal), "wrong error " + ex.Message); return; }
    throw new InvalidOperationException("expected " + typeof(T).Name);
}
string Text(WantedValue value) => gbk.GetString(value.RequireBytes());
string Names(Fixture host) => string.Join(',', host.Calls.Select(call => call.Name));
WantedHostCall[] Named(Fixture host, string name) => host.Calls.Where(call => call.Name == name).ToArray();
string Signature(WantedHostCall call) => call.Name + "(" + string.Join(',', call.Arguments.Select(value => value.Kind switch
{
    0 => "nil", 1 => "i:" + value.Integer, 2 => "n:" + value.Number.ToString("R", CultureInfo.InvariantCulture),
    3 => "b:" + value.Integer, 4 => "s:" + Convert.ToHexString(value.RequireBytes()), _ => "invalid"
})) + ")";
byte[] WithLocalProbe(string expression)
{
    // Synthetic test-only replacement inside the module-local Say scope; pinned
    // source files and the production builder remain untouched.
    byte[] suffix = Encoding.ASCII.GetBytes("WantedWarrantNothing=nothing\nend\n");
    Require(module.AsSpan().EndsWith(suffix), "probe boundary");
    return module[..^4].Concat(gbk.GetBytes("WantedWarrantOnUse=function() " + expression + " end\nend\n")).ToArray();
}
(LuaResult Result, string? HostError) Run(Fixture host, string? entry = null, byte[]? source = null)
{
    using var vm = new WantedLuaVm(host.Call); Good(vm.Load(source ?? module));
    var result = vm.Invoke(71, entry ?? WantedWarrantSource.Entry); return (result, vm.LastHostError);
}
(LuaResult Result, string? HostError) Travel(Fixture host, int map = 204, int x = 1453, int y = 3468)
{
    using var vm = new WantedLuaVm(host.Call); Good(vm.Load(module));
    var result = vm.InvokeWarrantTravel(71, map, x, y); return (result, vm.LastHostError);
}

Check("independent fixed ABI capability and retained death probe", () =>
{
    WantedLuaVm.RequireWarrantApi(); WantedLuaVm.RequireDeathApi();
    Require(LuaVm.Version == "Lua 5.5.1", "official version");
});
Check("eight pinned identities, raw emitted spans and exact item binding", () =>
{
    using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(sourceRoot, "manifest.json")));
    Require(manifest.RootElement.GetProperty("sourceCommit").GetString() == WantedWarrantSource.Commit, "commit");
    Require(manifest.RootElement.GetProperty("sourceFiles").GetArrayLength() == 8, "source count");
    foreach (var f in manifest.RootElement.GetProperty("sourceFiles").EnumerateArray())
    {
        byte[] raw = File.ReadAllBytes(Path.Combine(sourceRoot, f.GetProperty("path").GetString()!));
        Require(raw.Length == f.GetProperty("bytes").GetInt32(), "source bytes");
        Require(Convert.ToHexString(SHA256.HashData(raw)).Equals(f.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "source sha256");
        foreach (var span in f.GetProperty("emittedSpans").EnumerateArray())
        {
            byte[] selected = Lines(raw, span.GetProperty("firstLine").GetInt32(), span.GetProperty("lastLine").GetInt32());
            Require(Convert.ToHexString(SHA256.HashData(selected)).Equals(span.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "span sha256");
            Require(module.AsSpan().IndexOf(selected) >= 0, "exact span absent");
        }
    }
    string assembled = gbk.GetString(module);
    foreach (string forbidden in new[] { "Include(", "Import(", "dostring(", "load(", "SetTask(" })
        Require(!assembled.Contains(forbidden, StringComparison.Ordinal), "unexpected source dependency " + forbidden);
    byte[] item = File.ReadAllBytes(Path.Combine(sourceRoot, "settings/item/warrant-2-0-338.row"));
    Require(Convert.ToHexString(SHA256.HashData(item)).Equals("c883c9d43cab06a1c75c35b7a784a62eb2c99a853f1c3e08a238421be3f33b98", StringComparison.OrdinalIgnoreCase), "item pin");
    Require(gbk.GetString(item).Contains("\\script\\item\\tongjiling.lua", StringComparison.Ordinal), "item script binding");
});
Check("every raw source mutation and oversize source reject admission", () =>
{
    string temp = Path.Combine(Path.GetTempPath(), "wanted-warrant-source-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(temp);
    try
    {
        foreach (string file in Directory.GetFiles(sourceRoot, "*", SearchOption.AllDirectories))
        {
            string destination = Path.Combine(temp, Path.GetRelativePath(sourceRoot, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!); File.Copy(file, destination);
        }
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(temp, "manifest.json")));
        foreach (var input in manifest.RootElement.GetProperty("sourceFiles").EnumerateArray())
        {
            string file = Path.Combine(temp, input.GetProperty("path").GetString()!); byte[] raw = File.ReadAllBytes(file);
            File.WriteAllBytes(file, raw.Concat(new byte[] { 32 }).ToArray());
            Throws<InvalidDataException>(() => WantedWarrantSource.BuildBytes(temp), "wanted_warrant_source_identity:");
            File.WriteAllBytes(file, raw);
        }
        File.WriteAllBytes(Path.Combine(temp, "script/item/tongjiling.lua"), new byte[128 * 1024 + 1]);
        Throws<InvalidDataException>(() => WantedWarrantSource.BuildBytes(temp), "wanted_warrant_source_budget:");
    }
    finally { Directory.Delete(temp, true); }
});
Check("active VIP preserves two clock reads, raw text, source callback triple and no effects", () =>
{
    var host = new Fixture(); Good(Run(host).Result);
    Require(Names(host) == "GetTask,GetTask,GetTask,GetTask,GetTask,GetTime,GetTime,GetTask,GetTask,Say", Names(host));
    Require(Named(host, "GetTask").Select(c => c.Arguments.Single().RequireInteger()).SequenceEqual(new long[] { 1100, 1103, 1104, 1101, 1112, 1300, 1301 }), "task order");
    var say = Named(host, "Say").Single(); Require(say.Arguments.Count == 4 && say.Arguments[1].RequireInteger() == 2, "flattened Say count");
    string title = "前往<color=yellow>少林(181,216)<color>附近截杀杀手<color=yellow>赵俊<color>。（剩余时间： <color=yellow>0<color>时<color=yellow>28<color>分<color=yellow>20<color>秒 )";
    Require(say.Arguments[0].RequireBytes().SequenceEqual(gbk.GetBytes(title)), "raw source title bytes");
    Require(say.Arguments[2].RequireBytes().SequenceEqual(gbk.GetBytes("传送到杀手位置/#go_to_kill_pos(204, 1453, 3468)")), "source callback bytes");
    Require(say.Arguments[3].RequireBytes().SequenceEqual(gbk.GetBytes("结束对话/nothing")), "close bytes");
    Require(host.Calls.All(call => WantedWarrantSource.RequiredHostApis.Contains(call.Name)) && !host.Moved && !host.FightApplied, "unlisted/eager effect");
});
Check("all329 source positions preserve raw destination and map display", () =>
{
    string[] rows = gbk.GetString(File.ReadAllBytes(Path.Combine(sourceRoot, "settings/task/killer/killer_pos.txt"))).Split('\n').Skip(2).Where(s => s.Length > 0).ToArray();
    Require(rows.Length == 329, "position count");
    foreach (string row in rows)
    {
        string[] cells = row.TrimEnd('\r').Split('\t'); var host = new Fixture(); host.Tasks[1101] = int.Parse(cells[1], CultureInfo.InvariantCulture);
        Good(Run(host).Result); var say = Named(host, "Say").Single();
        Require(Text(say.Arguments[0]).Contains(cells[2] + "(" + cells[6] + "," + cells[7] + ")", StringComparison.Ordinal), "display row " + cells[1]);
        Require(Text(say.Arguments[2]) == "传送到杀手位置/#go_to_kill_pos(" + cells[3] + ", " + cells[4] + ", " + cells[5] + ")", "destination row " + cells[1]);
    }
});
Check("non-VIP strict expiry and unused1300 read are preserved", () =>
{
    foreach (int expiration in new[] { 0, 9999, 10000, 10001 })
    foreach (int expireType in new[] { int.MinValue, 0, 1, int.MaxValue })
    {
        var host = new Fixture(); host.Tasks[1300] = expireType; host.Tasks[1301] = expiration; Good(Run(host).Result);
        var say = Named(host, "Say").Single(); Require(say.Arguments[1].RequireInteger() == (expiration > 10000 ? 2 : 1), "VIP predicate");
        Require(Named(host, "GetTask").Any(call => call.Arguments[0].RequireInteger() == 1300), "unused read omitted");
    }
});
Check("unknown observations stop at first reached source read without defaults", () =>
{
    foreach (int unknown in new[] { 1100, 1103, 1104, 1101, 1112, 1300, 1301 })
    {
        var host = new Fixture { UnknownTask = unknown }; var result = Run(host); Bad(result.Result, "host_failed_1");
        Require(result.HostError?.Contains("fixture_unknown_task:" + unknown, StringComparison.Ordinal) == true, "unknown diagnostic");
        Require(host.Calls.Last().Name == "GetTask" && host.Calls.Last().Arguments[0].RequireInteger() == unknown, "unknown did not stop source");
        Require(Named(host, "Say").Length == 0 && Named(host, "Talk").Length == 0, "fabricated informational success");
    }
});
Check("idle complete and negative-time branches never require VIP facts", () =>
{
    foreach (int state in new[] { -1, 0, 2, 3 })
    {
        var host = new Fixture { UnknownTask = 1300 }; host.Tasks[1100] = state; Good(Run(host).Result);
        Require(Names(host) == (state == 2 ? "GetTask,Talk" : "GetTask,Say"), "informational order");
        var last = host.Calls.Last();
        Require(Text(last.Arguments[state == 2 ? 2 : 0]) == (state == 2 ? "任务完成，请回<color=yellow>捕头<color>处领取奖赏！" : "未能在有效时间内完成抓捕任务，任务失败！"), "informational text");
        if (state != 2) Require(last.Arguments.Count == 2 && last.Arguments[1].RequireInteger() == 0, "Say0 arity");
    }
    var expired = new Fixture { Times = [11701], UnknownTask = 1300 }; Good(Run(expired).Result);
    Require(Names(expired) == "GetTask,GetTask,GetTask,GetTask,GetTask,GetTime,Talk", "negative-time prefix");
});
Check("zero source time, separate VIP clock boundary and backward clock are not clamped", () =>
{
    var zero = new Fixture { Times = [11700, 11700] }; Good(Run(zero).Result);
    Require(Text(Named(zero, "Say").Single().Arguments[0]).Contains("<color=yellow>0<color>时<color=yellow>0<color>分<color=yellow>0<color>秒", StringComparison.Ordinal), "zero boundary");
    var crossing = new Fixture { Times = [10000, 10001] }; crossing.Tasks[1301] = 10001; Good(Run(crossing).Result);
    Require(Named(crossing, "Say").Single().Arguments[1].RequireInteger() == 1 && Named(crossing, "GetTime").Length == 2, "clock reads collapsed");
    var backwards = new Fixture { Times = [9000, 9000] }; Good(Run(backwards).Result);
    Require(Text(Named(backwards, "Say").Single().Arguments[0]).Contains("<color=yellow>45<color>分", StringComparison.Ordinal), "backward clock clamped");
});
Check("fixed travel source adds3 then Fight1; zero return does not change source suffix", () =>
{
    foreach (WantedValue[] reply in new WantedValue[][] { [], [WantedValue.Nil], [WantedValue.Num(0)], [WantedValue.Num(1)] })
    {
        var host = new Fixture { WorldReply = reply }; Good(Travel(host).Result);
        Require(Names(host) == "NewWorld,SetFightState" && host.Moved && host.FightApplied, "source effect order");
        Require(host.Calls[0].Arguments.All(v => v.Kind == 2), "typed inputs must be binary64");
        Require(host.Calls[0].Arguments.Select(v => v.RequireInteger()).SequenceEqual(new long[] { 204, 1456, 3471 }), "source offset");
        Require(host.Calls[1].Arguments.Single().RequireInteger() == 1, "fight value");
    }
    var late = new Fixture { UnknownTask = 1100 }; Good(Travel(late).Result);
    Require(Names(late) == "NewWorld,SetFightState", "invented callback eligibility reads");
});
Check("travel host failures preserve exact reached prefix and VM can be reused", () =>
{
    foreach (int fail in new[] { 1, 2 })
    {
        var host = new Fixture { FailAt = fail }; var result = Travel(host); Bad(result.Result, "host_failed_1");
        Require(Names(host) == (fail == 1 ? "NewWorld" : "NewWorld,SetFightState"), "travel stop point");
        Require(host.Moved == (fail == 2) && !host.FightApplied, "travel prefix rollback or synthetic tail");
    }
    var reusable = new Fixture { FailAt = 1 }; using var vm = new WantedLuaVm(reusable.Call); Good(vm.Load(module));
    Bad(vm.InvokeWarrantTravel(71, 204, 1453, 3468), "host_failed_1"); reusable.FailAt = 0;
    Good(vm.Invoke(71, WantedWarrantSource.CloseEntry)); Good(vm.InvokeWarrantTravel(71, 204, 1453, 3468));
    Require(vm.LastHostError is null, "managed error not reset");
});
Check("every active OnUse host failure retains exactly the reached prefix", () =>
{
    var baseline = new Fixture(); Good(Run(baseline).Result);
    for (int fail = 1; fail <= baseline.Calls.Count; fail++)
    {
        var host = new Fixture { FailAt = fail }; Bad(Run(host).Result, "host_failed_1");
        Require(host.Calls.Select(Signature).SequenceEqual(baseline.Calls.Take(fail).Select(Signature)), "call prefix " + fail);
        Require(!host.Moved && !host.FightApplied, "OnUse mutation");
    }
});
Check("strict item-local Say shape rejects sparse extra keys aliases and unsupported arguments", () =>
{
    string close = "'结束对话/nothing'", travel = "'传送到杀手位置/#go_to_kill_pos(204, 1453, 3468)'";
    foreach (string expression in new[] {
        "Say('x',1,{"+close+",extra='x'})", "Say('x',1,{[2]="+close+"})", "Say('x',2,{"+travel+"})",
        "Say('x',2,{"+travel+","+close+",'x'})", "Say('x',1,{false})", "Say('x',1,{1})", "Say('x',1,{function()end})",
        "Say('x',1,{})", "Say('x',0,{})", "Say('x',0,nil)", "Say('x',1,{"+close+"},nil)",
        "Say('x','1',{"+close+"})", "Say(0,1,{"+close+"})", "Say('x',1,{false})", "Say('x',1,1)",
        "Say('x',1,{'结束对话/Task_Exit'})", "Say('x',2,{'传送到杀手位置/#other(204, 1453, 3468)',"+close+"})",
        "Say('x',2,{'传送到杀手位置/#go_to_kill_pos(204, 1453, 3468);SetTask(1,1)',"+close+"})",
        "Say('x',2,{'传送到杀手位置/#go_to_kill_pos(204, 1453.5, 3468)',"+close+"})" })
    {
        var host = new Fixture(); Bad(Run(host, source: WithLocalProbe(expression)).Result, "wanted_warrant_");
        Require(host.Calls.Count == 0, "bad menu crossed scalar callback: " + expression);
    }
    foreach (string expression in new[] { "Say('x',0)", "Say('x',1,{"+close+"})", "Say('x',2,{"+travel+","+close+"})" })
    {
        var host = new Fixture(); Good(Run(host, source: WithLocalProbe(expression)).Result); Require(Names(host) == "Say", "valid Say flattened");
    }
});
Check("fixed entry rejects free names and aliases; ordinary scalar Say remains unchanged", () =>
{
    var host = new Fixture(); using var vm = new WantedLuaVm(host.Call); Good(vm.Load(module));
    foreach (string entry in new[] { "OnUse", "nothing", "go_to_kill_pos", "go_to_kill_pos(204,1453,3468)", "WantedWarrantOnUse " }) Bad(vm.Invoke(71, entry));
    Throws<ArgumentException>(() => vm.Invoke(71, WantedWarrantSource.Entry + "\0OnUse"));
    Throws<ArgumentOutOfRangeException>(() => vm.InvokeWarrantTravel(0, 204, 1453, 3468));
    Require(host.Calls.Count == 0, "invalid dispatch reached host");
    Good(vm.Invoke(71, WantedWarrantSource.CloseEntry)); Require(host.Calls.Count == 0, "close has effects");
    var ordinary = new Fixture(); using var other = new WantedLuaVm(ordinary.Call);
    Good(other.Load(Encoding.ASCII.GetBytes("function WantedOfficerMain() Say('title',2,'a/Task_Confirm','b/Task_Exit') end")));
    Good(other.Invoke(71, "WantedOfficerMain")); Require(ordinary.Calls.Single().Arguments.Count == 4, "scalar Say changed");
});
Check("typed int32 endpoints cross ABI without casts or hidden rounding", () =>
{
    var host = new Fixture(); Good(Travel(host, int.MinValue, int.MinValue, int.MaxValue).Result);
    Require(host.Calls[0].Arguments.Select(v => v.RequireInteger()).SequenceEqual(new long[] { int.MinValue, (long)int.MinValue + 3, (long)int.MaxValue + 3 }), "typed endpoint offset");
    // Fixture permits these to observe arithmetic only. Production host must reject
    // unsupported worlds or out-of-int32 destinations before world effects.
});
Check("unknown dependencies and reentrant specialized invoke remain protected", () =>
{
    foreach (string name in new[] { "io", "os", "load", "dostring", "dofile", "require", "debug", "CleanInteractive", "LeaveTeam", "pairs", "next" })
    {
        var host = new Fixture(); Bad(Run(host, source: WithLocalProbe("local x=" + name)).Result, "wanted_unknown_global: " + name); Require(host.Calls.Count == 0, "unknown API host calls");
    }
    WantedLuaVm? captured = null; using var vm = new WantedLuaVm(_ => { captured!.InvokeWarrantTravel(71, 204, 1453, 3468); return []; }); captured = vm;
    Good(vm.Load(module)); Bad(vm.InvokeWarrantTravel(71, 204, 1453, 3468), "host_failed_1");
    Require(vm.LastHostError?.Contains("wanted_lua_reentry", StringComparison.Ordinal) == true, "specialized reentry unguarded");
});

Directory.CreateDirectory(Path.GetDirectoryName(reportFile)!);
File.WriteAllText(reportFile, JsonSerializer.Serialize(new
{
    passed = failures.Count == 0, runtime = LuaVm.Version, sourceCommit = WantedWarrantSource.Commit,
    moduleSha256 = Convert.ToHexString(SHA256.HashData(module)).ToLowerInvariant(), moduleBytes = module.Length,
    assertions, tests = checks.Count, checks,
    scope = "Pinned source semantics and production protected official Lua ABI only. Evolving fixture effects do not establish production authority, persistence, world admission or original GS equivalence."
}, new JsonSerializerOptions { WriteIndented = true }) + "\n");
Console.WriteLine($"{checks.Count - failures.Count}/{checks.Count} tests; {assertions} assertions; report {reportFile}");
return failures.Count == 0 ? 0 : 1;

static byte[] Lines(byte[] raw, int first, int last)
{
    int line = 1, start = first == 1 ? 0 : -1;
    for (int i = 0; i < raw.Length; i++)
    {
        if (raw[i] != 10) continue;
        if (line == last) return raw.AsSpan(start, i + 1 - start).ToArray();
        if (++line == first) start = i + 1;
    }
    if (line == last && start >= 0) return raw.AsSpan(start).ToArray();
    throw new InvalidDataException("fixture_span");
}
sealed class Fixture
{
    internal readonly Dictionary<int, double> Tasks = new() { [1100] = 1, [1103] = 1, [1104] = 1, [1101] = 1001, [1112] = 9900, [1300] = 0, [1301] = 20000 };
    internal readonly List<WantedHostCall> Calls = [];
    internal int[] Times = [10000, 10000]; private int _time;
    internal int UnknownTask = -1, FailAt;
    internal bool Moved, FightApplied;
    internal WantedValue[] WorldReply = [];
    internal WantedValue[] Call(WantedHostCall call)
    {
        if (call.Player != 71) throw new InvalidOperationException("fixture_owner");
        Calls.Add(call); if (Calls.Count == FailAt) throw new InvalidOperationException("fixture_stop:" + FailAt);
        switch (call.Name)
        {
            case "GetTask":
                int id = (int)call.Arguments.Single().RequireInteger();
                if (id == UnknownTask) throw new InvalidOperationException("fixture_unknown_task:" + id);
                return [WantedValue.Num(Tasks[id])];
            case "GetTime": return [WantedValue.Num(Times[_time++])];
            case "Say": case "Talk": return [];
            case "NewWorld": Moved = true; return WorldReply;
            case "SetFightState": if (!Moved) throw new InvalidOperationException("fixture_order"); FightApplied = true; return [];
            default: throw new InvalidOperationException("fixture_unsupported_api:" + call.Name);
        }
    }
}
