using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindQueuedSessionRoot
{
 // Explicit roles-v2 selection. The existing root remains the sole Pump owner.
 // This does not mount Actors or a role menu, authenticate, or create another session.
 internal static async Task<NewRebindQueuedSessionRoot> SelectRolesAsync(NewRebindTaskTlsLobbyClient lobby,NewRebindTaskTlsLobbyClient.Listing listing,NewCharacterDirectoryRow character,string unifiedIdentity,string taskIdentity,string movementIdentity,string rolesIdentity,CancellationToken stop,bool showTaskSelector=false)
 {
  var owner=await NewRebindQueuedSessionCoordinator.SelectRolesAsync(lobby,listing,character,unifiedIdentity,taskIdentity,movementIdentity,rolesIdentity,stop);
  return new(){coordinator=owner,showTaskSelector=showTaskSelector};
 }
 internal NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcRolesSnapshot NpcRoles=>coordinator.NpcRoles;
 internal NewRebindNpcRoleActions RoleActions=>coordinator.RoleActions;
}
