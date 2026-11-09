using Godot;using Jianxia2.Client.Business;using Jianxia2.Client.UI;using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 int checks;void Check(bool b,string n){if(!b)throw new Exception(n);GD.Print($"PASS {++checks} {n}");}
 async Task Frame(){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 public override async void _Ready()
 {
  try
  {
   foreach(bool fix in new[]{false,true})
   {
    var x=new Exchange();using var life=new NewRebindTaskSessionLifetime(x);await life.BeginDialogueAsync(1267,1,default);var a=life.Dialogue!;
    Control view=fix?new NewRebindGuideDialogueView():new OldDialogueView();AddChild(view);if(view is NewRebindGuideDialogueView f)f.Bind(life);else ((OldDialogueView)view).Bind(life);await Frame();
    Check(view.GetChildCount()>0,$"{fix} actual DialogueForm mounted");x.Hold=true;var ack=life.ConfirmDialogueAsync(a,default);var beginB=life.BeginDialogueAsync(1267,1,default);
    var close=view is NewRebindGuideDialogueView fixedView?fixedView.DismissAsync(default):((OldDialogueView)view).DismissAsync(default);x.FinishAck();await ack;await beginB;await close;
    Check(fix?life.Dialogue is not null:life.Dialogue is null,$"{fix} old queued dismissal must not close new same-quest dialogue");
    Check(x.Events.SequenceEqual(fix?new[]{"Begin","ACK","Cancel","Begin"}:new[]{"Begin","ACK","Cancel","Begin","Cancel"}),$"{fix} exact baseline/fixed wire-intent sequence");
    Check(x.Disposes==0,$"{fix} queued stale close leaves transport owned");view.QueueFree();await Frame();
   }
   var same=new Exchange();using var sameLife=new NewRebindTaskSessionLifetime(same);await sameLife.BeginDialogueAsync(1267,1,default);var first=sameLife.Dialogue!;var sameView=new NewRebindGuideDialogueView();AddChild(sameView);sameView.Bind(sameLife);same.Hold=true;var confirming=sameLife.ConfirmDialogueAsync(first,default);var closing=sameView.DismissAsync(default);same.FinishAck();await confirming;await closing;
   Check(sameLife.Dialogue is null&&same.Events.SequenceEqual(new[]{"Begin","ACK","Cancel"}),"same conversation queued close survives page revision change");Check(same.Disposes==0,"same-conversation close does not dispose transport");await sameView.DismissAsync(default);Check(same.Events.Count==3,"repeated detached close sends no request");sameView.QueueFree();await Frame();
   await sameLife.BeginDialogueAsync(1267,1,default);var next=sameLife.Dialogue!;Check(!ReferenceEquals(first.Conversation,next.Conversation),"same quest new Begin receives new identity");await sameLife.CloseDialogueAsync(first,default);Check(ReferenceEquals(next,sameLife.Dialogue),"stale conversation cannot close later Begin");
   var foreign=new Exchange();using var foreignLife=new NewRebindTaskSessionLifetime(foreign);await foreignLife.BeginDialogueAsync(1267,1,default);await sameLife.CloseDialogueAsync(foreignLife.Dialogue,default);await sameLife.CloseDialogueAsync(null,default);Check(ReferenceEquals(next,sameLife.Dialogue),"foreign or null intent never becomes unconditional close");
   same.Hold=false;await sameLife.ConfirmDialogueAsync(next,default);var page=sameLife.Dialogue!;Check(ReferenceEquals(next.Conversation,page.Conversation)&&next.Revision!=page.Revision,"page advance preserves conversation identity");await sameLife.ConfirmDialogueAsync(page,default);Check(sameLife.Dialogue?.Step==NewRebindDialogueStep.Accept&&ReferenceEquals(next.Conversation,sameLife.Dialogue.Conversation),"accept confirmation page preserves conversation identity");await sameLife.CloseDialogueAsync(next,default);Check(sameLife.Dialogue is null,"old page within same conversation can close accept page");
   GD.Print($"PASS TOTAL {checks} ACTUAL_GODOT_DIALOGUE_DISMISS_CONTROLLED_EXCHANGE_NOT_TLS");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 sealed class Exchange:INewRebindGuideExchange
 {
  internal List<string> Events=[];internal int Disposes;internal bool Hold;TaskCompletionSource<NewRebindGuideReply>? ack;long seq;
  public NewRebindGuideObservation Current{get;private set;}=new(0,1,new string('a',64));
  NewRebindGuideReply Reply(NewRebindGuideCode c){Current=new(++seq,1,new string('a',64));return new(1,"fixture","fixture","fixture",seq,c,1,Current.RootSha256,c==NewRebindGuideCode.Pages?[new(1,1,"page one",new string('b',64)),new(1,2,"page two",new string('c',64))]:[]);}
  public Task<NewRebindGuideReply> BeginBoundAsync(uint q,long e,long expected,CancellationToken c){Events.Add("Begin");return Task.FromResult(Reply(NewRebindGuideCode.Pages));}
  public Task<NewRebindGuideReply> CancelBoundAsync(long e,CancellationToken c){Events.Add("Cancel");return Task.FromResult(Reply(NewRebindGuideCode.Cancelled));}
  public Task<NewRebindGuideReply> AcknowledgeBoundAsync(int p,long e,CancellationToken c){Events.Add("ACK");if(Hold){ack=new();return ack.Task;}return Task.FromResult(Reply(NewRebindGuideCode.Acknowledged));}
  internal void FinishAck(){var p=ack!;ack=null;p.SetResult(Reply(NewRebindGuideCode.Acknowledged));}
  public Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken c)=>throw new Exception("no read expected");
  public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot s)=>false;
  public Task<NewRebindGuideReply> AcceptBoundAsync(uint q,long e,CancellationToken c)=>throw new Exception("no Accept allowed");
  public Task<NewRebindGuideReply> RestoreBoundAsync(long e,CancellationToken c)=>throw new Exception("no Restore allowed");
  public void Dispose()=>Disposes++;
 }
}
