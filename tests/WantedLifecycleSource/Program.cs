using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;

string Argument(string name)
{
    int i = Array.IndexOf(args, name);
    return i >= 0 && i + 1 < args.Length ? args[i + 1] : throw new ArgumentException(name + " required");
}
string sourceRoot = Path.GetFullPath(Argument("--source-root"));
string reportFile = Path.GetFullPath(Argument("--report"));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Encoding gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
byte[] module = WantedLifecycleSource.BuildBytes(sourceRoot);
var catalog = WantedLifecycleSource.LoadCatalog(sourceRoot);
List<object> checks = []; List<string> failures = []; int assertions = 0;
void Require(bool condition, string detail) { assertions++; if (!condition) throw new InvalidOperationException(detail); }
void Check(string name, Action test)
{
    try { test(); checks.Add(new { name, passed = true }); Console.WriteLine("PASS " + name); }
    catch (Exception ex) { failures.Add(name + ": " + ex.Message); checks.Add(new { name, passed = false, error = ex.ToString() }); Console.WriteLine("FAIL " + name + ": " + ex.Message); }
}
void Good(LuaResult result) => Require(result.Success, result.Error);
void Bad(LuaResult result, string? fragment = null) => Require(!result.Success && (fragment is null || result.Error.Contains(fragment, StringComparison.Ordinal)), "expected error " + fragment + ": " + result.Error);
(LuaResult Result, string? HostError) Run(Fixture host, string entry = "Task_Confirm", string? probe = null)
{
    using var vm = new WantedLuaVm(host.Call);
    Good(vm.Load(probe is null ? module : module.Concat(Encoding.ASCII.GetBytes("\nfunction Task_Confirm() " + probe + " end\n")).ToArray()));
    var result = vm.Invoke(71, entry); return (result, vm.LastHostError);
}
WantedHostCall[] Named(Fixture host, string name) => host.Calls.Where(call => call.Name == name).ToArray();
string Text(WantedValue value) => gbk.GetString(value.RequireBytes());
string Names(Fixture host) => string.Join(',', host.Calls.Select(call => call.Name));
string Signature(WantedHostCall call) => call.Name + "(" + string.Join(',', call.Arguments.Select(value => value.Kind switch
{
    0 => "nil", 1 => "i:" + value.Integer, 2 => "n:" + value.Number.ToString("R", CultureInfo.InvariantCulture),
    3 => "b:" + value.Integer, 4 => "s:" + Convert.ToHexString(value.RequireBytes()), _ => "invalid"
})) + ")";

Check("source identities, exact spans, all finite table rows and composition", () =>
{
    using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(sourceRoot, "manifest.json")));
    Require(manifest.RootElement.GetProperty("sourceCommit").GetString() == WantedLifecycleSource.Commit, "commit");
    foreach (var f in manifest.RootElement.GetProperty("sourceFiles").EnumerateArray())
    {
        byte[] raw = File.ReadAllBytes(Path.Combine(sourceRoot, f.GetProperty("path").GetString()!));
        Require(raw.Length == f.GetProperty("bytes").GetInt32(), "byte count");
        Require(Convert.ToHexString(SHA256.HashData(raw)).Equals(f.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "sha256");
        foreach (var span in f.GetProperty("emittedSpans").EnumerateArray())
        {
            byte[] selected = SourceLines(raw, span.GetProperty("firstLine").GetInt32(), span.GetProperty("lastLine").GetInt32());
            Require(Convert.ToHexString(SHA256.HashData(selected)).Equals(span.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "span hash");
            Require(module.AsSpan().IndexOf(selected) >= 0, "exact source span absent");
        }
    }
    Require(catalog.Surnames.Count == 100 && catalog.Firstnames.Count == 100 && catalog.Templates.Count == 36 && catalog.Positions.Count == 329 && catalog.Triggers.Count == 44, "row domain");
    Require(catalog.Firstnames.Select(n => n.Text).Distinct().Count() == 98, "duplicate text lost");
    Require(catalog.Positions.Select(p => p.SourceLine).SequenceEqual(Enumerable.Range(3, 329)), "physical row order");
    Require(catalog.SwitchId == 26 && catalog.SwitchEnabled && catalog.TimerTriggerId == 400 && catalog.TimerSeconds == 1800, "verified config");
    string assembled = gbk.GetString(module);
    Require(!assembled.Contains("Include(", StringComparison.Ordinal) && !assembled.Contains("Import(", StringComparison.Ordinal), "unbounded load");
    Require(assembled.Contains("Task_Exit=Taks_Exit", StringComparison.Ordinal), "explicit alias absent");
    Require(assembled.Contains("GetWantedVerificationBinding()", StringComparison.Ordinal), "turn-in source absent");
});

Check("all eleven source mutations fail admission before assembly", () =>
{
    string temp = Path.Combine(Path.GetTempPath(), "wanted-lifecycle-source-" + Guid.NewGuid().ToString("N"));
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
            string file = Path.Combine(temp, input.GetProperty("path").GetString()!); byte[] original = File.ReadAllBytes(file);
            File.WriteAllBytes(file, original.Concat(new byte[] { 32 }).ToArray());
            bool rejected = false;
            try { WantedLifecycleSource.BuildBytes(temp); } catch (InvalidDataException e) { rejected = e.Message.StartsWith("wanted_lifecycle_source_identity:", StringComparison.Ordinal); }
            Require(rejected, "changed original admitted"); File.WriteAllBytes(file, original);
        }
    }
    finally { Directory.Delete(temp, true); }
});

Check("acceptance exact host order, four draws, saved actual level, warrant and integer coordinate text", () =>
{
    var host = new Fixture(); Good(Run(host).Result);
    const string expected = "GetWorldPos,GetTime,GetTask,GetTask,date,random,random,SetTask,SetTask,GetLevel,random,SetTask,random,SetTask,date,date,date,SetTask,SetTask,GetLevel,SetTask,Say,CreateTrigger,GetTrigger,ContinueTimer,GetTime,SetTask,CreateTrigger,SetTask,TaskTip,GetItemCount,AddItem";
    Require(Names(host) == expected, Names(host));
    Require(Named(host, "random").Select(call => string.Join(',', call.Arguments.Select(v => v.RequireInteger()))).SequenceEqual(new[] { "3,102", "3,102", "1,4", "1,329" }), "random bounds/order");
    Require(host.Tasks[1103] == 1 && host.Tasks[1104] == 1 && host.Tasks[1102] == 1036 && host.Tasks[1101] == 1001, "first selections");
    Require(host.Tasks[1100] == 1 && host.Tasks[1109] == 261006 && host.Tasks[1110] == 86 && host.Tasks[1112] == 10000 && host.Tasks[1111] == 1600, "saved state");
    string expectedText = "<color=green>捕头<color>：根据早前获得密报，杀手<color=yellow>赵俊<color>近日将出现在<color=yellow>少林(181,216)<color>附近，望阁下迅速前往将其截杀，以免祸害无辜！";
    Require(Named(host, "Say").Single().Arguments[0].RequireBytes().SequenceEqual(gbk.GetBytes(expectedText)), "coordinate/display bytes");
    Require(Named(host, "AddItem").Single().Arguments.Select(v => v.RequireInteger()).SequenceEqual(new long[] { 2, 0, 338, 1, 1 }), "warrant args");
    Require(Named(host, "CreateNpc").Length == 0 && host.Tasks[1105] == 0 && host.Tasks[1107] == 0, "invented spawn/state");
    Require(host.Calls.All(call => WantedLifecycleSource.RequiredHostApis.Contains(call.Name)), "unlisted API");
});

Check("all329 position selections preserve ordered domain, mapped triggers and text", () =>
{
    for (int i = 0; i < catalog.Positions.Count; i++)
    {
        var host = new Fixture { Draws = [102, 102, 4, i + 1] }; Good(Run(host).Result);
        var p = catalog.Positions[i]; Require(host.Tasks[1101] == p.Id, "position draw order " + i);
        Require(host.Tasks[1103] == 100 && host.Tasks[1104] == 100 && host.Tasks[1102] == 1039, "last name/template endpoints");
        Require(host.Tasks[1111] == catalog.Triggers.Single(t => t.MapId == p.MapId).TriggerId, "map trigger");
        Require(Text(Named(host, "Say").Single().Arguments[0]).Contains(p.MapName + "(" + p.MapX + "," + p.MapY + ")", StringComparison.Ordinal), "position display " + i);
        Require(Named(host, "random").Length == 4, "extra random draw");
    }
});

Check("officer gates: map, switch, level, exact time window and compensation ordering", () =>
{
    var map = new Fixture { Map = 5100 }; Good(Run(map, WantedLifecycleSource.Entry).Result); Require(Names(map) == "GetWorldPos", "map gate");
    foreach (int state in new[] { 0, 2 })
    {
        var closed = new Fixture { Switch = 0 }; closed.Tasks[1100] = state;
        Good(Run(closed, WantedLifecycleSource.Entry).Result); Require(Names(closed) == "GetWorldPos,IsSubSystemOpen,Talk", "switch gate");
        Require(Named(closed, "IsSubSystemOpen").Single().Arguments.Single().RequireInteger() == 26, "switch id");
    }
    foreach (var time in new[] { (0, 0, false), (1, 0, false), (1, 1, true), (23, 59, true) })
    {
        var host = new Fixture { Hour = time.Item1, Minute = time.Item2 }; host.Tasks[1115] = 0;
        Good(Run(host, WantedLifecycleSource.Entry).Result);
        Require(host.Tasks[1115] == 1609, "compensation binary64 final truncation");
        Require(Named(host, "Say").Single().Arguments.Skip(2).Any(v => Text(v).EndsWith("/Task_Confirm", StringComparison.Ordinal)) == time.Item3, "time gate");
        Require(host.Calls.FindIndex(c => c.Name == "SetTask") < host.Calls.FindIndex(c => c.Name == "date" && Text(c.Arguments[0]) == "%w"), "compensation delayed");
    }
    var low = new Fixture { Level = 69 }; Good(Run(low, WantedLifecycleSource.Entry).Result);
    Require(Named(low, "Say").Single().Arguments.Count == 2, "level gate");
    var existing = new Fixture { Hour = 0 }; existing.Tasks[1100] = 1; existing.Tasks[1103] = 1; existing.Tasks[1104] = 1; existing.Tasks[1101] = 1001;
    Good(Run(existing, WantedLifecycleSource.Entry).Result);
    Require(Named(existing, "Say").Single().Arguments.Skip(2).Any(v => Text(v).EndsWith("/Task_Cancel", StringComparison.Ordinal)), "existing outside window");
    Require(Text(Named(existing, "Say").Single().Arguments[0]).Contains("少林(181, 216)", StringComparison.Ordinal), "existing coordinate text");
});

Check("Task_Confirm retains direct source gates, daily reset and exact cooldown text", () =>
{
    var host = new Fixture { Map = 5100, Switch = 0, Hour = 0 }; host.Tasks[1100] = 3;
    Good(Run(host).Result); Require(host.Tasks[1100] == 1 && Named(host, "IsSubSystemOpen").Length == 0, "invented callback gates");
    foreach (int delta in new[] { 0, 1, 2, -3600 })
    {
        var cool = new Fixture(); cool.Tasks[1112] = cool.Now - delta; Good(Run(cool).Result);
        Require((Named(cool, "random").Length == 4) == (delta >= 1), "one-second gate");
        if (delta == 0) Require(Text(Named(cool, "Talk").Single().Arguments[2]).Contains("<color=yellow>0<color>时<color=yellow>0<color>分<color=yellow>1<color>秒", StringComparison.Ordinal), "cooldown integer spelling");
        if (delta == -3600) Require(Text(Named(cool, "Talk").Single().Arguments[2]).Contains("<color=yellow>1<color>时<color=yellow>0<color>分<color=yellow>1<color>秒", StringComparison.Ordinal), "backward clock");
    }
    var daily = new Fixture(); daily.Tasks[1108] = Fixture.DateBase + 20; Good(Run(daily).Result); Require(Named(daily, "random").Length == 0, "daily20 accepted");
    var rollover = new Fixture(); rollover.Tasks[1108] = 261005 * 256 + 20; rollover.Tasks[1112] = rollover.Now;
    Good(Run(rollover).Result); Require(rollover.Tasks[1108] == Fixture.DateBase && Named(rollover, "random").Length == 0, "rollover before cooldown rejection");
    var nil = new Fixture { NilTask = 1112 }; Bad(Run(nil).Result); Require(Names(nil) == "GetWorldPos,GetTime,GetTask", "nil silently substituted");
});

Check("late observations and ordinary AddItem failure returns preserve source suffix", () =>
{
    var host = new Fixture();
    host.After = call => { if (call.Name == "ContinueTimer") host.Now = 10017; if (call.Name == "SetTask" && call.Arguments[0].RequireInteger() == 1100) host.Level = 87; };
    Good(Run(host).Result); Require(host.Tasks[1112] == 10017 && host.Tasks[1110] == 87, "eager observations");
    foreach (int ret in new[] { 0, 1, 2 }) { var add = new Fixture { AddReturn = ret }; Good(Run(add).Result); Require(add.Tasks[1100] == 1 && add.Tasks[1111] == 1600, "normal item return changes branch"); }
    var owned = new Fixture { Warrants = 1 }; Good(Run(owned).Result); Require(Named(owned, "AddItem").Length == 0, "duplicate warrant");
});

Check("cancellation/timeout exact order, all reputation boundaries and warrant differences", () =>
{
    var prompt = new Fixture(); Good(Run(prompt, "Task_Cancel").Result); Require(Names(prompt) == "Say", "cancel prompt effects");
    foreach (double reputation in new[] { -2.0, 0, 1, 2, 7 })
    foreach (string entry in new[] { "Task_CancelConfirm", "TimeOut" })
    {
        var host = new Fixture { Reputation = reputation, Warrants = 1 }; host.Tasks[1100] = 1; host.Tasks[1107] = 1; host.Tasks[1105] = 998;
        Good(Run(host, entry).Result);
        string punishment = "GetReputation," + (reputation >= 0 ? "ModifyReputation," : "") + "Msg2Player,TaskTip,";
        string expected = entry == "TimeOut" ? "GetTrigger,RemoveTrigger,GetTrigger,RemoveTrigger,TaskTip," + punishment + "SetTask,SetTask,DelItem"
            : "SetTask,SetTask,Say," + punishment + "GetItemCount,DelItem,GetTrigger,RemoveTrigger,GetTrigger,RemoveTrigger";
        Require(Names(host) == expected, Names(host));
        Require(host.Reputation == (reputation >= 0 ? Math.Max(reputation - 2, 0) : reputation), "reputation policy");
        Require(host.Tasks[1100] == 0 && host.Tasks[1107] == 0 && host.Tasks[1105] == 998 && host.Tasks[1108] == Fixture.DateBase + 7, "invented metadata/daily clear");
    }
    var noCancel = new Fixture(); Good(Run(noCancel, "Task_CancelConfirm").Result); Require(Named(noCancel, "DelItem").Length == 0, "cancel absent warrant");
    var noTimeout = new Fixture(); Good(Run(noTimeout, "TimeOut").Result); Require(Named(noTimeout, "DelItem").Length == 1 && Named(noTimeout, "GetItemCount").Length == 0, "timeout conditional deletion");
});

Check("source explanatory callbacks, explicit close alias and incomplete Task_Finish", () =>
{
    foreach (string entry in new[] { "Task_Show", "Task_Backdrop" }) { var host = new Fixture(); Good(Run(host, entry).Result); Require(Names(host) == "Talk" && Named(host, "Talk").Single().Arguments.Count == 5, "explanation " + entry); }
    foreach (string entry in new[] { "Taks_Exit", "Task_Exit" }) { var host = new Fixture(); var before = host.Tasks.ToArray(); Good(Run(host, entry).Result); Require(host.Calls.Count == 0 && before.SequenceEqual(host.Tasks), "close alias effects"); }
    var incomplete = new Fixture(); incomplete.Tasks[1100] = 1; Good(Run(incomplete, "Task_Finish").Result); Require(Names(incomplete) == "GetTask,Say" && incomplete.Tasks[1100] == 1, "incomplete finish");
});

Check("real CreateKiller stops exactly at unsupported CreateNpc without synthetic suffix", () =>
{
    var host = new Fixture(); host.Tasks[1103] = 1; host.Tasks[1104] = 1; host.Tasks[1102] = 1036; host.Tasks[1101] = 1001;
    var result = Run(host, "CreateKiller"); Bad(result.Result, "host_failed_1");
    Require(result.HostError?.Contains("fixture_world_spawn_unsupported", StringComparison.Ordinal) == true, "unsupported provenance");
    Require(Names(host) == "GetTask,GetTask,GetTask,GetTask,CreateNpc" && host.Tasks[1105] == 0, "synthetic spawn suffix");
    var call = Named(host, "CreateNpc").Single(); Require(Text(call.Arguments[0]) == "杀手70" && Text(call.Arguments[1]) == "杀手赵俊", "spawn source text");
    Require(call.Arguments.Skip(2).Select(v => v.RequireInteger()).SequenceEqual(new long[] { 204, 1453, 3468, -1, 1, 1, 450 }), "raw spawn vector");
});

Check("every acceptance host error retains exactly the reached prefix", () =>
{
    var baseline = new Fixture(); Good(Run(baseline).Result);
    for (int stop = 1; stop <= baseline.Calls.Count; stop++)
    {
        var host = new Fixture { FailAt = stop }; Bad(Run(host).Result, "host_failed_1");
        Require(host.Calls.Select(Signature).SequenceEqual(baseline.Calls.Take(stop).Select(Signature)), "wrong prefix " + stop);
        var expected = new Fixture();
        foreach (var call in baseline.Calls.Take(stop - 1).Where(call => call.Name == "SetTask")) expected.Tasks[(int)call.Arguments[0].RequireInteger()] = Fixture.Number(call.Arguments[1]);
        Require(host.Tasks.SequenceEqual(expected.Tasks), "wrong task effects " + stop);
    }
});

Check("finite pure adapter rejects fractions and no OS/IO/dynamic loader is present", () =>
{
    var fraction = new Fixture(); Bad(Run(fraction, probe: "__WantedDisplayInteger(1.5)").Result, "wanted_display_integer"); Require(fraction.Calls.Count == 0, "display invokes host");
    foreach (string forbidden in new[] { "io", "os", "load", "dofile", "dostring", "require", "debug" })
    {
        var host = new Fixture(); Bad(Run(host, probe: "local x=" + forbidden).Result, "wanted_unknown_global: " + forbidden); Require(host.Calls.Count == 0, "unexpected host call");
    }
});

Directory.CreateDirectory(Path.GetDirectoryName(reportFile)!);
File.WriteAllText(reportFile, JsonSerializer.Serialize(new
{
    passed = failures.Count == 0, runtime = LuaVm.Version, sourceCommit = WantedLifecycleSource.Commit,
    moduleSha256 = Convert.ToHexString(SHA256.HashData(module)).ToLowerInvariant(), moduleBytes = module.Length,
    assertions, tests = checks.Count, checks,
    scope = "Pinned ordinary lifecycle source executed through production protected modern Lua. Fixture effects prove source order; they do not prove real scheduler/worldspawn/inventory persistence."
}, new JsonSerializerOptions { WriteIndented = true }) + "\n");
Console.WriteLine($"{checks.Count - failures.Count}/{checks.Count} tests; {assertions} assertions; report {reportFile}");
Environment.ExitCode = failures.Count == 0 ? 0 : 1;

static byte[] SourceLines(byte[] raw, int first, int last)
{
    int line = 1, start = first == 1 ? 0 : -1;
    for (int i = 0; i < raw.Length; i++)
    {
        if (raw[i] != 10) continue;
        if (line == last) return raw.AsSpan(start, i + 1 - start).ToArray();
        if (++line == first) start = i + 1;
    }
    throw new InvalidDataException("fixture_span");
}

sealed class Fixture
{
    internal const int DateBase = 261006 * 256;
    internal readonly Dictionary<int, double> Tasks = Enumerable.Range(1100, 16).ToDictionary(i => i, _ => 0.0);
    internal readonly List<WantedHostCall> Calls = [];
    internal int Map = 300, Switch = 1, Hour = 12, Minute, Level = 86, Now = 10000, Warrants, AddReturn, FailAt, NilTask = -1;
    internal double Reputation = 10;
    internal int[] Draws = [3, 3, 1, 1]; private int _draw;
    internal Action<WantedHostCall>? After;
    internal Fixture() { Tasks[1108] = DateBase + 7; Tasks[1110] = 86; Tasks[1115] = 12; }
    internal static double Number(WantedValue value) => value.Kind switch { 1 => value.Integer, 2 => value.Number, _ => throw new InvalidDataException("fixture_number") };
    internal WantedValue[] Call(WantedHostCall call)
    {
        if (call.Player != 71) throw new InvalidDataException("fixture_owner");
        Calls.Add(call); if (Calls.Count == FailAt) throw new InvalidOperationException("fixture_stop_" + FailAt);
        var args = call.Arguments; WantedValue[] result;
        switch (call.Name)
        {
            case "GetTask": int id = (int)args[0].RequireInteger(); result = [id == NilTask ? WantedValue.Nil : WantedValue.Num(Tasks[id])]; break;
            case "SetTask": Tasks[(int)args[0].RequireInteger()] = checked((int)Math.Truncate(Number(args[1]))); result = []; break;
            case "GetWorldPos": result = [WantedValue.Num(Map), WantedValue.Num(10), WantedValue.Num(20)]; break;
            case "IsSubSystemOpen": result = [WantedValue.Num(Switch)]; break;
            case "GetLevel": result = [WantedValue.Num(Level)]; break;
            case "GetTime": result = [WantedValue.Num(Now)]; break;
            case "GetItemCount": result = [WantedValue.Num(Warrants)]; break;
            case "AddItem": Warrants++; result = [WantedValue.Num(AddReturn)]; break;
            case "DelItem": if (Warrants > 0) Warrants--; result = [WantedValue.Num(0)]; break;
            case "GetReputation": result = [WantedValue.Num(Reputation)]; break;
            case "ModifyReputation": Reputation += Number(args[0]); result = []; break;
            case "random":
                int draw = Draws[_draw++]; if (draw < Number(args[0]) || draw > Number(args[1])) throw new InvalidDataException("fixture_draw_bound");
                result = [WantedValue.Num(draw)]; break;
            case "GetTrigger": result = [WantedValue.Num(args[0].RequireInteger() + 1000)]; break;
            case "CreateTrigger": case "ContinueTimer": case "RemoveTrigger": case "Say": case "Talk": case "TaskTip": case "Msg2Player": result = []; break;
            case "CreateNpc": throw new InvalidOperationException("fixture_world_spawn_unsupported");
            case "date":
                string value = Encoding.ASCII.GetString(args[0].RequireBytes()) switch
                {
                    "%y%m%d" => "261006", "%y" => "26", "%m" => "10", "%d" => "06", "%w" => "2",
                    "%H" => Hour.ToString("D2", CultureInfo.InvariantCulture), "%M" => Minute.ToString("D2", CultureInfo.InvariantCulture), _ => throw new InvalidDataException("fixture_date")
                };
                result = [WantedValue.String(Encoding.ASCII.GetBytes(value))]; break;
            default: throw new InvalidOperationException("fixture_unexpected_api:" + call.Name);
        }
        After?.Invoke(call); return result;
    }
}
