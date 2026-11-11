using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

internal partial class NewConfiguredWorldMain : IDisposable
{
 private readonly List<ControlledDuplexStream> streams=[];
 private readonly List<GameConnection> connections=[];
 private readonly List<Task> readers=[];
 internal ControlledDuplexStream Stream=>streams[^1];
 internal Task ReaderEnded=>readers[^1];
 internal int AdmittedPackets,StampedPackets;
 internal void AttachStream(ControlledDuplexStream stream)
 {
  streams.Add(stream);if(!connections.Contains(connection))connections.Add(connection);
  // ReadLoop runs on the pool as a test scheduling choice, not a claim about
  // Godot. Main send continuations run on the controlled owner FlowPump.
  var prior=SynchronizationContext.Current;
  try{SynchronizationContext.SetSynchronizationContext(null);connection.AttachOwnedStream(stream);}
  finally{SynchronizationContext.SetSynchronizationContext(prior);}
  readers.Add(connection.CaptureReadEndedForChecks());
 }
 internal void ReplaceConnection()
 {connection.Dispose();connection=new(()=>Clock.Milliseconds);AttachStream(new());}
 // Explicit application-admission double: this is not Main's full dispatcher.
 // The queue, generation check and receive stamp below are real GameConnection.
 internal ReceiveQueueStatus DispatchOne()
 {
  var captured=Lease;
  var status=connection.TakeIncoming(out var packet,out var receivedAt,captured.ReceiveGeneration);
  if(status!=ReceiveQueueStatus.Packet)return status;
  if(packet is null||receivedAt is null||!connection.WasReceivedInGeneration(packet,captured.ReceiveGeneration))throw new InvalidDataException("missing_real_reader_provenance");
  StampedPackets++;AdmittedPackets++;ReceiveTrainingEquipmentOrOther(captured,packet);return status;
 }
 internal void ReplyGear(StreamWrite w,NewTrainingEquipmentReply reply)
 {
  if(w.Gear?.RequestId!=reply.RequestId)throw new InvalidDataException("reply_request_identity");
  w.Reply(new(NewTrainingEquipmentProtocol.Reply,NewTrainingEquipmentProtocol.EncodeReply(reply)));
 }
 internal void ReplyBag(StreamWrite w,long revision=7,char root='c')
 {var pages=BagReplies(w.Bag??throw new InvalidDataException("expected_bag"),revision,root);for(int i=0;i<pages.Length;i++)ReplyBagPage(w,pages[i],i==pages.Length-1);}
 internal void ReplyBagPage(StreamWrite w,NewInventoryReadReply reply,bool last)
 {if(w.Bag?.RequestId!=reply.RequestId)throw new InvalidDataException("reply_request_identity");w.Reply(new(NewConfiguredInventoryRead.Reply,NewConfiguredInventoryRead.EncodeReply(reply)),last);}
 internal void CloseGracefullyForCheck(FlowPump pump)
 {
  var task=connection.QuiesceAndDrainAsync(connection.CaptureReceiveLease().Generation,Clock.Milliseconds+1000,Barrier);
  pump.DrainUntil(()=>task.IsCompleted);var receipt=task.GetAwaiter().GetResult();
  if(receipt.Outcome!=ConnectionGracefulCloseOutcome.Unsupported||receipt.Success||receipt.SendHalfClosed||receipt.CleanPeerEof)throw new InvalidDataException("owned_stream_must_not_fake_tcp_close");
 }
 internal void Finish(FlowPump pump)
 {
  List<Exception> failures=[];
  foreach(var c in connections)try{c.Dispose();}catch(Exception e){failures.Add(e);}
  foreach(var s in streams)s.ReleaseAll();
  try{pump.DrainUntil(()=>readers.All(t=>t.IsCompleted)&&Callbacks==0);}catch(Exception e){failures.Add(e);}
  try{pump.DrainAll(this);}catch(Exception e){failures.Add(e);}
  if(readers.Any(t=>!t.IsCompletedSuccessfully)||streams.Any(s=>!s.WasDisposed)||Callbacks!=0||!Barrier.IsCompletedSuccessfully)failures.Add(new InvalidDataException("actual_reader_or_callback_cleanup_incomplete"));
  if(failures.Count!=0)throw new AggregateException(failures);
 }
 // All tests invoke Finish in finally while their owner pump is still alive.
 public void Dispose(){foreach(var c in connections)c.Dispose();foreach(var s in streams)s.ReleaseAll();}
}
