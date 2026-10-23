using Jianxia2.Client.Business;
using Jianxia2.Shared;
using System.Text.Json;
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
CombatTestItemSnapshot Item(int detail=3,int particular=53,string name="戒刀") => new()
{
 InstanceId=1,Generation=1,Genre=0,Detail=detail,Particular=particular,Name=name,Quantity=1,MaximumStack=1,
 Weight=30,RequiredLevel=1,BagCell=-1,EquipmentSlot=2,AllowedEquipmentSlot=2,WeaponType=detail,
 SourceCatalogSha256=CombatTestEquipmentAppearance.WeaponSourceSha256,CanUnequip=true
};
var binding=new CombatTestEquipmentBinding(1,1,1,1,"session-one","map-one",100,10025);
CombatTestState State(CombatTestItemSnapshot? item,long revision=1) => new()
{
 Enabled=true,CharacterId=1,Generation=1,Revision=revision,ActorRevision=revision,PlayerRevision=revision,Map=100,
 EquippedWeaponType=item?.WeaponType??-1,InventoryFreeCells=64,Items=item is null?[]:[item]
};
var p=new CombatTestEquipmentProjection();
Check(p.Bind(binding),"town_binding");
Check(!p.TryApply(binding,State(Item()),false),"unsaved_rejected");
Check(p.Frame is null,"unsaved_no_projection");
Check(!p.TryApply(binding,State(Item()) with{Enabled=false},true),"disabled_policy_rejected");
Check(!p.TryApply(binding,State(Item()) with{PolicyId="unrelated-policy"},true),"foreign_policy_rejected");
Check(p.TryApply(binding,State(Item()),true),"blade_saved_projection");
Check(p.Frame!.Weapon==CombatTestEquipmentAppearance.Blade,"blade_exact_gs_to_unity_binding");
Check(p.Frame.Weapon!.HandType==2&&p.Frame.Weapon.Model==3009&&p.Frame.Weapon.Resource=="wea_knife_5","blade_original_hand_model");
Check(CombatTestEquipmentAppearance.DisplayName(Item()).Contains("外观测试"),"label_separate_from_source_name");
Check(Item().Name=="戒刀","source_name_unmodified");
Check(p.TryApply(binding,State(Item()),true),"identical_snapshot_idempotent");
Check(!p.TryApply(binding,State(Item(8,86,"锡杖")),true),"same_revision_conflict_rejected");
Check(p.Frame!.Weapon==CombatTestEquipmentAppearance.Blade,"conflict_preserves_admitted_state");
Check(p.TryApply(binding,State(Item(8,86,"锡杖"),2),true),"staff_switch_new_revision");
Check(p.Frame!.Weapon==CombatTestEquipmentAppearance.Staff&&p.Frame.Weapon.Model==4229,"staff_original_model4229");
Check(!p.TryApply(binding,State(Item(),1),true),"older_reply_rejected");
Check(!p.TryApply(binding with{Session="old"},State(Item(),3),true),"old_session_rejected");
Check(!p.TryApply(binding with{View=2},State(Item(),3),true),"different_view_rejected");
Check(!p.TryApply(binding with{MapEpoch="old"},State(Item(),3),true),"old_map_epoch_rejected");
Check(!p.TryApply(binding,State(Item(),3) with{CharacterId=2},true),"wrong_character_rejected");
Check(!p.TryApply(binding,State(Item(),3) with{Generation=2},true),"wrong_character_generation_rejected");
Check(!p.TryApply(binding,State(Item(),3) with{EquippedWeaponType=8},true),"weapon_type_disagreement_rejected");
Check(p.TryApply(binding,State(Item(8,999999,"unmapped"),3),true),"unknown_staff_admitted_without_substitution");
Check(p.Frame!.Weapon is null&&p.Frame.Diagnostic.StartsWith("unmapped_weapon:"),"unknown_staff_clears_visual");
Check(CombatTestEquipmentAppearance.Find(Item(3,2219,"伏魔金刚之战意刀"))==CombatTestEquipmentAppearance.OriginalBlade,"original_high_blade_explicit_source_bridge");
Check(CombatTestEquipmentAppearance.Find(Item(8,3219,"传经法师之禅静杖"))==CombatTestEquipmentAppearance.OriginalStaff,"original_high_staff_explicit_source_bridge");
Check(CombatTestEquipmentAppearance.Find(Item(2,14219,"无我道人之四象法剑"))==CombatTestEquipmentAppearance.OriginalSword,"default_high_sword_explicit_source_bridge");
Check(CombatTestEquipmentAppearance.DisplayName(Item(2,14219,"无我道人之四象法剑"))=="无我道人之四象法剑","normal_item_name_no_test_suffix");
Check(CombatTestEquipmentAppearance.Find(Item() with{SourceCatalogSha256=new string('0',64)}) is null,"wrong_source_not_mapped");
Check(CombatTestEquipmentAppearance.Find(Item() with{Name="fake"}) is null,"wrong_source_name_not_mapped");
Check(CombatTestEquipmentAppearance.Find(Item() with{Quantity=2}) is null,"stack_not_mapped");
Check(CombatTestEquipmentAppearance.Find(Item() with{AllowedEquipmentSlot=1}) is null,"wrong_allowed_slot_not_mapped");
Check(p.TryApply(binding,State(null,4),true)&&p.Frame!.Weapon is null&&p.Frame.Equipped.Count==0,"unequip_restores_unarmed");
var clothing=Item(100,13,"蓝鲸皮甲") with{EquipmentSlot=1,AllowedEquipmentSlot=1,WeaponType=-1};
Check(p.TryApply(binding,State(null,5) with{Items=[clothing]},true),"unknown_clothing_admitted");
Check(p.Frame!.Diagnostic.Contains("unmapped_clothing_using_base"),"unknown_clothing_base_fallback_explicit");
Check(!p.TryApply(binding,State(Item(),6) with{Items=[Item(),Item() with{InstanceId=2}]},true),"duplicate_weapon_slot_rejected");
Check(p.Bind(binding with{Session="session-two",View=2}),"reconnect_new_binding");
Check(p.Frame is null,"reconnect_clears_old_equipment");
Check(!p.TryApply(binding,State(Item(),7),true),"late_old_reply_after_reconnect_rejected");
var field=binding with{Session="field",View=3,MapEpoch="field-map",GsMap=105,ClientMap=10008};
Check(p.Bind(field),"field_binding");
Check(p.TryApply(field,State(Item(),1) with{Map=105},true),"field_restores_equipped_snapshot");
p.Retire();Check(p.Frame is null&&!p.TryApply(field,State(Item(),2) with{Map=105},true),"retired_no_resurrection");
Check(!p.Bind(binding with{GsMap=204,ClientMap=10011}),"outside_test_scope_rejected");
var originalArmor=clothing with{SourceCatalogSha256=CombatTestClothingAppearance.SourceSha256};
Check(CombatTestClothingAppearance.Find(originalArmor)==CombatTestClothingAppearance.BlueWhale,"full_table_exact_blue_whale_join");
Check(CombatTestClothingAppearance.Find(originalArmor with{Particular=14}) is null,"no_neighbor_armor_guess");
Check(CombatTestClothingAppearance.Find(originalArmor with{SourceCatalogSha256=new string('0',64)}) is null,"wrong_armor_source_rejected");
Check(CombatTestClothingAppearance.Find(originalArmor with{Quantity=2}) is null,"stacked_armor_rejected");
Check(p.Bind(binding),"armor_bind_current_owner");
Check(p.TryApply(binding,State(null,8) with{Items=[originalArmor]},true)&&p.Frame!.UpperBody==CombatTestClothingAppearance.BlueWhale,"saved_full_table_armor_projection");
Check(p.TryApply(binding,State(null,9),true)&&p.Frame!.UpperBody is null,"saved_armor_unequip_projection");
// The source-only configured batch must not acquire an original or NEW alias by name.
foreach(var tuple in new[]{(5,10003,"水火棍"),(14,10002,"匕首02")})
{
 var projection=new CombatTestEquipmentProjection();Check(projection.Bind(binding),"source-only bind");
 Check(projection.TryApply(binding,State(Item(),1),true)&&projection.Frame!.Weapon is not null,"known model first");
 var source=Item(tuple.Item1,tuple.Item2,tuple.Item3);
 Check(CombatTestEquipmentAppearance.Find(source) is null,"source visualMapping remains unknown");
 Check(projection.TryApply(binding,State(source,2),true),"saved source-only equipped snapshot accepted");
 Check(projection.Frame!.Weapon is null&&projection.Frame.Equipped.Single().WeaponType==tuple.Item1&&projection.Frame.Diagnostic.StartsWith("unmapped_weapon:"),"clear old model but preserve equipped source type");
 Check(CombatTestEquipmentAppearance.LocomotionItem(projection.Frame.Weapon)==0,"NEW presentation degrades to unarmed animation, not gameplay");
 Check(projection.TryApply(binding,State(null,3),true)&&projection.Frame.Equipped.Count==0,"source-only unequip remains separate state");
}
// Independent fallback metadata never becomes an original GS/Unity mapping.
var fallback=CombatTestEquipmentAppearance.FallbackDisplay(Item(5,10003,"水火棍"))!;
Check(fallback is not null&&fallback.Profile.Resource=="wea_stick_4"&&fallback.SourceWeaponType==5,"NEW stick descriptor");
Check(CombatTestEquipmentAppearance.FallbackDisplay(Item(14,10002,"匕首02")) is{Profile.HandType:3},"NEW dagger two hands");
Check(CombatTestEquipmentAppearance.FallbackDisplay(Item(5,29,"水火棍")) is null,"mapped original wins");
Check(CombatTestEquipmentAppearance.FallbackDisplay(Item(5,29,"伪造名字")) is null,"known tuple malformed name cannot bypass mapping as fallback");
Check(CombatTestEquipmentAppearance.FallbackDisplay(Item(5,27,"侠少棍")) is null,"existing explicit alias wins");
Check(CombatTestEquipmentAppearance.FallbackDisplay(Item(3,99999,"unknown")) is null,"unconfigured type has no invented display");
Check(CombatTestEquipmentAppearance.FallbackDisplay(Item(5,10003,"水火棍") with{WeaponType=14}) is null,"wear type mismatch");
Check(CombatTestEquipmentAppearance.FallbackDisplay(Item(5,10003,"水火棍") with{SourceCatalogSha256=new string('0',64)}) is null,"wrong source hash no display");
Check(CombatTestEquipmentAppearance.Find(Item(5,10003,"水火棍")) is null,"fallback never changes source visual lookup");
Check(CombatTestEquipmentAppearance.FallbackMotionClass(fallback!,5,1)==6,"NEW motion selected by source type policy");
Check(!CombatTestEquipmentAppearance.RegisteredFallback(fallback! with{Profile=fallback.Profile with{Resource="../bad"}},5),"forged descriptor cannot load arbitrary resource");
Check(!CombatTestEquipmentAppearance.RegisteredFallback(fallback!,14),"descriptor cannot change source wear type");
void RejectFallback(Action action,string label){try{action();}catch(Exception e)when(e is InvalidDataException or System.Text.Json.JsonException or InvalidOperationException){checks++;return;}throw new Exception("NOT REJECTED "+label);}
RejectFallback(()=>CombatTestEquipmentAppearance.FallbackMotionClass(fallback!,5,2),"female has no male fallback");
using var fallbackResource=typeof(CombatTestEquipmentDisplayFallbacks).Assembly.GetManifestResourceStream("CombatTestEquipment.DisplayFallbacks")!;using var fallbackBytes=new MemoryStream();fallbackResource.CopyTo(fallbackBytes);byte[] original=fallbackBytes.ToArray();
byte[] ChangeFallback(Action<System.Text.Json.Nodes.JsonObject> action){var root=System.Text.Json.Nodes.JsonNode.Parse(original)!.AsObject();action(root);return JsonSerializer.SerializeToUtf8Bytes(root);}
var parsed=CombatTestEquipmentDisplayFallbacks.Parse(original,CombatTestEquipmentDisplayFallbacks.Catalog.Sha256);
Check(parsed.Displays.Count==2&&parsed.Motions.Count==2,"actual immutable configuration");
RejectFallback(()=>CombatTestEquipmentDisplayFallbacks.Parse(original,new string('0',64)),"hash mismatch");
RejectFallback(()=>CombatTestEquipmentDisplayFallbacks.Parse(ChangeFallback(j=>j["extra"]=1)),"unknown config field");
RejectFallback(()=>CombatTestEquipmentDisplayFallbacks.Parse(ChangeFallback(j=>j.Remove("sourceVisualMapping"))),"required null mapping field");
RejectFallback(()=>CombatTestEquipmentDisplayFallbacks.Parse(ChangeFallback(j=>j["sourceVisualMapping"]=1009)),"cannot claim original visual mapping");
RejectFallback(()=>CombatTestEquipmentDisplayFallbacks.Parse(ChangeFallback(j=>j["displays"]!.AsArray().Add(j["displays"]![0]!.DeepClone()))),"duplicate type");
RejectFallback(()=>CombatTestEquipmentDisplayFallbacks.Parse(ChangeFallback(j=>j["motions"]!.AsArray().RemoveAt(0))),"missing motion policy");
RejectFallback(()=>CombatTestEquipmentDisplayFallbacks.Parse(ChangeFallback(j=>j["displays"]![0]!["resource"]="../wea_stick_4")),"arbitrary resource path");
RejectFallback(()=>CombatTestEquipmentDisplayFallbacks.Parse(System.Text.Encoding.UTF8.GetBytes("{\"schemaVersion\":1,\"schemaVersion\":1}")),"duplicate property");
RejectFallback(()=>CombatTestEquipmentDisplayFallbacks.Read(new MemoryStream(new byte[65537])),"bounded resource read");
RejectFallback(()=>CombatTestEquipmentAppearance.ValidateDisplayFallbacks(CombatTestEquipmentDisplayFallbacks.Parse(ChangeFallback(j=>j["displays"]![0]!["resource"]="wea_unknown"))),"wrong resource evidence not another fallback");
RejectFallback(()=>CombatTestEquipmentAppearance.ValidateDisplayFallbacks(CombatTestEquipmentDisplayFallbacks.Parse(ChangeFallback(j=>j["motions"]![0]!["thirdClass"]=15))),"motion cannot borrow wrong weapon class");
Check(CombatTestEquipmentAppearance.Description(Item(5,10003,"水火棍")).Contains("NEW")&&CombatTestEquipmentAppearance.Description(Item(5,10003,"水火棍")).Contains("未知"),"honest fallback description");
var fp=new CombatTestEquipmentProjection();fp.Bind(binding);Check(fp.TryApply(binding,State(Item(14,10002,"匕首02")),true)&&fp.Frame!.Weapon is null&&fp.Frame.FallbackDisplay is not null&&fp.Frame.Equipped.Single().WeaponType==14,"separate frame fallback preserves source equipped type");
Check(fp.TryApply(binding,State(null,2),true)&&fp.Frame!.FallbackDisplay is null,"none clears fallback descriptor");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,scope="Actual production pure projection; no engine claim"}));
