using Godot;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindQueuedSessionRoot
{
 NewRebindNpcRoleMenu? roleMenu;long roleMenuGeneration;
 // Explicit roles-v2 choices. Publisher opens the real source dialogue;
 // only Verifier1267 completion is enabled. No role is converted to a v1 row.
 internal bool OpenRoleMenu(NewRebindNpcRoleActions.EntityGroup? group)
 {
  if(group is null||retired||coordinator.IsRetired||!IsInsideTree()||IsQueuedForDeletion()||!SelectionReady.IsCompletedSuccessfully)return false;
  var actions=coordinator.RoleActions;
  // Reject an expired original source before dismissing the existing menu.
  // Pending alone must still permit explicit menu replacement: late replies
  // remain fenced by the menu generation and the original action capability.
  if(!actions.IsSourceAlive(group))return false;
  RetireRoleMenu();long generation=++roleMenuGeneration;
  var menu=new NewRebindNpcRoleMenu{Name="NewRebindRolesMenu",Position=new(32,32)};
  bool Current()=>GodotObject.IsInstanceValid(this)&&!retired&&!coordinator.IsRetired&&IsInsideTree()&&!IsQueuedForDeletion()&&roleMenuGeneration==generation&&ReferenceEquals(roleMenu,menu)&&ReferenceEquals(coordinator.RoleActions,actions);
  try
  {
   roleMenu=menu;AddChild(menu);
   menu.Bind(actions,group,coordinator.GuideSession,Current,openPublisher:null,openPublisherSource:(selection,sendCurrent,presentationCurrent)=>OpenRolePublisherAsync(actions,selection,sendCurrent,presentationCurrent));
   return true;
  }
  catch
  {
   if(ReferenceEquals(roleMenu,menu))RetireRoleMenu();
   else if(GodotObject.IsInstanceValid(menu)){menu.Retire();menu.QueueFree();}
   throw;
  }
 }
 void RetireRoleMenu()
 {
  ++roleMenuGeneration;var menu=roleMenu;roleMenu=null;
  if(menu is null||!GodotObject.IsInstanceValid(menu))return;
  try{menu.Retire();}finally{menu.QueueFree();}
 }
}
