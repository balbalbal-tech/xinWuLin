using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Takes over only after an explicit task Join. Caller keeps ownership of the
// selected game/stream and disposes them when this single reader retires.
internal sealed class NewRebindGuideFrameRoute:IDisposable
{
 static readonly ConditionalWeakTable<Stream,object> readers=new();
 readonly SslStream stream;readonly RebindMapEntrySession map;readonly NewRebindGuideContactService service;
 readonly string nonce=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();readonly string identity;
 long watermark;int reading,startState;bool closed;readonly bool externalReader;
 internal static string Identity(NewGuide1267SourceBinding binding)=>G.Policy.Hash(new{Version=1,Protocol=NewRebindGuideProtocol.Mode,Map=RebindMapEntrySession.IdentitySha256,Source=binding.Identity,Capabilities="fresh1267-1269-begin-source-pages-accept-cancel-visit-original-submit650-readonly-state-explicit-owner-restore;no-equipment"});
 internal NewRebindGuideFrameRoute(SslStream stream,RebindMapEntrySession map,NewConfiguredWorldCatalog catalog,NewGuide1267SourceBinding binding,G.IMonotonicClock clock,bool externalReader=false)
 {
  this.externalReader=externalReader;
  if(!stream.IsServer||!stream.IsAuthenticated||!stream.IsEncrypted)throw new InvalidOperationException("rebind_task_tls");map.RequireTransport(stream);
  lock(readers){if(readers.TryGetValue(stream,out _))throw new InvalidOperationException("rebind_task_reader_claimed");readers.Add(stream,new());}
  this.stream=stream;this.map=map;identity=Identity(binding);service=new(map,catalog,binding,clock);
 }
 NewRebindGuideReply Reply(long id,NewRebindGuideCode code,NewRebindGuidePage[]? pages=null,string receipt="",NewRebindGuideTaskState[]? tasks=null)
 {if(code==NewRebindGuideCode.OutcomeUnknown)return new(NewRebindGuideProtocol.Version,NewRebindGuideProtocol.Mode,identity,nonce,id,code,-1,"",Array.Empty<NewRebindGuidePage>());var r=map.ReadCurrent();return new(NewRebindGuideProtocol.Version,NewRebindGuideProtocol.Mode,identity,nonce,id,code,r.StoreRevision,r.AggregateSha256,pages??Array.Empty<NewRebindGuidePage>(),receipt,tasks);}
 internal async Task StartAsync(CancellationToken stop)
 {if(Interlocked.CompareExchange(ref startState,1,0)!=0||closed)throw new InvalidOperationException("rebind_task_started");try{await FrameCodec.WriteAsync(stream,NewRebindGuideProtocol.ReplyOpcode,NewRebindGuideProtocol.EncodeReply(Reply(0,NewRebindGuideCode.Ready)),stop);Volatile.Write(ref startState,2);}catch{Dispose();throw;}}
 internal Task<bool> ProcessNextAsync(CancellationToken stop)=>ProcessAsync(null,false,stop);
 internal Task<bool> ProcessFrameAsync(Packet frame,CancellationToken stop)=>ProcessAsync(frame,true,stop);
 async Task<bool> ProcessAsync(Packet? supplied,bool dispatched,CancellationToken stop)
 {
  if(dispatched!=externalReader)throw new InvalidOperationException("rebind_task_reader_mode");
  if(Interlocked.Exchange(ref reading,1)!=0)throw new InvalidOperationException("rebind_task_concurrent_reader");
  try{
   if(Volatile.Read(ref startState)!=2||closed)throw new InvalidOperationException("rebind_task_retired");var frame=dispatched?supplied:await FrameCodec.ReadAsync(stream,stop);if(frame is null){Dispose();return false;}if(frame.Opcode!=NewRebindGuideProtocol.RequestOpcode)throw new InvalidDataException("rebind_task_opcode");var request=NewRebindGuideProtocol.Decode(frame.Payload);NewRebindGuideReply reply;
   lock(map.Gate){map.RequireTransport(stream);if(request.SessionIdentity!=identity||request.Nonce!=nonce||request.RequestId<=watermark)throw new InvalidDataException("rebind_task_nonce_or_replay");watermark=request.RequestId;
    try{NewRebindGuideCode code;NewRebindGuidePage[]? pages=null;string receipt="";NewRebindGuideTaskState[]? tasks=null;
     switch(request.Operation){case NewRebindGuideOperation.Begin1267:pages=service.Begin1267(request.RequestId,request.StoreRevision,request.RootSha256,request.EntityId).Select(p=>new NewRebindGuidePage(p.GroupId,p.DialogueId,p.Text,p.TextIdentity)).ToArray();code=NewRebindGuideCode.Pages;break;
     case NewRebindGuideOperation.Acknowledge:service.Acknowledge(request.RequestId,request.StoreRevision,request.RootSha256,request.Page,request.Group,request.Dialogue,request.TextSha256);code=NewRebindGuideCode.Acknowledged;break;
     case NewRebindGuideOperation.Accept1267:var result=service.Accept1267(request.RequestId,request.StoreRevision,request.RootSha256);code=result.Status=="Applied"?NewRebindGuideCode.Applied:result.Status=="OutcomeUnknown"?NewRebindGuideCode.OutcomeUnknown:NewRebindGuideCode.Rejected;break;
     case NewRebindGuideOperation.Visit1267:var visit=service.Visit1267(request.RequestId,request.StoreRevision,request.RootSha256);code=visit.Status=="Applied"?NewRebindGuideCode.Visited:visit.Status=="OutcomeUnknown"?NewRebindGuideCode.OutcomeUnknown:NewRebindGuideCode.Rejected;break;
     case NewRebindGuideOperation.BeginSubmit1267:service.BeginSubmit1267(request.RequestId,request.StoreRevision,request.RootSha256,request.EntityId);code=NewRebindGuideCode.SubmitReady;break;
     case NewRebindGuideOperation.Submit1267:var submit=service.Submit1267(request.RequestId,request.StoreRevision,request.RootSha256);code=submit.Status=="Applied"?NewRebindGuideCode.Submitted:submit.Status=="OutcomeUnknown"?NewRebindGuideCode.OutcomeUnknown:NewRebindGuideCode.Rejected;receipt=code==NewRebindGuideCode.Submitted?submit.ReceiptId!:"";break;
     case NewRebindGuideOperation.Begin1268:pages=service.Begin1268(request.RequestId,request.StoreRevision,request.RootSha256,request.EntityId).Select(p=>new NewRebindGuidePage(p.GroupId,p.DialogueId,p.Text,p.TextIdentity)).ToArray();code=NewRebindGuideCode.Pages;break;
     case NewRebindGuideOperation.Accept1268:var result1268=service.Accept1268(request.RequestId,request.StoreRevision,request.RootSha256);code=result1268.Status=="Applied"?NewRebindGuideCode.Applied:result1268.Status=="OutcomeUnknown"?NewRebindGuideCode.OutcomeUnknown:NewRebindGuideCode.Rejected;break;
     case NewRebindGuideOperation.Visit1268:var visit1268=service.Visit1268(request.RequestId,request.StoreRevision,request.RootSha256);code=visit1268.Status=="Applied"?NewRebindGuideCode.Visited:visit1268.Status=="OutcomeUnknown"?NewRebindGuideCode.OutcomeUnknown:NewRebindGuideCode.Rejected;break;
     case NewRebindGuideOperation.BeginSubmit1268:service.BeginSubmit1268(request.RequestId,request.StoreRevision,request.RootSha256,request.EntityId);code=NewRebindGuideCode.SubmitReady;break;
     case NewRebindGuideOperation.Submit1268:var submit1268=service.Submit1268(request.RequestId,request.StoreRevision,request.RootSha256);code=submit1268.Status=="Applied"?NewRebindGuideCode.Submitted:submit1268.Status=="OutcomeUnknown"?NewRebindGuideCode.OutcomeUnknown:NewRebindGuideCode.Rejected;receipt=code==NewRebindGuideCode.Submitted?submit1268.ReceiptId!:"";break;
     case NewRebindGuideOperation.Begin1269:pages=service.Begin1269(request.RequestId,request.StoreRevision,request.RootSha256,request.EntityId).Select(p=>new NewRebindGuidePage(p.GroupId,p.DialogueId,p.Text,p.TextIdentity)).ToArray();code=NewRebindGuideCode.Pages;break;
     case NewRebindGuideOperation.Accept1269:var result1269=service.Accept1269(request.RequestId,request.StoreRevision,request.RootSha256);code=result1269.Status=="Applied"?NewRebindGuideCode.Applied:result1269.Status=="OutcomeUnknown"?NewRebindGuideCode.OutcomeUnknown:NewRebindGuideCode.Rejected;break;
     case NewRebindGuideOperation.Visit1269:var visit1269=service.Visit1269(request.RequestId,request.StoreRevision,request.RootSha256);code=visit1269.Status=="Applied"?NewRebindGuideCode.Visited:visit1269.Status=="OutcomeUnknown"?NewRebindGuideCode.OutcomeUnknown:NewRebindGuideCode.Rejected;break;
     case NewRebindGuideOperation.BeginSubmit1269:service.BeginSubmit1269(request.RequestId,request.StoreRevision,request.RootSha256,request.EntityId);code=NewRebindGuideCode.SubmitReady;break;
     case NewRebindGuideOperation.Submit1269:var submit1269=service.Submit1269(request.RequestId,request.StoreRevision,request.RootSha256);code=submit1269.Status=="Applied"?NewRebindGuideCode.Submitted:submit1269.Status=="OutcomeUnknown"?NewRebindGuideCode.OutcomeUnknown:NewRebindGuideCode.Rejected;receipt=code==NewRebindGuideCode.Submitted?submit1269.ReceiptId!:"";break;
     case NewRebindGuideOperation.Restore:service.Restore(request.RequestId,request.StoreRevision,request.RootSha256);code=NewRebindGuideCode.Restored;break;
     case NewRebindGuideOperation.InspectTasks:tasks=service.InspectTasks(request.RequestId,request.StoreRevision,request.RootSha256);code=NewRebindGuideCode.TaskState;break;
     default:service.Cancel(request.RequestId,request.StoreRevision,request.RootSha256);code=NewRebindGuideCode.Cancelled;break;}
     reply=Reply(request.RequestId,code,pages,receipt,tasks);
    }catch(Exception e)when(e is InvalidOperationException or IOException){reply=Reply(request.RequestId,map.IsFaulted?NewRebindGuideCode.OutcomeUnknown:NewRebindGuideCode.Rejected);}
   }
   await FrameCodec.WriteAsync(stream,NewRebindGuideProtocol.ReplyOpcode,NewRebindGuideProtocol.EncodeReply(reply),stop);if(reply.Code==NewRebindGuideCode.OutcomeUnknown){Dispose();return false;}return true;
  }catch{Dispose();throw;}finally{Volatile.Write(ref reading,0);}
 }
 public void Dispose(){lock(map.Gate){if(closed)return;closed=true;service.Dispose();if(!externalReader)map.Dispose();}}
}
