using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
string hash=new('a',64),id=new('b',32);long now=100;
var root=new NewCombinedJoinState("fixture-character",1,100,1,1,1,hash,null);
byte[] Reply(long sequence,NewCombinedReplyCode code)=>FrameCodec.Encode(NewCombinedEquipmentTransport.Reply,NewCombinedEquipmentProtocol.EncodeReply(new(1,NewCombinedEquipmentProtocol.Mode,sequence,code,code==NewCombinedReplyCode.Prepared?Guid.NewGuid():Guid.Empty,code==NewCombinedReplyCode.Prepared?10000:0,null)));
var incoming=FrameCodec.Encode(NewCombinedEquipmentTransport.JoinReply,NewCombinedEquipmentProtocol.EncodeJoinReply(new(1,NewCombinedEquipmentProtocol.Mode,NewCombinedJoinCode.Accepted,hash,root)))
 .Concat(Reply(1,NewCombinedReplyCode.Prepared)).Concat(Reply(2,NewCombinedReplyCode.Prepared)).Concat(Reply(3,NewCombinedReplyCode.OutcomeUnknown)).ToArray();
using var stream=new FrameStream(incoming);
using var client=await NewCombinedSelectedClient.JoinAsync(stream,new(id,"fixture-directory",1,new("slot","fixture-character","测试",1,"fixture-policy")),hash,CancellationToken.None,()=>now);
var controller=new NewCombinedBagController(client);controller.Open();
Check(controller.Read().CanClaim,"fresh_claim_available");
Check(await controller.PrepareAsync(controller.Read(),NewCombinedAction.Claim,CancellationToken.None),"real_client_prepared");
var confirmedRoot=client.State;long written=stream.Sent.Length;
now=10099;var before=controller.Read();Check(before.CanConfirm&&!before.CanClaim,"before_deadline_confirm_only");Check(before.Status.Contains("请确认"),"before_deadline_prompt");
now=10100;var expired=controller.Read();Check(!expired.CanConfirm&&expired.CanClaim,"exact_deadline_disables_confirm");
Check(!expired.Status.Contains("请确认")&&expired.Status.Contains("重新核验"),"expired_prompt_requests_new_verification");
Check(!await controller.ConfirmAsync(expired,CancellationToken.None),"expired_controller_confirm_denied");
now=10101;Check(controller.Read().Status==expired.Status,"after_deadline_status_stable");Check(stream.Sent.Length==written&&ReferenceEquals(client.State,confirmedRoot),"expiry_no_send_or_state_mutation");
Check(await controller.PrepareAsync(controller.Read(),NewCombinedAction.Claim,CancellationToken.None),"new_prepare_after_expiry");Check(controller.Read().CanConfirm&&controller.Read().Status.Contains("请确认"),"new_ticket_restores_prompt");
Check(!await controller.ConfirmAsync(controller.Read(),CancellationToken.None),"synthetic_unknown_reply_rejected");Check(controller.Read().Status.Contains("结果未知")&&!controller.Read().CanClaim,"unknown_priority_over_expiry");
client.Dispose();Check(controller.Read().Status.Contains("结果未知"),"unknown_priority_after_disposal");
// Exercise the real close/reopen path used by NewCombinedSourceBagView.
now=20000;
var reopenedInput=FrameCodec.Encode(NewCombinedEquipmentTransport.JoinReply,NewCombinedEquipmentProtocol.EncodeJoinReply(new(1,NewCombinedEquipmentProtocol.Mode,NewCombinedJoinCode.Accepted,hash,root)))
 .Concat(Reply(1,NewCombinedReplyCode.Prepared)).Concat(Reply(2,NewCombinedReplyCode.Cancelled)).Concat(Reply(3,NewCombinedReplyCode.Prepared)).ToArray();
using var reopenStream=new FrameStream(reopenedInput);
using var reopenClient=await NewCombinedSelectedClient.JoinAsync(reopenStream,new(id,"fixture-directory",1,new("slot","fixture-character","测试",1,"fixture-policy")),hash,CancellationToken.None,()=>now);
var reopenRoot=reopenClient.State;var reopenController=new NewCombinedBagController(reopenClient);reopenController.Open();
Check(await reopenController.PrepareAsync(reopenController.Read(),NewCombinedAction.Claim,CancellationToken.None),"reopen_fixture_prepared");
reopenController.Open();var pending=reopenController.Read();
Check(pending.CanConfirm&&pending.Status.Contains("请确认"),"repeated_open_keeps_live_confirmation");
long beforeCancel=reopenStream.Sent.Length;
await reopenController.CloseAsync(CancellationToken.None);
Check(!reopenController.Read().Open&&!reopenClient.CanConfirm&&reopenStream.Sent.Length>beforeCancel,"close_cancels_live_ticket");
reopenController.Open();var reopened=reopenController.Read();
Check(reopened.CanClaim&&!reopened.CanConfirm&&reopened.PendingAction==NewCombinedAction.None,"reopen_has_no_pending_confirmation");
Check(!reopened.Status.Contains("请确认")&&!reopened.Status.Contains("服务端已核验"),"cancelled_reopen_does_not_request_confirmation");
long afterCancel=reopenStream.Sent.Length;
Check(!await reopenController.ConfirmAsync(pending,CancellationToken.None)&&!await reopenController.PrepareAsync(pending,NewCombinedAction.Claim,CancellationToken.None),"preclose_display_rejected_after_reopen");
Check(reopenStream.Sent.Length==afterCancel&&ReferenceEquals(reopenClient.State,reopenRoot),"reopen_old_actions_preserve_wire_and_root");
Check(await reopenController.PrepareAsync(reopened,NewCombinedAction.Claim,CancellationToken.None),"reopened_new_prepare_works");
now=30000;var expiredBeforeClose=reopenController.Read();
Check(!expiredBeforeClose.CanConfirm&&expiredBeforeClose.Status.Contains("重新核验"),"second_ticket_expiry_observed");
long expiredBytes=reopenStream.Sent.Length;
await reopenController.CloseAsync(CancellationToken.None);reopenController.Open();
var expiredReopened=reopenController.Read();
Check(expiredReopened.CanClaim&&!expiredReopened.CanConfirm&&!expiredReopened.Status.Contains("请确认"),"expired_reopen_does_not_request_confirmation");
Check(!await reopenController.ConfirmAsync(expiredBeforeClose,CancellationToken.None)&&reopenStream.Sent.Length==expiredBytes,"expired_close_and_reopen_send_nothing");
reopenClient.Dispose();reopenController.Open();
Check(reopenController.Read().Status.Contains("会话已失效")&&!reopenController.Read().CanClaim,"retired_session_priority_after_reopen");
Console.WriteLine($"PASS {checks} actual Controller/SelectedClient contracts; synthetic FrameCodec peer, no Host/scene");
sealed class FrameStream(byte[] input):Stream
{
 readonly MemoryStream received=new(input);public MemoryStream Sent{get;}=new();
 public override bool CanRead=>true;public override bool CanWrite=>true;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override int Read(byte[] b,int o,int c)=>received.Read(b,o,c);public override void Write(byte[] b,int o,int c)=>Sent.Write(b,o,c);public override void Flush(){}
 public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();public override void SetLength(long n)=>throw new NotSupportedException();
}
