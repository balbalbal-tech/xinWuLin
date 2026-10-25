using System.Security.Cryptography;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class JingangSource
{
 internal const int SkillId=2376,DisplaySkillId=11065,Level=1,Type=1,Series=0,UseAr=1,WeaponLimit=1;
 internal const int ManaCost=0,SourceCostGasPoint=2,SubSkillId=2380,SubSkillProbability=30,SubSkillFactorRaw=20;
 internal const int MissileId=634,MissileWaitRaw=6,MissileCount=1,BurstRaw=22,BurstSpeed=150;
 internal const int DamageStage=3,NominalCleanupMilliseconds=866;
 internal const string DamageVector="damage_life_monster,280,280,280,280,280,0,0,0,0,0,0,20,0,100,100";
 internal const string ChildDamageVector="damage_life_monster,350,350,350,350,350,0,0,0,0,0,0,0,0,100,100";
 internal const string RootSha256="203cafbd15ddc7dbbc9ef13e9e7c6f4626156ada4f9574cb2fe4d2417f5d7b60";
 internal const string ChildSha256="8934cc133fd06bc17c666d0213e059bb1ff8dbf99fb151f5db40f3d48e22087a";
 internal const string Boundary="Primary arithmetic preparation only. Source default cost_gas_point2 requires a separately reviewed owner; not free and not existing Shaolin Gas. Unity effect153 triggers Cleanup3 (isMissile), not Cast2. Original sub2380 dispatch/factor20, missile634/selector5 and raw timing are not executed. Channel/Hit audio are empty; fhqgA is missile-only and not played here.";
 internal static void RequireExecutableCostOwner()=>throw new NotSupportedException("jingang_source_cost_owner_not_integrated");
 private static readonly Lazy<bool> Verified=new(()=>{ValidateSource(Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources"));return true;});
 internal static void ValidateSource()=>_=Verified.Value;
 internal static void ValidateSource(string root)
 {
  Require(Path.Combine(root,"jingang","2376.lua"),1412,RootSha256);
  Require(Path.Combine(root,"jingang","2380.lua"),1235,ChildSha256);
  Require(Path.Combine(root,"native","skillfunctions.lua"),7016,"1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818");
  Require(Path.Combine(root,"native","skills.txt"),470245,"6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5");
 }
 private static void Require(string p,int count,string hash){var b=File.ReadAllBytes(p);if(b.Length!=count||Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=hash)throw new InvalidDataException("jingang_original_source_hash");}
 // Independent existing original paths, never config/runtime-skill-sources or
 // MobileSkillRuntimeConfiguration. A NEW cost variant cannot choose damage.
 private static readonly Lazy<IReadOnlyDictionary<int,SourceDamageMonsterParameters>> Configured=new(()=>
 {
  ValidateSource(); // Existing root/child/helper/table byte seals remain mandatory.
  string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
  byte[] helper=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua"));
  var values=new Dictionary<int,SourceDamageMonsterParameters>();
  foreach(int id in new[]{2376,2380})values.Add(id,ReadParameters(id,1,helper,
   File.ReadAllBytes(Path.Combine(root,"jingang",id+".lua"))));
  return new System.Collections.ObjectModel.ReadOnlyDictionary<int,SourceDamageMonsterParameters>(values);
 });
 internal static SourceDamageMonsterParameters Parameters(int source,int level)
 {
  if(source is not(2376 or 2380)||level!=1)throw new NotSupportedException("jingang_parameters_existing_l1_only");
  return Configured.Value[source];
 }
 internal static SourceDamageMonsterParameters ReadParameters(int source,int level,byte[] helper,byte[] script)
 {
  if(source is not(2376 or 2380)||level!=1)throw new NotSupportedException("jingang_parameters_existing_l1_only");
  ArgumentNullException.ThrowIfNull(helper);ArgumentNullException.ThrowIfNull(script);
  if(helper.Length!=7016||Convert.ToHexString(SHA256.HashData(helper)).ToLowerInvariant()!="1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818"||
   script.Length!=(source==2376?1412:1235)||Convert.ToHexString(SHA256.HashData(script)).ToLowerInvariant()!=(source==2376?RootSha256:ChildSha256))
   throw new InvalidDataException("jingang_parameter_original_source_identity");
  if(SourceSkillConfiguration.Current.Require(source).MaxLevel!=1)throw new InvalidDataException("jingang_parameter_original_level");
  var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,1).Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();
  return CompileParameters(source,records);
 }
 internal static SourceDamageMonsterParameters CompileParameters(int source,IReadOnlyList<TumoSourceRecord> records)
 {
  if(source is not(2376 or 2380))throw new NotSupportedException("jingang_parameters_existing_l1_only");
  ArgumentNullException.ThrowIfNull(records);int prefix=source==2376?2:0;
  if(records.Count!=prefix+4)throw new InvalidDataException("jingang_parameter_record_count");
  if(prefix==2&&(records[0]!=new TumoSourceRecord("SKILL_LEVEL_BASE_ATTRIB",1,"skill_sub_skill1_probability,30")||
   records[1]!=new TumoSourceRecord("SKILL_LEVEL_BASE_ATTRIB",2,"skill_sub_skill1_factor,20")))throw new InvalidDataException("jingang_parameter_selector_evidence");
  string[] missile=["missle_vanish_after_collide,1","missle_damage_interval,-1","missle_collide_npc_missle,0"];
  for(int i=0;i<3;i++)if(records[prefix+i]!=new TumoSourceRecord("SKILL_LEVEL_MISSLE_ATTRIB",i+1,missile[i]))
   throw new InvalidDataException("jingang_parameter_missile_evidence");
  // Preserve all five independent A..E coefficients and source probability fields.
  // M remains separately checked by the established monster compiler.
  var value=SourceDamageMonsterParameters.CompileSingle(records);var c=value.Coefficients;
  if(c.F!=0||c.X!=0||c.Y!=0||c.Z!=0)throw new InvalidDataException("jingang_parameter_five_attribute_shape");
  return value;
 }
 internal static FiniteNpcSubSkillDescriptor ChildDescriptor()=>CompileChildDescriptor(Parameters(2380,1));
 internal static FiniteNpcSubSkillDescriptor CompileChildDescriptor(SourceDamageMonsterParameters value)
 {
  ArgumentNullException.ThrowIfNull(value);var c=value.Coefficients;
  // The legacy descriptor can express only one shared A..E coefficient and an
  // unconditional factor probability. Do not silently collapse a richer vector.
  if(c.A!=c.B||c.A!=c.C||c.A!=c.D||c.A!=c.E||c.F!=0||c.X!=0||c.Y!=0||c.Z!=0||
   value.PA!=0||value.PB!=0||value.PC!=0||value.PD!=100)
   throw new InvalidDataException("jingang_child_descriptor_source_shape");
  return new(2380,11065,c.A,value.PX,false,ChildSha256);
 }

}
