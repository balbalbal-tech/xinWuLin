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
Console.WriteLine($"PASS {checks} actual Controller/SelectedClient contracts; synthetic FrameCodec peer, no Host/scene");
sealed class FrameStream(byte[] input):Stream
{
 readonly MemoryStream received=new(input);public MemoryStream Sent{get;}=new();
 public override bool CanRead=>true;public override bool CanWrite=>true;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override int Read(byte[] b,int o,int c)=>received.Read(b,o,c);public override void Write(byte[] b,int o,int c)=>Sent.Write(b,o,c);public override void Flush(){}
 public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();public override void SetLength(long n)=>throw new NotSupportedException();
}
