using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Guide1206 original TaskForm/DialogueForm presentation only. Main owns the
// explicitly admitted paired binding and all lifecycle/context observations.
internal sealed partial class NewGuide1206ClientView:Control
{
 private NewSourceTaskFormView task=null!;private NewGuide1206DialogueView dialogue=null!;
 private NewGuide1206ClientCoordinator? coordinator;
 private Func<NewGuide1206Request,Task>? send;private Action<string>? status;
 private bool rendering;
 internal bool IsOpen=>coordinator?.IsOpen==true;
 internal bool OutcomeUnknown=>coordinator?.OutcomeUnknown==true;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;ZIndex=1300;task=new();AddChild(task);dialogue=new();AddChild(dialogue);}
 internal void Configure(Func<NewGuide1206Request,Task> sender,Func<NewGuide1206ClientContext?> context,Func<uint,NewConfiguredEntityState?> actor,Action<string> notice)
 {send=sender;status=notice;coordinator=new(context,actor,r=>_=Send(r));coordinator.Changed+=Render;}
 internal void ConfigureTracker(Action<NewSourceTaskTrackerSnapshot,NewConfiguredEntityState> confirmed,Action<uint> completed,Action<uint> readRetired)
 {if(coordinator is null)throw new InvalidOperationException("tracker_before_coordinator");coordinator.InspectionConfirmed+=confirmed;coordinator.TrackerRetired+=completed;coordinator.TrackerReadRetired+=readRetired;}
 internal void Bind(NewGuide1206BindingInput? input,bool explicitlyEnabled=false,string? pairedIdentity=null)=>coordinator?.Bind(input,explicitlyEnabled,pairedIdentity);
 internal void Activate(uint quest,NewConfiguredEntityState npc)=>coordinator?.Activate(quest,npc);
 internal void Receive(NewGuide1206Reply reply)=>coordinator?.Receive(reply); // protocol failure propagates to Main, not resource catch
 internal void Invalidate(bool notifyServer=true)=>coordinator?.Close(notifyServer);
 private async Task Send(NewGuide1206Request request)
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
