namespace Jianxia2.Client.Business;
// Presentation capability only: no implied dialogue, mutation or transport access.
internal interface INewRebindTaskPresentation
{
 NewRebindTaskFormAdapter Tasks{get;}
 Task ShowTasksAsync(uint quest,CancellationToken stop,Func<bool>? presentationCurrent=null);
}
