using System;
using System.IO;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Explicit receive-lease and presentation doubles, not a real socket or full Main.
internal sealed class LeaseTransport { internal int Receive=1; public bool IsReceiveGeneration(int value)=>value==Receive; }
internal sealed record NewKillTaskInboundLease(LeaseTransport Transport,int LocalGeneration,int ReceiveGeneration);
internal sealed class RefreshSink { internal int Calls; internal bool Scheduled; internal void RequestRefresh(){Calls++;Scheduled=true;} }
internal sealed class Clock:TimeProvider { internal long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now; }
internal partial class NewConfiguredWorldMain
{
 internal readonly Clock Clock=new();internal readonly NewTrainingEquipmentClientState trainingEquipment;
 internal LeaseTransport connection=new();internal int generation=1;internal bool trainingEquipmentNegotiated=true;
 internal NewTrainingEquipmentClientContext? TrainingEquipmentReplyContext;
 internal readonly RefreshSink manualLevel=new();internal int Renders,Other;
 internal NewConfiguredWorldMain(){trainingEquipment=new(Clock);TrainingEquipmentReplyContext=new(connection,1,1,new("receipt-owner",11,25,21,31,41));trainingEquipment.Authenticate(TrainingEquipmentReplyContext,NewTrainingEquipmentProtocol.PolicySha256);}
 private void RefreshTrainingEquipment()=>Renders++;
 private void ReceiveInventoryOrOther(NewKillTaskInboundLease captured,Packet packet)=>Other++;
 internal NewKillTaskInboundLease Lease=>new(connection,generation,connection.Receive);
 internal void Deliver(NewTrainingEquipmentReply reply)=>Raw(Lease,new(NewTrainingEquipmentProtocol.Reply,NewTrainingEquipmentProtocol.EncodeReply(reply)));
 internal void Raw(NewKillTaskInboundLease lease,Packet packet)=>ReceiveTrainingEquipmentOrOther(lease,packet);
}
