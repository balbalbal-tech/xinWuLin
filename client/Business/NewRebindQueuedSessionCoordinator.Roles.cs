using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindQueuedSessionCoordinator
{
 // Separate negotiated mode; never reinterpret a v1 selection or create another reader.
 internal static async Task<NewRebindQueuedSessionCoordinator> SelectRolesAsync(NewRebindTaskTlsLobbyClient lobby,NewRebindTaskTlsLobbyClient.Listing listing,NewCharacterDirectoryRow character,string unifiedIdentity,string taskIdentity,string movementIdentity,string rolesIdentity,CancellationToken stop)
 {
  ArgumentNullException.ThrowIfNull(lobby);
  var handoff=await lobby.BeginQueuedRolesAsync(listing,character,unifiedIdentity,taskIdentity,movementIdentity,stop,rolesIdentity);
  return new(handoff,true,true);
 }
 internal NewRebindNpcRoleActions RoleActions
 {
  get{lock(gate){ObjectDisposedException.ThrowIf(closed!=0,this);return npcRoleActions??throw new InvalidOperationException("queued_roles_not_enabled_or_ready");}}
 }
 internal NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcRolesSnapshot NpcRoles
 {
  get{lock(gate){ObjectDisposedException.ThrowIf(closed!=0,this);if(!enableNpcRoles||npcRoleActions is null)throw new InvalidOperationException("queued_roles_not_enabled_or_ready");return handoff.NpcRoles;}}
 }
}
