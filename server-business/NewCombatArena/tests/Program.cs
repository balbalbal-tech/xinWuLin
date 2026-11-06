using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.NewCombatArena;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

internal static class Program
{
    private static readonly Guid Scenario=Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid A=Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid B=Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly List<string> Names=[];
    private static int assertions,criticalPairs,criticalClips,concurrentRounds;
    private static void Check(bool condition,string name){assertions++;if(!condition)throw new InvalidOperationException(name);}
    private static void Case(string name,Action test){test();Names.Add(name);Console.WriteLine($"ARENA_PASS {Names.Count} {name}");}
    private static Guid Id(int n)=>new(n,0,0,new byte[8]);
    private static TestArena Create(int al=1,int bl=1,uint seed=0,int limit=1024)=>TestArena.CreateNewTestArena(Scenario,A,al,B,bl,seed,limit).Arena!;
    private static ActorSnapshot Actor(ArenaSnapshot s,Guid id)=>s.Actors.Single(a=>a.CharacterId==id);
    private static string State(TestArena a)=>JsonSerializer.Serialize(a.ReadSnapshot());
    private static AttackCommand Command(TestArena a,int id,long time=0,Guid? attacker=null)
    {
        var s=a.ReadSnapshot();Guid who=attacker??A,target=who==A?B:A;
        return new(Id(id),Scenario,who,target,s.Revision,Actor(s,who).Revision,Actor(s,target).Revision,time);
    }
    private static AttackReceipt Accept(TestArena a,AttackCommand c)
    {var r=a.Attack(c);Check(r.Accepted&&!r.Replay&&r.Receipt is not null,"commit_expected:"+r.Code);return r.Receipt!;}
    private static void Reject(TestArena a,AttackCommand? c,string code)
    {string before=State(a);var r=a.Attack(c);Check(!r.Accepted&&!r.Replay&&r.Receipt is null&&r.Code==code,"reject_"+code+":"+r.Code);Check(State(a)==before,"rejection_changed_state");}
    private static uint Step(uint seed)=>unchecked(seed*3877u+29573u);
    public static int Main(string[] args)
    {
        bool passed=false;string? failure=null;
        try
        {
            if(args.Length!=2)throw new InvalidOperationException("repository_root_and_result_path_required");
            Case("exact_published_dependency_sources",()=>{
                var pins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(args[0],"server-business/NewCombatArena/tests/dependency-pins.json")))!;
                Check(pins.Count==5,"five_dependency_files");foreach(var p in pins)Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(args[0],p.Key)))).Equals(p.Value,StringComparison.OrdinalIgnoreCase),"dependency_pin");
            });
            Case("new_arena_creation_and_known_unarmed_initial_state",()=>{
                foreach(var r in new[]{TestArena.CreateNewTestArena(Guid.Empty,A,1,B,1,0),TestArena.CreateNewTestArena(Scenario,A,1,A,1,0),TestArena.CreateNewTestArena(Scenario,A,0,B,1,0),TestArena.CreateNewTestArena(Scenario,A,1,B,21,0),TestArena.CreateNewTestArena(Scenario,A,1,B,1,0,0),TestArena.CreateNewTestArena(Scenario,A,1,B,1,0,1025)})Check(!r.Accepted&&r.Arena is null,"bad_creation");
                var s=Create(seed:123).ReadSnapshot();Check(s.ProbabilitySeed==123&&s.Revision==0&&s.LastAcceptedTimeMilliseconds==-1&&s.ReceiptCount==0,"bootstrap_does_not_consume_owner_seed");
                Check(s.Actors.All(a=>a.CurrentHp==100&&a.Revision==0&&a.ReadyAtMilliseconds==0)&&s.AttributeProfileId==NewTestProfile.PolicyId,"initial_snapshots");
            });
            Case("all_400_level_pairs_have_explicit_critical_and_clipping_coverage",()=>{
                for(int al=1;al<=20;al++)for(int bl=1;bl<=20;bl++){
                    var a=Create(al,bl,23);var r=Accept(a,Command(a,1));var s=a.ReadSnapshot();int raw=(25+3*(al-1)-(5+bl-1))*150/100;int maximum=100+10*(bl-1);int expected=Math.Min(Math.Max(raw,1),maximum);
                    Check(r.Arithmetic.Outcome==DamageOutcome.Hit&&r.Arithmetic.Settlement!.CriticalBonus==50,"critical_selected");criticalPairs++;if(raw>maximum)criticalClips++;
                    Check(r.Arithmetic.Damage==expected&&Actor(s,B).CurrentHp==maximum-expected&&r.TargetDied==(expected==maximum),"critical_hp_and_death");
                    Check(s.Revision==1&&Actor(s,A).Revision==1&&Actor(s,B).Revision==1&&s.ReceiptCount==1,"critical_atomic_revisions");
                    uint seed=23;for(int i=0;i<5;i++)seed=Step(seed);Check(s.ProbabilitySeed==seed&&r.Arithmetic.ProbabilityDraws==5&&r.Arithmetic.ExternalDraws==0,"critical_seed_commit");
                }Check(criticalPairs==400&&criticalClips>0,"critical_clip_matrix_nonempty");
            });
            Case("miss_commits_one_seed_and_cooldown_without_target_hp_change",()=>{
                var a=Create(seed:12);var r=Accept(a,Command(a,1));var s=a.ReadSnapshot();Check(r.Arithmetic.Outcome==DamageOutcome.Miss&&r.Arithmetic.Damage==0&&s.ProbabilitySeed==Step(12),"miss_rng");
                Check(Actor(s,B).CurrentHp==100&&Actor(s,B).Revision==0&&Actor(s,A).Revision==1&&Actor(s,A).ReadyAtMilliseconds==750&&s.Revision==1&&s.ReceiptCount==1,"miss_atomic_state");
                Reject(a,Command(a,2,749),"cooldown_pending");Accept(a,Command(a,2,750));Check(a.ReadSnapshot().Revision==2,"cooldown_boundary");
            });
            Case("sequential_damage_never_recreates_fresh_hp_and_death_occurs_once",()=>{
                var a=Create();int damage=0,deaths=0,commands=0;
                while(Actor(a.ReadSnapshot(),B).CurrentHp>0&&commands<100){var before=a.ReadSnapshot();int hp=Actor(before,B).CurrentHp;var r=Accept(a,Command(a,++commands,(commands-1)*750));damage+=r.Arithmetic.Damage;if(r.TargetDied)deaths++;
                    Check(r.Arithmetic.HpBefore==hp&&Actor(a.ReadSnapshot(),B).CurrentHp==hp-r.Arithmetic.Damage,"current_hp_not_initial_hp");
                    var hpInput=r.Arithmetic.Inputs.Single(x=>x.Name=="target.hp");Check(hpInput.Value==hp&&hpInput.Evidence.Contains("@"+Actor(before,B).Revision+":currentHp",StringComparison.Ordinal),"current_hp_evidence");
                    Check(r.Arithmetic.Inputs.All(x=>x.Origin==InputOrigin.NewTemporary),"new_provenance_preserved");}
                Check(damage==100&&deaths==1&&Actor(a.ReadSnapshot(),B).CurrentHp==0&&commands<100,"one_death_total");
                Reject(a,Command(a,101,commands*750),"target_dead");Reject(a,Command(a,102,commands*750,B),"attacker_dead");
            });
            Case("idempotent_replay_after_later_commit_and_conflicting_id",()=>{
                var a=Create();var first=Command(a,1);var receipt=Accept(a,first);Accept(a,Command(a,2,750));string before=State(a);var replay=a.Attack(first);
                Check(replay.Accepted&&replay.Replay&&ReferenceEquals(replay.Receipt,receipt)&&State(a)==before,"replay_does_not_reset_or_double_commit");
                Reject(a,first with{LogicalTimeMilliseconds=1},"command_id_conflict");
            });
            Case("scope_revisions_and_time_reject_without_rng_or_hp_change",()=>{
                var a=Create();var c=Command(a,1);Reject(a,null,"command_required");Reject(a,c with{CommandId=Guid.Empty},"command_id_required");
                Reject(a,c with{ScenarioId=Id(99)},"scenario_mismatch");Reject(a,c with{TargetId=A},"self_target_rejected");Reject(a,c with{TargetId=Id(98)},"participants_not_in_arena");
                Reject(a,c with{ExpectedArenaRevision=1},"arena_revision_mismatch");Reject(a,c with{ExpectedAttackerRevision=1},"attacker_revision_mismatch");Reject(a,c with{ExpectedTargetRevision=1},"target_revision_mismatch");
                Reject(a,c with{LogicalTimeMilliseconds=-1},"logical_time_outside_NEW_domain");Reject(a,c with{LogicalTimeMilliseconds=long.MaxValue},"logical_time_outside_NEW_domain");
                Accept(a,c);Reject(a,c with{CommandId=Id(2)},"arena_revision_mismatch");Accept(a,Command(a,3,100,B));Reject(a,Command(a,4,99),"logical_time_regression");
            });
            Case("bounded_receipts_never_evict_idempotency_history",()=>{
                var a=Create(limit:1);var c=Command(a,1);Accept(a,c);Reject(a,Command(a,2,750),"receipt_capacity_reached");string before=State(a);var replay=a.Attack(c);Check(replay.Accepted&&replay.Replay&&State(a)==before&&a.ReadSnapshot().ReceiptCount==1,"replay_at_capacity");
            });
            Case("competing_versions_and_duplicate_commands_commit_once_in_process",()=>{
                for(int i=0;i<10;i++){
                    var a=Create();var c=Command(a,1);var other=c with{CommandId=Id(2)};var tasks=new[]{Task.Run(()=>a.Attack(c)),Task.Run(()=>a.Attack(other))};Check(Task.WaitAll(tasks,10000),"concurrent_completion");
                    Check(tasks.Count(t=>t.Result.Accepted)==1&&tasks.Count(t=>t.Result.Code=="arena_revision_mismatch")==1&&a.ReadSnapshot().Revision==1&&a.ReadSnapshot().ReceiptCount==1,"one_competing_commit");
                    var duplicate=Create();var same=Command(duplicate,1);var pair=new[]{Task.Run(()=>duplicate.Attack(same)),Task.Run(()=>duplicate.Attack(same))};Check(Task.WaitAll(pair,10000),"duplicate_completion");
                    Check(pair.All(t=>t.Result.Accepted)&&pair.Count(t=>t.Result.Replay)==1&&duplicate.ReadSnapshot().Revision==1&&duplicate.ReadSnapshot().ReceiptCount==1,"duplicate_exactly_once");
                    Check(State(a)==State(duplicate),"competing_and_duplicate_final_states");concurrentRounds++;
                }
            });
            Case("read_snapshots_and_prior_receipts_remain_immutable",()=>{
                var a=Create();var before=a.ReadSnapshot();string initial=JsonSerializer.Serialize(before);var first=Accept(a,Command(a,1));string receipt=JsonSerializer.Serialize(first);Accept(a,Command(a,2,750));
                Check(JsonSerializer.Serialize(before)==initial&&JsonSerializer.Serialize(first)==receipt,"earlier_values_unchanged");Check(a.ReadSnapshot().Revision==2&&before.Revision==0,"fresh_snapshot_not_reused");
            });
            passed=true;
        }
        catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
        var loaded=new[]{typeof(Program).Assembly,typeof(TestArena).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}.Select(a=>new{name=a.GetName().Name,path=a.Location,mvid=a.ManifestModule.ModuleVersionId,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant()}).ToArray();
        var report=new{passed,cases=Names.Count,assertions,criticalPairs,criticalClips,concurrentRounds,names=Names,failure,loaded,scope="Isolated NEW two-character in-memory owner only. Process-local lock/immutable state replacement, no durable store, real authentication, Host integration or old-save access."};
        string output=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});Console.WriteLine(output);if(args.Length==2)File.WriteAllText(args[1],output+Environment.NewLine);return passed?0:1;
    }
}
