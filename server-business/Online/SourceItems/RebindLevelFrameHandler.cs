using System.Net.Security;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;
// No receive loop. Only the unified dispatcher may supply frames.
internal sealed class RebindLevelFrameHandler:IDisposable
{
 internal static string IdentitySha256=>G.Policy.Hash(new{Wire=NewRebindLevelProtocol.Mode,Authority=RebindLevelUpgradeService.IdentitySha256});
 readonly SslStream stream;readonly RebindMobileMapSession mobile;readonly RebindLevelUpgradeService service;
 readonly string nonce=Token();string intent="";RebindLevelUpgradeService.Intent? pending;long watermark;
 static string Token()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
 internal RebindLevelFrameHandler(SslStream stream,RebindMobileMapSession mobile){this.stream=stream;this.mobile=mobile;service=mobile.AttachLevelDispatcher(stream);}
 NewRebindLevelReply Response(long id,NewRebindLevelCode code,string receipt=""){var root=mobile.ReadCurrent();return new(2,NewRebindLevelProtocol.Mode,IdentitySha256,nonce,id,code,root.StoreRevision,root.AggregateSha256,code==NewRebindLevelCode.Prepared?intent:"",root.DerivedLevel,receipt,code==NewRebindLevelCode.Prepared?pending!.ExperienceCost:0,code==NewRebindLevelCode.Prepared?pending!.AvailableExperience:0);}
 internal Task StartAsync(CancellationToken stop)=>Send(Response(0,NewRebindLevelCode.Ready),stop);
 Task Send(NewRebindLevelReply r,CancellationToken stop)=>FrameCodec.WriteAsync(stream,NewRebindLevelProtocol.Reply,NewRebindLevelProtocol.Encode(r),stop);
 internal async Task<bool> ProcessAsync(Packet packet,CancellationToken stop)
 {
  var r=NewRebindLevelProtocol.DecodeRequest(packet.Payload);if(r.Identity!=IdentitySha256||r.Nonce!=nonce||r.RequestId<=watermark)throw new InvalidDataException("level_scope_or_replay");watermark=r.RequestId;
  NewRebindLevelReply reply;bool unknown=false;
  try{
   var root=mobile.ReadCurrent();var code=NewRebindLevelCode.Rejected;string receipt="";
   if(r.StoreRevision==root.StoreRevision&&r.RootSha256==root.AggregateSha256){
    if(r.Operation==NewRebindLevelOperation.Cancel){service.Cancel();pending=null;intent="";code=NewRebindLevelCode.Cancelled;}
    else if(r.Operation==NewRebindLevelOperation.Prepare){pending=null;intent="";try{pending=service.Prepare(r.StoreRevision,r.RootSha256);intent=Token();code=NewRebindLevelCode.Prepared;}catch(Exception e)when(e is IOException or InvalidOperationException){if(mobile.ReadCurrent().AggregateSha256!=root.AggregateSha256)throw;}}
    else if(pending is not null&&r.Intent==intent){var cap=pending;pending=null;intent="";var after=service.Confirm(cap);receipt=after.LevelProgress.Receipts[^1].Sha256;code=NewRebindLevelCode.Confirmed;}
    else{service.Cancel();pending=null;intent="";}
   }else{service.Cancel();pending=null;intent="";}
   reply=Response(r.RequestId,code,receipt);
  }catch{unknown=true;reply=new(2,NewRebindLevelProtocol.Mode,IdentitySha256,nonce,r.RequestId,NewRebindLevelCode.OutcomeUnknown,-1,"","",0,"");}
  await Send(reply,stop);return !unknown;
 }
 internal void CancelPending(){if(pending is null)return;service.Cancel();pending=null;intent="";}
 public void Dispose()=>service.Dispose();
}
