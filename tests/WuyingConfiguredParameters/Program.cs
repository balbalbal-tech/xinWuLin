using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject(Action action,string name)
{
    try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException or ArgumentException)
    {checks++;return;}throw new Exception("not rejected: "+name);
}
string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
byte[] helper=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua"));
foreach(var (id,x) in new[]{(42,30),(188,30),(189,85)})
{
    var bytes=File.ReadAllBytes(Path.Combine(root,"wuying",id+".lua"));
    var p=WuyingThreeImpactSource.ReadDamageParameters(id,helper,bytes);
    var records=OriginalManaBatch.ReadLevel(helper,bytes,1,SourceSkillConfiguration.Current.Require(id).MaxLevel!.Value);
    var damage=records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB");
    Check(damage.Value==$"damage_life,0,0,0,0,0,0,0,{x},0,0,0,20,0,100,100","actual Lua record");
    Check(p==SourceSingleXzDamageParameters.Compile(records)&&p==WuyingThreeImpactSource.DamageParameters(id),"actual reader feeds cached compiler");
    Check(p.Coefficients==new FactorCoefficients(0,0,0,0,0,0,x,0,0)&&p.Maximum==0&&p.PA==0&&p.PB==20&&p.PC==0&&p.PD==100&&p.PX==100,"all coefficients");
    var bad=bytes.ToArray();bad[^1]^=1;
    Reject(()=>WuyingThreeImpactSource.ReadDamageParameters(id,helper,bad),"tampered original");
    var badHelper=helper.ToArray();badHelper[^1]^=1;
    Reject(()=>WuyingThreeImpactSource.ReadDamageParameters(id,badHelper,bytes),"tampered helper");
}
foreach(int id in new[]{0,35,52,54,55,56,190,191,99999})
    Reject(()=>WuyingThreeImpactSource.DamageParameters(id),"no additional identity admitted");
var pure=new (string Category,int Index,string Value)[]{("SKILL_MAGIC_DAMAGE_ATTRIB",1,"damage_life,0,0,0,0,0,0,0,33,0,7,0,20,0,100,100")};
var testParameters=SourceSingleXzDamageParameters.Compile(pure);
Check(ActiveSkillArithmetic.ResolveFactor(101,1000,42,testParameters.Coefficients.X,4,3,10,sourceZ:testParameters.Coefficients.Z).Factor==40,"XZ compiler preserves truncate then Z");
foreach(var companion in new[]{"SKILL_MAGIC_STATE_ATTRIB","SKILL_MAGIC_IMME_ATTRIB","SKILL_MAGIC_DAMAGE_ATTRIB"})
    Reject(()=>SourceSingleXzDamageParameters.Compile(pure.Append((companion,2,"state_fetter,0,0,0,0,0,0,0,0,0,0,0,0,0,100,100")).ToArray()),"no skipped companion");
Reject(()=>SourceSingleXzDamageParameters.Compile(pure.Append(("UNKNOWN_EFFECT",1,"ignored")).ToArray()),"unknown category");
Reject(()=>SourceSingleXzDamageParameters.Compile(Array.Empty<(string,int,string)>()),"empty damage");
Reject(()=>SourceSingleXzDamageParameters.Compile(new[]{(pure[0].Category,2,pure[0].Value)}),"wrong damage index");
foreach(string value in new[]{pure[0].Value.Replace("damage_life","damage_knockback"),pure[0].Value.Replace(",33,",",033,"),"damage_life,1,0,0,0,0,0,0,33,0,7,0,20,0,100,100","damage_life,0,0,0,0,0,0,1,33,0,7,0,20,0,100,100"})
    Reject(()=>SourceSingleXzDamageParameters.Compile(new[]{(pure[0].Category,1,value)}),"unsupported/malformed shape");
const uint itemSeed=12345,creation=6789;
var item=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.GloveTemplate,itemSeed,creation);
var attributes=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);
var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
var projected=SourceAttack.Project(new(5,0,attributes,new(true,1,true,0,70,1,item.PhysicalPacked,item.MagicPacked),item.Series),domain);
var snapshot=new LuohanMagicAttackSnapshot(1,1,23456,23456,2,1,itemSeed,creation,0,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,attributes,projected.Physical,projected.Magic);
var health=MobileBladeRootEnduranceContract.TargetHealth;var grant=MobileDachengPassiveContract.Grant;
int hits=0,misses=0;
foreach(uint seed in Enumerable.Range(0,512).Select(x=>(uint)x).Append(uint.MaxValue))
foreach(int hp in new[]{1,17,health.MaxHp})
{
    var actual=WuyingRootCombatArithmetic.Resolve(snapshot,hp,seed,12345,health,grant);
    var legacy=LegacyWuyingRootCombatArithmetic.Resolve(snapshot,hp,seed,12345,health,grant);
    Check(actual==legacy,"whole root trace equals frozen main oracle");
    if(actual.Outcome=="hit")hits++;else if(actual.Outcome=="miss")misses++;
    foreach(int ordinal in new[]{1,2,3})
        Check(WuyingThreeImpactCombatArithmetic.Resolve(ordinal,snapshot,hp,seed,12345,health,grant)==LegacyWuyingThreeImpactCombatArithmetic.Resolve(ordinal,snapshot,hp,seed,12345,health,grant),"whole three trace equals frozen main oracle");
}
Check(hits>0&&misses>0,"hit and miss paths exercised");
foreach(int ordinal in new[]{0,4,190,191})Reject(()=>WuyingThreeImpactCombatArithmetic.Resolve(ordinal,snapshot,health.MaxHp,1,1,health,grant),"ordinal bound");
foreach(var bad in new[]{snapshot with{Detail=3},snapshot with{PlayerLevel=2},snapshot with{SourceGeneration=2},snapshot with{WeaponSerial=0},snapshot with{MagicPacked=snapshot.MagicPacked+1}})
{
    Reject(()=>WuyingRootCombatArithmetic.Resolve(bad,health.MaxHp,1,1,health,grant),"root finite domain preserved");
    Reject(()=>WuyingThreeImpactCombatArithmetic.Resolve(1,bad,health.MaxHp,1,1,health,grant),"three finite domain preserved");
}
Console.WriteLine($"PASS {checks} configured Wuying checks; root hit={hits}, miss={misses}; full 42/188/189 traces equal pinned main; no game/store/listener started.");
