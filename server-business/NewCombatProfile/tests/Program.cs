using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

internal static class Program
{
    private static readonly Guid Scenario = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid Attacker = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid Target = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly List<string> Names = [];
    private static int assertions, vectors;
    private static void Check(bool condition, string name) { assertions++; if (!condition) throw new InvalidOperationException(name); }
    private static void Case(string name, Action test) { test(); Names.Add(name); Console.WriteLine($"PROFILE_PASS {Names.Count} {name}"); }
    private static FreshTestCharacter Actor(Guid id, int level=1) => NewTestProfile.CreateFreshTestCharacter(Scenario,id,level).Character!;
    private static TestAttackProposal Resolve(FreshTestCharacter a, FreshTestCharacter t, uint seed)
    { var r=NewTestProfile.ProposeAttack(a,t,0,0,seed); Check(r.Accepted&&r.Proposal is not null,"proposal_expected");return r.Proposal!; }
    private static uint Step(uint seed) => unchecked(seed*3877u+29573u);
    private static void Reject(ProfileProposalResult r, string code) => Check(!r.Accepted&&r.Code==code&&r.Proposal is null,"reject_"+code);
    public static int Main(string[] args)
    {
        bool passed=false;string? failure=null;var examples=new List<object>();
        try
        {
            if(args.Length!=2)throw new InvalidOperationException("repository_root_and_result_path_required");
            Case("pinned_published_calculator_sources",()=>{
                var pins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(args[0],"server-business/NewCombatProfile/tests/calculator-pins.json")))!;
                foreach(var p in pins)Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(args[0],p.Key)))).Equals(p.Value,StringComparison.OrdinalIgnoreCase),"calculator_pin");
            });
            Case("only_explicit_fresh_test_domain",()=>{
                foreach(var r in new[]{NewTestProfile.CreateFreshTestCharacter(Guid.Empty,Attacker),NewTestProfile.CreateFreshTestCharacter(Scenario,Guid.Empty),NewTestProfile.CreateFreshTestCharacter(Scenario,Attacker,0),NewTestProfile.CreateFreshTestCharacter(Scenario,Attacker,21)})Check(!r.Accepted&&r.Character is null,"invalid_creation");
                var a=Actor(Attacker);Check(a.ProfileId.StartsWith("NEW-",StringComparison.Ordinal)&&a.StorageNamespace=="new-combat-test-v1"&&a.Revision==0,"isolated_identity");
                Check(typeof(FreshTestCharacter).GetConstructors().Length==0&&typeof(TestAttackProposal).GetConstructors().Length==0,"no_public_unverified_constructors");
                Check(typeof(FreshTestCharacter).GetProperties().All(p=>p.SetMethod is null),"snapshot_no_setters");
                Check(typeof(TestAttackProposal).GetMethods().All(m=>m.Name!="Apply"),"no_partial_commit_api");
            });
            Case("NEW_monotonic_level_rules_and_equal_endpoints",()=>{
                for(int level=1;level<=20;level++){
                    var a=Actor(Attacker,level);var s=a.Attributes;Check(s.Attack==25+3*(level-1)&&s.Hit==90+2*(level-1)&&s.Dodge==100+level-1&&s.FixedDefense==5+level-1&&s.MaximumHp==100+10*(level-1),"explicit_level_rules");
                    Check(a.CurrentHp==s.MaximumHp&&a.Level==level,"fresh_hp");var p=Resolve(a,Actor(Target),0);Check(p.Inputs.Attack.Minimum.Value==s.Attack&&p.Inputs.Attack.Maximum.Value==s.Attack,"no_invented_attack_range");
                }
            });
            Case("all_27_values_retain_NEW_provenance_and_owner_evidence",()=>{
                var p=Resolve(Actor(Attacker),Actor(Target),0);Check(p.Arithmetic.Inputs.Length==27&&p.Arithmetic.Inputs.All(x=>x.Origin==InputOrigin.NewTemporary&&x.Evidence.StartsWith(NewTestProfile.PolicyId,StringComparison.Ordinal)),"explicit_new_provenance");
                foreach(string name in new[]{"attack.minimum","attack.maximum","hit.hit"})Check(p.Arithmetic.Inputs.Single(x=>x.Name==name).Evidence.Contains(Attacker.ToString("N"),StringComparison.Ordinal),"attacker_evidence");
                foreach(string name in new[]{"hit.dodge","defense.fixed","target.hp"})Check(p.Arithmetic.Inputs.Single(x=>x.Name==name).Evidence.Contains(Target.ToString("N"),StringComparison.Ordinal),"target_evidence");
                Check(p.Inputs.Critical.ChanceAddA.Value==5&&p.Inputs.Critical.DamageAddA.Value==40,"five_percent_fifty_percent_bonus_new_rules");
            });
            Case("scope_and_revision_fail_closed",()=>{
                var a=Actor(Attacker);var t=Actor(Target);Reject(NewTestProfile.ProposeAttack(null,t,0,0,1),"fresh_test_snapshot_required");Reject(NewTestProfile.ProposeAttack(a,null,0,0,1),"fresh_test_snapshot_required");
                Reject(NewTestProfile.ProposeAttack(a,a,0,0,1),"self_target_rejected");Reject(NewTestProfile.ProposeAttack(a,t,1,0,1),"snapshot_revision_mismatch");Reject(NewTestProfile.ProposeAttack(a,t,0,-1,1),"snapshot_revision_mismatch");
                var other=NewTestProfile.CreateFreshTestCharacter(Guid.Parse("44444444-4444-4444-4444-444444444444"),Target).Character!;Reject(NewTestProfile.ProposeAttack(a,other,0,0,1),"scenario_mismatch");
            });
            Case("fixed_examples_follow_attack_defense_and_critical_not_random_range",()=>{
                uint? normal=null,critical=null,miss=null;
                for(uint seed=0;seed<2000&&(normal is null||critical is null||miss is null);seed++){
                    var r=Resolve(Actor(Attacker),Actor(Target),seed).Arithmetic;
                    if(r.Outcome==DamageOutcome.Miss)miss??=seed;else if(r.Settlement!.CriticalBonus>0)critical??=seed;else if(r.ProbabilityTrace[0].Draw<80)normal??=seed;
                }
                Check(normal.HasValue&&critical.HasValue&&miss.HasValue,"example_seeds_found");
                uint normalSeed=normal.GetValueOrDefault(),criticalSeed=critical.GetValueOrDefault(),missSeed=miss.GetValueOrDefault();
                foreach(var e in new[]{(a:1,t:1,seed:normalSeed,expected:20),(a:2,t:1,seed:normalSeed,expected:23),(a:1,t:2,seed:normalSeed,expected:19),(a:1,t:1,seed:criticalSeed,expected:30),(a:1,t:1,seed:missSeed,expected:0)}){
                    var p=Resolve(Actor(Attacker,e.a),Actor(Target,e.t),e.seed);Check(p.Arithmetic.Damage==e.expected,"example_damage");examples.Add(new{attackerLevel=e.a,targetLevel=e.t,e.seed,damage=p.Arithmetic.Damage,outcome=p.Arithmetic.Outcome.ToString()});
                }
            });
            Case("all_400_level_pairs_and_16_seeds_match_independent_NEW_rules",()=>{
                for(int al=1;al<=20;al++)for(int tl=1;tl<=20;tl++)for(uint initial=0;initial<16;initial++){
                    vectors++;var a=Actor(Attacker,al);var t=Actor(Target,tl);string before=JsonSerializer.Serialize(new{a,t});var p=Resolve(a,t,initial);var r=p.Arithmetic;
                    int rate=Math.Clamp(((90+2*(al-1))*100/(10*(100+tl-1)))*10,5,95);uint seed=Step(initial);bool hit=seed%100<rate;int draws=1,damage=0;
                    if(hit){seed=Step(Step(Step(Step(seed))));draws=5;int afterDefense=Math.Max(25+3*(al-1)-(5+tl-1),0);damage=seed%100<5?afterDefense*150/100:afterDefense;damage=Math.Min(Math.Max(damage,1),100+10*(tl-1));}
                    Check(r.HitRate==rate&&r.Outcome==(hit?DamageOutcome.Hit:DamageOutcome.Miss),"matrix_hit");Check(r.SeedAfter==seed&&r.ProbabilityDraws==draws&&r.ExternalDraws==0&&r.ExternalDrawUsed is null,"matrix_rng");
                    Check(r.Damage==damage&&r.HpBefore==t.CurrentHp&&r.HpAfter==t.CurrentHp-damage,"matrix_hp");
                    Check(p.AttackerId==a.CharacterId&&p.TargetId==t.CharacterId&&p.ScenarioId==Scenario&&p.AttackerRevision==0&&p.TargetRevision==0,"bound_ids_revisions");
                    Check(JsonSerializer.Serialize(new{a,t})==before,"no_snapshot_or_hp_mutation");
                    Check(JsonSerializer.Serialize(p)==JsonSerializer.Serialize(Resolve(a,t,initial)),"deterministic_repeat");
                }
            });
            passed=true;
        }
        catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
        var loaded=new[]{typeof(Program).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}.Select(a=>new{name=a.GetName().Name,path=a.Location,mvid=a.ManifestModule.ModuleVersionId,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant()}).ToArray();
        var report=new{passed,cases=Names.Count,assertions,vectors,names=Names,examples,failure,loaded,scope="Explicit NEW fresh-test-profile input producer and pure attack proposals only. No original live stats, authentication, Host integration, persistence, migration, HP or RNG commit."};
        string output=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});Console.WriteLine(output);if(args.Length==2)File.WriteAllText(args[1],output+Environment.NewLine);return passed?0:1;
    }
}
