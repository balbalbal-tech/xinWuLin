using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 int checks;
 void Check(bool ok,string name){if(!ok)throw new Exception(name);GD.Print($"PASS {++checks} {name}");}
 async Task Frame(){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 IEnumerable<Node> Desc(Node n){foreach(var c in n.GetChildren()){yield return c;foreach(var d in Desc(c))yield return d;}}
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.ContentScaleSize=new(1280,720);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;GetTree().Root.Size=new(1280,720);await Frame();
   foreach(bool fix in new[]{false,true})
   {
    var source=new Source();var a=new NewRebindTaskFormAdapter(source);await a.ShowAsync(1267,default);
    Control e=fix?new NewRebindSourceTaskEntry():new TaskExitBaseline();AddChild(e);if(e is NewRebindSourceTaskEntry f)f.Bind(a);else ((TaskExitBaseline)e).Bind(a);await Frame();
    var view=Desc(e).OfType<NewSourceTaskFormView>().Single();Check(view.IsOpen&&Desc(e).OfType<Button>().Any(b=>b.Name=="NewSourceTaskAction"&&b.IsVisibleInTree()&&!b.Disabled),$"{fix} real original form and inspect enabled");
    source.Delay=true;var issued=a.Current!;a.Request(issued,NewSourceTaskFormAction.Inspect);await Frame();await Frame();
    Check(!view.IsOpen&&!a.Pending.IsCompleted,$"{fix} real form retires stale facts while read pending");
    RemoveChild(e);Check(fix?a.Current is null:a.Current is not null,$"{fix} exit generation differs from baseline");e.QueueFree();source.Complete();await a.Pending;
    Check(fix?a.Current is null:a.Current is not null,$"{fix} late read cannot revive departed fixed entry");Check(a.HasDefinitiveOutcome(issued),$"{fix} read still settles without cancellation");
    source.Delay=false;await a.ShowAsync(1267,default);var reopened=new NewRebindSourceTaskEntry();reopened.Bind(a);AddChild(reopened);await Frame();Check(Desc(reopened).OfType<NewSourceTaskFormView>().Single().IsOpen,$"{fix} legitimate later open succeeds");reopened.QueueFree();await Frame();await Frame();
   }
   var shared=new Source();var adapter=new NewRebindTaskFormAdapter(shared);await adapter.ShowAsync(1267,default);
   var old=new NewRebindSourceTaskEntry();AddChild(old);old.Bind(adapter);var newer=new NewRebindSourceTaskEntry();AddChild(newer);newer.Bind(adapter);await Frame();var current=adapter.Current;
   var oldView=Desc(old).OfType<NewSourceTaskFormView>().Single();Check(!oldView.IsOpen,"handoff retires old surface without dismissing shared display");
   oldView._UnhandledKeyInput(new InputEventKey{Pressed=true,Keycode=Key.Escape});Check(ReferenceEquals(current,adapter.Current),"obsolete entry Escape cannot dismiss current owner");
   old.QueueFree();await Frame();await Frame();Check(ReferenceEquals(current,adapter.Current)&&adapter.IsCurrent(current!),"old QueueFree cannot dismiss new owner exact snapshot");
   shared.Delay=true;adapter.Request(current!,NewSourceTaskFormAction.Inspect);await Frame();newer.QueueFree();await Frame();await Frame();Check(adapter.Current is null,"current owner QueueFree retires pending display");shared.Complete();await adapter.Pending;Check(adapter.Current is null,"shared-owner late read stays retired");
   shared.Delay=false;await adapter.ShowAsync(1267,default);
   var first=new NewRebindSourceTaskEntry();AddChild(first);first.Bind(adapter);var detached=new NewRebindSourceTaskEntry();detached.Bind(adapter);current=adapter.Current;
   RemoveChild(first);first._ExitTree();Check(ReferenceEquals(current,adapter.Current),"repeated old exit preserves later pre-tree owner");first.QueueFree();AddChild(detached);await Frame();Check(Desc(detached).OfType<NewSourceTaskFormView>().Single().IsOpen,"latest pre-tree owner mounts authoritative state");
   RemoveChild(detached);Check(adapter.Current is null,"latest owner exit dismisses its exact display");
   await adapter.ShowAsync(1267,default);var final=new NewRebindSourceTaskEntry();final.Bind(adapter);AddChild(final);current=adapter.Current;detached._ExitTree();Check(ReferenceEquals(current,adapter.Current),"already exited owner cannot clear newer registration");detached.QueueFree();final.QueueFree();await Frame();await Frame();
   GD.Print($"PASS TOTAL {checks} ACTUAL_GODOT_ENTRY_EXIT_CONTROLLED_READ_SOURCE_NOT_TLS");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 sealed class Source:INewRebindTaskReadSource
 {
  internal bool Delay;TaskCompletionSource<NewRebindGuideSelectedClient.TaskSnapshot>? pending;NewRebindGuideSelectedClient.TaskSnapshot? current;long seq;
  NewRebindGuideSelectedClient.TaskSnapshot Snapshot()=>current=new(this,++seq,new string('a',64),Array.AsReadOnly(new[]{new NewRebindGuideTaskState(1267,new string('b',64),"Fixture",NewRebindGuidePhase.Active,0,"fixture","")}));
  public Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken stop){stop.ThrowIfCancellationRequested();if(!Delay)return Task.FromResult(Snapshot());current=null;pending=new();return pending.Task;}
  public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot value)=>ReferenceEquals(current,value);
  internal void Complete(){var p=pending!;pending=null;p.SetResult(Snapshot());}
 }
}
