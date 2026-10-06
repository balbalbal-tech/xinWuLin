using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessScripts;

// Separate process mode also permits an honest old-library startup rejection
// check without constructing a VM or executing any death script.
if (args.Length == 1 && args[0] == "--probe-death-api")
{
    try { WantedLuaVm.RequireDeathApi(); Console.WriteLine("wanted_death_api_v1"); return 0; }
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
byte[] module = WantedDeathSource.BuildBytes(sourceRoot);
byte[] companionModule = WantedDeathSource.BuildCompanionBytes(sourceRoot);
var catalog = WantedDeathSource.LoadCatalog(sourceRoot);
List<object> checks = []; List<string> failures = []; int assertions = 0;
void Require(bool condition, string detail) { assertions++; if (!condition) throw new InvalidOperationException(detail); }
void Check(string name, Action test)
{
    try { test(); checks.Add(new { name, passed = true }); Console.WriteLine("PASS " + name); }
    catch (Exception ex) { failures.Add(name + ": " + ex.Message); checks.Add(new { name, passed = false, error = ex.ToString() }); Console.WriteLine("FAIL " + name + ": " + ex.Message); }
}
void Good(LuaResult result) => Require(result.Success, result.Error);
void Bad(LuaResult result, string? fragment = null) => Require(!result.Success && (fragment is null || result.Error.Contains(fragment, StringComparison.Ordinal)), "expected error " + fragment + ": " + result.Error);
(LuaResult Result, string? HostError) Run(Fixture host, int npc = 1907, string? probe = null)
{
    using var vm = new WantedLuaVm(host.Call);
    Good(vm.Load(probe is null ? module : module.Concat(Encoding.ASCII.GetBytes("\n" + probe + "\n")).ToArray()));
    var result = vm.InvokeDeath(71, npc); return (result, vm.LastHostError);
}
WantedHostCall[] Named(Fixture host, string name) => host.Calls.Where(call => call.Name == name).ToArray();
string Text(WantedValue value) => gbk.GetString(value.RequireBytes());
string Names(Fixture host) => string.Join(',', host.Calls.Select(call => call.Name));
string Signature(WantedHostCall call) => call.Name + "(" + string.Join(',', call.Arguments.Select(value => value.Kind switch
{
    0 => "nil", 1 => "i:" + value.Integer, 2 => "n:" + value.Number.ToString("R", CultureInfo.InvariantCulture),
    3 => "b:" + value.Integer, 4 => "s:" + Convert.ToHexString(value.RequireBytes()), _ => "invalid"
})) + ")";

Check("fixed death ABI startup capability is available without allocating or invoking a VM", () =>
{
    // The probe has no VM/host input and reaches only the constant native export.
    WantedLuaVm.RequireDeathApi();
    assertions++;
});

Check("nine original identities, emitted spans, complete source tables and no unbounded loading", () =>
{
    using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(sourceRoot, "manifest.json")));
    Require(manifest.RootElement.GetProperty("sourceCommit").GetString() == WantedDeathSource.Commit, "commit");
    Require(manifest.RootElement.GetProperty("sourceFiles").GetArrayLength() == 9, "input count");
    foreach (var f in manifest.RootElement.GetProperty("sourceFiles").EnumerateArray())
    {
        byte[] raw = File.ReadAllBytes(Path.Combine(sourceRoot, f.GetProperty("path").GetString()!));
        Require(raw.Length == f.GetProperty("bytes").GetInt32(), "byte count");
        Require(Convert.ToHexString(SHA256.HashData(raw)).Equals(f.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "sha256");
        foreach (var span in f.GetProperty("emittedSpans").EnumerateArray())
        {
            byte[] selected = SourceLines(raw, span.GetProperty("firstLine").GetInt32(), span.GetProperty("lastLine").GetInt32());
            Require(Convert.ToHexString(SHA256.HashData(selected)).Equals(span.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "span hash");
            byte[] targetModule = span.TryGetProperty("module", out var target) && target.GetString() == "companion" ? companionModule : module;
            Require(targetModule.AsSpan().IndexOf(selected) >= 0, "original source span absent");
        }
    }
    Require(catalog.Surnames.Count == 100 && catalog.Firstnames.Count == 100 && catalog.PrimaryTemplates.Count == 36 && catalog.CompanionTemplates.Count == 9, "table domain");
    Require(catalog.Firstnames.Select(n => n.Text).Distinct().Count() == 98, "duplicate names changed");
    Require(catalog.CompanionTemplates.Select(c => c.SourceLine).SequenceEqual(Enumerable.Range(3, 9)), "row order");
    string assembled = gbk.GetString(module);
    Require(!assembled.Contains("Include(", StringComparison.Ordinal) && !assembled.Contains("Import(", StringComparison.Ordinal), "unbounded load");
    Require(assembled.Contains("if random(1,100) <= 100 then", StringComparison.Ordinal) && assembled.Contains("AddItem(2,1,195,1,1)", StringComparison.Ordinal), "unreachable source branch removed");
});

Check("every changed source fails admission", () =>
{
    string temp = Path.Combine(Path.GetTempPath(), "wanted-death-source-" + Guid.NewGuid().ToString("N"));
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
            try { WantedDeathSource.BuildBytes(temp); } catch (InvalidDataException ex) { rejected = ex.Message.StartsWith("wanted_death_source_identity:", StringComparison.Ordinal); }
            Require(rejected, "changed original admitted"); File.WriteAllBytes(file, original);
        }
    }
    finally { Directory.Delete(temp, true); }
});

Check("exact successful source order and real state changes without pre-rolled suffix", () =>
{
    var host = new Fixture(); Good(Run(host).Result);
    const string expected = "GetTask,GetTask,random,GetTask,random,SetTask,GetWorldPos,GetTask,GetTask,SetNpcLifeTime,SetNpcScript,SetTask,GetLevel,GetLevel,ModifyExp,Msg2Player,TaskTip,GetTrigger,RemoveTrigger,random,Talk,GetLevel,random";
    Require(Names(host) == expected, Names(host));
    Require(host.Tasks[1106] == 1006 && host.Tasks[1100] == 2, "source task writes");
    Require(host.Experience == 88752 && host.Level == 86, "actual experience mutation");
    Require(host.Lifetime == 0 && host.Script.Length == 0 && !host.TimerPresent, "death cleanup/timer");
    Require(Named(host, "random").Select(c => string.Join(',', c.Arguments.Select(v => v.RequireInteger()))).SequenceEqual(new[] { "3,5", "1,1", "1,100", "1,100" }), "draw order");
    Require(Named(host, "Msg2Player").Single().Arguments.Single().RequireBytes().SequenceEqual(gbk.GetBytes("你获得了88752点经验点")), "exact experience text");
    Require(Text(Named(host, "Talk").Single().Arguments[2]) == "<color=green>杀手赵俊<color>：算你厉害！", "exact source name/talk");
    Require(host.Calls.All(call => call.Player == 71 && WantedDeathSource.RequiredHostApis.Contains(call.Name)), "context/API set");
});

Check("mismatching task state or index still applies the entire pre-guard prefix", () =>
{
    foreach (var mismatch in new[] { (State: 0, Index: 1907), (State: 2, Index: 1907), (State: 1, Index: 1908) })
    {
        var host = new Fixture(); host.Tasks[1100] = mismatch.State; host.Tasks[1105] = mismatch.Index;
        Good(Run(host).Result);
        Require(Names(host) == "GetTask,GetTask,random,GetTask,random,SetTask,GetWorldPos,GetTask,GetTask,SetNpcLifeTime,SetNpcScript", "pre-guard order");
        Require(host.Tasks[1106] == 1006 && host.Tasks[1100] == mismatch.State && host.Experience == 0, "guard mutation");
        Require(host.Lifetime == 0 && host.Script.Length == 0 && host.TimerPresent, "cleanup incorrectly guarded");
        Require(host.DrawPosition == 2, "later RNG on mismatch");
    }
});

Check("all36 primary templates select exact source companion rows before the guard", () =>
{
    foreach (var template in catalog.PrimaryTemplates)
    {
        var host = new Fixture(); host.Tasks[1102] = template.Id; host.Tasks[1100] = 0;
        Good(Run(host).Result);
        var companion = catalog.CompanionTemplates.Single(c => c.Level == template.Level);
        Require(host.Tasks[1106] == companion.Id && Named(host, "random")[1].Arguments.Select(v => v.RequireInteger()).SequenceEqual(new long[] { 1, 1 }), "level selection " + template.Id);
    }
});

Check("unsupported experience stops at actual ModifyExp after task completion", () =>
{
    var host = new Fixture { ExperienceSupported = false }; var run = Run(host);
    Bad(run.Result); Require(run.HostError?.Contains("fixture_experience_unsupported", StringComparison.Ordinal) == true, "error provenance");
    Require(host.Calls[^1].Name == "ModifyExp" && host.Tasks[1100] == 2 && host.Tasks[1106] == 1006, "prefix tasks");
    Require(host.Experience == 0 && host.TimerPresent && host.Lifetime == 0 && host.Script.Length == 0, "wrong partial effect");
    Require(host.DrawPosition == 2 && Named(host, "GetLevel").Length == 2 && Named(host, "Msg2Player").Length == 0, "eager suffix");
});

Check("experience level-up is computed by evolving host state and reread after special branch", () =>
{
    var host = new Fixture { Level = 30, Experience = 10000, ExperienceThreshold = 20000, Draws = [3, 1, 31, 10, 2] };
    Good(Run(host).Result);
    Require(host.Level == 31 && host.Experience == 800, "actual level transition");
    Require(Named(host, "ModifyExp").Single().Arguments.Single().RequireInteger() == 10800, "pre-experience reads");
    Require(host.Tasks[2322] == 8 && host.Tasks[2321] == 7, "post-experience bucket not observed");
    Require(Named(host, "random")[^1].Arguments.Select(v => v.RequireInteger()).SequenceEqual(new long[] { 1, 2 }), "post level draw bound");
    Require(Names(host).EndsWith("Talk,GetLevel,random,random,GetTask,SetTask,Msg2Player", StringComparison.Ordinal), "late source order");
    Require(Text(Named(host, "Msg2Player")[^1].Arguments[0]) == "恭喜你获得了1枚2级灵石, 灵石已放入聚灵鼎中，请自行查看！", "spirit display bytes");
});

Check("all special-chance boundaries retain genuine unsupported companion stop", () =>
{
    for (int draw = 1; draw <= 100; draw++)
    {
        var host = new Fixture { Draws = draw <= 30 ? [5, 1, draw, 100] : [5, 1, draw, 11] };
        var run = Run(host);
        if (draw <= 30)
        {
            Bad(run.Result); Require(run.HostError?.Contains("fixture_companion_creation_unsupported", StringComparison.Ordinal) == true, "companion error");
            var call = Named(host, "CreateNpc").Single();
            Require(call.Arguments.Count == 9 && Text(call.Arguments[0]) == "杀手同伴70" && Text(call.Arguments[1]) == "杀手赵俊杀手同伴", "source companion identity");
            Require(call.Arguments.Skip(2).Select(v => v.RequireInteger()).SequenceEqual(new long[] { 1000, 801, 902, -1, 5, 1, 200 }), "nine scalar source args");
            Require(host.Calls[^1].Name == "CreateNpc" && host.Tasks[1100] == 2 && host.Experience == 88752 && !host.TimerPresent, "companion prior effects lost");
            Require(Named(host, "GetLevel").Length == 2 && host.DrawPosition == 4 && Named(host, "GetTask").Length == 5, "later level/spirit prefetch");
        }
        else { Good(run.Result); Require(Named(host, "CreateNpc").Length == 0, "incorrect companion chance"); }
        Require(Named(host, "AddItem").Length == 0, "token incorrectly granted");
    }
});

Check("all100 inner draws remain companions and never reach the obsolete80 percent token split", () =>
{
    for (int draw = 1; draw <= 100; draw++)
    {
        var host = new Fixture { Draws = [3, 1, 30, draw] }; Bad(Run(host).Result);
        Require(host.Calls[^1].Name == "CreateNpc" && Named(host, "AddItem").Length == 0 && host.DrawPosition == 4, "inner draw " + draw);
    }
});

Check("real fixture companion creation returns zero-based indices and applies each script then lifetime", () =>
{
    foreach (int requested in new[] { 3, 4, 5 })
    {
        for (int actual = 0; actual <= requested; actual++)
        {
            var host = new Fixture { CompanionsSupported = true, CreatedCount = actual, Draws = [requested, 1, 30, 100, 11] };
            Good(Run(host).Result);
            Require(host.Companions.Count == actual && host.Companions.Values.All(entity => entity.Script == WantedDeathSource.CompanionScript && entity.Lifetime == 600), "real companion state");
            int create = host.Calls.FindIndex(call => call.Name == "CreateNpc");
            var suffix = host.Calls.Skip(create + 1).ToArray();
            Require(suffix.Length == actual * 2 + 2, "returned count ignored");
            for (int i = 0; i < actual; i++)
            {
                Require(suffix[i * 2].Name == "SetNpcScript" && suffix[i * 2].Arguments[0].RequireInteger() == 2001 + i && Text(suffix[i * 2].Arguments[1]) == WantedDeathSource.CompanionScript, "script/index order");
                Require(suffix[i * 2 + 1].Name == "SetNpcLifeTime" && suffix[i * 2 + 1].Arguments[0].RequireInteger() == 2001 + i && suffix[i * 2 + 1].Arguments[1].RequireInteger() == 600, "lifetime/index order");
            }
            Require(suffix[^2].Name == "GetLevel" && suffix[^1].Name == "random" && host.DrawPosition == 5, "post-companion continuation");
            Require(host.Applied.Any(e => e.Effect == "create:" + actual), "creation did not precede host return");
        }
    }
});

Check("malformed companion replies stop after real creation and before any configuration suffix", () =>
{
    WantedValue N(long n) => WantedValue.Num(n);
    foreach (var malformed in new WantedValue[][]
    {
        [], [N(3)], [N(3), N(2001), N(2002), N(2003), WantedValue.Nil, WantedValue.Nil, WantedValue.Nil],
        [N(-1), WantedValue.Nil, WantedValue.Nil, WantedValue.Nil, WantedValue.Nil, WantedValue.Nil],
        [N(4), N(2001), N(2002), N(2003), N(2004), WantedValue.Nil],
        [N(3), N(2001), N(2001), N(2003), WantedValue.Nil, WantedValue.Nil],
        [N(3), N(2001), N(0), N(2003), WantedValue.Nil, WantedValue.Nil],
        [N(3), N(2001), N(2147483648L), N(2003), WantedValue.Nil, WantedValue.Nil],
        [N(3), N(2001), N(2002), WantedValue.Nil, WantedValue.Nil, WantedValue.Nil],
        [N(3), N(2001), N(2002), N(2003), N(2004), WantedValue.Nil],
        [WantedValue.Num(1.5), N(2001), WantedValue.Nil, WantedValue.Nil, WantedValue.Nil, WantedValue.Nil],
        [N(3), N(2001), WantedValue.Num(2002.5), N(2003), WantedValue.Nil, WantedValue.Nil]
    })
    {
        var host = new Fixture { CompanionsSupported = true, Draws = [3, 1, 30, 100], CreationReply = malformed };
        var run = Run(host); Bad(run.Result, "wanted_death_");
        Require(host.Companions.Count == 3 && host.Companions.Values.All(entity => entity.Script == "" && entity.Lifetime is null), "genuine created prefix overwritten");
        Require(host.Calls[^1].Name == "CreateNpc" && host.Experience == 88752 && !host.TimerPresent && host.DrawPosition == 4, "malformed reply suffix ran");
    }
});

Check("companion setup failures retain every real created entity and exactly the completed suffix", () =>
{
    var baseline = new Fixture { CompanionsSupported = true, Draws = [5, 1, 30, 100, 11] }; Good(Run(baseline).Result);
    int create = baseline.Calls.FindIndex(call => call.Name == "CreateNpc") + 1;
    for (int failure = create + 1; failure <= baseline.Calls.Count; failure++)
    {
        var host = new Fixture { CompanionsSupported = true, Draws = [5, 1, 30, 100, 11], FailAtCall = failure };
        Bad(Run(host).Result);
        Require(host.Companions.Count == 5 && host.Calls.Select(Signature).SequenceEqual(baseline.Calls.Take(failure).Select(Signature)), "creation/suffix failure prefix");
        Require(host.Applied.SequenceEqual(baseline.Applied.Where(effect => effect.Call < failure)), "setup effect prefix " + failure);
    }
});

Check("separate original companion death performs only lifetime zero then script clear", () =>
{
    foreach (int failure in new[] { 0, 1, 2 })
    {
        var host = new Fixture { Script = WantedDeathSource.CompanionScript, FailAtCall = failure };
        using var vm = new WantedLuaVm(host.Call); Good(vm.Load(companionModule)); var run = vm.InvokeDeath(71, 1907);
        if (failure == 0) Good(run); else Bad(run);
        Require(Names(host) == (failure == 1 ? "SetNpcLifeTime" : "SetNpcLifeTime,SetNpcScript"), "companion source API order");
        Require(host.Lifetime == (failure == 1 ? 600 : 0) && host.Script == (failure == 0 ? "" : WantedDeathSource.CompanionScript), "companion death prefix");
        Require(host.Experience == 0 && host.DrawPosition == 0 && host.Tasks[1100] == 1 && host.TimerPresent, "invented companion reward or RNG");
    }
});

Check("spirit chance and all level bucket boundaries include source level0 edge", () =>
{
    foreach (var bucket in new (int Level, int Min, int Max)[] { (1, 1, 1), (30, 1, 1), (31, 1, 2), (40, 1, 2), (41, 1, 3), (50, 1, 3), (51, 1, 4), (60, 1, 4), (61, 1, 5), (80, 1, 5), (81, 2, 5), (100, 2, 5), (101, 0, 0) })
    {
        var host = new Fixture { Level = bucket.Level, Draws = bucket.Max > 1 ? [3, 1, 31, 10, bucket.Max] : [3, 1, 31, 10] };
        Good(Run(host).Result);
        Require(host.Tasks[2320 + bucket.Max] == 8, "counter bucket " + bucket.Level);
        Require(host.Tasks.Where(p => p.Key is >= 2320 and <= 2325 && p.Key != 2320 + bucket.Max).All(p => p.Value == 7), "unrelated counter");
        Require(Named(host, "Msg2Player").Length == (bucket.Max == 0 ? 1 : 2), "level0 message edge");
        if (bucket.Max > 1) Require(Named(host, "random")[^1].Arguments.Select(v => v.RequireInteger()).SequenceEqual(new long[] { bucket.Min, bucket.Max }), "bucket draw bounds");
        Require(host.DrawPosition == (bucket.Max > 1 ? 5 : 4), "bucket draw count");
    }
    for (int chance = 1; chance <= 100; chance++)
    {
        var host = new Fixture { Level = 30, Draws = [3, 1, 31, chance] }; Good(Run(host).Result);
        Require(host.Tasks[2321] == (chance <= 10 ? 8 : 7), "spirit chance " + chance);
    }
});

Check("every host-call failure preserves exactly its already-applied prefix", () =>
{
    var baseline = new Fixture { Level = 31, Draws = [3, 1, 31, 10, 2] }; Good(Run(baseline).Result);
    string[] full = baseline.Calls.Select(Signature).ToArray();
    for (int failure = 1; failure <= full.Length; failure++)
    {
        var host = new Fixture { Level = 31, Draws = [3, 1, 31, 10, 2], FailAtCall = failure }; var run = Run(host);
        Bad(run.Result); Require(run.HostError?.Contains("fixture_injected_call_" + failure, StringComparison.Ordinal) == true, "injected failure identity");
        Require(host.Calls.Select(Signature).SequenceEqual(full.Take(failure)), "eager or reordered calls " + failure);
        Require(host.Applied.SequenceEqual(baseline.Applied.Where(effect => effect.Call < failure)), "prior effects changed " + failure);
    }
});

Check("missing task state, malformed selections and invalid RNG stop at actual source use", () =>
{
    foreach (int task in new[] { 1103, 1104, 1102, 1105, 1100, 2322 })
    {
        var host = new Fixture { Level = 31, Draws = [3, 1, 31, 10, 2] }; host.Tasks.Remove(task);
        var run = Run(host); Bad(run.Result);
        Require(run.HostError?.Contains("fixture_task_unknown_" + task, StringComparison.Ordinal) == true && host.Calls[^1].Name == "GetTask", "missing task " + task);
        if (task == 2322) Require(host.Tasks[1100] == 2 && host.Experience == 11532 && !host.TimerPresent, "late missing counter rolled back");
    }
    foreach (int task in new[] { 1102, 1103, 1104 })
    {
        var host = new Fixture(); host.Tasks[task] = 999999; Bad(Run(host).Result, "wanted_death_table_cell");
        Require(host.Lifetime == 600 && host.Script == WantedDeathSource.Script, "invalid lookup wrongly continued");
    }
    foreach (var draws in new[] { new[] { 2 }, new[] { 3, 0 }, new[] { 3, 1, 101 }, new[] { 3, 1, 30, 101 }, new[] { 3, 1, 31, 0 } })
    {
        var host = new Fixture { Draws = draws }; var run = Run(host); Bad(run.Result);
        Require(run.HostError?.Contains("fixture_random_out_of_range", StringComparison.Ordinal) == true && host.Calls[^1].Name == "random", "invalid random outcome");
    }
});

Check("fixed protected death entry uses decimal string and rejects generic aliases and malformed context", () =>
{
    using var vm = new WantedLuaVm(_ => throw new InvalidDataException("unexpected_host_call"));
    Good(vm.Load(Encoding.ASCII.GetBytes("function OnDeath(n) if type(n)~=\"string\" or n~=\"2147483647\" or PlayerIndex~=71 then __WantedSourceError(\"entry_contract\") end end")));
    Good(vm.InvokeDeath(71, int.MaxValue)); Bad(vm.Invoke(71, "OnDeath"));
    foreach (int npc in new[] { 0, -1 })
    {
        bool failed = false;
        try { _ = vm.InvokeDeath(71, npc); } catch (ArgumentOutOfRangeException) { failed = true; }
        Require(failed, "invalid NPC accepted");
    }
    bool invalidPlayer = false;
    try { _ = vm.InvokeDeath(0, 1); } catch (ArgumentOutOfRangeException) { invalidPlayer = true; }
    Require(invalidPlayer, "invalid player accepted");
    foreach (string probe in new[] { "PlayerIndex=72;GetTask(1100)", "os.execute('x')", "io.open('x')", "require('x')", "while true do end" })
    {
        var host = new Fixture(); Bad(Run(host, probe: "function OnDeath(n) " + probe + " end").Result);
        Require(host.Calls.Count == 0, "unsafe host entry");
    }
});

var report = new { success = failures.Count == 0, lua = LuaVm.Version, checks = checks.Count, assertions,
    moduleBytes = module.Length, moduleSha256 = Convert.ToHexString(SHA256.HashData(module)).ToLowerInvariant(),
    companionModuleBytes = companionModule.Length, companionModuleSha256 = Convert.ToHexString(SHA256.HashData(companionModule)).ToLowerInvariant(),
    sourceCommit = WantedDeathSource.Commit, scope = "protected source module and explicit fixture state; no world/death persistence or native GS equivalence", results = checks, failures };
Directory.CreateDirectory(Path.GetDirectoryName(reportFile)!);
File.WriteAllText(reportFile, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }) + "\n");
Console.WriteLine($"{checks.Count - failures.Count}/{checks.Count} checks; {assertions} assertions");
return failures.Count == 0 ? 0 : 1;

static byte[] SourceLines(byte[] raw, int first, int last)
{
    int line = 1, start = first == 1 ? 0 : -1;
    for (int i = 0; i < raw.Length; i++)
    {
        if (raw[i] != 10) continue;
        if (line == last && start >= 0) return raw.AsSpan(start, i + 1 - start).ToArray();
        if (++line == first) start = i + 1;
    }
    if (line == last && start >= 0) return raw.AsSpan(start).ToArray();
    throw new InvalidDataException("test_source_span");
}

sealed class Fixture
{
    internal readonly Dictionary<int, long> Tasks = new()
    {
        [1100] = 1, [1102] = 1036, [1103] = 1, [1104] = 1, [1105] = 1907, [1106] = 0,
        [2320] = 7, [2321] = 7, [2322] = 7, [2323] = 7, [2324] = 7, [2325] = 7
    };
    internal int[] Draws = [3, 1, 31, 11];
    internal int DrawPosition, FailAtCall, Level = 86, Lifetime = 600;
    // NEW test-only evolving experience policy; no supplied fake post-level and no production curve claim.
    internal long Experience, ExperienceThreshold = 1_000_000_000_000;
    internal bool ExperienceSupported = true, TimerPresent = true, CompanionsSupported;
    internal int? CreatedCount;
    internal WantedValue[]? CreationReply;
    internal readonly Dictionary<int, Companion> Companions = [];
    internal string Script = WantedDeathSource.Script;
    internal readonly List<WantedHostCall> Calls = [];
    internal readonly List<(int Call, string Effect)> Applied = [];
    private static readonly Encoding Gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
    internal WantedValue[] Call(WantedHostCall call)
    {
        Calls.Add(call);
        if (Calls.Count == FailAtCall) throw new InvalidDataException("fixture_injected_call_" + FailAtCall);
        if (call.Player != 71) throw new InvalidDataException("fixture_player_context");
        long I(int index) => call.Arguments[index].RequireInteger();
        string S(int index) => Gbk.GetString(call.Arguments[index].RequireBytes());
        void Count(int count) { if (call.Arguments.Count != count) throw new InvalidDataException("fixture_arg_count_" + call.Name); }
        void Effect(string text) => Applied.Add((Calls.Count, text));
        WantedValue[] N(long value) => [WantedValue.Num(value)];
        switch (call.Name)
        {
            case "GetTask":
                Count(1); int key = checked((int)I(0));
                if (!Tasks.TryGetValue(key, out long value)) throw new InvalidDataException("fixture_task_unknown_" + key);
                return N(value);
            case "SetTask":
                Count(2); int task = checked((int)I(0)); long updated = I(1);
                if (!Tasks.ContainsKey(task)) throw new InvalidDataException("fixture_task_unknown_" + task);
                Tasks[task] = updated; Effect("task:" + task + "=" + updated); return [];
            case "random":
                Count(2); int min = checked((int)I(0)), max = checked((int)I(1));
                if (DrawPosition >= Draws.Length) throw new InvalidDataException("fixture_random_exhausted");
                int draw = Draws[DrawPosition++];
                if (draw < min || draw > max) throw new InvalidDataException("fixture_random_out_of_range");
                Effect("random:" + draw); return N(draw);
            case "GetWorldPos": Count(0); return [WantedValue.Num(1000), WantedValue.Num(801), WantedValue.Num(902)];
            case "SetNpcLifeTime":
                Count(2);
                if (I(0) == 1907 && I(1) == 0) { Lifetime = 0; Effect("lifetime:0"); return []; }
                if (!Companions.TryGetValue(checked((int)I(0)), out var lifeEntity) || I(1) != 600) throw new InvalidDataException("fixture_lifetime_args");
                lifeEntity.Lifetime = 600; Effect("companion_lifetime:" + I(0) + ":600"); return [];
            case "SetNpcScript":
                Count(2);
                if (I(0) == 1907 && S(1) == "") { Script = ""; Effect("script:empty"); return []; }
                if (!Companions.TryGetValue(checked((int)I(0)), out var scriptEntity) || S(1) != WantedDeathSource.CompanionScript) throw new InvalidDataException("fixture_script_args");
                scriptEntity.Script = S(1); Effect("companion_script:" + I(0)); return [];
            case "GetLevel": Count(0); return N(Level);
            case "ModifyExp":
                Count(1); if (!ExperienceSupported) throw new InvalidDataException("fixture_experience_unsupported");
                long next = checked(Experience + I(0));
                Level = checked(Level + checked((int)(next / ExperienceThreshold))); Experience = next % ExperienceThreshold;
                Effect("experience:" + Experience + ":level:" + Level); return [];
            case "GetTrigger":
                Count(1); if (I(0) != 500 || !TimerPresent) throw new InvalidDataException("fixture_trigger_missing"); return N(5007);
            case "RemoveTrigger":
                Count(1); if (I(0) != 5007 || !TimerPresent) throw new InvalidDataException("fixture_trigger_wrong");
                TimerPresent = false; Effect("timer:removed"); return [];
            case "Msg2Player": case "TaskTip":
                Count(1); Effect(call.Name + ":" + S(0)); return [];
            case "Talk":
                if (call.Arguments.Count != I(0) + 2 || S(1) != "") throw new InvalidDataException("fixture_talk_count");
                Effect("talk:" + string.Join('|', call.Arguments.Skip(2).Select(v => Gbk.GetString(v.RequireBytes())))); return [];
            case "CreateNpc":
                Count(9); if (!CompanionsSupported) throw new InvalidDataException("fixture_companion_creation_unsupported");
                int actual = CreatedCount ?? checked((int)I(6));
                if (actual < 0 || actual > I(6)) throw new InvalidDataException("fixture_create_count");
                var result = Enumerable.Repeat(WantedValue.Nil, 6).ToArray(); result[0] = WantedValue.Num(actual);
                for (int j = 0; j < actual; j++) { Companions.Add(2001 + j, new()); result[j + 1] = WantedValue.Num(2001 + j); }
                Effect("create:" + actual); return CreationReply ?? result;
            case "AddItem": throw new InvalidDataException("fixture_unreachable_token_branch");
            default: throw new InvalidDataException("fixture_unknown_api_" + call.Name);
        }
    }
    internal sealed class Companion { internal int? Lifetime; internal string Script = ""; }
}
