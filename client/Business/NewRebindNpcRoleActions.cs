using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Source selection only: no model, protocol send or Submit confirmation. Every
// selection retains the original negotiated snapshot and original role row.
internal sealed class NewRebindNpcRoleActions
{
 internal sealed class EntityGroup
 {
  internal EntityGroup(object owner,uint entity,IReadOnlyList<NewRebindNpcRoleCandidate> rows){Owner=owner;Entity=entity;Rows=rows;}
  internal object Owner{get;}internal uint Entity{get;}internal IReadOnlyList<NewRebindNpcRoleCandidate> Rows{get;}
 }
 internal sealed class Selection
 {
  internal Selection(object owner,NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcRolesSnapshot snapshot,NewRebindNpcRoleCandidate row){Owner=owner;Snapshot=snapshot;Row=row;}
  internal object Owner{get;}internal NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcRolesSnapshot Snapshot{get;}internal NewRebindNpcRoleCandidate Row{get;}
 }
 readonly object gate=new();readonly NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff handoff;readonly NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcRolesSnapshot snapshot;
 Selection? selected;bool retired;
 internal NewRebindNpcRoleActions(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff handoff,NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcRolesSnapshot snapshot)
 {
  this.handoff=handoff;this.snapshot=snapshot;
  if(!handoff.IsCurrent(snapshot))throw new InvalidOperationException("role_actions_stale_snapshot");
  Groups=Array.AsReadOnly(snapshot.Rows.GroupBy(row=>row.Entity.EntityId).OrderBy(group=>group.Key).Select(group=>new EntityGroup(this,group.Key,Array.AsReadOnly(group.ToArray()))).ToArray());
 }
 internal IReadOnlyList<EntityGroup> Groups{get;}
 // A render-lifetime gate only; action selection below still rejects Pending.
 internal bool IsSourceAlive(EntityGroup? group)
 {lock(gate)return !retired&&group is not null&&ReferenceEquals(group.Owner,this)&&Groups.Any(candidate=>ReferenceEquals(candidate,group))&&handoff.IsRoleSourceAlive(snapshot);}
 internal bool CanChoose(EntityGroup? group)
 {lock(gate)return IsSourceAlive(group)&&handoff.IsCurrent(snapshot);}
 internal bool TrySelect(EntityGroup? group,NewRebindNpcRoleCandidate? row,out Selection? value)
 {
  lock(gate)
  {
   value=null;
   if(retired||group is null||row is null||!ReferenceEquals(group.Owner,this)||!Groups.Any(candidate=>ReferenceEquals(candidate,group))||!group.Rows.Any(candidate=>ReferenceEquals(candidate,row))||row.Entity.EntityId!=group.Entity||!handoff.IsCurrent(snapshot,row,row.Role,row.Quest))return false;
   value=selected=new(this,snapshot,row);return true;
  }
 }
 // Selection identity for display lifetime only. Pending is not permission to send.
 internal bool IsSelectionSourceAlive(Selection? value)
 {lock(gate)return !retired&&value is not null&&ReferenceEquals(value,selected)&&ReferenceEquals(value.Owner,this)&&ReferenceEquals(value.Snapshot,snapshot)&&handoff.IsRoleSourceAlive(snapshot);}
 internal bool IsCurrent(Selection? value)
 {lock(gate)return !retired&&value is not null&&ReferenceEquals(value,selected)&&ReferenceEquals(value.Owner,this)&&ReferenceEquals(value.Snapshot,snapshot)&&handoff.IsCurrent(snapshot,value.Row,value.Row.Role,value.Row.Quest);}
 internal void Cancel(){lock(gate)selected=null;}
 internal void Retire(){lock(gate){retired=true;selected=null;}}
}
