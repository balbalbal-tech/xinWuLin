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
// Empty consumable deployment is a real authority refusal, not a mocked item.
Check(ConfiguredConsumableCatalog.Registry.Definitions.Count==0,"consumable stage remains inactive");
Check(!CombatTestItemPolicy.IsGrantAction("grant-configured-consumable:1/0/32"),"undeployed candidate action refused");
var unopened=Fresh();Check(Apply(unopened,"grant-configured-consumable:1/0/32")=="combat_test_item_action_unknown","undeployed grant cannot mutate");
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
Console.WriteLine($"PASS actual production Policy API {checks} checks: grant/equip/stats/view/unequip/serialize/revalidate, exact snapshot identity, conservation and refusal. Does not exercise GUI or whole BusinessStore world invariants.");
