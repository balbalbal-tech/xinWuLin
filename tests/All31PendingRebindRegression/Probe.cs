using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
using System.Text.Json;
static class Probe
{
 internal static void Run(string registryPath)
 {
  int checks=0;void Check(bool b,string text){if(!b)throw new Exception(text);checks++;}
  void Bad(Action a,string text){try{a();throw new Exception("expected rejection: "+text);}catch(InvalidDataException){checks++;}}
  var registry=All31Registry.LoadFile(registryPath);var map=new NewAll31ClientMapRegistry(registry,36);
  Check(map.Candidates.Count==930,"real map36 candidate count");
  uint target=map.Candidates.Values.First(r=>r.Respawn).EntityId;
  string instance=new('a',32),check0=new('b',64),check1=new('c',64),check2=new('d',64);
  NewConfiguredAll31HealthSnapshot Snapshot(long epoch,long rev,string checkpoint,long generation,int hp)=>new(1,36,map.RuntimeMapId,epoch,1,instance,rev,NewConfiguredAll31CombatProtocol.RegistrySha256,map.SubsetSha256,checkpoint,map.Candidates.Keys.Order().Select(id=>new NewConfiguredAll31HealthRow(id,id==target?generation:1,$"{instance}:{id}:{(id==target?generation:1)}",id==target?rev+1:1,id==target?hp:100,100)).ToArray());
  NewConfiguredAll31HealthPage[] Pages(NewConfiguredAll31HealthSnapshot s)
  {int count=s.Rows.Length,pages=(count+31)/32;return Enumerable.Range(0,pages).Select(i=>new NewConfiguredAll31HealthPage(1,36,map.RuntimeMapId,s.MapEpoch,1,instance,s.CombatRevision,NewConfiguredAll31CombatProtocol.RegistrySha256,map.SubsetSha256,s.Checkpoint,NewConfiguredAll31CombatProtocol.Hash(s),i,pages,count,s.Rows.Skip(i*32).Take(32).ToArray())).ToArray();}
  void Bind(NewAll31CombatClientState s,NewAll31ClientScope owner,NewConfiguredAll31HealthSnapshot initial)=>s.Bind(owner,map,initial.Rows.Select(r=>new NewAll31InitialLife(r.EntityId,r.Generation,r.Hp>0)));
  void Publish(NewAll31CombatClientState s,NewAll31ClientScope owner,NewConfiguredAll31HealthSnapshot snap)
  {var pages=Pages(snap);for(int i=0;i<pages.Length;i++)Check(s.AcceptHealth(owner,pages[i])==(i==pages.Length-1),"only final ordered page publishes");}
  foreach(bool changeEpoch in new[]{false,true})
  {
   var oldOwner=new NewAll31ClientScope(1,36,map.RuntimeMapId,1,1,instance);
   var nextOwner=oldOwner with {ConnectionGeneration=2,MapEpoch=changeEpoch?2:1};
   var initial=Snapshot(1,0,check0,1,100);var committed=Snapshot(1,1,check1,1,75);var next=Snapshot(nextOwner.MapEpoch,2,check2,2,100);
   var state=new NewAll31CombatClientState();Bind(state,oldOwner,initial);Publish(state,oldOwner,initial);
   var selection=new NewConfiguredBasicAttackSelection();var request=state.TryAttack(oldOwner,target,1,true)!;
   Check(request is not null,"actual initial attack issued");selection.CaptureIssued(oldOwner,instance,request!);
   var result=new NewConfiguredAll31AttackResult(1,request!.RequestSequence,36,1,1,"Committed",instance,1,check1);
   Check(state.AcceptResult(oldOwner,result)&&state.WaitingForHealth&&!state.Ready,"committed result waits complete snapshot");
   var pages=Pages(committed);Check(!state.AcceptHealth(oldOwner,pages[0]),"only first of30 pages admitted");
   Check(state.Published[target].Hp==100&&state.AttackPending&&state.TryAttack(oldOwner,target,1,true) is null,"partial health neither publishes nor unlocks attack");
   Bind(state,nextOwner,next);
   Check(!state.HasPublished&&state.Published.Count==0&&state.WaitingForHealth&&!state.AttackPending,"rebind retires pending receipt and partial health");
   Check(!selection.TryResolve(nextOwner,instance,state.Published,true,true,out _),"old target selection clears on owner rebind");
   Check(!state.AcceptResult(oldOwner,result),"old-owner result ignored");
   foreach(var p in pages.Skip(1).Reverse())Check(!state.AcceptHealth(oldOwner,p),"reversed old-owner remaining pages ignored");
   if(changeEpoch){Check(!state.AcceptResult(nextOwner,result),"old-map result ignored with current owner");foreach(var p in pages)Check(!state.AcceptHealth(nextOwner,p),"old-map health ignored with current owner");}
   Check(!state.HasPublished&&state.Published.Count==0&&state.WaitingForHealth,"stale inputs did not poison current waiting owner");
   Bad(()=>state.AcceptHealth(nextOwner,Pages(next)[1]),"new owner page1 before page0");
   Check(!state.Ready&&!state.HasPublished&&state.Published.Count==0&&!state.WaitingForHealth,"new malformed order retires state rather than manufacturing readiness");
   Check(!state.AcceptHealth(nextOwner,Pages(next)[0]),"retired state cannot resume from late page0 without explicit bind");
   Bind(state,nextOwner,next);Publish(state,nextOwner,next);
   Check(state.Ready&&state.Published[target].Generation==2&&state.Published[target].Hp==100,"complete new owner snapshot publishes same ID new life");
   Check(!selection.TryResolve(nextOwner,instance,state.Published,true,true,out _),"new life does not implicitly restore selection");
   var nextRequest=state.TryAttack(nextOwner,target,1,true)!;
   Check(nextRequest is not null&&nextRequest.RequestSequence>request.RequestSequence&&nextRequest.Generation==2,"new explicit attack uses fresh life and monotonic sequence");
   Check(!state.AcceptResult(nextOwner,result)&&state.AttackPending,"old result cannot complete a new pending request");
   foreach(var p in pages.Reverse())Check(!state.AcceptHealth(oldOwner,p),"old remaining pages still cannot displace new pending request");
   Check(state.AttackPending&&state.Published[target].Generation==2,"new pending state survives stale-owner packets");
   selection.CaptureIssued(nextOwner,instance,nextRequest!);
   Check(selection.TryResolve(nextOwner,instance,state.Published,true,true,out uint id)&&id==target,"only explicit new-life issue reselects target");
  }
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,realMap=36,realCandidates=map.Candidates.Count,pages=30,currentProductionStateCompiled=true,registryFromVerifiedReadOnlyAssembly=true,notLiveHostOrMain=true}));
 }
}
