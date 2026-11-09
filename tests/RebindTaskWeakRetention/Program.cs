using System.Runtime.CompilerServices;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

static class RetentionProbe
{
 static int checks;
 static void Check(string name,bool ok){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
 static void Collect(){for(int i=0;i<3;i++){GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();}}
 public static void Main()
 {
  var old=History(false);var fixedHistory=History(true);Collect();
  Check("strong baseline retains all 512 ended request snapshots",old.References.Count(x=>x.IsAlive)==512);
  Check("weak implementation releases all 512 ended request snapshots",fixedHistory.References.All(x=>!x.IsAlive));
  GC.KeepAlive(old.Owner);GC.KeepAlive(fixedHistory.Owner);
  foreach(bool weak in new[]{false,true})
  {
   var h=new Harness(weak);h.Show(1267);var current=h.Form.Current!;var copied=current with{};
   Check($"{weak} null keeps legacy never-issued behavior",h.Form.HasDefinitiveOutcome(null!));
   Check($"{weak} record same-value clone is value equal but distinct",current.Equals(copied)&&!ReferenceEquals(current,copied));
   h.Source.Automatic=false;h.Form.Request(current,NewSourceTaskFormAction.Inspect);
   Check($"{weak} issued exact request pending",!h.Form.HasDefinitiveOutcome(current));
   Check($"{weak} equal clone retains never-issued semantics",h.Form.HasDefinitiveOutcome(copied));
   var other=new Harness(weak);other.Show(1267);
   Check($"{weak} foreign owner retains never-issued semantics",h.Form.HasDefinitiveOutcome(other.Form.Current!));
   h.Source.Complete(0,false);h.Pending.GetAwaiter().GetResult();
   Check($"{weak} completed reference is settled",h.Form.HasDefinitiveOutcome(current));
   Check($"{weak} equal clone still not-issued after completion",h.Form.HasDefinitiveOutcome(copied));
   foreach(bool failure in new[]{false,true})
   {
    var pending=PendingAfterDismiss(weak);Collect();
    Check($"{weak}/{failure} pending async retains request after dismissal",pending.Reference.IsAlive&&PendingIsUnsettled(pending));
    Finish(pending,failure);Collect();
    Check($"{weak}/{failure} finished historical request retention",pending.Reference.IsAlive!=weak);
    GC.KeepAlive(pending.Owner);
   }
   Reentrant(weak);
  }
  Console.WriteLine($"PASS TOTAL {checks} WEAK_TASK_READ_RETENTION_NO_NETWORK_OR_SAVES");
 }
 sealed record HistoryResult(Harness Owner,WeakReference[] References);
 [MethodImpl(MethodImplOptions.NoInlining)] static HistoryResult History(bool weak)
 {
  var h=new Harness(weak);h.Show(1267);var refs=new List<WeakReference>();
  for(int i=0;i<512;i++){var previous=h.Form.Current!;refs.Add(new(previous));h.Form.Request(previous,NewSourceTaskFormAction.Inspect);h.Pending.GetAwaiter().GetResult();if(!h.Form.HasDefinitiveOutcome(previous))throw new Exception("history_not_settled");}
  return new(h,refs.ToArray());
 }
 sealed record PendingResult(Harness Owner,WeakReference Reference);
 [MethodImpl(MethodImplOptions.NoInlining)] static PendingResult PendingAfterDismiss(bool weak)
 {
  var h=new Harness(weak);h.Show(1267);var previous=h.Form.Current!;h.Source.Automatic=false;h.Form.Request(previous,NewSourceTaskFormAction.Inspect);h.Form.Dismiss(h.Form.Current!);return new(h,new(previous));
 }
 [MethodImpl(MethodImplOptions.NoInlining)] static bool PendingIsUnsettled(PendingResult p)=>p.Reference.Target is NewSourceTaskFormSnapshot s&&!p.Owner.Form.HasDefinitiveOutcome(s);
 [MethodImpl(MethodImplOptions.NoInlining)] static void Finish(PendingResult p,bool failure){var old=(NewSourceTaskFormSnapshot)p.Reference.Target!;p.Owner.Source.Complete(0,failure);p.Owner.Pending.GetAwaiter().GetResult();Check($"finish/{failure} exact request settled after success or caught failure",p.Owner.Form.HasDefinitiveOutcome(old));}
 static void Reentrant(bool weak)
 {
  var h=new Harness(weak);h.Show(1267);var first=h.Form.Current!;NewSourceTaskFormSnapshot? second=null;Task? nested=null;bool entered=false;
  h.OnChanged(()=>{if(entered)return;entered=true;h.Source.Automatic=true;h.Show(1269);h.Source.Automatic=false;second=h.Form.Current!;h.Form.Request(second,NewSourceTaskFormAction.Inspect);nested=h.Pending;});
  h.Source.Automatic=false;h.Form.Request(first,NewSourceTaskFormAction.Inspect);
  Check($"{weak} existing Changed reentry admits two independent pending reads",h.Source.Count==2&&nested is{IsCompleted:false}&&!h.Pending.IsCompleted);
  Check($"{weak} both exact issued references remain unresolved",!h.Form.HasDefinitiveOutcome(first)&&!h.Form.HasDefinitiveOutcome(second!));
  h.Source.Complete(0,false);nested!.GetAwaiter().GetResult();
  Check($"{weak} finishing nested read does not settle outer",h.Form.HasDefinitiveOutcome(second!)&&!h.Form.HasDefinitiveOutcome(first));
  h.Source.Complete(1,true);h.Pending.GetAwaiter().GetResult();
  Check($"{weak} failed outer read settles only its own remaining reference",h.Form.HasDefinitiveOutcome(first)&&h.Form.HasDefinitiveOutcome(second!));
 }
 sealed class Harness
 {
  internal readonly Source Source=new();internal readonly INewSourceTaskFormAdapter Form;readonly Func<uint,Task> show;readonly Func<Task> pending;readonly Action<Action> changed;
  internal Harness(bool weak)
  {
   if(weak){var a=new NewRebindTaskFormAdapter(Source);Form=a;show=q=>a.ShowAsync(q,CancellationToken.None);pending=()=>a.Pending;changed=f=>a.Changed+=f;}
   else{var a=new StrongBaselineTaskFormAdapter(Source);Form=a;show=q=>a.ShowAsync(q,CancellationToken.None);pending=()=>a.Pending;changed=f=>a.Changed+=f;}
  }
  internal Task Pending=>pending();internal void Show(uint q)=>show(q).GetAwaiter().GetResult();internal void OnChanged(Action a)=>changed(a);
 }
 sealed class Source:INewRebindTaskReadSource
 {
  internal bool Automatic=true;readonly List<TaskCompletionSource<NewRebindGuideSelectedClient.TaskSnapshot>?> requests=[];NewRebindGuideSelectedClient.TaskSnapshot? current;long seq;
  internal int Count=>requests.Count;
  NewRebindGuideSelectedClient.TaskSnapshot Snapshot()=>current=new(this,++seq,new string('a',64),Array.AsReadOnly(new[]{new NewRebindGuideTaskState(1267,new string('b',64),"Fixture",NewRebindGuidePhase.Active,0,"fixture",""),new NewRebindGuideTaskState(1269,new string('b',64),"Fixture",NewRebindGuidePhase.NotStarted,0,"","")}));
  public Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken stop){stop.ThrowIfCancellationRequested();if(Automatic)return Task.FromResult(Snapshot());current=null;var t=new TaskCompletionSource<NewRebindGuideSelectedClient.TaskSnapshot>();requests.Add(t);return t.Task;}
  public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot value)=>ReferenceEquals(current,value);
  internal void Complete(int index,bool fail){var t=requests[index]??throw new Exception("already_completed");requests[index]=null;if(fail)t.SetException(new IOException("controlled_read_failure"));else t.SetResult(Snapshot());}
 }
}
