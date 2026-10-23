using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
#if !BASELINE_ONLY
void Reject(Action action,string label){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception(label);}
string Outcome(Func<int> action){try{return action().ToString(System.Globalization.CultureInfo.InvariantCulture);}catch(OverflowException){return "overflow";}}
int OldFactor(FactorStats s,int n){checked{int v=n*s.A/100;v+=n*s.B/100;v+=n*s.C/100;v+=n*s.D/100;v+=n*s.E/100;return v;}}
#endif
string resources=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
byte[] helper=File.ReadAllBytes(Path.Combine(resources,"native","skillfunctions.lua"));
foreach(int id in new[]{2336,2337})
{
    string folder=id==2336?"qiongtu":"gunsao";byte[] lua=File.ReadAllBytes(Path.Combine(resources,folder,id+".lua"));
    var source=id==2336?QiongtuSourceConfig.Read(id,1,helper,lua):GunsaoSourceConfig.Read(id,1,helper,lua);
    void Guard(TumoSourceConfiguration c){if(id==2336)QiongtuRootCombatArithmetic.ValidateConfiguration(c);else GunsaoRootCombatArithmetic.ValidateConfiguration(c);}
    Guard(source);Check(true,"actual pinned source and complete guard");
#if !BASELINE_ONLY
    var p=SourceDamageMonsterParameters.Parse(source);int n=id==2336?432:162;
    Check(p.Coefficients==new FactorCoefficients(n,n,n,n,n,0,0,0,0),"actual source coefficient positions");
    Check((p.PA,p.PB,p.PC,p.PD,p.PX)==(0,20,0,100,100),"actual source probability positions");
    int[] values=[int.MinValue,-int.MaxValue/n-1,-int.MaxValue/n,-101,-100,-99,-10,-1,0,1,10,23,99,100,101,int.MaxValue/n,int.MaxValue/n+1,int.MaxValue];
    foreach(int a in values)foreach(int b in values)
    {
        var stats=new FactorStats(a,b,a,b,a);
        Check(Outcome(()=>TrainingArithmetic.Factor(new(stats,p.Coefficients,0,0,1)))==Outcome(()=>OldFactor(stats,n)),"independent old termwise truncation/overflow oracle");
    }
    Check(TrainingArithmetic.Factor(new(new(10,10,10,10,10),p.Coefficients,0,0,1))==(id==2336?215:80),"five separately truncated terms");
    Check(TrainingArithmetic.Probability(new(p.PA,p.PB,p.PC,p.PD,p.PX,0,0,1))==100,"old source chance");
    TumoSourceConfiguration WithRecords(params TumoSourceRecord[] records)=>source with{Records=records};
    void Bad(TumoSourceConfiguration c)=>Reject(()=>SourceDamageMonsterParameters.Parse(c),"malformed parameter input accepted");
    Bad(source with{SkillId=35});Bad(source with{Level=2});Bad(source with{Records=null!});
    Bad(WithRecords(source.Records.Take(4).ToArray()));Bad(WithRecords(source.Records.Concat([source.Records[4]]).ToArray()));
    Bad(WithRecords(source.Records.Reverse().ToArray()));
    foreach(var replacement in new[]{source.Records[4] with{Category="UNKNOWN"},source.Records[4] with{Index=2},source.Records[4] with{Value=null!}})
    {var rows=source.Records.ToArray();rows[4]=replacement;Bad(WithRecords(rows));}
    foreach(string text in new[]{"damage_life", "damage_life_monster",source.Records[4].Value+",0",source.Records[4].Value.Replace("monster,","monster,+"),source.Records[4].Value.Replace("monster,","monster,0"),source.Records[4].Value.Replace("monster,","monster, "),source.Records[4].Value.Replace("monster,"+n,"monster,2147483648")})
    {var rows=source.Records.ToArray();rows[4]=rows[4] with{Value=text};Bad(WithRecords(rows));}
    var cap=source.Records[4].Value.Split(',');cap[7]="1";var capped=source.Records.ToArray();capped[4]=capped[4] with{Value=string.Join(',',cap)};Bad(WithRecords(capped));
    // A structurally valid parameter change still cannot cross the unchanged complete source guard.
    var changed=source.Records.ToArray();changed[4]=changed[4] with{Value=changed[4].Value.Replace(n.ToString(),"123")};Reject(()=>Guard(WithRecords(changed)),"source guard relaxed");
    var swapped=source.Records.ToArray();swapped[4]=swapped[4] with{Value="damage_life_monster,1,2,3,4,5,6,0,8,9,10,11,12,13,14,15"};
    var positions=SourceDamageMonsterParameters.Parse(WithRecords(swapped));
    Check(positions.Coefficients==new FactorCoefficients(1,2,3,4,5,6,8,9,10)&&(positions.PA,positions.PB,positions.PC,positions.PD,positions.PX)==(11,12,13,14,15),"positional mapping no M/X shift");
    Reject(()=>Guard(WithRecords(swapped)),"unsupported values granted authority");
#endif
}
// Pure managed captured fixture; no native actor, world, persistence or listener.
var item=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileWeaponInstancePolicy.Resolve(1009).Fields,123456,1000);
var attributes=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);
var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
var projected=SourceAttack.Project(new(5,0,attributes,new(true,1,true,5,70,1,item.PhysicalPacked,item.MagicPacked),item.Series),domain);
var snapshot=new BladePhysicalAttackSnapshot(1,1,0x6B000001,0x6B000001,8,1,123456,1000,5,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,attributes,projected.Physical,projected.Magic);
var health=MobileBladeRootEnduranceContract.TargetHealth;
// Versioned source-health-v2 fixture. Commit315c144 corrected synthetic144x10 to GS144.
// Validate provenance independently of any optional caller-supplied trace digest.
const string healthConfigurationSha="6f98aa6898d853e056fad15915ea60c3f955ca142852b2b77e0af9c7c96a4f40";
var expectedHealthSource=new SourceTargetHealthDescriptor(
    "5988037fa7f800370581c30c23d3b12a37655a9c","settings/npcs.txt",
    "914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47",699994,
    "无赖",48,"755c855309ad8a6c7100c9c99ab823acc59e7b2015605d409ac8e7609857c252",5,"生命","144",1183,4058);
var expectedHealth=new MobileBladeTargetHealthPolicy("gs-source-health-v2:"+healthConfigurationSha,2,144,1,144);
void RequireHealthFixture(SourceTargetHealthDescriptor descriptor,MobileBladeTargetHealthPolicy policy,string configSha,string resourceName,string runtimeMode,string policyId)
{
    if(descriptor!=expectedHealthSource||policy!=expectedHealth||configSha!=healthConfigurationSha||
        resourceName!="Jianxia2.SourceTargetHealth.v2"||runtimeMode!="gs-mobile-root-source-health-25-8-v2"||policyId!="gs-root-source-health-v2")
        throw new InvalidDataException("Monster trace fixture requires exact GS source-health-v2 identity and HP144; custom trace digest cannot override this gate");
}
void GuardHealth(SourceTargetHealthDescriptor d,MobileBladeTargetHealthPolicy h,string sha=healthConfigurationSha,
    string resource="Jianxia2.SourceTargetHealth.v2",string mode="gs-mobile-root-source-health-25-8-v2",string id="gs-root-source-health-v2")=>RequireHealthFixture(d,h,sha,resource,mode,id);
GuardHealth(SourceTargetHealth.Descriptor,health,SourceTargetHealth.ConfigurationSha256,SourceTargetHealth.ResourceName,
    MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootEnduranceContract.PolicyId);
Check(true,"complete source-health-v2 provenance and policy");
void RejectHealth(Action action){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception("mutated source-health identity accepted");}
foreach(var bad in new[]{expectedHealthSource with{SourceRevision="bad"},expectedHealthSource with{SourcePath="bad"},
    expectedHealthSource with{SourceSha256="bad"},expectedHealthSource with{SourceBytes=1},expectedHealthSource with{TemplateKey="bad"},
    expectedHealthSource with{PhysicalLine=49},expectedHealthSource with{RowSha256="bad"},expectedHealthSource with{Column=6},
    expectedHealthSource with{Header="bad"},expectedHealthSource with{Value="1440"},expectedHealthSource with{DisplayPrototypeId=1},
    expectedHealthSource with{DisplayModelId=1}})RejectHealth(()=>GuardHealth(bad,expectedHealth));
foreach(var bad in new[]{expectedHealth with{Id="bad"},expectedHealth with{Version=1},expectedHealth with{BaseHp=1440},
    expectedHealth with{Multiplier=10},expectedHealth with{MaxHp=1440}})RejectHealth(()=>GuardHealth(expectedHealthSource,bad));
RejectHealth(()=>GuardHealth(expectedHealthSource,expectedHealth,sha:"bad"));
RejectHealth(()=>GuardHealth(expectedHealthSource,expectedHealth,resource:"bad"));
RejectHealth(()=>GuardHealth(expectedHealthSource,expectedHealth,mode:"bad"));
RejectHealth(()=>GuardHealth(expectedHealthSource,expectedHealth,id:"bad"));
using var digest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);int traces=0;
foreach(int id in new[]{2336,2337})foreach(int hp in new[]{1,20,144})foreach(uint seed in Enumerable.Range(0,512).Select(i=>(uint)i).Concat([uint.MaxValue,0x80000000u]))
{
    var t=id==2336?QiongtuRootCombatArithmetic.Resolve(snapshot,hp,seed,99,health,null):GunsaoRootCombatArithmetic.Resolve(snapshot,hp,seed,99,health,null);
    Check(t.PhysicalAttack is {ExternalDrawCount:0,ExternalSeedBefore:99,ExternalSeedAfter:99},"zero external draws retained");
    uint expected=unchecked(seed*3877u+29573u);bool hit=expected%100u<(uint)t.HitRate;
    if(hit){expected=unchecked(expected*3877u+29573u);expected=unchecked(expected*3877u+29573u);}
    Check(t.DrawCount==(hit?3:1)&&t.SeedAfter==expected,"independent old probability LCG schedule");
    Check(t.RawFactor==(id==2336?215:80)&&t.FactorProbability==100,"known original raw/chance retained");
    digest.AppendData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(t)+"\n"));traces++;
}
string traceSha=Convert.ToHexString(digest.GetHashAndReset()).ToLowerInvariant();
if(args.Length>1)throw new ArgumentException("optional exact pre-change trace SHA256 only");
#if !BASELINE_ONLY
// Historical851b5163f7612e9dcb876a4ab1f8fbbf0cc3b193b2698e264dd0e98edeec56ff used HP1440.
// Identical old/current Host probes with fixed[1,20,144] independently reproduce this v2 golden.
const string sourceHealthV2Trace="7ead00b5e945c923cffd45bed4696c6aaabdd5fc0f61caed8e5db94b7d91f7a0";
string expectedTrace=args.Length==1?args[0]:sourceHealthV2Trace;
Check(traceSha==expectedTrace,"full trace digest differs from separately executed pre-change Host");
#endif
Console.WriteLine($"PASS {checks} checks; {traces} complete production traces; traceSha256={traceSha}; no world/network/game execution");
