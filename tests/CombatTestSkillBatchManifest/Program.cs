using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.QA;
if(args.Length!=9)throw new ArgumentException("COVERAGE_INDEX COVERAGE_JSON ITEM_CATALOG WUDANG_MANIFEST QI_MANIFEST KUNLUN_PRIMARY_MANIFEST KUNLUN_ADVANCED_MANIFEST REMAINING_THREE_MANIFEST GENERIC131_MANIFEST");
byte[] index=File.ReadAllBytes(args[0]),coverage=File.ReadAllBytes(args[1]),items=File.ReadAllBytes(args[2]);
using var catalogue=JsonDocument.Parse(coverage);
var all=catalogue.RootElement.GetProperty("rows").EnumerateArray().ToArray();
var admitted=all.Where(x=>x.GetProperty("host").GetProperty("executableProxy").GetBoolean()).ToArray();
var checks=new List<string>();
void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks.Add(label);Console.WriteLine("PASS SKILL_BATCH_MANIFEST "+label);}
JsonObject Make(int[] ids,int[]? slots=null)
{
    var row=all.Single(x=>x.GetProperty("skillId").GetInt32()==ids[0]);var host=row.GetProperty("host");int weapon=host.GetProperty("preferredBatchWeaponType").GetInt32();
    var item=host.GetProperty("preferredItemIdentity");string action=weapon==2?"none":"equip";
    var skills=new JsonArray();string[] targets=["monster_10025","monster_10026","monster_10027"];
    for(int i=0;i<ids.Length;i++)skills.Add(new JsonObject{["skillId"]=ids[i],["level"]=1,["slotIndex"]=slots?[i]??i,["targetModel"]=targets[i],["presentation"]=ids[i]==35?"original35-restricted":ids[i]==36?"original36-restricted":ids[i]==39?"original39-white-impact":"receipt-watermark-only"});
    var routes=new JsonArray();string previousAnchor="";
    for(int i=0;i<ids.Length;i++)
    {
        string model=targets[i];if(ids[i]==27)model="monster_10027";
        ((JsonObject)skills[i]!)["targetModel"]=model;
        if(model=="monster_10027"&&previousAnchor!="monster_10026")routes.Add(new JsonObject{["beforeSkillId"]=ids[i],["anchorModel"]="monster_10026",["kind"]="transit"});
        routes.Add(new JsonObject{["beforeSkillId"]=ids[i],["anchorModel"]=model,["kind"]="approach"});previousAnchor=model;
    }
    var operations=new JsonArray("level-60","learn-all-skills","grant-equipment","grant-potions","travel-out");if(action!="none")operations.Add(action);
    foreach(var _ in ids)operations.Add("cast-skill");operations.Add("travel-return");
    return new JsonObject{["schema"]=CombatTestSkillBatchManifest.Schema,["coverageIndexSha256"]=CombatTestSkillBatchManifest.CoverageIndexIdentity,
        ["skillCatalogSha256"]=CombatTestSkillBatchManifest.WireCatalogIdentity,["rulesSha256"]=CombatTestSkillBatchManifest.RulesIdentity,["policyId"]=CombatTestSkillBatchManifest.RegisteredPolicy,
        ["oneActualAttempt"]=true,["routeSteps"]=routes,["skills"]=skills,["weaponTransition"]=new JsonObject{["action"]=action,["genre"]=0,["detail"]=action=="none"?0:weapon,["particular"]=action=="none"?0:item.GetProperty("particular").GetInt32(),["equipmentSlot"]=2},["orderedActions"]=operations};
}
byte[] Bytes(JsonObject input)=>Encoding.UTF8.GetBytes(input.ToJsonString());
CombatTestSkillBatchManifest Load(JsonObject input)=>CombatTestSkillBatchManifest.LoadBuffers(Bytes(input),index,coverage,items);
void Reject(string label,Action<JsonObject> change)
{
    var input=Make([24,25,27]);change(input);bool rejected=false;
    try{Load(input);}catch(InvalidDataException){rejected=true;}
    Check(rejected,label);
}
foreach(var row in admitted)
{
    int id=row.GetProperty("skillId").GetInt32();var input=Make([id]);var accepted=Load(input);accepted.VerifyFrozenInputs();
    Check(accepted.Skills.Count==1&&accepted.Skills[0].SkillId==id&&accepted.Skills[0].Level==1&&accepted.OneActualAttempt,"registered_proxy_admission_"+id);
}
var triple=Load(Make([24,25,27],[2,0,1]));Check(triple.OrderedActions.Count==10&&triple.Skills.Select(x=>x.SlotIndex).SequenceEqual([2,0,1]),"declared_slots_order_and_ten_actions");
Check(triple.Weapon.EffectiveWeaponType==3&&triple.Skills.Select(x=>x.Range).SequenceEqual([1.44f,1.44f,3.0f]),"original_source_weapon_and_range");
Reject("unknown_root_property",x=>x["url"]="https://invalid.example/code");
Reject("missing_root_property",x=>x.Remove("rulesSha256"));
Reject("unknown_skill_property",x=>x["skills"]![0]!["rpcPayload"]="arbitrary");
Reject("unknown_weapon_property",x=>x["weaponTransition"]!["path"]="../external");
Reject("unsupported_policy_cannot_be_enabled_by_manifest",x=>x["policyId"]="new-explicitly-implemented-policy");
Reject("wrong_wire_catalog_hash",x=>x["skillCatalogSha256"]="a579455b88e25ad6b0dad9de6f7ec9f524d56a08027f4038a770fc5e6ac625a0");
Reject("wrong_rules_hash",x=>x["rulesSha256"]=new string('0',64));
Reject("wrong_coverage_index_hash",x=>x["coverageIndexSha256"]=new string('1',64));
Reject("repeated_attempt_not_allowed",x=>x["oneActualAttempt"]=false);
Reject("string_true_not_boolean",x=>x["oneActualAttempt"]="true");
Reject("empty_skills",x=>x["skills"]=new JsonArray());
Reject("too_many_skills",x=>((JsonArray)x["skills"]!).Add(x["skills"]![0]!.DeepClone()));
Reject("duplicate_skill",x=>x["skills"]![1]!["skillId"]=24);
Reject("duplicate_slot",x=>x["skills"]![1]!["slotIndex"]=0);
Reject("duplicate_target",x=>x["skills"]![1]!["targetModel"]="monster_10025");
Reject("unregistered_target",x=>x["skills"]![0]!["targetModel"]="monster_10001");
Reject("target_cannot_be_resource_path",x=>x["skills"]![0]!["targetModel"]="res://assets/characters/monster_10025.gltf");
Reject("unregistered_skill",x=>x["skills"]![0]!["skillId"]=int.MaxValue);
Reject("derived_skill_not_independent_cast",x=>x["skills"]![0]!["skillId"]=160);
Reject("passive_skill_not_cast",x=>x["skills"]![0]!["skillId"]=21);
foreach(var code in all.Where(x=>!x.GetProperty("host").GetProperty("executableProxy").GetBoolean()).GroupBy(x=>x.GetProperty("host").GetProperty("unavailableCode").GetString()))
{int id=code.First().GetProperty("skillId").GetInt32();Reject("source_rejected_"+code.Key,x=>x["skills"]![0]!["skillId"]=id);}
Reject("level_zero",x=>x["skills"]![0]!["level"]=0);
Reject("level_two_not_in_level1_contract",x=>x["skills"]![0]!["level"]=2);
Reject("slot_outside_initial_three",x=>x["skills"]![0]!["slotIndex"]=3);
Reject("boolean_skill_not_integer",x=>x["skills"]![0]!["skillId"]=true);
Reject("fractional_skill_not_integer",x=>x["skills"]![0]!["skillId"]=24.5);
Reject("wrong_presentation",x=>x["skills"]![0]!["presentation"]="original35-restricted");
Reject("future_presentation_not_registered",x=>x["skills"]![0]!["presentation"]="new-explicitly-implemented-policy");
Reject("wrong_item_particular",x=>x["weaponTransition"]!["particular"]=99999);
Reject("wrong_equipment_slot",x=>x["weaponTransition"]!["equipmentSlot"]=3);
Reject("unknown_weapon_action",x=>x["weaponTransition"]!["action"]="generate");
Reject("incompatible_weapon",x=>{x["weaponTransition"]!["detail"]=0;x["weaponTransition"]!["particular"]=4219;});
Reject("none_cannot_hide_item_fields",x=>{x["weaponTransition"]!["action"]="none";((JsonArray)x["orderedActions"]!).RemoveAt(5);});
Reject("missing_action",x=>((JsonArray)x["orderedActions"]!).RemoveAt(5));
Reject("extra_action",x=>((JsonArray)x["orderedActions"]!).Add("cast-skill"));
Reject("reordered_action",x=>x["orderedActions"]![0]="travel-out");
void RejectRaw(string label,byte[] raw,byte[]? ix=null,byte[]? data=null,byte[]? item=null)
{bool rejected=false;try{CombatTestSkillBatchManifest.LoadBuffers(raw,ix??index,data??coverage,item??items);}catch(InvalidDataException){rejected=true;}Check(rejected,label);}
string good=Make([24]).ToJsonString();
// Historical review index is a rejection vector only; its paths are never followed.
byte[] legacyReviewIndex=Convert.FromBase64String("ewogICJzY2hlbWEiOiAiYWxsLXNraWxscy1jb3ZlcmFnZS1pbmRleC12MiIsCiAgInN0YXR1cyI6ICJTVEFUSUNfUkVBRFlfTk9UX0FMTF9TS0lMTFNfVEVTVEVEIiwKICAic3VwZXJzZWRlc1Jldmlld0luZGV4U2hhMjU2IjogImViODVhMGFmNzJhY2U5ZDgxYWQwNGJjMjQyZmQyOWJjOGI3ZGRiYTg2MWYzOWVkNTdjYzMxNDcxNDI3YmJhOTMiLAogICJsZWFybmVkUm93cyI6IDEyNDUsCiAgImFkbWl0dGVkUHJveHlSb3dzIjogMTM2LAogICJpbXBsZW1lbnRhdGlvblJlcXVpcmVkUm93cyI6IDExMDksCiAgInJlYWxMZXZlbDFQcm94eUV2aWRlbmNlU2tpbGxzIjogWwogICAgMzUsCiAgICAzNiwKICAgIDc4CiAgXSwKICAicHJlcGFyZWROb3RSdW5Ta2lsbHMiOiBbCiAgICAyNCwKICAgIDI1LAogICAgMjcKICBdLAogICJhbGxTa2lsbHNUZXN0ZWQiOiBmYWxzZSwKICAic291cmNlSW5wdXRzIjogMzEsCiAgIm5lZ2F0aXZlQ2FzZXMiOiAxOSwKICAibmV3U2RrU3RhcnRlZCI6IGZhbHNlLAogICJmaWxlcyI6IFsKICAgIHsKICAgICAgInBhdGgiOiAiQ09WRVJBR0UuY3N2IiwKICAgICAgImJ5dGVzIjogNDA3NDUxLAogICAgICAic2hhMjU2IjogIjkzNDM5NDVlZjQwNTRjYjdkNmI0OWVkNjI5NWUzM2VlYmQyMjc5YWUwYWY1ZTJhN2E1ZGVlNjI2MDY0ZDhhYjciCiAgICB9LAogICAgewogICAgICAicGF0aCI6ICJDT1ZFUkFHRS5qc29uIiwKICAgICAgImJ5dGVzIjogNjA0ODU2OCwKICAgICAgInNoYTI1NiI6ICJkM2QxYzA3MjQwMDIyZTY3YzVkN2QzYzJkMzZhNjkwOWY2ZDgxNzhhNzZkMTE0N2VhOTExMzliZjVmYWM4YjA5IgogICAgfSwKICAgIHsKICAgICAgInBhdGgiOiAiUkVBRE1FLm1kIiwKICAgICAgImJ5dGVzIjogODM0MiwKICAgICAgInNoYTI1NiI6ICI5NGJkZGFlYzIyNmNiOTQ3MjBiYzg4NzRjNWU5Zjg3OTI4NjQxM2UyMTZlYzQ2MmRmNTZmYzA3YjI3NjVmYjM5IgogICAgfSwKICAgIHsKICAgICAgInBhdGgiOiAiU09VUkNFX0JJTkRJTkdTLmpzb24iLAogICAgICAiYnl0ZXMiOiA2ODIzLAogICAgICAic2hhMjU2IjogIjU2ZmZkNDk0MTVjOWE5YjJkZDQ3MDQzNjllZGM4NmY2N2M4Y2UwMTcwNDI1MjdhZTk2Yjc3N2U5ZjAxN2I2N2QiCiAgICB9LAogICAgewogICAgICAicGF0aCI6ICJTVEFUSUNfQ0hFQ0suanNvbiIsCiAgICAgICJieXRlcyI6IDk0MSwKICAgICAgInNoYTI1NiI6ICIyYmJkNWMxNjA4MTc1ODM1MDFjYTUwMmY0NjA0N2RhMjI5MDNhYTQwYmY5OGU2YWZjNzY4MzUxMTRiYWNjZDVkIgogICAgfSwKICAgIHsKICAgICAgInBhdGgiOiAiU1VNTUFSWS5qc29uIiwKICAgICAgImJ5dGVzIjogMTU2MSwKICAgICAgInNoYTI1NiI6ICIxYjA2NjhiZWI4MjVlOTc5OGRlNTFlMjM2NzZiODQ4MWUyMGRlNzI3ZjQ5MzBmZjZhYTdkZTgzZGIwMjA4ZWYwIgogICAgfSwKICAgIHsKICAgICAgInBhdGgiOiAiYnVpbGRfY292ZXJhZ2UucHkiLAogICAgICAiYnl0ZXMiOiAxODg2NCwKICAgICAgInNoYTI1NiI6ICJhYmU0YzdkM2FkY2E0ZTYwNWI1YjZkODgzYjRjNGQ0YTQzNWJiYjg3Y2Q4NTI4ZjI5YTY0YWQ3MGViMzAxY2UzIgogICAgfSwKICAgIHsKICAgICAgInBhdGgiOiAiY2hlY2tfY292ZXJhZ2UucHkiLAogICAgICAiYnl0ZXMiOiA5NDY4LAogICAgICAic2hhMjU2IjogIjI3ZDJhZTc0OTZiNWMyOTNlZGJmNDAwNjg3ZDg0NjcyYmVkM2VlZDVlZTkwMDE5OTIwY2NlZTg1M2NiMzgxYzciCiAgICB9CiAgXQp9Cg==");
Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(legacyReviewIndex)).ToLowerInvariant()=="ccde969171208094f889890dc4fb12bfdb005c2050f7da8950842080b0baec36","legacy_review_index_vector_exact_identity");
RejectRaw("legacy_review_only_index_is_not_runtime_authority",Encoding.UTF8.GetBytes(good),ix:legacyReviewIndex);
RejectRaw("duplicate_root_property",Encoding.UTF8.GetBytes(good.Insert(1,"\"schema\":\"real-field-skill-batch-v1\",")));
RejectRaw("duplicate_nested_property",Encoding.UTF8.GetBytes(good.Replace("\"level\":1","\"level\":1,\"level\":1")));
RejectRaw("nonfinite_nan",Encoding.UTF8.GetBytes(good.Replace("\"level\":1","\"level\":NaN")));
RejectRaw("nonfinite_infinity",Encoding.UTF8.GetBytes(good.Replace("\"level\":1","\"level\":Infinity")));
RejectRaw("exponent_integer_rejected",Encoding.UTF8.GetBytes(good.Replace("\"level\":1","\"level\":1e0")));
RejectRaw("decimal_integer_rejected",Encoding.UTF8.GetBytes(good.Replace("\"level\":1","\"level\":1.0")));
RejectRaw("too_deep",Encoding.UTF8.GetBytes(new string('[',40)+"0"+new string(']',40)));
RejectRaw("oversize",new byte[CombatTestSkillBatchManifest.MaximumManifestBytes+1]);
RejectRaw("invalid_utf8",[0xff,0xfe,0x7b]);
RejectRaw("changed_index_bytes",Encoding.UTF8.GetBytes(good),index.Concat(new byte[]{32}).ToArray());
RejectRaw("changed_coverage_bytes",Encoding.UTF8.GetBytes(good),data:coverage.Concat(new byte[]{32}).ToArray());
RejectRaw("changed_item_catalog_bytes",Encoding.UTF8.GetBytes(good),item:items.Concat(new byte[]{32}).ToArray());
byte[] original=Encoding.UTF8.GetBytes(good);var isolated=CombatTestSkillBatchManifest.LoadBuffers(original,index,coverage,items);string identity=isolated.ManifestSha256;original[0]=0;isolated.VerifyFrozenInputs();Check(isolated.ManifestSha256==identity,"caller_mutation_cannot_change_admitted_buffer");
var noWeapon=Make([78]);noWeapon["skills"]![0]!["skillId"]=admitted.First(x=>x.GetProperty("weaponMask").GetInt32()==-1).GetProperty("skillId").GetInt32();
noWeapon["routeSteps"]![0]!["beforeSkillId"]=noWeapon["skills"]![0]!["skillId"]!.DeepClone();
noWeapon["weaponTransition"]=new JsonObject{["action"]="unequip",["genre"]=0,["detail"]=2,["particular"]=14219,["equipmentSlot"]=2};((JsonArray)noWeapon["orderedActions"]!).Insert(5,"unequip");
Check(Load(noWeapon).Weapon.EffectiveWeaponType==-1,"explicit_empty_slot_policy_only_with_exact_unequip");
void RejectSpecific(string label,JsonObject manifest)
{bool rejected=false;try{Load(manifest);}catch(InvalidDataException){rejected=true;}Check(rejected,label);}
var redundant=Make([78]);redundant["weaponTransition"]=new JsonObject{["action"]="equip",["genre"]=0,["detail"]=2,["particular"]=14219,["equipmentSlot"]=2};((JsonArray)redundant["orderedActions"]!).Insert(5,"equip");
RejectSpecific("default_equipped_sword_requires_no_transition",redundant);
var wrongUnequip=(JsonObject)noWeapon.DeepClone();wrongUnequip["weaponTransition"]!["particular"]=2219;RejectSpecific("unequip_exact_default_item_required",wrongUnequip);
var incompatibleUnequip=(JsonObject)noWeapon.DeepClone();incompatibleUnequip["skills"]![0]!["skillId"]=24;RejectSpecific("unequipped_slot_rejects_sabre_only_skill",incompatibleUnequip);
foreach(int id in new[]{35,36}){var changed=Make([id]);changed["skills"]![0]!["presentation"]=id==35?"original36-restricted":"original35-restricted";RejectSpecific("restricted_presentation_identity_"+id,changed);}
// Parser source admission and executable strategy admission are separate.
CombatTestSkillBatchStrategy.Require(triple);Check(true,"registered_three_sabre_strategy");
var pair=Make([24,27],[2,0]);pair["skills"]![1]!["targetModel"]="monster_10027";
var two=Load(pair);CombatTestSkillBatchStrategy.Require(two);Check(two.OrderedActions.Count==9,"registered_two_sabre_reordered_slots_strategy");
Check(two.RouteSteps.Select(s=>(s.BeforeSkillId,s.AnchorModel,s.Kind)).SequenceEqual(new[]{(24,"monster_10025","approach"),(27,"monster_10026","transit"),(27,"monster_10027","approach")})&&two.ExpectedBusinessMutations==12,"pair_explicit_three_saved_moves_and_nine_commands");
Check(triple.RouteSteps.Count==3&&triple.ExpectedBusinessMutations==13,"three_explicit_three_saved_moves_and_ten_commands");
foreach(var row in admitted.Where(x=>!CombatTestSkillBatchStrategy.RegisteredSkillIds.Contains(x.GetProperty("skillId").GetInt32())))
{
    int id=row.GetProperty("skillId").GetInt32();var parsed=Load(Make([id]));bool denied=false;
    try{CombatTestSkillBatchStrategy.Require(parsed);}catch(InvalidDataException){denied=true;}
    Check(denied,"unregistered_runtime_strategy_rejected_before_controller_"+id);
}
Check(CombatTestSkillBatchStrategy.RegisteredSkillIds.SequenceEqual(new[]{24,25,27,39,78,126,127,128,129,130,131,136,1020,1021,1024,1030,1062,1064,1065,2148,2314,2315,2343,2344,2345,2359,2360,2410,2411,2457,2458}),"runtime_finite_thirty_one_cohort_not_source136");
foreach(int id in CombatTestSkillBatchStrategy.SabreSkillIds)
{
    var single=Load(Make([id]));CombatTestSkillBatchStrategy.Require(single);
    Check(single.Weapon.EffectiveWeaponType==3&&single.Skills[0].WeaponMask==8&&single.Skills[0].Range>=1.4f,"finite_sabre_runtime_source_gate_"+id);
}
var newTriple=Load(Make([1062,1064,1065]));CombatTestSkillBatchStrategy.Require(newTriple);
Check(newTriple.Skills.Select(s=>s.Range).SequenceEqual(new[]{6f,3f,3f})&&newTriple.ExpectedBusinessMutations==13,"new_mingjiao_triple_actual_source_ranges_and_explicit_moves");
var swordThree=Load(Make([78,126,127]));CombatTestSkillBatchStrategy.Require(swordThree);
Check(CombatTestSkillBatchStrategy.IdentityFor(swordThree)==CombatTestSkillBatchStrategy.SwordIdentity&&swordThree.Weapon.Action=="none"&&swordThree.Weapon.EffectiveWeaponType==2&&
    swordThree.OrderedActions.Count==9&&swordThree.ExpectedBusinessMutations==12&&swordThree.RouteSteps.Count==3,"default_sword_three_none_nine_commands_three_routes");
foreach(var skill in swordThree.Skills)Check(skill.WeaponMask==4&&skill.Range==6f&&skill.Presentation=="receipt-watermark-only"&&skill.IconStatus=="ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN","default_sword_exact_source_and_icon_"+skill.SkillId);
var wenshu=Load(Make([39]));CombatTestSkillBatchStrategy.Require(wenshu);
Check(CombatTestSkillBatchStrategy.IdentityFor(wenshu)==CombatTestSkillBatchStrategy.WenshuIdentity&&wenshu.Weapon is{Action:"equip",Genre:0,Detail:0,Particular:4219,EffectiveWeaponType:0}&&
    wenshu.OrderedActions.Count==8&&wenshu.ExpectedBusinessMutations==9&&wenshu.RouteSteps.Count==1,"wenshu_glove_eight_commands_one_route");
Check(wenshu.Skills[0] is{SkillId:39,Level:1,WeaponMask:1,Range:.96f,TargetModel:"monster_10025",Presentation:"original39-white-impact",IconStatus:"ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN"},"wenshu_original_range096_and_exact_white_presentation");
void RejectStrategy(string label,JsonObject input)
{
    bool rejected=false;try{CombatTestSkillBatchStrategy.Require(Load(input));}catch(InvalidDataException){rejected=true;}
    Check(rejected,label);
}
var wenshuWrongPresentation=Make([39]);wenshuWrongPresentation["skills"]![0]!["presentation"]="receipt-watermark-only";RejectStrategy("wenshu_generic_presentation_rejected",wenshuWrongPresentation);
var wenshuGrey=Make([39]);wenshuGrey["skills"]![0]!["targetModel"]="monster_10026";wenshuGrey["routeSteps"]![0]!["anchorModel"]="monster_10026";RejectStrategy("wenshu_grey_impact_policy_rejected",wenshuGrey);
var wenshuTwo=Make([39,35]);RejectStrategy("wenshu_multi_skill_batch_rejected",wenshuTwo);
var swordEquip=Make([78]);swordEquip["weaponTransition"]!["action"]="equip";swordEquip["weaponTransition"]!["detail"]=2;swordEquip["weaponTransition"]!["particular"]=14219;((JsonArray)swordEquip["orderedActions"]!).Insert(5,"equip");RejectStrategy("sword_policy_requires_actual_none_transition",swordEquip);
var swordWenshuPresentation=Make([78]);swordWenshuPresentation["skills"]![0]!["presentation"]="original39-white-impact";RejectStrategy("sword_cannot_borrow_wenshu_presentation",swordWenshuPresentation);
var gloveOther=Make([35]);RejectStrategy("glove_policy_does_not_admit_other_glove_skills",gloveOther);
Check(Load(Make([2148])).Skills[0] is{IconStatus:"UNMAPPED_EXPLICIT_GENERIC_AND_TEXT",IconKey:""},"registered_unknown_icon_uses_only_explicit_generic_policy");
var wrongTarget=Make([24]);wrongTarget["skills"]![0]!["targetModel"]="monster_10026";bool deniedTarget=false;
try{CombatTestSkillBatchStrategy.Require(Load(wrongTarget));}catch(InvalidDataException){deniedTarget=true;}
Check(deniedTarget,"unregistered_runtime_target_binding_rejected_before_controller");
Reject("route_missing",x=>x.Remove("routeSteps"));
Reject("route_unknown_field",x=>x["routeSteps"]![0]!["coordinates"]=new JsonArray(0,0));
Reject("route_boolean_skill",x=>x["routeSteps"]![0]!["beforeSkillId"]=true);
Reject("route_fractional_skill",x=>x["routeSteps"]![0]!["beforeSkillId"]=24.5);
Reject("route_unknown_anchor",x=>x["routeSteps"]![0]!["anchorModel"]="monster_10001");
Reject("route_arbitrary_path",x=>x["routeSteps"]![0]!["anchorModel"]="res://anything");
Reject("route_unknown_kind",x=>x["routeSteps"]![0]!["kind"]="teleport");
Reject("route_empty",x=>x["routeSteps"]=new JsonArray());
Reject("route_missing_approach",x=>x["routeSteps"]![0]!["kind"]="transit");
Reject("route_wrong_skill_order",x=>x["routeSteps"]![0]!["beforeSkillId"]=27);
Reject("route_duplicate_step",x=>((JsonArray)x["routeSteps"]!).Insert(0,x["routeSteps"]![0]!.DeepClone()));
var skippedTransit=Make([24,27],[2,0]);((JsonArray)skippedTransit["routeSteps"]!).RemoveAt(1);bool routeDenied=false;
try{CombatTestSkillBatchStrategy.Require(Load(skippedTransit));}catch(InvalidDataException){routeDenied=true;}
Check(routeDenied,"pair_missing_registered_gray_transit_rejected_before_controller");
var wrongTransit=Make([24,27],[2,0]);wrongTransit["routeSteps"]![1]!["anchorModel"]="monster_10019";routeDenied=false;
try{CombatTestSkillBatchStrategy.Require(Load(wrongTransit));}catch(InvalidDataException){routeDenied=true;}
Check(routeDenied,"pair_unregistered_transit_anchor_rejected_before_controller");
var reversed=Make([27,24],[2,0]);reversed["skills"]![1]!["targetModel"]="monster_10025";reversed["routeSteps"]![2]!["anchorModel"]="monster_10025";bool reversedDenied=false;
try{CombatTestSkillBatchStrategy.Require(Load(reversed));}catch(InvalidDataException){reversedDenied=true;}
Check(reversedDenied,"descending_target_route_rejected_before_controller");
string temp=Path.Combine(Path.GetTempPath(),"skill-batch-manifest-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
try
{
    string[] paths=Enumerable.Range(0,4).Select(i=>Path.Combine(temp,i+".json")).ToArray();byte[][] fileBytes=[Encoding.UTF8.GetBytes(good),index,coverage,items];
    for(int i=0;i<4;i++)File.WriteAllBytes(paths[i],fileBytes[i]);
    var bound=CombatTestSkillBatchManifest.LoadFiles(paths[0],paths[1],paths[2],paths[3]);bound.VerifyFrozenInputs();
    Check(bound.Inputs.Select(x=>x.Bytes).SequenceEqual(fileBytes.Select(x=>x.Length)),"actual_file_buffers_bound_once");
    for(int i=0;i<4;i++)
    {
        byte[] changed=fileBytes[i].ToArray();changed[^2]^=1;File.WriteAllBytes(paths[i],changed);bool rejected=false;
        try{bound.VerifyFrozenInputs();}catch(InvalidDataException){rejected=true;}
        Check(rejected,"same_size_bound_file_mutation_rejected_"+i);File.WriteAllBytes(paths[i],fileBytes[i]);bound.VerifyFrozenInputs();
    }
    File.Delete(paths[0]);bool absent=false;try{bound.VerifyFrozenInputs();}catch(InvalidDataException){absent=true;}
    Check(absent,"bound_manifest_removed_is_fail_closed");
}
finally{Directory.Delete(temp,true);}
// The old finite15 implementation is preserved in a test-only class-name copy.
Check(BaselineFinite15Strategy.RegisteredSkillIds.SequenceEqual(new[]{24,25,27,39,78,126,127,1062,1064,1065,2148,2359,2360,2457,2458}),"baseline_finite15_exact_identity");
Check(BaselineFinite18Strategy.RegisteredSkillIds.Except(BaselineFinite15Strategy.RegisteredSkillIds).SequenceEqual(new[]{128,129,130})&&
    !BaselineFinite15Strategy.RegisteredSkillIds.Except(BaselineFinite18Strategy.RegisteredSkillIds).Any()&&
    BaselineFinite18Strategy.SabreSkillIds.SequenceEqual(BaselineFinite15Strategy.SabreSkillIds)&&
    BaselineFinite18Strategy.SwordSkillIds.SequenceEqual(new[]{78,126,127,128,129,130}),"finite18_adds_only_three_sword_roots");
foreach(int id in new[]{128,129,130})
{
    bool denied=false;try{BaselineFinite15Strategy.Require(Load(Make([id])));}catch(InvalidDataException e){denied=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
    Check(denied,"baseline_finite15_rejects_new_root_"+id);
}
string[] wudangKeys=["UI_Skill:wei_yang_jian_fa","UI_Skill:rou_yun_jian_fa","UI_Skill:lie_yan_jian_fa"];
foreach(int id in new[]{128,129,130})
{
    var parsed=Load(Make([id]));CombatTestSkillBatchStrategy.Require(parsed);var skill=parsed.Skills.Single();
    Check(skill.SkillId==id&&skill.Level==1&&skill.FactionId==13&&skill.RouteId==14&&skill.SourceMaxLevel==8&&skill.WeaponMask==4&&skill.Range==6f&&
        skill.Presentation=="receipt-watermark-only"&&skill.IconStatus=="ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN"&&skill.IconKey==wudangKeys[id-128]&&
        parsed.Weapon is{Action:"none",EffectiveWeaponType:2},"finite18_actual_source_sword_range_icon_"+id);
}
foreach(int child in new[]{252,253,254})
{
    var requested=Make([128]);requested["skills"]![0]!["skillId"]=child;requested["routeSteps"]![0]!["beforeSkillId"]=child;
    bool denied=false;try{Load(requested);}catch(InvalidDataException e){denied=e.Message=="skill_batch_manifest_unregistered_skill_level_slot_or_target";}
    Check(denied&&!CombatTestSkillBatchStrategy.RegisteredSkillIds.Contains(child),"derived_child_not_root_admitted_"+child);
}
foreach(int id in new[]{128,129,130})
{
    var requested=Make([id]);requested["weaponTransition"]=new JsonObject{["action"]="equip",["genre"]=0,["detail"]=3,["particular"]=2219,["equipmentSlot"]=2};
    ((JsonArray)requested["orderedActions"]!).Insert(5,"equip");RejectStrategy("new_sword_root_rejects_sabre_"+id,requested);
}
var actualWudang=CombatTestSkillBatchManifest.LoadFiles(args[3],args[0],args[1],args[2]);
Check(actualWudang.ManifestSha256=="ab0666585cc09f1588a63914d1fc0dde6a2e6ba211e1b212cf7592cbd1fae527","actual_wudang_manifest_exact_buffer_identity");
Check(actualWudang.Skills.Select(x=>(x.SkillId,x.Level,x.SlotIndex)).SequenceEqual(new[]{(128,1,0),(129,1,1),(130,1,2)}),"actual_wudang_manifest_exact_ids_levels_slots");
Check(actualWudang.Weapon is{Action:"none",Genre:0,Detail:0,Particular:0,EquipmentSlot:2,EffectiveWeaponType:2},"actual_wudang_manifest_default_sword_none");
Check(actualWudang.OrderedActions.SequenceEqual(new[]{"level-60","learn-all-skills","grant-equipment","grant-potions","travel-out","cast-skill","cast-skill","cast-skill","travel-return"})&&
    actualWudang.ExpectedBusinessMutations==12&&actualWudang.RouteSteps.SequenceEqual(new[]{new CombatTestBatchRouteStep(128,"monster_10025","approach"),new CombatTestBatchRouteStep(129,"monster_10026","approach"),new CombatTestBatchRouteStep(130,"monster_10027","approach")}),"actual_wudang_manifest_nine_commands_three_saved_routes");
Check(actualWudang.Skills.Select(x=>x.IconKey).SequenceEqual(wudangKeys)&&actualWudang.Skills.All(x=>x.WeaponMask==4&&x.Range==6f&&x.Presentation=="receipt-watermark-only"),"actual_wudang_manifest_source_range_and_dedicated_icons");
actualWudang.VerifyFrozenInputs();Check(true,"actual_wudang_manifest_all_four_buffers_remain_frozen");
bool oldTripleDenied=false;try{BaselineFinite15Strategy.Require(actualWudang);}catch(InvalidDataException e){oldTripleDenied=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
Check(oldTripleDenied,"actual_wudang_manifest_rejected_by_baseline_finite15");
BaselineFinite18Strategy.Require(actualWudang);Check(true,"actual_wudang_manifest_admitted_by_finite18");
// Finite21 adds exactly three source roots; old18 is compiled as an exact test-only copy.
Check(BaselineFinite18Strategy.RegisteredSkillIds.SequenceEqual(new[]{24,25,27,39,78,126,127,128,129,130,1062,1064,1065,2148,2359,2360,2457,2458}),"baseline_finite18_exact_identity");
Check(BaselineFinite21Strategy.RegisteredSkillIds.Except(BaselineFinite18Strategy.RegisteredSkillIds).SequenceEqual(new[]{136,2314,2315})&&
    !BaselineFinite18Strategy.RegisteredSkillIds.Except(BaselineFinite21Strategy.RegisteredSkillIds).Any()&&
    BaselineFinite21Strategy.SabreSkillIds.SequenceEqual(BaselineFinite18Strategy.SabreSkillIds)&&
    BaselineFinite21Strategy.SwordSkillIds.SequenceEqual(new[]{78,126,127,128,129,130,136,2314,2315}),"finite21_adds_only_three_qi_roots");
foreach(int id in new[]{136,2314,2315})
{
    bool denied=false;try{BaselineFinite18Strategy.Require(Load(Make([id])));}catch(InvalidDataException e){denied=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
    Check(denied,"baseline_finite18_rejects_qi_root_"+id);
}
int[] qiIds=[136,2314,2315];string[] qiKeys=["UI_Skill:zhi_yang_jian_qi","UI_Skill:Skill_59","UI_Skill:xuan_yin_jian_qi"];
foreach(int id in qiIds)
{
    var parsed=Load(Make([id]));CombatTestSkillBatchStrategy.Require(parsed);var skill=parsed.Skills.Single();int maxLevel=id==136?7:1;
    Check(skill.SkillId==id&&skill.Level==1&&skill.FactionId==13&&skill.RouteId==14&&skill.SourceMaxLevel==maxLevel&&skill.WeaponMask==4&&skill.Range==6f&&
        skill.Presentation=="receipt-watermark-only"&&skill.IconStatus=="ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN"&&skill.IconKey==qiKeys[Array.IndexOf(qiIds,id)]&&
        parsed.Weapon is{Action:"none",EffectiveWeaponType:2},"finite21_qi_source_range_icon_"+id);
}
foreach(int child in new[]{261,2317,2318,2319,2320})
{
    var requested=Make([136]);requested["skills"]![0]!["skillId"]=child;requested["routeSteps"]![0]!["beforeSkillId"]=child;
    bool denied=false;try{Load(requested);}catch(InvalidDataException e){denied=e.Message=="skill_batch_manifest_unregistered_skill_level_slot_or_target";}
    Check(denied&&!CombatTestSkillBatchStrategy.RegisteredSkillIds.Contains(child),"qi_child_not_root_admitted_"+child);
}
foreach(int id in new[]{2472,2473,2474,2475})RejectStrategy("qi_effect_proxy_not_runtime_admitted_"+id,Make([id]));
foreach(int id in qiIds)
{
    var requested=Make([id]);requested["weaponTransition"]=new JsonObject{["action"]="equip",["genre"]=0,["detail"]=3,["particular"]=2219,["equipmentSlot"]=2};
    ((JsonArray)requested["orderedActions"]!).Insert(5,"equip");RejectStrategy("qi_root_rejects_sabre_"+id,requested);
}
var actualQi=CombatTestSkillBatchManifest.LoadFiles(args[4],args[0],args[1],args[2]);
Check(actualQi.ManifestSha256=="b6630915f950d5693a239298b5923e803c6b9a0dc2e8054251811bf396f1266b","actual_qi_manifest_exact_buffer_identity");
Check(actualQi.Skills.Select(x=>(x.SkillId,x.Level,x.SlotIndex)).SequenceEqual(new[]{(136,1,0),(2314,1,1),(2315,1,2)}),"actual_qi_manifest_exact_ids_levels_slots");
Check(actualQi.Weapon is{Action:"none",Genre:0,Detail:0,Particular:0,EquipmentSlot:2,EffectiveWeaponType:2},"actual_qi_manifest_default_sword_none");
Check(actualQi.OrderedActions.SequenceEqual(new[]{"level-60","learn-all-skills","grant-equipment","grant-potions","travel-out","cast-skill","cast-skill","cast-skill","travel-return"})&&
    actualQi.ExpectedBusinessMutations==12&&actualQi.RouteSteps.SequenceEqual(new[]{new CombatTestBatchRouteStep(136,"monster_10025","approach"),new CombatTestBatchRouteStep(2314,"monster_10026","approach"),new CombatTestBatchRouteStep(2315,"monster_10027","approach")}),"actual_qi_manifest_nine_commands_three_saved_routes");
Check(actualQi.Skills.Select(x=>x.IconKey).SequenceEqual(qiKeys)&&actualQi.Skills.All(x=>x.WeaponMask==4&&x.Range==6f&&x.Presentation=="receipt-watermark-only"),"actual_qi_manifest_source_range_and_dedicated_icons");
actualQi.VerifyFrozenInputs();actualWudang.VerifyFrozenInputs();Check(true,"actual_qi_manifest_all_source_buffers_remain_frozen");
bool priorTripleDenied=false;try{BaselineFinite18Strategy.Require(actualQi);}catch(InvalidDataException e){priorTripleDenied=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
Check(priorTripleDenied,"actual_qi_manifest_rejected_by_baseline_finite18");
BaselineFinite21Strategy.Require(actualQi);Check(true,"actual_qi_manifest_admitted_by_finite21");
BaselineFinite21Strategy.Require(actualWudang);Check(true,"prior_wudang_manifest_retained_by_finite21");
// Finite27 adds six Kunlun source roots in two bounded three-skill manifests.
Check(BaselineFinite21Strategy.RegisteredSkillIds.SequenceEqual(new[]{24,25,27,39,78,126,127,128,129,130,136,1062,1064,1065,2148,2314,2315,2359,2360,2457,2458}),"baseline_finite21_exact_identity");
Check(BaselineFinite27Strategy.RegisteredSkillIds.Except(BaselineFinite21Strategy.RegisteredSkillIds).SequenceEqual(new[]{1020,1021,1024,2343,2344,2345})&&
    !BaselineFinite21Strategy.RegisteredSkillIds.Except(BaselineFinite27Strategy.RegisteredSkillIds).Any()&&
    BaselineFinite27Strategy.SabreSkillIds.SequenceEqual(BaselineFinite21Strategy.SabreSkillIds)&&
    BaselineFinite27Strategy.SwordSkillIds.SequenceEqual(new[]{78,126,127,128,129,130,136,1020,1021,1024,2314,2315,2343,2344,2345}),"finite27_adds_only_six_kunlun_roots");
foreach(int id in new[]{1020,1021,1024,2343,2344,2345})
{
    bool denied=false;try{BaselineFinite21Strategy.Require(Load(Make([id])));}catch(InvalidDataException e){denied=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
    Check(denied,"baseline_finite21_rejects_kunlun_root_"+id);
}
int[] kunlunIds=[1020,1021,1024,2343,2344,2345];int[] kunlunMaxLevels=[7,7,6,1,1,1];
string[] kunlunKeys=["UI_Skill:tian_lei_fu","UI_Skill:bing_feng_jue","UI_Skill:hong_lei_fu","UI_Skill:luo_lei","UI_Skill:xuan_feng","UI_Skill:feng_lei_zhou"];
foreach(int id in kunlunIds)
{
    var parsed=Load(Make([id]));CombatTestSkillBatchStrategy.Require(parsed);var skill=parsed.Skills.Single();int at=Array.IndexOf(kunlunIds,id);
    Check(skill.SkillId==id&&skill.Level==1&&skill.FactionId==22&&skill.RouteId==23&&skill.SourceMaxLevel==kunlunMaxLevels[at]&&skill.WeaponMask==4&&skill.Range==6f&&
        skill.Presentation=="receipt-watermark-only"&&skill.IconStatus=="ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN"&&skill.IconKey==kunlunKeys[at]&&
        parsed.Weapon is{Action:"none",EffectiveWeaponType:2},"finite27_kunlun_source_range_icon_"+id);
}
foreach(int child in new[]{1035,1036,1039,2346,2347,2348,2349})
{
    var requested=Make([1020]);requested["skills"]![0]!["skillId"]=child;requested["routeSteps"]![0]!["beforeSkillId"]=child;
    bool denied=false;try{Load(requested);}catch(InvalidDataException e){denied=e.Message=="skill_batch_manifest_unregistered_skill_level_slot_or_target";}
    Check(denied&&!CombatTestSkillBatchStrategy.RegisteredSkillIds.Contains(child),"kunlun_transitive_child_not_root_admitted_"+child);
}
foreach(int id in kunlunIds)
{
    var requested=Make([id]);requested["weaponTransition"]=new JsonObject{["action"]="equip",["genre"]=0,["detail"]=3,["particular"]=2219,["equipmentSlot"]=2};
    ((JsonArray)requested["orderedActions"]!).Insert(5,"equip");RejectStrategy("kunlun_root_rejects_sabre_"+id,requested);
}
var actualKunlunPrimary=CombatTestSkillBatchManifest.LoadFiles(args[5],args[0],args[1],args[2]);
Check(actualKunlunPrimary.ManifestSha256=="7f2010bd84323750d2011dc291a778fe08e5af656161c138beb578193cdd0b2f","actual_kunlun_primary_manifest_exact_buffer_identity");
Check(actualKunlunPrimary.Skills.Select(x=>(x.SkillId,x.Level,x.SlotIndex)).SequenceEqual(new[]{(1020,1,0),(1021,1,1),(1024,1,2)}),"actual_kunlun_primary_manifest_exact_ids_levels_slots");
Check(actualKunlunPrimary.Weapon is{Action:"none",Genre:0,Detail:0,Particular:0,EquipmentSlot:2,EffectiveWeaponType:2},"actual_kunlun_primary_manifest_default_sword_none");
Check(actualKunlunPrimary.OrderedActions.SequenceEqual(new[]{"level-60","learn-all-skills","grant-equipment","grant-potions","travel-out","cast-skill","cast-skill","cast-skill","travel-return"})&&
    actualKunlunPrimary.ExpectedBusinessMutations==12&&actualKunlunPrimary.RouteSteps.SequenceEqual(new[]{new CombatTestBatchRouteStep(1020,"monster_10025","approach"),new CombatTestBatchRouteStep(1021,"monster_10026","approach"),new CombatTestBatchRouteStep(1024,"monster_10027","approach")}),"actual_kunlun_primary_manifest_nine_commands_three_saved_routes");
Check(actualKunlunPrimary.Skills.Select(x=>x.IconKey).SequenceEqual(kunlunKeys.Take(3))&&actualKunlunPrimary.Skills.All(x=>x.WeaponMask==4&&x.Range==6f&&x.Presentation=="receipt-watermark-only"),"actual_kunlun_primary_manifest_source_range_and_dedicated_icons");
actualKunlunPrimary.VerifyFrozenInputs();Check(true,"actual_kunlun_primary_manifest_all_four_buffers_remain_frozen");
bool primaryDenied=false;try{BaselineFinite21Strategy.Require(actualKunlunPrimary);}catch(InvalidDataException e){primaryDenied=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
Check(primaryDenied,"actual_kunlun_primary_manifest_rejected_by_baseline_finite21");
BaselineFinite27Strategy.Require(actualKunlunPrimary);Check(true,"actual_kunlun_primary_manifest_admitted_by_finite27");
var actualKunlunAdvanced=CombatTestSkillBatchManifest.LoadFiles(args[6],args[0],args[1],args[2]);
Check(actualKunlunAdvanced.ManifestSha256=="3ba09a3fd5bef5159641538baf1f78104daeed2da0d6690f9622f74424f8b776","actual_kunlun_advanced_manifest_exact_buffer_identity");
Check(actualKunlunAdvanced.Skills.Select(x=>(x.SkillId,x.Level,x.SlotIndex)).SequenceEqual(new[]{(2343,1,0),(2344,1,1),(2345,1,2)}),"actual_kunlun_advanced_manifest_exact_ids_levels_slots");
Check(actualKunlunAdvanced.Weapon is{Action:"none",Genre:0,Detail:0,Particular:0,EquipmentSlot:2,EffectiveWeaponType:2},"actual_kunlun_advanced_manifest_default_sword_none");
Check(actualKunlunAdvanced.OrderedActions.SequenceEqual(new[]{"level-60","learn-all-skills","grant-equipment","grant-potions","travel-out","cast-skill","cast-skill","cast-skill","travel-return"})&&
    actualKunlunAdvanced.ExpectedBusinessMutations==12&&actualKunlunAdvanced.RouteSteps.SequenceEqual(new[]{new CombatTestBatchRouteStep(2343,"monster_10025","approach"),new CombatTestBatchRouteStep(2344,"monster_10026","approach"),new CombatTestBatchRouteStep(2345,"monster_10027","approach")}),"actual_kunlun_advanced_manifest_nine_commands_three_saved_routes");
Check(actualKunlunAdvanced.Skills.Select(x=>x.IconKey).SequenceEqual(kunlunKeys.Skip(3))&&actualKunlunAdvanced.Skills.All(x=>x.WeaponMask==4&&x.Range==6f&&x.Presentation=="receipt-watermark-only"),"actual_kunlun_advanced_manifest_source_range_and_dedicated_icons");
actualKunlunAdvanced.VerifyFrozenInputs();Check(true,"actual_kunlun_advanced_manifest_all_four_buffers_remain_frozen");
bool advancedDenied=false;try{BaselineFinite21Strategy.Require(actualKunlunAdvanced);}catch(InvalidDataException e){advancedDenied=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
Check(advancedDenied,"actual_kunlun_advanced_manifest_rejected_by_baseline_finite21");
BaselineFinite27Strategy.Require(actualKunlunAdvanced);Check(true,"actual_kunlun_advanced_manifest_admitted_by_finite27");
Check(actualKunlunPrimary.Inputs.Skip(1).SequenceEqual(actualKunlunAdvanced.Inputs.Skip(1))&&actualKunlunPrimary.Inputs.Skip(1).SequenceEqual(actualQi.Inputs.Skip(1))&&actualKunlunPrimary.Inputs.Skip(1).SequenceEqual(actualWudang.Inputs.Skip(1)),"four_actual_manifests_share_exact_three_source_buffers");
actualKunlunPrimary.VerifyFrozenInputs();actualKunlunAdvanced.VerifyFrozenInputs();actualQi.VerifyFrozenInputs();actualWudang.VerifyFrozenInputs();Check(true,"four_actual_manifest_buffers_unchanged_at_end");
BaselineFinite27Strategy.Require(actualQi);Check(true,"prior_qi_manifest_retained_by_finite27");
BaselineFinite27Strategy.Require(actualWudang);Check(true,"prior_wudang_manifest_retained_by_finite27");
// Finite31: three own-icon roots plus the explicitly unmapped single GS131 root.
Check(BaselineFinite27Strategy.RegisteredSkillIds.SequenceEqual(new[]{24,25,27,39,78,126,127,128,129,130,136,1020,1021,1024,1062,1064,1065,2148,2314,2315,2343,2344,2345,2359,2360,2457,2458}),"baseline_finite27_exact_identity");
Check(CombatTestSkillBatchStrategy.RegisteredSkillIds.Except(BaselineFinite27Strategy.RegisteredSkillIds).SequenceEqual(new[]{131,1030,2410,2411})&&
    !BaselineFinite27Strategy.RegisteredSkillIds.Except(CombatTestSkillBatchStrategy.RegisteredSkillIds).Any()&&
    CombatTestSkillBatchStrategy.SabreSkillIds.SequenceEqual(BaselineFinite27Strategy.SabreSkillIds)&&
    CombatTestSkillBatchStrategy.SwordSkillIds.SequenceEqual(new[]{78,126,127,128,129,130,131,136,1020,1021,1024,1030,2314,2315,2343,2344,2345,2410,2411}),"finite31_adds_only_four_remaining_sword_roots");
foreach(int id in new[]{131,1030,2410,2411})
{
    bool denied=false;try{BaselineFinite27Strategy.Require(Load(Make([id])));}catch(InvalidDataException e){denied=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
    Check(denied,"baseline_finite27_rejects_remaining_root_"+id);
}
int[] remainingIds=[1030,2410,2411,131];int[] remainingFactions=[22,7,7,13];int[] remainingRoutes=[23,8,8,14];int[] remainingMaxLevels=[8,1,1,8];
string[] remainingKeys=["UI_Skill:wan_lei_sui_xing_fu","UI_Skill:bi_qiu_jian_fa","UI_Skill:pu_ti_zheng_guo_jian",""];
foreach(int id in remainingIds)
{
    var parsed=Load(Make([id]));CombatTestSkillBatchStrategy.Require(parsed);var skill=parsed.Skills.Single();int at=Array.IndexOf(remainingIds,id);
    Check(skill.SkillId==id&&skill.Level==1&&skill.FactionId==remainingFactions[at]&&skill.RouteId==remainingRoutes[at]&&skill.SourceMaxLevel==remainingMaxLevels[at]&&skill.WeaponMask==4&&skill.Range==6f&&
        skill.Presentation=="receipt-watermark-only"&&skill.IconStatus==(id==131?"UNMAPPED_EXPLICIT_GENERIC_AND_TEXT":"ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN")&&skill.IconKey==remainingKeys[at]&&
        parsed.Weapon is{Action:"none",EffectiveWeaponType:2},"finite31_remaining_source_range_icon_"+id);
}
foreach(int child in new[]{255,1045,1051,2412,2413,2414})
{
    var requested=Make([1030]);requested["skills"]![0]!["skillId"]=child;requested["routeSteps"]![0]!["beforeSkillId"]=child;
    bool denied=false;try{Load(requested);}catch(InvalidDataException e){denied=e.Message=="skill_batch_manifest_unregistered_skill_level_slot_or_target";}
    Check(denied&&!CombatTestSkillBatchStrategy.RegisteredSkillIds.Contains(child),"remaining_transitive_child_not_root_admitted_"+child);
}
foreach(int id in remainingIds)
{
    var requested=Make([id]);requested["weaponTransition"]=new JsonObject{["action"]="equip",["genre"]=0,["detail"]=3,["particular"]=2219,["equipmentSlot"]=2};
    ((JsonArray)requested["orderedActions"]!).Insert(5,"equip");RejectStrategy("remaining_root_rejects_sabre_"+id,requested);
}
RejectStrategy("generic131_cannot_join_other_sword_root",Make([131,1030]));
// Test-only record perturbation exercises strategy gates after the real parser.
// This private-constructor seam never grants runtime admission or writes inputs.
void RejectPerturbedSkill(string label,int id,Func<CombatTestBatchSkill,CombatTestBatchSkill> change)
{
    var parsed=Load(Make([id]));var ctor=typeof(CombatTestSkillBatchManifest).GetConstructors(System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Single();
    var altered=(CombatTestSkillBatchManifest)ctor.Invoke(new object?[]{new[]{Bytes(Make([id])),index,coverage,items},null,new[]{change(parsed.Skills.Single())},parsed.OrderedActions.ToArray(),parsed.Weapon,parsed.RouteSteps.ToArray()});
    bool rejected=false;try{CombatTestSkillBatchStrategy.Require(altered);}catch(InvalidDataException e){rejected=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
    Check(rejected,label);
}
RejectPerturbedSkill("generic131_rejects_borrowed_original_icon",131,x=>x with{IconStatus="ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN",IconKey="UI_Skill:tian_lei_fu"});
RejectPerturbedSkill("generic131_rejects_nonempty_generic_key",131,x=>x with{IconKey="UI_Skill:wan_lei_sui_xing_fu"});
RejectPerturbedSkill("generic131_rejects_unknown_icon_status",131,x=>x with{IconStatus="UNMAPPED"});
foreach(int id in new[]{1030,2410,2411})
{
    RejectPerturbedSkill("own_icon_root_rejects_generic_"+id,id,x=>x with{IconStatus="UNMAPPED_EXPLICIT_GENERIC_AND_TEXT",IconKey=""});
}
foreach(int id in new[]{1030,2410,2411})
{
    RejectPerturbedSkill("own_icon_root_rejects_empty_mapped_key_"+id,id,x=>x with{IconKey=""});
}
var actualRemainingThree=CombatTestSkillBatchManifest.LoadFiles(args[7],args[0],args[1],args[2]);
Check(actualRemainingThree.ManifestSha256=="25a66a2eec4ae46ba536d8604761b5a781f04a2a79aad3a3469f049dfde53624","actual_remaining_three_manifest_exact_buffer_identity");
Check(actualRemainingThree.Skills.Select(x=>(x.SkillId,x.Level,x.SlotIndex)).SequenceEqual(new[]{(1030,1,0),(2410,1,1),(2411,1,2)}),"actual_remaining_three_manifest_exact_ids_levels_slots");
Check(actualRemainingThree.Weapon is{Action:"none",Genre:0,Detail:0,Particular:0,EquipmentSlot:2,EffectiveWeaponType:2},"actual_remaining_three_manifest_default_sword_none");
Check(actualRemainingThree.OrderedActions.SequenceEqual(new[]{"level-60","learn-all-skills","grant-equipment","grant-potions","travel-out","cast-skill","cast-skill","cast-skill","travel-return"})&&actualRemainingThree.ExpectedBusinessMutations==12&&actualRemainingThree.RouteSteps.SequenceEqual(new[]{new CombatTestBatchRouteStep(1030,"monster_10025","approach"),new CombatTestBatchRouteStep(2410,"monster_10026","approach"),new CombatTestBatchRouteStep(2411,"monster_10027","approach")}),"actual_remaining_three_manifest_declared_commands_and_saved_routes");
Check(actualRemainingThree.Skills.Select(x=>x.IconKey).SequenceEqual(remainingKeys.Take(3))&&actualRemainingThree.Skills.All(x=>x.WeaponMask==4&&x.Range==6f&&x.Presentation=="receipt-watermark-only"),"actual_remaining_three_manifest_source_range_and_explicit_icon_policy");
actualRemainingThree.VerifyFrozenInputs();Check(true,"actual_remaining_three_manifest_all_four_buffers_remain_frozen");
bool threeDenied=false;try{BaselineFinite27Strategy.Require(actualRemainingThree);}catch(InvalidDataException e){threeDenied=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
Check(threeDenied,"actual_remaining_three_manifest_rejected_by_baseline_finite27");
CombatTestSkillBatchStrategy.Require(actualRemainingThree);Check(true,"actual_remaining_three_manifest_admitted_by_finite31");
var actualGeneric131=CombatTestSkillBatchManifest.LoadFiles(args[8],args[0],args[1],args[2]);
Check(actualGeneric131.ManifestSha256=="dbf37b900e51ed8e6b6acaf20d5af33faa7a618922e7bd69f580b41d932acb5f","actual_remaining_single_manifest_exact_buffer_identity");
Check(actualGeneric131.Skills.Select(x=>(x.SkillId,x.Level,x.SlotIndex)).SequenceEqual(new[]{(131,1,0)}),"actual_remaining_single_manifest_exact_ids_levels_slots");
Check(actualGeneric131.Weapon is{Action:"none",Genre:0,Detail:0,Particular:0,EquipmentSlot:2,EffectiveWeaponType:2},"actual_remaining_single_manifest_default_sword_none");
Check(actualGeneric131.OrderedActions.SequenceEqual(new[]{"level-60","learn-all-skills","grant-equipment","grant-potions","travel-out","cast-skill","travel-return"})&&actualGeneric131.ExpectedBusinessMutations==8&&actualGeneric131.RouteSteps.SequenceEqual(new[]{new CombatTestBatchRouteStep(131,"monster_10025","approach")}),"actual_remaining_single_manifest_declared_commands_and_saved_routes");
Check(actualGeneric131.Skills.Select(x=>x.IconKey).SequenceEqual(remainingKeys.Skip(3))&&actualGeneric131.Skills.All(x=>x.WeaponMask==4&&x.Range==6f&&x.Presentation=="receipt-watermark-only"),"actual_remaining_single_manifest_source_range_and_explicit_icon_policy");
actualGeneric131.VerifyFrozenInputs();Check(true,"actual_remaining_single_manifest_all_four_buffers_remain_frozen");
bool singleDenied=false;try{BaselineFinite27Strategy.Require(actualGeneric131);}catch(InvalidDataException e){singleDenied=e.Message=="skill_batch_strategy_skill_target_or_presentation_not_registered";}
Check(singleDenied,"actual_remaining_single_manifest_rejected_by_baseline_finite27");
CombatTestSkillBatchStrategy.Require(actualGeneric131);Check(true,"actual_remaining_single_manifest_admitted_by_finite31");
Check(actualGeneric131.OrderedActions.Count==7&&actualGeneric131.OrderedActions[5]=="cast-skill"&&actualGeneric131.OrderedActions[6]=="travel-return"&&actualGeneric131.RouteSteps.Count==1&&actualGeneric131.ExpectedBusinessMutations==8,"single131_exact_seven_commands_one_saved_move");
Check(actualGeneric131.Skills.Single() is{SkillId:131,IconStatus:"UNMAPPED_EXPLICIT_GENERIC_AND_TEXT",IconKey:"",TargetModel:"monster_10025"},"single131_same_source_id_explicit_generic_not_dedicated_icon");
var sixActualManifests=new[]{actualWudang,actualQi,actualKunlunPrimary,actualKunlunAdvanced,actualRemainingThree,actualGeneric131};
Check(sixActualManifests.All(x=>x.Inputs.Skip(1).SequenceEqual(actualQi.Inputs.Skip(1))),"six_actual_manifests_share_exact_three_source_buffers");
foreach(var manifest in sixActualManifests)manifest.VerifyFrozenInputs();Check(true,"six_actual_manifest_buffers_unchanged_at_end");
Check(sixActualManifests.Select(x=>x.ManifestSha256).Distinct().Count()==6,"six_actual_manifests_have_distinct_exact_buffers");
foreach(var manifest in new[]{actualWudang,actualQi,actualKunlunPrimary,actualKunlunAdvanced})CombatTestSkillBatchStrategy.Require(manifest);Check(true,"prior_four_manifests_retained_by_finite31");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks=checks.Count,assertions=checks,registeredProxyRows=136,runtimeSupportedSkillIds=CombatTestSkillBatchStrategy.RegisteredSkillIds,syntheticManifestInputs=true,actualManifestInputs=actualQi.Inputs,actualManifestSha256=actualQi.ManifestSha256,priorActualManifestInputs=actualWudang.Inputs,priorActualManifestSha256=actualWudang.ManifestSha256,newManifestInputs=new[]{actualKunlunPrimary.Inputs,actualKunlunAdvanced.Inputs},newManifestSha256=new[]{actualKunlunPrimary.ManifestSha256,actualKunlunAdvanced.ManifestSha256},remainingManifestInputs=new[]{actualRemainingThree.Inputs,actualGeneric131.Inputs},remainingManifestSha256=new[]{actualRemainingThree.ManifestSha256,actualGeneric131.ManifestSha256},businessMutationApiPresent=false,realHost=false,realUi=false,policy=CombatTestSkillBatchManifest.RegisteredPolicy}));
