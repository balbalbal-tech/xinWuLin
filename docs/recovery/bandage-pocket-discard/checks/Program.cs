using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
// Synthetic wire shapes only. No Host, Store, UI, sockets or disposal execution.
static class PocketDiscardWireChecks
{
 static int count;
 static void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine("PASS "+name);count++;}
 static bool MissingItem(string field)
 {
  var node=JsonNode.Parse(WireJson.Encode(new OrdinaryBandagePocketDiscardItem(1,1,0,"自制绷带")))!.AsObject();node.Remove(field);
  try{WireJson.Decode<OrdinaryBandagePocketDiscardItem>(System.Text.Encoding.UTF8.GetBytes(node.ToJsonString()));return false;}catch(JsonException){return true;}
 }
 static void Main()
 {
  var item=new OrdinaryBandagePocketDiscardItem(1,1,0,"自制绷带");Check(WireJson.Decode<OrdinaryBandagePocketDiscardItem>(WireJson.Encode(item))==item,"explicit bag cell zero round trips");
  Check(new[]{"instanceId","generation","bagCell","name"}.All(MissingItem),"all four missing item fields reject, including bag cell");
  var command=new OrdinaryBandageDiscardCommand(1,10,11,0,0,1,1);
  var request=new OrdinaryBandagePocketDiscardRequest{RequestId=new string('a',32),Session=new string('b',32),MovementSession=new string('c',32),PositionRevision=11,Command=command};
  Check(WireJson.Decode<OrdinaryBandagePocketDiscardRequest>(WireJson.Encode(request))==request,"mutation keeps exact session nonce and old command");
  var check=new OrdinaryBandagePocketDiscardCheck{RequestId=new string('d',32),OriginalRequestId=request.RequestId,Command=command};var bytes=WireJson.Encode(check);var decoded=WireJson.Decode<OrdinaryBandagePocketDiscardCheck>(bytes);using(var doc=JsonDocument.Parse(bytes))Check(decoded==check&&decoded.RequestId!=decoded.OriginalRequestId&&!doc.RootElement.TryGetProperty("session",out _)&&!doc.RootElement.TryGetProperty("movementSession",out _),"query identity is separate and needs no retired session");
  var state=new OrdinaryBandagePocketDiscardState{CharacterId=uint.MaxValue,Generation=int.MaxValue,ActorRevision=long.MaxValue,PlayerRevision=long.MaxValue,PositionRevision=long.MaxValue,GsMap=204,MovementSession=new string('f',32),Session=new string('e',32),Saved=true,CanDiscard=false,Code=new string('x',256),DiscardRevision=64,Items=Enumerable.Range(0,64).Select(i=>new OrdinaryBandagePocketDiscardItem(long.MaxValue-i,1,i,"自制绷带")).ToArray()};
  var reply=new OrdinaryBandagePocketDiscardReply{RequestId=new string('a',64),RequestOpcode=OrdinaryBandagePocketDiscardOp.Check,Accepted=true,Saved=true,WasReplay=true,Outcome="committed",Code=new string('x',256),State=state,Acknowledgement=new(request.RequestId,command,1)};bytes=WireJson.Encode(reply);var roundtrip=WireJson.Decode<OrdinaryBandagePocketDiscardReply>(bytes);
  Check(bytes.Length<=32768&&roundtrip.State!.Items.Count==64&&roundtrip.State.Items[0].BagCell==0&&roundtrip.State.Items[63].BagCell==63&&roundtrip.Acknowledgement==reply.Acknowledgement,"64 fixed-name entries plus ack remain within envelope budget");
  bool required=true;foreach(var field in new[]{"saved","canDiscard","items","session"}){var node=JsonNode.Parse(WireJson.Encode(state))!.AsObject();node.Remove(field);try{WireJson.Decode<OrdinaryBandagePocketDiscardState>(System.Text.Encoding.UTF8.GetBytes(node.ToJsonString()));required=false;}catch(JsonException){}}
  Check(required,"required state facts are not supplied by defaults");
  Console.WriteLine(count+" groups; Shared WireJson and DTO schema only, not envelope admission or real disposal");
 }
}
