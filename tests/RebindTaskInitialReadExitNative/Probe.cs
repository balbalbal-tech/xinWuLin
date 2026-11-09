using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 int checks;void Check(bool ok,string name){if(!ok)throw new Exception(name);GD.Print($"PASS {++checks} {name}");}
 async Task Frame(){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 public override async void _Ready()
 {
  try
  {
   var unbound=new NewRebindSourceTaskEntry();AddChild(unbound);unbound.QueueFree();await Frame();await Frame();Check(!GodotObject.IsInstanceValid(unbound),"unbound entry exits without an adapter");
   foreach(bool fix in new[]{false,true})
   {
    var source=new Source();var a=new NewRebindTaskFormAdapter(source);var read=a.ShowAsync(1267,default);
    Control e=fix?new NewRebindSourceTaskEntry():new TaskInitialExitBaseline();AddChild(e);if(e is NewRebindSourceTaskEntry f)f.Bind(a);else ((TaskInitialExitBaseline)e).Bind(a);
    Check(a.Current is null&&!read.IsCompleted,$"{fix} initial read genuinely pending without snapshot");
    e.QueueFree();await Frame();await Frame();source.Complete();await read;
    Check(fix?a.Current is null:a.Current is not null,$"{fix} initial late success reproduces old behavior and is retired by fix");
    Check(source.Calls==1&&read.IsCompletedSuccessfully,$"{fix} exiting presentation does not cancel or duplicate read");
    var next=a.ShowAsync(1267,default);var reopened=new NewRebindSourceTaskEntry();AddChild(reopened);reopened.Bind(a);source.Complete();await next;await Frame();
    Check(a.Current is not null&&a.IsCurrent(a.Current),$"{fix} explicit later open succeeds");reopened.QueueFree();await Frame();await Frame();Check(a.Current is null,$"{fix} displayed state still retires on exit");
   }
   var shared=new Source();var adapter=new NewRebindTaskFormAdapter(shared);var first=adapter.ShowAsync(1267,default);var old=new NewRebindSourceTaskEntry();AddChild(old);old.Bind(adapter);var newer=new NewRebindSourceTaskEntry();newer.Bind(adapter);AddChild(newer);old.QueueFree();await Frame();await Frame();shared.Complete();await first;
   Check(adapter.Current is not null&&adapter.IsCurrent(adapter.Current),"old entry initial-read exit cannot retire newer registered owner");newer.QueueFree();await Frame();await Frame();
   var failureSource=new Source();var failedAdapter=new NewRebindTaskFormAdapter(failureSource);var pending=failedAdapter.ShowAsync(1267,default);var gone=new NewRebindSourceTaskEntry();AddChild(gone);gone.Bind(failedAdapter);RemoveChild(gone);gone.QueueFree();failureSource.Fail();await pending;
   Check(failedAdapter.Current is null&&failedAdapter.ReadError is null,"departed initial-read failure cannot publish an obsolete error");
   int notifications=0;failedAdapter.Changed+=()=>notifications++;failedAdapter.Dismiss(new(new object(),1,1267,"external","","",null,null,false,false,false));Check(notifications==0,"ordinary Dismiss still refuses foreign snapshot");
   GD.Print($"PASS TOTAL {checks} ACTUAL_GODOT_INITIAL_READ_EXIT_CONTROLLED_SOURCE_NOT_TLS");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 sealed class Source:INewRebindTaskReadSource
 {
  internal int Calls;TaskCompletionSource<NewRebindGuideSelectedClient.TaskSnapshot>? pending;NewRebindGuideSelectedClient.TaskSnapshot? current;long seq;
  public Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken stop){Calls++;stop.ThrowIfCancellationRequested();current=null;pending=new();return pending.Task;}
  public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot value)=>ReferenceEquals(current,value);
  internal void Complete(){var p=pending!;pending=null;p.SetResult(current=new(this,++seq,new string('a',64),Array.AsReadOnly(new[]{new NewRebindGuideTaskState(1267,new string('b',64),"Fixture",NewRebindGuidePhase.Active,0,"fixture","")})));}
  internal void Fail(){var p=pending!;pending=null;p.SetException(new IOException("fixture"));}
 }
}
