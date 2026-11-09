using System.Collections.Immutable;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

internal enum NewRebindDialogueStep { Page,Accept }
internal sealed record NewRebindDialogueDisplay(object Owner,long Revision,uint QuestId,
 NewRebindDialogueStep Step,int PageIndex,int PageCount,string Text,bool Waiting)
{internal object Conversation{get;init;}=new();}
// Optional presentation owner over the existing selected TLS client. It never
// reads the stream itself and never manufactures a task or contact capability.
internal sealed class NewRebindGuideDialogueController:IDisposable
{
 readonly INewRebindGuideExchange client;readonly object owner=new();
 ImmutableArray<NewRebindGuidePage> pages=[];NewRebindDialogueDisplay? current;
 object conversation=new();
 long revision,rootRevision,replyId;string rootHash="";bool busy,closed;
 internal NewRebindGuideDialogueController(INewRebindGuideExchange client)=>this.client=client;
 internal NewRebindDialogueDisplay? Current
 {
  get{if(closed)return null;try{var root=client.Current;if(!busy&&current is not null&&(root.StoreRevision!=rootRevision||root.RootSha256!=rootHash||root.RequestId!=replyId))current=null;}catch{Retire();}return current;}
 }
 internal bool IsCurrent(NewRebindDialogueDisplay display)=>ReferenceEquals(Current,display)&&!display.Waiting&&!busy;
 internal NewRebindGuideCode? LastOutcome{get;private set;}
 internal async Task<bool> BeginAsync(uint quest,long entity,CancellationToken stop)
 {
  if(closed||busy||current is not null)throw new InvalidOperationException("rebind_dialogue_busy_or_retired");
  if(quest is not(1267 or 1268 or 1269))throw new InvalidOperationException("rebind_dialogue_quest");
  busy=true;LastOutcome=null;
  try{
   var reply=await client.BeginBoundAsync(quest,entity,client.Current.RequestId,stop);
   if(closed)return false;LastOutcome=reply.Code;if(reply.Code==NewRebindGuideCode.OutcomeUnknown){Retire();return false;}
   if(reply.Code!=NewRebindGuideCode.Pages){current=null;return false;}
   pages=reply.Pages.ToImmutableArray();rootRevision=reply.StoreRevision;rootHash=reply.RootSha256;replyId=reply.RequestId;
   conversation=new();current=new(owner,++revision,quest,NewRebindDialogueStep.Page,0,pages.Length,pages[0].Text,false){Conversation=conversation};return true;
  }catch(NewRebindGuideStaleIntentException){current=null;LastOutcome=null;return false;}catch{Retire();throw;}finally{busy=false;}
 }
 internal async Task<bool> ConfirmAsync(NewRebindDialogueDisplay display,CancellationToken stop)
 {
  if(!IsCurrent(display))return false;
  busy=true;current=display with{Revision=++revision,Waiting=true};LastOutcome=null;
  try{
   var reply=display.Step==NewRebindDialogueStep.Page?await client.AcknowledgeBoundAsync(display.PageIndex,replyId,stop):await client.AcceptBoundAsync(display.QuestId,replyId,stop);
   if(closed)return false;LastOutcome=reply.Code;if(reply.Code==NewRebindGuideCode.OutcomeUnknown){Retire();return false;}rootRevision=reply.StoreRevision;rootHash=reply.RootSha256;replyId=reply.RequestId;
   if(display.Step==NewRebindDialogueStep.Page&&reply.Code==NewRebindGuideCode.Acknowledged){int next=display.PageIndex+1;current=next<pages.Length?new(owner,++revision,display.QuestId,NewRebindDialogueStep.Page,next,pages.Length,pages[next].Text,false){Conversation=conversation}:new(owner,++revision,display.QuestId,NewRebindDialogueStep.Accept,next,pages.Length,"原接取对白已逐页确认。是否接取任务？",false){Conversation=conversation};return true;}
   current=null;return display.Step==NewRebindDialogueStep.Accept&&reply.Code==NewRebindGuideCode.Applied;
  }catch(NewRebindGuideStaleIntentException){current=null;LastOutcome=null;return false;}catch{Retire();throw;}finally{busy=false;}
 }
 internal async Task CloseAsync(CancellationToken stop)
 {
  if(closed)return;
  // Closing while a request is in flight retires the selected connection. A
  // cosmetic close cannot reset an unknown acknowledgment or acceptance.
  if(busy){Retire();client.Dispose();return;}
  current=null;pages=[];busy=true;
  try{LastOutcome=(await client.CancelBoundAsync(replyId,stop)).Code;}
  catch(NewRebindGuideStaleIntentException){LastOutcome=null;}catch{Retire();throw;}finally{busy=false;}
 }
 void Retire(){closed=true;current=null;pages=[];revision++;client.Dispose();}
 public void Dispose(){if(closed)return;Retire();client.Dispose();}
}
