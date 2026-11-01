using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31Combat;
// Isolated trusted Store/Core APIs. Synthetic contacts/clock/geometry, NOT actual Main/NPC/real elapsed time.
if(args.Length!=2)throw new ArgumentException("repo isolated-new-directory");
var config=Path.Combine(Path.GetFullPath(args[0]),"config/new-configured-world");var work=Path.GetFullPath(args[1]);if(Directory.Exists(work))throw new Exception("new directory required");Directory.CreateDirectory(work);
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
var deployment=NewDefaultGenericQuestStartup.LoadGuide1206(config,Path.Combine(config,"npc-readonly-source.v1.json.gz")).GuideBinding!.Deployment;
var creation=OrdinaryGenericFreshCreationPolicy.CreateNamed("伤害测试",2);var initial=new QuestWorldPosition(25,1,1,74.416,0,79.4823);const uint targetId=100013714;
var checks=new List<string>();void Check(bool v,string n){if(!v)throw new Exception(n);checks.Add(n);}string Id()=>Guid.NewGuid().ToString("N");
void Reject(Action a,string n){try{a();}catch(Exception e)when(e is InvalidDataException or QuestStoreConflictException or QuestStoreFaultedException){checks.Add(n);return;}throw new Exception("expected rejection: "+n);}
FreshCombatQuestStore Create(string path)=>FreshCombatQuestStore.CreateTrainingDamageGeneric(path,policy,initial,registry,deployment,creation);
FreshCombatQuestStore Open(string path,IQuestStoreFaultInjector? fault=null)=>FreshCombatQuestStore.OpenTrainingDamageGeneric(path,policy,registry,deployment,creation,fault);
Run Enter(FreshCombatQuestStore s,Geometry? geometry=null)
{
 var b=s.Read();var owner=s.BindAuthenticatedOwner(b.CharacterId);var target=CombatMapRegistry.ForMap(registry,3).Monsters[targetId];var pos=b.Position with{MapId=3,MapEpoch=b.Position.MapEpoch+1,Revision=b.Position.Revision+1,X=target.X,Z=target.Z};var context=new TrustedCombatContext(b.CharacterId,b.ConnectionGeneration+1,pos,b.PlayerLife!.Hp>0);
 geometry??=new();var clock=new Clock();var journal=s.PrepareMapEntry(owner,b,()=>context,geometry);var map=CombatMapRegistry.ForMap(registry,3);
 var core=b.Maps.ContainsKey(3)?WorldCombatCore.RestoreCommitted(map,b.CharacterId,pos.MapEpoch,journal,geometry,clock):WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),pos.MapEpoch,b.CharacterId,journal,geometry,clock);
 var actor=core.BindAuthenticatedOwner(b.CharacterId);if(!core.UpdateOwner(actor,3,pos.MapEpoch,pos.Revision,pos.X,pos.Z,true))throw new Exception("bind actor");return new(s,owner,journal,core,actor,clock);
}
void Hit(Run r,int wanted,string label)
{
 var before=r.Store.Read();var target=before.Combat!.Targets.Single(t=>t.Identity.EntityId==targetId);var outcome=r.Attack(targetId);
 Check(outcome.Code=="Committed"&&outcome.Damage==wanted&&outcome.Target!.Hp==target.Hp-wanted,label+" exact committed clipped damage");var a=r.Store.Read();var m=a.Maps[3];var proof=m.DamageBinding!;
 Check(proof.BeforeStoreRevision==before.StoreRevision&&proof.BeforeAggregateSha256==before.AggregateSha256&&proof.PolicySha256==FreshCombatQuestStore.TrainingDamagePolicySha256&&proof.BaseDamage==(before.Equipment!.Equipped?27:25),label+" proof exact predecessor equipment");
 Check(a.StoreRevision==before.StoreRevision+1&&JsonSerializer.Serialize(a.Equipment)==JsonSerializer.Serialize(before.Equipment)&&a.InventorySha256==before.InventorySha256&&a.PlayerLife==before.PlayerLife&&a.TotalExperience==before.TotalExperience,label+" one root damage preserves ownership life XP");
 Check(a.Combat!.Targets.Where(t=>t.Identity.EntityId!=targetId).SequenceEqual(before.Combat!.Targets.Where(t=>t.Identity.EntityId!=targetId)),label+" all other targets unchanged");
 var root=a.AggregateSha256;var replay=r.Core.AttackAtRuntimePose(r.Actor,r.LastIntent!,r.LastPose);Check(replay.Code.StartsWith("Rejected:")&&r.Store.Read().AggregateSha256==root,label+" same request no repeat damage");
}
Check(FreshCombatQuestStore.TrainingDamagePolicySha256=="ee696328dac2844b31d3726bff5d14db4ab79755cdac35f27ed3d049ae8e9b13","C# canonical damage policy SHA exact");
foreach(var scenario in new[]{"equipped","mixed","mixed23","unarmed"})
{
 var path=Path.Combine(work,scenario);using(var s=Create(path)){Check(s.IsTrainingDamageProfile&&!s.IsTrainingEquipmentProfile&&s.Read().Equipment is{Equipped:false},scenario+" exact fresh14 independent");using var doc=JsonDocument.Parse(s.ReadCommittedBytes());Check(doc.RootElement.GetProperty("schemaVersion").GetInt32()==14,scenario+" persisted schema14");using var r=Enter(s);s.ClaimTrainingWeapon(r.Owner,s.Read(),Id());if(scenario!="unarmed")s.EquipTrainingWeapon(r.Owner,s.Read(),Id());}
 var damages=scenario=="equipped"?new[]{27,27,27,19}:scenario=="mixed"?new[]{27,25,27,21}:scenario=="mixed23"?new[]{27,25,25,23}:new[]{25,25,25,25};
 for(int i=0;i<4;i++)using(var s=Open(path))
 {
  using var r=Enter(s);if((scenario=="mixed"||scenario=="mixed23")&&i==1)s.UnequipTrainingWeapon(r.Owner,s.Read(),Id());if(scenario=="mixed"&&i==2)s.EquipTrainingWeapon(r.Owner,s.Read(),Id());Hit(r,damages[i],scenario+" hit"+(i+1));
 }
 using(var s=Open(path)){Check(s.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==targetId).Hp==0&&s.Read().KillQuest.Deaths.Length==1&&s.Read().TotalExperience==0,scenario+" complete history unique death no reward");using var r=Enter(s);var b=s.Read();r.Clock.Advance(30001);Check(r.Core.Tick(b.Position.MapEpoch).Code=="Committed",scenario+" legal due respawn");Check(s.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==targetId) is{Hp:100,Generation:2},scenario+" fresh target life");}
 using(var s=Open(path)){Check(s.Read().KillQuest.Deaths.Length==1&&s.Read().Inventory[FreshCombatQuestStore.TrainingWeaponItemKey]==1,scenario+" respawn full replay ownership death preserved");s.VerifyHistoryBytes();}
}
var race=Path.Combine(work,"race");using(var s=Create(race))
{
 var g=new Geometry();using var r=Enter(s,g);s.ClaimTrainingWeapon(r.Owner,s.Read(),Id());s.EquipTrainingWeapon(r.Owner,s.Read(),Id());var b=s.Read();g.Once=()=>s.UnequipTrainingWeapon(r.Owner,s.Read(),Id());var outcome=r.Attack(targetId);
 Check(outcome.Code=="Rejected:commit"&&!r.Core.IsFaulted,"gear changed after capture rejects stale damage without unknown");Check(s.Read().StoreRevision==b.StoreRevision+1&&s.Read().Combat!.Targets.SequenceEqual(b.Combat!.Targets)&&s.Read().Equipment is{Equipped:false},"only explicit Unequip commits during stale attack");Hit(r,25,"new sequence after rejected binding");
}
using(var s=Open(race))Check(s.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==targetId).Hp==75,"race terminal complete history restores one25");
foreach(var point in Enum.GetValues<QuestStoreFaultPoint>())
{
 string path=Path.Combine(work,"fault-"+point);using(var s=Create(path)){using var r=Enter(s);s.ClaimTrainingWeapon(r.Owner,s.Read(),Id());s.EquipTrainingWeapon(r.Owner,s.Read(),Id());}
 var injector=new Injector(point);long rev;
 using(var s=Open(path,injector)){using var r=Enter(s);rev=s.Read().StoreRevision;injector.Armed=true;var outcome=r.Attack(targetId);Check(outcome.Code=="CommitOutcomeUnknown"&&s.IsFaulted&&r.Core.IsFaulted,"damage fault "+point+" unknown latched");Reject(()=>s.Read(),"damage fault "+point+" no optimistic root read");}
 using(var s=Open(path)){bool published=point is QuestStoreFaultPoint.AfterCommitPublish or QuestStoreFaultPoint.AfterCommitDirectorySync;Check(s.Read().StoreRevision==rev+(published?1:0)&&s.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==targetId).Hp==(published?73:100)&&s.Read().Equipment is{Equipped:true},"damage fault "+point+" same equipped proof old-or-new atomically recovered");}
}
// Fresh legacy13 remains fixed25 even when its existing training item is equipped.
var legacy=Path.Combine(work,"legacy13");using(var s=FreshCombatQuestStore.CreateTrainingEquipmentGeneric(legacy,policy,initial,registry,deployment,creation))
{using var r=Enter(s);s.ClaimTrainingWeapon(r.Owner,s.Read(),Id());s.EquipTrainingWeapon(r.Owner,s.Read(),Id());var outcome=r.Attack(targetId);Check(outcome.Code=="Committed"&&outcome.Damage==25&&s.Read().Maps[3].DamageBinding is null,"old13 equipped remains25 no proof field");}
using(var s=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(legacy,policy,registry,deployment,creation))Check(s.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==targetId).Hp==75,"old13 fixed25 history recovers");
Reject(()=>{using var s=Open(legacy);},"new14 does not migrate13");Reject(()=>{using var s=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(race,policy,registry,deployment,creation);},"old13 rejects14");
// Rehashed last nonlethal map only, reaching semantic proof validation rather than bare hash check.
void Tamper(string label,Func<CombatMutation,CombatMutation> change)
{
 string path=Path.Combine(work,"tamper-"+label);Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(race))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
 string cp=Directory.GetFiles(path,"commit-*.json").Order(StringComparer.Ordinal).Last();var commit=JsonNode.Parse(File.ReadAllBytes(cp))!.AsObject();var root=JsonNode.Parse(File.ReadAllBytes(Path.Combine(path,commit["aggregateFile"]!.GetValue<string>())))!.AsObject();var mh=root["mapHashes"]!["3"]!.GetValue<string>();var options=new JsonSerializerOptions(JsonSerializerDefaults.Web);var m=JsonSerializer.Deserialize<CombatMutation>(File.ReadAllBytes(Path.Combine(path,"map-"+mh+".json")),options)!;m=change(m);m=m with{AfterCheckpoint=NewCombatPolicy.Hash(m.After),MutationSha256=""};m=m with{MutationSha256=NewCombatPolicy.Hash(m)};
 string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();var mapBytes=JsonSerializer.SerializeToUtf8Bytes(m,options);string mapHash=Hash(mapBytes);File.WriteAllBytes(Path.Combine(path,"map-"+mapHash+".json"),mapBytes);root["mapHashes"]!["3"]=mapHash;var rootBytes=System.Text.Encoding.UTF8.GetBytes(root.ToJsonString());string rootHash=Hash(rootBytes);File.WriteAllBytes(Path.Combine(path,"state-"+rootHash+".json"),rootBytes);commit["aggregateFile"]="state-"+rootHash+".json";commit["aggregateSha256"]=rootHash;File.WriteAllText(cp,commit.ToJsonString());Reject(()=>{using var s=Open(path);},"rehashed semantic tamper "+label);
}
Tamper("wrong-root",m=>m with{DamageBinding=m.DamageBinding! with{BeforeAggregateSha256=new string('a',64)}});
Tamper("wrong-equipment",m=>m with{DamageBinding=m.DamageBinding! with{EquipmentSha256=new string('b',64)}});
Tamper("wrong-policy",m=>m with{DamageBinding=m.DamageBinding! with{PolicySha256=new string('c',64)}});
Tamper("missing-proof",m=>m with{DamageBinding=null});
Tamper("equipped27-on-unarmed-root",m=>{var t=m.After.Targets.Single(t=>t.Identity.EntityId==targetId);int index=m.After.Targets.IndexOf(t);return m with{Damage=27,DamageBinding=m.DamageBinding! with{BaseDamage=27},After=m.After with{Targets=m.After.Targets.SetItem(index,t with{Hp=73})}};});
// Rehash a non-latest proof and the following commit chain; latest map is Respawn, not the changed Damage.
{
 var source=Path.Combine(work,"equipped");var path=Path.Combine(work,"tamper-intermediate-proof");Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(source))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
 var options=new JsonSerializerOptions(JsonSerializerDefaults.Web);bool changed=false;string? previousCommit=null;
 string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 foreach(var cp in Directory.GetFiles(path,"commit-*.json").Order(StringComparer.Ordinal))
 {
  var c=JsonNode.Parse(File.ReadAllBytes(cp))!.AsObject();var a=JsonNode.Parse(File.ReadAllBytes(Path.Combine(path,c["aggregateFile"]!.GetValue<string>())))!.AsObject();
  if(!changed&&a["mapHashes"]!["3"] is JsonNode mapNode)
  {
   var m=JsonSerializer.Deserialize<CombatMutation>(File.ReadAllBytes(Path.Combine(path,"map-"+mapNode.GetValue<string>()+".json")),options)!;
   if(m.Kind=="Damage")
   {
    m=m with{DamageBinding=m.DamageBinding! with{EquipmentSha256=new string('d',64)},MutationSha256=""};m=m with{MutationSha256=NewCombatPolicy.Hash(m)};var mb=JsonSerializer.SerializeToUtf8Bytes(m,options);var mh=Hash(mb);File.WriteAllBytes(Path.Combine(path,"map-"+mh+".json"),mb);a["mapHashes"]!["3"]=mh;
    var ab=System.Text.Encoding.UTF8.GetBytes(a.ToJsonString());var ah=Hash(ab);File.WriteAllBytes(Path.Combine(path,"state-"+ah+".json"),ab);c["aggregateFile"]="state-"+ah+".json";c["aggregateSha256"]=ah;changed=true;
   }
  }
  if(changed){if(previousCommit is not null)c["previousCommitSha256"]=previousCommit;var cb=System.Text.Encoding.UTF8.GetBytes(c.ToJsonString());File.WriteAllBytes(cp,cb);previousCommit=Hash(cb);}
 }
 Check(changed,"historical proof negative fixture actually changed nonlatest Damage");Reject(()=>{using var s=Open(path);},"complete chain rejects rehashed intermediate proof while latest Respawn unchanged");
}
// Last root contains a previous, unconsumed death. Rehashing its receipt cannot invent a different historical event.
{
 var source=Path.Combine(work,"equipped");var path=Path.Combine(work,"tamper-unconsumed-death");Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(source))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
 var cp=Directory.GetFiles(path,"commit-*.json").Order(StringComparer.Ordinal).Last();var c=JsonNode.Parse(File.ReadAllBytes(cp))!.AsObject();var a=JsonNode.Parse(File.ReadAllBytes(Path.Combine(path,c["aggregateFile"]!.GetValue<string>())))!.AsObject();a["killQuest"]!["deaths"]![0]!["mutationSha256"]=new string('e',64);var ab=System.Text.Encoding.UTF8.GetBytes(a.ToJsonString());var ah=Convert.ToHexString(SHA256.HashData(ab)).ToLowerInvariant();File.WriteAllBytes(Path.Combine(path,"state-"+ah+".json"),ab);c["aggregateFile"]="state-"+ah+".json";c["aggregateSha256"]=ah;File.WriteAllText(cp,c.ToJsonString());Reject(()=>{using var s=Open(path);},"exact map mutation ledger rejects rewritten unconsumed historical death");
}
// A noncombat root cannot rewrite an old death, even when not currently consumed by a quest.
{
 var path=Path.Combine(work,"tamper-noncombat-death");Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(Path.Combine(work,"equipped")))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
 using(var s2=Open(path)){using var r=Enter(s2);s2.UnequipTrainingWeapon(r.Owner,s2.Read(),Id());}
 using(var s2=Open(path))Check(s2.Read().Equipment is{Equipped:false}&&s2.Read().KillQuest.Deaths.Length==1,"legitimate noncombat root retains prior death before negative fixture");
 var cp=Directory.GetFiles(path,"commit-*.json").Order(StringComparer.Ordinal).Last();var c=JsonNode.Parse(File.ReadAllBytes(cp))!.AsObject();var a=JsonNode.Parse(File.ReadAllBytes(Path.Combine(path,c["aggregateFile"]!.GetValue<string>())))!.AsObject();a["killQuest"]!["deaths"]![0]!["mutationSha256"]=new string('f',64);var ab=System.Text.Encoding.UTF8.GetBytes(a.ToJsonString());var ah=Convert.ToHexString(SHA256.HashData(ab)).ToLowerInvariant();File.WriteAllBytes(Path.Combine(path,"state-"+ah+".json"),ab);c["aggregateFile"]="state-"+ah+".json";c["aggregateSha256"]=ah;File.WriteAllText(cp,c.ToJsonString());Reject(()=>{using var s2=Open(path);},"no map mutation forbids rehashed unconsumed death rewrite");
}
// Illegal non-current map Genesis: internally valid source/hash, but no actual current-map entry.
{
 var path=Path.Combine(work,"tamper-inactive-map-genesis");Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(Path.Combine(work,"equipped")))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
 string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();var oldCommitPath=Directory.GetFiles(path,"commit-*.json").Order(StringComparer.Ordinal).Last();var oldCommitBytes=File.ReadAllBytes(oldCommitPath);var c=JsonNode.Parse(oldCommitBytes)!.AsObject();var a=JsonNode.Parse(File.ReadAllBytes(Path.Combine(path,c["aggregateFile"]!.GetValue<string>())))!.AsObject();var map=CombatMapRegistry.ForMap(registry,25);var state=new CombatSnapshot(map.PolicyId,Id(),25,map.RuntimeMapId,1,0,a["characterId"]!.GetValue<string>(),All31Registry.FileSha256,map.SubsetSha256,-1,map.Monsters.Values.OrderBy(t=>t.EntityId).Select(t=>new TargetState(t,1,1,100,null)).ToImmutableArray());var mutation=new CombatMutation("Genesis",Id(),"",0,NewCombatPolicy.Hash(state),state,null,0,null,null,0,"");mutation=mutation with{MutationSha256=NewCombatPolicy.Hash(mutation)};var mb=JsonSerializer.SerializeToUtf8Bytes(mutation,new JsonSerializerOptions(JsonSerializerDefaults.Web));var mh=Hash(mb);File.WriteAllBytes(Path.Combine(path,"map-"+mh+".json"),mb);
 long next=c["sequence"]!.GetValue<long>()+1;a["storeRevision"]=next;a["mapHashes"]!["25"]=mh;a["killQuest"]!["combatTransactions"]!.AsArray().Add(mutation.TransactionId);var ab=System.Text.Encoding.UTF8.GetBytes(a.ToJsonString());var ah=Hash(ab);File.WriteAllBytes(Path.Combine(path,"state-"+ah+".json"),ab);c["sequence"]=next;c["previousCommitSha256"]=Hash(oldCommitBytes);c["aggregateSha256"]=ah;c["aggregateFile"]="state-"+ah+".json";File.WriteAllText(Path.Combine(path,$"commit-{next:0000000000000000}.json"),c.ToJsonString());Reject(()=>{using var s2=Open(path);},"rehashed non-current map Genesis cannot enter history without current map entry");
}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,scope="Store/Core API only synthetic trusted contact, clock and geometry; no actual NPC/Main, no GS formula claim"},new JsonSerializerOptions{WriteIndented=true}));
sealed class Clock:TimeProvider{long value;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>value;public void Advance(long milliseconds)=>value+=milliseconds;}
sealed class Geometry:IServerHitGeometry{public Action? Once;public bool Admits(HitSegment _){var a=Once;Once=null;a?.Invoke();return true;}}
sealed class Injector(QuestStoreFaultPoint point):IQuestStoreFaultInjector{public bool Armed;public void Hit(QuestStoreFaultPoint p){if(Armed&&p==point)throw new IOException("isolated-damage-test-fault");}}
sealed class Run(FreshCombatQuestStore store,AggregateLease owner,MapJournal journal,WorldCombatCore core,WorldCombatCore.OwnerHandle actor,Clock clock):IDisposable
{
 public FreshCombatQuestStore Store=>store;public AggregateLease Owner=>owner;public MapJournal Journal=>journal;public WorldCombatCore Core=>core;public WorldCombatCore.OwnerHandle Actor=>actor;public Clock Clock=>clock;long sequence;public AttackIntent? LastIntent;public long LastPose;
 public AttackOutcome Attack(uint entity){Clock.Advance(1000);var a=store.Read();var t=core.Snapshot().Targets.Single(t=>t.Identity.EntityId==entity);var pose=journal.CaptureOrdinaryPose(new(core,core.Snapshot().InstanceId,(uint)a.Position.MapId,a.Position.MapEpoch,t));LastPose=pose.PoseRevision;LastIntent=new(++sequence,(uint)a.Position.MapId,a.Position.MapEpoch,a.Position.Revision,entity,t.Generation,t.Revision);return core.AttackAtRuntimePose(actor,LastIntent,LastPose);}
 public void Dispose(){core.Dispose();journal.Dispose();}
}
