using System.Security.Cryptography;
using System.Text;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindTaskTlsLobbyClient
{
 internal sealed partial class QueuedUnifiedHandoff
 {
  NewRebindGuidePage[] guidePages=[];uint guideQuest;int guideNextPage;ReadySnapshot? submit1267;
  void RetireGuidePages(){guidePages=[];guideQuest=0;guideNextPage=0;submit1267=null;}
  internal sealed record GuideReading(ReadySnapshot Observation,NewRebindGuideReply Reply);
  internal sealed class GuideOutcomeUnknownException:IOException{internal GuideOutcomeUnknownException():base("queued_guide_outcome_unknown_reconnect_and_inspect"){} }
  internal Task<GuideReading> BeginDialogueAsync(ReadySnapshot expected,uint quest,long entity,CancellationToken stop)
   =>GuideAsync(expected,quest switch{1267=>NewRebindGuideOperation.Begin1267,1268=>NewRebindGuideOperation.Begin1268,1269=>NewRebindGuideOperation.Begin1269,_=>throw new ArgumentOutOfRangeException(nameof(quest))},entity,0,stop);
  internal Task<GuideReading> AcknowledgeDialogueAsync(ReadySnapshot expected,int page,CancellationToken stop)=>GuideAsync(expected,NewRebindGuideOperation.Acknowledge,0,page,stop);
  internal Task<GuideReading> CancelDialogueAsync(ReadySnapshot expected,CancellationToken stop)=>GuideAsync(expected,NewRebindGuideOperation.Cancel,0,0,stop);
  internal Task<GuideReading> AcceptDialogueAsync(ReadySnapshot expected,uint quest,CancellationToken stop)
   =>GuideAsync(expected,quest switch{1267=>NewRebindGuideOperation.Accept1267,1268=>NewRebindGuideOperation.Accept1268,1269=>NewRebindGuideOperation.Accept1269,_=>throw new ArgumentOutOfRangeException(nameof(quest))},0,0,stop);
  // Explicit progress transaction: server validates the accepted instance and actual visit position.
  internal Task<GuideReading> Visit1267Async(ReadySnapshot expected,CancellationToken stop)=>GuideAsync(expected,NewRebindGuideOperation.Visit1267,0,0,stop);
  internal Task<GuideReading> BeginSubmit1267Async(ReadySnapshot expected,long verifierEntity,CancellationToken stop)=>GuideAsync(expected,NewRebindGuideOperation.BeginSubmit1267,verifierEntity,0,stop);
  internal Task<GuideReading> Submit1267Async(ReadySnapshot expected,CancellationToken stop)=>GuideAsync(expected,NewRebindGuideOperation.Submit1267,0,0,stop);
  internal Task<GuideReading> RestoreBoundAsync(ReadySnapshot expected,CancellationToken stop)=>GuideAsync(expected,NewRebindGuideOperation.Restore,0,0,stop);
  async Task<GuideReading> GuideAsync(ReadySnapshot expected,NewRebindGuideOperation operation,long entity,int index,CancellationToken stop)
  {
   Pending request;byte[] bytes;
   lock(stateGate)
   {
    stop.ThrowIfCancellationRequested();
    if(!IsCurrent(expected)||pending is not null)throw new InvalidOperationException("queued_guide_stale_or_busy_not_sent");
    bool begin=operation is NewRebindGuideOperation.Begin1267 or NewRebindGuideOperation.Begin1268 or NewRebindGuideOperation.Begin1269;
    if((begin||operation==NewRebindGuideOperation.BeginSubmit1267)&&entity<=0)throw new ArgumentOutOfRangeException(nameof(entity));
    NewRebindGuidePage? page=null;
    if(operation==NewRebindGuideOperation.Acknowledge){if(index<0||index>=guidePages.Length||index!=guideNextPage)throw new ArgumentOutOfRangeException(nameof(index));page=guidePages[index];}
    uint acceptingQuest=operation switch{NewRebindGuideOperation.Accept1267=>1267u,NewRebindGuideOperation.Accept1268=>1268u,NewRebindGuideOperation.Accept1269=>1269u,_=>0u};
    if(acceptingQuest!=0&&(guideQuest!=acceptingQuest||guidePages.Length==0||guideNextPage!=guidePages.Length))throw new InvalidOperationException("queued_guide_accept_unacknowledged_or_other_quest_not_sent");
    if(operation==NewRebindGuideOperation.Submit1267&&!ReferenceEquals(expected,submit1267))throw new InvalidOperationException("queued_submit_not_confirmed_or_stale_not_sent");
    long id=checked(sequence+1);
    bytes=NewRebindGuideProtocol.Encode(new(NewRebindGuideProtocol.Version,NewRebindGuideProtocol.Mode,taskReady!.SessionIdentity,taskReady.Nonce,id,operation,expected.StoreRevision,expected.RootSha256,entity,index,page?.Group??0,page?.Dialogue??0,page?.TextSha256??""));
    if(begin||operation is NewRebindGuideOperation.Cancel or NewRebindGuideOperation.Restore or NewRebindGuideOperation.Visit1267 or NewRebindGuideOperation.BeginSubmit1267 or NewRebindGuideOperation.Submit1267||acceptingQuest!=0)RetireGuidePages();
    request=new(id,expected,false,new(TaskCreationOptions.RunContinuationsAsynchronously),operation,index);pending=request;sequence=id;
   }
   using var timeout=CancellationTokenSource.CreateLinkedTokenSource(stop,deadline.Token);timeout.CancelAfter(TimeSpan.FromSeconds(15));
   using var registration=timeout.Token.Register(()=>{lock(stateGate){if(ReferenceEquals(pending,request))Fail(new OperationCanceledException("queued_guide_cancelled_or_timed_out_outcome_unconfirmed"));}});
   try
   {
    await connection.SendPacketForGenerationAsync(generation,new(NewRebindGuideProtocol.RequestOpcode,bytes),timeout.Token,outcome=>{if(outcome!=GameConnection.BinaryWriteOutcome.SocketWriteCompleted)Fail(new IOException("queued_guide_write_unconfirmed:"+outcome));});
    return (GuideReading)await request.Completion.Task;
   }
   catch(Exception error){Fail(error);throw;}
  }
  void ReceiveGuideReply(Packet packet,Pending request)
  {
   if(packet.Opcode!=NewRebindGuideProtocol.ReplyOpcode)throw new InvalidDataException("queued_guide_reply_opcode");
   var reply=NewRebindGuideProtocol.DecodeReply(packet.Payload);
   if(reply.SessionIdentity!=taskReady!.SessionIdentity||reply.Nonce!=taskReady.Nonce||reply.RequestId!=request.Id)throw new InvalidDataException("queued_guide_reply_scope");
   if(reply.Code==NewRebindGuideCode.OutcomeUnknown)throw new GuideOutcomeUnknownException();
   if(reply.StoreRevision<request.Before.StoreRevision||reply.StoreRevision==request.Before.StoreRevision&&reply.RootSha256!=request.Before.RootSha256)throw new InvalidDataException("queued_guide_reply_root_regression");
   var operation=request.Guide!.Value;
   var expectedCode=operation switch{NewRebindGuideOperation.BeginSubmit1267=>NewRebindGuideCode.SubmitReady,NewRebindGuideOperation.Submit1267=>NewRebindGuideCode.Submitted,NewRebindGuideOperation.Visit1267=>NewRebindGuideCode.Visited,NewRebindGuideOperation.Restore=>NewRebindGuideCode.Restored,NewRebindGuideOperation.Acknowledge=>NewRebindGuideCode.Acknowledged,NewRebindGuideOperation.Cancel=>NewRebindGuideCode.Cancelled,NewRebindGuideOperation.Accept1267 or NewRebindGuideOperation.Accept1268 or NewRebindGuideOperation.Accept1269=>NewRebindGuideCode.Applied,_=>NewRebindGuideCode.Pages};
   if(reply.Code!=expectedCode&&reply.Code!=NewRebindGuideCode.Rejected)throw new InvalidDataException("queued_guide_reply_action");
   if(operation==NewRebindGuideOperation.Cancel&&reply.Code!=NewRebindGuideCode.Cancelled)throw new InvalidOperationException("queued_guide_cancel_not_confirmed");
   if(reply.Code is NewRebindGuideCode.Applied or NewRebindGuideCode.Restored or NewRebindGuideCode.Visited or NewRebindGuideCode.Submitted&&(reply.StoreRevision!=checked(request.Before.StoreRevision+1)||reply.RootSha256==request.Before.RootSha256))throw new InvalidDataException("queued_guide_accept_commit_mismatch");
   if(reply.Code is NewRebindGuideCode.Acknowledged or NewRebindGuideCode.SubmitReady&&(reply.StoreRevision!=request.Before.StoreRevision||reply.RootSha256!=request.Before.RootSha256))throw new InvalidDataException("queued_guide_ack_changed_root");
   if(reply.Code==NewRebindGuideCode.Pages)
   {
    int count=operation switch{NewRebindGuideOperation.Begin1267=>4,NewRebindGuideOperation.Begin1268=>2,NewRebindGuideOperation.Begin1269=>1,_=>0};
    if(reply.Pages.Length!=count||reply.Pages.Any(p=>p.Group==0||p.Dialogue==0||Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(p.Text))).ToLowerInvariant()!=p.TextSha256))throw new InvalidDataException("queued_guide_source_page_mismatch");
   }
   else if(reply.Pages.Length!=0)throw new InvalidDataException("queued_guide_unexpected_pages");
   if(!active())throw new InvalidOperationException("queued_guide_owner_retired");
   if(reply.Code==NewRebindGuideCode.Pages){guidePages=reply.Pages.Select(p=>p with{}).ToArray();guideQuest=operation switch{NewRebindGuideOperation.Begin1267=>1267u,NewRebindGuideOperation.Begin1268=>1268u,_=>1269u};guideNextPage=0;}
   else if(reply.Code==NewRebindGuideCode.Acknowledged){if(request.GuidePage!=guideNextPage)throw new InvalidDataException("queued_guide_ack_page_mismatch");guideNextPage++;}
   else if(reply.Code==NewRebindGuideCode.Rejected||operation==NewRebindGuideOperation.Cancel)RetireGuidePages();
   snapshot=request.Before with{Sequence=request.Id,StoreRevision=reply.StoreRevision,RootSha256=reply.RootSha256};pending=null;
   if(reply.Code==NewRebindGuideCode.SubmitReady)submit1267=snapshot;
   // Do not expose the private page array used by subsequent ACK construction.
   request.Completion.TrySetResult(new GuideReading(snapshot,reply with{Pages=reply.Pages.Select(p=>p with{}).ToArray()}));
  }
 }
}
