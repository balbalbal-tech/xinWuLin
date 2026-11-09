using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
static class CancelledOpenProbe
{
 static int checks;
 static void Check(string n,bool v){if(!v)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
 static bool Cancelled(Action action){try{action();return false;}catch(OperationCanceledException){return true;}}
 public static void Main()
 {
  using var token=new CancellationTokenSource();token.Cancel();
  foreach(bool fixedCode in new[]{false,true})
  {
   var first=new Harness(fixedCode);bool firstCancelled=Cancelled(()=>first.Show(1267,token.Token));
   Check($"{fixedCode} first precancel exact behavior",firstCancelled==fixedCode&&first.Form.Current is null);
   Check($"{fixedCode} first precancel UI notification and false reconnect error",fixedCode?first.Changes==0&&first.Error is null:first.Changes==1&&first.Error is not null);
   Check($"{fixedCode} first precancel source entry count",first.Source.Calls==(fixedCode?0:1));
   var h=new Harness(fixedCode);h.Show(1267,CancellationToken.None);var previous=h.Form.Current!;int changes=h.Changes,calls=h.Source.Calls;
   bool cancelled=Cancelled(()=>h.Show(1269,token.Token));
   Check($"{fixedCode} cancelled switch outcome",cancelled==fixedCode);
   Check($"{fixedCode} cancelled switch preserves existing exact display only after fix",fixedCode?ReferenceEquals(previous,h.Form.Current)&&h.Form.IsCurrent(previous):h.Form.Current is null);
   Check($"{fixedCode} cancelled switch never calls source after fix",h.Source.Calls==calls+(fixedCode?0:1));
   Check($"{fixedCode} cancelled switch avoids Waiting and reconnect error after fix",fixedCode?h.Changes==changes&&h.Error is null:h.Changes==changes+2&&h.Error is not null);
   Check($"{fixedCode} cancelled switch does not leave pending task",h.Pending.IsCompleted);
   h.Show(1269,CancellationToken.None);Check($"{fixedCode} explicit later selection succeeds",h.Form.Current is{QuestId:1269} selected&&h.Form.IsCurrent(selected)&&h.Error is null);
   bool badQuest=false;try{h.Show(0,token.Token);}catch(ArgumentOutOfRangeException){badQuest=true;}Check($"{fixedCode} invalid quest keeps existing validation precedence",badQuest);
   h.Source.Delay=true;var pending=h.BeginShow(1267,CancellationToken.None);var waiting=h.Form.Current;
   bool busy=false;try{h.Show(1269,token.Token);}catch(InvalidOperationException e)when(e.Message=="task_read_pending"){busy=true;}
   Check($"{fixedCode} existing pending request keeps priority over cancellation",busy&&!pending.IsCompleted&&ReferenceEquals(waiting,h.Form.Current));
   h.Source.Complete();pending.GetAwaiter().GetResult();Check($"{fixedCode} refused second call leaves first intact",h.Form.Current is{QuestId:1267} result&&h.Form.IsCurrent(result));
  }
  Console.WriteLine($"PASS TOTAL {checks} CANCELLED_TASK_OPEN_STATE_NO_NETWORK_OR_SAVES");
 }
 sealed class Harness
 {
  internal readonly Source Source=new();internal readonly INewSourceTaskFormAdapter Form;readonly Func<uint,CancellationToken,Task> show;readonly Func<Task> pending;readonly Func<string?> error;internal int Changes;
  internal Harness(bool fix){if(fix){var a=new NewRebindTaskFormAdapter(Source);Form=a;show=a.ShowAsync;pending=()=>a.Pending;error=()=>a.ReadError;a.Changed+=()=>Changes++;}else{var a=new CancelledOpenBaseline(Source);Form=a;show=a.ShowAsync;pending=()=>a.Pending;error=()=>a.ReadError;a.Changed+=()=>Changes++;}}
  internal Task Pending=>pending();internal string? Error=>error();internal Task BeginShow(uint q,CancellationToken c)=>show(q,c);internal void Show(uint q,CancellationToken c)=>show(q,c).GetAwaiter().GetResult();
 }
 sealed class Source:INewRebindTaskReadSource
 {
  internal int Calls;internal bool Delay;TaskCompletionSource<NewRebindGuideSelectedClient.TaskSnapshot>? pending;NewRebindGuideSelectedClient.TaskSnapshot? current;long seq;
  NewRebindGuideSelectedClient.TaskSnapshot Snapshot()=>current=new(this,++seq,new string('a',64),Array.AsReadOnly(new[]{new NewRebindGuideTaskState(1267,new string('b',64),"Fixture",NewRebindGuidePhase.Active,0,"fixture",""),new NewRebindGuideTaskState(1269,new string('b',64),"Fixture",NewRebindGuidePhase.NotStarted,0,"","")}));
  public Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken stop){Calls++;stop.ThrowIfCancellationRequested();if(!Delay)return Task.FromResult(Snapshot());current=null;pending=new();return pending.Task;}
  public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot value)=>ReferenceEquals(current,value);
  internal void Complete(){var p=pending!;pending=null;p.SetResult(Snapshot());}
 }
}
