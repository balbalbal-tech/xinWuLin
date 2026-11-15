using System;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;

void Check(bool ok,string name){if(!ok)throw new Exception(name);}
T Round<T>(ushort op,T value)=>new Packet(op,WireJson.Encode(value)).Json<T>();
var identity=new OrdinaryQuest293Identity("NEW-ordinary-quest293-fresh-v1",1,"aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0");
var w=new ClientPredicates.Expected(new('a',32),7,1);
var initial=new OrdinaryQuest295State{RequestId=w.Id,CharacterId=7,Generation=1,ActorRevision=10,PlayerRevision=20,Identity=identity,Completion294Sha256=new('b',64),Saved=true};
var accepted=initial with{AcceptanceSha256=new('c',64),ActorRevision=11,PlayerRevision=21};
var completed=accepted with{CompletionSha256=new('d',64),ActorRevision=12,PlayerRevision=22};
foreach(var state in new[]{initial,accepted,completed}){
 var decoded=Round(OrdinaryQuest295Op.State,state);
 Check(decoded==state&&ClientPredicates.State(decoded,w),"actual state wire and client predicate");
 var json=JsonNode.Parse(WireJson.Encode(state))!.AsObject();
 Check(json.ContainsKey("acceptanceSha256")&&json.ContainsKey("completionSha256"),"nullable required fields explicit");
}
var disabled=new OrdinaryQuest295State{RequestId=w.Id,Code="quest295_disabled",Saved=true};
Check(Round(OrdinaryQuest295Op.State,disabled)==disabled&&!ClientPredicates.State(disabled,w),"disabled wire reaches unavailable branch");
foreach(var bad in new[]{initial with{Version=2},initial with{RequestId="old"},initial with{CharacterId=8},initial with{Generation=2},initial with{ActorRevision=0},initial with{Identity=identity with{SourceSha256=new('f',64)}}})
 Check(!ClientPredicates.State(Round(OrdinaryQuest295Op.State,bad),w),"foreign state rejected");
var missing=JsonNode.Parse(WireJson.Encode(initial))!.AsObject();missing.Remove("completion294Sha256");
bool missingRejected=false;try{_=WireJson.Decode<OrdinaryQuest295State>(System.Text.Encoding.UTF8.GetBytes(missing.ToJsonString()));}catch(JsonException){missingRejected=true;}Check(missingRejected,"JsonRequired real decoder");
foreach(var action in new[]{OrdinaryQuest295Action.Accept,OrdinaryQuest295Action.Finish}){
 var command=new OrdinaryQuest295Command(new('e',32),7,1,10,20,identity,new('b',64),action==OrdinaryQuest295Action.Accept?null:new('c',64));
 var attempted=new OrdinaryQuest295WireCommand{RequestId=w.Id,Action=action,Command=command};
 Check(Round(OrdinaryQuest295Op.Commit,attempted)==attempted,"request exact nested nonce roundtrip");
 var reply=new OrdinaryQuest295Reply(command,action,OrdinaryQuest295Outcome.Committed,"",new('d',64),11,21);
 var wire=new OrdinaryQuest295WireReply{RequestId=w.Id,Reply=reply};
 Check(ClientPredicates.Reply(Round(OrdinaryQuest295Op.Reply,wire),w,attempted),"committed envelope");
 var denied=wire with{Reply=reply with{Outcome=OrdinaryQuest295Outcome.NotCommitted,Code="quest295_contact_required",ReceiptSha256=null,ActorRevision=0,PlayerRevision=0}};
 Check(ClientPredicates.Reply(Round(OrdinaryQuest295Op.Reply,denied),w,attempted),"notcommitted envelope");
 var unknown=wire with{Reply=reply with{Outcome=OrdinaryQuest295Outcome.OutcomeUnknown,Code="persist_unknown",ReceiptSha256=null,ActorRevision=0,PlayerRevision=0}};
 Check(ClientPredicates.Reply(Round(OrdinaryQuest295Op.Reply,unknown),w,attempted),"unknown retained path envelope");
 foreach(var bad in new[]{wire with{RequestId="old"},wire with{Reply=reply with{Request=command with{RequestId="wrong"}}},wire with{Reply=reply with{ActorRevision=12}},wire with{Reply=reply with{ReceiptSha256=""}},denied with{Reply=denied.Reply with{Code=""}}})
  Check(!ClientPredicates.Reply(Round(OrdinaryQuest295Op.Reply,bad),w,attempted),"mismatched reply rejected");
}
Console.WriteLine("PASS actual295 Shared DTO / WireJson / Packet roundtrip and exact client wire predicates: three success phases, disabled, ownership/required fields, accept/finish committed/notcommitted/unknown and stale/malformed replies.");
Console.WriteLine("BOUNDARY expected owner is an outer facade; no BusinessMain lifecycle/UI/authority/Store/Host/native execution. Not a real network or transaction test.");
