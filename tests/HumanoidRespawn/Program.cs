using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

internal static class Program
{
    private static readonly List<string> labels=[];
    private static void Check(bool okay,string label){if(!okay)throw new InvalidDataException(label);labels.Add(label);Console.WriteLine("PASS "+label);}
    private static byte[] Disk(Fixture f)=>File.ReadAllBytes(f.File);
    private static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static CombatTestResult Tick(Fixture f,Func<bool>? ready=null)=>f.Service.TickRespawns(f.Caller,new(QaEnvironment.Catalog,Fixture.Rules),ready??(()=>true));
    private static void Setup(Fixture f)
    {f.Act("level-60");f.Act("learn-all-skills");f.Act("grant-equipment");f.Act("grant-potions");f.Act("grant-appearance-weapons");f.Act("travel-out");}
    private static CombatTestActionRequest Kill(Fixture f,long id)
    {
        CombatTestActionRequest? last=null;int count=0;
        while(f.Combat.Monsters[id].Hp>0&&count++<32)last=f.Cast(id);
        if(f.Combat.Monsters[id].Hp!=0||last is null)throw new InvalidDataException("fixture_actual_kill");return last;
    }
    private static void NoChange(Fixture f,Func<CombatTestResult> action,string label)
    {var b=Disk(f);var live=f.Live();var result=action();Check(!result.Accepted&&b.SequenceEqual(Disk(f))&&live.SequenceEqual(f.Live()),label);}
    private static void RejectCold(string root,byte[] bytes,Action<JsonObject> mutate,string label)
    {
        string path=Path.Combine(root,label);Directory.CreateDirectory(path);var node=JsonNode.Parse(bytes)!.AsObject();mutate(node);
        var raw=System.Text.Encoding.UTF8.GetBytes(node.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));File.WriteAllBytes(Path.Combine(path,"business-world.json"),raw);
        bool rejected=false;try{using var store=QaEnvironment.OpenStore(path,true,Fixture.Rules);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or JsonException){rejected=true;}
        Check(rejected&&raw.SequenceEqual(File.ReadAllBytes(Path.Combine(path,"business-world.json"))),label);
    }
    private static JsonObject Combat(JsonObject n)=>n["CombatTestWorld"]!["Players"]!["1"]!["Combat"]!.AsObject();
    public static int Main(string[] args)
    {
        if(args.Length!=5)throw new ArgumentException("tree,fresh report,mode,old-five-save,old-seven-save");
        string root=Path.GetFullPath(args[1]);if(Directory.Exists(root))throw new IOException("fresh_report_required");Directory.CreateDirectory(root);
        string? error=null;bool passed=false;
        try
        {
            QaEnvironment.Initialize(Path.GetFullPath(args[0]));
            switch(args[2])
            {case "lifecycle":Lifecycle(root,args[3],args[4]);break;case "atomic":Atomic(root);break;case "batch":Batch(root);break;default:throw new ArgumentException("exact_mode");}
            passed=true;
        }
        catch(Exception e){error=e.ToString();Console.WriteLine("FAIL "+e.GetType().Name+":"+e.Message);}
        finally
        {
            var files=Directory.GetFiles(root,"business-world.json",SearchOption.AllDirectories).Order().Select(p=>new{path=Path.GetRelativePath(root,p),bytes=new FileInfo(p).Length,sha256=Sha(File.ReadAllBytes(p))}).ToArray();
            File.WriteAllBytes(Path.Combine(root,"RESULT.json"),JsonSerializer.SerializeToUtf8Bytes(new{passed,mode=args[2],checks=labels.Count,labels,error,files,authenticationAndPlacementAreFixtureInputs=true,tcpTested=false},new JsonSerializerOptions{WriteIndented=true}));
        }
        Console.WriteLine((passed?"PASS ":"FAIL ")+"humanoid_respawn_group");return passed?0:1;
    }
    private static void Lifecycle(string root,string five,string seven)
    {
        foreach(var source in new[]{(five,5),(seven,7)})
        {
            byte[] old=File.ReadAllBytes(source.Item1);string path=Path.Combine(root,"legacy-"+source.Item2);Directory.CreateDirectory(path);File.WriteAllBytes(Path.Combine(path,"business-world.json"),old);
            using var f=new Fixture(path,false);Check(f.View().Combat!.Monsters.Count==source.Item2&&Disk(f).SequenceEqual(old),"legacy_"+source.Item2+"_cold_bytes");
            NoChange(f,()=>Tick(f),"legacy_"+source.Item2+"_timer_no_upgrade");
            var prefix=JsonSerializer.SerializeToUtf8Bytes(f.Combat.Resolutions,BusinessStore.Json);int count=f.Combat.Resolutions.Count;
            f.Act("reset-monsters");Check(f.Combat.DeploymentId==CombatTestDeployment.HumanoidField&&f.Combat.Monsters.Count==40,"legacy_"+source.Item2+"_explicit_reset_40");
            Check(prefix.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(f.Combat.Resolutions.Take(count).ToList(),BusinessStore.Json)),"legacy_"+source.Item2+"_history_prefix_preserved");
            string coldPath=Path.Combine(root,"legacy-"+source.Item2+"-cold");Directory.CreateDirectory(coldPath);File.WriteAllBytes(Path.Combine(coldPath,"business-world.json"),Disk(f));
            using var cold=QaEnvironment.OpenStore(coldPath,true,Fixture.Rules);Check(cold.State.CombatTestWorld!.Players[1].Combat!.Monsters.Count==40,"legacy_"+source.Item2+"_upgraded_cold_replay");
        }
        string main=Path.Combine(root,"lifecycle");CombatTestActionRequest killed;long due;int generation;long revision;byte[] after;
        using(var f=new Fixture(main,true))
        {
            Setup(f);Check(f.Combat.Monsters.Count==40&&f.Combat.Monsters.Values.Count(x=>x.TemplateKey=="无赖")==36,"fresh_40_with_36_original_rogues");
            killed=Kill(f,105006);var m=f.Combat.Monsters[105006];generation=m.Generation;revision=m.Revision;due=m.RespawnDueUnixMs!.Value;
            Check(due==f.Clock.UnixMs+10000&&m.Hp==0,"actual_death_saved_exact_10_second_deadline");
            f.Clock.Set(due-1);NoChange(f,()=>Tick(f),"early_tick_no_write");f.Clock.Set(due);NoChange(f,()=>Tick(f,()=>false),"scene_not_ready_no_write");
            var p=f.Store.State.AdventurePlayers[1];var a=f.Store.State.Gameplay.Actors[1];long ar=a.Revision,pr=p.Revision,tr=f.View().Revision;int hp=p.Hp,mp=f.View().Mana,st=f.View().Stamina;uint rng=f.Combat.RandomSeed;long cooldown=f.Combat.CooldownUntilMs;string epoch=f.Combat.Epoch;
            var other=f.Combat.Monsters.Where(x=>x.Key!=105006).ToDictionary(x=>x.Key,x=>JsonSerializer.Serialize(x.Value,BusinessStore.Json));
            Check(Tick(f) is{Accepted:true,Saved:true,WasReplay:false},"due_respawn_saved");m=f.Combat.Monsters[105006];
            Check(m.Generation==generation+1&&m.Revision==revision+1&&m.Hp==m.MaxHp&&m.RespawnDueUnixMs is null,"only_target_generation_revision_restore");
            Check(other.All(x=>x.Value==JsonSerializer.Serialize(f.Combat.Monsters[x.Key],BusinessStore.Json)),"other_39_targets_unchanged");
            Check(a.Revision==ar&&p.Revision==pr&&p.Hp==hp&&f.View().Mana==mp&&f.View().Stamina==st&&f.View().Revision==tr+1&&f.Combat.RandomSeed==rng&&f.Combat.CooldownUntilMs==cooldown&&f.Combat.Epoch==epoch,"player_resources_rng_epoch_unchanged");
            Check(f.Combat.Respawns is{Count:1}&&f.Combat.Respawns![0].AfterReceiptCount==f.Store.State.CombatTestWorld!.Players[1].Receipts.Count,"system_row_at_actual_receipt_cursor");
            Check(f.Combat.Events[^1] is{Kind:"Respawn",SkillId:0,SkillLevel:0,Damage:0,HpBefore:0} e&&e.HpAfter==m.MaxHp&&e.TargetGeneration==m.Generation&&e.PlayerHpBefore==e.PlayerHpAfter&&e.ManaBefore==e.ManaAfter,"respawn_event_exact");
            NoChange(f,()=>Tick(f),"same_tick_no_duplicate");f.Clock.Set(due+86400000);NoChange(f,()=>Tick(f),"long_gap_alive_no_periodic_refill");
            var before=Disk(f);Check(f.Service.Command(f.Caller,killed) is{Accepted:true,Saved:true,WasReplay:true}&&before.SequenceEqual(Disk(f)),"old_saved_kill_nonce_only_replays");
            var stale=f.Request("cast-skill") with{SkillId=killed.SkillId,SkillLevel=1,CombatEpoch=f.Combat.Epoch,TargetId=105006,TargetGeneration=generation,ExpectedTargetRevision=revision};
            NoChange(f,()=>f.Service.Command(f.Caller,stale),"new_request_old_target_generation_rejected");
            var replacement=f.Cast(105006);
            Check(replacement.TargetGeneration==generation+1&&f.Combat.Events.Last().OperationId==replacement.OperationId&&f.Combat.Events.Last().EventId==f.Combat.LastEventId,"new_generation_real_cast_keeps_immediate_receipt_tail");
            Kill(f,105007);long second=f.Combat.Monsters[105007].RespawnDueUnixMs!.Value;f.Clock.Set(second);
            Check(Tick(f) is{Accepted:true,Saved:true}&&f.Combat.Respawns!.Count==2,"second_cursor_timer_after_original_command");after=Disk(f);
        }
        using(var f=new Fixture(main,false))
        {
            Check(Disk(f).SequenceEqual(after)&&f.Combat.Respawns!.Count==2,"cold_reopen_full_interleaved_history");f.Clock.Set(due+172800000);NoChange(f,()=>Tick(f),"relogin_alive_does_not_respawn_again");
            int max=f.Combat.Monsters.Values.Max(x=>x.Generation);f.Act("reset-monsters");Check(f.Combat.Monsters.Values.All(x=>x.Generation==max+1&&x.Revision==1&&x.Hp==x.MaxHp&&x.RespawnDueUnixMs is null),"full_reset_uses_max_generation_plus_one");
            Kill(f,105006);due=f.Combat.Monsters[105006].RespawnDueUnixMs!.Value;f.Act("travel-return");f.Clock.Set(due+50000);NoChange(f,()=>Tick(f),"town_retained_dead_roster_no_timer");
            f.Act("travel-out");Check(f.Combat.Monsters.Values.All(x=>x.Hp==x.MaxHp&&x.RespawnDueUnixMs is null),"next_departure_new_wave_not_offline_loop");
        }
        string offline=Path.Combine(root,"offline-dead");byte[] dead;
        using(var f=new Fixture(offline,true))
        {
            Setup(f);Kill(f,105006);due=f.Combat.Monsters[105006].RespawnDueUnixMs!.Value;dead=Disk(f);
        }
        using(var f=new Fixture(offline,false))
        {
            Check(dead.SequenceEqual(Disk(f))&&f.Combat.Monsters[105006].Hp==0,"cold_read_dead_does_not_auto_mutate");
            f.Clock.Set(due+7*86400000L);
            Check(Tick(f) is{Accepted:true,Saved:true}&&f.Combat.Respawns is{Count:1}&&f.Combat.Monsters[105006].Generation==2,"late_online_tick_one_respawn_no_missed_interval_loop");
            NoChange(f,()=>Tick(f),"late_online_second_tick_no_write");
            Kill(f,105007);long earlier=f.Combat.Monsters[105007].RespawnDueUnixMs!.Value;
            f.Clock.Set(earlier+5000);Kill(f,105008);f.Clock.Set(earlier);
            NoChange(f,()=>Tick(f),"clock_before_latest_receipt_rejected_without_write");
            f.Clock.Set(earlier+20000);Check(Tick(f) is{Accepted:true,Saved:true}&&f.Combat.Respawns![^1].Targets.Count==2,"clock_recovered_due_batch_once");
        }
        RejectCold(root,after,n=>Combat(n)["Respawns"]![0]!["AfterReceiptCount"]=0,"tamper_timer_cursor_rejected");
        RejectCold(root,after,n=>Combat(n)["Respawns"]![0]!["UnixMs"]=1,"tamper_timer_timestamp_rejected");
        RejectCold(root,after,n=>Combat(n)["Respawns"]![0]!["Targets"]![0]!["BeforeGeneration"]=999,"tamper_prior_generation_rejected");
        RejectCold(root,after,n=>Combat(n)["Respawns"]![0]!["Targets"]![0]!["DueUnixMs"]=1,"tamper_deadline_rejected");
        RejectCold(root,after,n=>Combat(n)["Respawns"]![0]!["OperationId"]=new string('f',32),"tamper_system_identity_rejected");
        RejectCold(root,after,n=>Combat(n)["Respawns"]!.AsArray().RemoveAt(0),"tamper_missing_timer_rejected");
        RejectCold(root,after,n=>Combat(n)["Monsters"]!["105006"]!["Generation"]=1,"tamper_live_generation_rejected");
    }
    private static void Atomic(string root)
    {
        using(var f=new Fixture(Path.Combine(root,"admission-and-bounds"),true))
        {
            Setup(f);Kill(f,105006);f.Clock.Set(f.Combat.Monsters[105006].RespawnDueUnixMs!.Value);
            f.Authorized=false;NoChange(f,()=>Tick(f),"unauthenticated_owner_has_no_timer");f.Authorized=true;
            f.OtherSaved=false;NoChange(f,()=>Tick(f),"other_pending_business_blocks_timer");f.OtherSaved=true;
            byte[] saved=Disk(f),live=f.Live();var combat=new CombatTestCombatService(QaEnvironment.Catalog,Fixture.Rules);
            OnlineState Copy()=>JsonSerializer.Deserialize<OnlineState>(live,BusinessStore.Json)!;
            // Independent synthetic candidate-domain probes. They are not Saved
            // histories; each calls the real admission arithmetic and never Store.
            var n=Copy();n.CombatTestWorld!.Players[1].Combat!.Monsters[105006].Generation=1_000_000;
            Check(combat.PrepareRespawn(n,1,f.Clock.UnixMs)=="combat_test_respawn_capacity"&&n.CombatTestWorld!.Players[1].Combat!.Monsters[105006].Hp==0,"candidate_generation_cap_no_activation");
            n=Copy();n.CombatTestWorld!.Players[1].Combat!.Monsters[105006].Revision=1_000_000_000;
            Check(combat.PrepareRespawn(n,1,f.Clock.UnixMs)=="combat_test_respawn_capacity"&&n.CombatTestWorld!.Players[1].Combat!.Monsters[105006].Hp==0,"candidate_monster_revision_cap_no_activation");
            n=Copy();n.CombatTestWorld!.Players[1].Combat!.LastEventId=1_000_000_000;
            Check(combat.PrepareRespawn(n,1,f.Clock.UnixMs)=="combat_test_respawn_capacity"&&n.CombatTestWorld!.Players[1].Combat!.Monsters[105006].Hp==0,"candidate_event_cap_no_activation");
            n=Copy();n.CombatTestWorld!.Players[1].Revision=999_999_998;
            Check(combat.PrepareRespawn(n,1,f.Clock.UnixMs)=="combat_test_respawn_capacity"&&n.CombatTestWorld!.Players[1].Combat!.Monsters[105006].Hp==0,"candidate_test_revision_return_headroom");
            n=Copy();n.CombatTestWorld!.Players[1].Combat!.Respawns=Enumerable.Range(0,1024).Select(_=>new StoredCombatTestRespawn()).ToList();
            Check(combat.PrepareRespawn(n,1,f.Clock.UnixMs)=="combat_test_respawn_capacity"&&n.CombatTestWorld!.Players[1].Combat!.Monsters[105006].Hp==0,"candidate_system_row_bound_no_activation");
            Check(saved.SequenceEqual(Disk(f))&&live.SequenceEqual(f.Live()),"candidate_boundary_probes_did_not_change_actual_saved");
        }
        using(var f=new Fixture(Path.Combine(root,"before-replace"),true))
        {
            Setup(f);Kill(f,105006);long due=f.Combat.Monsters[105006].RespawnDueUnixMs!.Value;f.Clock.Set(due);
            byte[] before=Disk(f),live=f.Live();int gen=f.Combat.Monsters[105006].Generation;
            f.Store.BeforeReplace=()=>throw new IOException("injected_before_replace");var result=Tick(f);f.Store.BeforeReplace=null;
            Check(!result.Accepted&&!result.Saved&&!f.Service.Faulted&&!f.Store.WholeTransitionUnpublished&&before.SequenceEqual(Disk(f))&&live.SequenceEqual(f.Live()),"before_replace_failure_preserves_dead_saved");
            Check(Tick(f) is{Accepted:true,Saved:true}&&f.Combat.Monsters[105006].Generation==gen+1&&f.Combat.Respawns!.Count==1,"definite_failure_later_tick_commits_once");
        }
        string unknown=Path.Combine(root,"after-replace");byte[] committed;
        using(var f=new Fixture(unknown,true))
        {
            Setup(f);Kill(f,105006);f.Clock.Set(f.Combat.Monsters[105006].RespawnDueUnixMs!.Value);byte[] before=Disk(f),live=f.Live();
            f.Store.AfterWholeTransitionReplace=()=>throw new IOException("injected_after_replace");var result=Tick(f);f.Store.AfterWholeTransitionReplace=null;
            committed=Disk(f);
            Check(!result.Accepted&&!result.Saved&&f.Service.Faulted&&f.Store.WholeTransitionUnpublished&&!before.SequenceEqual(committed)&&live.SequenceEqual(f.Live()),"after_replace_unknown_disk_alive_live_dead");
            NoChange(f,()=>Tick(f),"unknown_original_session_does_not_retry");
            bool rejected=false;try{f.Store.Save();}catch(InvalidOperationException){rejected=true;}
            Check(rejected&&committed.SequenceEqual(Disk(f)),"unknown_plain_save_cannot_overwrite_new_disk");
        }
        using(var f=new Fixture(unknown,false))
        {
            Check(f.Combat.Respawns is{Count:1}&&f.Combat.Monsters[105006].Hp==f.Combat.Monsters[105006].MaxHp&&committed.SequenceEqual(Disk(f)),"unknown_cold_reopen_recovers_one_saved_respawn");
            f.Clock.Set(f.Clock.UnixMs+86400000);NoChange(f,()=>Tick(f),"unknown_recovered_alive_has_no_duplicate");
        }
        using(var f=new Fixture(Path.Combine(root,"scene-drift"),true))
        {
            Setup(f);Kill(f,105006);f.Clock.Set(f.Combat.Monsters[105006].RespawnDueUnixMs!.Value);byte[] before=Disk(f);bool ready=true;
            f.Store.BeforeReplace=()=>ready=false;var result=Tick(f,()=>ready);f.Store.BeforeReplace=null;
            Check(!result.Accepted&&before.SequenceEqual(Disk(f))&&f.Combat.Monsters[105006].Hp==0&&!f.Service.Faulted,"scene_readiness_change_before_replace_rejected");
        }
        using(var f=new Fixture(Path.Combine(root,"nested-save"),true))
        {
            Setup(f);Kill(f,105006);f.Clock.Set(f.Combat.Monsters[105006].RespawnDueUnixMs!.Value);bool blocked=false;
            f.Store.BeforeReplace=()=>{try{f.Store.Save();}catch(InvalidOperationException){blocked=true;}};
            var result=Tick(f);f.Store.BeforeReplace=null;
            Check(blocked&&result is{Accepted:true,Saved:true}&&f.Combat.Respawns is{Count:1},"nested_plain_save_blocked_outer_timer_once");
        }
        using(var f=new Fixture(Path.Combine(root,"candidate-drift"),true))
        {
            Setup(f);Kill(f,105006);f.Clock.Set(f.Combat.Monsters[105006].RespawnDueUnixMs!.Value);byte[] before=Disk(f);OnlineState? captured=null;var validator=f.Store.ValidateCombatTestExtra!;
            f.Store.ValidateCombatTestExtra=s=>{validator(s);if(!ReferenceEquals(s,f.Store.State))captured=s;};
            f.Store.BeforeReplace=()=>captured!.CombatTestWorld!.Players[1].Combat!.Monsters[105006].Generation++;
            var result=Tick(f);f.Store.BeforeReplace=null;f.Store.ValidateCombatTestExtra=validator;
            Check(!result.Accepted&&!f.Service.Faulted&&before.SequenceEqual(Disk(f))&&f.Combat.Monsters[105006].Hp==0,"serialized_candidate_changed_before_replace_rejected");
        }
    }
    private static void Batch(string root)
    {
        string path=Path.Combine(root,"all-due");byte[] batch;
        using(var f=new Fixture(path,true))
        {
            Setup(f);
            foreach(long id in f.Combat.Monsters.Keys.Order().ToArray())Kill(f,id);
            Check(f.Combat.Monsters.Values.All(x=>x.Hp==0&&x.RespawnDueUnixMs is not null),"all_40_killed_by_original_executor");
            long due=f.Combat.Monsters.Values.Max(x=>x.RespawnDueUnixMs!.Value);f.Clock.Set(due);
            long rev=f.View().Revision,ar=f.Store.State.Gameplay.Actors[1].Revision,pr=f.Store.State.AdventurePlayers[1].Revision;int receipts=f.Store.State.CombatTestWorld!.Players[1].Receipts.Count;
            Check(Tick(f) is{Accepted:true,Saved:true},"one_batch_40_due_saved");
            Check(f.Combat.Respawns is{Count:1}&&f.Combat.Respawns![0].Targets.Count==40&&f.Combat.Respawns![0].Targets.Select(x=>x.EntityId).SequenceEqual(Enumerable.Range(105001,40).Select(x=>(long)x)),"all_due_set_exact_sorted_40");
            Check(f.Combat.Monsters.Values.All(x=>x.Generation==2&&x.Hp==x.MaxHp&&x.RespawnDueUnixMs is null)&&f.View().Revision==rev+1&&f.Store.State.CombatTestWorld!.Players[1].Receipts.Count==receipts&&f.Store.State.Gameplay.Actors[1].Revision==ar&&f.Store.State.AdventurePlayers[1].Revision==pr,"batch_one_test_revision_no_fake_receipts");
            var view=f.View();Check(f.Combat.Events.Count==Fixture.Rules.RetainedEvents&&view.Combat!.Events.Count==8&&view.Combat!.Events.All(x=>x.Kind=="Respawn")&&view.Combat!.Monsters.All(x=>x.Generation==2),"full_snapshot_repairs_targets_beyond_eight_event_tail");
            for(int page=0;page<view.SkillPageCount;page++)
            {
                var reply=new CombatTestReply{RequestId=new string('a',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=f.Service.View(f.Caller,page)};
                Check(FrameCodec.EncodeJson(CombatTestOp.Reply,reply).Length<=65535,"actual_batch_packet_page_"+page.ToString("00"));
            }
            NoChange(f,()=>Tick(f),"40_alive_second_tick_zero_mutation");batch=Disk(f);
        }
        using(var f=new Fixture(path,false)){Check(batch.SequenceEqual(Disk(f))&&f.Combat.Monsters.Count==40&&f.Combat.Respawns is{Count:1},"40_target_batch_full_cold_replay");}
        RejectCold(root,batch,n=>Combat(n)["Respawns"]![0]!["Targets"]!.AsArray().RemoveAt(0),"tamper_missing_due_target_rejected");
        RejectCold(root,batch,n=>{var a=Combat(n)["Respawns"]![0]!["Targets"]!.AsArray();a.Add(a[0]!.DeepClone());},"tamper_duplicate_due_target_rejected");
        RejectCold(root,batch,n=>Combat(n)["Monsters"]!["105040"]!["RespawnDueUnixMs"]=1,"tamper_alive_deadline_rejected");
        using(var f=new Fixture(Path.Combine(root,"same-cursor"),true))
        {
            Setup(f);Kill(f,105006);long first=f.Combat.Monsters[105006].RespawnDueUnixMs!.Value;Kill(f,105007);long second=f.Combat.Monsters[105007].RespawnDueUnixMs!.Value;
            f.Clock.Set(first);Check(Tick(f) is{Accepted:true,Saved:true}&&f.Combat.Monsters[105007].Hp==0,"due_subset_from_distinct_death_times");
            f.Clock.Set(second);Check(Tick(f) is{Accepted:true,Saved:true}&&f.Combat.Respawns is{Count:2}&&f.Combat.Respawns![0].AfterReceiptCount==f.Combat.Respawns![1].AfterReceiptCount,"two_batches_same_receipt_cursor");
            string coldPath=Path.Combine(root,"same-cursor-cold");Directory.CreateDirectory(coldPath);File.WriteAllBytes(Path.Combine(coldPath,"business-world.json"),Disk(f));using var cold=QaEnvironment.OpenStore(coldPath,true,Fixture.Rules);Check(cold.State.CombatTestWorld!.Players[1].Combat!.Respawns is{Count:2},"same_cursor_full_replay");
        }
    }
}
