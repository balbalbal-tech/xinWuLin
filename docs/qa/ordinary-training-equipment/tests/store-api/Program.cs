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
// Isolated persistence API tests, not actual NPC/UI gameplay or imported owned inventory.
if(args.Length!=2)throw new ArgumentException("repository isolated-new-test-directory");
var config=Path.Combine(Path.GetFullPath(args[0]),"config/new-configured-world");var work=Path.GetFullPath(args[1]);
if(Directory.Exists(work))throw new Exception("fresh test directory required");Directory.CreateDirectory(work);
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));
var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
var startup=NewDefaultGenericQuestStartup.LoadGuide1206(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));var deployment=startup.GuideBinding!.Deployment;
var creation=OrdinaryGenericFreshCreationPolicy.CreateNamed("训练测试",1);var initial=new QuestWorldPosition(25,1,1,74.416,0,79.4823);
var checks=new List<string>();void Check(bool b,string n){if(!b)throw new Exception(n);checks.Add(n);}
void Reject(Action a,string n){try{a();}catch(Exception e)when(e is InvalidDataException or QuestStoreConflictException or QuestStoreFaultedException){checks.Add(n);return;}throw new Exception("expected rejection: "+n);}
string Id()=>Guid.NewGuid().ToString("N");
FreshCombatQuestStore Create(string path)=>FreshCombatQuestStore.CreateTrainingEquipmentGeneric(path,policy,initial,registry,deployment,creation);
FreshCombatQuestStore Open(string path,IQuestStoreFaultInjector? fault=null)=>FreshCombatQuestStore.OpenTrainingEquipmentGeneric(path,policy,registry,deployment,creation,fault);
(AggregateLease Owner,MapJournal Journal,WorldCombatCore Core) Enter(FreshCombatQuestStore s)
{
 var b=s.Read();var owner=s.BindAuthenticatedOwner(b.CharacterId);var pos=b.Position with{MapEpoch=b.Position.MapEpoch+1,Revision=b.Position.Revision+1};var context=new TrustedCombatContext(b.CharacterId,b.ConnectionGeneration+1,pos,b.PlayerLife!.Hp>0);
 var geometry=new Geometry();var journal=s.PrepareMapEntry(owner,b,()=>context,geometry);var map=CombatMapRegistry.ForMap(registry,(uint)pos.MapId);
 var core=b.Maps.ContainsKey((uint)pos.MapId)?WorldCombatCore.RestoreCommitted(map,b.CharacterId,pos.MapEpoch,journal,geometry):WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),pos.MapEpoch,b.CharacterId,journal,geometry);
 return(owner,journal,core);
}
void ConstantFacts(CombatQuestSnapshot s,string label)
{Check(s.PlayerLife==OrdinaryPlayerLife.Fresh&&s.TotalExperience==0&&s.SpentExperience==0&&s.DerivedLevel==1&&s.GenericRoot is null,label+" HP XP level quest unchanged");}
Check(FreshCombatQuestStore.TrainingEquipmentPolicySha256=="7c5a795dc7a465522d4867e4ca611dda3493f4964316fe6b343f303b8a287f5b","canonical training policy hash");
string main=Path.Combine(work,"new");TrainingEquipmentState equipped;string claimOperation=Id();
using(var s=Create(main))
{
 var genesis=s.Read();Check(s.IsTrainingEquipmentProfile&&genesis.Equipment is{Revision:0,ClaimReceipt:null,WeaponItemKey:null}&&genesis.Inventory.Count==0,"fresh profile empty owned/reservation/receipt");
 using(var doc=JsonDocument.Parse(s.ReadCommittedBytes()))Check(doc.RootElement.GetProperty("schemaVersion").GetInt32()==13,"actual schema13");
 var unentered=s.BindAuthenticatedOwner(genesis.CharacterId);Reject(()=>s.ClaimTrainingWeapon(unentered,genesis,Id()),"lease without admitted map rejected");
 var map=Enter(s);using var journal=map.Journal;using var core=map.Core;var before=s.Read();
 Reject(()=>s.EquipTrainingWeapon(map.Owner,before,Id()),"cannot equip unowned");Reject(()=>s.UnequipTrainingWeapon(map.Owner,before,Id()),"cannot unequip empty slot");
 Reject(()=>s.ClaimTrainingWeapon(unentered,before,Id()),"retired owner cannot claim");Reject(()=>s.ClaimTrainingWeapon(map.Owner,before,"not-an-operation"),"invalid operation rejected");
 Check(s.Read().AggregateSha256==before.AggregateSha256,"all preclaim rejects root unchanged");
 var claimed=s.ClaimTrainingWeapon(map.Owner,before,claimOperation);
 Check(claimed.StoreRevision==before.StoreRevision+1&&claimed.Inventory.Count==1&&claimed.Inventory[FreshCombatQuestStore.TrainingWeaponItemKey]==1&&claimed.Equipment is{Revision:1,Equipped:false}&&claimed.Equipment.ClaimReceipt?.Kind=="Claim","unique claim atomic one owned and receipt");
 Check(claimed.Equipment!.ClaimReceipt!.BeforeAggregateSha256==before.AggregateSha256&&claimed.Equipment.ClaimReceipt.StoreRevision==claimed.StoreRevision,"claim exact predecessor CAS receipt");
 Reject(()=>s.ClaimTrainingWeapon(map.Owner,claimed,Id()),"repeat claim fresh operation rejected");Reject(()=>s.ClaimTrainingWeapon(map.Owner,claimed,claimOperation),"same claim operation rejected");Reject(()=>s.EquipTrainingWeapon(map.Owner,before,Id()),"stale aggregate CAS rejected");
 Check(s.Read().AggregateSha256==claimed.AggregateSha256,"claim retry/stale denies zero commit");
 var e=s.EquipTrainingWeapon(map.Owner,claimed,Id());equipped=e.Equipment!;
 Check(e.InventorySha256==claimed.InventorySha256&&e.Equipment!.WeaponItemKey==FreshCombatQuestStore.TrainingWeaponItemKey&&e.Equipment.ClaimReceipt==claimed.Equipment.ClaimReceipt&&e.Equipment.Operations.Length==2,"equip reservation only same owned and once receipt");
 Reject(()=>s.EquipTrainingWeapon(map.Owner,e,Id()),"already equipped rejected");Check(s.Read().AggregateSha256==e.AggregateSha256,"double equip root unchanged");ConstantFacts(e,"claim/equip");
}
using(var s=Open(main))
{
 Check(JsonSerializer.Serialize(s.Read().Equipment)==JsonSerializer.Serialize(equipped),"recover exact equipped ledger");var map=Enter(s);using var journal=map.Journal;using var core=map.Core;
 Check(JsonSerializer.Serialize(s.Read().Equipment)==JsonSerializer.Serialize(equipped),"legal Resume preserves equipment");
 var before=s.Read();var u=s.UnequipTrainingWeapon(map.Owner,before,Id());
 Check(u.InventorySha256==before.InventorySha256&&u.Inventory[FreshCombatQuestStore.TrainingWeaponItemKey]==1&&u.Equipment!.WeaponItemKey is null&&u.Equipment.ClaimReceipt==before.Equipment!.ClaimReceipt,"unequip clear only no added ownership");
 Reject(()=>s.UnequipTrainingWeapon(map.Owner,u,Id()),"repeat unequip rejected");Reject(()=>s.EquipTrainingWeapon(map.Owner,u,claimOperation),"older persisted operation replay rejected");
 Check(s.Read().AggregateSha256==u.AggregateSha256,"duplicate and persisted replay no writes");ConstantFacts(u,"reopen/unequip");
 var dead=s.DamageOrdinaryPlayer(map.Owner,u,1,1,100);Check(dead.PlayerLife!.Hp==0,"lawful test server damage to dead");
 Reject(()=>s.EquipTrainingWeapon(map.Owner,dead,Id()),"dead equipment action rejected");Check(s.Read().AggregateSha256==dead.AggregateSha256,"dead rejection no commit");
}
using(var s=Open(main)){Check(s.Read().Equipment is{Equipped:false,Revision:3}&&s.Read().Inventory[FreshCombatQuestStore.TrainingWeaponItemKey]==1,"reopen unequipped conserved total");}
Reject(()=>{using var _=FreshCombatQuestStore.OpenOrdinaryGeneric(main,policy,registry,deployment,creation);},"old API cannot open new profile");
string legacy=Path.Combine(work,"legacy12");byte[] legacyBytes;
using(var old=FreshCombatQuestStore.CreateOrdinaryGeneric(legacy,policy,initial,registry,deployment,creation)){legacyBytes=old.ReadCommittedBytes();Check(old.Read().Equipment is null,"old profile has no partition");using var doc=JsonDocument.Parse(legacyBytes);Check(doc.RootElement.GetProperty("schemaVersion").GetInt32()==12&&!doc.RootElement.TryGetProperty("equipment",out _),"old schema12 canonical omits new field");}
Reject(()=>{using var _=Open(legacy);},"new API rejects legacy no migration");
using(var old=FreshCombatQuestStore.OpenOrdinaryGeneric(legacy,policy,registry,deployment,creation)){Check(old.ReadCommittedBytes().SequenceEqual(legacyBytes),"legacy12 open preserves exact canonical bytes");var m=Enter(old);using var j=m.Journal;using var c=m.Core;Reject(()=>old.ClaimTrainingWeapon(m.Owner,old.Read(),Id()),"legacy cannot claim new equipment");}
using(var old=FreshCombatQuestStore.OpenOrdinaryGeneric(legacy,policy,registry,deployment,creation))Check(old.Read().Equipment is null&&old.Read().Inventory.Count==0,"legacy normal map Resume still recovers");
foreach(var point in Enum.GetValues<QuestStoreFaultPoint>())
{
 string path=Path.Combine(work,"fault-"+point);using(var seed=Create(path)){var m=Enter(seed);m.Core.Dispose();m.Journal.Dispose();}
 var injector=new Injector(point);long rev;
 using(var s=Open(path,injector))
 {
  var m=Enter(s);using var j=m.Journal;using var c=m.Core;var b=s.Read();rev=b.StoreRevision;injector.Armed=true;
  Reject(()=>s.ClaimTrainingWeapon(m.Owner,b,Id()),"fault "+point+" unknown no success");Check(s.IsFaulted,"fault "+point+" latched");Reject(()=>s.Read(),"fault "+point+" forbids unknown read");
 }
 using(var s=Open(path))
 {
  bool published=point is QuestStoreFaultPoint.AfterCommitPublish or QuestStoreFaultPoint.AfterCommitDirectorySync;var a=s.Read();
  Check(a.StoreRevision==rev+(published?1:0)&&a.Inventory.GetValueOrDefault(FreshCombatQuestStore.TrainingWeaponItemKey)==(published?1:0)&&(a.Equipment!.ClaimReceipt is not null)==published,"fault "+point+" atomic recovered old-or-new");
  var m=Enter(s);using var j=m.Journal;using var c=m.Core;
  if(published){var b=s.Read();Reject(()=>s.ClaimTrainingWeapon(m.Owner,b,Id()),"fault "+point+" recovered claim cannot repeat");Check(s.Read().AggregateSha256==b.AggregateSha256,"fault "+point+" retry no write");}
  else{var a2=s.ClaimTrainingWeapon(m.Owner,s.Read(),Id());Check(a2.Inventory[FreshCombatQuestStore.TrainingWeaponItemKey]==1&&a2.Equipment!.Operations.Length==1,"fault "+point+" safe known uncommitted retry once");}
 }
}
// Rehash only an isolated test copy's last commit, so checks reach semantic recovery, not a plain checksum failure.
void Tamper(string label,Action<JsonObject> change)
{
 string path=Path.Combine(work,"tamper-"+label);Directory.CreateDirectory(path);foreach(var f in Directory.GetFiles(main))File.Copy(f,Path.Combine(path,Path.GetFileName(f)));
 string cf=Directory.GetFiles(path,"commit-*.json").Order(StringComparer.Ordinal).Last();var commit=JsonNode.Parse(File.ReadAllBytes(cf))!.AsObject();var a=JsonNode.Parse(File.ReadAllBytes(Path.Combine(path,commit["aggregateFile"]!.GetValue<string>())))!.AsObject();change(a);
 var bytes=System.Text.Encoding.UTF8.GetBytes(a.ToJsonString());string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();string name="state-"+hash+".json";File.WriteAllBytes(Path.Combine(path,name),bytes);commit["aggregateSha256"]=hash;commit["aggregateFile"]=name;
 // Inventory identity must also match, otherwise a bad inventory checksum masks reservation validation.
 var inv=a["inventory"]!.Deserialize<ImmutableSortedDictionary<string,int>>()!;commit["inventorySha256"]=QuestModel.InventorySha256(inv);File.WriteAllText(cf,commit.ToJsonString());
 Reject(()=>{using var _=Open(path);},"semantic recovery rejects "+label);
}
Tamper("reservation-without-owner",a=>a["inventory"]!.AsObject().Remove(FreshCombatQuestStore.TrainingWeaponItemKey));
Tamper("qty-duplication",a=>a["inventory"]![FreshCombatQuestStore.TrainingWeaponItemKey]=2);
Tamper("foreign-slot",a=>a["equipment"]!["weaponItemKey"]="NEW-mobile-item-v1:1010");
Tamper("claim-receipt-rewrite",a=>a["equipment"]!["claimReceipt"]!["policySha256"]=new string('a',64));
Tamper("erase-ledger",a=>{a["equipment"]=new JsonObject{["revision"]=0,["claimReceipt"]=null,["weaponItemKey"]=null,["operations"]=new JsonArray()};a["inventory"]=new JsonObject();});
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,scope="Store API and real immutable publication/recovery; isolated test characters, no actual NPC/Main coverage"},new JsonSerializerOptions{WriteIndented=true}));
sealed class Geometry:IServerHitGeometry{public bool Admits(HitSegment _) => true;}
sealed class Injector(QuestStoreFaultPoint point):IQuestStoreFaultInjector{public bool Armed;public void Hit(QuestStoreFaultPoint p){if(Armed&&p==point)throw new IOException("isolated-test-fault");}}
