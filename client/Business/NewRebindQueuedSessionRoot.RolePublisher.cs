using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindQueuedSessionRoot
{
 // Send authority and display lifetime are distinct: a pending ACK must not
 // detach its own confirmed dialogue, but cannot authorize a second request.
 internal Task<bool> OpenRolePublisherAsync(NewRebindNpcRoleActions actions,NewRebindNpcRoleActions.Selection selection,Func<bool> sendCurrent,Func<bool> presentationCurrent)
 {
  ArgumentNullException.ThrowIfNull(actions);ArgumentNullException.ThrowIfNull(selection);
  ArgumentNullException.ThrowIfNull(sendCurrent);ArgumentNullException.ThrowIfNull(presentationCurrent);
  if(retired||coordinator.IsRetired||!ReferenceEquals(actions,coordinator.RoleActions)||!actions.IsCurrent(selection)||selection.Row.Role!=NewRebindNpcRole.Publisher||selection.Row.Quest is not(1267 or 1268 or 1269))return Task.FromResult(false);
  bool DisplayCurrent()=>presentationCurrent()&&actions.IsSelectionSourceAlive(selection);
  return OpenGuideCoreAsync((session,current)=>session.BeginDialogueAsync(selection.Row.Quest,selection.Row.Entity.EntityId,CancellationToken.None,()=>current()&&sendCurrent()&&actions.IsCurrent(selection)),DisplayCurrent);
 }
}
