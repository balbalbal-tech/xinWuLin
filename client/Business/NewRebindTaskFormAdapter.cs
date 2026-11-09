using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Optional readonly presentation bridge. A phase is never an action capability.
internal sealed class NewRebindTaskFormAdapter(INewRebindTaskReadSource client):INewSourceTaskFormAdapter
{
 readonly System.Runtime.CompilerServices.ConditionalWeakTable<NewSourceTaskFormSnapshot,object> issuedReads=new();
 readonly System.Runtime.CompilerServices.ConditionalWeakTable<NewSourceTaskFormSnapshot,object> settled=new();
 NewRebindGuideSelectedClient.TaskSnapshot? facts;long generation,display;uint quest;
 public NewSourceTaskFormSnapshot? Current{get;private set;}
 internal Task Pending{get;private set;}=Task.CompletedTask;
 internal event Action? Changed;
 internal string? ReadError{get;private set;}
 internal Task ShowAsync(uint questId,CancellationToken stop)
 {
  if(questId is <1267 or >1269)throw new ArgumentOutOfRangeException(nameof(questId));
  if(!Pending.IsCompleted)throw new InvalidOperationException("task_read_pending");
  stop.ThrowIfCancellationRequested();
  quest=questId;generation++;return Pending=Refresh(null,generation,stop);
 }
 public bool IsCurrent(NewSourceTaskFormSnapshot value)=>ReferenceEquals(Current,value)&&facts is not null&&client.IsCurrent(facts);
 public bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot value)=>value is null||settled.TryGetValue(value,out _)||!issuedReads.TryGetValue(value,out _);
 public void Request(NewSourceTaskFormSnapshot value,NewSourceTaskFormAction action)
 {
  if(action!=NewSourceTaskFormAction.Inspect||!IsCurrent(value)||!value.CanExecute||!Pending.IsCompleted)throw new InvalidOperationException("task_read_not_current");
  issuedReads.GetValue(value,static _=>new object());Pending=Refresh(value,generation,CancellationToken.None);
 }
 public void Dismiss(NewSourceTaskFormSnapshot value){if(!ReferenceEquals(Current,value))return;RetirePresentation();}
 internal void RetirePresentation(){generation++;Current=null;Changed?.Invoke();}
 async Task Refresh(NewSourceTaskFormSnapshot? issued,long own,CancellationToken stop)
 {
  if(Current is{} old){Current=old with{DisplayRevision=++display,CanExecute=false,Waiting=true};Changed?.Invoke();}
  try
  {
   var result=await client.ReadTasksAsync(stop);if(own!=generation)return;
   facts=result;ReadError=null;var row=result.Rows.Single(r=>r.QuestId==quest);
   string phase=row.Phase switch{NewRebindGuidePhase.NotStarted=>"未开始（不表示可接取）",NewRebindGuidePhase.Active=>"已接取",NewRebindGuidePhase.Ready=>"已到达（仍需原NPC核验）",NewRebindGuidePhase.Completed=>"已完成",_=>throw new InvalidDataException("task_phase")};
   Current=new(client,++display,quest,row.Title,$"服务端记录：{phase}\n进度：{row.Progress}\n实例：{(row.InstanceId==""?"无":row.InstanceId)}\n来源：{row.SourceSha256}\n根版本：{result.StoreRevision}",row.ReceiptId==""?"未收到奖励回执；本面板不接取或领奖。":$"已确认回执：{row.ReceiptId}\n总经验未由此协议提供。",null,NewSourceTaskFormAction.Inspect,true,false,false);
  }
  catch{if(own==generation){Current=null;facts=null;ReadError="无法确认当前服务端记录，请重新连接后核验。";}}
  finally{if(issued is not null)settled.GetValue(issued,static _=>new object());if(own==generation)Changed?.Invoke();}
 }
}
