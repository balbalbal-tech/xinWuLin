using System.Runtime.CompilerServices;
namespace Jianxia2.Client.UI;

// Retains the existing typed model as the sole capability/lease consumer.
// The common form receives display facts, never an opaque execution token.
public sealed class NewQuest1203TaskFormAdapter:INewSourceTaskFormAdapter
{
 readonly NewQuest1203ViewModel model;
 sealed class Issued(NewQuest1203ViewIntent intent){public readonly NewQuest1203ViewIntent Intent=intent;public bool Settled;}
 readonly ConditionalWeakTable<NewSourceTaskFormSnapshot,Issued> issued=new();
 readonly List<NewSourceTaskFormSnapshot> unresolved=[];
 object owner=new();long revision;
 Action<NewQuest1203ViewIntent>? send;
 public event Action? Changed,Closed;
 public NewSourceTaskFormSnapshot? Current{get;private set;}
 public bool IsOpen=>model.IsOpen;
 public NewQuest1203TaskFormAdapter(TimeProvider? clock=null){model=new(clock);}
 public void Show(NewQuest1203ViewSnapshot snapshot,Action<NewQuest1203ViewIntent>? sink)
 {model.Close();model.Show(snapshot,sink is not null);send=sink;Project();}
 NewSourceTaskFormAction? DesiredAction=>model.PrimaryAction switch
 {NewQuest1203ViewAction.Accept=>NewSourceTaskFormAction.Accept,NewQuest1203ViewAction.Explore=>NewSourceTaskFormAction.Explore,NewQuest1203ViewAction.Submit=>NewSourceTaskFormAction.Submit,_=>null};
 bool Allowed=>unresolved.Count==0&&model.CanAct;
 void Project()
 {
  Current=model.IsOpen?new(owner,++revision,1203,NewQuest1203ViewSource.Name,model.TargetText+(unresolved.Count>0&&!model.Pending?"\n上次操作结果未确认；只读重新核验不会解除该写入的不确定状态，不自动重试。":""),model.RewardText,model.DescriptionText,DesiredAction,Allowed,model.Pending,unresolved.Count>0&&!model.Pending):null;
  Changed?.Invoke();
 }
 public void Refresh(){if(Current is{} s&&(s.CanExecute!=Allowed||s.Waiting!=model.Pending||s.OutcomeUnknown!=(unresolved.Count>0&&!model.Pending)))Project();}
 public bool IsCurrent(NewSourceTaskFormSnapshot snapshot)=>ReferenceEquals(Current,snapshot)&&model.IsOpen;
 public bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot snapshot)=>!issued.TryGetValue(snapshot,out var value)||value.Settled;
 public void Request(NewSourceTaskFormSnapshot snapshot,NewSourceTaskFormAction action)
 {
  if(!IsCurrent(snapshot)||!Allowed||action!=DesiredAction||send is not{} sink)return;
  var typed=action switch{NewSourceTaskFormAction.Accept=>NewQuest1203ViewAction.Accept,NewSourceTaskFormAction.Explore=>NewQuest1203ViewAction.Explore,NewSourceTaskFormAction.Submit=>NewQuest1203ViewAction.Submit,_=>NewQuest1203ViewAction.Unknown};
  if(!model.TryIntent(model.Generation,typed,out var intent)||intent is null)return;
  issued.Add(snapshot,new(intent));unresolved.Add(snapshot);Project();sink(intent);
 }
 // Called only AFTER the original state admits the exact Confirm request/receipt
 // and this original typed model successfully accepts the resulting snapshot.
 public void ConfirmOutcome(string token,NewQuest1203ViewAction action)
 {
  foreach(var snapshot in unresolved.ToArray())
   if(issued.TryGetValue(snapshot,out var value)&&value.Intent.OpaqueCapabilityToken==token&&value.Intent.Action==action)
   {value.Settled=true;unresolved.Remove(snapshot);}
  Refresh();
 }
 public void SetPending(bool pending){model.SetPending(pending);Refresh();}
 public bool RequireCurrentScope(NewQuest1203ViewScope scope){if(model.MatchesScope(scope))return true;Close();return false;}
 public void Dismiss(NewSourceTaskFormSnapshot snapshot){if(IsCurrent(snapshot))Close();}
 public void Close(){bool wasOpen=model.Close();send=null;Current=null;Changed?.Invoke();if(wasOpen)Closed?.Invoke();}
 // Caller must honor the existing authenticated-session reset contract.
 // This adapter does not authenticate or prove that Join occurs once per connection.
 // Old issued snapshots remain unresolved; this does not manufacture their outcomes.
 public void ResetSession(){Close();model.ResetSession();owner=new();unresolved.Clear();}
}
