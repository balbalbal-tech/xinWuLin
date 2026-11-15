global using System;
global using System.Linq;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
class Checks {
 static void Check(bool x,string label){if(!x)throw new Exception(label);Console.WriteLine(label);}
 static OrdinarySparringState State(int hits)=>new(){CharacterId=1,Generation=1,ActorRevision=2+hits,PlayerRevision=2+hits,PositionRevision=2+hits,MovementSession=new string('a',32),Saved=true,Enrolled=true,Completed=hits==5,HitCount=hits,PlayerHp=100-5*Math.Min(hits,4),PlayerMaxHp=100,ServerUnixMs=10000,NextAttackUnixMs=10000,CanAttack=hits<5,Target=new(new string('b',32),1,new Vec3(0,0,0),50-hits*10,50)};
 static void Main(){
  for(int i=0;i<=5;i++){var s=State(i);Check(OrdinarySparringEnvelope.Valid(s),"valid-state-"+i);var reply=new OrdinarySparringReply{RequestId=new string('c',32),RequestOp=OrdinarySparringOp.Read,Accepted=true,Saved=true,WasReplay=false,Code="",State=s};Check(OrdinarySparringEnvelope.TryRead(new Packet(OrdinarySparringOp.Reply,WireJson.Encode(reply)),out var got)&&got==reply,"wire-state-"+i);if(i>0)Check(OrdinarySparringEnvelope.Follows(s,State(i-1)),"advance-"+i);}
  var packetValue=new OrdinarySparringReply{RequestId=new string('c',32),RequestOp=OrdinarySparringOp.Read,Accepted=true,Saved=true,State=State(0)};
  var obj=System.Text.Json.Nodes.JsonNode.Parse(WireJson.Encode(packetValue))!.AsObject();obj.Remove("version");
  Check(!OrdinarySparringEnvelope.TryRead(new Packet(OrdinarySparringOp.Reply,System.Text.Encoding.UTF8.GetBytes(obj.ToJsonString())),out _),"reject-missing-version");
  obj["version"]=2;Check(!OrdinarySparringEnvelope.TryRead(new Packet(OrdinarySparringOp.Reply,System.Text.Encoding.UTF8.GetBytes(obj.ToJsonString())),out _),"reject-wrong-version");
  Check(!OrdinarySparringEnvelope.Valid(State(5) with{PlayerHp=75}),"reject-last-counter");
  Check(!OrdinarySparringEnvelope.Follows(State(2) with{Target=State(2).Target! with{EncounterId=new string('d',32)}},State(1)),"reject-encounter-change");
  Check(!OrdinarySparringEnvelope.Follows(State(1),State(2)),"reject-hit-rollback");
  Check(!OrdinarySparringEnvelope.Follows(State(2) with{ActorRevision=2},State(1)),"reject-actor-rollback");
  Check(!OrdinarySparringEnvelope.Valid(State(5) with{CanAttack=true}),"reject-completed-attack");
  Check(!OrdinarySparringEnvelope.Valid(State(1) with{Saved=false}),"reject-unsaved-attack");
  Check(!OrdinarySparringEnvelope.Valid(State(1) with{ServerUnixMs=9999}),"reject-cooldown-attack");
  Check(!OrdinarySparringEnvelope.Valid(State(1) with{Code="blocked"}),"reject-blocked-attack");
  Check(!OrdinarySparringEnvelope.Valid(State(1) with{Target=State(1).Target! with{Hp=50}}),"reject-target-hp");
  // Recovery remains an exact authenticated cumulative projection, never arbitrary HP.
  var injured=State(1);
  var healed=injured with{ActorRevision=4,PlayerRevision=4,PositionRevision=4,RecoveredHpTotal=5,PlayerHp=100};
  Check(OrdinarySparringEnvelope.Valid(healed),"valid-hit1-heal5-hp100");
  Check(OrdinarySparringEnvelope.Follows(healed,injured),"advance-healing-both-revisions");
  var healedReply=new OrdinarySparringReply{RequestId=new string('c',32),RequestOp=OrdinarySparringOp.Read,Accepted=true,Saved=true,State=healed};
  Check(OrdinarySparringEnvelope.TryRead(new Packet(OrdinarySparringOp.Reply,WireJson.Encode(healedReply)),out var healedWire)&&healedWire==healedReply,"wire-healed-state");
  var second=State(2) with{ActorRevision=5,PlayerRevision=5,PositionRevision=5,RecoveredHpTotal=5,PlayerHp=95};
  Check(OrdinarySparringEnvelope.Follows(second,healed),"advance-hit2-after-heal-hp95");
  Check(!OrdinarySparringEnvelope.Follows(second with{RecoveredHpTotal=4,PlayerHp=94},healed),"reject-recovery-total-decrease");
  Check(!OrdinarySparringEnvelope.Valid(healed with{RecoveredHpTotal=6,PlayerHp=101}),"reject-recovery-exceeds-damage");
  Check(!OrdinarySparringEnvelope.Follows(healed with{ActorRevision=injured.ActorRevision},injured),"reject-heal-without-actor-increment");
  Check(!OrdinarySparringEnvelope.Follows(healed with{PlayerRevision=injured.PlayerRevision,PositionRevision=injured.PositionRevision},injured),"reject-heal-without-player-increment");
 }
}
