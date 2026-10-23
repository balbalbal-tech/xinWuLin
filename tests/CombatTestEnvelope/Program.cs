using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
int checks=0;
void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks++;Console.WriteLine("PASS "+name);}
var state=new CombatTestState{CharacterId=7,Generation=2,ActorRevision=3,PlayerRevision=4,Revision=0,Enabled=true,Level=1,Hp=100,MaxHp=100,Map=100,
 SkillPageCount=1,SkillCatalogSha256=new string('a',64),LearnedSkillsSha256=new string('b',64),ItemCatalogSha256=new string('c',64),InventoryFreeCells=60,InventoryMaximumWeight=1000,
 Menu=CombatTestEnvelope.TownActions.Select(a=>new CombatTestMenuOption(a,a,false)).ToArray()};
var reply=new CombatTestReply{RequestId=new string('1',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=state};
bool Read(CombatTestReply value)=>CombatTestEnvelope.TryReply(new Packet(CombatTestOp.Reply,WireJson.Encode(value)),out _);
bool Json(JsonObject value)=>CombatTestEnvelope.TryReply(new Packet(CombatTestOp.Reply,Encoding.UTF8.GetBytes(value.ToJsonString())),out _);
Check(Read(reply),"fresh_test_player_without_grants");
Check(CombatTestEnvelope.TownActions.Contains("grant-configured-equipment",StringComparer.Ordinal),"configured_batch_action_reaches_controller_town_gate");
Check(state.Menu.Count==7,"actual_seven_option_host_menu_shape");
Check(!Read(reply with{State=state with{Menu=state.Menu.Where(m=>m.Action!="grant-configured-equipment").ToArray()}}),"missing_configured_batch_option_rejected");
Check(!Read(reply with{State=state with{Menu=state.Menu.Select(m=>m.Action=="grant-configured-equipment"?m with{Action="grant-configured-anything"}:m).ToArray()}}),"unknown_configured_action_rejected");
Check(!Read(reply with{State=state with{Menu=state.Menu.Append(state.Menu.Single(m=>m.Action=="grant-configured-equipment")).ToArray()}}),"duplicate_configured_batch_option_rejected");
var singleOption=new CombatTestMenuOption(ConfiguredEquipmentGrantAction.ForSource(0,5,29),"selected",true);
var selectedMenu=state.Menu.Append(singleOption).ToArray();
Check(Read(reply with{State=state with{Menu=selectedMenu}}),"canonical_single_menu_admitted");
Check(CombatTestEnvelope.IsTownAction(singleOption.Action),"single_controller_lease_gate");
Check(!Read(reply with{State=state with{Menu=selectedMenu.Append(singleOption).ToArray()}}),"duplicate_single_rejected");
foreach(string invalid in new[]{"grant-configured-item:00/5/29","grant-configured-item:+0/5/29","grant-configured-item:0/05/29","grant-configured-item:0/5/29 ","grant-configured-item:0/5/-1","grant-configured-item:0/5/2147483648","grant-configured-item:0/5/29/1"})
{
 Check(!ConfiguredEquipmentGrantAction.TryParse(invalid,out _,out _,out _),"canonical_parser_rejects_"+invalid);
 Check(!CombatTestEnvelope.IsTownAction(invalid),"controller_rejects_"+invalid);
 Check(!Read(reply with{State=state with{Menu=state.Menu.Append(singleOption with{Action=invalid}).ToArray()}}),"envelope_rejects_"+invalid);
}
var bounded=state.Menu.Concat(Enumerable.Range(1,ConfiguredEquipmentGrantAction.MaximumSelections).Select(n=>singleOption with{Action=ConfiguredEquipmentGrantAction.ForSource(0,5,n)})).ToArray();
Check(Read(reply with{State=state with{Menu=bounded}}),"maximum_selection_menu");
Check(!Read(reply with{State=state with{Menu=bounded.Append(singleOption with{Action=ConfiguredEquipmentGrantAction.ForSource(0,5,999)}).ToArray()}}),"selection_menu_overflow");
var consumableOption=new CombatTestMenuOption(ConfiguredConsumableGrantAction.ForSource(1,0,32),"one consumable",true);
Check(Read(reply with{State=state with{Menu=state.Menu.Append(consumableOption).ToArray()}}),"separate_consumable_menu_syntax");
Check(CombatTestEnvelope.IsTownAction(consumableOption.Action),"consumable_controller_same_lease_gate");
Check(!ConfiguredEquipmentGrantAction.TryParse(consumableOption.Action,out _,out _,out _),"consumable_not_equipment_namespace");
foreach(string invalid in new[]{"grant-configured-consumable:01/0/32","grant-configured-consumable:+1/0/32","grant-configured-consumable:1/0/32 ","grant-configured-consumable:1/0/2147483648","grant-configured-consumable:1/0/32/1"})
 Check(!ConfiguredConsumableGrantAction.TryParse(invalid,out _,out _,out _)&&!CombatTestEnvelope.IsTownAction(invalid),"consumable_canonical_rejection_"+invalid);
var manyConsumables=Enumerable.Range(1,ConfiguredConsumableGrantAction.MaximumSelections).Select(n=>consumableOption with{Action=ConfiguredConsumableGrantAction.ForSource(1,0,n)}).ToArray();
Check(Read(reply with{State=state with{Menu=bounded.Concat(manyConsumables).ToArray()}}),"both_independent_menu_budgets");
Check(!Read(reply with{State=state with{Menu=state.Menu.Concat(manyConsumables).Append(consumableOption with{Action=ConfiguredConsumableGrantAction.ForSource(1,0,999)}).ToArray()}}),"per_consumable_budget_not_borrowed_from_equipment");
Check(Read(reply with{Accepted=false,Saved=false,State=null,Code="combat_test_recovery_required"}),"matched_recovery_shape_preserved_for_controller");
Check(Read(reply with{State=null}),"accepted_null_preserved_for_controller_recovery_not_success");
Check(Read(reply with{Saved=false}),"accepted_unsaved_preserved_for_controller_recovery");
foreach(var value in new[]{"null","[]","true","{}"})Check(!CombatTestEnvelope.TryReply(new Packet(CombatTestOp.Reply,Encoding.UTF8.GetBytes(value)),out _),"non_reply_shape_"+value);
foreach(string key in JsonNode.Parse(WireJson.Encode(reply))!.AsObject().Select(p=>p.Key).ToArray())
{var json=JsonNode.Parse(WireJson.Encode(reply))!.AsObject();json.Remove(key);Check(!Json(json),"required_reply_field_"+key);}
foreach(string key in JsonNode.Parse(WireJson.Encode(state))!.AsObject().Select(p=>p.Key).ToArray())
{var json=JsonNode.Parse(WireJson.Encode(reply))!.AsObject();json["state"]!.AsObject().Remove(key);Check(!Json(json),"required_state_field_"+key);}
var raw=Encoding.UTF8.GetString(WireJson.Encode(reply));Check(!CombatTestEnvelope.TryReply(new Packet(CombatTestOp.Reply,Encoding.UTF8.GetBytes(raw[..^1]+",\"accepted\":true}")),out _),"duplicate_reply_field");
foreach(var invalid in new[]{state with{CharacterId=0},state with{Generation=0},state with{ActorRevision=0},state with{PlayerRevision=0},state with{Revision=-1},state with{Enabled=false},state with{PolicyId="ordinary"},state with{NpcKey="yesou"},state with{Map=204},state with{Level=61},state with{Hp=101},state with{Mana=1},state with{Stamina=1},state with{MenuToken=null!},state with{MenuToken=new string('2',32)},state with{MenuExpiresUnixMs=1},state with{Menu=null!},state with{Skills=null!},state with{Items=null!},state with{SkillPage=1},state with{SkillPageCount=0},state with{SkillCatalogSha256=null!},state with{LearnedSkillsSha256=""},state with{ItemCatalogSha256=""},state with{InventoryWeight=1001},state with{Menu=[null!]}})
 Check(!Read(reply with{State=invalid}),"invalid_state_bounds_or_null_"+checks);
var skill=new CombatTestSkillSnapshot{SkillId=35,Name="罗汉拳",Level=1,MaxLevel=20,ExecutionKind="test-proxy-single-impact",Classification="root"};
var learned=state with{LearnedSkillCount=1,Skills=[skill]};Check(Read(reply with{State=learned}),"one_real_protocol_skill_shape");
foreach(var invalid in new[]{learned with{Skills=[null!]},learned with{Skills=[skill with{Name=null!}]},learned with{Skills=[skill with{Level=21}]},learned with{Skills=[skill with{ExecutionKind=null!}]},learned with{Skills=[skill,skill]}})
 Check(!Read(reply with{State=invalid}),"invalid_skill_shape_"+checks);
var full=state with{LearnedSkillCount=1245,SkillPageCount=26,Skills=Enumerable.Range(1,48).Select(i=>skill with{SkillId=i}).ToArray()};Check(Read(reply with{State=full}),"48_wire_page_for_1245_catalog");
Check(Read(reply with{State=full with{SkillPage=25,Skills=Enumerable.Range(1201,45).Select(i=>skill with{SkillId=i}).ToArray()}}),"last_wire_page_has45");
Check(!Read(reply with{State=full with{SkillPage=25}}),"wrong_last_page_count_rejected");
var item=new CombatTestItemSnapshot{InstanceId=1,Generation=1,Name="测试装备",Quantity=1,MaximumStack=1,BagCell=0,SourceCatalogSha256=new string('d',64)};
Check(Read(reply with{State=state with{Items=[item]}}),"bounded_item_protocol");
foreach(var bad in new CombatTestItemSnapshot?[]{null,item with{Name=null!},item with{Quantity=2},item with{SourceCatalogSha256=""},item with{HpRestorePercent=101}})
 Check(!Read(reply with{State=state with{Items=[bad!]}}),"invalid_item_"+checks);
var monsters=Enumerable.Range(0,5).Select(i=>new CombatTestMonsterSnapshot{EntityId=105001+i,Generation=1,Revision=1,TemplateKey="source-template",SourceKey="sort"+i,Name="source-name",ModelResource="monster_10025",Level=1,Hp=50,MaxHp=50,Position=new(1,0,1)}).ToArray();
var combat=new CombatTestCombatSnapshot{Epoch=new string('3',32),RulesSha256=new string('4',64),SourceCatalogSha256=new string('5',64),GsMap=105,ClientMap=10008,ServerTimeMs=1000,Monsters=monsters};
var field=state with{Map=105,Combat=combat,Menu=[new("travel-return","回城",true),new("reset-monsters","重置",true)]};Check(Read(reply with{State=field}),"field_shape_with_five_server_monsters");
foreach(var bad in new[]{combat with{Epoch=null!},combat with{Monsters=[null!]},combat with{Monsters=[]},combat with{Events=[null!]},combat with{RulesSha256=""},combat with{ClientMap=10025}})
 Check(!Read(reply with{State=field with{Combat=bad}}),"invalid_combat_or_null_"+checks);
Check(Read(reply with{State=state with{Combat=combat with{GsMap=100,ClientMap=10025,Monsters=[]}}}),"returned_town_retains_history_but_no_monsters");
Check(!Read(reply with{State=field with{Combat=null}}),"field_requires_combat_snapshot");
Console.WriteLine("COMBAT_TEST_ENVELOPE_PASS "+checks);
