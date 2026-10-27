using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
int count=0;void C(bool x,string why){if(!x)throw new Exception(why);count++;}
var all=All31Registry.LoadFile(Path.GetFullPath("new-world-all31-combat-registry-20261026/config/registry.v1.json"));string instance=new('a',32),checkpoint=new('b',64);
foreach(uint mapId in All31Registry.AllowedMaps)
{
 var registry=new NewAll31ClientMapRegistry(all,mapId);var scope=new MotionScope(1,mapId,registry.RuntimeMapId,1,instance);var state=new All31MotionState();state.Bind(scope,registry);
 var rows=registry.Candidates.Keys.Order().Select(id=>new NewConfiguredAll31HealthRow(id,1,$"{instance}:{id}:1",1,100,100)).ToArray();
 NewConfiguredAll31HealthSnapshot S(int hp=75)=>new(1,mapId,registry.RuntimeMapId,1,1,instance,1,NewConfiguredAll31CombatProtocol.RegistrySha256,registry.SubsetSha256,checkpoint,rows.Select((r,i)=>i==0?r with{Hp=hp,TargetRevision=2}:r).ToArray());
 C(state.AdmittedSnapshot(scope,S()) is null,"HP alone never attacks");
 foreach(var id in registry.ReadOnly.Keys){var b=new NewConfiguredAll31HealthRow(id,1,$"{instance}:{id}:1",1,100,100);C(!state.Issued(scope,new(1,1,mapId,1,1,id,1,1),b,0),"readonly no motion even counterfeit before HP");}
 if(rows.Length==0){C(state.AdmittedSnapshot(scope,S()) is null,"empty no cue");continue;}
 var before=rows[0];var q=new NewConfiguredAll31Attack(1,1,mapId,1,1,before.EntityId,1,1);var result=new NewConfiguredAll31AttackResult(1,1,mapId,1,1,"Committed",instance,1,checkpoint);
 C(state.Issued(scope,q,before,0),"issue valid");C(state.AdmittedSnapshot(scope,S()) is null,"intent only no cue");C(state.AdmittedResult(scope,result),"matching result");var cue=state.AdmittedSnapshot(scope,S());C(cue is{Death:false,ServerHp:75},"complete damage cue");C(state.AdmittedSnapshot(scope,S()) is null,"no duplicate cue");
 state.Bind(scope,registry);C(!state.Issued(scope,q,before,0),"sequence retained on reset");C(state.Issued(scope,q with{RequestSequence=2},before,0),"next issue");C(state.AdmittedResult(scope,result with{RequestSequence=2}),"next result");C(state.AdmittedSnapshot(scope,S(0)) is{Death:true},"death only server0");
}
var m=new NewAll31ClientMapRegistry(all,36);var sc=new MotionScope(1,36,m.RuntimeMapId,1,instance);var beforeRow=new NewConfiguredAll31HealthRow(m.Candidates.Keys.Min(),1,$"{instance}:{m.Candidates.Keys.Min()}:1",1,100,100);var attack=new NewConfiguredAll31Attack(1,1,36,1,1,beforeRow.EntityId,1,1);var accepted=new NewConfiguredAll31AttackResult(1,1,36,1,1,"Committed",instance,1,checkpoint);var complete=new NewConfiguredAll31HealthSnapshot(1,36,m.RuntimeMapId,1,1,instance,1,NewConfiguredAll31CombatProtocol.RegistrySha256,m.SubsetSha256,checkpoint,m.Candidates.Keys.Order().Select(id=>new NewConfiguredAll31HealthRow(id,1,$"{instance}:{id}:1",id==beforeRow.EntityId?2:1,id==beforeRow.EntityId?0:100,100)).ToArray());
All31MotionState Start(){var s=new All31MotionState();s.Bind(sc,m);C(s.Issued(sc,attack,beforeRow,0),"prepare");return s;}
foreach(var bad in new[]{accepted with{Code="Rejected:cooldown"},accepted with{Code="CommitOutcomeUnknown"},accepted with{MapId=1},accepted with{MapEpoch=2},accepted with{CombatInstanceId=new string('c',32)},accepted with{WorldRevision=2}}){var s=Start();C(!s.AdmittedResult(sc,bad),"bad result no motion");C(s.AdmittedSnapshot(sc,complete) is null,"rejected no motion");}
foreach(var bad in new[]{complete with{Rows=complete.Rows.Take(32).ToArray()},complete with{MapId=1},complete with{MapEpoch=2},complete with{Checkpoint=new string('c',64)},complete with{MapSubsetSha256=new string('d',64)},complete with{WorldRevision=2}}){var s=Start();s.AdmittedResult(sc,accepted);C(s.AdmittedSnapshot(sc,bad) is null,"bad complete no cue");}
foreach(var stale in new[]{sc with{ConnectionGeneration=2},sc with{MapEpoch=2},sc with{MapId=1},sc with{InstanceId=new string('e',32)}}){var s=Start();s.AdmittedResult(sc,accepted);C(s.AdmittedSnapshot(stale,complete) is null,"scope invalidation");}
var cancelled=Start();cancelled.AdmittedResult(sc,accepted);cancelled.Cancel();C(cancelled.AdmittedSnapshot(sc,complete) is null,"cancel then late ack no motion");
var ok=Start();ok.AdmittedResult(sc,accepted);var dead=ok.AdmittedSnapshot(sc,complete)!;var row=complete.Rows[0];var playback=new All31DeathPlaybackState();var owner=playback.Begin(dead,"death",10,20);
C(playback.Visible,"dead visual starts after authority");C(playback.Reconcile(sc,row,true,10,20),"same-life fullHP preserves corpse");C(!playback.AnimationFinished(owner,"idle",10,20)&&playback.Visible,"idle not finish");C(!playback.AnimationFinished(owner,"death",10,21)&&playback.Visible,"different player not finish");C(playback.Visible,"pause/walltime alone cannot retire: no timer API");C(playback.AnimationFinished(owner,"death",10,20)&&!playback.Visible,"real matching finished retires");C(!playback.AnimationFinished(owner,"death",10,20),"duplicate signal ignored");
owner=playback.Begin(dead,"death",10,20);playback.Cancel();C(!playback.AnimationFinished(owner,"death",10,20),"cancel then old signal ignored");var next=playback.Begin(dead,"death",10,20);C(!playback.AnimationFinished(owner,"death",10,20)&&playback.Visible,"new ordinal blocks old signal");C(!playback.Reconcile(sc,row with{Generation=2,LifeId=$"{instance}:{row.EntityId}:2",Hp=100},false,10,20)&&!playback.Visible,"respawn cancels owner not new life");
foreach(var change in new[]{sc with{MapId=1},sc with{MapEpoch=2},sc with{ConnectionGeneration=2},sc with{InstanceId=new string('d',32)}}){playback.Begin(dead,"death",10,20);C(!playback.Reconcile(change,row,true,10,20),"death owner fullscope fencing");}
playback.Begin(dead,"death",10,20);C(!playback.Reconcile(sc,row,true,11,20),"actor replacement cancels");
C(!playback.AnimationFinished(null!,"death",10,20),"null event owner fail closed");
var argsBase=new[]{"--configured-world-profile",NewConfiguredWorldContract.Profile,"--configured-world-config","/tmp/config","--configured-world-population","/tmp/population","--configured-world-token-file","/tmp/token",NewConfiguredNpcReadProtocol.SourceOption,"/tmp/npc",NewConfiguredQuest1201Protocol.ModeOption,NewConfiguredQuest1201Protocol.Mode,NewConfiguredQuest1201Protocol.PolicyOption,"/tmp/policy"};
var allArgs=argsBase.Concat(new[]{NewConfiguredAll31CombatProtocol.ModeOption,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistryOption,"/tmp/registry"}).ToArray();
C(!NewConfiguredWorldClientOptions.Parse(allArgs).All31MotionEnabled,"default All31 no motion");
C(NewConfiguredWorldClientOptions.Parse(allArgs.Concat(new[]{NewConfiguredWorldClientOptions.All31MotionOption,NewConfiguredWorldClientOptions.All31MotionMode}).ToArray()).All31MotionEnabled,"explicit All31 candidate");
void BadArgs(string[] a){try{NewConfiguredWorldClientOptions.Parse(a);throw new Exception("bad CLI admitted");}catch(InvalidDataException){count++;}}
BadArgs(argsBase.Concat(new[]{NewConfiguredWorldClientOptions.All31MotionOption,NewConfiguredWorldClientOptions.All31MotionMode}).ToArray());
BadArgs(allArgs.Concat(new[]{NewConfiguredWorldClientOptions.All31MotionOption,"wrong"}).ToArray());
BadArgs(allArgs.Concat(new[]{NewConfiguredWorldClientOptions.SourceMotionOption,NewConfiguredWorldClientOptions.SourceMotionMode,NewConfiguredWorldClientOptions.All31MotionOption,NewConfiguredWorldClientOptions.All31MotionMode}).ToArray());
Console.WriteLine($"PASS {count} All31 source-motion candidate pure assertions; runtime NOT_RUN");
