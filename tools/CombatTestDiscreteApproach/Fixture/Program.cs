using Jianxia2.Client.Business;
using Jianxia2.BusinessHost.WantedQuest;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;
int checks=0;void Check(bool okay,string name){if(!okay)throw new Exception(name);Console.WriteLine("PASS "+name);checks++;}
var root=args[0];var scratch=args[1];
if(Directory.Exists(scratch)&&Directory.EnumerateFileSystemEntries(scratch).Any())throw new InvalidOperationException("fixture_requires_empty_scratch");
Directory.CreateDirectory(scratch);
var map=CombatTestMapCatalog.Load(Path.Combine(root,CombatTestMapCatalog.ResourceRelativePath));
var nav=AdventureNavigation.Load(Path.Combine(root,AdventureNavigation.ResourceRelativePath));
var maps=new AdventureMapCatalog(nav,null,map.Navigation);
var rules=new CombatTestCombatRules{Approach=new()};rules.Validate();
var time=new Clock();
string rulesFile=Path.Combine(scratch,"rules.json");
foreach(var pair in new[]{("{\"Approach\":{\"MaximumStepp\":0.5}}","unknown"),("{\"Approach\":{\"MaximumStep\":0.5,\"MaximumStep\":0.25}}","duplicate")})
{
 File.WriteAllText(rulesFile,pair.Item1);bool rejected=false;
 try{CombatTestCombatRules.Load(rulesFile);}catch(Exception e)when(e is JsonException or InvalidDataException){rejected=true;}
 Check(rejected,"approach_config_"+pair.Item2+"_rejected");
}
File.WriteAllText(rulesFile,"{\"Approach\":{}}");Check(CombatTestCombatRules.Load(rulesFile).Approach is not null,"explicit_approach_object_opt_in");
File.WriteAllText(rulesFile,"{\"Approach\":null}");Check(CombatTestCombatRules.Load(rulesFile).Sha256==new CombatTestCombatRules().Sha256,"explicit_null_legacy_rules_hash");
var legacy=JsonSerializer.Serialize(new{Rules=new CombatTestCombatRules(),World=new StoredCombatTestWorld(),Combat=new StoredCombatTestCombat()},BusinessStore.Json);
Check(legacy==File.ReadAllText(args[2]),"legacy_default_rules_world_combat_json_bytes");
using(var oldStore=new BusinessStore(Path.Combine(scratch,"old")))
{
 oldStore.EnableCombatTestWorld(true,time.Ms);
 var prior=PreparedWholeTransition.Fingerprint(oldStore.State);int writes=0;oldStore.BeforeReplace=()=>writes++;
 try{oldStore.EnableCombatTestWorld(true,time.Ms,rules.Sha256);throw new Exception("migration allowed");}
 catch(InvalidDataException e){Check(e.Message=="combat_test_approach_fresh_history_required","existing_empty_world_no_migration");}
 Check(writes==0&&PreparedWholeTransition.Fingerprint(oldStore.State)==prior,"migration_rejected_before_write");
}

using var store=new BusinessStore(Path.Combine(scratch,"main"),new HashSet<int>(WantedLifecycleWorlds.Default.Append(105)),maps,combatTestEnabled:true);
var combat=new CombatTestCombatService(map,rules);
var service=new CombatTestService(store,true,(_,_)=>null,_=>null,()=>true,time,rules.Sha256);
store.ValidateCombatTestExtra=s=>{foreach(var id in s.CombatTestWorld!.Players.Keys)combat.Validate(s,id);};
service.ApplyExtraCommand=(s,id,q,now)=>combat.Apply(s,id,q,now);
store.State.Accounts.Add("fixture",new(){Username="fixture",Salt=Convert.ToBase64String(new byte[16]),PasswordHash=Convert.ToBase64String(new byte[32])});store.Save();
string nonce=AdventureInitialPolicy.Digest("fixture-nonce");
uint id=store.CreateAdventurePlayer("fixture",AdventureInitialPolicy.CreationKey("fixture",nonce),nonce,
    AdventureInitialPolicy.RequestDigest("Fixture",1011,"male"),"Fixture",1011,"male",time.GetUtcNow(),(_,_)=>()=>{});
var caller=new CombatTestCaller(id,1,"fixture",1);
CombatTestResult Command(string action,int targetMap=0)
{
 if(CombatTestService.RequiresNpc(action)){var opened=service.Open(caller);if(!opened.Accepted)throw new Exception(opened.Code);}
 var view=service.View(caller)!;
 return service.Command(caller,new(){OperationId=Guid.NewGuid().ToString("N"),Action=action,Generation=1,
 ExpectedActorRevision=view.ActorRevision,ExpectedPlayerRevision=view.PlayerRevision,ExpectedTestRevision=view.Revision,
 MenuToken=view.MenuToken,TargetMap=targetMap});
}
void Accept(string action,int target=0){var r=Command(action,target);if(!r.Accepted)throw new Exception(action+":"+r.Code);}
Accept("level-60");Accept("learn-all-skills");Accept("travel-out",105);
Check(store.State.CombatTestWorld!.ApproachRulesSha256==rules.Sha256,"fresh_world_marked");
Check(store.State.CombatTestWorld.Players[id].Combat!.Moves is {Count:0},"fresh_history_moves_empty");
Check(!combat.HasDueApproach(store.State,id,time.Ms),"first_interval_no_step");
var binding=new CombatTestViewBinding(1,1,id,1,"fixture-session","fixture-map",105,10008);
var client=new CombatTestMonsterProjection();
var priorView=service.View(caller)! with{Combat=combat.Snapshot(store.State,id,time.Ms)};
Check(client.Bind(binding)&&client.TryApply(binding,priorView),"remote_client_accepts_before_snapshot");
time.Ms+=2000;
var first=service.TickRespawns(caller,combat,()=>true);Check(first.Accepted,"first_discrete_step");
var c=store.State.CombatTestWorld.Players[id].Combat!;Check(c.Moves!.Count==1,"one_journal_row");
var afterView=service.View(caller)! with{Combat=combat.Snapshot(store.State,id,time.Ms)};
Check(afterView.ActorRevision==priorView.ActorRevision&&afterView.PlayerRevision==priorView.PlayerRevision&&afterView.Revision==priorView.Revision+1,
 "system_step_changes_only_test_revision");
Check(client.TryApply(binding,afterView),"remote_client_accepts_new_monster_position_revision");
Check(CombatTestWorldSyncCodec.MonsterHash(priorView)!=CombatTestWorldSyncCodec.MonsterHash(afterView),"existing_sync_hash_changes_for_step");
var conflict=new CombatTestMonsterProjection();conflict.Bind(binding);conflict.TryApply(binding,priorView);
Check(!conflict.TryApply(binding,afterView with{Revision=priorView.Revision}),"remote_client_rejects_same_state_revision_position_change");
var moved=c.Monsters[c.Moves[0].EntityId];Check(moved.Position==c.Moves[0].To&&moved.Revision==c.Moves[0].MonsterRevisionBefore+1,"position_revision_committed");
BusinessStore.Validate(store.State);combat.Validate(store.State,id);Check(true,"full_live_and_ledger_validate");
var before=PreparedWholeTransition.Fingerprint(store.State);var bytes=File.ReadAllBytes(Path.Combine(scratch,"main","business-world.json"));
time.Ms+=2000;store.BeforeReplace=()=>throw new IOException("fixture-before-replace");
var failed=service.TickRespawns(caller,combat,()=>true);store.BeforeReplace=null;Console.WriteLine("failure-code="+failed.Code);
Check(!failed.Accepted&&failed.Code=="combat_test_save_failed"&&!service.Faulted&&!store.WholeTransitionUnpublished&&PreparedWholeTransition.Fingerprint(store.State)==before,"definite_failure_live_unchanged");
Check(File.ReadAllBytes(Path.Combine(scratch,"main","business-world.json")).SequenceEqual(bytes),"definite_failure_disk_unchanged");
var retry=service.TickRespawns(caller,combat,()=>true);Console.WriteLine("retry-code="+retry.Code);Check(retry.Accepted,"definite_failure_retry");

Check(!combat.HasDueApproach(store.State,id,time.Ms),"same_time_repeat_throttled");
OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(store.State,BusinessStore.Json),BusinessStore.Json)!;
void Tamper(Action<OnlineState> change,string name)
{
 var copy=Clone();change(copy);
 try{BusinessStore.Validate(copy);combat.Validate(copy,id);throw new Exception("accepted tamper "+name);}
 catch(InvalidDataException){Check(true,name);}
}
Tamper(s=>s.CombatTestWorld!.Players[id].Combat!.Moves![0].To=s.CombatTestWorld.Players[id].Combat!.Moves![0].From,"tampered_step_endpoint");
Tamper(s=>s.CombatTestWorld!.Players[id].Combat!.Moves![0].AfterReceiptCount++,"tampered_cursor");
Tamper(s=>s.CombatTestWorld!.Players[id].Combat!.Moves![0].TestRevisionAfter++,"tampered_total_revision");
Tamper(s=>s.CombatTestWorld!.Players[id].Combat!.Moves![0].UnixMs-=1,"tampered_stamp_digest");
Tamper(s=>s.CombatTestWorld!.Players[id].Combat!.Moves!.Reverse(),"reversed_moves");
Tamper(s=>s.CombatTestWorld!.Players[id].Combat!.Moves=null,"missing_journal");
Tamper(s=>s.CombatTestWorld!.ApproachRulesSha256=null,"missing_world_marker");
Tamper(s=>{var combat=s.CombatTestWorld!.Players[id].Combat!;var m=combat.Monsters[combat.Moves![0].EntityId];m.Position=combat.Moves[0].From;},"final_position_not_replayed");
// Synthetic no-attack respawn fixture: not a claimed legitimate death ledger.
// Test the shared timer row and position contract without resolving any damage.
var synthetic=Clone();var syntheticCombat=synthetic.CombatTestWorld!.Players[id].Combat!;
var syntheticMonster=syntheticCombat.Monsters[syntheticCombat.Moves![0].EntityId];var retainedPosition=syntheticMonster.Position;
syntheticMonster.Hp=0;syntheticMonster.RespawnDueUnixMs=time.Ms+10000;
Check(combat.PrepareRespawn(synthetic,id,time.Ms+10000)=="","synthetic_respawn_preparation");
Check(syntheticMonster.Position==retainedPosition&&syntheticMonster.Hp==syntheticMonster.MaxHp,"respawn_keeps_last_committed_position");
BusinessStore.Validate(synthetic);Check(true,"synthetic_move_respawn_shape_total_order");
try{combat.Validate(synthetic,id);throw new Exception("fabricated death accepted");}
catch(InvalidDataException){Check(true,"synthetic_death_without_command_not_admitted");}
var epoch=store.State.CombatTestWorld!.Players[id].Combat!.Epoch;
Accept("reset-monsters");c=store.State.CombatTestWorld.Players[id].Combat!;
Check(c.Epoch==epoch&&c.Moves!.Count==2&&map.GetSpawnPlan(c.DeploymentId).All(sp=>c.Monsters[sp.Id].Position==sp.Position),"reset_retains_budget_and_returns_to_birth");
combat.Validate(store.State,id);Check(true,"move_reset_order_replay");
time.Ms+=2000;
var staleView=service.View(caller)!;
Check(service.TickRespawns(caller,combat,()=>true).Accepted,"step_after_reset");
var stale=service.Command(caller,new(){OperationId=Guid.NewGuid().ToString("N"),Action="reset-monsters",Generation=1,
 ExpectedActorRevision=staleView.ActorRevision,ExpectedPlayerRevision=staleView.PlayerRevision,ExpectedTestRevision=staleView.Revision});
Check(!stale.Accepted&&stale.Code=="combat_test_revision_stale","stale_command_after_system_step");
// Freeze owner observation at admission: a scene-readiness change before replace
// must discard the unpublished proposal even though a segment was available.
Accept("reset-monsters");time.Ms+=2000;before=PreparedWholeTransition.Fingerprint(store.State);int sceneChecks=0;
var fence=service.TickRespawns(caller,combat,()=>++sceneChecks==1);
Check(!fence.Accepted&&!service.Faulted&&PreparedWholeTransition.Fingerprint(store.State)==before,"scene_fence_discards_private_proposal");
// Same stored marker can reload; neither disabling nor changing configuration
// is a migration. Both reject before writing even with no pending proposal.
int reconfigWrites=0;store.BeforeReplace=()=>reconfigWrites++;
foreach(string? mismatch in new string?[]{null,new string('0',64)})
{
 try{store.EnableCombatTestWorld(true,time.Ms,mismatch);throw new Exception("changed policy allowed");}
 catch(InvalidDataException e){Check(e.Message=="combat_test_approach_fresh_history_required","marked_world_reconfiguration_rejected");}
}
store.BeforeReplace=null;Check(reconfigWrites==0,"reconfiguration_no_write");
// Durable replacement followed by a publication failure: stale memory must NOT
// be checkpointed or retried over the authoritative candidate on disk.
before=PreparedWholeTransition.Fingerprint(store.State);var oldMoves=store.State.CombatTestWorld!.Players[id].Combat!.Moves!.Count;
store.AfterWholeTransitionReplace=()=>throw new IOException("fixture-after-replace");
var uncertain=service.TickRespawns(caller,combat,()=>true);
Check(!uncertain.Accepted&&uncertain.Code=="combat_test_recovery_required"&&service.Faulted&&store.WholeTransitionUnpublished,"uncertain_recovery_latched");
Check(PreparedWholeTransition.Fingerprint(store.State)==before,"uncertain_live_owner_not_published");
var durable=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(Path.Combine(scratch,"main","business-world.json")),BusinessStore.Json)!;
Check(durable.CombatTestWorld!.Players[id].Combat!.Moves!.Count==oldMoves+1,"uncertain_disk_contains_candidate");
BusinessStore.Validate(durable);combat.Validate(durable,id);Check(true,"uncertain_durable_candidate_replays");
var denied=service.TickRespawns(caller,combat,()=>true);Check(!denied.Accepted&&denied.Code=="combat_test_recovery_required","uncertain_retry_blocked");
store.Dispose();
using(var reopened=new BusinessStore(Path.Combine(scratch,"main"),new HashSet<int>(WantedLifecycleWorlds.Default.Append(105)),maps,combatTestEnabled:true))
{
 var recovered=new CombatTestService(reopened,true,(_,_)=>null,_=>null,()=>true,time,rules.Sha256);
 combat.Validate(reopened.State,id);
 Check(recovered.IsSaved&&reopened.State.CombatTestWorld!.Players[id].Combat!.Moves!.Count==oldMoves+1,"explicit_reload_recovers_durable_position");
}
Check(store.State.ActiveSkills.Count==0&&store.State.CombatSkills.Count==0&&store.State.ActiveSkillWorld is null&&
 store.State.CombatTestWorld!.Players[id].SourcePrimary is null&&store.State.CombatTestWorld.Players[id].Items is null&&
 store.State.CombatTestWorld.Players[id].Receipts.All(r=>r.Action is "level-60" or "learn-all-skills" or "travel-out" or "reset-monsters"),"fixture_only_pure_setup_actions_no_cast_source_or_items");
Check(!System.Diagnostics.Process.GetCurrentProcess().Modules.Cast<System.Diagnostics.ProcessModule>().Any(m=>m.ModuleName.Contains("lua",StringComparison.OrdinalIgnoreCase)),"no_lua_native_module_loaded");
Console.WriteLine("checks="+checks);
sealed class Clock:TimeProvider{internal long Ms=1800000000000;public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeMilliseconds(Ms);}
