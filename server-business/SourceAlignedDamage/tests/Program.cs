using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.SourceAlignedDamage;
using Jianxia2.BusinessHost.Training;
using GsFoundation.EquipmentAttackSource;

internal static class Program
{
    private static readonly List<string> Names = [];
    private static int vectors, assertions;
    private static KnownNumber K(int n) => new(n, InputOrigin.TestFixture, "explicit-differential-fixture-not-live-stats");
    private static int V(KnownNumber n) => n.Value!.Value;
    private static void Check(bool condition, string name)
    { assertions++; if (!condition) throw new InvalidOperationException(name); }
    private static void Case(string name, Action action)
    { action(); Names.Add(name); Console.WriteLine("DAMAGE_PASS " + Names.Count + " " + name); }
    private static DamageInput Fixture(int minimum=60, int maximum=101) => new(
        PhysicalDamageDomain.KnownUnarmedNoSpecialStatesV1, new(K(minimum), K(maximum)),
        new(K(100),K(0),K(0),K(0),K(10),K(10),K(5),K(95)), new(K(4),K(3),K(10)), new(K(0),K(0)),
        new(K(0),K(0),K(0),K(0),K(0),K(0)), new(K(0),K(0)), new(K(0),K(0),K(0)), K(100));
    private static DamageInput AlwaysHit(DamageInput x) => x with { Hit=x.Hit with { MinimumRate=K(100),MaximumRate=K(100) } };
    private sealed record OracleResult(bool Hit, int Rate, uint Seed, int ExternalDraws, int? Sample,
        SettlementResult? Settlement, List<ProbabilityStep> Draws);
    private static OracleResult Oracle(DamageInput x, RandomInput random)
    {
        var h=x.Hit; var d=x.Defense; var c=x.Critical; uint seed=random.ProbabilitySeed; var draws=new List<ProbabilityStep>();
        ProbabilityDraw Draw(string stage, int threshold)
        {
            uint before=seed; var draw=TrainingArithmetic.DrawProbability(seed,threshold); seed=draw.NextSeed;
            draws.Add(new(stage,before,seed,draw.Draw,threshold,draw.Passed)); return draw;
        }
        int rate=TrainingArithmetic.HitRate(new(V(h.Hit),V(h.Dodge),V(h.Bonus),V(h.Reduction),V(h.CoefficientA),V(h.CoefficientB),V(h.MinimumRate),V(h.MaximumRate)));
        if(!Draw("hit",rate).Passed) return new(false,rate,seed,0,null,null,draws);
        var sample=EquipmentAttackSource.SampleAttackAndWeaponResolving(new(V(x.Attack.Minimum),V(x.Attack.Maximum)),default,0,0,
            ()=>{Draw("maximum_override_zero",0);Draw("midpoint_override_zero",0);return ResolvedAttackOverride.None;},
            new(true,0,false,0,0,0,0,0),()=>random.ExternalAttackDraw??throw new InvalidOperationException("oracle_external_required"));
        Draw("factor_always",100); uint beforeCritical=seed;
        var result=TrainingArithmetic.ResolveSettlement(new(TrainingArithmeticContract.NewWantedOrdinaryV1,
            sample.Attack,V(d.Fixed),V(d.Percent),V(d.PenetrationPercent),V(x.Series.Attacker),V(x.Series.Target),
            new(V(c.ChanceAddA),V(c.ChanceAddB),V(c.ChanceReduction),V(c.DamageAddA),V(c.DamageAddB),V(c.DamageReduction)),
            new(V(x.Destiny.AttackerBonus),V(x.Destiny.TargetReduction)),V(x.TargetHp),V(x.Caller.GroupPercent),V(x.Caller.CallerPercent),V(x.Caller.CallerFlat)),seed);
        var critical=result.CriticalDraw; seed=result.NextSeed;
        draws.Add(new("critical",beforeCritical,seed,critical.Draw,result.CriticalChance,critical.Passed));
        return new(true,rate,seed,sample.ExternalRandDraws,sample.Attack,result,draws);
    }
    private static void Compare(DamageInput x, RandomInput random)
    {
        vectors++; string before=JsonSerializer.Serialize(x); var expected=Oracle(x,random);var result=PhysicalDamageResolver.Resolve(x,random);
        Check(result.Accepted,"valid_vector_rejected");Check(result.HitRate==expected.Rate,"hit_rate");
        Check(result.Outcome==(expected.Hit?DamageOutcome.Hit:DamageOutcome.Miss),"outcome");
        Check(result.SeedBefore==random.ProbabilitySeed&&result.SeedAfter==expected.Seed,"seed_tail");
        Check(result.ProbabilityTrace.SequenceEqual(expected.Draws)&&result.ProbabilityDraws==expected.Draws.Count,"draw_order");
        Check(result.ExternalDraws==expected.ExternalDraws&&result.ExternalDrawUsed==(expected.ExternalDraws==0?null:random.ExternalAttackDraw),"external_draw_consumption");
        Check(result.SampledAttack==expected.Sample,"sample");Check(result.Inputs.Length==27,"all_numeric_provenance");
        Check(result.HpBefore==V(x.TargetHp),"hp_before");
        if(expected.Settlement is {} e)
        {
            var s=result.Settlement!;Check(s is not null,"settlement_missing");
            Check(s!.Attack==e.FactorValue&&s.PreDefense==e.PreDefenseDamage,"factor_corrections");
            Check(s.FixedDefenseAfterPenetration==e.FixedDefenseAfterPenetration&&s.PercentageDefense==e.PercentageDefense&&s.TotalDefense==e.TotalDefense&&s.AppliedDefense==e.AppliedDefense,"defense_stages");
            Check(s.AfterDefense==e.DamageAfterDefense&&s.SeriesFactor==e.SeriesFactor&&s.AfterSeries==e.DamageAfterSeries,"series_stages");
            Check(s.CriticalChance==e.CriticalChance&&s.CriticalBonus==e.CriticalBonus&&s.AfterCritical==e.DamageAfterCritical,"critical_stages");
            Check(s.DestinyPerThousand==e.DestinyPerThousand&&s.AfterDestiny==e.DamageAfterDestiny&&s.AfterMinimum==e.DamageAfterMinimum,"destiny_stages");
            Check(result.Damage==e.Damage&&result.HpAfter==e.HpAfter,"hp_settlement");
        }
        else Check(result.Damage==0&&result.HpAfter==V(x.TargetHp)&&result.Settlement is null,"miss_no_damage");
        Check(JsonSerializer.Serialize(x)==before,"input_not_mutated");
        Check(JsonSerializer.Serialize(result)==JsonSerializer.Serialize(PhysicalDamageResolver.Resolve(x,random)),"deterministic_repeat");
    }
    private static void Reject(DamageInput? x, RandomInput random, string code)
    {
        var r=PhysicalDamageResolver.Resolve(x,random);Check(!r.Accepted&&r.Code.StartsWith(code,StringComparison.Ordinal),"reject_code_"+r.Code);
        Check(r.SeedAfter==random.ProbabilitySeed&&r.ProbabilityDraws==0&&r.ExternalDraws==0&&r.ProbabilityTrace.IsEmpty,"reject_no_draw_effect");
        Check(r.Damage==0&&r.HpAfter is null&&r.Settlement is null,"reject_no_hp_result");
    }
    public static int Main(string[] args)
    {
        bool passed=false;string? failure=null;
        try
        {
            if(args.Length!=2)throw new InvalidOperationException("repository_root_and_result_path_required");
            var pins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(args[0],"server-business/SourceAlignedDamage/tests/source-pins.json")))!;
            Case("exact_reference_source_pins",()=>{foreach(var p in pins)Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(args[0],p.Key)))).Equals(p.Value,StringComparison.OrdinalIgnoreCase),"reference_pin_"+p.Key);});
            Case("equal_pair_does_not_require_external_random",()=>{
                foreach(int n in new[]{0,1,25,100}){var x=AlwaysHit(Fixture(n,n));Compare(x,new(0,null));var r=PhysicalDamageResolver.Resolve(x,new(0,null));Check(r.ExternalDraws==0&&r.ProbabilityDraws==(n==0?3:5),"equal_pair_draw_count");}
            });
            Case("source_upper_endpoint_exclusive",()=>{
                var x=AlwaysHit(Fixture(18,36));foreach(int n in new[]{0,17,18,int.MaxValue}){Compare(x,new(123,n));Check(PhysicalDamageResolver.Resolve(x,new(123,n)).SampledAttack==18+n%18,"exclusive_sample");}
            });
            Case("miss_only_consumes_hit_draw",()=>{
                var x=Fixture() with{Hit=Fixture().Hit with{MinimumRate=K(0),MaximumRate=K(0)}};Compare(x,new(uint.MaxValue,null));var r=PhysicalDamageResolver.Resolve(x,new(uint.MaxValue,null));Check(r.ProbabilityDraws==1&&r.Outcome==DamageOutcome.Miss,"miss_count");
            });
            Case("defense_series_critical_destiny_boundaries",()=>{
                foreach(int defense in new[]{0,4,100})foreach(int percent in new[]{0,3,100})foreach(int penetration in new[]{0,50,100})foreach(int series in Enumerable.Range(0,7)){
                    var x=AlwaysHit(Fixture(99,100)) with{Defense=new(K(defense),K(percent),K(penetration)),Series=new(K(series),K(6-series)),Critical=new(K(100),K(0),K(0),K(300),K(0),K(0)),Destiny=new(K(series%2==0?999:-999),K(0))};Compare(x,new((uint)(series+defense),17));}
            });
            Case("caller_truncation_and_lethal_clipping",()=>{
                foreach(int hp in new[]{1,2,19,25,100})foreach(int group in new[]{-50,0,17})foreach(int flat in new[]{0,1,100}){var x=AlwaysHit(Fixture(25,25)) with{Caller=new(K(group),K(13),K(flat)),TargetHp=K(hp)};Compare(x,new(44,null));var r=PhysicalDamageResolver.Resolve(x,new(44,null));Check(r.Damage>=1&&r.Damage<=hp,"clip_range");}
            });
            Case("all_27_unknown_fields_reject_including_zero_values",()=>{
                int fields=0;var original=Fixture();foreach(var section in typeof(DamageInput).GetProperties()){
                    if(section.PropertyType==typeof(KnownNumber)){var x=JsonSerializer.Deserialize<DamageInput>(JsonSerializer.Serialize(original))!;section.SetValue(x,default(KnownNumber));Reject(x,new(7,1),"unknown_input:");fields++;}
                    else if(section.PropertyType.IsClass){foreach(var field in section.PropertyType.GetProperties().Where(p=>p.PropertyType==typeof(KnownNumber))){var x=JsonSerializer.Deserialize<DamageInput>(JsonSerializer.Serialize(original))!;field.SetValue(section.GetValue(x),default(KnownNumber));Reject(x,new(7,1),"unknown_input:");fields++;}}
                }Check(fields==27,"unknown_count");
            });
            Case("provenance_and_domain_are_explicit",()=>{
                var x=Fixture();Reject(null,new(1,null),"input_missing");Reject(x with{Domain=PhysicalDamageDomain.Unknown},new(1,1),"explicit_known");Reject(x with{Hit=null!},new(1,1),"input_section_missing");
                foreach(var bad in new[]{new KnownNumber(0,InputOrigin.Unknown,"unknown"),new KnownNumber(0,InputOrigin.ServerSnapshot,""),new KnownNumber(0,(InputOrigin)99,"invalid"),new KnownNumber(null,InputOrigin.SourceConfiguration,"missing"),new KnownNumber(0,InputOrigin.ServerSnapshot,new string('x',257))})Reject(x with{Defense=x.Defense with{Fixed=bad}},new(1,1),"unknown_input:");
                var temporary=x with{Defense=x.Defense with{Fixed=new(0,InputOrigin.NewTemporary,"NEW-explicit-zero-test-only")}};var r=PhysicalDamageResolver.Resolve(temporary,new(1,1));Check(r.Accepted&&r.Inputs.Single(p=>p.Name=="defense.fixed").Origin==InputOrigin.NewTemporary,"temporary_provenance_not_promoted");
            });
            Case("invalid_inputs_and_overflow_leave_no_result",()=>{
                var x=AlwaysHit(Fixture());Reject(x,new(0,null),"external_attack_draw_required");Reject(x,new(0,-1),"external_attack_draw_negative");
                Reject(x with{Attack=new(K(20),K(10))},new(0,1),"outside_new");Reject(x with{TargetHp=K(0)},new(0,1),"outside_new");Reject(x with{Series=new(K(7),K(0))},new(0,1),"outside_new");Reject(x with{Defense=new(K(0),K(101),K(0))},new(0,1),"outside_new");
                Reject(x with{Hit=x.Hit with{Hit=K(1_000_000),CoefficientA=K(1),CoefficientB=K(10_000)}},new(0,1),"outside_source_int32");
                Reject(x with{Attack=new(K(1_000_000),K(1_000_000)),Defense=new(K(0),K(100),K(0))},new(0,null),"outside_source_int32");
            });
            Case("deterministic_fixture_matrix_against_recovered_sources",()=>{
                uint seed=0x12345678;uint Next(){seed=unchecked(seed*1664525u+1013904223u);return seed;}int N(int max)=>(int)(Next()%(uint)max);
                for(int i=0;i<1200;i++){
                    int minimum=N(200),maximum=minimum+N(70);var x=Fixture(minimum,maximum) with{
                        Hit=new(K(N(500)),K(N(200)),K(N(50)-25),K(N(50)-25),K(1+N(20)),K(1+N(20)),K(5),K(95)),
                        Defense=new(K(N(120)),K(N(101)),K(N(101))),Series=new(K(N(7)),K(N(7))),
                        Critical=new(K(N(100)),K(N(30)),K(N(80)),K(N(400)),K(N(50)),K(N(80))),
                        Destiny=new(K(N(800)-400),K(N(300))),Caller=new(K(N(100)-50),K(N(101)),K(N(100))),TargetHp=K(1+N(1000))};Compare(x,new(Next(),N(int.MaxValue)));
                }
            });
            passed=true;
        }
        catch(Exception error){failure=error.ToString();Console.Error.WriteLine(error);}
        var loaded=new[]{typeof(Program).Assembly,typeof(PhysicalDamageResolver).Assembly}.Select(a=>new{
            name=a.GetName().Name,path=a.Location,mvid=a.ManifestModule.ModuleVersionId,
            sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant()
        }).ToArray();
        var report=new{passed,cases=Names.Count,assertions,vectors,names=Names,failure,loaded,scope="Independent finite known-unarmed Type0 arithmetic; actual pinned recovered C# functions are differential references. No native GS execution, live stats, Host integration, save migration or gameplay activation."};
        string output=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});Console.WriteLine(output);if(args.Length==2)File.WriteAllText(args[1],output+Environment.NewLine);return passed?0:1;
    }
}
