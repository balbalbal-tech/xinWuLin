using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Checks
{
 static void Yes(bool v,string code){if(!v)throw new Exception(code);}
 static void Reject(Action action,string code){try{action();}catch(InvalidDataException){return;}throw new Exception(code);}
 static void Main()
 {
  object transport=new();var s=new NewTravelResultClientState();string hash=new('a',64);
  var a=new NewTravelAgreement(1,NewConfiguredTravelResultProtocol.Mode,new('b',32),"character",7,hash,hash,hash);
  s.Admit(transport,2,3,a);s.ObserveLife(1);
  var owner=new NewOrdinaryPlayerLifeScope("character",7,1,1000001,4,new('c',32));
  var target=new NewTravelTarget("portal",42,43,2,1000002,0);
  var q=s.Begin(transport,2,3,owner,1,10,target);
  Yes(s.Blocked&&s.Latest!.State==NewTravelResultClientState.Phase.SendUnconfirmed,"before_send");
  Reject(()=>s.Begin(transport,2,3,owner,1,10,target),"no_parallel");
  var unknown=new NewTravelCorrelatedResult(q,NewTravelOutcome.OutcomeUnknown,"uncertain");
  Yes(s.Accept(new object(),2,3,unknown) is null,"old_transport");
  Yes(s.Accept(transport,2,4,unknown) is null,"old_receive");
  s.Accept(transport,2,3,unknown);Yes(s.Blocked,"server_unknown");
  Reject(()=>s.Accept(transport,2,3,new(q,NewTravelOutcome.NotCommitted,"no")),"unknown_no_downgrade");
  var done=new NewTravelCorrelatedResult(q,NewTravelOutcome.Committed,"committed",new(2,1000002,5,11,20,30));
  s.Accept(transport,2,3,done);Yes(!s.Blocked&&s.Latest!.State==NewTravelResultClientState.Phase.Committed,"promote");
  Yes(s.Accept(transport,2,3,done) is null,"duplicate");
  Reject(()=>s.Accept(transport,2,3,unknown),"committed_no_downgrade");
  Reject(()=>s.Admit(transport,2,3,a),"duplicate_join");
  s.ObserveLife(2);var q2=s.Begin(transport,2,3,owner,2,12,target);Yes(q2.RequestId==2,"life_preserves_highwater");
  Yes(s.Accept(transport,2,3,done) is null,"old_life");
  Reject(()=>s.Accept(transport,2,3,new(q2 with{Target=target with{SpawnId=99}},NewTravelOutcome.NotCommitted,"no")),"fingerprint");
  s.Accept(transport,2,3,new(q2,NewTravelOutcome.NotCommitted,"not_committed"));Yes(!s.Blocked,"explicit_noncommit");
  var json=JsonSerializer.SerializeToUtf8Bytes(done,NewConfiguredWorldContract.Json);
  Yes(NewConfiguredTravelResultProtocol.Decode<NewTravelCorrelatedResult>(json)==done,"codec");
  string legacy=JsonSerializer.Serialize(new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"a","n",hash,"t"),NewConfiguredWorldContract.Json);
  Yes(!legacy.Contains("travelResult"),"default_off_json");
  s.Retire();Yes(s.Agreement is null&&s.Latest is null,"retire");
  Console.WriteLine("PASS actual client correlation model and protocol; no Main, Store, Godot or network execution");
 }
}
