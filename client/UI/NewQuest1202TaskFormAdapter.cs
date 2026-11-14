using System.Runtime.CompilerServices;
namespace Jianxia2.Client.UI;

// Retains the existing typed model as the sole capability/lease consumer.
// The common form receives display facts, never an opaque execution token.
public sealed class NewQuest1202TaskFormAdapter:INewSourceTaskFormAdapter
{
 readonly NewQuest1202ViewModel model;
 sealed class Issued(NewQuest1202ViewIntent intent){public readonly NewQuest1202ViewIntent Intent=intent;public bool Settled;}
 readonly ConditionalWeakTable<NewSourceTaskFormSnapshot,Issued> issued=new();
 readonly List<NewSourceTaskFormSnapshot> unresolved=[];
 object owner=new();long revision;
 Action<NewQuest1202ViewIntent>? send;
 public event Action? Changed,Closed;
 public NewSourceTaskFormSnapshot? Current{get;private set;}
 public bool IsOpen=>model.IsOpen;
 public NewQuest1202TaskFormAdapter(TimeProvider? clock=null){model=new(clock);}
 public void Show(NewQuest1202ViewSnapshot snapshot,Action<NewQuest1202ViewIntent>? sink)
 {model.Close();model.Show(snapshot,sink is not null);send=sink;Project();}
 NewSourceTaskFormAction? DesiredAction=>model.Snapshot?.Phase switch
 {NewQuest1202ViewPhase.NotAccepted=>NewSourceTaskFormAction.Accept,NewQuest1202ViewPhase.Ready=>NewSourceTaskFormAction.Submit,_=>null};
 bool Allowed=>unresolved.Count==0&&(DesiredAction==NewSourceTaskFormAction.Accept?model.CanAccept:DesiredAction==NewSourceTaskFormAction.Submit&&model.CanSubmit);
 void Project()
 {
  Current=model.IsOpen?new(owner,++revision,1202,NewQuest1202ViewSource.Name,model.TargetText+(unresolved.Count>0&&!model.Pending?"\n上次操作结果未确认；只读重新核验不会解除该写入的不确定状态，不自动重试。":""),model.RewardText,model.DescriptionText,DesiredAction,Allowed,model.Pending,unresolved.Count>0&&!model.Pending):null;
  Changed?.Invoke();
 }
 public void Refresh(){if(Current is{} s&&(s.CanExecute!=Allowed||s.Waiting!=model.Pending))Project();}
 public bool IsCurrent(NewSourceTaskFormSnapshot snapshot)=>ReferenceEquals(Current,snapshot)&&model.IsOpen;
 public bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot snapshot)=>!issued.TryGetValue(snapshot,out var value)||value.Settled;
 public void Request(NewSourceTaskFormSnapshot snapshot,NewSourceTaskFormAction action)
 {
  if(!IsCurrent(snapshot)||!Allowed||action!=DesiredAction||send is not{} sink)return;
  var typed=action==NewSourceTaskFormAction.Accept?NewQuest1202ViewAction.Accept:NewQuest1202ViewAction.Submit;
  if(!model.TryIntent(model.Generation,typed,out var intent)||intent is null)return;
  issued.Add(snapshot,new(intent));unresolved.Add(snapshot);Project();sink(intent);
 }
 // Called only AFTER the existing client projection admits the correlated response.
 public void ConfirmOutcome(string token,NewQuest1202ViewAction action)
 {
  foreach(var snapshot in unresolved.ToArray())
   if(issued.TryGetValue(snapshot,out var value)&&value.Intent.OpaqueCapabilityToken==token&&value.Intent.Action==action)
   {value.Settled=true;unresolved.Remove(snapshot);}
 }
 public void SetPending(bool pending){model.SetPending(pending);Refresh();}
 public bool RequireCurrentScope(NewQuest1202ViewScope scope){if(model.MatchesScope(scope))return true;Close();return false;}
 public void Dismiss(NewSourceTaskFormSnapshot snapshot){if(IsCurrent(snapshot))Close();}
 public void Close(){bool wasOpen=model.Close();send=null;Current=null;Changed?.Invoke();if(wasOpen)Closed?.Invoke();}
 // New authenticated connection only, matching the pre-existing client ResetSession path.
 // Old issued snapshots remain unresolved; this does not manufacture their outcomes.
 public void ResetSession(){Close();model.ResetSession();owner=new();unresolved.Clear();}
}
