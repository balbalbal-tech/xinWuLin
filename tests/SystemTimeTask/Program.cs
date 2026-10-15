using System.Text;
using Jianxia2.Server.GS.SystemTimeTask;
using Recovered.GS.Configuration;
int checks = 0;
void Check(bool value) { if (!value) throw new Exception($"check {checks + 1}"); ++checks; }
void Throws<T>(Action action) where T : Exception { try { action(); } catch (T) { ++checks; return; } throw new Exception("missing rejection"); }
KTabFile Table(string value) => new(Encoding.ASCII.GetBytes(value), Recovered_TableInputForm.ConfirmedPlainBytes);
var calls = new Calls(); var owner = new Recovered_SystemTimeTask(calls);
Check(owner.Inspect() == (-1,-1,0));
Throws<InvalidOperationException>(() => owner.AdvanceAtD5f93a(14,1));
owner.LoadConfirmedPlainFile(Path.Combine(AppContext.BaseDirectory,"Resources/systemtimetask.txt"));
Check(owner.Count > 50);
Check(owner.AdvanceAtD5f93a(14,1) == 1);
Check(calls.Rows[^1] < 30 && owner.Inspect() == (14,1,1));
Check(owner.AdvanceAtD5f93a(14,2) == 1 && owner.Inspect() == (14,1,0));
Check(calls.Rows[^2] < calls.Rows[^1]);
Check(owner.AdvanceAtD5f93a(14,2) == 0 && owner.Inspect() == (14,2,0));
Check(calls.Frames == 2 && calls.Executions == 2);
owner.Load(Table("HOUR\tMIN\tSCRIPT\n0\t0\t/a.lua\n0\t0\t/b.lua\n0\t2\t/c.lua\n"));
calls.Fail = true;
Throws<NotSupportedException>(() => owner.AdvanceAtD5f93a(0,0));
Check(owner.Inspect() == (0,0,2));
int row = calls.Rows[^1]; calls.Fail = false;
Check(owner.AdvanceAtD5f93a(0,0) == 1 && calls.Rows[^1] == row);
Check(owner.AdvanceAtD5f93a(0,3) == 1 && owner.Inspect() == (0,0,0));
Check(owner.AdvanceAtD5f93a(0,3) == 0 && owner.Inspect() == (0,1,0));
Check(owner.AdvanceAtD5f93a(0,3) == 1 && owner.Inspect() == (0,2,0));
Check(owner.AdvanceAtD5f93a(0,1) == 0 && owner.Inspect() == (-2,-1,0) && calls.Regressions == 1);
Check(owner.AdvanceAtD5f93a(0,1) == 0 && owner.Inspect() == (0,1,0));
Check(owner.AdvanceAtD5f93a(1,1) == 0 && owner.Inspect() == (0,1,0)); // exact same-minute source branch
Throws<ArgumentOutOfRangeException>(() => owner.AdvanceAtD5f93a(24,0));
Throws<FileNotFoundException>(() => owner.LoadConfirmedPlainFile(Path.Combine(AppContext.BaseDirectory,"missing")));
Check(owner.Count == 0 && owner.Inspect() == (-1,-1,0));
Throws<InvalidOperationException>(() => owner.AdvanceAtD5f93a(0,0));
Console.WriteLine($"PASS {checks} checks");
sealed class Calls : IExternal_SystemTimeTaskCalls
{
 public int Frames, Executions, Regressions; public bool Fail; public List<short> Rows = new();
 public uint ReadFreshFrame() => (uint)++Frames;
 public void LogDispatch(Recovered_SystemTimeEntry item,uint frame) { if(frame!=(uint)Frames)throw new Exception("frame");Rows.Add(item.SourceRow); }
 public void Execute7eda68(uint id,string function,ReadOnlyMemory<byte> empty,int ecx) { if(Fail)throw new NotSupportedException("actual executor unavailable");if(function!="main"||ecx!=-1||!empty.IsEmpty)throw new Exception("ABI");++Executions; }
 public void LogClockRegression(int ph,int pm,int h,int m) => ++Regressions;
 public void LogLoaded(int actual,int rows) { if(actual!=rows)throw new Exception("rows"); }
}
