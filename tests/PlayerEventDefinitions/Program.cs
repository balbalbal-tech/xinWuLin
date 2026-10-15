using Jianxia2.BusinessScripts;
using System.Runtime.InteropServices;
using System.Text;

if (args.Length == 2 && args[1] == "--legacy-native")
{
    // Existing managed feature with the existing DLL: no new symbol is resolved
    // unless the optional event feature is explicitly constructed.
    using var old = new LuaVm(_ => throw new InvalidOperationException("unexpected old callback"));
    if (!old.Load("function OnDeath() end"u8.ToArray()).Success || !old.Run(1).Success)
        throw new Exception("existing native profile failed");
    try { using var future = new PlayerEventDefinitions(args[0], () => throw new Exception("must not read time")); }
    catch (InvalidOperationException ex) when (ex.Message == "event_definitions_optional_native_api_unavailable")
    {
        if (!old.Run(1).Success) throw new Exception("optional missing symbols damaged existing VM");
        Console.WriteLine("PASS legacy native compatibility: existing profile runs; explicit optional feature fails clearly"); return;
    }
    throw new Exception("old DLL unexpectedly supplied event API");
}
string resources = Path.GetFullPath(args.Single()); int checks = 0, timeReads = 0;
void Check(bool condition, string why) { if (!condition) throw new Exception(why); checks++; }
void Reject<T>(Action call, string why) where T : Exception
{ try { call(); } catch (T) { checks++; return; } throw new Exception(why); }
long now = TimeProvider.System.GetUtcNow().ToUnixTimeSeconds();
using var definitions = new PlayerEventDefinitions(resources, () => { timeReads++; return now; });
var entries = definitions.Inspect();
Check(timeReads == 1 && definitions.InitializationTime == now, "one actual supplied initialization time");
Check(entries.Count == 43 && entries.Select(x => x.Id).SequenceEqual(Enumerable.Range(1, 43)), "actual Lua definitions allocate original ordered ids");
Check(entries.All(x => x.Name != "event_player_tick"), "commented player tick remains unregistered");
foreach (string name in new[] { "event_player_tick_minute", "event_player_tick_hour", "event_player_daily_online_minute" })
    Check(entries.Single(x => x.Name == name).FilterKeys == 1, "actual enabled periodic definition " + name);
Check(entries.Single(x => x.Name == "event_server_tick").Id == 8, "active code wins over stale server tick comment");
var switches = entries.Where(x => x.PlayerSwitchIndex is not null).ToArray();
Check(switches.Length == 2 && switches.Select(x => x.PlayerSwitchIndex!.Value).Order().SequenceEqual(new[] { 1, 2 }), "two actual switch registrations; table traversal order not invented");
Check(switches.Select(x => x.Name).Order().SequenceEqual(new[] { "event_kill_npc", "event_player_taskvalue_change" }), "correct Player event switch names");
Check(entries.Single(x => x.Name == "event_mission_stage_finish").TeamEvent, "real TeamEvent prefix split");
Check(entries.Where(x => x.TeamEvent).Count() == 1, "team flag retained without dispatch");
Check(entries.Single(x => x.Name == "event_equip_operation").FilterKeys == 4, "max filter count source value");
Check(entries.Where(x => x.InitialWatchCount == 1).Select(x => x.Name).Order().SequenceEqual(new[] { "event_item_talk", "event_npc_talk" }), "talk initial virtual watch count is one");
Check(entries.Where(x => x.Name is not ("event_item_talk" or "event_npc_talk")).All(x => x.InitialWatchCount == 0), "actual initialization writes zero for other definitions");
Check(!definitions.WatchersLoaded, "initial values never assert watchers are loaded");
Check(entries.SequenceEqual(definitions.Inspect()) && timeReads == 1, "inspection retains same Lua objects and has no reinitialization effect");
Check(typeof(PlayerEventDefinitions).GetMethods().All(x => x.Name is not ("Fire" or "FireEvent" or "ReadDispatchWatchCount")), "no uninitialized dispatch API");
Reject<InvalidOperationException>(() => { using var x = new PlayerEventDefinitions(resources, () => throw new InvalidDataException("time unavailable")); }, "required host failure does not become success");
using (var another = new PlayerEventDefinitions(resources, () => now + 1))
    Check(another.InitializationTime == now + 1 && another.Inspect().Count == 43, "failed owner did not contaminate next VM");
string tmp = Path.Combine(Path.GetTempPath(), "event-source-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(tmp);
try
{
    foreach (string name in new[] { "event_impl.lua", "event_def_ks.lua" }) File.Copy(Path.Combine(resources, name), Path.Combine(tmp, name));
    File.AppendAllText(Path.Combine(tmp, "event_impl.lua"), "-- unadmitted bytes");
    Reject<InvalidDataException>(() => { using var x = new PlayerEventDefinitions(tmp, () => now); }, "changed original resource rejected");
}
finally { Directory.Delete(tmp, true); }

// Direct native negative check, not a publication/general execution interface.
// An unregistered Include must error, and a dirty failed load cannot retry.
Native.Callback callback = (IntPtr _, int op, IntPtr name, nuint n, int value, out long result) => { result = 0; return 1; };
IntPtr vm = Native.Create(callback, IntPtr.Zero, 65536, 1000);
Check(vm != IntPtr.Zero, "optional native profile allocates");
try
{
    byte[] bad = Encoding.ASCII.GetBytes("Include('unregistered.lua')");
    Check(Native.Load(vm, bad, (nuint)bad.Length) != 0 && Marshal.PtrToStringUTF8(Native.Error(vm))!.Contains("event_unsupported_global"), "unsupported Include fails explicitly");
    Check(Native.Load(vm, Encoding.ASCII.GetBytes("x=1"), 3) == -1, "failed VM load cannot retry dirty state");
}
finally { Native.Close(vm); GC.KeepAlive(callback); }
definitions.Dispose(); definitions.Dispose();
Reject<ObjectDisposedException>(() => definitions.Inspect(), "disposed Lua and registry cannot be observed");
Console.WriteLine($"PASS {checks} actual Lua event definitions checks; 43 definitions, 2 switches, watchers not loaded");

static class Native
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] internal delegate int Callback(IntPtr c, int op, IntPtr name, nuint n, int value, out long result);
    [DllImport("business_lua", EntryPoint="event_lua_create", CallingConvention=CallingConvention.Cdecl)] internal static extern IntPtr Create(Callback cb, IntPtr ctx, nuint limit, int budget);
    [DllImport("business_lua", EntryPoint="event_lua_load", CallingConvention=CallingConvention.Cdecl)] internal static extern int Load(IntPtr vm, byte[] bytes, nuint length);
    [DllImport("business_lua", EntryPoint="event_lua_error", CallingConvention=CallingConvention.Cdecl)] internal static extern IntPtr Error(IntPtr vm);
    [DllImport("business_lua", EntryPoint="event_lua_close", CallingConvention=CallingConvention.Cdecl)] internal static extern void Close(IntPtr vm);
}
