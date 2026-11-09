using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
Console.WriteLine("SCHEMA15_EPOCH_ACTUAL_SOURCE");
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
// Suspend only the server response, after the actual client sent Prepare.
byte[] pausedJoin=FrameCodec.Encode(NewMultiPartEquipmentTransport.JoinReply,NewMultiPartEquipmentProtocol.EncodeJoinReply(new(1,NewMultiPartEquipmentProtocol.Mode,NewMultiPartJoinCode.Accepted,hash,root)));
var pausedInput=pausedJoin.Concat(Reply(1,NewMultiPartReplyCode.Prepared)).Concat(Reply(2,NewMultiPartReplyCode.Cancelled)).Concat(Reply(3,NewMultiPartReplyCode.Prepared)).ToArray();
using var pausedStream=new PausedFrameStream(pausedInput,pausedJoin.Length);
using var pausedClient=await NewMultiPartSelectedClient.JoinAsync(pausedStream,new(id,"fixture-directory",1,new("slot","fixture-character","测试",1,"fixture-policy")),hash,CancellationToken.None,()=>now);
var pausedController=new NewMultiPartBagController(pausedClient);pausedController.Open();var originalDisplay=pausedController.Read();var originalRoot=pausedClient.State;
Task<bool> pendingPrepare=pausedController.PrepareAsync(originalDisplay,NewMultiPartAction.Equip,CancellationToken.None);
await pausedStream.Waiting.WaitAsync(TimeSpan.FromSeconds(5));
Check(!pendingPrepare.IsCompleted&&pausedController.Read().Busy&&!pausedController.Read().CanEquip&&!pausedController.Read().CanConfirm,"awaited_prepare_busy_fences_actions");
long beforeBusyClose=pausedStream.Sent.Length;
await pausedController.CloseAsync(CancellationToken.None);pausedController.Open();
var busyReopened=pausedController.Read();
Check(busyReopened.Open&&busyReopened.Busy&&!busyReopened.CanEquip&&!busyReopened.CanConfirm,"close_reopen_during_prepare_remains_busy");
Check(pausedStream.Sent.Length==beforeBusyClose,"busy_close_does_not_start_second_client_exchange");
pausedStream.Release();
Check(!await pendingPrepare,"closed_epoch_prepare_not_adopted_after_reopen");
var afterLateReply=pausedController.Read();
Check(afterLateReply.CanEquip&&!afterLateReply.CanConfirm&&afterLateReply.PendingAction==NewMultiPartAction.None&&!afterLateReply.Status.Contains("请确认"),"late_prepare_retires_ticket_and_prompt");
Check(ReferenceEquals(pausedClient.State,originalRoot),"late_prepare_cancel_does_not_mutate_owned_root");
using(var wire=new MemoryStream(pausedStream.Sent.ToArray()))
{
 var requests=new List<NewMultiPartOperation>();Packet? frame;
 while((frame=await FrameCodec.ReadAsync(wire)) is not null)if(frame.Opcode==NewMultiPartEquipmentTransport.Request)requests.Add(NewMultiPartEquipmentProtocol.Decode(frame.Payload).Operation);
 Check(requests.SequenceEqual(new[]{NewMultiPartOperation.Prepare,NewMultiPartOperation.Cancel}),"late_reply_wire_has_prepare_cancel_only");
}
Check(!await pausedController.PrepareAsync(originalDisplay,NewMultiPartAction.Equip,CancellationToken.None),"old_preclose_display_still_rejected_after_late_reply");
Check(await pausedController.PrepareAsync(afterLateReply,NewMultiPartAction.Equip,CancellationToken.None)&&pausedController.Read().CanConfirm,"new_epoch_prepare_works_after_late_cancel");
// The same obsolete-panel cancellation path must fail closed without retries.
foreach(string fault in new[]{"rejected","unknown","eof","io"})
{
 byte[] cancelResponse=fault=="rejected"?Reply(2,NewMultiPartReplyCode.Rejected):fault=="unknown"?Reply(2,NewMultiPartReplyCode.OutcomeUnknown):Array.Empty<byte>();
 var faultInput=pausedJoin.Concat(Reply(1,NewMultiPartReplyCode.Prepared)).Concat(cancelResponse).ToArray();
 using var faultStream=new PausedFrameStream(faultInput,pausedJoin.Length,fault=="io");
 using var faultClient=await NewMultiPartSelectedClient.JoinAsync(faultStream,new(id,"fixture-directory",1,new("slot","fixture-character","测试",1,"fixture-policy")),hash,CancellationToken.None,()=>now);
 var faultController=new NewMultiPartBagController(faultClient);faultController.Open();var oldFaultDisplay=faultController.Read();
 Task<bool> oldFaultPrepare=faultController.PrepareAsync(oldFaultDisplay,NewMultiPartAction.Equip,CancellationToken.None);
 await faultStream.Waiting.WaitAsync(TimeSpan.FromSeconds(5));
 Check(!oldFaultPrepare.IsCompleted&&faultController.Read().Busy,"cancel_"+fault+"_prepare_is_really_waiting");
 await faultController.CloseAsync(CancellationToken.None);faultController.Open();faultStream.Release();
 Check(!await oldFaultPrepare,"cancel_"+fault+"_old_prepare_not_accepted");
 var failedCancel=faultController.Read();
 Check(faultClient.NeedsResync&&faultClient.State is null,"cancel_"+fault+"_invalidates_confirmed_projection");
 Check(!failedCancel.Busy&&!failedCancel.CanConfirm&&!failedCancel.CanEquip&&!failedCancel.CanEquip&&!failedCancel.CanUnequip&&failedCancel.PendingAction==NewMultiPartAction.None,"cancel_"+fault+"_no_new_panel_write_actions");
 Check(faultClient.OutcomeUnknown==(fault=="unknown")&&faultClient.IsClosed==(fault!="rejected"),"cancel_"+fault+"_preserves_exact_client_failure_contract");
 Check(failedCancel.Status.Contains(fault=="unknown"?"结果未知":"会话已失效")&&!failedCancel.Status.Contains("请确认")&&!failedCancel.Status.Contains("已取消"),"cancel_"+fault+"_no_successful_retirement_claim");
 long bytesAfterFailure=faultStream.Sent.Length;
 await faultController.CloseAsync(CancellationToken.None);faultController.Open();
 var reopenedFailure=faultController.Read();
 Check(!await faultController.ConfirmAsync(oldFaultDisplay,CancellationToken.None)&&!await faultController.ConfirmAsync(reopenedFailure,CancellationToken.None)&&!await faultController.PrepareAsync(reopenedFailure,NewMultiPartAction.Equip,CancellationToken.None),"cancel_"+fault+"_old_and_new_display_requests_rejected");
 Check(faultStream.Sent.Length==bytesAfterFailure&&faultController.Read().Status==failedCancel.Status,"cancel_"+fault+"_reopen_does_not_retry_or_hide_failure");
 using var faultWire=new MemoryStream(faultStream.Sent.ToArray());var sentOperations=new List<NewMultiPartOperation>();Packet? faultFrame;
 while((faultFrame=await FrameCodec.ReadAsync(faultWire)) is not null)if(faultFrame.Opcode==NewMultiPartEquipmentTransport.Request)sentOperations.Add(NewMultiPartEquipmentProtocol.Decode(faultFrame.Payload).Operation);
 Check(sentOperations.SequenceEqual(new[]{NewMultiPartOperation.Prepare,NewMultiPartOperation.Cancel})&&faultStream.InjectedReadFailures==(fault=="io"?1:0),"cancel_"+fault+"_exactly_one_cancel_and_no_confirm");
}
// Same-panel Prepare/Confirm still accepts a verified commit for the same item.
var after=item with { StoreRevision=2,AggregateSha256=new string('e',64),Location="worn:2",ReceiptSha256=new string('f',64) };
byte[] committed=FrameCodec.Encode(NewMultiPartEquipmentTransport.Reply,NewMultiPartEquipmentProtocol.EncodeReply(new(1,NewMultiPartEquipmentProtocol.Mode,2,NewMultiPartReplyCode.Committed,Guid.Empty,0,after)));
using var normalStream=new FrameStream(pausedJoin.Concat(Reply(1,NewMultiPartReplyCode.Prepared)).Concat(committed).ToArray());
using var normalClient=await NewMultiPartSelectedClient.JoinAsync(normalStream,new(id,"fixture-directory",1,new("slot","fixture-character","测试",1,"fixture-policy")),hash,CancellationToken.None,()=>now);
var normal=new NewMultiPartBagController(normalClient);normal.Open();
Check(await normal.PrepareAsync(normal.Read(),NewMultiPartAction.Equip,CancellationToken.None),"normal_prepare_accepted");
normal.Open();Check(normal.Read().CanConfirm,"repeated_open_after_completed_prepare_retains_ticket");
Check(await normal.ConfirmAsync(normal.Read(),CancellationToken.None),"normal_confirm_accepted");
Check(normalClient.State!.Equipment==after&&normal.Read().CanUnequip&&!normal.Read().CanConfirm,"normal_commit_verified_same_equipment");
Console.WriteLine($"PASS {checks} actual Controller/SelectedClient contracts; synthetic FrameCodec peer, no Host/scene");
sealed class FrameStream(byte[] input):Stream
{
 readonly MemoryStream received=new(input);public MemoryStream Sent{get;}=new();
 public override bool CanRead=>true;public override bool CanWrite=>true;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override int Read(byte[] b,int o,int c)=>received.Read(b,o,c);public override void Write(byte[] b,int o,int c)=>Sent.Write(b,o,c);public override void Flush(){}
 public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();public override void SetLength(long n)=>throw new NotSupportedException();
}

sealed class PausedFrameStream(byte[] input,int pauseOffset,bool throwAtEnd=false):Stream
{
 readonly MemoryStream received=new(input);
 readonly TaskCompletionSource waiting=new(TaskCreationOptions.RunContinuationsAsynchronously),released=new(TaskCreationOptions.RunContinuationsAsynchronously);
 public int InjectedReadFailures{get;private set;}
 public MemoryStream Sent{get;}=new();public Task Waiting=>waiting.Task;public void Release()=>released.TrySetResult();
 public override bool CanRead=>true;public override bool CanWrite=>true;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override async ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken cancellationToken=default)
 {
  if(received.Position>=pauseOffset&&!released.Task.IsCompleted){waiting.TrySetResult();await released.Task.WaitAsync(cancellationToken);}
  if(throwAtEnd&&received.Position==received.Length){InjectedReadFailures++;throw new IOException("synthetic_cancel_read_failure");}
  return received.Read(buffer.Span);
 }
 public override int Read(byte[] b,int o,int c)=>throw new NotSupportedException("async fixture only");
 public override void Write(byte[] b,int o,int c)=>Sent.Write(b,o,c);
 public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,CancellationToken cancellationToken=default){cancellationToken.ThrowIfCancellationRequested();Sent.Write(buffer.Span);return ValueTask.CompletedTask;}
 public override void Flush(){}public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();public override void SetLength(long n)=>throw new NotSupportedException();
 protected override void Dispose(bool disposing){if(disposing){Release();received.Dispose();Sent.Dispose();}base.Dispose(disposing);}
}
