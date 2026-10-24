using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
int checks=0;void Check(bool condition,string name){if(!condition)throw new Exception(name);checks++;}
void Reject(Action action,string name){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception("NOT REJECTED "+name);}
var configured=ConfiguredCombatTestItemCatalog.Registry.Definitions;int configuredWeight=configured.Sum(d=>d.Weight);
const uint id=1;var policy=new CombatTestItemPolicy(args[0]);
OnlineState Fresh(){var state=new OnlineState{Gameplay=new(),CombatTestWorld=new()};state.Gameplay.Actors[id]=new(){Id=id,Generation=1,Level=1};state.AdventurePlayers[id]=new(){CharacterId=id,CharacterGeneration=1,PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version,PolicySha256=AdventureInitialPolicy.Sha256,AppearanceId=AdventureInitialPolicy.AppearanceId,Gender="male",CreatedUtc=DateTimeOffset.UnixEpoch,Hp=100,MaxHp=100,Inventory=new(){Width=8,Height=8,MaximumWeight=AdventureInitialPolicy.MaximumWeight,BagSlots=Enumerable.Repeat(0L,64).ToList()}};state.CombatTestWorld.Players[id]=new(){CharacterId=id,Generation=1,Resources=new(){Mana=100,MaxMana=100}};return state;}
OnlineState Clone(OnlineState state)=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
void Validate(OnlineState state)=>CombatTestItemPolicy.ValidatePlayer(state.AdventurePlayers[id],state.CombatTestWorld!.Players[id],state.Gameplay.Actors[id].Level);
long sequence=0;
string? Apply(OnlineState state,string action,long item=0,int generation=0,int slot=0){long n=++sequence;string operation=n.ToString("x32");var code=policy.Apply(state,id,action,item,generation,slot,operation,1000+n);if(code is null){state.CombatTestWorld!.Players[id].Receipts.Add(new(){OperationId=operation,Action=action,AcceptedUnixMs=1000+n,IntentSha256=new string('0',64)});Validate(state);}return code;}
foreach(var d in configured)
{
 string single=CombatTestItemPolicy.ConfiguredSingleAction(d.Key);
 var selectedState=Fresh();
 Check(Apply(selectedState,single) is null,"single grants "+d.Key);
 Check(selectedState.AdventurePlayers[id].Inventory.Items.Values.Single() is{} item&&CombatTestItemPolicy.Matches(item,d),"single exact source item "+d.Key);
 Validate(Clone(selectedState));checks++;
 string saved=JsonSerializer.Serialize(selectedState,BusinessStore.Json);
 Check(Apply(selectedState,single)=="combat_test_configured_item_already_owned","single duplicate rejected");
 Check(Apply(selectedState,ConfiguredCombatTestItemCatalog.Action)=="combat_test_configured_equipment_partial_issuance","single then batch rejected");
 Check(JsonSerializer.Serialize(selectedState,BusinessStore.Json)==saved,"cross grant rejection unchanged");
 foreach(var other in configured.Where(x=>x.Key!=d.Key))Check(Apply(selectedState,CombatTestItemPolicy.ConfiguredSingleAction(other.Key)) is null,"other selection remains available");
 Check(selectedState.AdventurePlayers[id].Inventory.Items.Count==configured.Count,"all individual grants conserved");
 string forgedJson=JsonSerializer.Serialize(selectedState,BusinessStore.Json).Replace(single,ConfiguredCombatTestItemCatalog.Action,StringComparison.Ordinal);
 var forged=JsonSerializer.Deserialize<OnlineState>(forgedJson,BusinessStore.Json)!;
 Reject(()=>Validate(forged),"single receipt cannot be relabelled batch");
 var batchState=Fresh();Check(Apply(batchState,ConfiguredCombatTestItemCatalog.Action) is null,"batch before single");
 Check(Apply(batchState,single)=="combat_test_configured_item_already_owned","batch then single rejected");
}
foreach(string invalid in new[]{"grant-configured-item:00/5/29","grant-configured-item:+0/5/29","grant-configured-item:0/05/29","grant-configured-item:0/5/029","grant-configured-item:0/5/29 ","grant-configured-item:0/5/-29","grant-configured-item:0/5/2147483648","grant-configured-item:0/5/29/1","grant-configured-item:0/5/999999"})
 Check(!CombatTestItemPolicy.IsGrantAction(invalid),"noncanonical or undeployed selection rejected "+invalid);
const string newKey="0/5/27";string newAction=CombatTestItemPolicy.ConfiguredSingleAction(newKey);
var femaleState=Fresh();var femalePlayer=femaleState.AdventurePlayers[id];
femalePlayer.AppearanceId=AdventureInitialPolicy.FemaleAppearanceId;femalePlayer.Gender="female";femalePlayer.PolicyId=AdventureInitialPolicy.FemaleId;femalePlayer.PolicyVersion=AdventureInitialPolicy.FemaleVersion;femalePlayer.PolicySha256=AdventureInitialPolicy.FemaleSha256;
string femaleBefore=JsonSerializer.Serialize(femaleState,BusinessStore.Json);
Check(Apply(femaleState,newAction)==ConfiguredEquipmentBodyPolicy.Unsupported,"female cannot receive NEW body1 alias");
Check(Apply(femaleState,ConfiguredCombatTestItemCatalog.Action)==ConfiguredEquipmentBodyPolicy.Unsupported,"female mixed batch fails atomically");
Check(JsonSerializer.Serialize(femaleState,BusinessStore.Json)==femaleBefore,"female refusals leave inventory untouched");
foreach(var d in configured.Where(d=>ConfiguredCombatTestItemCatalog.Registry.AppearanceAlias(d.Key) is null))Check(Apply(femaleState,CombatTestItemPolicy.ConfiguredSingleAction(d.Key)) is null,"female original item remains eligible");
var aliasState=Fresh();Check(Apply(aliasState,newAction) is null,"male receives active NEW selection");
var aliasPlayer=aliasState.AdventurePlayers[id];long aliasId=aliasPlayer.Inventory.Items.Values.Single().InstanceId;
Check(Apply(aliasState,"equip",aliasId,1,2) is null,"male equips active NEW selection");
Check(CombatTestItemPolicy.EquippedStats(aliasPlayer)==new CombatTestEquipmentStats(5,10,20,0,0,0,0),"alias keeps source10..20 not donor18..36");
var forgedBody=Clone(aliasState);var forgedPlayer=forgedBody.AdventurePlayers[id];
forgedPlayer.AppearanceId=femalePlayer.AppearanceId;forgedPlayer.Gender=femalePlayer.Gender;forgedPlayer.PolicyId=femalePlayer.PolicyId;forgedPlayer.PolicyVersion=femalePlayer.PolicyVersion;forgedPlayer.PolicySha256=femalePlayer.PolicySha256;
Reject(()=>Validate(forgedBody),"save revalidation rejects alias moved to unsupported profile");
Reject(()=>CombatTestItemPolicy.EquippedStats(forgedPlayer),"forged profile cannot consume alias stats");
Check(Apply(forgedBody,"equip",aliasId,1,2)=="combat_test_item_state_invalid","female forged alias cannot equip");
Check(!CombatTestItemPolicy.View(forgedBody,id,2000).Single().CanEquip,"female alias cannot be advertised equipable");
// Real deployed consumable, independent from equipment and legacy potion issuance.
var consumable=ConfiguredConsumableCatalog.Registry.Definitions.Single(d=>d.Key=="1/0/32");
string consumableAction=CombatTestItemPolicy.ConfiguredConsumableAction(consumable.Key);
Check(CombatTestItemPolicy.IsGrantAction(consumableAction),"deployed canonical consumable action");
foreach(string bad in new[]{"grant-configured-consumable:1/0/33","grant-configured-consumable:01/0/32","grant-configured-item:1/0/32","grant-configured-consumable:1/0/32 "})
 Check(!CombatTestItemPolicy.IsGrantAction(bad),"undeployed, noncanonical and cross-profile action refused");
var medicine=Fresh();Check(Apply(medicine,consumableAction) is null,"new source item grant");
var medicineItem=medicine.AdventurePlayers[id].Inventory.Items.Values.Single();long medicineId=medicineItem.InstanceId;
Check(medicineItem.Quantity==1&&CombatTestItemPolicy.Matches(medicineItem,consumable),"NEW quantity1 with exact source definition");
Check(medicine.CombatTestWorld!.Players[id].Items!.Grants.Single().CatalogSha256==ConfiguredConsumableCatalog.Registry.Identity,"independent selection identity");
Validate(Clone(medicine));checks++;
var wrongIdentity=Clone(medicine);wrongIdentity.CombatTestWorld!.Players[id].Items!.Grants.Single().CatalogSha256=ConfiguredCombatTestItemCatalog.Registry.Identity;
Reject(()=>Validate(wrongIdentity),"equipment selection identity cannot authorize medicine");
var wrongQuantity=Clone(medicine);wrongQuantity.AdventurePlayers[id].Inventory.Items[medicineId].Quantity=2;
Reject(()=>Validate(wrongQuantity),"grant1 cannot become stack2");
medicine.AdventurePlayers[id].Hp=1;medicine.CombatTestWorld!.Players[id].Resources.Mana=0;
Check(CombatTestItemPolicy.View(medicine,id,2000).Single().CanUse,"generic consumable view permits real recovery");
Check(Apply(medicine,"use-potion",medicineId,1) is null,"real source percentage recovery");
Check(medicine.AdventurePlayers[id].Hp==100&&medicine.CombatTestWorld!.Players[id].Resources.Mana==100,"HP and MP source100 percent");
Check(!medicine.AdventurePlayers[id].Inventory.Items.ContainsKey(medicineId)&&medicine.AdventurePlayers[id].Inventory.FreeCells==64,"stack1 reaches0 and frees cell");
var medicineLedger=medicine.CombatTestWorld!.Players[id].Items!;
Check(medicineLedger.Issued[medicineId].TotalGranted==1&&medicineLedger.Issued[medicineId].TotalConsumed==1,"zero stock retained in conserved ledger");
Check(medicineLedger.CooldownUntilUnixMs[consumable.SourceEffectId]==medicineLedger.Uses.Single().AcceptedUnixMs+1000,"NEW1000ms not source5400 converted");
Check(Apply(medicine,consumableAction)=="combat_test_configured_consumable_already_owned","once-only remains after consumption");
Check(Apply(medicine,"use-potion",medicineId,1)=="combat_test_item_not_in_bag","deleted stack cannot be reused");
Check(Apply(medicine,"grant-potions") is null,"legacy refill remains separate");
Check(!medicine.AdventurePlayers[id].Inventory.Items.Values.Any(i=>CombatTestItemPolicy.Matches(i,consumable)),"old990 refill never recreates configured medicine");
Validate(Clone(medicine));checks++;
// Additional same-profile row uses identical generic issuance/Use/recomputation.
var lotusDefinition=ConfiguredConsumableCatalog.Registry.Definitions.Single(d=>d.Key=="1/0/422");
string lotusAction=CombatTestItemPolicy.ConfiguredConsumableAction(lotusDefinition.Key);
var lotus=Fresh();Check(Apply(lotus,lotusAction) is null,"second configured medicine generic grant");
long lotusId=lotus.AdventurePlayers[id].Inventory.Items.Values.Single().InstanceId;
lotus.AdventurePlayers[id].Hp=1;lotus.CombatTestWorld!.Players[id].Resources.Mana=40;
Check(Apply(lotus,"use-potion",lotusId,1) is null,"second configured medicine generic Use");
Check(lotus.AdventurePlayers[id].Hp==67&&lotus.CombatTestWorld!.Players[id].Resources.Mana==40,"exact66 percentage points HP, no MP effect");
Check(!lotus.AdventurePlayers[id].Inventory.Items.ContainsKey(lotusId),"second unit consumed1 to0");
Check(Apply(lotus,lotusAction)=="combat_test_configured_consumable_already_owned","second item also once-only after use");
Check(Apply(lotus,consumableAction) is null,"first selection remains independent of second action");
Check(lotus.CombatTestWorld!.Players[id].Items!.Grants.Count==2&&lotus.CombatTestWorld.Players[id].Items!.Grants.All(g=>g.CatalogSha256==ConfiguredConsumableCatalog.Registry.Identity),"distinct actions share correct consumable catalog identity, not equipment identity");
Validate(Clone(lotus));checks++;
// Twenty-eight configured items can exceed64 total grant cells. Fill a valid bag through real grants.
int maximumGrantCells=CombatTestItemPins.Items.Count(d=>!d.IsPotion)+CombatTestItemPins.Items.Where(d=>d.IsPotion).Sum(d=>(CombatTestItemPolicy.PotionStock+d.MaximumStack-1)/d.MaximumStack)+CombatTestAppearanceWeaponCatalog.Pins.Count+configured.Count+ConfiguredConsumableCatalog.Registry.Definitions.Count;
Check(maximumGrantCells>64,"combined deployed grants exceed unchanged64-cell bag");
var full=Fresh();
foreach(string grant in new[]{"grant-equipment","grant-potions","grant-appearance-weapons"})Check(Apply(full,grant) is null,"legal capacity fixture "+grant);
string beforeBatchFull=JsonSerializer.Serialize(full,BusinessStore.Json);
Check(Apply(full,ConfiguredCombatTestItemCatalog.Action)=="combat_test_item_bag_full","whole twenty-eight batch refused when only13 cells remain");
Check(JsonSerializer.Serialize(full,BusinessStore.Json)==beforeBatchFull,"whole batch capacity refusal never partially inserts");
foreach(var d in configured)
{
 string single=CombatTestItemPolicy.ConfiguredSingleAction(d.Key);
 string beforeFull=JsonSerializer.Serialize(full,BusinessStore.Json);
 bool space=full.AdventurePlayers[id].Inventory.FreeCells>0;
 var code=Apply(full,single);
 Check(space?code is null:code=="combat_test_item_bag_full","single obeys actual capacity "+d.Key);
 if(!space)Check(JsonSerializer.Serialize(full,BusinessStore.Json)==beforeFull,"full bag grant refusal atomic");
}
Check(full.AdventurePlayers[id].Inventory.FreeCells==0&&full.AdventurePlayers[id].Inventory.BagSlots.Count==64,"valid sixty-four occupied cells without forged items");
Validate(Clone(full));checks++;
string validFullBefore=JsonSerializer.Serialize(full,BusinessStore.Json);
Check(Apply(full,consumableAction)=="combat_test_item_bag_full","valid full bag refuses new consumable");
Check(JsonSerializer.Serialize(full,BusinessStore.Json)==validFullBefore,"full bag consumable refusal atomic");
var malformedFull=Clone(medicine);malformedFull.AdventurePlayers[id].Inventory.BagSlots=Enumerable.Repeat(malformedFull.AdventurePlayers[id].Inventory.Items.Keys.First(),64).ToList();
string malformedBefore=JsonSerializer.Serialize(malformedFull,BusinessStore.Json);
Check(Apply(malformedFull,consumableAction)=="combat_test_item_state_invalid","fabricated full bag fails ledger authority, not a valid capacity fixture");
Check(JsonSerializer.Serialize(malformedFull,BusinessStore.Json)==malformedBefore,"malformed bag rejection is atomic");
// Existing refill target and repeat semantics must survive typed GrantPlan.
var potions=Fresh();Check(Apply(potions,"grant-potions") is null,"legacy refill grant");
var legacyPotions=CombatTestItemPins.Items.Where(d=>d.IsPotion).ToArray();
foreach(var d in legacyPotions)Check(potions.AdventurePlayers[id].Inventory.Items.Values.Where(i=>CombatTestItemPolicy.Matches(i,d)).Sum(i=>i.Quantity)==CombatTestItemPolicy.PotionStock,"old990 target "+d.Key);
Check(potions.CombatTestWorld!.Players[id].Items!.Grants.Single().CatalogSha256 is null,"legacy receipt identity remains null");
var hpDefinition=legacyPotions.Single(d=>d.HpPercent>0&&d.ManaPercent==0);
var hpStack=potions.AdventurePlayers[id].Inventory.Items.Values.First(i=>CombatTestItemPolicy.Matches(i,hpDefinition));
potions.AdventurePlayers[id].Hp=40;
Check(Apply(potions,"use-potion",hpStack.InstanceId,1) is null,"existing actual Use after grant plan");
Check(potions.AdventurePlayers[id].Hp==100,"existing percentage restore");
Check(Apply(potions,"grant-potions") is null,"legacy refill after consumption still allowed");
Check(Apply(potions,"grant-potions")=="combat_test_potions_already_stocked","legacy full stock refusal unchanged");
Validate(Clone(potions));checks++;
var s=Fresh();Validate(s);checks++;Check(CombatTestItemPolicy.Handles(ConfiguredCombatTestItemCatalog.Action),"generic configured grant recognized");
Check(Apply(s,ConfiguredCombatTestItemCatalog.Action) is null,"actual Policy grant");var p=s.AdventurePlayers[id];var t=s.CombatTestWorld!.Players[id];Check(p.Inventory.Items.Count==configured.Count&&configured.All(d=>p.Inventory.Items.Values.Count(i=>CombatTestItemPolicy.Matches(i,d))==1),"all configured definitions granted exactly once");var granted=p.Inventory.Items.Values.Single(i=>i.Genre==0&&i.Detail==5&&i.Particular==29);long instance=granted.InstanceId;
Check(granted is{Genre:0,Detail:5,Particular:29,Name:"水火棍",Quantity:1,Weight:50,RequiredLevel:1,EquipmentSlot:2},"GS-derived actual inventory metadata");
Check(t.Items!.Grants.Single().CatalogSha256==ConfiguredCombatTestItemCatalog.Registry.Identity,"grant writes same immutable snapshot identity");Check(p.Inventory.CurrentWeight==configuredWeight&&p.Inventory.FreeCells==64-configured.Count,"grant inventory conservation");
Check(CombatTestItemPolicy.View(s,id,2000).Single(i=>i.InstanceId==instance) is{CanEquip:true,CanUse:false,CanUnequip:false,WeaponType:5},"bag view exact finite capabilities");
Check(Apply(s,"equip",instance,1,2) is null,"actual equip");Check(p.Inventory.Equipment[2]==instance&&p.Inventory.FreeCells==65-configured.Count&&p.Inventory.CurrentWeight==configuredWeight,"equip moves same unique instance");
Check(CombatTestItemPolicy.EquippedStats(p)==new CombatTestEquipmentStats(5,18,36,0,0,0,0),"GS derived damage reaches real stats");Check(CombatTestItemPolicy.View(s,id,2000).Single(i=>i.InstanceId==instance) is{CanEquip:false,CanUse:false,CanUnequip:true,EquipmentSlot:2},"equipped view");
var roundtrip=Clone(s);Validate(roundtrip);checks++;Check(CombatTestItemPolicy.EquippedStats(roundtrip.AdventurePlayers[id])==CombatTestItemPolicy.EquippedStats(p),"serialize/revalidate preserves combat stats");
Check(Apply(s,"unequip",instance,1,2) is null,"actual unequip");Check(p.Inventory.Items.Count==configured.Count&&p.Inventory.FreeCells==64-configured.Count&&p.Inventory.Equipment.Count==0&&p.Inventory.CurrentWeight==configuredWeight,"unequip conservation");Check(CombatTestItemPolicy.EquippedStats(p)==new CombatTestEquipmentStats(-1,0,0,0,0,0,0),"unequip clears stats");
// Pure Policy boundary probe only; this does not claim Service progression above60.
s.Gameplay.Actors[id].Level=100;
foreach(var definition in configured)
{
 long selected=p.Inventory.Items.Values.Single(i=>CombatTestItemPolicy.Matches(i,definition)).InstanceId;
 Check(Apply(s,"equip",selected,1,definition.EquipmentSlot) is null,"equip configured "+definition.Key);
 var expected=new CombatTestEquipmentStats(definition.Detail,definition.PhysicalMin,definition.PhysicalMax,definition.MagicMin,definition.MagicMax,0,0);
 Check(CombatTestItemPolicy.EquippedStats(p)==expected,"source stats "+definition.Key);
 var saved=Clone(s);Validate(saved);Check(CombatTestItemPolicy.EquippedStats(saved.AdventurePlayers[id])==expected,"saved source stats "+definition.Key);
 Check(Apply(s,"unequip",selected,1,definition.EquipmentSlot) is null,"unequip configured "+definition.Key);
}
string before=JsonSerializer.Serialize(s,BusinessStore.Json);Check(Apply(s,ConfiguredCombatTestItemCatalog.Action)=="combat_test_configured_equipment_already_owned","repeat generic group denied");Check(JsonSerializer.Serialize(s,BusinessStore.Json)==before,"denied repeat leaves state unchanged");
Check(Apply(s,"equip",instance,1,1)=="combat_test_item_equipment_slot","wrong slot denied");Check(Apply(s,"equip",instance,2,2)=="combat_test_item_not_in_bag","stale generation denied");Check(Apply(s,"use-potion",instance,1)=="combat_test_item_not_potion","no invented usable capability");
var broken=Clone(s);broken.CombatTestWorld!.Players[id].Items!.Grants.Single().CatalogSha256=new string('0',64);Reject(()=>Validate(broken),"changed deployment snapshot receipt rejected");
broken=Clone(s);broken.AdventurePlayers[id].Inventory.Items[instance].Quantity=2;Reject(()=>Validate(broken),"inventory multiplication rejected");
broken=Clone(s);broken.AdventurePlayers[id].Inventory.Items[instance].Weight=1;Reject(()=>Validate(broken),"selfreported stats/weight rejected");
broken=Clone(s);broken.CombatTestWorld!.Players[id].Receipts.Clear();Reject(()=>Validate(broken),"unreceipted issuance rejected");
broken=Clone(s);broken.AdventurePlayers[id].Inventory.BagSlots[1]=instance;Reject(()=>Validate(broken),"duplicate instance location rejected");
// Existing independent group and configured group coexist; shared slot swaps conserve both items.
Check(Apply(s,"grant-appearance-weapons") is null,"existing group still independent");long blade=p.Inventory.Items.Values.Single(i=>i.Detail==3&&i.Particular==53).InstanceId;
Check(Apply(s,"equip",blade,1,2) is null&&Apply(s,"equip",instance,1,2) is null,"cross-group weapon swap");Check(p.Inventory.BagSlots.Contains(blade)&&p.Inventory.Equipment[2]==instance&&p.Inventory.Items.Count==configured.Count+CombatTestAppearanceWeaponCatalog.Pins.Count,"swap conserves all configured and appearance instances");Validate(Clone(s));checks++;
// NEW default selection is configuration, while admitted item identities remain source-bound.
string[] goldenDefault=["0/2/14219","0/100/13","0/101/2219","0/103/2219","0/102/10"];
Check(CombatTestItemPins.DefaultLoadout.Select(d=>d.Key).SequenceEqual(goldenDefault),"unchanged ordered five-item default golden");
var loadoutNode=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(args[0],"catalog.json")))!["newDefaultLoadout"]!;
void BadDefault(Action<System.Text.Json.Nodes.JsonNode> change)
{
 var node=loadoutNode.DeepClone();change(node);using var doc=JsonDocument.Parse(node.ToJsonString());
 Reject(()=>CombatTestItemCatalog.ParseDefaultLoadout(doc.RootElement,CombatTestItemPins.Items),"malformed loadout rejected");
}
BadDefault(n=>n["entries"]![0]!["particular"]=int.MaxValue);
BadDefault(n=>n["entries"]![0]!["equipmentSlot"]=1);
BadDefault(n=>n["entries"]![1]=n["entries"]![0]!.DeepClone());
BadDefault(n=>n["entries"]![0]!["genre"]=1);
BadDefault(n=>n["entries"]!.AsArray().RemoveAt(0));
BadDefault(n=>n["authority"]="original-GS-rule");
BadDefault(n=>n["entries"]![0]!["extra"]=true);
BadDefault(n=>n["entries"]![0]!["detail"]="2");
var defaults=Fresh();Check(Apply(defaults,"grant-equipment") is null,"default grant level1");
Check(defaults.AdventurePlayers[id].Inventory.Equipment.Count==0&&!defaults.CombatTestWorld!.Players[id].Items!.DefaultLoadoutApplied,"no early level1 default equip");
defaults.Gameplay.Actors[id].Level=60;CombatTestItemPolicy.CompleteDefaultLoadoutIfReady(defaults,id);
Check(defaults.AdventurePlayers[id].Inventory.Equipment.Count==5&&CombatTestItemPins.DefaultLoadout.All(d=>CombatTestItemPolicy.Matches(defaults.AdventurePlayers[id].Inventory.Items[defaults.AdventurePlayers[id].Inventory.Equipment[d.EquipmentSlot]],d)),"five default slots exact");
Validate(Clone(defaults));checks++;string defaultsBefore=JsonSerializer.Serialize(defaults,BusinessStore.Json);
CombatTestItemPolicy.CompleteDefaultLoadoutIfReady(defaults,id);Check(JsonSerializer.Serialize(defaults,BusinessStore.Json)==defaultsBefore,"default second call no mutation");
Console.WriteLine($"PASS actual production Policy API {checks} checks: grant/equip/stats/view/unequip/serialize/revalidate, exact snapshot identity, conservation and refusal. Does not exercise GUI or whole BusinessStore world invariants.");
