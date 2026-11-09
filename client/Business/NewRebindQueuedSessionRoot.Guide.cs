using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindQueuedSessionRoot
{
 NewRebindGuideDialogueView? guideView;long guideGeneration;bool guideOpening;
 // The caller supplies its selected NPC identity. The server authoritatively
 // checks quest/source/contact; this is not a default world Actor hook.
 internal NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcCandidatesSnapshot NpcCandidates=>coordinator.NpcCandidates;
 internal bool IsCurrent(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcCandidatesSnapshot candidates,NewRebindNpcCandidate row)=>!retired&&coordinator.IsCurrent(candidates,row);
 internal Task<bool> OpenNpcGuideAsync(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcCandidatesSnapshot candidates,NewRebindNpcCandidate row,CancellationToken stop,Func<bool>? presentationCurrent=null)
  =>OpenGuideCoreAsync((session,current)=>coordinator.BeginNpcGuideAsync(candidates,row,stop,current),presentationCurrent);
 internal Task<bool> ApproachNpcGuideAsync(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcCandidatesSnapshot candidates,NewRebindNpcCandidate row,CancellationToken stop,Func<bool>? presentationCurrent=null)
  =>OpenGuideCoreAsync((session,current)=>coordinator.ApproachNpcGuideAsync(candidates,row,stop,current),()=>!stop.IsCancellationRequested&&(presentationCurrent?.Invoke()??true));
 internal Task<bool> OpenGuideAsync(uint quest,long selectedEntity,CancellationToken stop)
  =>OpenGuideCoreAsync((session,current)=>session.BeginDialogueAsync(quest,selectedEntity,stop,current));
 async Task<bool> OpenGuideCoreAsync(Func<NewRebindTaskSessionLifetime,Func<bool>,Task<bool>> begin,Func<bool>? presentationCurrent=null)
 {
  if(guideOpening)throw new InvalidOperationException("queued_root_guide_open_pending");
  if(retired||!IsInsideTree()||IsQueuedForDeletion())return false;
  var session=coordinator.GuideSession;long generation=++guideGeneration;guideOpening=true;
  bool Current()=>GodotObject.IsInstanceValid(this)&&!retired&&!coordinator.IsRetired&&IsInsideTree()&&!IsQueuedForDeletion()&&guideGeneration==generation&&(presentationCurrent?.Invoke()??true);
  try
  {
   bool opened=await begin(session,Current);
   if(!opened||!Current())return false;
   if(guideView is null||!GodotObject.IsInstanceValid(guideView)){guideView=new(){Name="NewRebindQueuedGuideDialogue"};AddChild(guideView);}
   guideView.Bind(session,Current);return true;
  }
  catch(Exception error){Failure??=error;Retire();throw;}
  finally{guideOpening=false;}
 }
 void RetireGuideView()
 {
  guideGeneration++;
  if(guideView is not null&&GodotObject.IsInstanceValid(guideView)){guideView.Hide();guideView.QueueFree();}
  guideView=null;
 }
}
