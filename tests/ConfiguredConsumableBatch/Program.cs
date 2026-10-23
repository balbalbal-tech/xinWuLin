using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("new save parent, production source tree, item resource root");
string run=Path.Combine(Path.GetFullPath(args[0]),"instant-consumables-"+Guid.NewGuid().ToString("N"));
if(Directory.Exists(run))throw new IOException("refusing existing store");
Directory.CreateDirectory(run);QaEnvironment.Initialize(Path.GetFullPath(args[1]),Path.GetFullPath(args[2]));
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
var selection=ConfiguredConsumableCatalog.Registry;
Check(selection.Entries.Count==5,"five explicitly selected, not full catalog");
var definitions=selection.Definitions.Concat(CombatTestItemPins.Items.Where(x=>x.IsPotion)).ToArray();
Check(definitions.Length==8,"all five selected and three legacy instant medicines");
var rules=CombatTestCombatRules.Load(null) with{HitPercent=0,CooldownMs=100};rules.Validate();
foreach(var d in definitions)
{
 string path=Path.Combine(run,"item-"+d.Particular);bool selected=selection.Definitions.Any(x=>x.Key==d.Key);
 string action=selected?CombatTestItemPolicy.ConfiguredConsumableAction(d.Key):"grant-potions";long instance=0;int remaining=0;
 using(var f=new Fixture(path,true,rules))
 {
  int nonce=100;string Snapshot()=>JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);
  CombatTestResult Command(string name,Func<CombatTestActionRequest,CombatTestActionRequest>? amend=null)
  {
   if(CombatTestService.RequiresNpc(name))Check(f.Service.Open(f.Caller).Accepted,"menu "+name);
   var q=f.Request(name,++nonce);if(amend!=null)q=amend(q);
   var r=f.Service.Command(f.Caller,q);Check(r.Accepted&&r.Saved,$"{d.Key} command {name}: {r.Code}");return r;
  }
  void Denied(CombatTestActionRequest q,string code,string name)
  {
   string before=Snapshot();var r=f.Service.Command(f.Caller,q);Check(!r.Accepted&&r.Code==code,name+": "+r.Code);Check(before==Snapshot(),name+" no resource/stock/revision mutation");
  }
  Command(action);
  if(selected)Command("grant-potions");
  var inventory=f.Store.State.AdventurePlayers[1].Inventory;
  var item=inventory.Items.Values.First(x=>CombatTestItemPolicy.Matches(x,d));instance=item.InstanceId;int quantity=item.Quantity;
  Check(selected?quantity==1:quantity>1,"unchanged grant quantity policy");
  Denied(f.Request("use-potion",++nonce) with{ItemInstanceId=instance,ItemGeneration=1},"combat_test_potion_resources_full","full-resource failure does not consume");
  Denied(f.Request("use-potion",++nonce) with{ItemInstanceId=instance,ItemGeneration=2},"combat_test_item_not_in_bag","stale generation does not consume");
  Command("level-60");Command("learn-all-skills");Command(CombatTestItemPolicy.ConfiguredSingleAction("0/5/29"));
  long weapon=f.Store.State.AdventurePlayers[1].Inventory.Items.Values.Single(x=>x.Genre==0&&x.Detail==5&&x.Particular==29).InstanceId;
  Command("equip",q=>q with{ItemInstanceId=weapon,ItemGeneration=1,EquipmentSlot=2});Command("travel-out",q=>q with{TargetMap=105});
  var state=f.Store.State;var player=state.AdventurePlayers[1];var actor=state.Gameplay.Actors[1];var test=state.CombatTestWorld!.Players[1];
  var target=test.Combat!.Monsters.Values.OrderBy(x=>x.EntityId).First();
  // Only position is fixture-set on a legal spawn cell; HP/MP history comes from actual cast/retaliation.
  player.Position=target.Position;actor.X=target.Position.ScriptX;actor.Y=target.Position.ScriptY;
  BusinessStore.Validate(state);f.Store.ValidateCombatTestExtra!(state);
  Command("cast-skill",q=>q with{SkillId=116,SkillLevel=1,CombatEpoch=test.Combat.Epoch,TargetId=target.EntityId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision});
  player=f.Store.State.AdventurePlayers[1];test=f.Store.State.CombatTestWorld!.Players[1];int hp=player.Hp,mana=test.Resources.Mana;
  Check(hp>0&&hp<player.MaxHp&&mana<test.Resources.MaxMana,"real damage and mana expenditure");
  var use=f.Request("use-potion",++nonce) with{ItemInstanceId=instance,ItemGeneration=1};
  var used=f.Service.Command(f.Caller,use);Check(used.Accepted&&used.Saved,"actual generic use commit "+d.Key);
  player=f.Store.State.AdventurePlayers[1];test=f.Store.State.CombatTestWorld!.Players[1];
  Check(player.Hp==Math.Min(player.MaxHp,hp+(long)player.MaxHp*d.HpPercent/100),"source HP effect "+d.Key);
  Check(test.Resources.Mana==Math.Min(test.Resources.MaxMana,mana+(long)test.Resources.MaxMana*d.ManaPercent/100),"source MP effect "+d.Key);
  remaining=quantity-1;Check(player.Inventory.Items.GetValueOrDefault(instance)?.Quantity==remaining||remaining==0&&!player.Inventory.Items.ContainsKey(instance),"exact one debit");
  var ledger=test.Items!;Check(ledger.Issued[instance].TotalConsumed==1,"conserved consumed count");
  Check(ledger.CooldownUntilUnixMs[d.SourceEffectId]==ledger.Uses.Single().AcceptedUnixMs+CombatTestItemPolicy.PotionCooldownMs,"NEW1000ms not source frames");
  string after=Snapshot();var replay=f.Service.Command(f.Caller,use);Check(replay.Accepted&&replay.WasReplay&&Snapshot()==after,"identical use replay is read-only");
  Denied(f.Request("use-potion",++nonce) with{ItemInstanceId=instance,ItemGeneration=1},selected?"combat_test_item_not_in_bag":"combat_test_potion_cooldown","fresh repeated use boundary");
  if(selected)
  {
   var peer=CombatTestItemPins.Items.FirstOrDefault(x=>x.IsPotion&&x.SourceEffectId==d.SourceEffectId);
   if(peer is not null)
   {
    long peerId=player.Inventory.Items.Values.First(x=>CombatTestItemPolicy.Matches(x,peer)).InstanceId;
    Denied(f.Request("use-potion",++nonce) with{ItemInstanceId=peerId,ItemGeneration=1},"combat_test_potion_cooldown","configured use shares cooldown with source-effect legacy peer");
   }
  }
  Command("travel-return",q=>q with{TargetMap=100});
  if(selected){Check(f.Service.Open(f.Caller).Accepted,"reopen menu");Denied(f.Request(action,++nonce),"combat_test_configured_consumable_already_owned","consumed unit cannot be regranted");}
  BusinessStore.Validate(f.Store.State);f.Store.ValidateCombatTestExtra!(f.Store.State);checks++;
 }
 using(var reopened=QaEnvironment.OpenStore(path,true,rules))
 {
  BusinessStore.Validate(reopened.State);reopened.ValidateCombatTestExtra!(reopened.State);checks++;
  var player=reopened.State.AdventurePlayers[1];var ledger=reopened.State.CombatTestWorld!.Players[1].Items!;
  Check(ledger.Issued[instance].TotalConsumed==1&&ledger.Uses.Count(x=>x.InstanceId==instance)==1,"durable single use history "+d.Key);
  Check(remaining==0?!player.Inventory.Items.ContainsKey(instance):player.Inventory.Items[instance].Quantity==remaining,"durable stock "+d.Key);
  if(selected)Check(ledger.Grants.Single(x=>x.Action==action).CatalogSha256==selection.Identity,"durable selected source identity");
 }
}
byte[] bytes=File.ReadAllBytes(Path.Combine(args[2],ConfiguredConsumableCatalog.ManifestFile));
void Reject(Action<JsonObject> mutate,string label)
{
 var root=JsonNode.Parse(bytes)!.AsObject();mutate(root);try{ConfiguredConsumableCatalog.ParseSelection(JsonSerializer.SerializeToUtf8Bytes(root));}
 catch(InvalidDataException){checks++;return;}throw new Exception("accepted invalid "+label);
}
JsonArray Cells(JsonObject root)=>root["entries"]![2]!["sourceCells"]!.AsArray();
Reject(r=>Cells(r)[15]="1","duration");Reject(r=>Cells(r)[15]="0","explicit duration outside empty-source domain");
Reject(r=>Cells(r)[16]="1","profile cannot silently normalize replacement");Reject(r=>Cells(r)[16]="0","replacement domain");
Reject(r=>Cells(r)[7]="state_life_restore_per8f","persistent effect");Reject(r=>Cells(r)[9]="imme_unknown","extra effect");
Reject(r=>Cells(r)[11]="imme_mana_percent_add","PK alternate mismatch");Reject(r=>Cells(r)[23]="script.lua","script");
Reject(r=>Cells(r)[8]="101","percent bounds");Reject(r=>r["entries"]![2]!["profile"]=ConfiguredConsumableCatalog.Profile,"legacy profile cannot accept blank replacement");
Check(selection.Entries.Where(x=>x.Profile==ConfiguredConsumableCatalog.NoStateProfile).All(x=>x.SourceCells[15]==""&&x.SourceCells[16]==""),"source blank cells remain unmodified");
Console.WriteLine($"PASS {checks} checks; 8 source items, actual Service/Store, fresh saves at {run}");
