using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessScripts;

if (args.Length == 1 && args[0] == "--probe-growth-api")
{
    try { PlayerGrowthLuaVm.RequireApi(); Console.WriteLine("growth_lua_api_v1"); return 0; }
    catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); return 2; }
}
string Argument(string name) { int i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : throw new ArgumentException(name + " required"); }
string root = Path.GetFullPath(Argument("--source-root")), reportPath = Path.GetFullPath(Argument("--report"));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Encoding gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
byte[] module = VerifiedPlayerGrowthEntry.Read(root);
List<object> checks = []; List<string> failures = []; int assertions = 0;
void Require(bool value, string detail) { assertions++; if (!value) throw new InvalidOperationException(detail); }
void Good(LuaResult result) => Require(result.Success, result.Error);
void Bad(LuaResult result, string fragment) => Require(!result.Success && result.Error.Contains(fragment, StringComparison.Ordinal), result.Error + " expected " + fragment);
void Check(string name, Action action) { try { action(); checks.Add(new { name, passed = true }); Console.WriteLine("PASS " + name); } catch (Exception ex) { failures.Add(name + ": " + ex.Message); checks.Add(new { name, passed = false, error = ex.ToString() }); Console.WriteLine("FAIL " + name + ": " + ex.Message); } }
string Names(Fixture host) => string.Join(',', host.Calls.Select(c => c.Name));
PlayerGrowthLuaVm Vm(Fixture host) { var vm = new PlayerGrowthLuaVm(host.Call); Good(vm.Load(module)); return vm; }

Check("pinned source identities and finite byte derivation", () =>
{
    PlayerGrowthLuaVm.RequireApi();
    Require(LuaVm.Version == "Lua 5.5.1", "official Lua version");
    Require(Convert.ToHexString(SHA256.HashData(module)).ToLowerInvariant() == VerifiedPlayerGrowthEntry.ModuleSha256, "derived hash");
    Require(module.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root, "growth.module.lua"))), "explanatory module matches reconstruction");
    using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "manifest.json")));
    Require(manifest.RootElement.GetProperty("sourceCommit").GetString() == VerifiedPlayerGrowthEntry.Commit, "commit");
    Require(manifest.RootElement.GetProperty("sourceFiles").GetArrayLength() == 7, "seven finite inputs");
    string text = gbk.GetString(module);
    Require(!text.Contains("Include(", StringComparison.Ordinal) && !text.Contains("Import(", StringComparison.Ordinal) && !text.Contains("SendScript2VM(", StringComparison.Ordinal), "no opaque load/eval route");
    Require(text.Contains("--\t\tNG_OnLevelUp(previousLevel);", StringComparison.Ordinal), "novice call remains commented");
    Require(text.Contains("GetPlayerEquipIndex(itempart_book)", StringComparison.Ordinal) && text.Contains("itempart_book\t\t\t= 11", StringComparison.Ordinal), "original book slot source");
    foreach (var f in manifest.RootElement.GetProperty("sourceFiles").EnumerateArray())
    {
        byte[] bytes = File.ReadAllBytes(Path.Combine(root, f.GetProperty("path").GetString()!));
        Require(bytes.Length == f.GetProperty("bytes").GetInt32(), "original length");
        Require(Convert.ToHexString(SHA256.HashData(bytes)).Equals(f.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "original sha");
        foreach (var span in f.GetProperty("emittedSpans").EnumerateArray())
        {
            byte[] selected = Lines(bytes, span.GetProperty("firstLine").GetInt32(), span.GetProperty("lastLine").GetInt32());
            Require(Convert.ToHexString(SHA256.HashData(selected)).Equals(span.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "span hash");
            Require(module.AsSpan().IndexOf(selected) >= 0, "exact unmodified source span");
        }
    }
});
Check("all original source changes fail admission", () =>
{
    string temp = Path.Combine(Path.GetTempPath(), "growth-source-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(temp);
    try
    {
        foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories)) { string dest = Path.Combine(temp, Path.GetRelativePath(root, file)); Directory.CreateDirectory(Path.GetDirectoryName(dest)!); File.Copy(file, dest); }
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(temp, "manifest.json")));
        foreach (var f in manifest.RootElement.GetProperty("sourceFiles").EnumerateArray())
        {
            string path = Path.Combine(temp, f.GetProperty("path").GetString()!); byte[] before = File.ReadAllBytes(path);
            File.WriteAllBytes(path, [.. before, 32]); bool rejected = false;
            try { VerifiedPlayerGrowthEntry.Read(temp); } catch (InvalidDataException ex) { rejected = ex.Message.StartsWith("growth_source_identity:", StringComparison.Ordinal); }
            Require(rejected, "tampered original admitted"); File.WriteAllBytes(path, before);
        }
    }
    finally { Directory.Delete(temp, true); }
});
Check("level87 actual effects and exact source order", () =>
{
    var host = new Fixture(); using var vm = Vm(host); Good(vm.InvokeLevelUp(host.Player, 87));
    Require(Names(host) == "GetLevel,CreateTrigger,ContinueTimer,GetTask,CastState,CastState,GetTask,SetByte,SetTask,GetPKEnmityState", "callback order");
    Require(host.Tasks[3510] == 913, "task3510 must remain read only");
    Require(host.States["state_destiny_attack_point_add"] == 987 && host.States["state_ignore_poison_damage"] == 100, "two real state values");
    Require(host.Tasks[1538] == unchecked((int)0xAABBCC00), "NEW byte1 clear preserves upper bytes");
    Require(host.Trigger == 9007199254740993L && host.TimerRunning, "real int64 trigger retained");
    Require(!host.Forbid && host.WorldMoves == 0 && host.Fight == 1 && host.ReadSpeed == 12, "unreached paths absent");
    var cast = host.Calls.First(c => c.Name == "CastState");
    Require(cast.Arguments[1].Kind == 2 && cast.Arguments[1].Number == 987, "binary64 task arithmetic");
    Require(cast.Arguments[2].RequireInteger() == -1 && cast.Arguments[3].RequireInteger() == 1 && cast.Arguments[4].RequireInteger() == 122745, "original state tail");
});
Check("source levels below70 and cap99 have distinct paths", () =>
{
    foreach (int level in new[] { 2, 69, 70, 86, 87, 98, 99 })
    {
        var host = new Fixture { Level = level }; using var vm = Vm(host); Good(vm.InvokeLevelUp(host.Player, level));
        Require(host.TimerRunning, "all levels create and continue timer");
        Require(host.Forbid == (level == 99), "forbid only99");
        if (level < 70) Require(Names(host) == "GetLevel,CreateTrigger,ContinueTimer" && host.States.Count == 0, "early return source order");
        else
        {
            int amount = level switch { 70 => 30, 86 => 71, 87 => 74, 98 => 125, 99 => 130, _ => throw new Exception() };
            Require(host.States["state_destiny_attack_point_add"] == 913 + amount, "exact source table row");
            if (level == 99) Require(Names(host).StartsWith("GetLevel,ForbitLevelUp,CreateTrigger", StringComparison.Ordinal), "forbid prefix");
        }
    }
});
Check("PK positive branch is preserved and uses original GBK message", () =>
{
    var host = new Fixture { Pk = 1 }; using var vm = Vm(host); Good(vm.InvokeLevelUp(host.Player, 87));
    Require(Names(host).EndsWith("GetPKEnmityState,Talk,NewWorld,SetFightState", StringComparison.Ordinal), "PK order");
    Require(host.WorldMoves == 1 && host.Map == 100 && host.X == 1414 && host.Y == 2985 && host.Fight == 0, "exact relocation and fight effect");
    Require(gbk.GetString(host.Calls.Single(c => c.Name == "Talk").Arguments[2].RequireBytes()) == "<color=green>系统提示<color>：卡切磋状态了强制重上！", "exact source message");
});
Check("each callback failure preserves only executed prefix and VM recovers", () =>
{
    var baseline = new Fixture { Pk = 1 }; using (var vm = Vm(baseline)) Good(vm.InvokeLevelUp(baseline.Player, 87));
    for (int stop = 1; stop <= baseline.Calls.Count; stop++)
    {
        var host = new Fixture { Pk = 1, FailAt = stop }; using var vm = Vm(host);
        Bad(vm.InvokeLevelUp(host.Player, 87), "growth_host_failed_1");
        Require(vm.LastHostError!.Contains("injected_failure", StringComparison.Ordinal), "managed failure provenance");
        Require(host.Calls.Count == stop && host.Calls.Select(c => c.Name).SequenceEqual(baseline.Calls.Take(stop).Select(c => c.Name)), "exact stopped call prefix");
        Require(host.Tasks[3510] == 913, "task3510 never written in any prefix");
        Require(host.States.Count == Math.Clamp(stop - 5, 0, 2), "prior state effects survive; failed effect absent");
        Require(host.WorldMoves == (stop > 12 ? 1 : 0), "no later world move");
        host.FailAt = 0; host.Calls.Clear(); Good(vm.InvokeTimer(host.Player));
    }
});
Check("timer source observes before delay gate and performs no reward", () =>
{
    foreach (double now in new[] { 99d, 100d, 101d })
    {
        var host = new Fixture { Time = now, Behavior = 17 }; using var vm = Vm(host); Good(vm.InvokeTimer(host.Player));
        Require(Names(host) == "PIdx2NpcIdx,GetNpcBehaveStatus,GetPlayerEquipIndex,GetTime,GetTask", "strict negative delay gate");
        Require(host.ReadSpeed == 12 && host.Tasks[2499] == 100 && host.States.Count == 0 && !host.TimerRunning, "no unfired effects or rewards");
    }
});
Check("timer preserves Lua truthiness and GetSubData-before-state order", () =>
{
    WantedValue[] observations = [WantedValue.Nil, WantedValue.Bool(false), WantedValue.Bool(true), WantedValue.Num(0), WantedValue.Int(0), WantedValue.String([])];
    foreach (var observation in observations)
    foreach (int behavior in new[] { 0, 17 })
    {
        var host = new Fixture { Behavior = behavior, SubData = observation }; using var vm = Vm(host); Good(vm.InvokeTimer(host.Player));
        bool fires = behavior == 17 && observation.Kind != 0 && !(observation.Kind == 3 && observation.Integer == 0);
        Require(host.Calls.Count(c => c.Name == "GetSubData") == 1, "subdata observed even when behavior not17");
        Require(host.ReadSpeed == (fires ? 9999999 : 12) && host.Tasks[2499] == (fires ? 103 : 100), "truthiness and second time read");
        Require(host.TimeReads == (fires ? 2 : 1), "time reread preserved");
        Require(Names(host) == "PIdx2NpcIdx,GetNpcBehaveStatus,GetPlayerEquipIndex,GetTime,GetTask,GetSubData" + (fires ? ",SetReadSpeed,GetTime,SetTask" : ""), "timer source order");
        var query = host.Calls.Single(c => c.Name == "GetSubData");
        Require(query.Arguments.Select(v => v.RequireInteger()).SequenceEqual(new long[] { 1, 341, 65537, -1 }), "book appendix lookup");
        Require(host.Calls[0].Arguments[0].Kind == 1 && host.Calls[0].Arguments[0].Integer == host.Player, "exact int64 identity");
    }
});
Check("timer failure after speed write retains speed and not task suffix", () =>
{
    for (int stop = 1; stop <= 9; stop++)
    {
        var host = new Fixture { FailAt = stop }; using var vm = Vm(host); Bad(vm.InvokeTimer(host.Player), "growth_host_failed_1");
        Require(host.Calls.Count == stop, "stopped timer prefix");
        Require(host.ReadSpeed == (stop > 7 ? 9999999 : 12) && host.Tasks[2499] == 100, "real speed prefix preserved");
    }
});
Check("missing, wrong-tag and extra observation replies fail visibly", () =>
{
    foreach (var reply in new WantedValue[][] { [], [WantedValue.Nil], [WantedValue.Int(87)], [WantedValue.Num(87), WantedValue.Num(1)], [WantedValue.Num(double.NaN)] })
    {
        using var vm = new PlayerGrowthLuaVm(_ => reply); Good(vm.Load(module));
        Require(!vm.InvokeLevelUp(1, 87).Success, "invalid numeric observation admitted");
    }
    foreach (var reply in new WantedValue[][] { [], [WantedValue.Int(0)], [WantedValue.Num(2024)], [WantedValue.Nil] })
    {
        using var vm = new PlayerGrowthLuaVm(c => c.Name == "GetLevel" ? [WantedValue.Num(87)] : reply); Good(vm.Load(module));
        Require(!vm.InvokeLevelUp(1, 87).Success, "unknown trigger handle admitted");
    }
    using var mutate = new PlayerGrowthLuaVm(c => c.Name switch { "GetLevel" => [WantedValue.Num(87)], "CreateTrigger" => [WantedValue.Int(5)], _ => [WantedValue.Nil] }); Good(mutate.Load(module));
    Bad(mutate.InvokeLevelUp(1, 87), "growth_reply_count_ContinueTimer");
});
Check("restricted source host contract blocks task3510 writes and opaque imports", () =>
{
    foreach (string body in new[] { "SetTask(3510,999)", "Include('other.lua')", "SendScript2VM('x','y')", "GetPlayerEquipIndex(12)", "ContinueTimer(0)", "GetSubData(1,1,65537,0)", "NewWorld(100,1,2)" })
    {
        int calls = 0; using var vm = new PlayerGrowthLuaVm(_ => { calls++; return []; });
        Good(vm.Load(Encoding.ASCII.GetBytes("function OnLevelUp(n) " + body + " end")));
        Require(!vm.InvokeLevelUp(1, 87).Success && calls == 0, "out of finite scope reached host: " + body);
    }
});
Check("protected instruction memory context and managed reentry boundaries", () =>
{
    using (var vm = new PlayerGrowthLuaVm(_ => [], instructionBudget: 1000))
    {
        Good(vm.Load("function OnLevelUp(n) while true do end end function OnTimer() end"u8.ToArray()));
        Bad(vm.InvokeLevelUp(1, 87), "growth_instruction_budget"); Good(vm.InvokeTimer(1));
    }
    using (var vm = new PlayerGrowthLuaVm(_ => [], memoryLimit: 65536))
    {
        Good(vm.Load("function OnLevelUp(n) local s='abc' while true do s=s..s end end function OnTimer() end"u8.ToArray()));
        Require(!vm.InvokeLevelUp(1, 87).Success, "memory exhaustion admitted"); Good(vm.InvokeTimer(1));
    }
    using (var vm = new PlayerGrowthLuaVm(_ => []))
    {
        Good(vm.Load("function OnLevelUp(n) PlayerIndex=1 GetLevel() end"u8.ToArray())); Bad(vm.InvokeLevelUp(2, 87), "growth_context_changed");
    }
    PlayerGrowthLuaVm? active = null; int rejected = 0;
    using (active = new PlayerGrowthLuaVm(_ =>
    {
        try { active!.InvokeTimer(1); } catch (InvalidOperationException ex) when (ex.Message == "growth_lua_reentry") { rejected++; }
        try { active!.Dispose(); } catch (InvalidOperationException ex) when (ex.Message == "growth_lua_dispose_active") { rejected++; }
        return [WantedValue.Num(1)];
    }))
    {
        Good(active.Load("function OnLevelUp(n) GetLevel() end function OnTimer() end"u8.ToArray())); Good(active.InvokeLevelUp(1, 87)); Require(rejected == 2, "reverse callback reentry/dispose protected");
    }
    using var bounds = new PlayerGrowthLuaVm(_ => []); Good(bounds.Load("function OnLevelUp(n) end function OnTimer() end"u8.ToArray()));
    foreach (int level in new[] { int.MinValue, 0, 1, 100, int.MaxValue }) { bool bad = false; try { bounds.InvokeLevelUp(1, level); } catch (ArgumentOutOfRangeException) { bad = true; } Require(bad, "level range"); }
    foreach (long player in new[] { long.MinValue, 0L }) { bool bad = false; try { bounds.InvokeTimer(player); } catch (ArgumentOutOfRangeException) { bad = true; } Require(bad, "player range"); }
    bounds.Dispose(); bool disposed = false; try { bounds.InvokeTimer(1); } catch (ObjectDisposedException) { disposed = true; } Require(disposed, "disposed use");
});

Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
File.WriteAllText(reportPath, JsonSerializer.Serialize(new { passed = failures.Count == 0, runtime = LuaVm.Version, assertions, checks, failures, sourceCommit = VerifiedPlayerGrowthEntry.Commit, moduleSha256 = VerifiedPlayerGrowthEntry.ModuleSha256, originalExecuted = false, scope = "Finite official-Lua source bridge and stateful NEW fixture effects; not production host integration or GS parity" }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
Console.WriteLine($"{checks.Count} groups; {assertions} assertions; {failures.Count} failures"); return failures.Count == 0 ? 0 : 1;

static byte[] Lines(byte[] source, int first, int last) { using var result = new MemoryStream(); int line = 1, start = 0; for (int i = 0; i < source.Length; i++) if (source[i] == 10) { if (line >= first && line <= last) result.Write(source.AsSpan(start, i + 1 - start)); line++; start = i + 1; } return result.ToArray(); }

sealed class Fixture
{
    internal long Player = 9007199254740993L, Trigger;
    internal int Level = 87, Pk, Behavior = 17, ReadSpeed = 12, TimeReads, WorldMoves, Map = 204, X, Y, Fight = 1, FailAt;
    internal double Time = 102;
    internal bool TimerRunning, Forbid;
    internal WantedValue SubData = WantedValue.Num(0);
    internal Dictionary<int, long> Tasks = new() { [3510] = 913, [1538] = unchecked((int)0xAABBCCDD), [2499] = 100 };
    internal Dictionary<string, long> States = [];
    internal List<WantedHostCall> Calls = [];
    internal WantedValue[] Call(WantedHostCall call)
    {
        if (call.Player != Player) throw new InvalidDataException("wrong authoritative player");
        Calls.Add(call); if (FailAt == Calls.Count) throw new InvalidOperationException("injected_failure");
        var a = call.Arguments; long N(int i) => a[i].RequireInteger();
        switch (call.Name)
        {
            case "GetLevel": return [WantedValue.Num(Level)];
            case "ForbitLevelUp": Forbid = N(0) == 1; return [];
            case "CreateTrigger": Trigger = 9007199254740993L; return [WantedValue.Int(Trigger)];
            case "ContinueTimer": if (N(0) != Trigger || Trigger <= 0) throw new Exception("unknown trigger"); TimerRunning = true; return [];
            case "GetTask": return [WantedValue.Num(Tasks[checked((int)N(0))])];
            case "SetTask": Tasks[checked((int)N(0))] = N(1); return [];
            case "SetByte": return [WantedValue.Num(unchecked((int)(unchecked((uint)(int)N(0)) & 0xFFFFFF00u)))];
            case "CastState": States[Encoding.ASCII.GetString(a[0].RequireBytes())] = N(1); return [];
            case "GetPKEnmityState": return [WantedValue.Num(Pk)];
            case "Talk": return [];
            case "NewWorld": WorldMoves++; Map = checked((int)N(0)); X = checked((int)N(1)); Y = checked((int)N(2)); return [];
            case "SetFightState": Fight = checked((int)N(0)); return [];
            case "PIdx2NpcIdx": return [WantedValue.Num(777)];
            case "GetNpcBehaveStatus": if (N(0) != 777) throw new Exception("wrong actor"); return [WantedValue.Num(Behavior)];
            case "GetPlayerEquipIndex": return [WantedValue.Num(341)];
            case "GetTime": return [WantedValue.Num(Time + TimeReads++)];
            case "GetSubData": return [SubData];
            case "SetReadSpeed": ReadSpeed = checked((int)N(0)); return [];
            default: throw new InvalidOperationException("unsupported_api: " + call.Name);
        }
    }
}
