using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
using System.Text.Json;
static class Probe
{
 static int n;static void Check(bool ok,string text){if(!ok)throw new Exception(text);Console.WriteLine($"PASS {++n} {text}");}
 static void Reject(Action action,string text){try{action();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException){Check(true,text);return;}throw new Exception("expected rejection:"+text);}
 static NewPreparedStrikeRouteReply Wire(NewPreparedStrikeRouteReply r)=>NewPreparedStrikeClientState.Decode(Jianxia2.Shared.WireJson.Encode(r));
 internal static void Run()
 {
  var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));
  var map=new NewAll31ClientMapRegistry(registry,3);string instance=new('a',32),checkpoint=new('b',64);
  var scope=new NewAll31ClientScope(1,3,1000003,1,1,instance);var rows=map.Candidates.Values.OrderBy(r=>r.EntityId).Select(r=>new NewConfiguredAll31HealthRow(r.EntityId,1,$"{instance}:{r.EntityId}:1",1,100,100)).ToArray();
  var all=new NewAll31CombatClientState();all.Bind(scope,map,rows.Select(r=>new NewAll31InitialLife(r.EntityId,1,true)));
  void Health(long revision,string check,NewConfiguredAll31HealthRow[] values,bool requirePartial)
  {
   var snap=new NewConfiguredAll31HealthSnapshot(1,3,1000003,1,1,instance,revision,NewConfiguredAll31CombatProtocol.RegistrySha256,map.SubsetSha256,check,values);int pages=(values.Length+31)/32;
   for(int page=0;page<pages;page++){
    bool final=all.AcceptHealth(scope,new(1,3,1000003,1,1,instance,revision,NewConfiguredAll31CombatProtocol.RegistrySha256,map.SubsetSha256,check,NewConfiguredAll31CombatProtocol.Hash(snap),page,pages,values.Length,values.Skip(page*32).Take(32).ToArray()));
    Check(final==(page==pages-1),"only complete real-registry health publishes");if(requirePartial&&page<pages-1)Check(!all.Ready,"partial health retains ordinary shared lock");
   }
  }
  Health(0,checkpoint,rows,false);Check(all.Ready,"actual ordinary state ready after full roster health");
  var owner=new NewPreparedStrikeClientOwner(new object(),1,1,new("test-character",2,3,1,instance,1));var state=new NewPreparedStrikeClientState();var open=state.Open(owner,true);
  Check(state.Busy&&!state.Opened,"local Open send does not grant admission");
  Reject(()=>state.Open(owner,true),"same-owner pending Open cannot reset lock");
  state.Accept(owner,Wire(new(open.RequestId,true,"Opened",owner.Scope,null)));Check(state.Opened&&!state.Busy,"real wire Open scope echo admits");
  var attack=all.TryAttack(scope,rows[0].EntityId,1,true)! with{RuntimePoseRevision=1};var prepare=state.Prepare(owner,attack);
  Check(all.AttackPending&&all.TryAttack(scope,rows[1].EntityId,1,true) is null,"prepared reserves actual ordinary sequence and excludes ordinary attack");
  NewPreparedStrikeState St(string phase,string code,NewConfiguredAll31AttackResult? result=null)=>new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,owner.Scope,prepare.Start!.PreparationSequence,attack.RequestSequence,phase,code,phase=="Preparing"?300:0,result);
  state.Accept(owner,Wire(new(prepare.RequestId,true,"Preparing",owner.Scope,St("Preparing","Preparing"))));var cancel=state.Cancel(owner)!;
  Check(state.Busy&&all.AttackPending,"requesting cancel does not release reservation");var cancelled=state.Accept(owner,Wire(new(cancel.RequestId,true,"Cancelled",owner.Scope,St("Cancelled","Cancelled:explicit"))))!;
  Check(all.CancelPreparedReservation(scope,cancelled.AttackSequence)&&all.Ready,"confirmed exact cancellation releases ordinary reservation");
  Check(state.Accept(owner,Wire(new(0,true,"Cancelled:explicit",owner.Scope,cancelled))) is null,"duplicate terminal ignored");
  attack=all.TryAttack(scope,rows[0].EntityId,1,true)! with{RuntimePoseRevision=1};Check(attack.RequestSequence==2,"cancel does not reset ordinary sequence");prepare=state.Prepare(owner,attack);
  state.Accept(owner,Wire(new(prepare.RequestId,true,"Preparing",owner.Scope,St("Preparing","Preparing"))));cancel=state.Cancel(owner)!;
  var result=new NewConfiguredAll31AttackResult(1,attack.RequestSequence,3,1,1,"Committed",instance,1,new string('c',64));
  var committed=state.Accept(owner,Wire(new(0,true,"Committed",owner.Scope,St("Committed","Committed",result))))!;
  Check(all.AcceptResult(scope,committed.AttackResult!)&&!all.Ready,"settlement wins cancellation race and waits full health");
  Check(state.Accept(owner,Wire(new(cancel.RequestId,true,"Terminal",owner.Scope,committed))) is null,"late cancel terminal cannot settle twice");
  Check(!all.CancelPreparedReservation(scope,attack.RequestSequence),"cannot cancel committed ordinary reservation");
  rows[0]=rows[0] with{Hp=75,TargetRevision=2};Health(1,result.Checkpoint,rows,true);Check(all.Ready,"matching complete committed health releases lock");
  var other=owner with{Transport=new object(),ReceiveGeneration=2};Check(state.Accept(other,Wire(new(0,true,"Committed",owner.Scope,committed))) is null,"retired transport result cannot affect new owner");
  state.MarkUnconfirmed();Reject(()=>state.Open(owner,true),"same-owner unknown cannot reopen");Check(state.Unknown,"unknown remains locked");
  state.Retire();Check(!state.Opened&&!state.Busy,"explicit owner retirement clears admission only");
  var denied=new NewPreparedStrikeClientState();open=denied.Open(owner,true);denied.Accept(owner,Wire(new(open.RequestId,false,"Rejected:server_disabled",null,null)));Check(!denied.Enabled&&!denied.Opened,"server disabled does not grant or retry");
  string wire=System.Text.Encoding.UTF8.GetString(Jianxia2.Shared.WireJson.Encode(new NewPreparedStrikeRouteReply(1,true,"Opened",owner.Scope,null)));
  foreach(string invalid in new[]{wire.Replace("\"requestId\":1","\"requestId\":\"1\""),wire.Replace("\"version\":1","\"version\":2"),wire[..^1]+",\"extra\":1}",wire[..^1]+",\"requestId\":1}"})Reject(()=>NewPreparedStrikeClientState.Decode(System.Text.Encoding.UTF8.GetBytes(invalid)),"strict real-wire malformed reply rejected");
  foreach(string invalid in new[]{wire.Replace("\"requestId\":1","\"requestId\":9223372036854775808"),wire[..^1]+",\"deep\":"+new string('[',10)+"0"+new string(']',10)+"}"})Reject(()=>NewPreparedStrikeClientState.Decode(System.Text.Encoding.UTF8.GetBytes(invalid)),"overflow/deep actual wire envelope rejected");
  NewPreparedStrikeClientState Fresh(out NewPreparedStrikeClientOwner owned)
  {
   owned=owner with{Transport=new object()};var c=new NewPreparedStrikeClientState();var q=c.Open(owned,true);c.Accept(owned,Wire(new(q.RequestId,true,"Opened",owned.Scope,null)));return c;
  }
  {
   var c=Fresh(out var owned);var q=c.Prepare(owned,attack);
   var preparing=new NewPreparedStrikeState(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,owned.Scope,q.Start!.PreparationSequence,attack.RequestSequence,"Preparing","Preparing",300,null);
   c.Accept(owned,Wire(new(q.RequestId,true,"Preparing",owned.Scope,preparing)));var cq=c.Cancel(owned)!;
   var end=preparing with{Phase="Cancelled",Code="Cancelled:moving",RemainingMilliseconds=0};
   Check(c.Accept(owned,Wire(new(0,true,end.Code,owned.Scope,end)))==end,"cancel event may arrive before acknowledgement");
   _=c.Prepare(owned,attack with{RequestSequence=attack.RequestSequence+1});
   Check(c.Accept(owned,Wire(new(cq.RequestId,true,"Terminal",owned.Scope,end))) is null&&c.Busy,"old cancel acknowledgement cannot release new preparation");
  }
  foreach(bool negativeRemaining in new[]{false,true})
  {
   var c=Fresh(out var owned);var q=c.Prepare(owned,attack);
   var bad=new NewPreparedStrikeState(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,owned.Scope,q.Start!.PreparationSequence,attack.RequestSequence,"Preparing","Preparing",negativeRemaining?-1:300,null);
   Reject(()=>c.Accept(owned,Wire(new(negativeRemaining?q.RequestId:-1,true,"Preparing",owned.Scope,bad))),"negative request/remaining fails locked");Check(c.Unknown,"malformed pending reply retains unknown lock");
  }
  using(var scenarios=JsonDocument.Parse(File.ReadAllBytes("tests/ConfiguredPreparedStrikeClient/runtime/route-wire.json")))
  foreach(var scenario in scenarios.RootElement.EnumerateArray())
  {
   var client=new NewPreparedStrikeClientState();var opened=NewPreparedStrikeClientState.Decode(scenario.GetProperty("open").GetBytesFromBase64());
   var actualOwner=new NewPreparedStrikeClientOwner(new object(),1,1,opened.Scope!);client.Open(actualOwner,true);client.Accept(actualOwner,opened);
   var start=scenario.GetProperty("start").Deserialize<NewPreparedStrikeStart>(new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
   client.Prepare(actualOwner,start.Attack);client.Accept(actualOwner,NewPreparedStrikeClientState.Decode(scenario.GetProperty("preparing").GetBytesFromBase64()));
   Check(client.Cancel(actualOwner) is not null,"actual route scenario cancellation request allocated");
   var terminal=client.Accept(actualOwner,NewPreparedStrikeClientState.Decode(scenario.GetProperty("cancelled").GetBytesFromBase64()));
   Check(terminal?.Phase==(scenario.GetProperty("settle").GetBoolean()?"Committed":"Cancelled")&&!client.Unknown,"actual route operation envelope and nested state accepted");
   if(scenario.GetProperty("terminal").ValueKind!=JsonValueKind.Null)Check(client.Accept(actualOwner,NewPreparedStrikeClientState.Decode(scenario.GetProperty("terminal").GetBytesFromBase64())) is null,"actual route terminal event after cancel terminal does not settle twice");
  }
  Console.WriteLine($"PASS {n} client component checks; no complete Main/Godot/TCP execution");
 }
}
