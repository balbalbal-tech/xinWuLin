using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("own new save directory, actual production resource tree, item source root");
// Never open an existing test save. Retain artifacts; do not delete caller data.
string runDirectory=Path.Combine(Path.GetFullPath(args[0]),"configured-items-"+Guid.NewGuid().ToString("N"));
if(Directory.Exists(runDirectory)||File.Exists(runDirectory))throw new IOException("test directory already exists");
Directory.CreateDirectory(runDirectory);QaEnvironment.Initialize(Path.GetFullPath(args[1]),Path.GetFullPath(args[2]));
int checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
const string action=ConfiguredCombatTestItemCatalog.Action;
var configured=ConfiguredCombatTestItemCatalog.Registry.Definitions;
Check(CombatTestService.KnownAction(action),"generic service command admitted");Check(CombatTestService.RequiresNpc(action),"generic grant requires nearby NPC/menu");Check(!CombatTestService.KnownAction("grant-configured-anything"),"not arbitrary action prefix");
using(var f=new Fixture(Path.Combine(runDirectory,"new-configured-service-save"),true))
{
 string Snapshot()=>JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);
 void Denied(CombatTestActionRequest request,string expected,string label){var before=Snapshot();var result=f.Service.Command(f.Caller,request);Check(!result.Accepted&&result.Code==expected,label+" rejection code: "+result.Code);Check(Snapshot()==before,label+" no mutation");}
 Check(f.Service.View(f.Caller)!.Menu.Single(m=>m.Action==action).Enabled==false,"configured menu disabled without NPC lease");
 Denied(f.Request(action,1),"combat_test_menu_stale","no NPC menu lease");
 f.Contact=false;Denied(f.Request(action,2),"combat_test_npc_out_of_range","out of range");f.Contact=true;
 var authRequest=f.Request(action,3);f.Authenticated=false;Denied(authRequest,"revoked","authentication");f.Authenticated=true;
 var roleRequest=f.Request(action,20);f.RoleAllowed=false;Denied(roleRequest,"test_role_denied","mutation role gate");f.RoleAllowed=true;
 Check(f.Service.Open(f.Caller).Accepted,"open authenticated nearby menu");
 Check(f.Service.View(f.Caller)!.Menu.Single(m=>m.Action==action).Enabled,"configured grant reachable in leased menu");
 var q=f.Request(action,4);
 var foreign=f.Service.Command(f.Caller with{Account="not-owner"},q);Check(!foreign.Accepted&&foreign.Code=="combat_test_owner_required","owner gate");
 Denied(q with{OperationId=5.ToString("x32"),TargetMap=1},"combat_test_extraneous_fields","target map extra field");
 Denied(q with{OperationId=6.ToString("x32"),SkillId=1},"combat_test_extraneous_fields","skill extra field");
 Denied(q with{OperationId=7.ToString("x32"),TargetId=1},"combat_test_extraneous_fields","target identity extra field");
 Denied(q with{OperationId=21.ToString("x32"),TargetGeneration=1},"combat_test_extraneous_fields","target generation extra field");
 Denied(q with{OperationId=22.ToString("x32"),ExpectedTargetRevision=1},"combat_test_extraneous_fields","target revision extra field");
 Denied(q with{OperationId=23.ToString("x32"),SkillLevel=1},"combat_test_extraneous_fields","skill level extra field");
 Denied(q with{OperationId=24.ToString("x32"),CombatEpoch="x"},"combat_test_extraneous_fields","combat epoch extra field");
 Denied(q with{OperationId=8.ToString("x32"),ItemInstanceId=1},"combat_test_item_target_invalid","client selected item forbidden");
 Denied(q with{OperationId=9.ToString("x32"),ItemGeneration=1},"combat_test_item_target_invalid","client item generation forbidden");
 Denied(q with{OperationId=10.ToString("x32"),EquipmentSlot=2},"combat_test_item_target_invalid","client grant slot forbidden");
 var result=f.Service.Command(f.Caller,q);Check(result.Accepted&&result.Saved&&!result.WasReplay,"actual Service grant durable commit");
 var inventory=f.Store.State.AdventurePlayers[1].Inventory;Check(inventory.Items.Count==configured.Count&&configured.All(d=>inventory.Items.Values.Count(i=>CombatTestItemPolicy.Matches(i,d))==1),"every configured source definition committed exactly once");
 Check(inventory.CurrentWeight==2745&&inventory.MaximumWeight==100000&&inventory.BagSlots.Count==64&&inventory.FreeCells==36,"twenty-eight grant retains existing100000 weight and64-cell capacity");
 BusinessStore.Validate(f.Store.State);checks++;string granted=Snapshot();
 var replay=f.Service.Command(f.Caller,q);Check(replay.Accepted&&replay.WasReplay,"identical request observational replay");Check(Snapshot()==granted,"replay cannot regrant/change revisions");
 Denied(q with{TargetMap=1},"combat_test_operation_conflict","same operation changed intent");
 f.Authenticated=false;Denied(q,"revoked","auth still precedes replay");f.Authenticated=true;
 Check(f.Service.Open(f.Caller).Accepted,"new menu after commit");Check(f.Service.View(f.Caller)!.Menu.Single(m=>m.Action==action) is{Enabled:false,Code:"combat_test_configured_equipment_already_owned"},"configured menu completed after grant");Denied(f.Request(action,11),"combat_test_configured_equipment_already_owned","second configured group denied");
}
using(var reopened=QaEnvironment.OpenStore(Path.Combine(runDirectory,"new-configured-service-save"),true))
{
 BusinessStore.Validate(reopened.State);checks++;
 var inventory=reopened.State.AdventurePlayers[1].Inventory;Check(inventory.Items.Count==configured.Count&&configured.All(d=>inventory.Items.Values.Count(i=>CombatTestItemPolicy.Matches(i,d))==1),"durable store reopened exact configured definition set");
 Check(reopened.State.CombatTestWorld!.Players[1].Items!.Grants.Single().CatalogSha256==ConfiguredCombatTestItemCatalog.Registry.Identity,"store same embedded snapshot identity");
}
using(var f=new Fixture(Path.Combine(runDirectory,"new-selected-service-save"),true))
{
 int nonce=500;
 foreach(var d in configured)
 {
  string selected=CombatTestItemPolicy.ConfiguredSingleAction(d.Key);
  Check(CombatTestService.KnownAction(selected)&&CombatTestService.RequiresNpc(selected),"selected action has NPC authority");
  Check(f.Service.Open(f.Caller).Accepted,"single open menu");
  Check(f.Service.View(f.Caller)!.Menu.Single(m=>m.Action==selected).Enabled,"single offered");
  var q=f.Request(selected,++nonce);
  var extra=f.Service.Command(f.Caller,q with{OperationId=(++nonce).ToString("x32"),TargetMap=1});
  Check(!extra.Accepted&&extra.Code=="combat_test_extraneous_fields","single rejects extraneous fields");
  var result=f.Service.Command(f.Caller,q);Check(result.Accepted&&result.Saved,"single durable commit");
  string after=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);
  var replay=f.Service.Command(f.Caller,q);Check(replay.Accepted&&replay.WasReplay&&JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)==after,"single observational replay");
  Check(f.Service.Open(f.Caller).Accepted,"single reopen menu");
  var duplicate=f.Service.Command(f.Caller,f.Request(selected,++nonce));
  Check(!duplicate.Accepted&&duplicate.Code=="combat_test_configured_item_already_owned","single duplicate command denied");
  var batch=f.Service.Command(f.Caller,f.Request(action,++nonce));
  Check(!batch.Accepted&&batch.Code=="combat_test_configured_equipment_partial_issuance","single cannot bypass through batch");
  BusinessStore.Validate(f.Store.State);checks++;
 }
}
using(var reopened=QaEnvironment.OpenStore(Path.Combine(runDirectory,"new-selected-service-save"),true))
{
 BusinessStore.Validate(reopened.State);checks++;
 var inventory=reopened.State.AdventurePlayers[1].Inventory;
 Check(inventory.Items.Count==configured.Count&&configured.All(d=>inventory.Items.Values.Count(i=>CombatTestItemPolicy.Matches(i,d))==1),"individual receipts durable exact set");
 Check(reopened.State.CombatTestWorld!.Players[1].Items!.Grants.Count==configured.Count,"one receipt per selected item");
}
// Independent source consumable through real Service transactions and BusinessStore persistence.
string consumableAction=CombatTestItemPolicy.ConfiguredConsumableAction("1/0/32");
long consumedInstance=0;
using(var f=new Fixture(Path.Combine(runDirectory,"configured-consumable-save"),true))
{
 int nonce=800;
 string Snapshot()=>JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);
 void Denied(CombatTestActionRequest q,string expected,string label)
 {
  string before=Snapshot();var result=f.Service.Command(f.Caller,q);
  Check(!result.Accepted&&result.Code==expected,label+": "+result.Code);Check(Snapshot()==before,label+" unchanged");
 }
 Check(CombatTestService.KnownAction(consumableAction)&&CombatTestService.RequiresNpc(consumableAction),"new source action uses existing NPC authority");
 Check(!f.Service.View(f.Caller)!.Menu.Single(m=>m.Action==consumableAction).Enabled,"new item not claimable without lease");
 Denied(f.Request(consumableAction,++nonce),"combat_test_menu_stale","new item lease gate");
 var unauthenticatedGrant=f.Request(consumableAction,++nonce);f.Authenticated=false;Denied(unauthenticatedGrant,"revoked","new item auth gate");f.Authenticated=true;
 f.RoleAllowed=false;Denied(f.Request(consumableAction,++nonce),"test_role_denied","new item role gate");f.RoleAllowed=true;
 Check(f.Service.Open(f.Caller).Accepted,"new item menu open");
 Check(f.Service.View(f.Caller)!.Menu.Single(m=>m.Action==consumableAction).Enabled,"new item reachable in actual menu");
 Denied(f.Request("grant-configured-consumable:1/0/33",++nonce),"combat_test_request_invalid","undeployed tuple");
 Denied(f.Request("grant-configured-item:1/0/32",++nonce),"combat_test_request_invalid","equipment namespace cannot grant medicine");
 Denied(f.Request(consumableAction,++nonce) with{SkillId=1},"combat_test_extraneous_fields","new item extra field");
 Denied(f.Request(consumableAction,++nonce) with{ItemInstanceId=1},"combat_test_item_target_invalid","client cannot select grant instance");
 var grant=f.Request(consumableAction,++nonce);var accepted=f.Service.Command(f.Caller,grant);
 Check(accepted.Accepted&&accepted.Saved&&!accepted.WasReplay,"new item actual durable grant");
 var item=f.Store.State.AdventurePlayers[1].Inventory.Items.Values.Single();consumedInstance=item.InstanceId;
 Check(item is{Genre:1,Detail:0,Particular:32,Name:"九转回魂丹",Quantity:1},"source item and NEW issuance quantity");
 Check(f.Store.State.CombatTestWorld!.Players[1].Items!.Grants.Single().CatalogSha256==ConfiguredConsumableCatalog.Registry.Identity,"new item receipt exact selection identity");
 string granted=Snapshot();var replay=f.Service.Command(f.Caller,grant);
 Check(replay.Accepted&&replay.WasReplay&&Snapshot()==granted,"grant replay cannot mint another unit");
 Check(f.Service.Open(f.Caller).Accepted,"new item menu refresh");
 Denied(f.Request(consumableAction,++nonce),"combat_test_configured_consumable_already_owned","duplicate grant");
 // Produce real resource history: level, learn, equip, travel and cast through Service.
 CombatTestResult Command(string name,Func<CombatTestActionRequest,CombatTestActionRequest>? amend=null)
 {
  if(CombatTestService.RequiresNpc(name))Check(f.Service.Open(f.Caller).Accepted,"medicine setup menu "+name);
  var request=f.Request(name,++nonce);if(amend is not null)request=amend(request);
  var result=f.Service.Command(f.Caller,request);Check(result.Accepted&&result.Saved,"medicine actual "+name+": "+result.Code);return result;
 }
 Command("level-60");Command("learn-all-skills");Command(CombatTestItemPolicy.ConfiguredSingleAction("0/5/29"));
 long weapon=f.Store.State.AdventurePlayers[1].Inventory.Items.Values.Single(i=>i.Genre==0&&i.Detail==5&&i.Particular==29).InstanceId;
 Command("equip",q=>q with{ItemInstanceId=weapon,ItemGeneration=1,EquipmentSlot=2});
 Command("travel-out",q=>q with{TargetMap=105});
 var live=f.Store.State;var actor=live.Gameplay.Actors[1];var target=live.CombatTestWorld!.Players[1].Combat!.Monsters.Values.OrderBy(m=>m.EntityId).First();
 // Legal-cell fixture positioning only; resources are never altered outside real commands.
 live.AdventurePlayers[1].Position=target.Position;actor.X=target.Position.ScriptX;actor.Y=target.Position.ScriptY;
 BusinessStore.Validate(live);f.Store.ValidateCombatTestExtra!(live);
 Command("cast-skill",q=>q with{SkillId=116,SkillLevel=1,CombatEpoch=live.CombatTestWorld!.Players[1].Combat!.Epoch,TargetId=target.EntityId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision});
 Check(f.Store.State.CombatTestWorld!.Players[1].Resources.Mana<f.Store.State.CombatTestWorld.Players[1].Resources.MaxMana,"actual cast establishes recoverable mana history");
 Check(f.Service.View(f.Caller)!.Items.Single(i=>i.InstanceId==consumedInstance).CanUse,"real generic CanUse reflects recoverable resources");
 int manaBeforeUse=f.Store.State.CombatTestWorld!.Players[1].Resources.Mana;
 var use=f.Request("use-potion",++nonce) with{ItemInstanceId=consumedInstance,ItemGeneration=1};
 var used=f.Service.Command(f.Caller,use);Check(used.Accepted&&used.Saved,"new item real Use durable commit");
 var player=f.Store.State.AdventurePlayers[1];var test=f.Store.State.CombatTestWorld!.Players[1];
 Check(player.Hp==player.MaxHp&&test.Resources.Mana==test.Resources.MaxMana&&test.Resources.Mana>manaBeforeUse,"actual spent mana restored; HP is capped, not proof of real injury recovery");
 Check(!player.Inventory.Items.ContainsKey(consumedInstance)&&player.Inventory.FreeCells==64,"stack1 consumed and bag cell released");
 Check(test.Items!.Issued[consumedInstance].TotalGranted==1&&test.Items.Issued[consumedInstance].TotalConsumed==1,"persistent conservation1 minus1");
 Check(test.Items.CooldownUntilUnixMs[190]==test.Items.Uses.Single().AcceptedUnixMs+CombatTestItemPolicy.PotionCooldownMs,"NEW cooldown rule not source5400 milliseconds");
 string consumed=Snapshot();var useReplay=f.Service.Command(f.Caller,use);
 Check(useReplay.Accepted&&useReplay.WasReplay&&Snapshot()==consumed,"use replay cannot recover or consume twice");
 Denied(f.Request("use-potion",++nonce) with{ItemInstanceId=consumedInstance,ItemGeneration=1},"combat_test_item_not_in_bag","removed instance not reusable");
 Command("travel-return",q=>q with{TargetMap=100});
 Check(f.Service.Open(f.Caller).Accepted,"new item completed menu refresh");
 Check(f.Service.View(f.Caller)!.Menu.Single(m=>m.Action==consumableAction) is{Enabled:false,Code:"combat_test_configured_consumable_already_owned"},"once-only menu remains completed at zero stock");
 Denied(f.Request(consumableAction,++nonce),"combat_test_configured_consumable_already_owned","once-only remains after use");
 var refill=f.Service.Command(f.Caller,f.Request("grant-potions",++nonce));Check(refill.Accepted&&refill.Saved,"legacy refill remains real separate group");
 Check(!f.Store.State.AdventurePlayers[1].Inventory.Items.Values.Any(i=>i.Genre==1&&i.Detail==0&&i.Particular==32),"old refill cannot replenish configured unit");
 foreach(var d in CombatTestItemPins.Items.Where(d=>d.IsPotion))
  Check(f.Store.State.AdventurePlayers[1].Inventory.Items.Values.Where(i=>CombatTestItemPolicy.Matches(i,d)).Sum(i=>i.Quantity)==990,"old stock target remains990 "+d.Key);
 BusinessStore.Validate(f.Store.State);checks++;
}
using(var reopened=QaEnvironment.OpenStore(Path.Combine(runDirectory,"configured-consumable-save"),true))
{
 BusinessStore.Validate(reopened.State);reopened.ValidateCombatTestExtra!(reopened.State);checks++;
 var player=reopened.State.AdventurePlayers[1];var ledger=reopened.State.CombatTestWorld!.Players[1].Items!;
 Check(!player.Inventory.Items.ContainsKey(consumedInstance)&&ledger.Issued[consumedInstance].TotalGranted==1&&ledger.Issued[consumedInstance].TotalConsumed==1,"normal Store reopen preserves removed stack and issued history");
 Check(ledger.Grants.Single(g=>g.Action==consumableAction).CatalogSha256==ConfiguredConsumableCatalog.Registry.Identity,"normal Store reopen validates new selection receipt");
 Check(ledger.Grants.Single(g=>g.Action=="grant-potions").CatalogSha256 is null,"legacy receipt not rebound to new profile");
 var forged=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(reopened.State,BusinessStore.Json),BusinessStore.Json)!;
 forged.CombatTestWorld!.Players[1].Items!.Grants.Single(g=>g.Action==consumableAction).CatalogSha256=new string('0',64);
 bool rejected=false;try{BusinessStore.Validate(forged);}catch(InvalidDataException){rejected=true;}
 Check(rejected,"Store validator rejects forged selection identity without writing it to disk");
}

// Same source effect199 means one shared NEW cooldown, in both consumption orders.
string lotusAction=CombatTestItemPolicy.ConfiguredConsumableAction("1/0/422");
long lotusInstance=0,legacyHpInstance=0;
var sharedRules=CombatTestCombatRules.Load(null) with{HitPercent=0,CooldownMs=100};
sharedRules.Validate(); // Existing configurable test rules; production defaults are untouched.
using(var f=new Fixture(Path.Combine(runDirectory,"shared-consumable-cooldown-save"),true,sharedRules))
{
 int nonce=1000;
 CombatTestResult Command(string name,Func<CombatTestActionRequest,CombatTestActionRequest>? amend=null)
 {
  if(CombatTestService.RequiresNpc(name))Check(f.Service.Open(f.Caller).Accepted,"shared cooldown menu "+name);
  var q=f.Request(name,++nonce);if(amend is not null)q=amend(q);
  var result=f.Service.Command(f.Caller,q);Check(result.Accepted&&result.Saved,"shared cooldown actual "+name+": "+result.Code);return result;
 }
 void Cast()
 {
  var state=f.Store.State;var p=state.AdventurePlayers[1];var a=state.Gameplay.Actors[1];var t=state.CombatTestWorld!.Players[1];
  var target=t.Combat!.Monsters.Values.OrderBy(m=>m.EntityId).First();
  p.Position=target.Position;a.X=target.Position.ScriptX;a.Y=target.Position.ScriptY;
  BusinessStore.Validate(state);f.Store.ValidateCombatTestExtra!(state);
  Command("cast-skill",q=>q with{SkillId=116,SkillLevel=1,CombatEpoch=t.Combat.Epoch,TargetId=target.EntityId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision});
  Check(f.Store.State.AdventurePlayers[1].Hp is >0&&f.Store.State.AdventurePlayers[1].Hp<f.Store.State.AdventurePlayers[1].MaxHp,"real missed cast retaliation establishes nonzero injury");
 }
 void Use(long instance)=>Command("use-potion",q=>q with{ItemInstanceId=instance,ItemGeneration=1});
 void CooldownDenied(long instance,string label)
 {
  string before=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);
  var q=f.Request("use-potion",++nonce) with{ItemInstanceId=instance,ItemGeneration=1};var denied=f.Service.Command(f.Caller,q);
  Check(!denied.Accepted&&denied.Code=="combat_test_potion_cooldown",label+": "+denied.Code);
  Check(JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)==before,label+" has no mutation");
 }
 Command(lotusAction);Command("grant-potions");Command("level-60");Command("learn-all-skills");Command(CombatTestItemPolicy.ConfiguredSingleAction("0/5/29"));
 var inventory=f.Store.State.AdventurePlayers[1].Inventory;
 lotusInstance=inventory.Items.Values.Single(i=>i.Genre==1&&i.Detail==0&&i.Particular==422).InstanceId;
 legacyHpInstance=inventory.Items.Values.OrderBy(i=>i.InstanceId).First(i=>i.Genre==1&&i.Detail==0&&i.Particular==42).InstanceId;
 long weapon=inventory.Items.Values.Single(i=>i.Genre==0&&i.Detail==5&&i.Particular==29).InstanceId;
 Command("equip",q=>q with{ItemInstanceId=weapon,ItemGeneration=1,EquipmentSlot=2});Command("travel-out",q=>q with{TargetMap=105});
 Cast();Use(legacyHpInstance);
 f.Clock.Advance(100);Cast();CooldownDenied(lotusInstance,"legacy60 blocks configured66 in same effect group");
 f.Clock.Advance(899);CooldownDenied(lotusInstance,"shared group still blocked at999ms");
 f.Clock.Advance(1);int hpBefore=f.Store.State.AdventurePlayers[1].Hp;Use(lotusInstance);
 var player=f.Store.State.AdventurePlayers[1];
 Check(player.Hp==Math.Min(player.MaxHp,hpBefore+player.MaxHp*66/100)&&player.Hp>hpBefore,"source66 applied after exact shared1000ms boundary");
 Check(!player.Inventory.Items.ContainsKey(lotusInstance),"configured unit1 reaches0 in actual Store transaction");
 f.Clock.Advance(100);Cast();CooldownDenied(legacyHpInstance,"configured66 blocks legacy60 reverse direction");
 f.Clock.Advance(899);CooldownDenied(legacyHpInstance,"reverse group blocked at999ms");
 f.Clock.Advance(1);Use(legacyHpInstance);
 var ledger=f.Store.State.CombatTestWorld!.Players[1].Items!;
 Check(ledger.CooldownUntilUnixMs[199]==ledger.Uses.Last().AcceptedUnixMs+1000,"one source-effect199 cooldown stores last accepted use");
 Check(ledger.Uses.Count(u=>u.InstanceId==lotusInstance)==1&&ledger.Uses.Count(u=>u.InstanceId==legacyHpInstance)==2,"denied attempts create no use history");
 Command("travel-return",q=>q with{TargetMap=100});
 Check(f.Service.Open(f.Caller).Accepted,"return to selected grant menu");
 var repeat=f.Service.Command(f.Caller,f.Request(lotusAction,++nonce));
 Check(!repeat.Accepted&&repeat.Code=="combat_test_configured_consumable_already_owned","configured66 remains once-only after use");
 Command("grant-potions");
 Check(!f.Store.State.AdventurePlayers[1].Inventory.Items.ContainsKey(lotusInstance),"legacy refill cannot recreate consumed configured66");
 BusinessStore.Validate(f.Store.State);f.Store.ValidateCombatTestExtra!(f.Store.State);checks++;
}
using(var reopened=QaEnvironment.OpenStore(Path.Combine(runDirectory,"shared-consumable-cooldown-save"),true,sharedRules))
{
 BusinessStore.Validate(reopened.State);reopened.ValidateCombatTestExtra!(reopened.State);checks++;
 var ledger=reopened.State.CombatTestWorld!.Players[1].Items!;
 Check(ledger.Issued[lotusInstance].TotalGranted==1&&ledger.Issued[lotusInstance].TotalConsumed==1,"normal reopen retains configured66 zero-stock history");
 Check(ledger.Grants.Single(g=>g.Action==lotusAction).CatalogSha256==ConfiguredConsumableCatalog.Registry.Identity,"configured receipt binds revision3");
 Check(ledger.Grants.Where(g=>g.Action=="grant-potions").All(g=>g.CatalogSha256 is null),"old refill receipt identity remains independent");
 Check(ledger.CooldownUntilUnixMs[199]==ledger.Uses.Last().AcceptedUnixMs+1000,"shared cooldown survives Store save/replay/reopen");
}

// Real command/cast/replay regression: the generic grant must enter issuedBefore.
using(var f=new Fixture(Path.Combine(runDirectory,"new-configured-cast-save"),true))
{
 int nonce=100;
 CombatTestResult Command(string name,Func<CombatTestActionRequest,CombatTestActionRequest>? amend=null)
 {
  if(CombatTestService.RequiresNpc(name))Check(f.Service.Open(f.Caller).Accepted,"open NPC for "+name);
  var request=f.Request(name,++nonce);if(amend is not null)request=amend(request);
  var result=f.Service.Command(f.Caller,request);Check(result.Accepted&&result.Saved,"actual "+name+" commit: "+result.Code);return result;
 }
 Command(action);Command("level-60");Command("learn-all-skills");
 long weapon=f.Store.State.AdventurePlayers[1].Inventory.Items.Values.Single(i=>i.Genre==0&&i.Detail==5&&i.Particular==10003).InstanceId;
 Command("equip",q=>q with{ItemInstanceId=weapon,ItemGeneration=1,EquipmentSlot=2});
 Command("travel-out",q=>q with{TargetMap=105});
 var state=f.Store.State;var player=state.AdventurePlayers[1];var actor=state.Gameplay.Actors[1];var test=state.CombatTestWorld!.Players[1];
 var target=test.Combat!.Monsters.Values.OrderBy(m=>m.EntityId).First();
 // Test positioning only, on the actual source spawn's legal navigation cell.
 // Production movement/auth logic is unchanged and is not covered by this fixture.
 player.Position=target.Position;actor.X=target.Position.ScriptX;actor.Y=target.Position.ScriptY;
 BusinessStore.Validate(state);f.Store.ValidateCombatTestExtra!(state);checks++;
 var cast=f.Request("cast-skill",++nonce) with{SkillId=116,SkillLevel=1,CombatEpoch=test.Combat.Epoch,TargetId=target.EntityId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision};
 OnlineState Copy(OnlineState value)=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json),BusinessStore.Json)!;
 var combat=new CombatTestCombatService(QaEnvironment.Catalog,f.Rules);
 var unworn=Copy(state);var unequipCode=QaEnvironment.Items.Apply(unworn,1,"unequip",weapon,1,2,(++nonce).ToString("x32"),f.Clock.GetUtcNow().ToUnixTimeMilliseconds());Check(unequipCode is null,"actual Policy unequip for live refusal");
 Check(combat.Apply(unworn,1,cast,f.Clock.GetUtcNow().ToUnixTimeMilliseconds())=="combat_test_weapon_required","unworn water/fire stick cannot cast stick skill");
 var result=f.Service.Command(f.Caller,cast);Check(result.Accepted&&result.Saved,"configured item actual cast commit: "+result.Code);
 state=f.Store.State;test=state.CombatTestWorld!.Players[1];var resolution=test.Combat!.Resolutions.Single(r=>r.Intent.Action=="cast-skill");
 Check(resolution.Equipment.Count==1&&resolution.Equipment[2]==weapon,"cast captures actual equipped configured instance");
 Check(CombatTestItemPolicy.EquippedStats(state.AdventurePlayers[1]) is{WeaponType:5,PhysicalMin:18,PhysicalMax:36},"cast source stats remain GS 18..36");
 combat.Validate(state,1);BusinessStore.Validate(state);checks++;
 string after=JsonSerializer.Serialize(state,BusinessStore.Json);var replay=f.Service.Command(f.Caller,cast);Check(replay.Accepted&&replay.WasReplay,"actual cast replay observational");Check(JsonSerializer.Serialize(state,BusinessStore.Json)==after,"cast replay has no extra consumption/damage");
 void Invalid(Action reject,string name){try{reject();}catch(InvalidDataException){checks++;return;}throw new Exception("NOT REJECTED "+name);}
 var bad=Copy(state);bad.AdventurePlayers[1].Inventory.Items[weapon].SourceCatalogSha256=new string('0',64);Invalid(()=>BusinessStore.Validate(bad),"wrong equipment source binding");
 bad=Copy(state);bad.CombatTestWorld!.Players[1].Items!.Grants.Single().CatalogSha256=new string('0',64);Invalid(()=>BusinessStore.Validate(bad),"wrong configured snapshot");
 bad=Copy(state);var receipts=bad.CombatTestWorld!.Players[1].Receipts;var grant=receipts.Single(r=>r.Action==action);receipts.Remove(grant);receipts.Add(grant);
 Invalid(()=>combat.Validate(bad,1),"historical cast cannot borrow future grant");
 bad=Copy(state);bad.CombatTestWorld!.Players[1].Combat!.Resolutions.Single(r=>r.Intent.Action=="cast-skill").Equipment[2]=9999;
 Invalid(()=>combat.Validate(bad,1),"unissued historical equipment instance");
}
using(var reopened=QaEnvironment.OpenStore(Path.Combine(runDirectory,"new-configured-cast-save"),true))
{
 BusinessStore.Validate(reopened.State);reopened.ValidateCombatTestExtra!(reopened.State);checks++;
 Check(reopened.State.CombatTestWorld!.Players[1].Combat!.Resolutions.Count(r=>r.Intent.Action=="cast-skill")==1,"configured cast durable historical replay on reopen");
}
// Source-only entries exercise real level60 Service, actual cast116, cold reads and level gates.
int addedEquipped=0,addedDenied=0,daggerAdmissions=0;
foreach(var d in configured.Where(d=>ConfiguredCombatTestItemCatalog.Registry.Appearance(d.Key) is null))
{
 string path=Path.Combine(runDirectory,"source-only-"+d.Detail+"-"+d.Particular);long instance;
 using(var f=new Fixture(path,true))
 {
  int nonce=2000;
  void Commit(string a,Func<CombatTestActionRequest,CombatTestActionRequest>? edit=null)
  {
   Check(f.Service.Open(f.Caller).Accepted,"source-only menu open");var q=f.Request(a,++nonce);if(edit is not null)q=edit(q);
   var r=f.Service.Command(f.Caller,q);Check(r.Accepted&&r.Saved,"source-only durable "+a+": "+r.Code);
  }
  Commit(CombatTestItemPolicy.ConfiguredSingleAction(d.Key));instance=f.Store.State.AdventurePlayers[1].Inventory.Items.Values.Single().InstanceId;
  if(d.Detail==14&&d.Particular!=10002)
  {
   Check(f.Store.State.Gameplay.Actors[1].Level==1,"new dagger source level1 tested before service growth");
   Commit("equip",q=>q with{ItemInstanceId=instance,ItemGeneration=1,EquipmentSlot=2});
   Check(CombatTestItemPolicy.EquippedStats(f.Store.State.AdventurePlayers[1])==new CombatTestEquipmentStats(14,d.PhysicalMin,d.PhysicalMax,d.MagicMin,d.MagicMax,0,0),"new dagger equips with exact source stats atlevel1");
   Commit("unequip",q=>q with{ItemInstanceId=instance,ItemGeneration=1,EquipmentSlot=2});
  }
  Commit("level-60");
  if(d.RequiredLevel>60)
  {
   Check(f.Service.Open(f.Caller).Accepted,"high-level menu open");
   string before=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);
   var denied=f.Service.Command(f.Caller,f.Request("equip",++nonce) with{ItemInstanceId=instance,ItemGeneration=1,EquipmentSlot=2});
   Check(!denied.Accepted&&denied.Code=="combat_test_item_level_required","actual Service rejects level64+ "+d.Key);
   Check(JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)==before,"level refusal atomic "+d.Key);
   addedDenied++;
  }
  else
  {
  Commit("equip",q=>q with{ItemInstanceId=instance,ItemGeneration=1,EquipmentSlot=2});
  if(d.Detail==5)
  {
   Commit("learn-all-skills");Commit("travel-out",q=>q with{TargetMap=105});
   var state=f.Store.State;var player=state.AdventurePlayers[1];var actor=state.Gameplay.Actors[1];var test=state.CombatTestWorld!.Players[1];
   var target=test.Combat!.Monsters.Values.OrderBy(m=>m.EntityId).First();
   // Fixture positioning on a legal source spawn; not a movement/pathfinding test.
   player.Position=target.Position;actor.X=target.Position.ScriptX;actor.Y=target.Position.ScriptY;
   BusinessStore.Validate(state);f.Store.ValidateCombatTestExtra!(state);
   Commit("cast-skill",q=>q with{SkillId=116,SkillLevel=1,CombatEpoch=test.Combat.Epoch,TargetId=target.EntityId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision});
   Check(f.Store.State.CombatTestWorld!.Players[1].Combat!.Resolutions.Single(r=>r.Intent.Action=="cast-skill").Equipment[2]==instance,"cast116 captures selected source instance "+d.Key);
   if(d.Particular<10000)addedEquipped++;
  }
  if(d.Detail==14&&d.Particular!=10002)
  {
   Commit(CombatTestItemPolicy.ConfiguredSingleAction("0/5/29"));
   long stick=f.Store.State.AdventurePlayers[1].Inventory.Items.Values.Single(i=>i.Detail==5&&i.Particular==29).InstanceId;
   Commit("equip",q=>q with{ItemInstanceId=stick,ItemGeneration=1,EquipmentSlot=2});
   Check(f.Store.State.AdventurePlayers[1].Inventory.BagSlots.Contains(instance),"dagger swapped back into existing bag cell");
   Commit("learn-all-skills");Commit("travel-out",q=>q with{TargetMap=105});
   var state=f.Store.State;var player=state.AdventurePlayers[1];var actor=state.Gameplay.Actors[1];var test=state.CombatTestWorld!.Players[1];
   var target=test.Combat!.Monsters.Values.OrderBy(m=>m.EntityId).First();
   player.Position=target.Position;actor.X=target.Position.ScriptX;actor.Y=target.Position.ScriptY;
   BusinessStore.Validate(state);f.Store.ValidateCombatTestExtra!(state);
   CombatTestActionRequest SkillRequest(int skill)=>f.Request("cast-skill",++nonce) with{SkillId=skill,SkillLevel=1,CombatEpoch=test.Combat.Epoch,TargetId=target.EntityId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision};
   void DenyWeapon(int skill)
   {
    string before=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);
    var denied=f.Service.Command(f.Caller,SkillRequest(skill));
    Check(!denied.Accepted&&denied.Code=="combat_test_weapon_required","real weapon admission refusal "+skill+": "+denied.Code);
    Check(JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)==before,"weapon refusal no consumption/mutation");
   }
   DenyWeapon(2307);
   Commit("equip",q=>q with{ItemInstanceId=instance,ItemGeneration=1,EquipmentSlot=2});
   Check(f.Store.State.AdventurePlayers[1].Inventory.BagSlots.Contains(stick),"stick swapped back into bag without new instance");
   DenyWeapon(116);
   var resources=f.Store.State.CombatTestWorld!.Players[1].Resources;int mana=resources.Mana,stamina=resources.Stamina;
   var result=f.Service.Command(f.Caller,SkillRequest(2307));
   Check(result.Accepted&&result.Saved,"NEW2307 weapon admission and consumption only: "+result.Code);
   resources=f.Store.State.CombatTestWorld!.Players[1].Resources;
   Check(resources.Mana==mana-f.Rules.ManaCost&&resources.Stamina==stamina-f.Rules.StaminaCost,"NEW2307 consumes existing configured costs, not original Huifeng proof");
   Check(f.Store.State.CombatTestWorld!.Players[1].Combat!.Resolutions.Single(r=>r.Intent.Action=="cast-skill").Equipment[2]==instance,"NEW2307 records actual dagger instance");
   daggerAdmissions++;
  }
  }
  if(d.RequiredLevel<=60)Check(CombatTestItemPolicy.EquippedStats(f.Store.State.AdventurePlayers[1]).WeaponType==d.Detail,"unknown visual retains source equipped weapon type");
 }
 using(var reopened=QaEnvironment.OpenStore(path,true))
 {
  BusinessStore.Validate(reopened.State);reopened.ValidateCombatTestExtra!(reopened.State);
  var p=reopened.State.AdventurePlayers[1];
  if(d.RequiredLevel>60)
  {
   Check(p.Inventory.Equipment.Count==0&&p.Inventory.BagSlots.Contains(instance),"high-level refused item survives cold read in bag "+d.Key);
   continue;
  }
  Check(p.Inventory.Equipment[2]==instance,"new store reopens equipped unknown visual");
  Check(CombatTestItemPolicy.EquippedStats(p)==new CombatTestEquipmentStats(d.Detail,d.PhysicalMin,d.PhysicalMax,d.MagicMin,d.MagicMax,0,0),"reopened source damage independent of null appearance");
  var clock=new TestClock();var rules=CombatTestCombatRules.Load(null);var service=new CombatTestService(reopened,true,(_,_)=>null,_=>null,()=>true,clock);QaEnvironment.HookService(service,rules,clock);
  var caller=new CombatTestCaller(1,1,"testowner",1);Check(service.Open(caller).Accepted,"reopened unequip menu");var v=service.View(caller)!;
  var request=new CombatTestActionRequest{RequestId="3000",OperationId=3000.ToString("x32"),Action="unequip",Generation=1,ExpectedActorRevision=v.ActorRevision,ExpectedPlayerRevision=v.PlayerRevision,ExpectedTestRevision=v.Revision,MenuToken=v.MenuToken,ItemInstanceId=instance,ItemGeneration=1,EquipmentSlot=2};
  var result=service.Command(caller,request);Check(result.Accepted&&result.Saved,"source-only durable unequip "+result.Code);
 }
 using(var reopened=QaEnvironment.OpenStore(path,true))
 {
  BusinessStore.Validate(reopened.State);Check(reopened.State.AdventurePlayers[1].Inventory.Equipment.Count==0&&reopened.State.AdventurePlayers[1].Inventory.BagSlots.Contains(instance),"unequip survives second cold reopen");
 }
}
Check(daggerAdmissions==9,"all nine newly selected daggers use actual admission and consumption path");
Check(addedEquipped==9&&addedDenied==5,"nine added sticks cast at60; five remain level-rejected, not artificial Service growth");
// Actual durable service history for both loadout ordering paths; never mutate resources to fake history.
foreach(bool grantFirst in new[]{true,false})
{
 string name=grantFirst?"default-grant-then-grow":"default-grow-preserve-equipped";
 using(var f=new Fixture(Path.Combine(runDirectory,name),true))
 {
  int nonce=0;
  void CommandDefault(string a,Func<CombatTestActionRequest,CombatTestActionRequest>? edit=null)
  {
   Check(f.Service.Open(f.Caller).Accepted,"default menu open");var q=f.Request(a,++nonce);if(edit is not null)q=edit(q);
   var result=f.Service.Command(f.Caller,q);Check(result.Accepted&&result.Saved,"default actual command "+a+": "+result.Code);
  }
  if(grantFirst)
  {
   CommandDefault("grant-equipment");Check(f.Store.State.AdventurePlayers[1].Inventory.Equipment.Count==0,"level1 does not auto-equip");CommandDefault("level-60");
  }
  else
  {
   CommandDefault("level-60");CommandDefault(CombatTestItemPolicy.ConfiguredSingleAction("0/5/29"));
   var weapon=f.Store.State.AdventurePlayers[1].Inventory.Items.Values.Single(i=>i.Detail==5&&i.Particular==29);
   CommandDefault("equip",q=>q with{ItemInstanceId=weapon.InstanceId,ItemGeneration=weapon.Generation,EquipmentSlot=2});CommandDefault("grant-equipment");
   Check(f.Store.State.AdventurePlayers[1].Inventory.Equipment[2]==weapon.InstanceId,"existing weapon preserved");
  }
  var inv=f.Store.State.AdventurePlayers[1].Inventory;
  Check(inv.Equipment.Count==5,"all five default slots filled");
  foreach(var d in CombatTestItemPins.DefaultLoadout.Where(d=>grantFirst||d.EquipmentSlot!=2))Check(CombatTestItemPolicy.Matches(inv.Items[inv.Equipment[d.EquipmentSlot]],d),"configured default source match "+d.Key);
  Check(f.Store.State.CombatTestWorld!.Players[1].Items!.DefaultLoadoutApplied,"loadout flag durable");BusinessStore.Validate(f.Store.State);checks++;
 }
 using(var store=QaEnvironment.OpenStore(Path.Combine(runDirectory,name),true))
 {
  BusinessStore.Validate(store.State);store.ValidateCombatTestExtra!(store.State);checks++;
  Check(store.State.AdventurePlayers[1].Inventory.Equipment.Count==5&&store.State.CombatTestWorld!.Players[1].Items!.DefaultLoadoutApplied,"default loadout normal Store reopen");
 }
}
// Real capacity history: all grant families may no longer fit simultaneously.
using(var f=new Fixture(Path.Combine(runDirectory,"configured-capacity-save"),true))
{
 int nonce=4000;
 void Grant(string name,bool accepted)
 {
  Check(f.Service.Open(f.Caller).Accepted,"capacity menu open");
  string before=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);
  var result=f.Service.Command(f.Caller,f.Request(name,++nonce));
  Check(accepted?result.Accepted&&result.Saved:!result.Accepted&&result.Code=="combat_test_item_bag_full","actual Service capacity "+name+": "+result.Code);
  if(!accepted)Check(JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)==before,"capacity refusal no mutation");
 }
 foreach(string name in new[]{"grant-equipment","grant-potions","grant-appearance-weapons"})Grant(name,true);
 Grant(action,false); // Only13 cells remain: the28-item group must not partially insert.
 foreach(var d in configured)Grant(CombatTestItemPolicy.ConfiguredSingleAction(d.Key),f.Store.State.AdventurePlayers[1].Inventory.FreeCells>0);
 Check(f.Store.State.AdventurePlayers[1].Inventory.FreeCells==0,"real Service fills exactly64 cells");
 Grant(consumableAction,false);
}
using(var reopened=QaEnvironment.OpenStore(Path.Combine(runDirectory,"configured-capacity-save"),true))
{
 BusinessStore.Validate(reopened.State);reopened.ValidateCombatTestExtra!(reopened.State);
 Check(reopened.State.AdventurePlayers[1].Inventory.FreeCells==0&&reopened.State.AdventurePlayers[1].Inventory.BagSlots.Count==64,"valid full bag cold read");
}
Console.WriteLine($"PASS actual Service and Store {checks} checks; auth/owner/near-NPC/menu/request-shape/replay/conservation/durable-reopen/actual-cast/history. Service menu coverage included; rendered client GUI remains out of scope.");
