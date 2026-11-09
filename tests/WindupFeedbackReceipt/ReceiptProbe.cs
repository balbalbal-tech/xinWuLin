using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
using System.Text.Json;
static class ReceiptProbe
{
 internal static void Run()
 {
  int checks=0;void Check(bool v,string message){if(!v)throw new Exception(message);checks++;}
  var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));var map=new NewAll31ClientMapRegistry(registry,36);uint id=map.Candidates.Keys.First();
  string instance=new('a',32),zero=new('b',64),one=new('c',64);
  var scope=new NewAll31ClientScope(1,36,map.RuntimeMapId,1,1,instance);
  NewConfiguredAll31HealthSnapshot Snapshot(long rev,int hp)=>new(1,36,map.RuntimeMapId,1,1,instance,rev,NewConfiguredAll31CombatProtocol.RegistrySha256,map.SubsetSha256,rev==0?zero:one,map.Candidates.Keys.Order().Select(x=>new NewConfiguredAll31HealthRow(x,1,$"{instance}:{x}:1",x==id?rev+1:1,x==id?hp:100,100)).ToArray());
  var before=Snapshot(0,100);var after=Snapshot(1,75);
  void Publish(NewAll31CombatClientState s,NewConfiguredAll31HealthSnapshot snapshot)
  {
   int count=snapshot.Rows.Length,pages=(count+31)/32;for(int i=0;i<pages;i++)
   {
    var p=new NewConfiguredAll31HealthPage(1,36,map.RuntimeMapId,1,1,instance,snapshot.CombatRevision,NewConfiguredAll31CombatProtocol.RegistrySha256,map.SubsetSha256,snapshot.Checkpoint,NewConfiguredAll31CombatProtocol.Hash(snapshot),i,pages,count,snapshot.Rows.Skip(i*32).Take(32).ToArray());
    Check(s.AcceptHealth(scope,p)==(i==pages-1),"only complete ordered health publishes");
   }
  }
  NewAll31CombatClientState State(){var s=new NewAll31CombatClientState();s.Bind(scope,map,before.Rows.Select(r=>new NewAll31InitialLife(r.EntityId,1,true)));Publish(s,before);return s;}
  NewConfiguredAll31AttackResult Result(NewConfiguredAll31Attack r,NewFieldWindupHitFeedback? f)=>new(1,r.RequestSequence,36,1,1,"Committed",instance,1,one){WindupFeedback=f};
  foreach(string outcome in new[]{"Interrupted","Protected"})foreach(bool interim in new[]{false,true})
  {
   var s=State();var r=s.TryAttack(scope,id,1,true,4)!;Check(r is not null,"request issued");if(interim){Publish(s,before);Check(s.AttackPending,"same revision full health keeps pending");}
   var f=new NewFieldWindupHitFeedback(id,1,4,12,outcome);var result=Result(r!,f);
   var wire=JsonSerializer.SerializeToUtf8Bytes(result,NewConfiguredWorldContract.Json);var decoded=JsonSerializer.Deserialize<NewConfiguredAll31AttackResult>(wire,NewConfiguredWorldContract.Json)!;
   Check(s.AcceptResult(scope,decoded,true,4),"wire result accepted");Check(s.TakeWindupFeedback(4) is null,"no notice before complete health");Publish(s,after);Check(s.TakeWindupFeedback(4)==f,"exact receipt only after complete HP");Check(s.TakeWindupFeedback(4) is null,"notice single consumption");Check(!s.AcceptResult(scope,decoded,true,4),"duplicate ignored");
  }
  foreach(string mutation in new[]{"unknown","entity","generation","player","intent","unnegotiated","currentlife","rejected","miss","instance"})
  {
   var s=State();var request=s.TryAttack(scope,id,1,true,4)!;var f=new NewFieldWindupHitFeedback(id,1,4,12,"Protected");
   f=mutation switch{"unknown"=>f with{Outcome="Unknown"},"entity"=>f with{EntityId=id+1},"generation"=>f with{Generation=2},"player"=>f with{PlayerLife=5},"intent"=>f with{IntentId=0},_=>f};
   var r=Result(request,f);if(mutation=="rejected")r=r with{Code="Rejected:cooldown"};if(mutation=="miss")r=r with{SourceDamageOutcome="miss"};if(mutation=="instance")r=r with{CombatInstanceId=new('e',32)};
   bool rejected=false;try{s.AcceptResult(scope,r,mutation!="unnegotiated",mutation=="currentlife"?5:4);}catch(InvalidDataException){rejected=true;}
   Check(rejected&&!s.AttackPending&&!s.HasPublished,"malformed current receipt retires state: "+mutation);
  }
  {
   var s=State();var r=s.TryAttack(scope,id,1,true,4)!;var result=Result(r,new(id,1,4,12,"Protected"));
   Check(!s.AcceptResult(scope with{ConnectionGeneration=2},result,true,4)&&s.AttackPending,"wrong connection cannot clear pending");
   Check(!s.AcceptResult(scope,result with{RequestSequence=r.RequestSequence+1},true,4)&&s.AttackPending,"wrong request cannot clear pending");
   Check(s.AcceptResult(scope,result,true,4),"matching receipt follows stale ones");Publish(s,after);Check(s.TakeWindupFeedback(5) is null,"player death/revive before display discards notice");
  }
  foreach(bool resultFirst in new[]{false,true})
  {
   var s=State();var r=s.TryAttack(scope,id,1,true,4)!;var result=Result(r,new(id,1,4,12,"Protected"));
   if(resultFirst)Check(s.AcceptResult(scope,result,true,4),"result before lifecycle retirement");
   s.RetireWindupFeedback();Check(s.AttackPending,"feedback retirement preserves combat reconciliation");
   if(!resultFirst)Check(s.AcceptResult(scope,result,true,0),"late retired receipt reconciles without notice or disconnect");
   Publish(s,after);Check(s.Ready&&s.TakeWindupFeedback(4) is null&&s.TakeWindupFeedback(5) is null,"death/transfer retired notice never revives");
  }
  foreach(int hp in new[]{100,0})
  {
   var s=State();var r=s.TryAttack(scope,id,1,true,4)!;s.AcceptResult(scope,Result(r,new(id,1,4,12,"Interrupted")),true,4);
   bool rejected=false;try{Publish(s,Snapshot(1,hp));}catch(InvalidDataException){rejected=true;}Check(rejected,"no zero damage or death feedback");
  }
  // Explicit local cancellation leaves the actual pending transaction intact.
  foreach(bool resultFirst in new[]{false,true})
  {
   var s=State();var r=s.TryAttack(scope,id,1,true,4)!;var result=Result(r,null);
   var selection=new NewConfiguredBasicAttackSelection();selection.CaptureIssued(scope,instance,r);
   var click=new NewConfiguredClickAttackIntent();var owner=new NewClickAttackOwner(new object(),1,1,36,1,instance);click.Begin(owner,id,1,100);click.Issued(r.RequestSequence,r.TargetRevision);
   if(resultFirst){s.AcceptResult(scope,result);click.Result(r.RequestSequence,true);}
   // These are the real Clear/Cancel methods called by the Main Escape handler.
   click.Cancel();selection.Clear();
   Check(!click.Active&&!selection.HasSelection&&s.AttackPending,"cancel selection does not cancel pending or committed network transaction");
   Check(s.TryAttack(scope,id,1,true,4) is null,"cancel selection cannot bypass pending gate");
   if(!resultFirst)Check(s.AcceptResult(scope,result),"late actual result after local cancel accepted");
   Publish(s,after);click.Result(r.RequestSequence,true);
   Check(s.Ready&&s.Published[id].Hp==75&&!click.Active&&!selection.TryResolve(scope,instance,s.Published,true,true,out _),"late full health persists actual hit without reselect or repeat");
   Check(!selection.TryResolve(scope with{ConnectionGeneration=2},instance,s.Published,true,true,out _),"new connection does not revive cancelled selection");
  }
  var old=Result(new(1,1,36,1,1,id,1,1),null);Check(!JsonSerializer.Serialize(old,NewConfiguredWorldContract.Json).Contains("windupFeedback"),"legacy null result shape");
  Console.WriteLine($"PASS {checks} actual client state and wire receipt checks; no TCP or Godot process");
 }
}
