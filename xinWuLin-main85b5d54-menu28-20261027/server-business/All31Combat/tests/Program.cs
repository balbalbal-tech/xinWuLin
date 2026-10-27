using System.Text.Json;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
var source=All31Registry.LoadFile(Path.GetFullPath(args[0]));int checks=0;var cases=new List<string>();
void Assert(bool x){checks++;if(!x)throw new Exception("assertion "+checks);}
void Throws(Action f){bool threw=false;try{f();}catch{threw=true;}Assert(threw);}
void Test(string name,Action f){f();cases.Add(name);}
RuntimeMonsterObservation[] Roster(CombatMapRegistry r)=>r.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray();
CombatMutation Rehash(CombatMutation m){m=m with{AfterCheckpoint=NewCombatPolicy.Hash(m.After),MutationSha256=""};return m with{MutationSha256=NewCombatPolicy.Hash(m)};}
// Separate-process test fixture: the file is a test journal input, never a production trusted-store adapter.
if(args.Length==3&&args[1]=="--write-restart-fixture")
{
 using var f=new Fixture(CombatMapRegistry.ForMap(source,36));f.Kill();File.WriteAllText(args[2],JsonSerializer.Serialize(f.Journal.Last));
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",process=Environment.ProcessId,instance=f.Core.Snapshot().InstanceId}));return;
}
if(args.Length==3&&args[1]=="--read-restart-fixture")
{
 var saved=JsonSerializer.Deserialize<CombatMutation>(File.ReadAllText(args[2]))!;var r=CombatMapRegistry.ForMap(source,36);var j=new Journal{Last=saved};var clock=new Clock();
 using var c=WorldCombatCore.RestoreCommitted(r,"owner",3,j,new Geometry(),clock);var target=c.Snapshot().Targets.Single(x=>x.Hp==0);
 Assert(c.Snapshot().InstanceId==saved.After.InstanceId);Assert(target.Generation==1);Assert(c.Tick(3).Code=="NoChange");clock.Advance(29999);Assert(c.Tick(3).Code=="NoChange");clock.Advance(1);Assert(c.Tick(3).Count==1);Assert(c.Tick(3).Code=="NoChange");
 Assert(c.Snapshot().Targets.Single(x=>x.Identity.EntityId==target.Identity.EntityId).Generation==2);
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",process=Environment.ProcessId,assertions=checks,instance=c.Snapshot().InstanceId}));return;
}
foreach(uint map in All31Registry.AllowedMaps)Test("map "+map+" fresh, exact source subset, restore",()=>{
 var r=CombatMapRegistry.ForMap(source,map);var j=new Journal();using var c=WorldCombatCore.CreateFresh(r,Roster(r),2,"owner",j,new Geometry(),new Clock());
 var s=c.Snapshot();Assert(s.MapId==map&&s.RuntimeMapId==1_000_000+map&&s.Targets.Length==r.Monsters.Count);Assert(s.RegistrySha256==All31Registry.FileSha256&&s.MapSubsetSha256==r.SubsetSha256);
 Assert(s.Targets.All(t=>t.Identity.SourceJoinCombat&&!t.Identity.SourceUndead));
 var o=c.BindAuthenticatedOwner("owner");Assert(c.UpdateOwner(o,map,2,1,0,0,true));Assert(!c.UpdateOwner(o,map+1000,2,2,0,0,true));
 Assert(c.Tick(2).Code=="NoChange");using var restored=WorldCombatCore.RestoreCommitted(r,"owner",3,j,new Geometry(),new Clock());
 Assert(restored.Snapshot().InstanceId==s.InstanceId&&restored.Snapshot().MapEpoch==3&&restored.Snapshot().Targets.SequenceEqual(s.Targets));
 if(r.Monsters.Count==0){Assert(restored.Snapshot().Targets.Length==0);Assert(restored.Tick(3).Code=="NoChange");}
});
Test("scope denominators",()=>{var maps=All31Registry.AllowedMaps.Select(x=>CombatMapRegistry.ForMap(source,x)).ToArray();Assert(maps.Sum(r=>r.Monsters.Count)==6088);Assert(maps.Sum(r=>r.ReadOnlyMonsters.Length)==9);Assert(maps.Count(r=>r.Monsters.Count==0)==12);Assert(maps.Max(r=>r.Monsters.Count)==930);Assert(maps.Max(r=>r.Budget.HealthPagesAt32)==30);Assert(maps.Sum(r=>r.Monsters.Values.Count(x=>!x.Respawn))==11);Throws(()=>CombatMapRegistry.ForMap(source,999));});
var map1=CombatMapRegistry.ForMap(source,1);
foreach(var change in new Func<MonsterRow,MonsterRow>[] {x=>x with{MapId=3},x=>x with{SourceJoinCombat=false},x=>x with{SourceUndead=true},x=>x with{Respawn=!x.Respawn},x=>x with{ModelId=x.ModelId+1},x=>x with{Role="Portal"},x=>x with{SpawnId=201},x=>x with{BinarySpawnRowSha256=x.CanonicalDecodedSpawnSha256},x=>x with{CanonicalDecodedPrototypeSha256=x.BinaryPrototypeRowSha256},x=>x with{SourceMapType=2},x=>x with{SourceStageIndex=1}})
Test("fresh wrong exact source identity "+change.Method.Name,()=>{var roster=Roster(map1);roster[0]=roster[0] with{Identity=change(roster[0].Identity)};var j=new Journal();Throws(()=>WorldCombatCore.CreateFresh(map1,roster,1,"owner",j,new Geometry()));Assert(j.Last==null);});
foreach(uint map in All31Registry.AllowedMaps.Where(x=>CombatMapRegistry.ForMap(source,x).Monsters.Count>0))Test("map "+map+" attack/death/map fence",()=>{
 using var f=new Fixture(CombatMapRegistry.ForMap(source,map));var q=f.Intent();string before=f.Core.Checkpoint;
 Assert(f.Core.Attack(f.Owner,q with{MapId=999}).Code=="Rejected:scope");Assert(f.Core.Attack(f.Owner,q with{MapEpoch=1}).Code=="Rejected:scope");Assert(before==f.Core.Checkpoint);
 var foreign=source.Monsters.Values.First(x=>x.MapId!=map);Assert(f.Core.Attack(f.Owner,q with{EntityId=foreign.EntityId}).Code=="Rejected:source_target");
 for(int i=0;i<3;i++){Assert(f.Hit().Death==null);f.Time.Advance(750);}var death=f.Hit();Assert(death.Death!=null&&death.Target!.Hp==0&&f.Core.OwnsDeath(death.Death));
 Assert(f.Geometry.Last!.MapId==map);Assert(f.Hit().Code=="Rejected:dead");Assert(f.Core.Snapshot().Targets.Count(x=>x.Hp==0)==1);
 var saved=f.Journal.Last!;var clock=new Clock();using var restored=WorldCombatCore.RestoreCommitted(f.Registry,"owner",3,f.Journal,new Geometry(),clock);
 Assert(!restored.OwnsDeath(death.Death));Assert(restored.Snapshot().Targets.Single(x=>x.Identity.EntityId==f.Source.EntityId).Hp==0);
 clock.Advance(29999);Assert(restored.Tick(3).Code=="NoChange");clock.Advance(1);
 Assert(restored.Tick(3).Count==(f.Source.Respawn?1:0));Assert(restored.Tick(3).Code=="NoChange");
});
foreach(var row in source.Monsters.Values.Where(x=>!x.Respawn&&x.SourceJoinCombat&&!x.SourceUndead))Test("source false no respawn "+row.SpawnId,()=>{
 using var f=new Fixture(CombatMapRegistry.ForMap(source,row.MapId),row.EntityId);f.Kill();f.Time.Advance(150000);Assert(f.Core.Tick(2).Code=="NoChange");Assert(f.Target.Hp==0&&f.Target.Generation==1);
 var clock=new Clock();using var c=WorldCombatCore.RestoreCommitted(f.Registry,"owner",3,f.Journal,new Geometry(),clock);clock.Advance(150000);Assert(c.Tick(3).Code=="NoChange");Assert(c.Snapshot().Targets.Single(x=>x.Identity.EntityId==row.EntityId).Generation==1);
});
foreach(var row in source.Monsters.Values.Where(x=>!x.SourceJoinCombat||x.SourceUndead))Test("source read only no attack "+row.SpawnId,()=>{
 var r=CombatMapRegistry.ForMap(source,row.MapId);var j=new Journal();using var c=WorldCombatCore.CreateFresh(r,Roster(r),2,"owner",j,new Geometry(),new Clock());var owner=c.BindAuthenticatedOwner("owner");Assert(c.UpdateOwner(owner,row.MapId,2,1,row.X,row.Z,true));Assert(c.Attack(owner,new(1,row.MapId,2,1,row.EntityId,1,1)).Code=="Rejected:source_target");Assert(c.Snapshot().Targets.All(x=>x.Identity.EntityId!=row.EntityId));
});
Test("cooldown/replay/owner/range/geometry",()=>{using var f=new Fixture(map1);var q=f.Intent();Assert(f.Core.Attack(null!,q).Code=="Rejected:owner");Assert(f.Hit().Code=="Committed");Assert(f.Core.Attack(f.Owner,q).Code=="Rejected:sequence");f.Time.Advance(749);Assert(f.Hit().Code=="Rejected:cooldown");f.Time.Advance(1);Assert(f.Hit().Code=="Committed");f.Time.Advance(750);f.Geometry.Allow=false;var cp=f.Core.Checkpoint;Assert(f.Hit().Code=="Rejected:geometry"&&f.Core.Checkpoint==cp);f.Geometry.Throw=true;Assert(f.Hit().Code=="Rejected:geometry");f.Geometry.Throw=false;f.Geometry.Allow=true;Assert(f.Core.RefreshOwnerPose(f.Owner,1,2,1,f.Source.X+2,f.Source.Z,true));Assert(f.Hit().Code=="Rejected:range");var old=f.Owner;var fresh=f.Core.BindAuthenticatedOwner("owner");Assert(f.Core.Attack(old,f.Intent()).Code=="Rejected:owner");Assert(!f.Core.UpdateOwner(fresh,1,2,1,double.NaN,0,true));});
Test("restore keeps cooldown and stale clock rejects",()=>{using var f=new Fixture(map1);f.Hit();var clock=new Clock();using var c=WorldCombatCore.RestoreCommitted(map1,"owner",3,f.Journal,new Geometry(),clock);var owner=c.BindAuthenticatedOwner("owner");var t=c.Snapshot().Targets.Single(x=>x.Identity.EntityId==f.Source.EntityId);Assert(c.UpdateOwner(owner,1,3,1,t.Identity.X,t.Identity.Z,true));var q=new AttackIntent(1,1,3,1,t.Identity.EntityId,1,t.Revision);clock.Advance(749);Assert(c.Attack(owner,q).Code=="Rejected:cooldown");clock.Advance(1);Assert(c.Attack(owner,q).Code=="Committed");clock.Advance(-1);Assert(c.Tick(3).Code=="Rejected:clock");});
foreach(var mode in new[]{"reject","unknown","throw","badack"})Test("journal "+mode+" lethal never acknowledged",()=>{using var f=new Fixture(map1);for(int i=0;i<3;i++){f.Hit();f.Time.Advance(750);}var cp=f.Core.Checkpoint;f.Journal.Mode=mode;var hit=f.Hit();Assert(hit.Death==null&&hit.Damage==0&&f.Core.Checkpoint==cp);Assert(f.Core.IsFaulted==(mode!="reject"));});
foreach(var mutate in new Func<CombatSnapshot,CombatSnapshot>[] {s=>s with{MapId=3},s=>s with{RuntimeMapId=1_000_003},s=>s with{RegistrySha256=new string('0',64)},s=>s with{MapSubsetSha256=new string('0',64)},s=>s with{CharacterId="other"},s=>s with{Targets=s.Targets.RemoveAt(0)},s=>s with{Targets=s.Targets.SetItem(0,s.Targets[0] with{Identity=s.Targets[0].Identity with{Respawn=!s.Targets[0].Identity.Respawn}})},s=>s with{Targets=s.Targets.SetItem(0,s.Targets[0] with{Hp=99})},s=>s with{Targets=s.Targets.SetItem(0,s.Targets[0] with{Generation=2})},s=>s with{LastAcceptedAttackAtMilliseconds=1000}})
Test("rehash invalid snapshot "+mutate.Method.Name,()=>{using var f=new Fixture(map1);var saved=f.Journal.Last!;var j=new Journal{Last=Rehash(saved with{After=mutate(saved.After)})};Throws(()=>WorldCombatCore.RestoreCommitted(map1,"owner",3,j,new Geometry(),new Clock()));Assert(j.Commits==0);});
Test("restore wrong map and old epoch",()=>{using var f=new Fixture(map1);Throws(()=>WorldCombatCore.RestoreCommitted(CombatMapRegistry.ForMap(source,3),"owner",3,f.Journal,new Geometry()));Throws(()=>WorldCombatCore.RestoreCommitted(map1,"owner",1,f.Journal,new Geometry()));Throws(()=>WorldCombatCore.RestoreCommitted(map1,"owner",2,f.Journal,new Geometry()));});
foreach(var mode in new[]{"reject","unknown","throw","badack"})Test("restore Resume "+mode+" no exposed authority",()=>{using var f=new Fixture(map1);var saved=f.Journal.Last;f.Journal.Mode=mode;Throws(()=>WorldCombatCore.RestoreCommitted(map1,"owner",3,f.Journal,new Geometry(),new Clock()));Assert(f.Journal.Last==saved);});
Test("roster duplicates and readonly injection reject before genesis",()=>{var roster=Roster(map1);roster[1]=roster[0];Throws(()=>WorldCombatCore.CreateFresh(map1,roster,2,"owner",new Journal(),new Geometry()));roster=Roster(map1);roster[0]=new(map1.ReadOnlyMonsters[0],1,true);Throws(()=>WorldCombatCore.CreateFresh(map1,roster,2,"owner",new Journal(),new Geometry()));});
Test("geometry reentrancy cannot move owner or attack",()=>{using var f=new Fixture(map1);f.Geometry.Callback=()=>{Assert(!f.Core.RefreshOwnerPose(f.Owner,1,2,1,999,999,true));Assert(f.Hit().Code=="Rejected:closed_or_reentrant");};Assert(f.Hit().Code=="Committed");});
Test("empty map rejects fabricated damage or respawn receipt",()=>{var r=CombatMapRegistry.ForMap(source,168);var j=new Journal();using var c=WorldCombatCore.CreateFresh(r,Roster(r),2,"owner",j,new Geometry(),new Clock());var genesis=j.Last!;foreach(var kind in new[]{"Respawn","Damage"}){var after=genesis.After with{Revision=1};var fake=Rehash(genesis with{Kind=kind,After=after,BeforeCheckpoint=genesis.AfterCheckpoint,BeforeRevision=0});var bad=new Journal{Last=fake};Throws(()=>WorldCombatCore.RestoreCommitted(r,"owner",3,bad,new Geometry(),new Clock()));Assert(bad.Commits==0);}});
Test("false source cannot restore fabricated respawn history",()=>{var row=source.Monsters.Values.First(x=>!x.Respawn&&x.SourceJoinCombat&&!x.SourceUndead);using var f=new Fixture(CombatMapRegistry.ForMap(source,row.MapId),row.EntityId);f.Kill();var saved=f.Journal.Last!;var index=saved.After.Targets.IndexOf(f.Target);var target=f.Target with{Generation=2,Revision=6,Hp=100,DiedAtMilliseconds=null};var after=saved.After with{Revision=5,Targets=saved.After.Targets.SetItem(index,target)};var forged=Rehash(saved with{Kind="Respawn",BeforeCheckpoint=saved.AfterCheckpoint,BeforeRevision=4,After=after,EntityId=null,Damage=0,KillerCharacterId=null,DeathId=null,ObservedAtMilliseconds=32250});Throws(()=>WorldCombatCore.RestoreCommitted(f.Registry,"owner",3,new Journal{Last=forged},new Geometry(),new Clock()));});
Test("old life and target revision rejected after respawn",()=>{using var f=new Fixture(map1);var old=f.Intent();f.Kill();f.Time.Advance(30000);Assert(f.Core.Tick(2).Count==1);var cp=f.Core.Checkpoint;Assert(f.Core.Attack(f.Owner,old with{RequestSequence=100}).Code=="Rejected:life_revision");Assert(f.Core.Checkpoint==cp);Assert(f.Hit().Code=="Committed");});
Test("same prototype cross map does not select a target",()=>{using var f=new Fixture(map1);var q=f.Intent();Assert(f.Core.Attack(f.Owner,q with{EntityId=300000201}).Code=="Rejected:source_target");Assert(f.Core.Attack(f.Owner,q with{MapId=3}).Code=="Rejected:scope");});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",assertions=checks,cases=cases.Count,names=cases,mapScopes=All31Registry.AllowedMaps.Select(id=>{var r=CombatMapRegistry.ForMap(source,id);return new{mapId=id,r.SubsetSha256,sourceRows=r.Budget.MonsterCount,candidates=r.Monsters.Count,readOnly=r.ReadOnlyMonsters.Length,sourceHealthPages=r.Budget.HealthPagesAt32};}).ToArray()}));
sealed class Clock:TimeProvider{long value;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>value;public void Advance(long ms)=>value+=ms;}
sealed class Geometry:IServerHitGeometry{public bool Allow=true,Throw;public HitSegment? Last;public Action? Callback;public bool Admits(HitSegment s){Last=s;Callback?.Invoke();if(Throw)throw new Exception("geometry");return Allow;}}
sealed class Journal:ICombatJournalRecovery{public CombatMutation? Last;public int Commits;public string Mode="ok";public CombatMutation ReadCurrent()=>Last!;public JournalAcknowledgement Commit(CombatMutation p){Commits++;if(Mode=="throw")throw new Exception("disk");if(Mode=="unknown")return new(JournalStatus.OutcomeUnknown,"","");if(Mode=="reject")return new(JournalStatus.Rejected,"","");if(Mode=="badack")return new(JournalStatus.Committed,"bad",p.AfterCheckpoint);if(Last!=null&&(p.BeforeCheckpoint!=Last.AfterCheckpoint||p.BeforeRevision!=Last.After.Revision))return new(JournalStatus.Rejected,"","");Last=p;return new(JournalStatus.Committed,p.MutationSha256,p.AfterCheckpoint);}}
sealed class Fixture:IDisposable{
 public CombatMapRegistry Registry;public Journal Journal=new();public Clock Time=new();public Geometry Geometry=new();public WorldCombatCore Core;public WorldCombatCore.OwnerHandle Owner;public MonsterRow Source;long sequence;
 public Fixture(CombatMapRegistry r,uint? entity=null){Registry=r;Source=entity is uint id?r.Monsters[id]:r.Monsters.Values.OrderBy(x=>x.EntityId).First();Core=WorldCombatCore.CreateFresh(r,r.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),2,"owner",Journal,Geometry,Time);Owner=Core.BindAuthenticatedOwner("owner");Core.UpdateOwner(Owner,r.MapId,2,1,Source.X,Source.Z,true);}
 public TargetState Target=>Core.Snapshot().Targets.Single(x=>x.Identity.EntityId==Source.EntityId);
 public AttackIntent Intent()=>new(++sequence,Registry.MapId,2,1,Source.EntityId,Target.Generation,Target.Revision);
 public AttackOutcome Hit()=>Core.Attack(Owner,Intent());public void Kill(){for(int i=0;i<4;i++){var hit=Hit();if(hit.Code!="Committed")throw new Exception(hit.Code);if(i<3)Time.Advance(750);}}
 public void Dispose()=>Core.Dispose();
}
