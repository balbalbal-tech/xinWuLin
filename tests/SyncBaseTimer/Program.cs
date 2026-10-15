using Jianxia2.Server.GS.SyncBaseTimer;
int checks=0;
void Check(bool condition,string label) { if(!condition)throw new Exception(label); checks++; }
var io=new Bindings();var timer=new Recovered_SyncBaseTimer(io);
Check(timer.LastTickAt78==0 && timer.IntervalAt7c==1000 && timer.DirtyCount==0,"ctor fields");
timer.MarkDirtyC3b2fc(4);timer.MarkDirtyC3b2fc(-2);timer.MarkDirtyC3b2fc(4);
Check(timer.DirtyCount==2,"unique dirty keys");
timer.UpdateC3a856(999);
Check(io.Events.Count==0 && timer.DirtyCount==2 && timer.LastTickAt78==0,"below threshold");
io.BeforeNotify=()=>Check(timer.LastTickAt78==1000 && timer.DirtyCount==2,"commit before callback no incremental clear");
timer.UpdateC3a856(1000);io.BeforeNotify=null;
Check(io.Events.SequenceEqual(new[]{"map1","find1:-2","map2","end2","read7","notify-2:123","map3","find3:4","map4","end4","remove4"}),"signed order and fresh map before end");
Check(io.Removal=="0400000008000000" && timer.DirtyCount==0,"eight byte removal then clear");
timer.MarkDirtyC3b2fc(1);timer.MarkDirtyC3b2fc(2);io.ThrowKey=2;io.Events.Clear();
try{timer.UpdateC3a856(2000);throw new Exception("missing exception");}catch(ApplicationException){}
Check(timer.LastTickAt78==2000 && timer.IsDirty(1) && timer.IsDirty(2),"exception retains all dirty and committed time");
Check(io.Events.Contains("remove1") && io.Events.Last()=="remove2","notification prefix preserved");
io.ThrowKey=null;io.Events.Clear();timer.UpdateC3a856(2999);
Check(io.Events.Count==0,"failure does not imply immediate retry");
timer.UpdateC3a856(3000);Check(timer.DirtyCount==0,"next qualified tick normal clear");
var wrap=new Recovered_SyncBaseTimer(new Bindings());wrap.UpdateC3a856(uint.MaxValue-499);wrap.UpdateC3a856(500);
Check(wrap.LastTickAt78==500,"unsigned wrap exact threshold");
var boundIo=new Bindings();var bound=new Recovered_SyncBaseTimer(boundIo);bound.MarkDirtyC3b2fc(5);boundIo.BeforeNotify=()=>bound.MarkDirtyC3b2fc(9);
try{bound.UpdateC3a856(1000);throw new Exception("missing guard");}catch(InvalidOperationException){}
Check(bound.DirtyCount==1 && !bound.IsDirty(9) && bound.LastTickAt78==1000,"unsupported mutation rejected before mutation");
Console.WriteLine($"PASS {checks} checks");
sealed class Bindings:IExternal_SyncBaseBindings
{
 public List<string> Events=new();public int? ThrowKey;public Action? BeforeNotify;public string? Removal;private ulong map;
 public ulong ReadCurrentMapAt08(){map++;Events.Add($"map{map}");return map;}
 public ulong FindC3b5ae(ulong m,int key){Events.Add($"find{m}:{key}");return key==-2?7ul:0ul;}
 public ulong EndC3b5d4(ulong m){Events.Add($"end{m}");return 0;}
 public ulong ReadValueAtIteratorPlus08(ulong iterator){Events.Add($"read{iterator}");return 123;}
 public void NotifyPresentC3abd2(int key,ulong value){Events.Add($"notify{key}:{value}");BeforeNotify?.Invoke();if(ThrowKey==key)throw new ApplicationException();}
 public void NotifyRemovalC3ad04(int key,ReadOnlySpan<byte> record){Events.Add($"remove{key}");Removal=Convert.ToHexString(record);BeforeNotify?.Invoke();if(ThrowKey==key)throw new ApplicationException();}
}
