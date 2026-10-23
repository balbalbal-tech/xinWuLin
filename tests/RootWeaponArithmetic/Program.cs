using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using EA=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){rejected=true;}Check(rejected,label);}
string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
byte[] functions=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua"));
var health=MobileBladeRootEnduranceContract.TargetHealth;
var attrs=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);
foreach(int source in new[]{116,722})
{
 var spec=RootWeaponCombatArithmetic.Specification(source);byte[] script=File.ReadAllBytes(Path.Combine(root,"root-weapons",source+".lua"));
 var config=RootWeaponSourceConfig.Read(source,1,functions,script);RootWeaponCombatArithmetic.ValidateConfiguration(config);
 Check(config.ManaPointCost==3 && config.Records.Count==(source==116?7:4),source+"_exact_L1_original_Lua_all_records");
 Check(!config.Records.Any(r=>r.Category is "SKILL_MAGIC_STATE_ATTRIB" or "SKILL_MAGIC_IMME_ATTRIB"),source+"_source_no_extra_state");
 byte[] altered=script.ToArray();altered[10]^=1;Reject(()=>RootWeaponSourceConfig.Read(source,1,functions,altered),source+"_source_byte_tamper_rejected");
 // Source curves may be read at legal levels; the current combat handler still admits only L1.
 var level2=RootWeaponSourceConfig.Read(source,2,functions,script);
 Check(level2.Level==2,source+"_source_level2_read_without_execution_admission");
 Reject(()=>RootWeaponCombatArithmetic.ValidateConfiguration(level2),source+"_unimplemented_execution_level_rejected");
 var rows=config.Records.ToArray();rows[^1]=rows[^1] with{Value=rows[^1].Value.Replace("damage_life,","damage_life,1,")};Reject(()=>RootWeaponCombatArithmetic.ValidateConfiguration(config with{Records=rows}),source+"_forged_vector_rejected");
 var built=EA.RebuildOrdinaryWeapon(MobileWeaponInstancePolicy.Resolve(spec.Type).Fields,7354,1700000000);
 var item=new StoredTumoWeaponInstance{Type=spec.Type,Guid=spec.Prefix|1,Serial=spec.Prefix|1,SourceInstanceId=spec.Instance,SourceGeneration=1,ItemSeed=7354,CreationTime=1700000000,MaximumDurability=70,CurrentDurability=70,PhysicalPacked=built.PhysicalPacked,MagicPacked=built.MagicPacked,Series=built.Series,SourceSha256=MobileIronSpearPolicy.SourceSha256,RebuildSha256=MobileWeaponInstancePolicy.RebuildSha256,Grant=new(){AcceptedMs=1700000000000}};
 var s=RootWeaponCombatArithmetic.CapturePreparedSource(source,1,item,2);
 Check(s.Detail==spec.Detail&&s.SourceInstanceId==spec.Instance&&s.WeaponGuid==item.Guid&&s.PhysicalPacked==built.PhysicalPacked,source+"_real_source_instance_projection");
 Check(RootWeaponCombatArithmetic.EvaluateRaw(source,101,777,attrs)==(source==116?89:30),source+"_source_integer_truncation_C55E45_each_then_X_not_summed_before_division");
 Check(RootWeaponCombatArithmetic.EvaluateRaw(source,101,0,attrs)==RootWeaponCombatArithmetic.EvaluateRaw(source,101,777,attrs),source+"_F0_comment_not_active");
 BladeRootCombatTrace? hit=null,miss=null;
 for(uint p=1;p<1000&&(hit is null||miss is null);p++){var t=RootWeaponCombatArithmetic.Resolve(source,s,health.MaxHp,p,99,health,null);if(t.Outcome=="hit")hit=t;else if(t.Outcome=="miss")miss=t;}
 Check(hit is not null&&miss is not null,source+"_actual_rng_hit_miss_paths");var h=hit!;var m=miss!;
 Check(h.Contract==spec.Contract&&h.SourceSkillId==source&&h.DisplaySkillId==spec.Display,source+"_root_identity_no_alias");
 Check(h.Damage>0&&h.HpAfter==health.MaxHp-h.Damage&&h.RawFactor==RootWeaponCombatArithmetic.EvaluateRaw(source,h.PhysicalAttack!.SampledAttack!.Value,h.PhysicalAttack.SampledWeapon!.Value,attrs),source+"_source_factor_settlement");
 Check(h.DrawCount==5&&h.PhysicalAttack!.ExternalDrawCount==2,source+"_hit_five_probability_two_external_draws");
 Check(m.DrawCount==1&&m.PhysicalAttack!.ExternalDrawCount==0&&m.PhysicalAttack.ExternalSeedAfter==99&&m.Damage==0&&m.RawFactor is null,source+"_miss_does_not_sample_attack_or_advance_external");
 Check(RootWeaponCombatArithmetic.Resolve(source,s,health.MaxHp,h.SeedBefore,99,health,null)==h,source+"_deterministic_replay");
 var lethal=RootWeaponCombatArithmetic.Resolve(source,s,1,h.SeedBefore,99,health,null);Check(lethal.Damage==1&&lethal.HpAfter==0,source+"_lethal_current_hp_clamp");
 RootWeaponCombatArithmetic.ValidateHistoricalSnapshot(source,s,s with{InventoryRevision=5});Check(true,source+"_historical_snapshot_survives_revision_growth");
 Reject(()=>RootWeaponCombatArithmetic.ValidateHistoricalSnapshot(source,s,s with{InventoryRevision=1}),source+"_historical_revision_rewind_rejected");
 Reject(()=>RootWeaponCombatArithmetic.CapturePreparedSource(source,2,item,2),source+"_cross_character_item_rejected");
 Reject(()=>RootWeaponCombatArithmetic.CapturePreparedSource(source,1,item with{SourceSha256="fake"},2),source+"_fake_template_source_rejected");
 Reject(()=>RootWeaponCombatArithmetic.Resolve(source,s with{SourceInstanceId=3},health.MaxHp,1,99,health,null),source+"_staff_masquerade_rejected");
 Reject(()=>RootWeaponCombatArithmetic.Resolve(source,s with{Detail=3},health.MaxHp,1,99,health,null),source+"_blade_masquerade_rejected");
 Reject(()=>RootWeaponCombatArithmetic.Resolve(source,s with{WeaponGuid=0x64000001,WeaponSerial=0x64000001},health.MaxHp,1,99,health,null),source+"_wrong_wire_identity_rejected");
 Reject(()=>RootWeaponCombatArithmetic.Resolve(source,s with{WeaponSerial=123},health.MaxHp,1,99,health,null),source+"_serial_mismatch_rejected");
 Reject(()=>RootWeaponCombatArithmetic.Resolve(source,s with{PhysicalPacked=s.PhysicalPacked+1},health.MaxHp,1,99,health,null),source+"_forged_physical_rebuild_rejected");
 Reject(()=>RootWeaponCombatArithmetic.Resolve(source,s with{Physical=new(999,1000)},health.MaxHp,1,99,health,null),source+"_forged_projected_attack_rejected");
 Reject(()=>RootWeaponCombatArithmetic.Resolve(source,s with{PlayerLevel=60},health.MaxHp,1,99,health,null),source+"_legacy60_domain_rejected");
 Reject(()=>RootWeaponCombatArithmetic.Resolve(source,s,0,1,99,health,null),source+"_dead_target_rejected");
 Reject(()=>RootWeaponCombatArithmetic.Resolve(source,s,health.MaxHp+1,1,99,health,null),source+"_overmax_target_rejected");
 Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(h));
}
Reject(()=>RootWeaponCombatArithmetic.Specification(242),"unimplemented_child242_not_root");
Reject(()=>RootWeaponCombatArithmetic.Specification(746),"unimplemented_child746_not_root");
Console.WriteLine("FINALPASS ROOT_WEAPON_ARITHMETIC "+checks);
