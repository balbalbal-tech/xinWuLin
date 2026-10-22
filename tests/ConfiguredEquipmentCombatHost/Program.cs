using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
// Historical catalog45/world53 evidence runner, deliberately not a current test entry.
if(Environment.GetEnvironmentVariable("EQUIPMENT262_HISTORICAL_EVIDENCE")!="1"||MobileBladeRootCombatContract.ActionCatalogVersion!=45)
 throw new InvalidOperationException("historical_equipment262_catalog45_evidence_only_not_current_acceptance");
if(args.Length!=2)throw new ArgumentException("readonly synthetic fixture file fresh private output");
byte[] original=File.ReadAllBytes(args[0]);var state=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;BusinessStore.Validate(state);
// NEW current-catalog synthetic initial state, not a production-save migration.
state.MobileTumoWorld=state.MobileTumoWorld! with{Version=53,Sha256=MobileBladeRootCombatPolicy.V2EnduranceHash};
foreach(uint k in state.MobileTumoCasts!.Keys.ToArray())state.MobileTumoCasts[k]=state.MobileTumoCasts[k] with{Version=53};
foreach(uint k in state.MobileBladeRootCombats!.Keys.ToArray())state.MobileBladeRootCombats[k]=state.MobileBladeRootCombats[k] with{Version=53};
BusinessStore.Validate(state);

int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);checks++;}
string Json(OnlineState s)=>JsonSerializer.Serialize(s,BusinessStore.Json);
OnlineState Clone(OnlineState s)=>JsonSerializer.Deserialize<OnlineState>(Json(s),BusinessStore.Json)!;
void Reject(Action f,string label){try{f();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException){Check(true,label);return;}throw new Exception("accepted:"+label);}
uint id=state.MobileTumoWeapons!.First(x=>x.Value.Version==3).Key;int gen=state.AdventurePlayers[id].CharacterGeneration;string key="gs-0-3-10005-base-blade-v1",account=state.Characters[id].Account;
var permit=ConfiguredWeaponGrantApproval.Authorize(id,gen,key,new HashSet<uint>{id},new HashSet<string>{key},1);long now=MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(state,id)+10000;
var grant=ConfiguredWeaponPolicy.StageGrant(state,permit,ConfiguredWeaponCatalog.Hash("262-grant"),ConfiguredWeaponCatalog.Hash("262-grant-request"),now);
MobileTumoEquipmentPolicy.StageSwap(state,id,(uint)grant.InitialBagSlot,uint.MaxValue,true);BusinessStore.Validate(state);
Check(state.MobileTumoWeapons![id].Version==4,"equip-only still owner4");
var approval=ConfiguredWeaponCombatApproval.Authorize(id,gen,account,new HashSet<string>{account},new HashSet<uint>{id},ConfiguredWeaponCatalog.Hash("NEW-test-explicit-admission"),key,new HashSet<string>{key});
var definition=OrdinaryRootDefinitions.ForBlade(state);string epoch=new('a',32);var origin=new MobileWenshuOrigin(8,0,0,0);uint target=28732;
StoredMobileTumoCast Accept(OnlineState s,string token,ConfiguredWeaponCombatApproval? allow)=>MobileTumoDemoPolicy.StageAccept(s,id,gen,ConfiguredWeaponCatalog.Hash(token),ConfiguredWeaponCatalog.Hash(token+"request"),123,now+10000,s.MobileMetricRecords[id].Resources.Mp,s.MobileMetricRecords[id].Resources.MaxMp,1,definition,epoch,target,ordinaryDispatchFrame:0,ordinaryOrigin:origin,configuredApproval:allow);
string before=Json(state);Reject(()=>Accept(state,"no-cap",null),"unnegotiated/new approval absent rejects");Check(Json(state)==before,"rejected acceptance no state effects");
Reject(()=>ConfiguredWeaponCombatApproval.Authorize(id,gen,account,new HashSet<string>(),new HashSet<uint>{id},ConfiguredWeaponCatalog.Hash("bad"),key,new HashSet<string>{key}),"account allowlist required");
var accepted=Accept(state,"accepted",approval);BusinessStore.Validate(state);
Check(state.MobileTumoWeapons![id].Version==5&&accepted.ConfiguredAttack?.Source.SourceInstanceId==10&&accepted.PhysicalAttack is null,"owner5 and separate actual instance10 snapshot");
Check(accepted.WeaponGuid==grant.Instance.Guid&&accepted.ConfiguredAttack!.Source.PhysicalPacked==grant.Instance.PhysicalPacked,"actual ledger packed pair and wire not1001 fallback");
Reject(()=>MobileTumoEquipmentPolicy.StageSwap(state,id,0,0,false),"pending configured cast forbids equip mutation");
var bad=Clone(state);bad.MobileTumoWeapons![id]=bad.MobileTumoWeapons[id] with{Version=4};Reject(()=>BusinessStore.Validate(bad),"combat history cannot downgrade owner marker");
var cancelled=Clone(state);var rng=cancelled.MobileBladeRootCombats![id];MobileTumoDemoPolicy.StageEnd(cancelled,id,accepted.Sequence,accepted.AcceptedMs+1,true,"NEW-test-cancel");BusinessStore.Validate(cancelled);
Check(cancelled.MobileBladeRootCombats[id]==rng&&cancelled.MobileTumoWeapons![id].Version==5,"cancel no RNG and durable owner5 retained");
var nonAttributeProgress=Clone(state);nonAttributeProgress.AdventurePlayers[id].Revision++;ConfiguredWeaponCombatPolicy.RequireCurrent(nonAttributeProgress,id,accepted);Check(true,"non-attribute player revision does not invalidate source-bound attributes");
var changedAttributes=Clone(state);changedAttributes.Gameplay.Actors[id].Revision++;Reject(()=>ConfiguredWeaponCombatPolicy.RequireCurrent(changedAttributes,id,accepted),"unexplained actor attribute revision rejects");
var owner=state.MobileTumoWeapons![id];MobileTumoDemoPolicy.StageOrdinaryActivate(state,id,accepted.Sequence,accepted.AcceptedMs+5,5);
var health=MobileBladeRootCombatPolicy.HealthPolicy(state);
StoredMobileBladeRootImpact Impact(OnlineState candidate)=>MobileBladeRootCombatPolicy.StageImpact(candidate,id,gen,accepted.Sequence,accepted.AcceptedMs+6,1,epoch,1,1,health.MaxHp,target,ordinaryTargetPoint:origin,ordinaryCoreFrame:6);
var attributeChanged=Clone(state);attributeChanged.Gameplay.Actors[id].Revision++;string noAttributeDamage=JsonSerializer.Serialize(attributeChanged,BusinessStore.Json);Reject(()=>Impact(attributeChanged),"changed attribute revision denies damage");Check(noAttributeDamage==JsonSerializer.Serialize(attributeChanged,BusinessStore.Json),"attribute rejection no RNG/resource/impact mutation");
var equipmentChanged=Clone(state);equipmentChanged.AdventurePlayers[id].Inventory.Equipment[2]=1;string noEquipmentDamage=JsonSerializer.Serialize(equipmentChanged,BusinessStore.Json);Reject(()=>Impact(equipmentChanged),"different current equipment denies damage");Check(noEquipmentDamage==JsonSerializer.Serialize(equipmentChanged,BusinessStore.Json),"equipment rejection no RNG/resource/impact mutation");
var rollback=Clone(state);rollback.AdventurePlayers[id].Revision=accepted.ConfiguredAttack!.PlayerRevision;Reject(()=>Impact(rollback),"player revision rollback rejected");
var impact=Impact(state);
MobileTumoDemoPolicy.StageOrdinaryRetire(state,id,accepted.Sequence,accepted.AcceptedMs+7,7);MobileTumoDemoPolicy.StageEnd(state,id,accepted.Sequence,accepted.AcceptedMs+1100,false,"normal");BusinessStore.Validate(state);
Check(impact.Trace.PhysicalAttack?.Snapshot.SourceInstanceId==10&&impact.Trace.PhysicalAttack.Snapshot.Version==2,"actual production damage trace carries new source snapshot");
Check(impact.Trace.Contract==ConfiguredWeaponCombatContract.Sha256,"damage trace independently names NEW capability");
var settled=state.MobileTumoCasts![id].Casts.Last();before=Json(state);var replay=Accept(state,"accepted",null);Check(replay==settled&&Json(state)==before,"historical replay precedes new approval and does not consume resources/RNG");
var cold=Clone(state);BusinessStore.Validate(cold);Check(Json(cold)==Json(state),"cold validation recomputes actual damage trace");
if(Directory.Exists(args[1]))throw new IOException("fresh-output-required");Directory.CreateDirectory(args[1]);File.WriteAllText(Path.Combine(args[1],"business-world.json"),Json(state));
var navs=new Dictionary<uint,Jianxia2.MobileMetric.MetricNavigation>{[25]=Jianxia2.MobileMetric.MetricNavigation.Load(Path.Combine(AppContext.BaseDirectory,"Adventure/Resources/quanzhou-navigation.json.gz"),MobileMapDefinition.Resolve(25,true)),[8]=Jianxia2.MobileMetric.MetricNavigation.Load(Path.Combine(AppContext.BaseDirectory,"CombatTestMap/Resources/quanzhou-west-navigation.json.gz"),MobileMapDefinition.Resolve(8,true))};
byte[] disk=File.ReadAllBytes(Path.Combine(args[1],"business-world.json"));using(var opened=new BusinessStore(args[1],permittedWorlds:Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Concat(state.Gameplay.Actors.Values.Select(a=>a.Map)).ToHashSet(),portalNavigations:navs,tumoDemoEnabled:true,bladeRootEnduranceEnabled:true)){Check(opened.State.MobileTumoWeapons![id].Version==5,"actual Store cold opens owner5");Check(disk.SequenceEqual(File.ReadAllBytes(Path.Combine(args[1],"business-world.json"))),"cold open no automatic attack or save rewrite");}
SourceRegistryChecks.Run(args[1],Check);
Check(original.SequenceEqual(File.ReadAllBytes(args[0])),"synthetic source fixture unchanged");Console.WriteLine($"FINALPASS ConfiguredCombatHost {checks}");
