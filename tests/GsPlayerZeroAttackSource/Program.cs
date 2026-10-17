using System.Security.Cryptography;
using GsFoundation.PlayerBaseAttributes;
using GsFoundation.EquipmentAttackSource;
using GsFoundation.PlayerZeroAttackSource;
using Source=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
using WeaponSource=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;

if(args.Length!=1||!Path.IsPathFullyQualified(args[0]))throw new ArgumentException("absolute_repository_root_required");
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
void Throws<T>(Action a,string n)where T:Exception{try{a();}catch(T){Check(true,n);return;}throw new Exception(n+" did_not_throw");}
var zero=ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,x=>0);
var domain=ExplicitZeroAttackDomain.Require(zero,true);
var table=OriginalFactionBounce.LoadPinned(File.ReadAllBytes(Path.Combine(args[0],"server/GS/PlayerBaseAttributes/Resources/original/settings/player/faction_bounce.txt")));
var k0=KnownSourceInt.FromOriginal(0);var ten=new OriginalBaseStat(KnownSourceInt.FromOriginal(10),k0,k0,k0);
var five=PlayerBaseAttributePrefix.Project(new(KnownSourceInt.FromOriginal(5),KnownSourceInt.FromOriginal(1),k0,k0,k0,ten,ten,ten,ten,ten),table);
Check(five==new ProjectedFiveAttributes(10,10,10,10,10),"explicit_synthetic_ten_upstream_prefix");
var naked=new EquippedWeapon(true,0,false,0,0,0,0,0);
var input=new OriginalPlayerAttackInput(5,0,five,naked,0);
var unarmed=Source.Project(input,domain);
Check(unarmed.Physical==new AttackPair(5,5)&&unarmed.Magic==new AttackPair(10,10),"route0_naked_5_10");
Check(unarmed.Series270==0,"naked_series_zero");
int[] properties=[0,0,1,3,3,0,2,0,3,2,0,1,2,0,3,2,0,1,1,0,2,3,0,3,0,1,1,2,0,2,2,1,3];
Check(Enumerable.Range(0,33).All(i=>Source.ReadRouteProperty(i)==properties[i]),"all33_original_route_properties");
Check(Convert.ToHexString(SHA256.HashData(properties.Select(x=>(byte)x).ToArray())).Equals("eba41834d61cab882df48cf113452b4c05bdeace34e628fc4e96388bd8f76c2e",StringComparison.OrdinalIgnoreCase),"route_property_original_bytes_hash");
Check(Source.Project(input with{NpcRouteD2=2},domain).Physical==new AttackPair(10,10),"nonzero_route_property_not_halved");
var spear=new EquippedWeapon(true,1,true,6,70,1,WeaponSource.PackPair(new(10,30)),0);
var armed=Source.Project(input with{Slot2=spear,WeaponSeries70=3},domain);
Check(armed.Physical==new AttackPair(15,35)&&armed.Magic==new AttackPair(10,10)&&armed.Series270==3,"weapon_adds_real_pair_before_sampling");
var asym=input with{Attributes=new(10,20,30,40,50)};
var bow=spear with{Detail=4};
Check(Source.Project(asym with{Slot2=bow},domain).PhysicalBase==7,"bow_average_then_arithmetic_half");
Check(Source.Project(asym with{Slot2=bow with{Detail=1}},domain).PhysicalBase==7,"detail1_average_branch");
Check(Source.Project(asym with{Slot2=spear},domain).PhysicalBase==5,"detail6_strength_branch");
var broken=Source.Project(asym with{Slot2=bow with{CurrentDurability=0},WeaponSeries70=4},domain);
Check(broken.Physical==new AttackPair(7,7)&&broken.Series270==0,"broken_skips_contribution_but_keeps_detail_branch");
Check(Source.Project(input with{Slot2=spear with{Active=0}},domain).Physical==new AttackPair(5,5),"inactive_contribution_zero");
Check(Source.Project(input with{Attributes=default},domain).Physical==new AttackPair(1,1),"native_minimum_one");
var inverted=spear with{PhysicalPacked=WeaponSource.PackPair(new(30,10))};
Check(Source.Project(input with{Slot2=inverted},domain).Physical==new AttackPair(15,15),"native_minimum_clamped_to_maximum");
Throws<InvalidDataException>(()=>ExplicitZeroAttackDomain.Require(zero,false),"pet_slot_not_known_empty_rejected");
foreach(int offset in ExplicitZeroAttackDomain.RequiredOwnerByteOffsets)
{
 var missing=new Dictionary<int,int>(zero);missing.Remove(offset);
 Throws<InvalidDataException>(()=>ExplicitZeroAttackDomain.Require(missing,true),$"unknown_offset_{offset:x}");
 var nonzero=new Dictionary<int,int>(zero){[offset]=1};
 Throws<InvalidDataException>(()=>ExplicitZeroAttackDomain.Require(nonzero,true),$"nonzero_offset_{offset:x}");
}
Throws<InvalidDataException>(()=>Source.Project(input with{NpcKind15c=4},domain),"nonplayer_rejected");
Throws<ArgumentOutOfRangeException>(()=>Source.Project(input with{NpcRouteD2=33},domain),"unknown_route_rejected");
Throws<ArgumentOutOfRangeException>(()=>Source.Project(input with{Attributes=five with{Strength18=10051}},domain),"bounded_projection_rejected");
Throws<InvalidDataException>(()=>Source.Project(input with{Slot2=spear with{ItemResolved=false}},domain),"unresolved_slot2_rejected");
var events=new List<string>();int Rand(){events.Add("rand");return 7;}uint Lcg(uint n){events.Add("lcg"+n);return 99;}
var sampled=Source.Sample(armed,domain,0,0,Rand,Lcg);
Check(sampled.Values==new DualAttackSample(22,17,2)&&sampled.ProbabilityLcgDraws==2,"mode0_independent_attack_weapon_values");
Check(events.SequenceEqual(new[]{"rand","lcg100","lcg100","rand"}),"mode0_exact_two_rng_order");
events.Clear();sampled=Source.Sample(unarmed,domain,0,0,Rand,Lcg);
Check(sampled.Values==new DualAttackSample(5,0,0)&&sampled.ProbabilityLcgDraws==2,"equal_actor_no_libc_draw_but_two_probability_draws");
Check(events.SequenceEqual(new[]{"lcg100","lcg100"}),"equal_actor_rng_trace");
foreach(int mode in new[]{1,2,3})
{
 events.Clear();sampled=Source.Sample(armed,domain,0,mode,Rand,Lcg);
 int attack=mode==1?15:mode==2?35:25;int weapon=mode==3?20:17;
 Check(sampled.Values==new DualAttackSample(attack,weapon,1)&&sampled.ProbabilityLcgDraws==0,$"mode{mode}_raw_weapon_draw_only");
 Check(events.SequenceEqual(new[]{"rand"}),$"mode{mode}_rng_trace");
}
var equalItem=spear with{PhysicalPacked=WeaponSource.PackPair(new(10,10))};
var equalArmed=Source.Project(input with{Slot2=equalItem},domain);
events.Clear();sampled=Source.Sample(equalArmed,domain,0,3,Rand,Lcg);
Check(sampled.Values==new DualAttackSample(15,10,0)&&events.Count==0,"mode3_equal_actor_and_raw_no_draw");
events.Clear();sampled=Source.Sample(broken,domain,0,0,Rand,Lcg);
Check(sampled.Values==new DualAttackSample(7,17,1)&&events.SequenceEqual(new[]{"lcg100","lcg100","rand"}),"broken_raw_weapon_still_sampled");
Throws<InvalidDataException>(()=>Source.Sample(armed,domain,0,0,Rand,_=>100),"probability_result_out_of_bound_rejected");
var legacy=WeaponSource.SampleAttackAndWeapon(armed.Physical,armed.Magic,0,0,ResolvedAttackOverride.Maximum,spear,()=>7);
Check(legacy==new DualAttackSample(35,17,2),"existing_resolved_override_api_preserved");
int resolverCalls=0;
var late=WeaponSource.SampleAttackAndWeaponResolving(armed.Physical,armed.Magic,0,0,()=>{resolverCalls++;return ResolvedAttackOverride.Midpoint;},spear,()=>7);
Check(late==new DualAttackSample(25,17,2)&&resolverCalls==1,"new_resolver_original_position");
Console.WriteLine($"FINAL PASS checks={checks}; original_native_executed=false; live_profile_tested=false");
