using System;
using System.IO;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal partial class NewConfiguredWorldMain
{
 private void ReceiveTrainingEquipmentOrOther(NewKillTaskInboundLease captured,Packet packet)
 {
  if(packet.Opcode!=NewTrainingEquipmentProtocol.Reply){ReceiveInventoryOrOther(captured,packet);return;}
  if(!trainingEquipmentNegotiated)throw new InvalidDataException("training_equipment_reply_not_negotiated");
  if(!ReferenceEquals(captured.Transport,connection)||captured.LocalGeneration!=generation||!connection.IsReceiveGeneration(captured.ReceiveGeneration))return;
  var reply=NewTrainingEquipmentProtocol.DecodeReply(packet.Payload);trainingEquipment.Receive(reply,TrainingEquipmentReplyContext);RefreshTrainingEquipment();
  if(reply.Accepted&&reply.Code=="committed")manualLevel.RequestRefresh();
 }
}
