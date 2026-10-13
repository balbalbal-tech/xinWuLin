using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

// Actual production Store/service/cold-read and pure client admission. Authentication,
// scene-ready, clock and canonical positions are bounded fixtures, not a TCP/UI claim.
if(args.Length!=5)throw new ArgumentException("production tree, fresh output, unchanged five/seven/forty seed paths required");
QaEnvironment.Initialize(Path.GetFullPath(args[0]));string output=Path.GetFullPath(args[1]);
if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
var checks=new List<string>();string? failure=null;bool passed=false;
void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks.Add(label);Console.WriteLine("PASS DENSE "+label);}
string Json(object value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
var executor=new CombatTestCombatService(QaEnvironment.Catalog,Fixture.Rules);
string Protected(OnlineState s,uint id)=>Json(new{s.Accounts,s.Characters,s.AdventurePlayers,s.Gameplay,
    s.Training,s.Wanted,s.WantedCombat,s.CombatSkills,s.ActiveSkills,Learned=s.CombatTestWorld!.Players[id].Learned,
    Resources=s.CombatTestWorld.Players[id].Resources,Items=s.CombatTestWorld.Players[id].Items,Receipts=s.CombatTestWorld.Players[id].Receipts});
void Validate(OnlineState state){BusinessStore.Validate(state);foreach(uint id in state.CombatTestWorld!.Players.Keys)executor.Validate(state,id);}
void RejectCold(byte[] good,string label,Action<OnlineState> change)
{
    var altered=JsonSerializer.Deserialize<OnlineState>(good,BusinessStore.Json)!;change(altered);string dir=Path.Combine(output,"reject-"+label);Directory.CreateDirectory(dir);
    byte[] raw=JsonSerializer.SerializeToUtf8Bytes(altered,BusinessStore.Json);File.WriteAllBytes(Path.Combine(dir,"business-world.json"),raw);bool rejected=false;
    try{using var store=QaEnvironment.OpenStore(dir,true,Fixture.Rules);}catch(InvalidDataException){rejected=true;}
    Check(rejected&&File.ReadAllBytes(Path.Combine(dir,"business-world.json")).SequenceEqual(raw),label);
}
try
{
    var plan=QaEnvironment.Catalog.GetSpawnPlan(CombatTestDeployment.HumanoidDense);
    Check(plan.Count==80&&plan.All(m=>m.Definition.Template=="无赖"),"all80_original_humanoid_source");
    Check(plan.Select(m=>m.Id).SequenceEqual(Enumerable.Range(105001,80))&&plan.Select(m=>m.Position).Distinct().Count()==80,"stable_unique_id_and_q16_points");
    foreach(var p in plan)
    {
        Check(CombatTestDeployment.TryBinding(CombatTestDeployment.HumanoidDense,p.Id,out var template,out _,out var model)&&template=="无赖"&&model=="monster_10019","exact_binding_"+p.Id);
        Check(QaEnvironment.Catalog.Navigation.Contains(p.Position)&&QaEnvironment.Catalog.Navigation.TryPlan(CombatTestMapProfile.Arrival,p.PresentationPosition.X,p.PresentationPosition.Z,out _,out _),"actual_native_path_"+p.Id);
    }
    foreach(var old in QaEnvironment.Catalog.GetSpawnPlan(CombatTestDeployment.HumanoidField))
        Check(plan.Single(m=>m.Id==old.Id).Position==old.Position,"old_coordinate_retained_"+old.Id);
    Check(QaEnvironment.Catalog.GetSpawnPlan().Count==5&&QaEnvironment.Catalog.GetSpawnPlan(CombatTestDeployment.HumanoidSeven).Count==7&&QaEnvironment.Catalog.GetSpawnPlan(CombatTestDeployment.HumanoidField).Count==40,"all_historical_catalogs_retained");
    for(int mode=0;mode<3;mode++)
    {
        string label=new[]{"five","seven","forty"}[mode];byte[] original=File.ReadAllBytes(args[2+mode]);string dir=Path.Combine(output,label);Directory.CreateDirectory(dir);File.WriteAllBytes(Path.Combine(dir,"business-world.json"),original);
        byte[] upgraded;
        using(var f=new Fixture(dir,false))
        {
            int oldCount=f.Combat.Monsters.Count;Check(oldCount==new[]{5,7,40}[mode],label+"_actual_legacy_count");
            Check(f.Live().SequenceEqual(original)&&File.ReadAllBytes(f.File).SequenceEqual(original),label+"_cold_read_does_not_rewrite");
            string protectedBefore=Protected(f.Store.State,1),others=Json(f.Store.State.CombatTestWorld!.Players.Where(k=>k.Key!=1));
            var oldView=f.View();int oldMaximum=f.Combat.Monsters.Values.Max(m=>m.Generation);string oldEpoch=f.Combat.Epoch;
            Check(!f.Service.TickRespawns(f.Caller,executor,()=>false).Accepted&&f.Live().SequenceEqual(original),label+"_waits_for_scene_ready");
            f.Authorized=false;Check(!f.Service.TickRespawns(f.Caller,executor,()=>true).Accepted&&f.Live().SequenceEqual(original),label+"_requires_owner");f.Authorized=true;
            f.Store.BeforeReplace=()=>throw new IOException("controlled population pre-replace");
            Check(!f.Service.TickRespawns(f.Caller,executor,()=>true).Accepted&&!f.Store.WholeTransitionUnpublished&&f.Live().SequenceEqual(original)&&File.ReadAllBytes(f.File).SequenceEqual(original),label+"_pre_replace_atomic");f.Store.BeforeReplace=null;
            Check(f.Service.TickRespawns(f.Caller,executor,()=>true) is{Accepted:true,Saved:true},label+"_migration_committed");
            Check(f.Combat.DeploymentId==CombatTestDeployment.HumanoidDense&&f.Combat.Monsters.Count==80&&f.Combat.Monsters.Values.All(m=>m.TemplateKey=="无赖"&&m.Hp==144&&m.Generation==oldMaximum+1),label+"_new80_new_lives");
            Check(f.Combat.Epoch==oldEpoch&&f.Combat.Events.Count==0&&f.Combat.PopulationUpgrade is not null,label+"_same_view_epoch_retired_old_events");
            Check(Protected(f.Store.State,1)==protectedBefore&&Json(f.Store.State.CombatTestWorld.Players.Where(k=>k.Key!=1))==others,label+"_account_character_equipment_skills_others_unchanged");
            var binding=new CombatTestViewBinding(1,1,1,1,"fixture-session","fixture-map",105,10008);var projection=new CombatTestMonsterProjection();
            Check(projection.Bind(binding)&&projection.TryApply(binding,oldView)&&projection.TryApply(binding,f.View())&&projection.Frame!.Monsters.Count==80,label+"_client_admits_real_upgrade");
            Check(!projection.TryApply(binding,oldView),label+"_client_rejects_downgrade");
            upgraded=f.Live();byte[] disk=File.ReadAllBytes(f.File);
            Check(!f.Service.TickRespawns(f.Caller,executor,()=>true).Accepted&&f.Live().SequenceEqual(upgraded)&&File.ReadAllBytes(f.File).SequenceEqual(disk),label+"_repeat_tick_idempotent");
            Validate(f.Store.State);
        }
        using(var cold=new Fixture(dir,false))
        {
            Check(cold.Combat.Monsters.Count==80&&cold.Combat.PopulationUpgrade is not null,label+"_cold_complete_mixed_history_replay");
            long revision=cold.View().Revision;Check(!cold.Service.TickRespawns(cold.Caller,executor,()=>true).Accepted&&cold.View().Revision==revision,label+"_restart_does_not_remigrate");
            string aliveHash=CombatTestWorldSyncCodec.MonsterHash(cold.View());
            cold.Cast(105080);Check(cold.Combat.Monsters[105080].Hp==0,label+"_new_last_target_real_death");
            string deadHash=CombatTestWorldSyncCodec.MonsterHash(cold.View());
            Check(deadHash!=aliveHash&&deadHash==CombatTestWorldSyncCodec.MonsterHash(cold.View()),label+"_world_monster_death_digest_and_idle");
            long due=cold.Combat.Monsters[105080].RespawnDueUnixMs!.Value;int generation=cold.Combat.Monsters[105080].Generation;long targetRevision=cold.Combat.Monsters[105080].Revision;
            Check(due==cold.Combat.Resolutions[^1].UnixMs+10000,label+"_exact_10second_deadline");
            string offline=Path.Combine(output,label+"-offline-death");Directory.CreateDirectory(offline);File.WriteAllBytes(Path.Combine(offline,"business-world.json"),File.ReadAllBytes(cold.File));
            using(var resumed=new Fixture(offline,false))
            {
                Check(resumed.Combat.Monsters[105080] is{Hp:0}&&resumed.Combat.Monsters[105080].RespawnDueUnixMs==due,label+"_dead_save_reopened");
                resumed.Clock.Set(due+3600000);
                Check(resumed.Service.TickRespawns(resumed.Caller,executor,()=>true).Accepted&&resumed.Combat.Monsters[105080].Generation==generation+1,label+"_offline_expiry_respawns_once");
                byte[] once=resumed.Live();Check(!resumed.Service.TickRespawns(resumed.Caller,executor,()=>true).Accepted&&resumed.Live().SequenceEqual(once),label+"_offline_no_catchup_loop");
            }
            cold.Clock.Set(due-1);Check(!cold.Service.TickRespawns(cold.Caller,executor,()=>true).Accepted,label+"_not_early");
            cold.Clock.Set(due);Check(cold.Service.TickRespawns(cold.Caller,executor,()=>true) is{Accepted:true,Saved:true},label+"_respawn_durable_at_deadline");
            Check(cold.Combat.Monsters[105080] is{Hp:144,RespawnDueUnixMs:null}&&cold.Combat.Monsters[105080].Generation==generation+1&&cold.Combat.Monsters[105080].Revision==targetRevision+1,label+"_respawn_one_new_life");
            Check(CombatTestWorldSyncCodec.MonsterHash(cold.View())!=deadHash,label+"_world_respawn_new_generation_digest");
            Check(cold.Combat.Monsters.Where(k=>k.Key!=105080).All(k=>k.Value.Generation==generation),label+"_other79_generations_untouched");
            cold.Act("reset-monsters");cold.Act("travel-return");Check(cold.View().Combat!.Monsters.Count==0,label+"_safe_town_return");cold.Act("travel-out");
            Check(cold.Combat.Monsters.Count==80&&cold.Combat.PopulationUpgrade is not null,label+"_redepart_retains_journal_and80");Validate(cold.Store.State);
        }
        using(var cold=QaEnvironment.OpenStore(dir,true,Fixture.Rules))Check(cold.State.CombatTestWorld!.Players[1].Combat!.Monsters.Count==80,label+"_post_respawn_return_cold_replay");
        RejectCold(upgraded,label+"_bad_migration_generation",s=>s.CombatTestWorld!.Players[1].Combat!.PopulationUpgrade!.BeforeMaximumGeneration++);
        RejectCold(upgraded,label+"_bad_migration_cursor",s=>s.CombatTestWorld!.Players[1].Combat!.PopulationUpgrade!.AfterReceiptCount--);
        RejectCold(upgraded,label+"_bad_humanoid_binding",s=>s.CombatTestWorld!.Players[1].Combat!.Monsters[105001].TemplateKey="小白兔");
        RejectCold(upgraded,label+"_missing80",s=>s.CombatTestWorld!.Players[1].Combat!.Monsters.Remove(105080));
        Check(File.ReadAllBytes(args[2+mode]).SequenceEqual(original),label+"_original_seed_unchanged");
        string town=Path.Combine(output,label+"-town");Directory.CreateDirectory(town);File.WriteAllBytes(Path.Combine(town,"business-world.json"),original);
        using(var f=new Fixture(town,false))
        {
            f.Act("travel-return");byte[] before=f.Live();
            Check(!f.Service.TickRespawns(f.Caller,executor,()=>true).Accepted&&f.Live().SequenceEqual(before)&&f.Combat.PopulationUpgrade is null,label+"_town_never_automigrated");
            f.Act("travel-out");Check(f.Combat.Monsters.Count==80&&f.Combat.PopulationUpgrade is null,label+"_town_next_entry_is_current80");Validate(f.Store.State);
        }
        using(var cold=QaEnvironment.OpenStore(town,true,Fixture.Rules))Check(cold.State.CombatTestWorld!.Players[1].Combat!.Monsters.Count==80,label+"_town_next_entry_cold_replay");
        string unknown=Path.Combine(output,label+"-post-replace");Directory.CreateDirectory(unknown);File.WriteAllBytes(Path.Combine(unknown,"business-world.json"),original);
        using(var f=new Fixture(unknown,false))
        {
            f.Store.AfterWholeTransitionReplace=()=>throw new IOException("controlled population post-replace");
            Check(!f.Service.TickRespawns(f.Caller,executor,()=>true).Accepted&&f.Service.Faulted&&f.Store.WholeTransitionUnpublished&&f.Live().SequenceEqual(original)&&!File.ReadAllBytes(f.File).SequenceEqual(original),label+"_unknown_commit_fail_closed");
        }
        using(var cold=QaEnvironment.OpenStore(unknown,true,Fixture.Rules))Check(cold.State.CombatTestWorld!.Players[1].Combat!.Monsters.Count==80,label+"_unknown_commit_recovers_durable80");
    }
    using(var fresh=new Fixture(Path.Combine(output,"fresh"),true))
    {
        foreach(string action in new[]{"level-60","learn-all-skills","grant-equipment","grant-potions","grant-appearance-weapons","travel-out"})fresh.Act(action);
        Check(fresh.Combat.Monsters.Count==80&&fresh.Combat.PopulationUpgrade is null,"fresh_native80_without_legacy_migration");
        WireAndPages.Run(fresh,Check,output);WorldSyncLifecycle.Run(fresh,Check,output);Validate(fresh.Store.State);
    }
    passed=true;
}
catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
finally{File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,checks=checks.Count,labels=checks,failure,scope="actual Store/service/cold and pure client; fixture auth/ready/clock/position; not TCP or native pixels"},new JsonSerializerOptions{WriteIndented=true}));}
if(!passed)Environment.Exit(1);
