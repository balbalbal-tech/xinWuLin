using Jianxia2.Client.Business;
using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
static class Probe
{
 internal static void Run(string registryPath)
 {
  int checks=0;void Check(bool b,string text){checks++;if(!b)throw new Exception(text);}
  var registry=All31Registry.LoadFile(registryPath);var map=new NewAll31ClientMapRegistry(registry,36);
  uint target=map.Candidates.Keys.First();string instance=new('a',32),checkpoint=new('b',64);
  var owner=new MotionScope(1,36,map.RuntimeMapId,1,instance);
  var before=new NewConfiguredAll31HealthRow(target,1,$"{instance}:{target}:1",1,25,100);
  var request=new NewConfiguredAll31Attack(1,1,36,1,1,target,1,1);
  var result=new NewConfiguredAll31AttackResult(1,1,36,1,1,"Committed",instance,1,checkpoint);
  NewConfiguredAll31HealthSnapshot Snapshot(int hp,long life=1)=>new(1,36,map.RuntimeMapId,1,1,instance,1,NewConfiguredAll31CombatProtocol.RegistrySha256,map.SubsetSha256,checkpoint,map.Candidates.Keys.Order().Select(id=>new NewConfiguredAll31HealthRow(id,id==target?life:1,$"{instance}:{id}:{(id==target?life:1)}",id==target?2:1,id==target?hp:100,100)).ToArray());
  All31MotionState Pending(){var s=new All31MotionState();s.Bind(owner,map);Check(s.Issued(owner,request,before,0),"issued living exact target");return s;}
  var state=Pending();Check(state.AdmittedSnapshot(owner,Snapshot(0)) is null,"dead HP alone is not own confirmed defeat");
  Check(state.AdmittedResult(owner,result),"receipt admitted");var cue=state.AdmittedSnapshot(owner,Snapshot(0));Check(cue is {Death:true,Miss:false,ServerHp:0},"matched full snapshot yields death cue");
  Check(state.AdmittedSnapshot(owner,Snapshot(0)) is null,"duplicate snapshot cannot repeat defeat");
  var q=new NewConfiguredCombatNumberQueue();var actor=new object();bool current=true;
  Check(q.Add(actor,before.Hp-cue!.ServerHp,false,()=>current,cue.Death&&cue.ServerHp==0),"confirmed defeat queued");
  Check(q.Entries.Count==1&&q.Entries[0].Style.Text=="25 · 击倒"&&q.Entries[0].Style.Defeated,"one entry retains exact damage and NEW suffix");
  current=false;q.Advance(0);Check(q.Entries.Count==0,"retired lifecycle removes queued defeat");
  Check(!q.Add(actor,25,false,()=>false,true),"stale owner cannot queue defeat");
  Check(!q.Add(actor,0,false,()=>true,true),"zero damage no defeat");Check(!q.Add(actor,-1,false,()=>true,true),"negative damage no defeat");
  Check(q.Add(actor,25,true,()=>true,true)&&!q.Entries.Last().Style.Defeated&&q.Entries.Last().Style.Text=="25","incoming never enemy defeat");
  Check(q.AddMiss(actor,()=>true)&&q.Entries.Last().Style.Miss&&!q.Entries.Last().Style.Defeated,"miss never defeat");
  Check(q.Add(actor,5,false,()=>true)&&q.Entries.Last().Style.Text=="5","normal hit unchanged");
  q.Advance(.1);q.Advance(4);Check(q.Entries.Count==0,"original expiry retained");
  var rejected=Pending();Check(!rejected.AdmittedResult(owner,result with{Code="Rejected:cooldown"})&&rejected.AdmittedSnapshot(owner,Snapshot(0)) is null,"rejected attack no defeat");
  var changed=Pending();changed.AdmittedResult(owner,result);Check(changed.AdmittedSnapshot(owner,Snapshot(0,2)) is null,"new life dead cannot match old request");
  var rebound=Pending();rebound.AdmittedResult(owner,result);Check(rebound.AdmittedSnapshot(owner with{ConnectionGeneration=2},Snapshot(0)) is null,"old connection cue rejected");
  var miss=Pending();miss.AdmittedResult(owner,result with{SourceDamageOutcome="miss"});Check(miss.AdmittedSnapshot(owner,Snapshot(0)) is null,"miss with HP drop rejected");
  var alreadyDead=new All31MotionState();alreadyDead.Bind(owner,map);Check(!alreadyDead.Issued(owner,request,before with{Hp=0},0),"already dead cannot start new cue");
  for(int i=0;i<32;i++)Check(q.Add(actor,1,false,()=>true,true),"bounded cue "+i);Check(!q.Add(actor,1,false,()=>true,true),"original capacity retained");
  Console.WriteLine($"PASS {checks} confirmed-defeat source correlation and queue assertions; synthetic receipts, real registry; not live Godot/Host");
 }
}
