using System.Text.Json;
using System.Diagnostics;
using XinWuLin.NewWorldCombat;

var root=Path.GetFullPath(args[0]);var bytes=File.ReadAllBytes(Path.Combine(root,"config/monster1087-registry.v1.json"));
var registry=VerifiedMonsterRegistry.Load(bytes);var checks=new List<object>();int failed=0;
void Check(string name,bool pass){checks.Add(new{name,passed=pass});if(!pass)failed++;}
void Test(string name,Action test){try{test();Check(name,true);}catch(Exception e){checks.Add(new{name,passed=false,error=e.ToString()});failed++;}}
void Assert(bool condition){if(!condition)throw new Exception("assertion");}
void Throws(Action action){try{action();}catch{return;}throw new Exception("expected exception");}
RuntimeMonsterObservation[] Roster()=>registry.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x.EntityId,x.SpawnId,1,1087,"Monster","creature_spawn",x.BinarySpawnRowSha256,x.X,x.Y,x.Z,1,true)).ToArray();
Fixture New()=>new(registry,Roster());
if(args.Length==3&&args[1]=="--write-dead-fixture")
{
 using var f=New();var death=f.Kill();File.WriteAllText(args[2],JsonSerializer.Serialize(f.Journal.Last));
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",processId=Environment.ProcessId,instanceId=death.InstanceId,deathId=death.DeathId}));return 0;
}
if(args.Length==3&&args[1]=="--read-dead-fixture")
{
 var saved=JsonSerializer.Deserialize<CombatMutation>(File.ReadAllText(args[2]))??throw new Exception("empty fixture");
 var j=new Journal{Last=saved,Checkpoint=saved.AfterCheckpoint,Revision=saved.After.Revision};var clock=new Clock();
 using var c=WorldCombatCore.RestoreCommitted(registry,"owner",3,j,new Geometry(),clock);var before=c.Snapshot().Targets[0];
 Assert(before.Hp==0&&c.Snapshot().InstanceId==saved.After.InstanceId&&c.Tick(3).Code=="NoChange");
 var owner=c.BindAuthenticatedOwner("owner");Assert(c.UpdateOwner(owner,1,3,1,before.Identity.X,before.Identity.Z,true));
 Assert(c.Attack(owner,new(1,3,1,before.Identity.EntityId,before.Generation,before.Revision)).Code=="Rejected:dead");
 clock.Advance(29999);Assert(c.Tick(3).Code=="NoChange");clock.Advance(1);Assert(c.Tick(3).Count==1&&c.Tick(3).Code=="NoChange");
 var after=c.Snapshot().Targets[0];Assert(after.Generation==before.Generation+1&&after.Hp==100);
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",processId=Environment.ProcessId,instanceId=c.Snapshot().InstanceId,persistedHp=before.Hp,restoredGeneration=before.Generation,respawnGeneration=after.Generation,logicalObservedAt=j.Last!.ObservedAtMilliseconds}));return 0;
}
Check("exact 210 source monsters",registry.Monsters.Count==210);
foreach(var bad in new[]{bytes[..100],bytes.Concat(new byte[]{32}).ToArray(),System.Text.Encoding.UTF8.GetBytes(System.Text.Encoding.UTF8.GetString(bytes).Replace("creature_spawn","staticobject_spawn"))})Test("registry rejects mutation "+bad.Length,()=>Throws(()=>VerifiedMonsterRegistry.Load(bad)));
Test("registry hash domains not interchangeable",()=>{var text=System.Text.Encoding.UTF8.GetString(bytes);var first=registry.Monsters.Values.First();Throws(()=>VerifiedMonsterRegistry.Load(System.Text.Encoding.UTF8.GetBytes(text.Replace(first.BinarySpawnRowSha256,first.CanonicalDecodedSpawnSha256))));});
foreach(var change in new Func<RuntimeMonsterObservation,RuntimeMonsterObservation>[] {x=>x with{Role="Portal"},x=>x with{SourceTable="staticobject_spawn"},x=>x with{SpawnId=201},x=>x with{MapId=3},x=>x with{PrototypeId=1001},x=>x with{X=x.X+.1},x=>x with{Generation=2},x=>x with{Alive=false},x=>x with{BinarySpawnRowSha256=registry.Monsters[x.EntityId].CanonicalDecodedSpawnSha256}})
Test("source roster rejects "+change.Method.Name,()=>{var r=Roster();r[0]=change(r[0]);Throws(()=>new Fixture(registry,r));});
Test("roster count rejects",()=>Throws(()=>new Fixture(registry,Roster()[..209])));
Test("duplicate roster rejects",()=>{var r=Roster();r[1]=r[0];Throws(()=>new Fixture(registry,r));});
Test("genesis rejected never exposes core",()=>{var j=new Journal{Mode="reject"};Throws(()=>WorldCombatCore.CreateFresh(registry,Roster(),2,"owner",j,new Geometry(),new Clock()));});
Test("genesis unknown never exposes core",()=>{var j=new Journal{Mode="unknown"};Throws(()=>WorldCombatCore.CreateFresh(registry,Roster(),2,"owner",j,new Geometry(),new Clock()));});
foreach(var id in new[]{"", "   ", "owner\uD800", "owner\uDC00", "a\0b",new string('x',129)})Test("invalid owner UTF16 or bounds "+id.Length,()=>Throws(()=>WorldCombatCore.CreateFresh(registry,Roster(),2,id,new Journal(),new Geometry(),new Clock())));
Test("valid Unicode identity roundtrips",()=>{using var c=WorldCombatCore.CreateFresh(registry,Roster(),2,"侠客😀é",new Journal(),new Geometry(),new Clock());Assert(c.Snapshot().CharacterId=="侠客😀é");});
Test("mutation contains server observed time",()=>{using var f=New();f.Time.Advance(1234);f.Hit();Assert(f.Journal.Last!.ObservedAtMilliseconds==1234);f.Time.Advance(750);f.Hit();f.Time.Advance(750);f.Hit();f.Time.Advance(750);f.Hit();f.Time.Advance(30000);f.Core.Tick(2);Assert(f.Journal.Last!.Kind=="Respawn"&&f.Journal.Last.ObservedAtMilliseconds==33484);});
Test("owner binding foreign character rejected",()=>{using var f=New();Throws(()=>f.Core.BindAuthenticatedOwner("other"));});
Test("null owner never authenticates",()=>{using var f=New();Assert(!f.Core.UpdateOwner(null!,1,2,2,f.Source.X,f.Source.Z,true));Assert(f.Core.Attack(null!,f.Intent()).Code=="Rejected:owner");});
Test("fresh unbound null cannot become authenticated",()=>{using var c=WorldCombatCore.CreateFresh(registry,Roster(),2,"owner",new Journal(),new Geometry(),new Clock());var t=c.Snapshot().Targets[0];Assert(!c.UpdateOwner(null!,1,2,1,t.Identity.X,t.Identity.Z,true));Assert(c.Attack(null!,new(1,2,1,t.Identity.EntityId,1,1)).Code=="Rejected:owner");});
Test("foreign instance owner handle denied",()=>{using var f=New();using var g=New();Assert(!f.Core.UpdateOwner(g.Owner,1,2,2,0,0,true));Assert(f.Core.Attack(g.Owner,f.Intent()).Code=="Rejected:owner");});
Test("first actual server hit commits25",()=>{using var f=New();var r=f.Hit();Assert(r.Code=="Committed"&&r.Damage==25&&r.Target?.Hp==75&&r.Death is null&&f.Journal.Last?.Kind=="Damage");});
Test("death only after four committed hits",()=>{using var f=New();for(int i=0;i<3;i++){Assert(f.Hit().Death is null);f.Time.Advance(750);}var r=f.Hit();Assert(r.Death is not null&&r.Target!.Hp==0&&r.Death.HpBefore==25&&f.Core.OwnsDeath(r.Death));});
Test("duplicate sequence no damage",()=>{using var f=New();var q=f.Intent();Assert(f.Core.Attack(f.Owner,q).Code=="Committed");var h=f.Core.Checkpoint;Assert(f.Core.Attack(f.Owner,q).Code=="Rejected:sequence"&&f.Core.Checkpoint==h);});
Test("changed payload same sequence no damage",()=>{using var f=New();var q=f.Intent();f.Core.Attack(f.Owner,q);f.Time.Advance(750);var h=f.Core.Checkpoint;Assert(f.Core.Attack(f.Owner,q with{EntityId=f.Source.EntityId+1}).Code=="Rejected:sequence"&&f.Core.Checkpoint==h);});
Test("cooldown exact boundary",()=>{using var f=New();f.Hit();f.Time.Advance(749);Assert(f.Hit().Code=="Rejected:cooldown");f.Time.Advance(1);Assert(f.Hit().Code=="Committed");});
Test("rejected intent not consumed",()=>{using var f=New();f.Geometry.Allow=false;var q=f.Intent();var h=f.Core.Checkpoint;Assert(f.Core.Attack(f.Owner,q).Code=="Rejected:geometry"&&h==f.Core.Checkpoint);f.Geometry.Allow=true;Assert(f.Core.Attack(f.Owner,q).Code=="Committed");});
Test("geometry exception no mutation",()=>{using var f=New();f.Geometry.Throw=true;var h=f.Core.Checkpoint;Assert(f.Hit().Code=="Rejected:geometry"&&h==f.Core.Checkpoint);});
Test("range inclusive1.5 and beyond rejected",()=>{using var f=New();f.Core.UpdateOwner(f.Owner,1,2,2,f.Source.X+1.500001,f.Source.Z,true);Assert(f.Core.Attack(f.Owner,f.Intent() with{WorldRevision=2}).Code=="Rejected:range");f.Core.UpdateOwner(f.Owner,1,2,3,f.Source.X+1.5,f.Source.Z,true);Assert(f.Core.Attack(f.Owner,f.Intent() with{WorldRevision=3}).Code=="Committed");});
foreach(var x in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity,1e20})Test("owner nonfinite or unbounded "+x,()=>{using var f=New();Assert(!f.Core.UpdateOwner(f.Owner,1,2,2,x,0,true));});
Test("wrong owner map rejected",()=>{using var f=New();Assert(!f.Core.UpdateOwner(f.Owner,3,2,2,0,0,true));});
Test("stale owner revision rejected",()=>{using var f=New();Assert(!f.Core.UpdateOwner(f.Owner,1,2,1,0,0,true));});
Test("dead owner denied",()=>{using var f=New();f.Core.UpdateOwner(f.Owner,1,2,2,f.Source.X,f.Source.Z,false);Assert(f.Hit().Code=="Rejected:owner");});
foreach(var change in new Func<AttackIntent,AttackIntent>[] {x=>x with{MapEpoch=3},x=>x with{WorldRevision=99},x=>x with{Generation=2},x=>x with{TargetRevision=99},x=>x with{EntityId=300000201},x=>x with{EntityId=100013154},x=>x with{RequestSequence=0}})
Test("attack fence rejects "+change.Method.Name,()=>{using var f=New();var h=f.Core.Checkpoint;Assert(f.Core.Attack(f.Owner,change(f.Intent())).Code.StartsWith("Rejected:")&&f.Core.Checkpoint==h);});
Test("old owner handle retired on reconnect",()=>{using var f=New();var old=f.Owner;var fresh=f.Core.BindAuthenticatedOwner("owner");Assert(!f.Core.UpdateOwner(old,1,2,2,0,0,true));Assert(f.Core.Attack(old,f.Intent()).Code=="Rejected:owner");Assert(f.Core.UpdateOwner(fresh,1,2,1,f.Source.X,f.Source.Z,true));});
Test("reconnect does not reset cooldown",()=>{using var f=New();f.Hit();var o=f.Core.BindAuthenticatedOwner("owner");f.Core.UpdateOwner(o,1,2,1,f.Source.X,f.Source.Z,true);Assert(f.Core.Attack(o,new(1,2,1,f.Source.EntityId,1,2)).Code=="Rejected:cooldown");});
Test("dead target cannot emit another death",()=>{using var f=New();var d=f.Kill();f.Time.Advance(750);var h=f.Core.Checkpoint;Assert(f.Hit().Code=="Rejected:dead"&&h==f.Core.Checkpoint&&f.Core.OwnsDeath(d));});
Test("respawn only30sec after actual death",()=>{using var f=New();f.Kill();f.Time.Advance(29999);Assert(f.Core.Tick(2).Code=="NoChange");f.Time.Advance(1);Assert(f.Core.Tick(2).Count==1&&f.Target.Generation==2&&f.Target.Hp==100);});
Test("respawn rejects stale epoch",()=>{using var f=New();f.Kill();f.Time.Advance(30000);Assert(f.Core.Tick(3).Code=="Rejected:scope"&&f.Target.Hp==0);});
Test("respawn life rejects stale attack",()=>{using var f=New();f.Kill();var old=f.Intent();f.Time.Advance(30000);f.Core.Tick(2);Assert(f.Core.Attack(f.Owner,old).Code=="Rejected:life_revision");});
Test("new life produces distinct death",()=>{using var f=New();var a=f.Kill();f.Time.Advance(30000);f.Core.Tick(2);var b=f.Kill();Assert(a.DeathId!=b.DeathId&&a.Target.Generation==1&&b.Target.Generation==2&&f.Core.OwnsDeath(a)&&f.Core.OwnsDeath(b));});
Test("foreign core receipt cannot authenticate",()=>{using var f=New();using var g=New();var d=f.Kill();Assert(!g.Core.OwnsDeath(d)&&!g.Core.OwnsDeath(null));});
Test("fresh core IDs are distinct",()=>{using var f=New();using var g=New();Assert(f.Core.Snapshot().InstanceId!=g.Core.Snapshot().InstanceId);});
Test("closed core receipt invalid and no new attack",()=>{var f=New();var d=f.Kill();var q=f.Intent();f.Dispose();Assert(!f.Core.OwnsDeath(d)&&f.Core.Attack(f.Owner,q).Code=="Rejected:closed_or_reentrant");});
Test("clock rollback denies without HP mutation",()=>{using var f=New();f.Time.Advance(1000);f.Hit();f.Time.Advance(-1);var h=f.Core.Checkpoint;Assert(f.Hit().Code=="Rejected:clock"&&f.Core.Checkpoint==h);});
Test("commit rejection leaves HP checkpoint unchanged",()=>{using var f=New();f.Journal.Mode="reject";var h=f.Core.Checkpoint;Assert(f.Hit().Code=="Rejected:commit"&&f.Target.Hp==100&&f.Core.Checkpoint==h&&!f.Core.IsFaulted);});
foreach(var mode in new[]{"unknown","throw","bad-hash","bad-checkpoint"})Test("commit "+mode+" latches fault no receipt",()=>{using var f=New();f.Journal.Mode=mode;var h=f.Core.Checkpoint;var r=f.Hit();Assert(r.Code=="CommitOutcomeUnknown"&&r.Death is null&&f.Core.Checkpoint==h&&f.Core.IsFaulted&&f.Hit().Code=="CommitOutcomeUnknown");});
Test("failed lethal commit emits no receipt",()=>{using var f=New();for(int i=0;i<3;i++){f.Hit();f.Time.Advance(750);}f.Journal.Mode="reject";var r=f.Hit();Assert(r.Death is null&&f.Target.Hp==25);});
Test("respawn commit rejection preserves dead generation",()=>{using var f=New();f.Kill();f.Time.Advance(30000);f.Journal.Mode="reject";Assert(f.Core.Tick(2).Code=="Rejected:commit"&&f.Target.Hp==0&&f.Target.Generation==1);});
Test("geometry callback cannot reenter damage or owner update",()=>{using var f=New();f.Geometry.OnCall=()=>{Assert(!f.Core.UpdateOwner(f.Owner,1,2,99,0,0,true));Assert(f.Core.Attack(f.Owner,f.Intent()).Code=="Rejected:closed_or_reentrant");};Assert(f.Hit().Code=="Committed"&&f.Target.Hp==75);});
Test("journal callback cannot reenter damage",()=>{using var f=New();f.Journal.OnCall=()=>Assert(f.Core.Attack(f.Owner,f.Intent()).Code=="Rejected:closed_or_reentrant");Assert(f.Hit().Code=="Committed"&&f.Target.Hp==75);});
Test("snapshot array is immutable",()=>{using var f=New();var s=f.Core.Snapshot();var mutated=s with{Targets=s.Targets.SetItem(0,s.Targets[0] with{Hp=0})};Assert(mutated.Targets[0].Hp==0&&f.Target.Hp==100);});
Test("intent does not contain client damage or killed claims",()=>{var names=typeof(AttackIntent).GetProperties().Select(x=>x.Name).ToArray();Assert(names.SequenceEqual(new[]{"RequestSequence","MapEpoch","WorldRevision","EntityId","Generation","TargetRevision"}));});
Test("death receipt has no public constructor",()=>Assert(typeof(WorldCombatCore.DeathReceipt).GetConstructors().Length==0));
Test("samecommand serverpose refresh moves authoritativecontact",()=>{using var f=New();Assert(f.Core.RefreshOwnerPose(f.Owner,1,2,1,f.Source.X+2,f.Source.Z,true));Assert(f.Hit().Code=="Rejected:range");Assert(f.Core.RefreshOwnerPose(f.Owner,1,2,1,f.Source.X+1.4,f.Source.Z,true));Assert(f.Hit().Code=="Committed");});
Test("pose refresh requires establishedcurrentrevision",()=>{using var f=New();var h=f.Core.BindAuthenticatedOwner("owner");Assert(!f.Core.RefreshOwnerPose(h,1,2,0,0,0,true));Assert(!f.Core.RefreshOwnerPose(h,1,2,1,0,0,true));});
Test("pose refresh rejects older and newer commandrevision",()=>{using var f=New();Assert(!f.Core.RefreshOwnerPose(f.Owner,1,2,0,0,0,true)&&!f.Core.RefreshOwnerPose(f.Owner,1,2,2,0,0,true));});
Test("pose refresh rejectsnullforeignandwrongscope",()=>{using var f=New();using var g=New();Assert(!f.Core.RefreshOwnerPose(null!,1,2,1,0,0,true)&&!f.Core.RefreshOwnerPose(g.Owner,1,2,1,0,0,true)&&!f.Core.RefreshOwnerPose(f.Owner,3,2,1,0,0,true)&&!f.Core.RefreshOwnerPose(f.Owner,1,3,1,0,0,true));});
Test("pose refresh neveracceptsnonfinite",()=>{using var f=New();Assert(!f.Core.RefreshOwnerPose(f.Owner,1,2,1,double.NaN,0,true));});
CombatMutation Rehash(CombatMutation m){m=m with{AfterCheckpoint=NewCombatPolicy.Hash(m.After),MutationSha256=""};return m with{MutationSha256=NewCombatPolicy.Hash(m)};}
WorldCombatCore Restore(Fixture f,Clock clock,long epoch=3)=>WorldCombatCore.RestoreCommitted(registry,"owner",epoch,f.Journal,f.Geometry,clock);
Test("restore empty journal denied",()=>Throws(()=>WorldCombatCore.RestoreCommitted(registry,"owner",3,new Journal(),new Geometry(),new Clock())));
Test("genesis restore commitsResume notGenesis",()=>{using var f=New();var before=f.Core.Snapshot();var old=f.Core.Checkpoint;f.Core.Dispose();using var c=Restore(f,new Clock());Assert(f.Journal.Last!.Kind=="Resume"&&f.Journal.Last.BeforeCheckpoint==old&&c.Snapshot().InstanceId==before.InstanceId&&c.Snapshot().MapEpoch==3&&c.Snapshot().Revision==1&&c.Snapshot().Targets.SequenceEqual(before.Targets));});
Test("restored owner must authenticate fresh handle",()=>{using var f=New();var old=f.Owner;var source=f.Source;f.Core.Dispose();using var c=Restore(f,new Clock());Assert(!c.UpdateOwner(old,1,3,1,source.X,source.Z,true));});
Test("restore snapshot preserves all210 exact HP and life",()=>{using var f=New();f.Hit();var before=f.Core.Snapshot();f.Core.Dispose();using var c=Restore(f,new Clock());Assert(c.Snapshot().Targets.SequenceEqual(before.Targets)&&c.Snapshot().Targets[0].Hp==75);});
Test("restore cannot early bypass attack cooldown",()=>{using var f=New();f.Time.Advance(1234);f.Hit();var t=f.Target;f.Core.Dispose();var clock=new Clock();using var c=Restore(f,clock);var o=c.BindAuthenticatedOwner("owner");c.UpdateOwner(o,1,3,1,t.Identity.X,t.Identity.Z,true);var q=new AttackIntent(1,3,1,t.Identity.EntityId,t.Generation,t.Revision);Assert(c.Attack(o,q).Code=="Rejected:cooldown");clock.Advance(749);Assert(c.Attack(o,q).Code=="Rejected:cooldown");clock.Advance(1);Assert(c.Attack(o,q).Code=="Committed");});
Test("dead restore does not emit or revive death",()=>{using var f=New();var death=f.Kill();f.Core.Dispose();using var c=Restore(f,new Clock());Assert(c.Snapshot().Targets[0].Hp==0&&!c.OwnsDeath(death)&&c.Tick(3).Code=="NoChange");});
Test("respawn afterrestore requires remaininglogical30sec",()=>{using var f=New();f.Kill();var old=f.Target;f.Core.Dispose();var clock=new Clock();using var c=Restore(f,clock);clock.Advance(29999);Assert(c.Tick(3).Code=="NoChange");clock.Advance(1);Assert(c.Tick(3).Count==1&&c.Snapshot().Targets[0].Generation==old.Generation+1);Assert(c.Tick(3).Code=="NoChange");});
Test("restore ignoresofflinewallclock so cannot earlyrespawn",()=>{using var f=New();f.Kill();f.Time.Advance(99999999);f.Core.Dispose();var clock=new Clock();clock.Advance(99999999);using var c=Restore(f,clock);Assert(c.Tick(3).Code=="NoChange");clock.Advance(30000);Assert(c.Tick(3).Count==1);});
Test("latercommittedlogicaltime retains partialrespawnwait",()=>{using var f=New();f.Kill();f.Time.Advance(10000);var t=f.Core.Snapshot().Targets[1];f.Core.UpdateOwner(f.Owner,1,2,2,t.Identity.X,t.Identity.Z,true);Assert(f.Core.Attack(f.Owner,new(99,2,2,t.Identity.EntityId,1,1)).Code=="Committed");f.Core.Dispose();var clock=new Clock();using var c=Restore(f,clock);clock.Advance(19999);Assert(c.Tick(3).Code=="NoChange");clock.Advance(1);Assert(c.Tick(3).Count==1);});
Test("repeatresume preservesinstance and deadwait",()=>{using var f=New();f.Kill();string id=f.Core.Snapshot().InstanceId;f.Core.Dispose();using(var one=Restore(f,new Clock(),3)){Assert(one.Tick(3).Code=="NoChange");}using var two=Restore(f,new Clock(),4);Assert(two.Snapshot().InstanceId==id&&two.Snapshot().Targets[0].Hp==0&&two.Tick(4).Code=="NoChange");});
Test("old epochattack deniedafterrestore",()=>{using var f=New();var t=f.Target;var old=f.Intent();f.Core.Dispose();using var c=Restore(f,new Clock());var o=c.BindAuthenticatedOwner("owner");c.UpdateOwner(o,1,3,1,t.Identity.X,t.Identity.Z,true);Assert(c.Attack(o,old).Code=="Rejected:scope");});
Test("restoredclockrollback denied",()=>{using var f=New();f.Hit();f.Core.Dispose();var clock=new Clock();using var c=Restore(f,clock);clock.Advance(-1);Assert(c.Tick(3).Code=="Rejected:clock");});
Test("stale recoveryread CAS rejected",()=>{using var f=New();var stale=f.Journal.Last;f.Hit();f.Journal.ReadOverride=stale;int before=f.Journal.Calls;Throws(()=>Restore(f,new Clock()));Assert(f.Journal.Calls==before+1);});
foreach(var mode in new[]{"reject","unknown","throw","bad-hash","bad-checkpoint"})Test("Resume "+mode+" never exposescore",()=>{using var f=New();f.Journal.Mode=mode;Throws(()=>Restore(f,new Clock()));});
Test("foreigncharacter restore deniedbeforewrite",()=>{using var f=New();int n=f.Journal.Calls;Throws(()=>WorldCombatCore.RestoreCommitted(registry,"other",3,f.Journal,f.Geometry));Assert(f.Journal.Calls==n);});
Test("oldermapeepoch restore deniedbeforewrite",()=>{using var f=New();int n=f.Journal.Calls;Throws(()=>Restore(f,new Clock(),1));Assert(f.Journal.Calls==n);});
var mutations=new Dictionary<string,Func<CombatMutation,CombatMutation>>{
 ["wrongprofile"]=m=>m with{After=m.After with{PolicyId="other"}},
 ["wrongruntimeMap"]=m=>m with{After=m.After with{RuntimeMapId=1}},
 ["wrongmap"]=m=>m with{After=m.After with{MapId=3}},
 ["malformedinstance"]=m=>m with{After=m.After with{InstanceId="x"}},
 ["negativeclock"]=m=>m with{ObservedAtMilliseconds=-1},
 ["hugeclock"]=m=>m with{ObservedAtMilliseconds=NewCombatPolicy.MaximumLogicalMilliseconds+1},
 ["missingtarget"]=m=>m with{After=m.After with{Targets=m.After.Targets.RemoveAt(0)}},
 ["duplicatesource"]=m=>m with{After=m.After with{Targets=m.After.Targets.SetItem(1,m.After.Targets[0])}},
 ["wrongsourcehashdomain"]=m=>m with{After=m.After with{Targets=m.After.Targets.SetItem(0,m.After.Targets[0] with{Identity=m.After.Targets[0].Identity with{BinarySpawnRowSha256=m.After.Targets[0].Identity.CanonicalDecodedSpawnSha256}})}},
 ["hp101"]=m=>m with{After=m.After with{Targets=m.After.Targets.SetItem(0,m.After.Targets[0] with{Hp=101})}},
 ["hp74"]=m=>m with{After=m.After with{Targets=m.After.Targets.SetItem(0,m.After.Targets[0] with{Hp=74})}},
 ["generationzero"]=m=>m with{After=m.After with{Targets=m.After.Targets.SetItem(0,m.After.Targets[0] with{Generation=0})}},
 ["targetrevisionwrong"]=m=>m with{After=m.After with{Targets=m.After.Targets.SetItem(0,m.After.Targets[0] with{Revision=1})}},
 ["livewithdeathclock"]=m=>m with{After=m.After with{Targets=m.After.Targets.SetItem(0,m.After.Targets[0] with{DiedAtMilliseconds=0})}},
 ["lastattackfuture"]=m=>m with{After=m.After with{LastAcceptedAttackAtMilliseconds=m.ObservedAtMilliseconds+1}},
 ["noattackbutdamaged"]=m=>m with{After=m.After with{LastAcceptedAttackAtMilliseconds=-1}},
 ["unknownkind"]=m=>m with{Kind="Heal"},
 ["badbeforerevision"]=m=>m with{BeforeRevision=m.BeforeRevision+1},
 ["badbeforecheckpoint"]=m=>m with{BeforeCheckpoint=""},
 ["wrongdamage"]=m=>m with{Damage=999},
 ["wrongtarget"]=m=>m with{EntityId=300000201},
 ["nonlethalclaimeddeath"]=m=>m with{DeathId="forged",KillerCharacterId="owner"},
 ["budgetexhausted"]=m=>m with{After=m.After with{Revision=NewCombatPolicy.MaximumMutations}},
 ["badtransaction"]=m=>m with{TransactionId="x"}
};
foreach(var pair in mutations)Test("recomputedhash invalid restore "+pair.Key,()=>{using var f=New();f.Hit();f.Journal.ReadOverride=Rehash(pair.Value(f.Journal.Last!));int n=f.Journal.Calls;Throws(()=>Restore(f,new Clock()));Assert(f.Journal.Calls==n);});
Test("dead withoutdeathclock rejected",()=>{using var f=New();f.Kill();var m=f.Journal.Last!;f.Journal.ReadOverride=Rehash(m with{After=m.After with{Targets=m.After.Targets.SetItem(0,m.After.Targets[0] with{DiedAtMilliseconds=null})}});Throws(()=>Restore(f,new Clock()));});
Test("deadwrongkiller rejected",()=>{using var f=New();f.Kill();f.Journal.ReadOverride=Rehash(f.Journal.Last! with{KillerCharacterId="other"});Throws(()=>Restore(f,new Clock()));});
Test("deadwronglifeid rejected",()=>{using var f=New();f.Kill();f.Journal.ReadOverride=Rehash(f.Journal.Last! with{DeathId="other"});Throws(()=>Restore(f,new Clock()));});
Test("unrecomputed checkpoint rejected",()=>{using var f=New();f.Journal.ReadOverride=f.Journal.Last! with{AfterCheckpoint=new string('a',64)};Throws(()=>Restore(f,new Clock()));});
Test("unrecomputed mutation rejected",()=>{using var f=New();f.Journal.ReadOverride=f.Journal.Last! with{MutationSha256=new string('a',64)};Throws(()=>Restore(f,new Clock()));});
Test("restored maximum mutationbudget deniesattack",()=>{using var f=New();var m=f.Journal.Last!;m=Rehash(m with{Kind="Resume",BeforeRevision=4094,BeforeCheckpoint=new string('a',64),After=m.After with{Revision=4095}});f.Journal.Last=m;f.Journal.Checkpoint=m.AfterCheckpoint;f.Journal.Revision=4095;using var c=Restore(f,new Clock());var o=c.BindAuthenticatedOwner("owner");var t=c.Snapshot().Targets[0];c.UpdateOwner(o,1,3,1,t.Identity.X,t.Identity.Z,true);Assert(c.Attack(o,new(1,3,1,t.Identity.EntityId,1,1)).Code=="Rejected:budget");});
Test("logicalclock upperbound failsclosed",()=>{using var f=New();f.Time.Advance(NewCombatPolicy.MaximumLogicalMilliseconds+1);Assert(f.Hit().Code=="Rejected:clock"&&f.Target.Hp==100);});
Test("fabricatedrespawn withoutpriorlife rejected",()=>{using var f=New();var m=f.Journal.Last!;m=Rehash(m with{Kind="Respawn",BeforeRevision=0,BeforeCheckpoint=new string('a',64),After=m.After with{Revision=1}});f.Journal.ReadOverride=m;int n=f.Journal.Calls;Throws(()=>Restore(f,new Clock()));Assert(f.Journal.Calls==n);});
Test("actual separateprocess snapshotrestore preservesdeathandrespawnonce",()=>
{
 var directory=Path.Combine(Path.GetTempPath(),"new-combat-restore-process-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);string file=Path.Combine(directory,"fixture.json");
 JsonElement Worker(string mode)
 {
  var start=new ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
  if(Path.GetFileNameWithoutExtension(Environment.ProcessPath!)=="dotnet")start.ArgumentList.Add(typeof(Fixture).Assembly.Location);
  start.ArgumentList.Add(root);start.ArgumentList.Add(mode);start.ArgumentList.Add(file);
  using var process=Process.Start(start)??throw new Exception("worker start");string output=process.StandardOutput.ReadToEnd(),errors=process.StandardError.ReadToEnd();Assert(process.WaitForExit(30000)&&process.ExitCode==0);if(errors.Length>0)throw new Exception(errors);
  return JsonDocument.Parse(output).RootElement.Clone();
 }
 var write=Worker("--write-dead-fixture");var read=Worker("--read-dead-fixture");Assert(write.GetProperty("processId").GetInt32()!=read.GetProperty("processId").GetInt32()&&write.GetProperty("instanceId").GetString()==read.GetProperty("instanceId").GetString()&&read.GetProperty("persistedHp").GetInt32()==0&&read.GetProperty("respawnGeneration").GetInt32()==2);
});
Console.WriteLine(JsonSerializer.Serialize(new{status=failed==0?"PASS":"FAIL",passed=checks.Count-failed,failed,checks},new JsonSerializerOptions{WriteIndented=true}));return failed==0?0:1;

sealed class Clock:TimeProvider{long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long delta)=>now+=delta;}
sealed class Geometry:IServerHitGeometry{public bool Allow=true,Throw;public Action? OnCall;public bool Admits(HitSegment segment){OnCall?.Invoke();if(Throw)throw new IOException();return Allow;}}
sealed class Journal:ICombatJournalRecovery
{
 public string Mode="ok";public CombatMutation? Last;public CombatMutation? ReadOverride;public int Calls;
 public CombatMutation ReadCurrent()=>ReadOverride??Last??throw new InvalidDataException("empty journal");public string Checkpoint="";public long Revision;public Action? OnCall;
 public JournalAcknowledgement Commit(CombatMutation p)
 {
  Calls++;OnCall?.Invoke();if(Mode=="throw")throw new IOException();if(Mode=="unknown")return new(JournalStatus.OutcomeUnknown,"","");if(Mode=="reject")return new(JournalStatus.Rejected,"","");
  if(p.BeforeCheckpoint!=Checkpoint||p.BeforeRevision!=Revision||NewCombatPolicy.Hash(p with{MutationSha256=""})!=p.MutationSha256||NewCombatPolicy.Hash(p.After)!=p.AfterCheckpoint)throw new InvalidDataException("fixture CAS");
  Last=p;Checkpoint=p.AfterCheckpoint;Revision=p.After.Revision;return new(JournalStatus.Committed,Mode=="bad-hash"?"bad":p.MutationSha256,Mode=="bad-checkpoint"?"bad":p.AfterCheckpoint);
 }
}
sealed class Fixture:IDisposable
{
 public Clock Time=new();public Geometry Geometry=new();public Journal Journal=new();public WorldCombatCore Core;public WorldCombatCore.OwnerHandle Owner;long sequence;
 public MonsterIdentity Source=>Core.Snapshot().Targets[0].Identity;public TargetState Target=>Core.Snapshot().Targets[0];
 public Fixture(VerifiedMonsterRegistry registry,RuntimeMonsterObservation[] roster){Core=WorldCombatCore.CreateFresh(registry,roster,2,"owner",Journal,Geometry,Time);Owner=Core.BindAuthenticatedOwner("owner");Core.UpdateOwner(Owner,1,2,1,Source.X,Source.Z,true);}
 public AttackIntent Intent(){var t=Target;return new(++sequence,2,1,t.Identity.EntityId,t.Generation,t.Revision);}
 public AttackOutcome Hit()=>Core.Attack(Owner,Intent());
 public WorldCombatCore.DeathReceipt Kill(){WorldCombatCore.DeathReceipt? d=null;for(int i=0;i<4;i++){var r=Hit();if(r.Code!="Committed")throw new Exception(r.Code);d=r.Death;if(i<3)Time.Advance(750);}return d??throw new Exception("no death");}
 public void Dispose()=>Core.Dispose();
}
