using System.Runtime.CompilerServices;
namespace Jianxia2.Client.UI;

// Retains the existing typed model as the sole capability/lease consumer.
// The common form receives display facts, never an opaque execution token.
public sealed class NewQuest1201TaskFormAdapter:INewSourceTaskFormAdapter
{
 readonly NewQuest1201ViewModel model;
 sealed class Issued(NewQuest1201ViewIntent intent){public readonly NewQuest1201ViewIntent Intent=intent;public bool Settled;}
 readonly ConditionalWeakTable<NewSourceTaskFormSnapshot,Issued> issued=new();
 readonly List<NewSourceTaskFormSnapshot> unresolved=[];
 sealed class Acknowledgement {public bool Settled;}
 readonly ConditionalWeakTable<object,Acknowledgement> acknowledgements=new();
 readonly HashSet<object> pendingAcknowledgements=new(ReferenceEqualityComparer.Instance);
 object owner=new();long revision;
 Action<NewQuest1201ViewIntent>? send;
 public event Action? Changed,Closed;
 public NewSourceTaskFormSnapshot? Current{get;private set;}
 public bool IsOpen=>model.IsOpen;
 public NewQuest1201TaskFormAdapter(TimeProvider? clock=null){model=new(clock);}
 public void Show(NewQuest1201ViewSnapshot snapshot,Action<NewQuest1201ViewIntent>? sink)
 {model.Close();model.Show(snapshot,sink is not null);send=sink;Project();}
 NewSourceTaskFormAction? DesiredAction=>model.Snapshot?.Phase switch
 {NewQuest1201ViewPhase.NotAccepted=>NewSourceTaskFormAction.Accept,NewQuest1201ViewPhase.Active=>NewSourceTaskFormAction.BeginTalk,NewQuest1201ViewPhase.Ready=>NewSourceTaskFormAction.Submit,_=>null};
 bool Unknown=>unresolved.Any(s=>issued.TryGetValue(s,out var value)&&value.Intent.Action!=NewQuest1201ViewAction.BeginTalk)||pendingAcknowledgements.Count>0;
 bool Allowed=>!Unknown&&(DesiredAction==NewSourceTaskFormAction.Accept?model.CanAccept:DesiredAction==NewSourceTaskFormAction.BeginTalk?model.CanBeginTalk:DesiredAction==NewSourceTaskFormAction.Submit&&model.CanSubmit);
 void Project()
 {
  Current=model.IsOpen?new(owner,++revision,1201,NewQuest1201ViewSource.Name,model.TargetText+(Unknown&&!model.Pending?"\n上次操作结果未确认；只读重新核验不会解除该写入的不确定状态，不自动重试。":""),model.RewardText,model.DescriptionText,DesiredAction,Allowed,model.Pending,Unknown&&!model.Pending):null;
  Changed?.Invoke();
 }
 public void Refresh(){if(Current is{} s&&(s.CanExecute!=Allowed||s.Waiting!=model.Pending||s.OutcomeUnknown!=(Unknown&&!model.Pending)))Project();}
 public bool IsCurrent(NewSourceTaskFormSnapshot snapshot)=>ReferenceEquals(Current,snapshot)&&model.IsOpen;
 public bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot snapshot)=>!issued.TryGetValue(snapshot,out var value)||value.Settled;
 public void Request(NewSourceTaskFormSnapshot snapshot,NewSourceTaskFormAction action)
 {
  if(!IsCurrent(snapshot)||!Allowed||action!=DesiredAction||send is not{} sink)return;
  var typed=action switch{NewSourceTaskFormAction.Accept=>NewQuest1201ViewAction.Accept,NewSourceTaskFormAction.BeginTalk=>NewQuest1201ViewAction.BeginTalk,_=>NewQuest1201ViewAction.Submit};
  if(!model.TryIntent(model.Generation,typed,out var intent)||intent is null)return;
  issued.Add(snapshot,new(intent));unresolved.Add(snapshot);Project();sink(intent);
 }
 // Called only AFTER the original client correlation and typed model validate the committed response.
 public void ConfirmOutcome(string token,NewQuest1201ViewAction action)
 {
  foreach(var snapshot in unresolved.ToArray())
   if(issued.TryGetValue(snapshot,out var value)&&value.Intent.OpaqueCapabilityToken==token&&value.Intent.Action==action&&action is NewQuest1201ViewAction.Accept or NewQuest1201ViewAction.Submit)
   {value.Settled=true;unresolved.Remove(snapshot);}
  Refresh();
 }
 // BeginTalk requests a page only. Reading/retiring a page is not Talk completion.
 public void ConfirmRead(string token)
 {
  foreach(var snapshot in unresolved.ToArray())
   if(issued.TryGetValue(snapshot,out var value)&&value.Intent.Action==NewQuest1201ViewAction.BeginTalk&&value.Intent.OpaqueCapabilityToken==token)
   {value.Settled=true;unresolved.Remove(snapshot);}
 }
 public bool TrackAcknowledgement(object request)
 {
  ArgumentNullException.ThrowIfNull(request);
  if(Unknown||acknowledgements.TryGetValue(request,out _))return false;
  acknowledgements.Add(request,new());pendingAcknowledgements.Add(request);Refresh();return true;
 }
 public void ConfirmAcknowledgement(object request)
 {
  if(pendingAcknowledgements.Remove(request)&&acknowledgements.TryGetValue(request,out var value))value.Settled=true;
  Refresh();
 }
 public bool HasAcknowledgementOutcome(object request)=>acknowledgements.TryGetValue(request,out var value)&&value.Settled;
 void RetirePageReads()
 {
  foreach(var snapshot in unresolved.ToArray())
   if(issued.TryGetValue(snapshot,out var value)&&value.Intent.Action==NewQuest1201ViewAction.BeginTalk)
   {value.Settled=true;unresolved.Remove(snapshot);}
 }
 public void SetPending(bool pending){model.SetPending(pending);Refresh();}
 public bool RequireCurrentScope(NewQuest1201ViewScope scope){if(model.MatchesScope(scope))return true;Close();return false;}
 public void Dismiss(NewSourceTaskFormSnapshot snapshot){if(IsCurrent(snapshot))Close();}
 public void Close(){RetirePageReads();bool wasOpen=model.Close();send=null;Current=null;Changed?.Invoke();if(wasOpen)Closed?.Invoke();}
 // New authenticated connection only, matching the pre-existing client ResetSession path.
 // Old issued snapshots remain unresolved; this does not manufacture their outcomes.
 public void ResetSession(){Close();model.ResetSession();owner=new();unresolved.Clear();pendingAcknowledgements.Clear();}
}
