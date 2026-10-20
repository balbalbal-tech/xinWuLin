using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using EA=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
using PA=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
int checks=0;
void Check(bool condition,string label){if(!condition)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){rejected=true;}Check(rejected,label);}
var attrs=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);
const uint seed=7354,created=1700000000;
var rebuilt=EA.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.StaffTemplate,seed,created);
var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
var projected=PA.Project(new(5,0,attrs,new(true,1,true,8,70,1,rebuilt.PhysicalPacked,rebuilt.MagicPacked),rebuilt.Series),domain);
var snapshot=new LuohanMagicAttackSnapshot(1,1,0x66000001,0x66000001,3,1,seed,created,8,70,rebuilt.PhysicalPacked,rebuilt.MagicPacked,rebuilt.Series,1,0,attrs,projected.Physical,projected.Magic);
var health=MobileBladeRootEnduranceContract.TargetHealth;
IndraRootCombatArithmetic.ValidateSource();
Check(IndraRootCombatArithmetic.DamageVector=="damage_life,0,0,0,0,0,0,0,180,0,100,0,20,0,100,100","source51_exact_X180_Z100_PB20_vector");
BladeRootCombatTrace? hit=null,miss=null;
for(uint p=1;p<1000&&(hit is null||miss is null);p++)
{
 var t=IndraRootCombatArithmetic.Resolve(snapshot,health.MaxHp,p,99,health,null);
 if(t.Outcome=="hit")hit=t;
 if(t.Outcome=="miss")miss=t;
}
Check(hit is not null&&miss is not null,"actual_rng_hit_and_miss_paths");
var h=hit!;var m=miss!;
Check(h.SourceSkillId==51&&h.DisplaySkillId==11058&&h.Contract==IndraRootCombatArithmetic.Contract,"independent51_identity_not46");
Check(h.MagicAttack is{}&&h.MagicAttack.Type1Settlement is{}&&h.MagicAttack.Snapshot==snapshot,"actual_staff_snapshot_retained");
Check(h.Damage>0&&h.HpAfter==health.MaxHp-h.Damage,"positive_damage_settles_authoritative_hp");
Check(h.DrawCount==5&&h.MagicAttack!.ExternalDrawCount==2,"hit_exact_five_probability_two_external_draws");
Check(m.DrawCount==1&&m.MagicAttack!.ExternalDrawCount==0&&m.Damage==0&&m.HpAfter==health.MaxHp,"miss_no_extra_draws_or_damage");
var factor=h.MagicAttack!.Type1Settlement!;
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(h));
var expected=ActiveSkillArithmetic.ResolveFactor(h.MagicAttack.SampledAttack!.Value,health.MaxHp,h.MagicAttack.MidpointOverrideDraw!.Value.NextSeed,180,4,3,10,sourceZ:100,sampledWeapon:h.MagicAttack.SampledWeapon);
Check(factor==expected,"source_factor_exact180_plus100_not_fuhu70_plus90");
Check(IndraRootCombatArithmetic.Resolve(snapshot,health.MaxHp,h.SeedBefore,99,health,null)==h,"same_snapshot_and_seeds_replay_identical");
var lethal=IndraRootCombatArithmetic.Resolve(snapshot,1,h.SeedBefore,99,health,null);
Check(lethal.HpAfter==0&&lethal.Damage==1,"lethal_clamps_to_current_hp");
Reject(()=>IndraRootCombatArithmetic.Resolve(snapshot with{Detail=0},health.MaxHp,1,99,health,null),"glove_rejected");
Reject(()=>IndraRootCombatArithmetic.Resolve(snapshot with{SourceInstanceId=2},health.MaxHp,1,99,health,null),"wrong_real_instance_rejected");
Reject(()=>IndraRootCombatArithmetic.Resolve(snapshot with{WeaponSerial=123},health.MaxHp,1,99,health,null),"serial_mismatch_rejected");
Reject(()=>IndraRootCombatArithmetic.Resolve(snapshot with{MagicPacked=snapshot.MagicPacked+1},health.MaxHp,1,99,health,null),"forged_source_stats_rejected");
Reject(()=>IndraRootCombatArithmetic.Resolve(snapshot with{PlayerLevel=2},health.MaxHp,1,99,health,null),"unproved_level_rejected");
Reject(()=>IndraRootCombatArithmetic.Resolve(snapshot,0,1,99,health,null),"dead_target_rejected");
Reject(()=>IndraRootCombatArithmetic.Resolve(snapshot,health.MaxHp+1,1,99,health,null),"target_maximum_overflow_rejected");
Console.WriteLine("PASSED "+checks);
