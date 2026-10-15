using Jianxia2.Server.GS.WorldSetSyncManager;
int checks = 0;
void Check(bool value, string label) { if (!value) throw new Exception(label); checks++; }
var events = new List<string>();
var manager = new Recovered_SyncSysManager();
var clock = new Diagnostics(events);
var first = new Sync(() => events.Add("first"));
var second = new Sync(() => events.Add("second"));
manager.RegisterC3a95a(3, second); manager.RegisterC3a95a(-2, first);
manager.UpdateC3aa84(50, clock);
Check(manager.LastTick == 50 && events.SequenceEqual(new[]{"clock", "clock"}), "first input initializes without callback");
events.Clear(); manager.UpdateC3aa84(1050, clock);
Check(events.SequenceEqual(new[]{"clock", "clock"}) && manager.LastTick == 50, "strict greater than 1000");
events.Clear(); manager.UpdateC3aa84(1051, clock);
Check(events.SequenceEqual(new[]{"clock", "first", "second", "clock"}), "signed key traversal");
Check(manager.LastTick == 1051, "commit tick");
manager.RegisterC3a95a(-2, new Sync(() => { Check(manager.LastTick == 2052, "callback observes committed tick"); throw new ApplicationException("callback"); }));
events.Clear();
try { manager.UpdateC3aa84(2052, clock); throw new Exception("missing throw"); } catch(ApplicationException) { }
Check(events.SequenceEqual(new[]{"clock"}) && manager.LastTick == 2052, "throw skips remaining callbacks and final clock");
Check(first.Deletes == 0, "replacement does not destroy old object");
var removal = new Sync(() => {}) { ThrowDelete = true }; manager.RegisterC3a95a(-2, removal);
try { manager.RemoveC3a98e(-2); throw new Exception("missing delete throw"); } catch(ApplicationException) { }
Check(ReferenceEquals(manager.FindC3aa1c(-2), removal), "destructor before erase");
removal.ThrowDelete = false; manager.RemoveC3a98e(-2);
Check(manager.FindC3aa1c(-2) is null && removal.Deletes == 2, "successful erase");
var wrap = new Recovered_SyncSysManager(); var calls = 0; wrap.RegisterC3a95a(1, new Sync(() => calls++));
wrap.UpdateC3aa84(uint.MaxValue-500, clock); wrap.UpdateC3aa84(500, clock);
Check(calls == 1 && wrap.LastTick == 500, "unsigned tick wrap");
var diagnostic = new Diagnostics(events) { Values = new Queue<long>(new long[]{-1, 1_000_000}) };
wrap.UpdateC3aa84(500, diagnostic);
Check(diagnostic.Slow == (1_000_001u, 1ul), "clock low32 unsigned difference and count");
var bounded = new Recovered_SyncSysManager(); bounded.RegisterC3a95a(1, new Sync(() => bounded.RegisterC3a95a(2, second)));
bounded.UpdateC3aa84(0, clock);
try { bounded.UpdateC3aa84(1001, clock); throw new Exception("missing domain guard"); } catch(InvalidOperationException) { }
Check(bounded.Count == 1 && bounded.LastTick == 1001, "mutation rejected without source rollback");
Console.WriteLine($"PASS {checks} checks");
sealed class Sync(Action update) : IExternal_SyncObject
{
    public bool ThrowDelete; public int Deletes;
    public void InvokeVirtual20(uint tick) => update();
    public void InvokeDeletingDestructor08() { Deletes++; if (ThrowDelete) throw new ApplicationException("delete"); }
}
sealed class Diagnostics(List<string> events) : IExternal_SyncManagerDiagnostics
{
    public Queue<long>? Values;
    public (uint, ulong)? Slow;
    public long Clock44add8() { events.Add("clock"); return Values?.Dequeue() ?? 0; }
    public void LogSlowF6029c(uint cpuTicks, ulong count) => Slow = (cpuTicks, count);
}
