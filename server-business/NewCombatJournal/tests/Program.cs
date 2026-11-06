using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using XinWuLin.NewCombatArena;
using XinWuLin.NewCombatProfile;
using XinWuLin.NewCombatJournal;
using XinWuLin.SourceAlignedDamage;

internal static class Program
{
    private static readonly Guid Scenario=Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid A=Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid B=Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly List<string> Names=[];
    private static readonly List<object> Children=[];
    private static int assertions,stores;
    private static string fixtureRoot="";
    private static void Check(bool yes,string name){assertions++;if(!yes)throw new InvalidOperationException(name);}
    private static void Case(string name,Action test){test();Names.Add(name);Console.WriteLine($"JOURNAL_PASS {Names.Count} {name}");}
    private static Guid Id(int i)=>new(i,0,0,new byte[8]);
    private static JournalDefinition Definition(uint seed=0,int limit=1024)=>new(Scenario,A,1,B,1,seed,limit);
    private static string Parent(string name){string p=Path.Combine(fixtureRoot,name);Directory.CreateDirectory(p);return p;}
    private static JournalStore Create(string name,uint seed=0,int limit=1024)
    {var r=JournalStore.CreateNew(Parent(name),Definition(seed,limit));Check(r.Accepted&&r.Store is not null,"create:"+r.Code);stores++;return r.Store!;}
    private static JournalStore Reopen(JournalStore s)
    {var r=JournalStore.OpenExisting(s.StorePath);Check(r.Accepted&&r.Store is not null,"reopen:"+r.Code);return r.Store!;}
    private static ArenaSnapshot Read(JournalStore s)
    {var r=s.Read();Check(r.Accepted&&r.Snapshot is not null,"read:"+r.Code);return r.Snapshot!;}
    private static ActorSnapshot Actor(ArenaSnapshot s,Guid id)=>s.Actors.Single(x=>x.CharacterId==id);
    private static AttackCommand Command(JournalStore store,int id,long time)
    {var s=Read(store);return new(Id(id),Scenario,A,B,s.Revision,Actor(s,A).Revision,Actor(s,B).Revision,time);}
    private static JournalAttackResult Commit(JournalStore s,AttackCommand c)
    {var r=s.Attack(c);Check(r.Outcome==JournalOutcome.Committed&&r.Receipt is not null&&r.Snapshot is not null,"commit:"+r.Code);return r;}
    private static string State(JournalStore s)=>JsonSerializer.Serialize(Read(s));
    private static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static object[] Loaded()=>new[]{typeof(Program).Assembly,typeof(JournalStore).Assembly,typeof(TestArena).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}
        .Select(a=>(object)new{name=a.GetName().Name,path=a.Location,mvid=a.ManifestModule.ModuleVersionId,sha256=Hash(File.ReadAllBytes(a.Location))}).ToArray();
    private static string Inventory(string root)
    {
        var rows=Directory.EnumerateFiles(root).OrderBy(x=>x,StringComparer.Ordinal).Select(p=>new{name=Path.GetFileName(p),bytes=new FileInfo(p).Length,
            hash=Path.GetFileName(p)=="writer.lock"?"zero-size-lock-not-read":Hash(File.ReadAllBytes(p))});
        return JsonSerializer.Serialize(rows);
    }
    private static string CloneStore(JournalStore source,string caseName)
    {
        string p=Path.Combine(Parent(caseName),Path.GetFileName(source.StorePath));Directory.CreateDirectory(p);
        foreach(string file in Directory.EnumerateFiles(source.StorePath))
        {
            string dest=Path.Combine(p,Path.GetFileName(file));
            if(Path.GetFileName(file)=="writer.lock"){Check(new FileInfo(file).Length==0,"source_lock_zero");File.WriteAllBytes(dest,[]);}
            else File.Copy(file,dest,false);
        }return p;
    }
    private static Process StartChild(params string[] args)
    {
        var info=new ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        info.ArgumentList.Add(typeof(Program).Assembly.Location);foreach(string a in args)info.ArgumentList.Add(a);
        return Process.Start(info)??throw new InvalidOperationException("child_start_failed");
    }
    private static int FinishChild(Process process,string name)
    {
        if(!process.WaitForExit(10000)){process.Kill(true);process.WaitForExit();throw new InvalidOperationException("child_timeout:"+name);}
        string stdout=process.StandardOutput.ReadToEnd(),stderr=process.StandardError.ReadToEnd();int code=process.ExitCode;
        File.WriteAllText(Path.Combine(fixtureRoot,name+".stdout.log"),stdout);File.WriteAllText(Path.Combine(fixtureRoot,name+".stderr.log"),stderr);
        Children.Add(new{name,exitCode=code,stdout,stderr});process.Dispose();return code;
    }
    private static void WaitFile(string path)
    {
        var watch=Stopwatch.StartNew();while(!File.Exists(path)){if(watch.ElapsedMilliseconds>5000)throw new InvalidOperationException("child_gate_timeout");Thread.Sleep(10);}
    }
    private static int Child(string[] args)
    {
        string mode=args[0],path=args[1],witness=args[2];
        File.WriteAllText(witness,JsonSerializer.Serialize(new{mode,loaded=Loaded()}));
        var opened=JournalStore.OpenExisting(path);if(!opened.Accepted){Console.WriteLine(opened.Code);return 2;}
        var store=opened.Store!;
        if(mode is "crash-before" or "crash-after")
        {
            if(mode=="crash-before")JournalTestHooks.AfterStageFlushed=_=>Environment.Exit(90);
            else JournalTestHooks.AfterPublished=_=>Environment.Exit(91);
            var result=store.Attack(Command(store,2,750));Console.WriteLine(JsonSerializer.Serialize(result));return 3;
        }
        string ready=args[3],gate=args[4],output=args[5];int id=int.Parse(args[6],CultureInfo.InvariantCulture);
        var command=Command(store,id,0);File.WriteAllText(ready,"ready");WaitFile(gate);
        var r=store.Attack(command);File.WriteAllText(output,JsonSerializer.Serialize(r));return 0;
    }
    public static int Main(string[] args)
    {
        if(args.Length>0&&args[0] is "crash-before" or "crash-after" or "race")return Child(args);
        bool passed=false;string? failure=null;
        try
        {
            if(args.Length!=3)throw new InvalidOperationException("repository_root_fixture_root_result_path_required");
            fixtureRoot=args[1];Directory.CreateDirectory(fixtureRoot);
            Case("pinned_dependencies_and_embedded_source_fingerprint",()=>{
                var pins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(args[0],"server-business/NewCombatJournal/tests/dependency-pins.json")))!;
                Check(pins.Count==8,"eight_dependency_files");foreach(var p in pins)Check(Hash(File.ReadAllBytes(Path.Combine(args[0],p.Key)))==p.Value,"dependency_pin");
                string joined=string.Concat(pins.OrderBy(x=>x.Key,StringComparer.Ordinal).Select(p=>p.Key+" "+p.Value+"\n"));Check(Hash(System.Text.Encoding.UTF8.GetBytes(joined))==JournalStore.SourceFingerprint,"embedded_fingerprint");
            });
            Case("create_new_and_restart_replays_current_hp_seed_and_receipts",()=>{
                var s=Create("restart");var first=Command(s,1,0);Commit(s,first);string before=State(s);s=Reopen(s);Check(State(s)==before&&Actor(Read(s),B).CurrentHp==80,"first_restart_current_hp");
                Commit(s,Command(s,2,750));s=Reopen(s);Check(Actor(Read(s),B).CurrentHp==60&&Read(s).Revision==2,"second_restart_not_fresh_hp");
                string disk=Inventory(s.StorePath),state=State(s);var replay=s.Attack(first);Check(replay.Outcome==JournalOutcome.Replay&&State(s)==state&&Inventory(s.StorePath)==disk,"persistent_replay_no_write");
                var conflict=s.Attack(first with{LogicalTimeMilliseconds=1});Check(conflict.Outcome==JournalOutcome.Rejected&&conflict.Code=="command_id_conflict"&&Inventory(s.StorePath)==disk,"persistent_conflict_no_write");
            });
            Case("miss_and_rejection_survive_restart_without_extra_draws",()=>{
                var s=Create("miss",12);var c=Command(s,1,0);var r=Commit(s,c);Check(r.Receipt!.Arithmetic.Outcome==DamageOutcome.Miss&&Actor(Read(s),B).CurrentHp==100&&Actor(Read(s),B).Revision==0,"persisted_miss");
                s=Reopen(s);string before=State(s),disk=Inventory(s.StorePath);var stale=s.Attack(c with{CommandId=Id(2)});Check(stale.Outcome==JournalOutcome.Rejected&&stale.Code=="arena_revision_mismatch"&&State(s)==before&&Inventory(s.StorePath)==disk,"stale_no_file_or_rng_change");
                var cooldown=s.Attack(Command(s,3,749));Check(cooldown.Outcome==JournalOutcome.Rejected&&cooldown.Code=="cooldown_pending"&&Inventory(s.StorePath)==disk,"cooldown_no_write");
            });
            Case("foreign_existing_destinations_and_wrong_paths_are_not_overwritten",()=>{
                string parent=Parent("foreign"),path=Path.Combine(parent,JournalStore.DirectoryPrefix+Scenario.ToString("N"));Directory.CreateDirectory(path);string canary=Path.Combine(path,"OLD-SAVE-CANARY.txt");File.WriteAllText(canary,"synthetic-canary-not-an-actual-user-save");string hash=Hash(File.ReadAllBytes(canary));
                var r=JournalStore.CreateNew(parent,Definition());Check(!r.Accepted&&r.Code=="destination_exists"&&Hash(File.ReadAllBytes(canary))==hash,"foreign_directory_intact");Check(Directory.EnumerateFiles(parent).Count()==0,"no_parent_claim_on_existing_destination");
                string wrong=Parent("old-style-path");File.WriteAllText(Path.Combine(wrong,"canary"),"synthetic");string before=Inventory(wrong);var open=JournalStore.OpenExisting(wrong);Check(!open.Accepted&&open.Code=="not_a_new_journal_path"&&Inventory(wrong)==before,"wrong_namespace_rejected");
                var again=JournalStore.CreateNew(Parent("restart"),Definition());Check(!again.Accepted&&again.Code=="destination_exists","existing_new_store_not_reset");
            });
            Case("partial_creation_and_pending_files_never_become_commits",()=>{
                string parent=Parent("partial-create"),root=Path.Combine(parent,JournalStore.DirectoryPrefix+Scenario.ToString("N"));Directory.CreateDirectory(root);File.WriteAllBytes(Path.Combine(root,"writer.lock"),[]);
                Check(!JournalStore.OpenExisting(root).Accepted&&!JournalStore.CreateNew(parent,Definition()).Accepted,"partial_create_not_reset");
                var s=Create("orphan");Commit(s,Command(s,1,0));string before=State(s);File.WriteAllText(Path.Combine(s.StorePath,".pending-"+Id(55).ToString("N")+".json"),"partial");
                Check(State(Reopen(s))==before,"unpublished_pending_ignored");Commit(s,Command(s,2,750));Check(Actor(Read(s),B).CurrentHp==60,"pending_not_promoted");
            });
            Case("corrupt_schema_hash_gap_and_truncated_records_reject_without_repair",()=>{
                var valid=Create("valid-for-corruption");Commit(valid,Command(valid,1,0));
                foreach(string kind in new[]{"schema","hash","truncated","gap","unknown"}){
                    string copy=CloneStore(valid,"corrupt-"+kind);string first=Path.Combine(copy,"00000000000000000001.json");
                    if(kind=="schema"){string m=Path.Combine(copy,"manifest.json");var n=JsonNode.Parse(File.ReadAllText(m))!;n["Schema"]=999;File.WriteAllText(m,n.ToJsonString());}
                    else if(kind=="hash"){var n=JsonNode.Parse(File.ReadAllText(first))!;n["PayloadHash"]="bad";File.WriteAllText(first,n.ToJsonString());}
                    else if(kind=="truncated")File.WriteAllText(first,"{\"Schema\":1");
                    else if(kind=="gap")File.Move(first,Path.Combine(copy,"00000000000000000002.json"),false);
                    else File.WriteAllText(Path.Combine(copy,"unexpected.txt"),"unrecognized");
                    string before=Inventory(copy);var r=JournalStore.OpenExisting(copy);Check(!r.Accepted&&r.Store is null&&r.Snapshot is null&&Inventory(copy)==before,"corrupt_fail_closed:"+kind);
                }
            });
            Case("symlink_roots_and_entries_reject_without_following_them",()=>{
                string target=Parent("link-target"),link=Path.Combine(fixtureRoot,"link-parent");Directory.CreateSymbolicLink(link,target);var r=JournalStore.CreateNew(link,Definition());Check(!r.Accepted&&r.Code=="directory_not_plain_or_symlink"&&Directory.EnumerateFileSystemEntries(target).Count()==0,"symlink_parent_rejected");
                var s=Create("link-entry");string canary=Path.Combine(Parent("link-canary"),"data");File.WriteAllText(canary,"synthetic-foreign-file");File.CreateSymbolicLink(Path.Combine(s.StorePath,"unexpected-link"),canary);string before=Hash(File.ReadAllBytes(canary));Check(!JournalStore.OpenExisting(s.StorePath).Accepted&&Hash(File.ReadAllBytes(canary))==before,"symlink_entry_rejected");
            });
            Case("unavailable_writer_lock_returns_without_mutating_data",()=>{
                var s=Create("held-lock");var c=Command(s,1,0);string before=Inventory(s.StorePath);
                using(var locked=new FileStream(Path.Combine(s.StorePath,"writer.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None)){
                    var r=s.Attack(c);Check(r.Outcome==JournalOutcome.LockUnavailable&&r.Receipt is null,"held_lock_not_started");Check(!s.Read().Accepted,"held_lock_read_unavailable");}
                Check(Inventory(s.StorePath)==before&&Read(s).Revision==0,"held_lock_no_mutation");
            });
            Case("process_exit_before_publish_preserves_prior_committed_state",()=>{
                var s=Create("crash-before");Commit(s,Command(s,1,0));string before=State(s);string witness=Path.Combine(fixtureRoot,"crash-before.witness.json");
                int code=FinishChild(StartChild("crash-before",s.StorePath,witness),"crash-before");Check(code==90,"intentional_before_exit90");s=Reopen(s);Check(State(s)==before&&Actor(Read(s),B).CurrentHp==80,"crash_before_prior_prefix");
                Commit(s,Command(s,2,750));Check(Actor(Read(s),B).CurrentHp==60&&Read(s).Revision==2,"retry_after_readback_once");
            });
            Case("process_exit_after_publish_recovers_and_replay_does_not_double_damage",()=>{
                var s=Create("crash-after");Commit(s,Command(s,1,0));var second=Command(s,2,750);string witness=Path.Combine(fixtureRoot,"crash-after.witness.json");
                int code=FinishChild(StartChild("crash-after",s.StorePath,witness),"crash-after");Check(code==91,"intentional_after_exit91");s=Reopen(s);Check(Actor(Read(s),B).CurrentHp==60&&Read(s).Revision==2,"crash_after_committed_prefix");
                string before=State(s),disk=Inventory(s.StorePath);var replay=s.Attack(second);Check(replay.Outcome==JournalOutcome.Replay&&State(s)==before&&Inventory(s.StorePath)==disk,"postcrash_replay_once");
            });
            Case("postpublish_exception_is_unknown_until_verified_recovery",()=>{
                var s=Create("unknown");var c=Command(s,1,0);JournalTestHooks.AfterPublished=_=>throw new IOException("intentional-after-publish");JournalAttackResult r;
                try{r=s.Attack(c);}finally{JournalTestHooks.AfterPublished=null;}
                Check(r.Outcome==JournalOutcome.OutcomeUnknown&&r.Receipt is null&&r.Snapshot is null,"uncertain_not_reported_success");s=Reopen(s);Check(Actor(Read(s),B).CurrentHp==80&&Read(s).Revision==1,"unknown_recovery_read");var replay=s.Attack(c);Check(replay.Outcome==JournalOutcome.Replay&&Actor(Read(s),B).CurrentHp==80,"unknown_replay_no_second_commit");
            });
            Case("two_process_writers_serialize_and_duplicate_identity_survives_restart",()=>{
                foreach(bool duplicate in new[]{false,true}){
                    string tag=duplicate?"duplicate-process":"competing-process";var s=Create(tag);string gate=Path.Combine(fixtureRoot,tag+".gate");var processes=new List<Process>();var outputs=new List<string>();
                    try{
                        for(int i=0;i<2;i++){
                            string ready=Path.Combine(fixtureRoot,tag+i+".ready"),output=Path.Combine(fixtureRoot,tag+i+".result.json");outputs.Add(output);
                            processes.Add(StartChild("race",s.StorePath,Path.Combine(fixtureRoot,tag+i+".witness.json"),ready,gate,output,(duplicate?1:i+1).ToString(CultureInfo.InvariantCulture)));WaitFile(ready);
                        }File.WriteAllText(gate,"go");for(int i=0;i<processes.Count;i++)Check(FinishChild(processes[i],tag+i)==0,"writer_child_exit0");processes.Clear();
                    }finally{foreach(var p in processes){if(!p.HasExited)p.Kill(true);p.Dispose();}}
                    var results=outputs.Select(p=>JsonSerializer.Deserialize<JournalAttackResult>(File.ReadAllText(p))!).ToArray();Check(results.Count(r=>r.Outcome==JournalOutcome.Committed)==1,"one_persisted_winner");
                    s=Reopen(s);Check(Read(s).Revision==1&&Read(s).ReceiptCount==1&&Actor(Read(s),B).CurrentHp==80,"one_crossprocess_state_change");
                    var replay=s.Attack(new(Id(1),Scenario,A,B,0,0,0,0));if(duplicate)Check(replay.Outcome==JournalOutcome.Replay,"duplicate_after_restart_replay");
                    else Check(results.Any(r=>r.Outcome is JournalOutcome.LockUnavailable or JournalOutcome.Rejected),"competing_loser_no_commit");
                }
            });
            Case("receipt_capacity_and_lethal_replay_persist_without_new_death_event",()=>{
                var limited=Create("capacity",limit:1);var first=Command(limited,1,0);Commit(limited,first);limited=Reopen(limited);string disk=Inventory(limited.StorePath);var denied=limited.Attack(Command(limited,2,750));Check(denied.Outcome==JournalOutcome.Rejected&&denied.Code=="receipt_capacity_reached"&&Inventory(limited.StorePath)==disk,"capacity_reject");Check(limited.Attack(first).Outcome==JournalOutcome.Replay,"capacity_replay");
                var lethal=Create("death");AttackCommand? last=null;for(int i=1;i<=5;i++){last=Command(lethal,i,(i-1)*750);Commit(lethal,last);lethal=Reopen(lethal);}Check(Actor(Read(lethal),B).CurrentHp==0&&Read(lethal).Revision==5,"five_hits_persist_to_death");string before=State(lethal),files=Inventory(lethal.StorePath);var replay=lethal.Attack(last);Check(replay.Outcome==JournalOutcome.Replay&&replay.Receipt!.TargetDied&&State(lethal)==before&&Inventory(lethal.StorePath)==files,"historical_lethal_flag_not_new_transition");
            });
            Case("child_loaded_assemblies_match_parent_test_build",()=>{
                var parent=Loaded().Select(x=>JsonSerializer.SerializeToElement(x)).ToDictionary(x=>x.GetProperty("name").GetString()!,x=>x);
                var witnesses=Directory.EnumerateFiles(fixtureRoot,"*.witness.json").ToArray();Check(witnesses.Length==6,"six_child_witnesses");foreach(string p in witnesses){using var doc=JsonDocument.Parse(File.ReadAllBytes(p));foreach(var a in doc.RootElement.GetProperty("loaded").EnumerateArray()){var expected=parent[a.GetProperty("name").GetString()!];Check(a.GetProperty("sha256").GetString()==expected.GetProperty("sha256").GetString()&&a.GetProperty("mvid").GetString()==expected.GetProperty("mvid").GetString(),"child_loaded_binary_matches");}}
            });
            passed=true;
        }
        catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
        var report=new{passed,cases=Names.Count,assertions,stores,names=Names,children=Children,failure,loaded=Loaded(),scope="Isolated NEW filesystem journal and process-restart recovery only. No old user save, Host, real authentication, directory fsync/power-loss proof or hostile-filesystem guarantee."};
        string text=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});Console.WriteLine(text);if(args.Length==3)File.WriteAllText(args[2],text+Environment.NewLine);return passed?0:1;
    }
}
