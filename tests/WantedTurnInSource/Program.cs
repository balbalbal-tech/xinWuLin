using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;

string Argument(string name)
{
    int index = Array.IndexOf(args, name);
    return index >= 0 && index + 1 < args.Length ? args[index + 1] : throw new ArgumentException(name + " required");
}
string sourceRoot = Path.GetFullPath(Argument("--source-root"));
string reportFile = Path.GetFullPath(Argument("--report"));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Encoding gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
byte[] module = WantedTurnInSource.BuildBytes(sourceRoot);
List<object> checks = [];
List<string> failures = [];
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
void Good(LuaResult result) => Require(result.Success, "unexpected Lua failure: " + result.Error);
void Bad(LuaResult result, string? fragment = null) => Require(!result.Success && (fragment is null || result.Error.Contains(fragment, StringComparison.Ordinal)), "expected Lua failure " + fragment + ": " + result.Error);
(LuaResult Result, string? HostError) Run(Fixture host, byte[]? bytes = null)
{
    using var vm = new WantedLuaVm(host.Call);
    Good(vm.Load(bytes ?? module));
    LuaResult result = vm.Invoke(71, WantedTurnInSource.Entry);
    return (result, vm.LastHostError);
}
byte[] WithProbe(string code) => module.Concat(Encoding.ASCII.GetBytes("\nfunction Task_Finish() " + code + " end\n")).ToArray();
string Signature(WantedHostCall call) => call.Name + "(" + string.Join(',', call.Arguments.Select(value => value.Kind switch
{
    0 => "nil", 1 => "i:" + value.Integer, 2 => "n:" + value.Number.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
    3 => "b:" + value.Integer, 4 => "s:" + Convert.ToHexString(value.RequireBytes()), _ => "invalid"
})) + ")";
WantedHostCall[] Named(Fixture host, string name) => host.Calls.Where(call => call.Name == name).ToArray();
WantedHostCall[] Writes(Fixture host, int id) => Named(host, "SetTask").Where(call => Fixture.TaskId(call.Arguments[0]) == id).ToArray();
double Number(WantedValue value) => Fixture.Number(value);

Check("source: all pinned bytes, exact GBK text, original spans and explicit NEW binding", () =>
{
    using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(sourceRoot, "manifest.json")));
    Require(manifest.RootElement.GetProperty("sourceCommit").GetString() == WantedTurnInSource.Commit, "manifest commit");
    foreach (var input in manifest.RootElement.GetProperty("sources").EnumerateArray())
    {
        byte[] raw = File.ReadAllBytes(Path.Combine(sourceRoot, input.GetProperty("path").GetString()!));
        Require(raw.Length == input.GetProperty("size").GetInt32(), "source size");
        Require(Convert.ToHexString(SHA256.HashData(raw)).Equals(input.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "source sha256");
        foreach (var span in input.GetProperty("spans").EnumerateArray())
        {
            int first = span.GetProperty("firstLine").GetInt32(), last = span.GetProperty("lastLine").GetInt32();
            byte[] selected = SourceLines(raw, first, last);
            Require(Convert.ToHexString(SHA256.HashData(selected)).Equals(span.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "span sha256");
            Require(module.AsSpan().IndexOf(selected) >= 0, "selected raw bytes absent from module");
        }
    }
    string text = gbk.GetString(module);
    Require(!text.Contains("Include(", StringComparison.Ordinal) && !text.Contains("Import(", StringComparison.Ordinal), "unbounded loader included");
    Require(text.Contains("local TASK_KILLER_DONUM_yanzheng = GetWantedVerificationBinding()", StringComparison.Ordinal), "binding adapter missing");
    Require(text.IndexOf("local TASK_KILLER_DONUM_yanzheng", StringComparison.Ordinal) > text.IndexOf("SetTask(TASK_KILLER_STATE_ID,0)", StringComparison.Ordinal), "binding read moved before state reset");
    Require(module.AsSpan().IndexOf(gbk.GetBytes("我代官府上下以及各地百姓感谢阁下出手帮忙，这是你应得的奖励！")) >= 0, "GBK success message changed");
    Require(!WantedTurnInSource.RequiredHostApis.Contains("GetLevel"), "live level is not source input");
});

Check("source: modified, truncated and over-budget originals fail closed", () =>
{
    string temp = Path.Combine(Path.GetTempPath(), "wanted-turnin-source-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(temp);
    try
    {
        foreach (string file in Directory.GetFiles(sourceRoot, "*", SearchOption.AllDirectories))
        {
            string target = Path.Combine(temp, Path.GetRelativePath(sourceRoot, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!); File.Copy(file, target);
        }
        string first = Path.Combine(temp, "script/task/killer/killer_head.lua");
        byte[] original = File.ReadAllBytes(first);
        foreach (byte[] broken in new[] { original[..^1], original.Concat(new byte[] { 32 }).ToArray(), new byte[131073] })
        {
            File.WriteAllBytes(first, broken);
            bool rejected = false;
            try { WantedTurnInSource.BuildBytes(temp); }
            catch (InvalidDataException error) { rejected = error.Message.StartsWith("wanted_turnin_source_", StringComparison.Ordinal); }
            Require(rejected, "modified source accepted");
        }
    }
    finally { Directory.Delete(temp, true); }
});

Check("source order: complete observed call sequence and raw success dialogue", () =>
{
    var host = new Fixture(); Good(Run(host).Result);
    string[] expected = ["GetTask", "Say", "GetTask", "GetTask", "GetTask", "GetFreeItemRoom", "GetMaxItemWeight", "GetCurItemWeight", "Earn", "ModifyReputation", "random", "AddItem", "SetTask", "GetName", "SetTask", "GetWantedVerificationBinding", "SetTask", "GetTask", "date", "SetTask", "GetTask", "GetTask", "SetTask", "GetItemCount", "DelItem"];
    Require(host.Calls.Select(call => call.Name).SequenceEqual(expected), "actual source order: " + string.Join(',', host.Calls.Select(call => call.Name)));
    Require(host.Tasks[1100] == 0 && host.Tasks[1200] == 0 && host.Tasks[1115] == 229, "task effects");
    Require(host.Tasks[1108] == Fixture.DateBase + 8, "same-day daily effect");
    Require(host.Money == 20000 && host.Reputation == 10 && host.Warrants == 0 && host.Items == 1, "fixture effects");
    Require(Named(host, "Say").Single().Arguments[0].RequireBytes().SequenceEqual(gbk.GetBytes("<color=green>捕头<color>：我代官府上下以及各地百姓感谢阁下出手帮忙，这是你应得的奖励！")), "Say bytes differ");
    Require(Named(host, "Earn").Single().Arguments.Count == 1 && Number(Named(host, "Earn").Single().Arguments[0]) == 20000, "Earn args");
    Require(Named(host, "ModifyReputation").Single().Arguments.Select(Number).SequenceEqual(new double[] { 10, 0 }), "reputation args");
    Require(Named(host, "DelItem").Single().Arguments.Select(Number).SequenceEqual(new double[] { 2, 0, 338, 1, 1 }), "warrant args");
    Require(host.Calls.All(call => WantedTurnInSource.RequiredHostApis.Contains(call.Name)), "unlisted host dependency");
});

Check("state gate: non-complete quest only reads state and rejects through Say", () =>
{
    foreach (int state in new[] { 0, 1, 3 })
    {
        var host = new Fixture(); host.Tasks[1100] = state; Good(Run(host).Result);
        Require(host.Calls.Select(call => call.Name).SequenceEqual(new[] { "GetTask", "Say" }), "state rejection ran suffix");
        Require(host.Money == 0 && host.Items == 0 && host.Tasks[1100] == state, "rejection mutated state");
    }
});

Check("reward: every draw endpoint, exact four/thirteen argument shape and explicit nils", () =>
{
    (int Draw, int G, int D, int P, int Count)[] rows = [(1,2,2,8,13),(4400,2,2,8,13),(4401,2,2,7,13),(8400,2,2,7,13),(8401,1,0,32,13),(9400,1,0,32,13),(9401,2,1,1009,4),(9500,2,1,1009,4),(9501,2,1,195,4),(10000,2,1,195,4)];
    foreach (var row in rows)
    {
        var host = new Fixture { Draw = row.Draw }; Good(Run(host).Result);
        var add = Named(host, "AddItem").Single();
        Require(add.Arguments.Count == row.Count, "AddItem arity " + row.Draw);
        Require(add.Arguments.Take(4).Select(Number).SequenceEqual(new double[] { row.G, row.D, row.P, 1 }), "reward GDP/count " + row.Draw);
        if (row.Count == 13) Require(Number(add.Arguments[4]) == 1 && add.Arguments.Skip(5).All(value => value.Kind == 0), "explicit trailing nils");
        Require(Named(host, "random").Single().Arguments.Select(Number).SequenceEqual(new double[] { 1, 10000 }), "draw bounds");
        Require(Writes(host, 0).Single().Arguments[0].Kind == 0, "Clause3 nil task must reach boundary intact");
    }
});

Check("reward: normal AddItem returns 0, 1 and 2 are retained without success interpretation", () =>
{
    foreach (int ret in new[] { 0, 1, 2 })
    {
        var host = new Fixture { AddReturn = ret }; Good(Run(host).Result);
        Require(host.Tasks[1100] == 0 && host.Tasks[1115] == 229 && Named(host, "GetName").Length == 1, "ordinary result stopped source");
        Require(Named(host, "Msg2Player").Length == 0, "invented reward message");
    }
});

Check("reward: room/weight return-zero short circuit still performs completion suffix", () =>
{
    foreach ((int room, int weight, bool rewarded) in new[] { (0, 100, false), (1, 99, false), (1, 100, true) })
    {
        var host = new Fixture { Room = room, MaxWeight = weight, CurrentWeight = 0 }; Good(Run(host).Result);
        Require((Named(host, "Earn").Length == 1) == rewarded, "wrong room/weight reward result");
        Require(Named(host, "GetMaxItemWeight").Length == (room == 0 ? 0 : 1) && Named(host, "GetCurItemWeight").Length == (room == 0 ? 0 : 1), "room short circuit");
        Require(host.Tasks[1100] == 0 && host.Tasks[1115] == 229 && host.Tasks[1108] == Fixture.DateBase + 8, "ignored return-zero must continue");
        if (!rewarded)
        {
            var talk = Named(host, "Talk").Single();
            Require(Number(talk.Arguments[0]) == 1 && talk.Arguments[1].RequireBytes().Length == 0 && talk.Arguments[2].RequireBytes().SequenceEqual(gbk.GetBytes("为确保大侠的财产安全，请确保有足够的空位！")), "raw failure Talk args");
            Require(Named(host, "random").Length == 0 && Named(host, "AddItem").Length == 0 && Writes(host, 0).Length == 0, "reward failure ran reward suffix");
        }
    }
});

Check("daily: same-day one write, rollover two writes and local snapshot across observer mutation", () =>
{
    var same = new Fixture(); Good(Run(same).Result); Require(Writes(same, 1108).Length == 1, "same-day write count");
    var rollover = new Fixture(); rollover.Tasks[1108] = 261005 * 256 + 19;
    rollover.After = call => { if (call.Name == "SetTask" && Fixture.TaskId(call.Arguments[0]) == 1108) rollover.Tasks[1108] = 17; };
    Good(Run(rollover).Result);
    Require(Writes(rollover, 1108).Select(call => Number(call.Arguments[1])).SequenceEqual(new double[] { Fixture.DateBase, Fixture.DateBase + 1 }), "rollover source local snapshot changed");
    var carry = new Fixture(); carry.Tasks[1108] = Fixture.DateBase + 255; Good(Run(carry).Result);
    Require(carry.Tasks[1108] == Fixture.DateBase + 256, "daily counter silently wrapped/clamped");
});

Check("daily getter: original reset side effect, date ordering, returned local remainder", () =>
{
    var same = new Fixture(); Good(Run(same, WithProbe("SetTask(1400, PlayerFunLib:GetTaskDaily(1108))")).Result);
    Require(same.Tasks[1400] == 7 && Writes(same, 1108).Length == 0, "same-day getter");
    var rollover = new Fixture(); rollover.Tasks[1108] = 261005 * 256 + 19;
    rollover.After = call => { if (call.Name == "SetTask" && Fixture.TaskId(call.Arguments[0]) == 1108) rollover.Tasks[1108] = 17; };
    Good(Run(rollover, WithProbe("SetTask(1400, PlayerFunLib:GetTaskDaily(1108))")).Result);
    Require(rollover.Calls.Select(call => call.Name).SequenceEqual(new[] { "GetTask", "date", "SetTask", "SetTask" }), "getter call order");
    Require(rollover.Tasks[1400] == 0, "getter re-read mutated stored value");
});

Check("points: strict greater-than-five coefficient and final binary64 sum truncation", () =>
{
    (int Level, int Old, int Result)[] cases = [(75,0,200),(76,0,210),(85,0,220),(86,0,229),(86,1,230),(86,25,254),(86,26,255),(86,27,257),(86,100,330),(86,230,460),(95,0,240),(96,0,250)];
    foreach (var c in cases)
    {
        var host = new Fixture(); host.Tasks[1110] = c.Level; host.Tasks[1115] = c.Old; Good(Run(host).Result);
        Require(host.Tasks[1115] == c.Result, "point result " + c);
        Require(Writes(host, 1115).Single().Arguments[1].Kind == 2, "points were not a double at SetTask");
    }
    var zero = new Fixture(); Good(Run(zero).Result);
    Require(BitConverter.DoubleToInt64Bits(Number(Writes(zero, 1115).Single().Arguments[1])) == BitConverter.DoubleToInt64Bits(100 * 2.3), "2.3 product bits changed");
});

Check("points: missing level100 row errors after daily and before point/warrant operations", () =>
{
    var host = new Fixture(); host.Tasks[1110] = 100; Bad(Run(host).Result);
    Require(host.Tasks[1100] == 0 && host.Tasks[1108] == Fixture.DateBase + 8 && host.Money == 20000 && host.Items == 1, "actual prefix lost");
    Require(Writes(host, 1115).Length == 0 && Named(host, "GetItemCount").Length == 0 && Named(host, "DelItem").Length == 0, "missing coefficient allowed suffix");
});

Check("late reads: task observer changes are consumed only at actual source positions", () =>
{
    var host = new Fixture();
    host.After = call =>
    {
        if (call.Name == "SetTask" && Fixture.TaskId(call.Arguments[0]) == 1108) { host.Tasks[1115] = 100; host.Tasks[1110] = 76; }
        if (call.Name == "SetTask" && Fixture.TaskId(call.Arguments[0]) == 1115) host.Warrants = 0;
    };
    Good(Run(host).Result);
    Require(host.Tasks[1115] == 310, "future point inputs eagerly read");
    Require(Named(host, "GetTask").Count(call => Fixture.TaskId(call.Arguments[0]) == 1110) == 4, "three reward reads plus late coefficient read required");
    Require(Named(host, "DelItem").Length == 0, "inventory count eagerly read before point observer");
});

Check("binding: explicit known nil repeats task0; Unknown stops at actual read after quest reset", () =>
{
    var knownNil = new Fixture { Binding = [WantedValue.Nil] }; Good(Run(knownNil).Result);
    Require(Writes(knownNil, 0).Length == 2 && Writes(knownNil, 0).All(call => call.Arguments[0].Kind == 0), "known nil did not preserve second reset");
    var unknown = new Fixture { UnknownBinding = true }; var result = Run(unknown); Bad(result.Result, "host_failed_1");
    Require(result.HostError?.Contains("wanted_verification_binding_unknown", StringComparison.Ordinal) == true, "unknown error provenance");
    Require(unknown.Tasks[1100] == 0 && unknown.Money == 20000 && unknown.Items == 1, "unknown misplaced ahead of original prefix");
    Require(unknown.Calls.Last().Name == "GetWantedVerificationBinding" && Named(unknown, "date").Length == 0, "unknown allowed suffix");
});

Check("binding: zero/multiple/integer/string/boolean replies cannot silently become known nil", () =>
{
    WantedValue[][] invalid = [[], [WantedValue.Int(1200)], [WantedValue.String(Encoding.ASCII.GetBytes("1200"))], [WantedValue.Bool(false)], [WantedValue.Nil, WantedValue.Nil]];
    foreach (var values in invalid)
    {
        var host = new Fixture { Binding = values }; Bad(Run(host).Result, "wanted_verification_binding_reply");
        Require(host.Calls.Last().Name == "GetWantedVerificationBinding" && Writes(host, 0).Length == 1, "invalid binding continued");
    }
});

Check("warrant: absent and nonpositive counts skip deletion; positive count deletes once", () =>
{
    foreach (int count in new[] { -1, 0, 1, 2 })
    {
        var host = new Fixture { Warrants = count }; Good(Run(host).Result);
        Require(Named(host, "GetItemCount").Single().Arguments.Select(Number).SequenceEqual(new double[] { 2, 0, 338 }), "warrant identity");
        Require(Named(host, "DelItem").Length == (count > 0 ? 1 : 0), "warrant branch");
        Require(host.Warrants == (count > 0 ? count - 1 : count), "warrant effect");
    }
});

Check("failures: every actual host call stops immediately and preserves only accepted prefix", () =>
{
    var baseline = new Fixture(); Good(Run(baseline).Result);
    for (int stop = 1; stop <= baseline.Calls.Count; stop++)
    {
        var host = new Fixture { FailAt = stop }; var result = Run(host); Bad(result.Result, "host_failed_1");
        Require(host.Calls.Select(Signature).SequenceEqual(baseline.Calls.Take(stop).Select(Signature)), "error prefix differs at " + stop);
        Require(host.Money == (baseline.Calls.Take(stop - 1).Any(call => call.Name == "Earn") ? 20000 : 0), "Earn prefix differs at " + stop);
        Require(host.Reputation == (baseline.Calls.Take(stop - 1).Any(call => call.Name == "ModifyReputation") ? 10 : 0), "reputation prefix differs at " + stop);
        Require(host.Items == (baseline.Calls.Take(stop - 1).Any(call => call.Name == "AddItem") ? 1 : 0), "item prefix differs at " + stop);
    }
});

Check("finite environment: string NumberParamTrans cannot execute dynamic source", () =>
{
    var host = new Fixture(); Bad(Run(host, WithProbe("lib:NumberParamTrans('1+1')")).Result, "wanted_unknown_global: dostring");
    Require(host.Calls.Count == 0, "unexpected host dependency");
});

Directory.CreateDirectory(Path.GetDirectoryName(reportFile)!);
File.WriteAllText(reportFile, JsonSerializer.Serialize(new
{
    passed = failures.Count == 0, runtime = LuaVm.Version, sourceCommit = WantedTurnInSource.Commit,
    moduleSha256 = Convert.ToHexString(SHA256.HashData(module)).ToLowerInvariant(), moduleBytes = module.Length,
    assertions, tests = checks.Count, checks,
    scope = "Actual finite source executed by official modern Lua through production protected scalar bridge. Host fixture effects are NEW bounded test semantics, not native inventory/persistence proof."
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
    throw new InvalidDataException("fixture_source_span");
}

sealed class Fixture
{
    internal const int DateBase = 261006 * 256;
    internal readonly Dictionary<int, int> Tasks = new() { [0] = 9, [1100] = 2, [1108] = DateBase + 7, [1110] = 86, [1115] = 0, [1200] = 3, [1400] = 0 };
    internal readonly List<WantedHostCall> Calls = [];
    internal int Money, Reputation, Items, Warrants = 1, Room = 1, MaxWeight = 100, CurrentWeight, Draw = 1, AddReturn, FailAt;
    internal bool UnknownBinding;
    internal WantedValue[] Binding = [WantedValue.Num(1200)];
    internal Action<WantedHostCall>? After;
    internal static double Number(WantedValue value) => value.Kind switch { 1 => value.Integer, 2 => value.Number, _ => throw new InvalidDataException("fixture_number") };
    internal static int TaskId(WantedValue value) => value.Kind == 0 ? 0 : checked((int)Math.Truncate(Number(value)));
    internal WantedValue[] Call(WantedHostCall call)
    {
        if (call.Player != 71) throw new InvalidDataException("fixture_owner");
        Calls.Add(call);
        if (Calls.Count == FailAt) throw new InvalidOperationException("fixture_stop_" + FailAt);
        var args = call.Arguments;
        WantedValue[] result;
        switch (call.Name)
        {
            case "GetTask": result = [WantedValue.Num(Tasks[TaskId(args[0])])]; break;
            case "SetTask":
                // Existing audited finite native-like conversion: nil id ->0; final double -> int32.
                Tasks[TaskId(args[0])] = checked((int)Math.Truncate(Number(args[1]))); result = []; break;
            case "Say": case "Talk": result = []; break;
            case "GetFreeItemRoom": result = [WantedValue.Num(Room)]; break;
            case "GetMaxItemWeight": result = [WantedValue.Num(MaxWeight)]; break;
            case "GetCurItemWeight": result = [WantedValue.Num(CurrentWeight)]; break;
            case "Earn": Money += checked((int)Number(args[0])); result = []; break;
            case "ModifyReputation": Reputation += checked((int)Number(args[0])); result = []; break;
            case "random": result = [WantedValue.Num(Draw)]; break;
            case "AddItem": Items++; result = [WantedValue.Num(AddReturn), WantedValue.Num(7000)]; break;
            case "GetName": result = [WantedValue.String(Encoding.ASCII.GetBytes("fixture-player"))]; break;
            case "GetWantedVerificationBinding":
                if (UnknownBinding) throw new InvalidOperationException("wanted_verification_binding_unknown");
                result = Binding; break;
            case "date":
                if (!args.Single().RequireBytes().SequenceEqual(Encoding.ASCII.GetBytes("%y%m%d"))) throw new InvalidDataException("fixture_date_format");
                result = [WantedValue.String(Encoding.ASCII.GetBytes("261006"))]; break;
            case "GetItemCount": result = [WantedValue.Num(Warrants)]; break;
            case "DelItem": Warrants--; result = []; break;
            default: throw new InvalidOperationException("fixture_unexpected_api:" + call.Name);
        }
        After?.Invoke(call);
        return result;
    }
}
