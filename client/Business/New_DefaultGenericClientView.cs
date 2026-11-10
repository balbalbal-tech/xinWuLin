using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewDefaultGenericClientView:Control
{
 private NewSourceTaskFormView task=null!;private NewDefaultGenericDialogueView dialogue=null!;
 private NewDefaultGenericClientCoordinator? coordinator;
 private Func<NewTalkFamilyRequest,Task>? send;private Action<string>? status;
 private bool rendering;
 internal bool IsOpen=>coordinator?.IsOpen==true;
 internal bool OutcomeUnknown=>coordinator?.OutcomeUnknown==true;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;ZIndex=1300;task=new();AddChild(task);dialogue=new();AddChild(dialogue);}
 internal void Configure(Func<NewTalkFamilyRequest,Task> sender,Func<NewTalkFamilyClientContext?> context,Func<uint,NewConfiguredEntityState?> actor,Action<string> notice)
 {send=sender;status=notice;coordinator=new(context,actor,r=>_=Send(r));coordinator.Changed+=Render;}
 internal void ConfigureTracker(Action<NewSourceTaskTrackerSnapshot,NewConfiguredEntityState> confirmed,Action<uint> completed,Action<uint> readRetired)
 {if(coordinator is null)throw new InvalidOperationException("tracker_before_coordinator");coordinator.InspectionConfirmed+=confirmed;coordinator.TrackerRetired+=completed;coordinator.TrackerReadRetired+=readRetired;}
 internal void ConfigureContinuation(Func<uint,NewConfiguredEntityState,bool> allowed,Action<uint,NewConfiguredEntityState> open)
 {if(coordinator is null)throw new InvalidOperationException("continuation_before_coordinator");coordinator.ConfigureContinuation(allowed,open);}
 internal void Bind(NewTalkFamilyBindingInput? input)=>coordinator?.Bind(input);
 internal void Activate(uint quest,NewConfiguredEntityState npc)=>coordinator?.Activate(quest,npc);
 internal void Receive(NewTalkFamilyReply reply)=>coordinator?.Receive(reply); // protocol failure propagates to Main, not resource catch
 internal void Invalidate(bool notifyServer=true)=>coordinator?.Close(notifyServer);
 private async Task Send(NewTalkFamilyRequest request)
 {
  try{if(send is null)throw new InvalidOperationException("normal_quest_sender_missing");await send(request);}
  catch(Exception error)when(error is IOException or InvalidOperationException or OperationCanceledException or System.Net.Sockets.SocketException)
  {coordinator?.SendFailed(request.RequestId);}
 }
 private void Render()
 {
  if(rendering||coordinator is null||!IsInsideTree())return;rendering=true;
  try
  {
   if(coordinator.Notice.Length>0)status?.Invoke(coordinator.Notice);
   try{task.Show(coordinator);dialogue.Show(coordinator.Dialogue,coordinator);}
   catch(NewSourceTaskFormResourceException error)
   {
    // Only typed local construction failures retain the world. Invalid source,
    // owner, root CAS or page nonce exceptions never enter this branch.
    coordinator.Close();task.Show(coordinator);dialogue.Retire();status?.Invoke("任务界面资源不可用，世界连接保留；修复后重新核验NPC："+error.Message);
   }
  }
  finally{rendering=false;}
 }
 public override void _Process(double delta)=>coordinator?.Tick();
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&IsOpen)Invalidate();}
 public override void _ExitTree(){if(coordinator is not null){coordinator.Changed-=Render;coordinator.Close(false);}}
}
