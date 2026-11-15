global using System.Collections.Generic;
global using System;
global using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.BusinessHost.OrdinaryLoafDiscard;
// Synthetic values: actual Plan/Envelope methods, not authenticated receipts or a root.
static class LoafChecks
{
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static bool Read(byte[] bytes)=>OrdinaryLoafDiscardEnvelope.TryRead(new(OrdinaryLoafDiscardOp.Reply,bytes),out _);
 static void Main()
 {
  var q=new OrdinaryLoafDiscardCommand(1,10,20,127,1,1,0);
  Check(OrdinaryLoafDiscardPlan.TryPlan(q,10,20,127,2,100,3,out var change)&&change==new OrdinaryLoafDiscardPlan.Change(11,21,128,2)&&!OrdinaryLoafDiscardPlan.TryPlan(q with{ExpectedDiscardRevision=128},10,20,128,2,100,3,out _),"127 to 128 terminal boundary");
  Check(!OrdinaryLoafDiscardPlan.TryPlan(q,11,20,127,2,100,3,out _)&&!OrdinaryLoafDiscardPlan.TryPlan(q with{ExpectedActorRevision=long.MaxValue},10,long.MaxValue,127,2,100,0,out _)&&!OrdinaryLoafDiscardPlan.TryPlan(q,10,20,127,2,13,3,out _),"exact cuts, overflow and reserved commands reject");
  var intent=new OrdinaryLoafDiscardIntent{AdmissionToken=new('a',64),MovementSession=new('b',32),PositionRevision=10,GsMap=204,Command=q};
  var ack=new OrdinaryLoafDiscardAcknowledgement{OriginalRequestId=new('c',32),Intent=intent,DiscardRevision=128,PlayerRevision=11,ActorRevision=21};
  var reply=new OrdinaryLoafDiscardReply{RequestId=new('d',32),RequestOpcode=OrdinaryLoafDiscardOp.Check,Accepted=true,Saved=true,Outcome="committed",Acknowledgement=ack};
  Check(Read(WireJson.Encode(reply))&&WireJson.Decode<OrdinaryLoafDiscardReply>(WireJson.Encode(reply)).Acknowledgement==ack&&!Read(WireJson.Encode(reply with{Acknowledgement=ack with{ActorRevision=22}})),"full intent acknowledgement and exact after cuts");
  var node=JsonNode.Parse(WireJson.Encode(reply))!;node["acknowledgement"]!["intent"]!.AsObject().Remove("admissionToken");
  var text=Encoding.UTF8.GetString(WireJson.Encode(reply));
  Check(!Read(Encoding.UTF8.GetBytes(node.ToJsonString()))&&!Read(Encoding.UTF8.GetBytes(text.Replace("\"saved\":true","\"saved\":true,\"saved\":true")))&&!Read(Encoding.UTF8.GetBytes(text.Replace("\"bagCell\":0","\"bagCell\":0,\"bagCell\":0"))),"missing intent and duplicate top or nested fields reject");
  var state=new OrdinaryLoafDiscardState{CharacterId=uint.MaxValue,Generation=1,ActorRevision=long.MaxValue,PlayerRevision=long.MaxValue,PositionRevision=long.MaxValue,GsMap=204,MovementSession=new('f',32),AdmissionToken=new('e',64),Saved=true,Completed282=true,DiscardRevision=128,Code=new('x',128),Items=Enumerable.Range(0,64).Select(i=>new OrdinaryLoafDiscardItem(long.MaxValue-i,1,i)).ToArray()};
  var bytes=WireJson.Encode(reply with{State=state,Code=new('x',128)});
  // Independent width witness only, deliberately not an admissible game state.
  var widthCommand=new OrdinaryLoafDiscardCommand(int.MaxValue,long.MaxValue,long.MaxValue,int.MaxValue,long.MaxValue,int.MaxValue,int.MaxValue);
  var widthIntent=intent with{PositionRevision=long.MaxValue,GsMap=int.MaxValue,Command=widthCommand};
  var widthAck=ack with{Intent=widthIntent,DiscardRevision=int.MaxValue,PlayerRevision=long.MaxValue,ActorRevision=long.MaxValue};
  var widthState=state with{Generation=int.MaxValue,GsMap=int.MaxValue,Saved=false,Completed282=false,CanDiscard=false,DiscardRevision=int.MaxValue,Items=Enumerable.Range(0,64).Select(_=>new OrdinaryLoafDiscardItem(long.MaxValue,int.MaxValue,int.MaxValue)).ToArray()};
  var widthBytes=WireJson.Encode(reply with{Version=int.MaxValue,RequestOpcode=ushort.MaxValue,Accepted=false,Saved=false,WasReplay=false,Outcome="not_committed",Code=new('x',128),State=widthState,Acknowledgement=widthAck});
  Check(Read(bytes)&&bytes.Length<=OrdinaryLoafDiscardContract.ReplyBytes&&widthBytes.Length<=OrdinaryLoafDiscardContract.ReplyBytes,"valid 64-item sample and separate maximum-width witness within cap");Console.WriteLine("valid sample bytes="+bytes.Length+"; synthetic width witness bytes="+widthBytes.Length);
  Check(!OrdinaryLoafDiscardEnvelope.Valid(state with{Items=state.Items.Concat([state.Items[0]]).ToArray()})&&!OrdinaryLoafDiscardEnvelope.IntentValid(intent with{PositionRevision=11})&&!Read(WireJson.Encode(reply with{Saved=false})),"bounded items, scope and committed saved required");
 }
}
