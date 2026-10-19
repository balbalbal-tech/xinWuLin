using Jianxia2.Shared;

int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
MobileBladeActionDefinition Make(int source,int display,string id,int mana,uint channel,uint cast,int stop)=>new()
{SourceSkillId=source,DisplaySkillId=display,DefinitionId=id,Level=1,ManaCost=mana,ChantMilliseconds=0,ChannelMilliseconds=channel,CastMilliseconds=cast,NormalStopMilliseconds=stop,ConfigurationDigest=new string('a',64),Cooldown=MobileBladeCooldownContract.ForDefinitionId(id),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(id)};
MobileBladeActionDefinition[] exact=
[
    Make(2359,1038,"gs2359-mobile1038-l1-root-combat-v1",1,666,266,1000),
    Make(2360,11027,"gs2360-mobile11027-l1-root-combat-v1",1,500,500,1000),
    Make(24,11036,"gs24-mobile11036-l1-root-combat-v1",2,666,333,1000),
    Make(27,11037,"gs27-mobile11037-l1-root-combat-v1",5,666,333,1034),
    Make(25,11040,"gs25-mobile11040-l1-root-combat-v1",3,600,433,1034),
    Make(28,11041,"gs28-mobile11041-l1-root-combat-v1",6,600,266,1000) with{Followup=MobileBladeRootCombatContract.WuchangFollowup},
    Make(31,11038,"gs31-mobile11038-l1-root-combat-v1",14,466,400,1301) with{Followup=MobileBladeRootCombatContract.DamoFollowup},
    Make(35,11069,"gs35-mobile11069-l1-root-combat-v1",0,166,300,1000),
    Make(36,11070,"gs36-mobile11070-l1-root-combat-v1",0,166,300,1000),
    Make(38,11072,"gs38-mobile11072-l1-root-combat-v1",0,166,300,1000),
    Make(39,11073,"gs39-mobile11073-l1-root-combat-v1",0,166,300,1000),
    Make(41,11075,"gs41-mobile11075-l1-root-combat-v1",0,433,266,1000),
    Make(46,11046,"gs46-mobile11046-l1-root-combat-v1",8,0,433,1067) with{ChantMilliseconds=633}
];
void Definition(MobileBladeActionDefinition? d,bool expected,string name)=>Check(
    OriginalRootContract.IsDefinitionShapeValid(d)==(d?.DefinitionId is MobileBladeRootCombatContract.FengmoDefinitionId or MobileBladeRootCombatContract.WuchangDefinitionId or MobileBladeRootCombatContract.DamoDefinitionId or MobileBladeRootCombatContract.LuohanDefinitionId or MobileBladeRootCombatContract.JiayeDefinitionId or MobileBladeRootCombatContract.WeituoDefinitionId or MobileBladeRootCombatContract.WenshuDefinitionId or MobileBladeRootCombatContract.DaxumiDefinitionId or MobileBladeRootCombatContract.FuhuDefinitionId?false:expected)&&
    MobileBladeRootCombatContract.IsDefinitionShapeValid(d)==expected,name);
void Catalog(IReadOnlyList<MobileBladeActionDefinition>? d,bool expected,string name)=>Check(
    MobileBladeRootCombatContract.IsCatalogShapeValid(d)==expected&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(d)==expected,name);
void Witness(MobileBladeRootImpactWitness? w,bool rootExpected,bool enduranceExpected,string name)=>Check(
    OriginalRootContract.IsWitnessShapeValid(w)==(w?.DefinitionId is MobileBladeRootCombatContract.FengmoDefinitionId or MobileBladeRootCombatContract.WuchangDefinitionId or MobileBladeRootCombatContract.DamoDefinitionId or MobileBladeRootCombatContract.LuohanDefinitionId or MobileBladeRootCombatContract.JiayeDefinitionId or MobileBladeRootCombatContract.WeituoDefinitionId or MobileBladeRootCombatContract.WenshuDefinitionId or MobileBladeRootCombatContract.DaxumiDefinitionId or MobileBladeRootCombatContract.FuhuDefinitionId?false:rootExpected)&&
    OriginalEnduranceContract.IsWitnessShapeValid(w)==(w?.DefinitionId is MobileBladeRootCombatContract.FengmoDefinitionId or MobileBladeRootCombatContract.WuchangDefinitionId or MobileBladeRootCombatContract.DamoDefinitionId or MobileBladeRootCombatContract.LuohanDefinitionId or MobileBladeRootCombatContract.JiayeDefinitionId or MobileBladeRootCombatContract.WeituoDefinitionId or MobileBladeRootCombatContract.WenshuDefinitionId or MobileBladeRootCombatContract.DaxumiDefinitionId or MobileBladeRootCombatContract.FuhuDefinitionId?false:enduranceExpected)&&
    MobileBladeRootCombatContract.IsWitnessShapeValid(w)==rootExpected&&MobileBladeRootEnduranceContract.IsWitnessShapeValid(w)==enduranceExpected,name);
Check(MobileBladeRootCombatContract.ActionCatalogVersion==18&&MobileBladeActionContract.ActionCatalogVersion==2,"root_catalog18_demo22_still2");
foreach(var d in exact)
{
    Definition(d,true,$"legal_{d.DisplaySkillId}");
    Definition(d with{ConfigurationDigest=new string('F',64)},true,$"uppercase_digest_{d.DisplaySkillId}");
    MobileBladeActionDefinition[] bad=
    [
        d with{SourceSkillId=d.SourceSkillId+1},d with{DisplaySkillId=d.DisplaySkillId+1},d with{DefinitionId=d.DefinitionId+"x"},
        d with{Level=2},d with{ManaCost=d.ManaCost+1},d with{ChantMilliseconds=1},d with{ChannelMilliseconds=d.ChannelMilliseconds+1},
        d with{CastMilliseconds=d.CastMilliseconds+1},d with{NormalStopMilliseconds=d.NormalStopMilliseconds+1},
        d with{ConfigurationDigest=new string('a',63)},d with{ConfigurationDigest=new string('G',64)},
        d with{ConfigurationDigest=new string('中',64)},d with{DefinitionId=null!},d with{ConfigurationDigest=null!}
    ];
    for(int i=0;i<bad.Length;i++)Definition(bad[i],false,$"one_field_rejected_{d.DisplaySkillId}_{i}");
    var hit=new MobileBladeRootImpactWitness{CastSerial=1,CastInstance=1,DefinitionId=d.DefinitionId,TargetUid=28732,TargetCreationGeneration=1,Ordinal=1,AttackResult=2,Damage=1,HpBefore=144,HpAfter=143,MaximumHp=144};
    Witness(hit,true,false,$"known_root144_{d.DisplaySkillId}");
    var endurance=hit with{TargetHealth=MobileBladeRootEnduranceContract.TargetHealth,MaximumHp=1440,HpBefore=1440,HpAfter=1439};
    Witness(endurance,false,true,$"known_endurance1440_{d.DisplaySkillId}");
    Witness(endurance with{MaximumHp=1441},false,false,$"endurance_max_boundary_{d.DisplaySkillId}");
}
Definition(null,false,"null_definition");
Definition(Make(26,11041,"unadmitted-source26",3,600,433,1034),false,"no_implicit_unknown_skill_from_known_mp3");
Definition(exact[3] with{NormalStopMilliseconds=1000},false,"ranmu_tail_not_truncated_to1000");
Definition(exact[4] with{NormalStopMilliseconds=1000},false,"fengmo_tail_not_truncated_to1000");
Definition(exact[4] with{ChannelMilliseconds=666,CastMilliseconds=333},false,"fengmo_does_not_inherit_ranmu_stages");
Check(OriginalRootContract.IsCatalogShapeValid(exact.Take(4).ToArray())&&!MobileBladeRootCombatContract.IsCatalogShapeValid(exact.Take(4).ToArray()),"legacy_four_catalog_requires_new_version");
Definition(exact[5] with{ManaCost=3},false,"wuchang_rejects_fengmo_cost");
Definition(exact[5] with{CastMilliseconds=433,NormalStopMilliseconds=1034},false,"wuchang_rejects_fengmo_stage_envelope");
Definition(exact[6] with{ManaCost=6},false,"damo_rejects_wuchang_cost");
Definition(exact[6] with{NormalStopMilliseconds=1000},false,"damo_key_tail_not_truncated_to1000");
Definition(exact[6] with{ChannelMilliseconds=600,CastMilliseconds=266},false,"damo_does_not_inherit_wuchang_stages");
Catalog(exact,true,"exact_thirteen_in_admitted_order");
Catalog(null,false,"null_catalog");
Catalog(exact.Take(6).ToArray(),false,"previous_six_catalog_requires_new_version");
Catalog([..exact,exact[0]],false,"extra_row");
Catalog(exact.Reverse().ToArray(),false,"reordered_catalog");
Catalog([exact[0],exact[0],exact[2],exact[3],exact[4],exact[5],exact[6],exact[7],exact[8],exact[9],exact[10],exact[11],exact[12]],false,"duplicate_row");
Catalog([exact[0],null!,exact[2],exact[3],exact[4],exact[5],exact[6],exact[7],exact[8],exact[9],exact[10],exact[11],exact[12]],false,"null_catalog_entry");
Catalog([exact[0],exact[1],exact[2],exact[3],exact[4],exact[5],exact[6] with{ManaCost=2},exact[7],exact[8],exact[9],exact[10],exact[11],exact[12]],false,"wrong_cost_in_catalog");
Witness(null,false,false,"null_witness");
var w=new MobileBladeRootImpactWitness{CastSerial=1,CastInstance=1,DefinitionId=exact[0].DefinitionId,TargetUid=28732,TargetCreationGeneration=1,Ordinal=1,AttackResult=1,Damage=0,HpBefore=144,HpAfter=144,MaximumHp=144};
Witness(w,true,false,"zero_miss_still_admitted");
Witness(w with{DefinitionId="unknown"},false,false,"unknown_witness_definition");
Witness(w with{CastSerial=0},false,false,"zero_serial");
Witness(w with{CastInstance=0},false,false,"zero_instance");
Witness(w with{TargetCreationGeneration=0},false,false,"zero_creation");
Witness(w with{TargetUid=28733},false,false,"single_target_not_widened");
Witness(w with{Ordinal=2},false,false,"ordinal_stays_one");
Witness(w with{MaximumHp=143},false,false,"root_max_stays144");
Witness(w with{TargetHealth=MobileBladeRootEnduranceContract.StandardHealth},false,false,"old_root_policy_must_stay_null");
Witness(w with{HpBefore=0,HpAfter=0},false,false,"zero_before_rejected");
Witness(w with{Damage=1},false,false,"damage_difference_rejected");
Witness(w with{AttackResult=3},false,false,"unknown_attack_result_rejected");
var e=w with{TargetHealth=MobileBladeRootEnduranceContract.TargetHealth,MaximumHp=1440,HpBefore=1440,HpAfter=1440};
Witness(e,false,true,"endurance_zero_miss");
Witness(e with{HpBefore=1441,HpAfter=1441},false,false,"endurance_before_above_max");
Witness(e with{TargetHealth=MobileBladeRootEnduranceContract.TargetHealth with{Multiplier=9}},false,false,"endurance_policy_exact_record");
Witness(e with{HpAfter=1441},false,false,"health_after_above_before");
Witness(e with{AttackResult=2,Damage=1440,HpAfter=0},false,true,"endurance_lethal_boundary");
MobileBladeActionDefinition[] demo=
[
 exact[0] with{DefinitionId=MobileBladeActionContract.TumoDefinitionId,Cooldown=null,Requirement=null},
 exact[1] with{DefinitionId=MobileBladeActionContract.WubuDefinitionId,Cooldown=null,Requirement=null}
];
Check(MobileBladeActionContract.IsCatalogShapeValid(demo),"demo22_old_two_preserved");
Check(!MobileBladeActionContract.IsCatalogShapeValid(exact)&&!MobileBladeRootCombatContract.IsCatalogShapeValid(demo),"demo_and_root_not_interchangeable");
var next=exact[6];
Check(MobileBladeRootCombatContract.ExpectedImpactCount(next)==2&&MobileBladeRootCombatContract.ExpectedImpactCount(exact[0])==1,"closed_expected_impact_counts");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(next with{Followup=null}),"old_damo_without_plan_rejected");
foreach(var plan in new[]{next.Followup! with{SourceSkillId=1910},next.Followup! with{Level=2},next.Followup! with{DelayAcceptedCoreFrames=17},next.Followup! with{PolicyId="other"}})
 Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(next with{Followup=plan}),"wrong_followup_field_rejected");
Check(exact.Take(6).All(d=>!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{Followup=next.Followup})),"other_six_cannot_gain_damo_plan");
Check(!MobileBladeActionContract.IsDefinitionShapeValid(demo[0] with{Followup=next.Followup}),"demo22_cannot_gain_next");
Check(MobileBladeRootCombatContract.MatchesImpactOrdinal(next,1)&&MobileBladeRootCombatContract.MatchesImpactOrdinal(next,2)&&!MobileBladeRootCombatContract.MatchesImpactOrdinal(next,0)&&!MobileBladeRootCombatContract.MatchesImpactOrdinal(next,3),"ordinal_bound_one_two");
Check(MobileBladeRootCombatContract.IsImpactPlanComplete(next,2,false)&&!MobileBladeRootCombatContract.IsImpactPlanComplete(next,1,false)&&MobileBladeRootCombatContract.IsImpactPlanComplete(next,1,true)&&!MobileBladeRootCombatContract.IsImpactPlanComplete(next,2,true),"normal_completion_exact_plan_or_consumed_fatal_skip");
var n=e with{DefinitionId=next.DefinitionId,Ordinal=2};
Witness(n,false,true,"second_zero_still_admitted");
Witness(n with{Ordinal=3},false,false,"third_impact_never_admitted");
Witness(n with{FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip},false,false,"second_cannot_skip_itself");
var fatal=n with{Ordinal=1,AttackResult=2,Damage=1440,HpAfter=0};
Witness(fatal,false,false,"fatal_first_requires_named_skip");
Witness(fatal with{FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip},false,true,"fatal_first_exact_skip");
Witness(fatal with{FollowupSkipReason="different"},false,false,"unknown_skip_reason");
Witness(n with{Ordinal=1,FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip},false,false,"nonfatal_cannot_skip_next");
Check(!MobileBladeRootCombatContract.IsWitnessShapeValid(w with{FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip}),"single_impact_root_has_no_skip_field");
var wuchang=exact[5];
Check(MobileBladeRootCombatContract.ExpectedImpactCount(wuchang)==2,"wuchang_two_impacts_exact_plan");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(wuchang with{Followup=null}),"old_wuchang_without_plan_rejected");
foreach(var plan in new[]{wuchang.Followup! with{SourceSkillId=172},wuchang.Followup! with{Level=2},wuchang.Followup! with{DelayAcceptedCoreFrames=18},wuchang.Followup! with{PolicyId="other"}})
 Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(wuchang with{Followup=plan}),"wrong_wuchang_followup_field_rejected");
Check(exact.Where(d=>d.SourceSkillId!=28).All(d=>!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{Followup=wuchang.Followup})),"other_six_cannot_gain_wuchang_plan");
Check(MobileBladeRootCombatContract.IsImpactPlanComplete(wuchang,2,false)&&!MobileBladeRootCombatContract.IsImpactPlanComplete(wuchang,1,false)&&MobileBladeRootCombatContract.IsImpactPlanComplete(wuchang,1,true)&&!MobileBladeRootCombatContract.IsImpactPlanComplete(wuchang,2,true),"wuchang_completion_exact_plan_or_fatal_skip");
var wn=e with{DefinitionId=wuchang.DefinitionId,Ordinal=2};
Witness(wn,false,true,"wuchang_second_zero_is_consumed");
Witness(wn with{Ordinal=3},false,false,"wuchang_third_forbidden");
Witness(wn with{FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip},false,false,"wuchang_second_no_skip");
var wf=wn with{Ordinal=1,AttackResult=2,Damage=1440,HpAfter=0};
Witness(wf,false,false,"wuchang_first_fatal_requires_skip");
Witness(wf with{FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip},false,true,"wuchang_first_fatal_exact_skip");
Witness(wn with{Ordinal=1,FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip},false,false,"wuchang_nonfatal_cannot_skip");
// NEW cooldown table and snapshot validation; historical four-row oracle below remains byte exact.
int[] cooldowns=[1500,5000,2000,4000,3000,8000,6500,2000,2500,3000,3500,4000,4500];
for(int i=0;i<exact.Length;i++)
{
    var d=exact[i];var policy=d.Cooldown!;
    Check(policy.PolicyId==(d.SourceSkillId==35?MobileLuohanRootContract.CooldownPolicyId:d.SourceSkillId==36?MobileJiayeRootContract.CooldownPolicyId:d.SourceSkillId==38?MobileWeituoRootContract.CooldownPolicyId:d.SourceSkillId==39?MobileWenshuRootContract.CooldownPolicyId:d.SourceSkillId==41?MobileDaxumiRootContract.CooldownPolicyId:d.SourceSkillId==46?MobileFuhuRootContract.CooldownPolicyId:MobileBladeCooldownContract.PolicyId)&&policy.Version==1&&policy.DurationMs==cooldowns[i],"closed_seven_cooldown_values_"+d.DisplaySkillId);
    foreach(var wrong in new MobileBladeCooldownPolicy?[]{null,policy with{PolicyId="unknown"},policy with{Version=2},policy with{DurationMs=policy.DurationMs+1}})
        Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{Cooldown=wrong}),"wrong_cooldown_policy_rejected_"+d.DisplaySkillId);
}
Check(!MobileBladeActionContract.IsDefinitionShapeValid(demo[0] with{Cooldown=exact[0].Cooldown}),"demo22_cannot_gain_cooldown");
MobileBladeCooldownState[] ready=exact.Select(d=>new MobileBladeCooldownState(d.DefinitionId,0)).ToArray();
Check(MobileBladeCooldownContract.IsSnapshotValid(exact,ready,true,10000),"ordered_seven_fresh_cooldowns");
var held=ready.ToArray();held[0]=held[0] with{ReadyAtMs=11500};
Check(MobileBladeCooldownContract.IsSnapshotValid(exact,held,true,10000)&&MobileBladeCooldownContract.RemainingMilliseconds(held[0],10000)==1500,"same_time_exact_remaining");
Check(MobileBladeCooldownContract.RemainingMilliseconds(held[0],11500)==0&&MobileBladeCooldownContract.RemainingMilliseconds(held[0],12000)==0,"deadline_boundary_and_elapsed");
Check(!MobileBladeCooldownContract.IsSnapshotValid(exact,[held[0] with{ReadyAtMs=11501},..held.Skip(1)],true,10000),"valid_clock_cannot_claim_more_than_duration");
Check(MobileBladeCooldownContract.IsSnapshotValid(exact,held,false,9000),"explicit_clock_rollback_keeps_absolute_deadline");
Check(!MobileBladeCooldownContract.IsSnapshotValid(exact,held,null,10000),"missing_clock_state_rejected");
Check(!MobileBladeCooldownContract.IsSnapshotValid(exact,null,true,10000),"missing_cooldown_rows_rejected");
Check(!MobileBladeCooldownContract.IsSnapshotValid(exact,held.Take(6).ToArray(),true,10000),"missing_row_rejected");
Check(!MobileBladeCooldownContract.IsSnapshotValid(exact,held.Reverse().ToArray(),true,10000),"cooldown_rows_cannot_reorder");
Check(!MobileBladeCooldownContract.IsSnapshotValid(exact,[held[0],held[0],..held.Skip(2)],true,10000),"cooldown_rows_cannot_duplicate");
Check(!MobileBladeCooldownContract.IsSnapshotValid(exact,[held[0] with{ReadyAtMs=-1},..held.Skip(1)],true,10000),"negative_deadline_rejected");
Check(!MobileBladeCooldownContract.IsSnapshotValid(exact,held,true,-1),"negative_snapshot_time_rejected");
var luohan=exact[7];
Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(exact.Take(7).ToArray()),"previous_seven_require_new_catalog");
Check(MobileBladeRootCombatContract.ExpectedImpactCount(luohan)==1,"luohan_single_primary_no177178");
Check(luohan.ManaCost==0&&luohan.Requirement is{WeaponType:1005,CostKind:"gas",Amount:1},"source35_Gas1_distinct_from_mana");
Check(exact.Take(7).All(d=>d.Requirement is{WeaponType:1001,CostKind:"mp"}&&d.Requirement.Amount==d.ManaCost),"old_seven_exact_blade_mana_requirements");
foreach(var d in exact)
 foreach(var wrong in new MobileBladeCastRequirement?[]{null,d.Requirement! with{PolicyId="unknown"},d.Requirement! with{Version=2},d.Requirement! with{WeaponType=0},d.Requirement! with{CostKind="ap"},d.Requirement! with{Amount=0}})
  Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(d with{Requirement=wrong}),"requirement_tamper_rejected_"+d.DisplaySkillId);
var gas=new MobileBladeGasState(MobileLuohanRootContract.GasPolicyId,1,10,10,1);
Check(MobileLuohanRootContract.IsGasStateValid(gas)&&MobileLuohanRootContract.IsGasStateValid(gas with{Current=0,Revision=11}),"gas_bounded_full_and_empty");
foreach(var wrong in new MobileBladeGasState?[]{null,gas with{PolicyId="unknown"},gas with{Version=2},gas with{Current=-1},gas with{Current=11},gas with{Maximum=11},gas with{Revision=0}})
 Check(!MobileLuohanRootContract.IsGasStateValid(wrong),"gas_exact_shape_rejects_tamper");
Check(MobileLuohanRootContract.HasResources(luohan,0,gas)&&!MobileLuohanRootContract.HasResources(luohan,110,gas with{Current=0}),"gas_cost_not_paid_by_mp");
Check(MobileLuohanRootContract.HasResources(exact[0],1,gas with{Current=0})&&!MobileLuohanRootContract.HasResources(exact[0],0,gas),"mp_cost_not_paid_by_gas");
var glove=new MobileTumoWeaponState{Known=true,Approved=true,Type=1005};var blade=glove with{Type=1001};
Check(MobileLuohanRootContract.MatchesEquipment(luohan,glove)&&!MobileLuohanRootContract.MatchesEquipment(luohan,blade)&&!MobileLuohanRootContract.MatchesEquipment(exact[0],glove)&&MobileLuohanRootContract.MatchesEquipment(exact[0],blade),"closed_definition_weapon_pair");
Check(!MobileLuohanRootContract.MatchesEquipment(luohan,glove with{Approved=false})&&!MobileLuohanRootContract.MatchesEquipment(luohan,glove with{Known=false}),"wire_type_alone_never_approves_equipment");
Check(!MobileBladeActionContract.IsDefinitionShapeValid(demo[0] with{Requirement=exact[0].Requirement}),"demo22_cannot_gain_requirement");
var jiaye=exact[8];
Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(exact.Take(8).ToArray()),"previous_eight_require_catalog14");
Check(MobileBladeRootCombatContract.ExpectedImpactCount(jiaye)==1&&jiaye.Followup is null,"jiaye_single_primary_no179180");
Check(jiaye.Requirement==luohan.Requirement&&jiaye.ManaCost==0,"jiaye_reuses_exact1005_gas1_not_mp");
Check(MobileLuohanRootContract.HasResources(jiaye,0,gas)&&!MobileLuohanRootContract.HasResources(jiaye,110,gas with{Current=0}),"jiaye_gas_is_not_mana");
Check(MobileLuohanRootContract.MatchesEquipment(jiaye,glove)&&!MobileLuohanRootContract.MatchesEquipment(jiaye,blade),"jiaye_requires_real1005_policy");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(jiaye with{Cooldown=luohan.Cooldown})&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(luohan with{Cooldown=jiaye.Cooldown}),"35_36_cooldown_policies_cannot_swap");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(jiaye with{Followup=MobileBladeRootCombatContract.DamoFollowup}),"jiaye_cannot_gain_parent31_plan");
Check(!MobileBladeActionContract.IsDefinitionShapeValid(jiaye),"demo22_cannot_gain36");
var weituo=exact[9];
Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(exact.Take(9).ToArray()),"previous_nine_require_catalog15");
Check(MobileBladeRootCombatContract.ExpectedImpactCount(weituo)==1&&weituo.Followup is null,"weituo_single_primary_no182183");
Check(weituo.Requirement==(luohan.Requirement! with{Amount=2})&&weituo.ManaCost==0,"weituo_real1005_gas2_not_mp");
Check(MobileLuohanRootContract.HasResources(weituo,0,gas with{Current=2})&&!MobileLuohanRootContract.HasResources(weituo,110,gas with{Current=1}),"weituo_exact_gas2_boundary");
Check(MobileLuohanRootContract.MatchesEquipment(weituo,glove)&&!MobileLuohanRootContract.MatchesEquipment(weituo,blade),"weituo_requires_real1005_policy");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(weituo with{Requirement=luohan.Requirement})&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(luohan with{Requirement=weituo.Requirement}),"35_38_costs_cannot_swap");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(weituo with{Cooldown=jiaye.Cooldown})&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(jiaye with{Cooldown=weituo.Cooldown}),"36_38_cooldowns_cannot_swap");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(weituo with{Followup=MobileBladeRootCombatContract.DamoFollowup}),"weituo_cannot_gain_parent31_plan");
Check(!MobileBladeActionContract.IsDefinitionShapeValid(weituo),"demo22_cannot_gain38");
var wenshu=exact[10];
Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(exact.Take(10).ToArray()),"previous_ten_require_catalog16");
Check(MobileBladeRootCombatContract.ExpectedImpactCount(wenshu)==1&&wenshu.Followup is null,"wenshu_single_primary_no184185");
Check(wenshu.Requirement==weituo.Requirement&&wenshu.ManaCost==0,"wenshu_real1005_gas2_not_mp");
Check(MobileLuohanRootContract.HasResources(wenshu,0,gas with{Current=2})&&!MobileLuohanRootContract.HasResources(wenshu,110,gas with{Current=1}),"wenshu_exact_gas2_boundary");
Check(MobileLuohanRootContract.MatchesEquipment(wenshu,glove)&&!MobileLuohanRootContract.MatchesEquipment(wenshu,blade),"wenshu_requires_real1005_policy");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(wenshu with{Requirement=luohan.Requirement}),"wenshu_cannot_borrow_Gas1");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(wenshu with{Cooldown=weituo.Cooldown})&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(weituo with{Cooldown=wenshu.Cooldown}),"38_39_cooldowns_cannot_swap");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(wenshu with{Followup=MobileBladeRootCombatContract.DamoFollowup}),"wenshu_cannot_gain_parent31_plan");
Check(!MobileBladeActionContract.IsDefinitionShapeValid(wenshu),"demo22_cannot_gain39");
var daxumi=exact[11];
Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(exact.Take(11).ToArray()),"previous_eleven_require_catalog17");
Check(MobileBladeRootCombatContract.ExpectedImpactCount(daxumi)==1&&daxumi.Followup is null,"daxumi_single_primary_no186187");
Check(daxumi.Requirement==wenshu.Requirement&&daxumi.ManaCost==0,"daxumi_real1005_gas2_not_mp");
Check(MobileLuohanRootContract.HasResources(daxumi,0,gas with{Current=2})&&!MobileLuohanRootContract.HasResources(daxumi,110,gas with{Current=1}),"daxumi_exact_gas2_boundary");
Check(MobileLuohanRootContract.MatchesEquipment(daxumi,glove)&&!MobileLuohanRootContract.MatchesEquipment(daxumi,blade),"daxumi_requires_real1005_policy");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(daxumi with{Requirement=luohan.Requirement}),"daxumi_cannot_borrow_Gas1");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(daxumi with{Cooldown=wenshu.Cooldown}),"daxumi_cannot_borrow39_cooldown");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(daxumi with{ChannelMilliseconds=166,CastMilliseconds=300}),"daxumi_source_stage_not39");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(daxumi with{Followup=MobileBladeRootCombatContract.DamoFollowup}),"daxumi_cannot_gain_parent31_plan");
Check(!MobileBladeActionContract.IsDefinitionShapeValid(daxumi),"demo22_cannot_gain41");
var fuhu=exact[12];
var staff=glove with{Type=1010};
Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(exact.Take(12).ToArray()),"previous_twelve_require_catalog18");
Check(MobileBladeRootCombatContract.ExpectedImpactCount(fuhu)==1&&fuhu.Followup is null,"fuhu_single_primary_no195196");
Check(fuhu.Requirement is{WeaponType:1010,CostKind:"mp",Amount:8}&&fuhu.ManaCost==8,"fuhu_real1010_mp8_not_gas");
Check(MobileLuohanRootContract.HasResources(fuhu,8,gas with{Current=0})&&!MobileLuohanRootContract.HasResources(fuhu,7,gas),"fuhu_exact_mp8_boundary_no_gas_charge");
Check(MobileLuohanRootContract.MatchesEquipment(fuhu,staff)&&!MobileLuohanRootContract.MatchesEquipment(fuhu,glove)&&!MobileLuohanRootContract.MatchesEquipment(fuhu,blade),"fuhu_requires_exact_third_weapon");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(fuhu with{Requirement=luohan.Requirement}),"fuhu_cannot_borrow_glove_gas");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(fuhu with{ChantMilliseconds=0,ChannelMilliseconds=633}),"fuhu_chant_is_not_channel");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(fuhu with{NormalStopMilliseconds=1000}),"fuhu_tail_not_truncated");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(fuhu with{Followup=MobileBladeRootCombatContract.DamoFollowup}),"fuhu_cannot_gain_parent31_plan");
Check(!MobileBladeActionContract.IsDefinitionShapeValid(fuhu),"demo22_cannot_gain46");
Console.WriteLine($"FINALPASS {checks} closed root shape checks; catalog18 finite admission, prior four definition/witness oracle preserved, no authority or source arithmetic claim");

// Exact pre-refactor predicates, copied from accepted121 as a bounded test oracle.
internal static class OriginalRootContract
{
    public const string RuntimeMode="new-mobile-blade-root-combat-25-8-v1";
    public const string PolicyId="new-blade-gs2359-2360-root-combat-v1";
    public const int ActionCatalogVersion=5;
    public const string CatalogFreshError="blade_root_catalog5_requires_new_fresh_save";
    public const string TumoDefinitionId="gs2359-mobile1038-l1-root-combat-v1";
    public const string WubuDefinitionId="gs2360-mobile11027-l1-root-combat-v1";
    public const string ZhanmoDefinitionId="gs24-mobile11036-l1-root-combat-v1";
    public const string RanmuDefinitionId="gs27-mobile11037-l1-root-combat-v1";
    public const string RulesId="NEW-blade-root-five10-Type0-neutral-Series0-v1";
    public const uint TargetUid=28732;
    public static bool IsDefinitionShapeValid(MobileBladeActionDefinition? d)
    {
        if(d is null||d.Level!=1||d.ChantMilliseconds!=0||
            d.ConfigurationDigest is not{Length:64}||!d.ConfigurationDigest.All(char.IsAsciiHexDigit))return false;
        return d.SourceSkillId==2359&&d.DisplaySkillId==1038&&d.DefinitionId==TumoDefinitionId&&d.ManaCost==1&&d.ChannelMilliseconds==666&&d.CastMilliseconds==266&&d.NormalStopMilliseconds==1000||
            d.SourceSkillId==2360&&d.DisplaySkillId==11027&&d.DefinitionId==WubuDefinitionId&&d.ManaCost==1&&d.ChannelMilliseconds==500&&d.CastMilliseconds==500&&d.NormalStopMilliseconds==1000||
            d.SourceSkillId==24&&d.DisplaySkillId==11036&&d.DefinitionId==ZhanmoDefinitionId&&d.ManaCost==2&&d.ChannelMilliseconds==666&&d.CastMilliseconds==333&&d.NormalStopMilliseconds==1000||
            d.SourceSkillId==27&&d.DisplaySkillId==11037&&d.DefinitionId==RanmuDefinitionId&&d.ManaCost==5&&d.ChannelMilliseconds==666&&d.CastMilliseconds==333&&d.NormalStopMilliseconds==1034;
    }
    public static bool IsCatalogShapeValid(IReadOnlyList<MobileBladeActionDefinition>? values)=>
        values is{Count:4}&&IsDefinitionShapeValid(values[0])&&IsDefinitionShapeValid(values[1])&&IsDefinitionShapeValid(values[2])&&IsDefinitionShapeValid(values[3])&&
        values[0].SourceSkillId==2359&&values[1].SourceSkillId==2360&&values[2].SourceSkillId==24&&values[3].SourceSkillId==27;
    public static bool IsWitnessShapeValid(MobileBladeRootImpactWitness? w)=>w is not null&&w.TargetUid==TargetUid&&HasWitnessValues(w);
    internal static bool HasWitnessValues(MobileBladeRootImpactWitness? w)=>w is not null&&
        w.CastSerial>0&&w.CastInstance>0&&w.DefinitionId is TumoDefinitionId or WubuDefinitionId or ZhanmoDefinitionId or RanmuDefinitionId&&
        w.TargetCreationGeneration>0&&w.Ordinal==1&&
        w.TargetHealth is null&&w.MaximumHp==144&&w.HpBefore is >0 and <=144&&w.HpAfter>=0&&w.HpAfter<=w.HpBefore&&
        w.Damage==w.HpBefore-w.HpAfter&&w.AttackResult is 1 or 2&&
        (w.AttackResult!=1||w.Damage==0);
}

internal static class OriginalEnduranceContract
{
    public const string RuntimeMode="new-mobile-blade-root-endurance-25-8-v1";
    public const string PolicyId="new-blade-root-endurance1440-v1";
    public const int ActionCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion;
    public const uint TargetUid=28732;
    public static readonly MobileBladeTargetHealthPolicy StandardHealth=new("NEW-single28732-test144-v1",1,144,1,144);
    public static readonly MobileBladeTargetHealthPolicy TargetHealth=new("NEW-single28732-test144x10-v1",1,144,10,1440);
    public static bool IsTargetHealthValid(MobileBladeTargetHealthPolicy? value)=>value==TargetHealth;
    public static bool IsKnownHealthPolicy(MobileBladeTargetHealthPolicy? value)=>value==StandardHealth||value==TargetHealth;
    public static bool IsCatalogShapeValid(IReadOnlyList<MobileBladeActionDefinition>? values)=>OriginalRootContract.IsCatalogShapeValid(values);
    public static bool IsWitnessShapeValid(MobileBladeRootImpactWitness? w)=>w is not null&&w.TargetUid==TargetUid&&
        w.CastSerial>0&&w.CastInstance>0&&w.DefinitionId is MobileBladeRootCombatContract.TumoDefinitionId or MobileBladeRootCombatContract.WubuDefinitionId or MobileBladeRootCombatContract.ZhanmoDefinitionId or MobileBladeRootCombatContract.RanmuDefinitionId&&
        w.TargetCreationGeneration>0&&w.Ordinal==1&&IsTargetHealthValid(w.TargetHealth)&&w.MaximumHp==TargetHealth.MaxHp&&
        w.HpBefore>0&&w.HpBefore<=TargetHealth.MaxHp&&w.HpAfter>=0&&w.HpAfter<=w.HpBefore&&
        w.Damage==w.HpBefore-w.HpAfter&&w.AttackResult is 1 or 2&&(w.AttackResult!=1||w.Damage==0);
}
