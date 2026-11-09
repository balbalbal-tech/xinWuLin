using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
Console.WriteLine("SCHEMA15_EXPIRY_ACTUAL_SOURCE");
if(typeof(NewMultiPartBagController).Assembly.Location!=System.Environment.GetEnvironmentVariable("EXPECTED_TEST_DLL"))throw new Exception("wrong_test_assembly");
var actualAssembly=typeof(NewMultiPartBagController).Assembly;
using(var peStream=File.OpenRead(actualAssembly.Location))
using(var pe=new System.Reflection.PortableExecutable.PEReader(peStream))
{
 var metadata=System.Reflection.Metadata.PEReaderExtensions.GetMetadataReader(pe);
 var expectedMvid=metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
 if(actualAssembly.ManifestModule.ModuleVersionId!=expectedMvid)throw new Exception("test_mvid_mismatch");
 string actualHash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(actualAssembly.Location))).ToLowerInvariant();
 if(actualHash!=System.Environment.GetEnvironmentVariable("EXPECTED_TEST_SHA"))throw new Exception("test_hash_mismatch");
 Console.WriteLine($"IDENTITY test_mvid={expectedMvid} test_sha256={actualHash}");
}
string sharedPath=typeof(FrameCodec).Assembly.Location;
string sharedHash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(sharedPath))).ToLowerInvariant();
if(sharedHash!=System.Environment.GetEnvironmentVariable("EXPECTED_SHARED_SHA"))throw new Exception("shared_hash_mismatch");
Console.WriteLine($"IDENTITY shared={sharedPath} shared_sha256={sharedHash}");
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
string hash=new('a',64),id=new('b',32);long now=100;
var item=new NewMultiPartEquipmentView(1,hash,new string('c',64),1,"bag:0",new string('d',64));
var root=new NewMultiPartJoinState("fixture-character",1,100,1,1,1,hash,item);
byte[] Reply(long sequence,NewMultiPartReplyCode code)=>FrameCodec.Encode(NewMultiPartEquipmentTransport.Reply,NewMultiPartEquipmentProtocol.EncodeReply(new(1,NewMultiPartEquipmentProtocol.Mode,sequence,code,code==NewMultiPartReplyCode.Prepared?Guid.NewGuid():Guid.Empty,code==NewMultiPartReplyCode.Prepared?10000:0,code==NewMultiPartReplyCode.Prepared?item:null)));
byte[] join=FrameCodec.Encode(NewMultiPartEquipmentTransport.JoinReply,NewMultiPartEquipmentProtocol.EncodeJoinReply(new(1,NewMultiPartEquipmentProtocol.Mode,NewMultiPartJoinCode.Accepted,hash,root)));
var input=join.Concat(Reply(1,NewMultiPartReplyCode.Prepared)).Concat(Reply(2,NewMultiPartReplyCode.Prepared)).Concat(Reply(3,NewMultiPartReplyCode.Cancelled)).Concat(Reply(4,NewMultiPartReplyCode.Prepared)).Concat(Reply(5,NewMultiPartReplyCode.OutcomeUnknown)).ToArray();
using var stream=new FrameStream(input);
using var client=await NewMultiPartSelectedClient.JoinAsync(stream,new(id,"fixture-directory",1,new("slot","fixture-character","测试",1,"fixture-policy")),hash,CancellationToken.None,()=>now);
var controller=new NewMultiPartBagController(client);controller.Open();
string idle=controller.Read().Status;var originalRoot=client.State;
Check(await controller.PrepareAsync(controller.Read(),NewMultiPartAction.Equip,CancellationToken.None),"prepare_success");
controller.Open();Check(controller.Read().CanConfirm,"repeat_open_retains_live_ticket");
long beforeExpiry=stream.Sent.Length;
now=10099;Check(controller.Read().CanConfirm&&controller.Read().Status.Contains("请确认"),"before_exact_deadline_prompt_live");
now=10100;var expired=controller.Read();
Check(!expired.CanConfirm&&expired.CanEquip,"exact_deadline_original_admission_unchanged");
Check(expired.Status.Contains("重新核验")&&!expired.Status.Contains("请确认"),"exact_deadline_replaces_misleading_prompt");
Check(!await controller.ConfirmAsync(expired,CancellationToken.None),"expired_confirm_not_sent");
Check(stream.Sent.Length==beforeExpiry&&ReferenceEquals(client.State,originalRoot),"expiry_preserves_wire_and_equipment_root");
now++;Check(controller.Read().Status==expired.Status,"after_deadline_message_stable");
await controller.CloseAsync(CancellationToken.None);controller.Open();
Check(controller.Read().Status==idle&&controller.Read().CanEquip&&!controller.Read().CanConfirm,"expired_close_reopen_clears_old_prompt");
Check(stream.Sent.Length==beforeExpiry,"expired_close_sends_no_cancel_or_confirm");
Check(await controller.PrepareAsync(controller.Read(),NewMultiPartAction.Equip,CancellationToken.None),"fresh_prepare_after_expiry");
Check(controller.Read().CanConfirm&&controller.Read().Status.Contains("请确认"),"new_ticket_prompt_restored");
await controller.CloseAsync(CancellationToken.None);controller.Open();
Check(controller.Read().Status==idle&&!controller.Read().CanConfirm&&controller.Read().PendingAction==NewMultiPartAction.None,"cancel_close_reopen_clears_old_prompt");
Check(ReferenceEquals(client.State,originalRoot),"cancel_preserves_equipment_root");
Check(await controller.PrepareAsync(controller.Read(),NewMultiPartAction.Equip,CancellationToken.None),"prepare_for_unknown_cancel");
await controller.CloseAsync(CancellationToken.None);controller.Open();
Check(controller.Read().Status.Contains("结果未知")&&!controller.Read().CanEquip&&!controller.Read().CanConfirm,"unknown_priority_over_idle_or_expired");
client.Dispose();controller.Open();Check(controller.Read().Status.Contains("结果未知"),"unknown_priority_after_disposal");
using var invalidStream=new FrameStream(join);
using var invalid=await NewMultiPartSelectedClient.JoinAsync(invalidStream,new(id,"fixture-directory",1,new("slot","fixture-character","测试",1,"fixture-policy")),hash,CancellationToken.None,()=>now);
var invalidController=new NewMultiPartBagController(invalid);invalidController.Open();invalid.Dispose();
Check(invalidController.Read().Status.Contains("会话已失效")&&!invalidController.Read().CanEquip,"session_invalid_priority");
using var sent=new MemoryStream(stream.Sent.ToArray());var ops=new List<NewMultiPartOperation>();Packet? frame;
while((frame=await FrameCodec.ReadAsync(sent)) is not null)if(frame.Opcode==NewMultiPartEquipmentTransport.Request)ops.Add(NewMultiPartEquipmentProtocol.Decode(frame.Payload).Operation);
Check(ops.SequenceEqual(new[]{NewMultiPartOperation.Prepare,NewMultiPartOperation.Prepare,NewMultiPartOperation.Cancel,NewMultiPartOperation.Prepare,NewMultiPartOperation.Cancel}),"exact_wire_no_confirm_and_no_duplicate_cancel");
Console.WriteLine($"PASS {checks} schema15 expiry component assertions; synthetic peer, no Host/native UI");
sealed class FrameStream(byte[] input):Stream
{
 readonly MemoryStream received=new(input);public MemoryStream Sent{get;}=new();
 public override bool CanRead=>true;public override bool CanWrite=>true;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override int Read(byte[] b,int o,int c)=>received.Read(b,o,c);public override void Write(byte[] b,int o,int c)=>Sent.Write(b,o,c);public override void Flush(){}
 public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();public override void SetLength(long n)=>throw new NotSupportedException();
}

