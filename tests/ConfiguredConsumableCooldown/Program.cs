using Jianxia2.SourceEvidence;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("new save parent, production source tree, item resource root");
string run=Path.Combine(Path.GetFullPath(args[0]),"cooldown-consumables-"+Guid.NewGuid().ToString("N"));
if(Directory.Exists(run))throw new IOException("refusing existing store");
Directory.CreateDirectory(run);QaEnvironment.Initialize(Path.GetFullPath(args[1]),Path.GetFullPath(args[2]));
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
var cooldown=NewConsumableCooldownPolicy.Current;
Check(cooldown.DurationMilliseconds==int.Parse(Environment.GetEnvironmentVariable("EXPECTED_COOLDOWN_MS")??"1000"),"trusted build variant duration");
Check(cooldown.Identity==GsFullItemCatalog.Hash(File.ReadAllBytes(Path.Combine(args[2],NewConsumableCooldownPolicy.ManifestFile))),"deployment byte identity");
var selection=ConfiguredConsumableCatalog.Registry;
Check(selection.Entries.Count==5,"five explicitly selected, not full catalog");
var definitions=selection.Definitions.Concat(CombatTestItemPins.Items.Where(x=>x.IsPotion)).ToArray();
Check(definitions.Length==8,"all five selected and three legacy instant medicines");
var rules=CombatTestCombatRules.Load(null) with{HitPercent=0,CooldownMs=100};rules.Validate();
if(Environment.GetEnvironmentVariable("CROSS_POLICY_STORE") is{} cross)
{
 string copy=Path.Combine(run,"cross-policy-store");Directory.CreateDirectory(copy);
 string file=Path.Combine(copy,"business-world.json");File.Copy(Path.Combine(cross,"business-world.json"),file);string before=File.ReadAllText(file);
 bool rejected=false;try{using var other=QaEnvironment.OpenStore(copy,true,rules);}catch(InvalidDataException){rejected=true;}
 Check(rejected,"actual store from different trusted configuration rejected");Check(File.ReadAllText(file)==before,"cross-policy rejection does not migrate old ledger");
}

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
  Check(ledger.CooldownPolicySha256==cooldown.Identity&&ledger.Uses.Single().CooldownPolicySha256==cooldown.Identity,"state and each use bind exact NEW configuration");
  string after=Snapshot();var replay=f.Service.Command(f.Caller,use);Check(replay.Accepted&&replay.WasReplay&&Snapshot()==after,"identical use replay is read-only");
  Denied(use with{ItemGeneration=2},"combat_test_operation_conflict","same operation changed intent does not replay");
  string originalIdentity=ledger.CooldownPolicySha256;
  ledger.CooldownPolicySha256=new string('0',64);Denied(use,"combat_test_item_state_invalid","replay cannot bypass state config identity");ledger.CooldownPolicySha256=originalIdentity;
  ledger.Uses.Single().CooldownPolicySha256=new string('0',64);Denied(use,"combat_test_item_state_invalid","replay cannot bypass per-use config identity");ledger.Uses.Single().CooldownPolicySha256=originalIdentity;
  long originalDeadline=ledger.CooldownUntilUnixMs[d.SourceEffectId];ledger.CooldownUntilUnixMs[d.SourceEffectId]++;Denied(use,"combat_test_item_state_invalid","replay cannot bypass deadline reconstruction");ledger.CooldownUntilUnixMs[d.SourceEffectId]=originalDeadline;
  f.Authenticated=false;ledger.CooldownPolicySha256="bad";Denied(use,"revoked","owner check precedes policy identity");f.Authenticated=true;ledger.CooldownPolicySha256=originalIdentity;
  Denied(use with{Version=99},"combat_test_request_invalid","request check precedes policy replay");
  Check(Snapshot()==after,"tamper probes restored without durable mutation");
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
  if(!selected)
  {
   f.Clock.Advance(cooldown.DurationMilliseconds-1);
   Denied(f.Request("use-potion",++nonce) with{ItemInstanceId=instance,ItemGeneration=1},"combat_test_potion_cooldown","duration minus one millisecond blocks");
   var live=f.Store.State.CombatTestWorld!.Players[1].Combat!;
   var victim=live.Monsters[target.EntityId];
   Command("cast-skill",q=>q with{SkillId=116,SkillLevel=1,CombatEpoch=live.Epoch,TargetId=victim.EntityId,TargetGeneration=victim.Generation,ExpectedTargetRevision=victim.Revision});
   // Another source-effect group can commit while this group's timer is still active.
   var other=CombatTestItemPins.Items.FirstOrDefault(x=>x.IsPotion&&x.SourceEffectId!=d.SourceEffectId&&x.HpPercent==0);
   if(other is not null)
   {
    long otherId=f.Store.State.AdventurePlayers[1].Inventory.Items.Values.First(x=>CombatTestItemPolicy.Matches(x,other)).InstanceId;
    Command("use-potion",q=>q with{ItemInstanceId=otherId,ItemGeneration=1});
    Check(f.Store.State.CombatTestWorld!.Players[1].Items!.CooldownUntilUnixMs[d.SourceEffectId]==originalDeadline,"different effect commit does not extend first group");
   }
   f.Clock.Advance(1);
   var boundary=f.Request("use-potion",++nonce) with{ItemInstanceId=instance,ItemGeneration=1};
   f.Store.BeforeReplace=()=>throw new IOException("NEW injected test-only save failure");
   Denied(boundary,"combat_test_save_failed","failed durable use does not debit or advance cooldown");f.Store.BeforeReplace=null;
   {var r=f.Service.Command(f.Caller,boundary);Check(r.Accepted&&r.Saved,"exact configured deadline permits actual use");remaining--;}
  }
  Command("travel-return",q=>q with{TargetMap=100});
  if(selected){Check(f.Service.Open(f.Caller).Accepted,"reopen menu");Denied(f.Request(action,++nonce),"combat_test_configured_consumable_already_owned","consumed unit cannot be regranted");}
  BusinessStore.Validate(f.Store.State);f.Store.ValidateCombatTestExtra!(f.Store.State);checks++;
 }
 using(var reopened=QaEnvironment.OpenStore(path,true,rules))
 {
  BusinessStore.Validate(reopened.State);reopened.ValidateCombatTestExtra!(reopened.State);checks++;
  var player=reopened.State.AdventurePlayers[1];var ledger=reopened.State.CombatTestWorld!.Players[1].Items!;
  Check(ledger.Issued[instance].TotalConsumed==(selected?1:2)&&ledger.Uses.Count(x=>x.InstanceId==instance)==(selected?1:2),"durable single use history "+d.Key);
  Check(remaining==0?!player.Inventory.Items.ContainsKey(instance):player.Inventory.Items[instance].Quantity==remaining,"durable stock "+d.Key);
  if(selected)Check(ledger.Grants.Single(x=>x.Action==action).CatalogSha256==selection.Identity,"durable selected source identity");
 }
 if(d.Particular==32)
 {
  byte[] durable=File.ReadAllBytes(Path.Combine(path,"business-world.json"));
  foreach(string mutation in new[]{"missing-state","missing-use","wrong-state","wrong-use","wrong-deadline"})
  {
   var root=JsonNode.Parse(durable)!.AsObject();var items=root["CombatTestWorld"]!["Players"]!["1"]!["Items"]!.AsObject();
   switch(mutation)
   {
    case "missing-state":items.Remove("CooldownPolicySha256");break;
    case "missing-use":items["Uses"]![0]!.AsObject().Remove("CooldownPolicySha256");break;
    case "wrong-state":items["CooldownPolicySha256"]=new string('0',64);break;
    case "wrong-use":items["Uses"]![0]!["CooldownPolicySha256"]=new string('0',64);break;
    default:var deadlines=items["CooldownUntilUnixMs"]!.AsObject();string key=deadlines.First().Key;deadlines[key]=deadlines[key]!.GetValue<long>()+1;break;
   }
   string badPath=Path.Combine(run,mutation);Directory.CreateDirectory(badPath);string file=Path.Combine(badPath,"business-world.json");File.WriteAllText(file,root.ToJsonString());string before=File.ReadAllText(file);
   bool rejected=false;try{using var bad=QaEnvironment.OpenStore(badPath,true,rules);}catch(Exception e) when(e is InvalidDataException or JsonException){rejected=true;}
   Check(rejected,"Store reopen rejects "+mutation);Check(File.ReadAllText(file)==before,"Store rejection never rewrites invalid save "+mutation);
  }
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
byte[] policyBytes=File.ReadAllBytes(Path.Combine(args[2],NewConsumableCooldownPolicy.ManifestFile));
void BadPolicy(string json,string label){try{NewConsumableCooldownPolicy.Parse(System.Text.Encoding.UTF8.GetBytes(json));}catch(InvalidDataException){checks++;return;}throw new Exception("accepted "+label);}
string policyText=System.Text.Encoding.UTF8.GetString(policyBytes);
foreach(var pair in new[]{("milliseconds","frames"),("unix-time","source-frame"),("source-effect-id","item-tuple"),(NewConsumableCooldownPolicy.Profile,"original")})BadPolicy(policyText.Replace(pair.Item1,pair.Item2),"unsupported policy domain");
foreach(int duration in new[]{0,-1,60001}){var obj=JsonNode.Parse(policyBytes)!.AsObject();obj["duration"]=duration;BadPolicy(obj.ToJsonString(),"duration bounds");}
BadPolicy(policyText.Replace("\"schemaVersion\": 1","\"schemaVersion\": 1, \"schemaVersion\": 1"),"duplicate property");
BadPolicy(policyText.Replace("\"schemaVersion\": 1","\"unknown\": 0, \"schemaVersion\": 1"),"extra property");
string alteredRoot=Path.Combine(run,"altered-deployment");Directory.CreateDirectory(alteredRoot);File.WriteAllText(Path.Combine(alteredRoot,NewConsumableCooldownPolicy.ManifestFile),policyText+" ");
try{_ = new CombatTestItemPolicy(alteredRoot);throw new Exception("accepted deployment whitespace byte mismatch");}catch(InvalidDataException){checks++;}
Console.WriteLine($"PASS {checks} checks; 8 source items, actual Service/Store, fresh saves at {run}");
