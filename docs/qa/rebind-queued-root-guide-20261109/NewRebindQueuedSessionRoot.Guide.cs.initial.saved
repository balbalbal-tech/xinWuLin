using Godot;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindQueuedSessionRoot
{
 NewRebindGuideDialogueView? guideView;long guideGeneration;bool guideOpening;
 // The caller supplies its selected NPC identity. The server authoritatively
 // checks quest/source/contact; this is not a default world Actor hook.
 internal async Task<bool> OpenGuideAsync(uint quest,long selectedEntity,CancellationToken stop)
 {
  if(guideOpening)throw new InvalidOperationException("queued_root_guide_open_pending");
  if(retired||!IsInsideTree()||IsQueuedForDeletion())return false;
  var session=coordinator.GuideSession;long generation=++guideGeneration;guideOpening=true;
  bool Current()=>GodotObject.IsInstanceValid(this)&&!retired&&!coordinator.IsRetired&&IsInsideTree()&&!IsQueuedForDeletion()&&guideGeneration==generation;
  try
  {
   bool opened=await session.BeginDialogueAsync(quest,selectedEntity,stop,Current);
   if(!opened||!Current())return false;
   if(guideView is null||!GodotObject.IsInstanceValid(guideView)){guideView=new(){Name="NewRebindQueuedGuideDialogue"};AddChild(guideView);}
   guideView.Bind(session);return true;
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
