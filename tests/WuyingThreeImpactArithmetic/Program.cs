using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

int checks = 0;
void Check(bool value, string name)
{ if (!value) throw new InvalidOperationException(name); checks++; Console.WriteLine("PASS WUYING_THREE " + name); }
void Reject(Action action, string name)
{
    bool rejected = false;
    try { action(); } catch (Exception e) when (e is InvalidDataException or InvalidOperationException or NotSupportedException or ArgumentException) { rejected = true; }
    Check(rejected, name);
}
WuyingThreeImpactSource.Validate();
Check(WuyingThreeImpactSource.Impacts.Select(x => (x.Ordinal, x.GsSkillId, x.UnityEffectId, x.DelayMilliseconds, x.DamageX))
    .SequenceEqual(new[] { (1,42,189,0,30), (2,188,201,300,30), (3,189,202,600,85) }), "exact_three_source_ordinals_not_X30_times_three");
if (args.Length != 1) throw new ArgumentException("combatSkillsResourceRoot required");
WuyingThreeImpactSource.ValidateOriginalSources(args[0]);
Check(true, "all_five_original_GBK_source_hashes_verified");
Reject(() => WuyingThreeImpactSource.ForOrdinal(0), "zero_ordinal_rejected");
Reject(() => WuyingThreeImpactSource.ForOrdinal(4), "fourth_ordinal_rejected");
const uint itemSeed = 12345, creation = 6789;
var item = GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.GloveTemplate, itemSeed, creation);
var attributes = BladeRootCombatArithmetic.ProjectTestAttributes(1, 0);
var domain = ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x => x, _ => 0), true);
var projected = SourceAttack.Project(new(5, 0, attributes, new(true,1,true,0,70,1,item.PhysicalPacked,item.MagicPacked), item.Series), domain);
var snapshot = new LuohanMagicAttackSnapshot(1,1,23456,23456,2,1,itemSeed,creation,0,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,attributes,projected.Physical,projected.Magic);
var health = MobileBladeRootEnduranceContract.TargetHealth;
var grant = MobileDachengPassiveContract.Grant;
BladeRootCombatTrace Resolve(int ordinal, int hp, uint seed, uint external) => WuyingThreeImpactCombatArithmetic.Resolve(ordinal,snapshot,hp,seed,external,health,grant);
List<BladeRootCombatTrace> Chain(uint seed, int? initialHp=null)
{
    uint external = 12345; var results = new List<BladeRootCombatTrace>();int hp=initialHp??health.MaxHp;
    for (int ordinal = 1; ordinal <= 3 && hp > 0; ordinal++)
    {
        var t = Resolve(ordinal,hp,seed,external); results.Add(t);
        seed=t.SeedAfter; external=t.MagicAttack!.ExternalSeedAfter; hp=t.HpAfter;
    }
    return results;
}
var hitChain = Enumerable.Range(0,4096).Select(x=>Chain((uint)x)).First(c=>c.Count==3&&c.All(t=>t.Outcome=="hit"));
Check(hitChain.Select(t=>t.SourceSkillId).SequenceEqual(new[]{42,188,189}) && hitChain.All(t=>t.DisplaySkillId==11076&&t.Contract==WuyingThreeImpactCombatArithmetic.Contract), "each_trace_owns_actual_source_not_relabelled_root");
Check(hitChain[1].SeedBefore==hitChain[0].SeedAfter && hitChain[2].SeedBefore==hitChain[1].SeedAfter &&
    hitChain[1].MagicAttack!.ExternalSeedBefore==hitChain[0].MagicAttack!.ExternalSeedAfter && hitChain[2].MagicAttack!.ExternalSeedBefore==hitChain[1].MagicAttack!.ExternalSeedAfter,
    "each_ordinal_continues_probability_and_external_streams");
Check(hitChain[1].HpBefore==hitChain[0].HpAfter&&hitChain[2].HpBefore==hitChain[1].HpAfter&&hitChain[2].HpAfter==health.MaxHp-hitChain.Sum(t=>t.Damage), "separate_currentHP_settlement_not_one_aggregate_damage");
for (int i=0;i<3;i++)
{
    var t=hitChain[i]; var m=t.MagicAttack!; int x=WuyingThreeImpactSource.ForOrdinal(i+1).DamageX;
    var exact=ActiveSkillArithmetic.ResolveFactor(m.SampledAttack!.Value,t.HpBefore,m.MidpointOverrideDraw!.Value.NextSeed,x,4,3,10,sampledWeapon:m.SampledWeapon);
    Check(t.RawFactor==m.SampledAttack*x/100&&m.Type1Settlement==exact&&t.Damage==exact.Damage, "ordinal"+(i+1)+"_actual_sample_times_source_X"+x);
    Check(t.DrawCount==5&&m.ExternalDrawCount==2&&m.Snapshot==snapshot&&t.PhysicalAttack is null, "ordinal"+(i+1)+"_independent_Type1_sample_no_state_no_byte_rng_claim");
}
Check(hitChain.Sum(t=>t.DrawCount)==15&&hitChain.Sum(t=>t.MagicAttack!.ExternalDrawCount)==6, "three_hits_have_fifteen_plus_six_draws_not_reused_result");
Check(Chain(hitChain[0].SeedBefore).SequenceEqual(hitChain), "pure_deterministic_replay_does_not_mutate_stream_owner");
var sameSeedThird=Resolve(3,health.MaxHp,hitChain[0].SeedBefore,12345);
Check(sameSeedThird.RawFactor==hitChain[0].MagicAttack!.SampledAttack*85/100 && sameSeedThird.RawFactor!=hitChain[0].RawFactor && sameSeedThird.SeedAfter==hitChain[0].SeedAfter, "third_X85_differs_from_X30_without_extra_random_draws");
var missed=Enumerable.Range(0,4096).Select(x=>Chain((uint)x)).First(c=>c[0].Outcome=="miss"&&c.Skip(1).Any(t=>t.Outcome=="hit"));
Check(missed.Count==3&&missed[0].DrawCount==1&&missed[0].MagicAttack!.ExternalDrawCount==0&&missed[1].HpBefore==health.MaxHp, "miss_consumes_ordinal_but_does_not_imply_cancel_or_extra_sampling");
Check(missed[1].SeedBefore==missed[0].SeedAfter&&missed[1].MagicAttack!.ExternalSeedBefore==12345, "postmiss_next_damage_resamples_continuous_not_reset_stream");
var lethal=Chain(hitChain[0].SeedBefore,1);
Check(lethal.Count==1&&lethal[0].HpAfter==0, "caller_stops_pending_ordinals_on_first_lethal_without_extra_draws");
Reject(()=>Resolve(2,0,hitChain[0].SeedAfter,12345), "helper_cannot_apply_second_hit_to_dead_HP");
Reject(()=>Resolve(3,-1,0,0), "negative_HP_rejected");
Reject(()=>Resolve(3,checked(health.MaxHp+1),0,0), "above_policy_HP_rejected");
Reject(()=>WuyingThreeImpactCombatArithmetic.Resolve(3,snapshot with{PlayerLevel=2},health.MaxHp,0,0,health,grant), "unverified_level_rejected");
Reject(()=>WuyingThreeImpactCombatArithmetic.Resolve(2,snapshot with{WeaponGuid=0},health.MaxHp,0,0,health,grant), "unbound_weapon_rejected");
Reject(()=>WuyingThreeImpactCombatArithmetic.Resolve(2,snapshot with{MagicPacked=0},health.MaxHp,0,0,health,grant), "invented_item_projection_rejected");
Console.WriteLine("WUYING_THREE_ARITHMETIC_PASS "+checks);
