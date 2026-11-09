// Exact 29211d1ca view source, class name changed only for control.
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
internal sealed partial class OldDialogueView
{
 NewRebindTaskSessionLifetime? lifetime;
 internal void Bind(NewRebindTaskSessionLifetime session)
 {
  var owner=session.PresentationDialogue;
  if(controller is{} previous&&!ReferenceEquals(previous,owner)){if(lifetime is{} prior)prior.Dispose();else previous.Dispose();}
  Retire();lifetime=session;controller=owner;Refresh();
 }
 Task<bool> ConfirmBoundAsync(NewRebindDialogueDisplay display)=>lifetime is{} session
  ?session.ConfirmDialogueAsync(display,CancellationToken.None)
  :controller!.ConfirmAsync(display,CancellationToken.None);
 // Detach before awaiting. QueueFree after this completes cannot retire the
 // shared connection; destroying a still-bound view remains a session exit.
 internal async Task DismissAsync(CancellationToken stop)
 {
  var owner=controller;var session=lifetime;Retire();
  if(session is not null)await session.CloseDialogueAsync(stop);
  else if(owner is not null)await owner.CloseAsync(stop);
 }
}
