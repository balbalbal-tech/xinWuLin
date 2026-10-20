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
}
