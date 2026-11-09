using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
internal sealed partial class NewRebindGuideDialogueView
{
 NewRebindTaskSessionLifetime? lifetime;Func<bool>? presentationCurrent;
 internal void Bind(NewRebindTaskSessionLifetime session,Func<bool>? current=null)
 {
  var owner=session.PresentationDialogue;
  if(controller is{} previous&&!ReferenceEquals(previous,owner)){if(lifetime is{} prior)prior.Dispose();else previous.Dispose();}
  Retire();lifetime=session;controller=owner;presentationCurrent=current;Refresh();
 }
 Task<bool> ConfirmBoundAsync(NewRebindDialogueDisplay display)
 {
  long own=generation;var owner=controller;var session=lifetime;
  bool Current()=>own==generation&&ReferenceEquals(controller,owner)&&ReferenceEquals(lifetime,session)&&KeepPresentationCurrent();
  if(!Current())return Task.FromResult(false);
  return session is not null?session.ConfirmDialogueAsync(display,CancellationToken.None,Current):owner!.ConfirmAsync(display,CancellationToken.None);
 }
 // Detach before awaiting. QueueFree after this completes cannot retire the
 // shared connection; destroying a still-bound view remains a session exit.
 internal async Task DismissAsync(CancellationToken stop)
 {
  if(!KeepPresentationCurrent())return;
  var owner=controller;var session=lifetime;var expected=shown;Retire();
  if(session is not null)await session.CloseDialogueAsync(expected,stop);
  else if(owner is not null)await owner.CloseAsync(stop);
 }
}
