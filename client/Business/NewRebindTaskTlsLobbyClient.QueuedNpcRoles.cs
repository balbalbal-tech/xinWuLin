using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindTaskTlsLobbyClient
{
 internal sealed partial class QueuedUnifiedHandoff
 {
  internal sealed class NpcRolesSnapshot
  {
   internal NpcRolesSnapshot(object owner,NewRebindNpcRoles value){Owner=owner;Character=value.CharacterId;Connection=value.Connection;Map=value.Map;Epoch=value.Epoch;Identity=value.Identity;Rows=Array.AsReadOnly(value.Rows.Select(row=>row with{Entity=row.Entity with{}}).ToArray());}
   internal object Owner{get;}internal string Character{get;}internal long Connection{get;}internal uint Map{get;}internal long Epoch{get;}internal string Identity{get;}internal IReadOnlyList<NewRebindNpcRoleCandidate> Rows{get;}
  }
  internal NewRebindNpcRoleActions CreateRoleActions()=>new(this,NpcRoles);
  NpcRolesSnapshot? npcRoles;bool npcRoleSourceRetired;
  // Display provenance only. Pending is intentionally not a send permission.
  internal bool IsRoleSourceAlive(NpcRolesSnapshot? value)
  {
   lock(stateGate)
   {
    if(value is null||!ReferenceEquals(value,npcRoles)||!ReferenceEquals(value.Owner,this)||npcRoleSourceRetired)return false;
    try
    {
     bool valid=closed==0&&snapshot is not null&&ReferenceEquals(snapshot.Owner,this)&&active()&&connection.Connected&&connection.IsReceiveGeneration(generation)&&value.Character==snapshot.CharacterId&&value.Connection==snapshot.Connection&&value.Map==snapshot.Map&&value.Epoch==snapshot.Epoch;
     if(!valid)npcRoleSourceRetired=true;
     return valid;
    }
    catch{npcRoleSourceRetired=true;throw;}
   }
  }
  internal NpcRolesSnapshot NpcRoles{get{lock(stateGate){if(npcRoles is null||!IsCurrent(npcRoles))throw new InvalidOperationException("queued_npc_roles_not_current");return npcRoles;}}}
  internal bool IsCurrent(NpcRolesSnapshot? value)
  {lock(stateGate)return IsRoleSourceAlive(value)&&pending is null;}
  internal bool IsCurrent(NpcRolesSnapshot? value,NewRebindNpcRoleCandidate? row,NewRebindNpcRole requiredRole,uint quest)
  {lock(stateGate)return value is not null&&row is not null&&IsCurrent(value)&&row.Role==requiredRole&&row.Quest==quest&&value.Rows.Any(candidate=>ReferenceEquals(candidate,row));}
  void ReceiveNpcRolesReady(Packet packet)
  {
   if(!selected.Roles||selected.NpcIdentity is null||packet.Opcode!=NewRebindNpcCandidatesProtocol.Ready||npcRoles is not null)throw new InvalidDataException("queued_npc_roles_unnegotiated_or_duplicate");
   var value=NewRebindNpcRolesProtocol.Decode(packet.Payload);var state=movementReady!.State!;
   if(value.Identity!=selected.NpcIdentity||value.SelectionId!=selected.Reply.SelectionId||value.CharacterId!=state.CharacterId||value.Connection!=state.Connection||value.Map!=state.Map||value.Epoch!=state.Epoch||value.StoreRevision!=state.StoreRevision||value.RootSha256!=state.RootSha256||!active())throw new InvalidDataException("queued_npc_roles_ready_scope");
   npcRoles=new(this,value);CompleteReady(state);
  }
 }
}
