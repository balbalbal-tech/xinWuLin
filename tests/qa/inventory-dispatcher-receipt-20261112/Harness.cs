using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed record NewKillTaskInboundLease(GameConnection Transport,int LocalGeneration,int ReceiveGeneration);
internal sealed class RefreshSink {internal int Calls;internal bool Scheduled;internal void RequestRefresh(){Calls++;Scheduled=true;}}
internal sealed class Clock:TimeProvider {public override long TimestampFrequency=>1000;public override long GetTimestamp()=>0;}
internal partial class NewConfiguredWorldMain:IAsyncDisposable
{
 internal GameConnection connection=null!;internal int generation=1;internal bool trainingEquipmentNegotiated=true;
 internal NewTrainingEquipmentClientContext? TrainingEquipmentReplyContext;
 internal readonly NewTrainingEquipmentClientState trainingEquipment=new(new Clock());internal readonly RefreshSink manualLevel=new();
 readonly List<(GameConnection C,OwnedInputStream S,Task End)> transports=[];
 internal int Renders,Other,Admitted,Closed,Rejected,NoticeStops;internal Action? AfterDispatch,BeforeDispatch;
 internal OwnedInputStream Stream=>transports[^1].S;
 internal Task ReaderEnded=>transports[^1].End;
 internal NewConfiguredWorldMain(){Attach();TrainingEquipmentReplyContext=new(connection,generation,connection.CaptureReceiveLease().Generation,new("receipt-owner",11,25,21,31,41));trainingEquipment.Authenticate(TrainingEquipmentReplyContext,NewTrainingEquipmentProtocol.PolicySha256);}
 void Attach(){connection=new(()=>0);var stream=new OwnedInputStream();connection.AttachOwnedStream(stream);transports.Add((connection,stream,connection.CaptureReadEndedForChecks()));}
 internal void ReplaceOwner(){connection.Dispose();generation++;Attach();}
 void RefreshTrainingEquipment()=>Renders++;
 void ReceiveInventoryOrOther(NewKillTaskInboundLease lease,Packet p)=>Other++;
 internal void Feed(Packet p)=>Stream.Feed(FrameCodec.Encode(p.Opcode,p.Payload));
 internal void Feed(NewTrainingEquipmentReply r)=>Feed(new Packet(NewTrainingEquipmentProtocol.Reply,NewTrainingEquipmentProtocol.EncodeReply(r)));
 internal async Task Queued(int count){var stop=DateTime.UtcNow.AddSeconds(2);while(connection.Incoming.Count<count){if(DateTime.UtcNow>=stop)throw new TimeoutException("reader queue");await Task.Delay(1);} }
 // Surrounding frontend is an explicit adapter. It reproduces Main's owner,
 // receive-generation and 64-slot fences, not its entire routing chain.
 internal ReceiveDrainResult Drain(int budget=64)
 {
  int own=generation;var transport=connection;var captured=transport.CaptureReceiveLease();
  return ConnectionReceiveDispatcher.Drain(transport,()=>own==generation&&ReferenceEquals(transport,connection),packet=>{
   if(!transport.WasReceivedInGeneration(packet,captured.Generation))throw new InvalidDataException("real reader stamp missing");
   Admitted++;BeforeDispatch?.Invoke();ReceiveTrainingEquipmentOrOther(new(transport,own,captured.Generation),packet);AfterDispatch?.Invoke();
  },()=>Closed++,maximumPackets:budget,rejected:_=>Rejected++,rejectException:e=>e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException or ArgumentException or InvalidOperationException or FormatException or KeyNotFoundException or IndexOutOfRangeException);
 }
 internal ReceiveDrainResult? FrontendTick(){if(connection.Notices.TryDequeue(out _)){while(connection.Notices.TryDequeue(out _)){}NoticeStops++;return null;}return connection.Connected?Drain():null;}
 public async ValueTask DisposeAsync(){foreach(var t in transports)t.C.Dispose();await Task.WhenAll(transports.Select(t=>t.End)).WaitAsync(TimeSpan.FromSeconds(2));if(transports.Any(t=>!t.End.IsCompletedSuccessfully||!t.S.WasDisposed))throw new InvalidDataException("reader cleanup");}
}
