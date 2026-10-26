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

var skill=CombatTestCatalog.Definitions.Single(s=>s.SkillId==2107);
Check(CombatTestCombatService.Executable(skill)&&skill.WeaponRequirement==-1&&skill.UseRange==9999&&skill.SkillId!=CombatTestAreaPolicy.SkillId,"existing_generic_csharp_skill_domain");
Check(store.State.CombatTestWorld!.Players[id].SourcePrimary is null&&store.State.AdventurePlayers[id].Inventory.Equipment.Count==0,"source_executor_and_equipment_paths_absent");
time.Ms+=2000;
Check(service.TickRespawns(caller,combat,()=>true).Accepted,"move_before_legal_cast");
var initial=store.State.CombatTestWorld.Players[id].Combat!;
var firstMove=initial.Moves!.Single();long targetId=firstMove.EntityId;
Check(initial.Monsters[targetId].Hp==144&&initial.Monsters[targetId].OuterDefense==4&&initial.RandomSeed==2654435762u,"untouched_original_template_and_initial_rng");
long startRevision=store.State.CombatTestWorld.Players[id].Revision;
int[] expectedHp=[22,22,0];uint[] expectedSeed=[1361127282u,3424972597u,1770954068u];
for(int step=0;step<3;step++)
{
 if(step>0)time.Ms+=rules.CooldownMs;
 var test=store.State.CombatTestWorld.Players[id];var c=test.Combat!;var m=c.Monsters[targetId];var view=service.View(caller)!;
 var request=new CombatTestActionRequest{OperationId=Guid.NewGuid().ToString("N"),Action="cast-skill",Generation=1,
 ExpectedActorRevision=view.ActorRevision,ExpectedPlayerRevision=view.PlayerRevision,ExpectedTestRevision=view.Revision,
 CombatEpoch=c.Epoch,SkillId=2107,SkillLevel=1,TargetId=targetId,TargetGeneration=m.Generation,ExpectedTargetRevision=m.Revision};
 var result=service.Command(caller,request);
 Check(result.Accepted,"legal_cast_"+(step+1)+"_accepted_"+result.Code);
 c=store.State.CombatTestWorld.Players[id].Combat!;
 Check(c.Monsters[targetId].Hp==expectedHp[step]&&c.RandomSeed==expectedSeed[step],"cast_"+(step+1)+"_deterministic_hp_and_rng");
 BusinessStore.Validate(store.State);combat.Validate(store.State,id);Check(true,"cast_"+(step+1)+"_full_replay");
}
var dead=store.State.CombatTestWorld.Players[id].Combat!;var killed=dead.Monsters[targetId];
Check(killed.Hp==0&&killed.RespawnDueUnixMs==time.Ms+10000&&killed.Position==firstMove.To,"legal_death_due_and_moved_position");
Check(dead.Events.Any(e=>e.Kind=="Death"&&e.TargetId==targetId),"legal_death_event");
int beforeGeneration=killed.Generation;long beforeTargetRevision=killed.Revision;
long afterCastsRevision=store.State.CombatTestWorld.Players[id].Revision;
Check(afterCastsRevision==startRevision+3,"cast_receipts_total_order");
time.Ms=killed.RespawnDueUnixMs!.Value;
Check(service.TickRespawns(caller,combat,()=>true).Accepted,"legal_due_respawn_accepted");
var revived=store.State.CombatTestWorld.Players[id].Combat!;var respawn=revived.Respawns!.Single();var alive=revived.Monsters[targetId];
Check(alive.Hp==144&&alive.Generation==beforeGeneration+1&&alive.Revision==beforeTargetRevision+1&&alive.Position==firstMove.To&&alive.RespawnDueUnixMs is null,"legal_respawn_keeps_moved_position_and_advances_life");
Check(respawn.TestRevisionBefore==afterCastsRevision&&respawn.TestRevisionAfter==afterCastsRevision+1,"respawn_total_order_revision");
BusinessStore.Validate(store.State);combat.Validate(store.State,id);Check(true,"legal_move_cast_respawn_full_replay");
// Same timestamp and receipt cursor, later test revision: require deterministic
// system ordering rather than ordering by timestamp alone.
Check(service.TickRespawns(caller,combat,()=>true).Accepted,"post_respawn_move_same_timestamp");
var final=store.State.CombatTestWorld.Players[id].Combat!;var second=final.Moves![1];
Check(second.EntityId==targetId&&second.Generation==beforeGeneration+1&&second.From==firstMove.To&&second.To!=second.From,"post_respawn_step_uses_new_life_and_previous_position");
Check(second.UnixMs==respawn.UnixMs&&second.AfterReceiptCount==respawn.AfterReceiptCount&&second.TestRevisionBefore==respawn.TestRevisionAfter,"same_cursor_same_time_strict_revision_order");
Check(final.RandomSeed==expectedSeed[2],"respawn_and_movement_do_not_draw_rng");
BusinessStore.Validate(store.State);combat.Validate(store.State,id);Check(true,"full_legal_interleave_final_replay");
var before=PreparedWholeTransition.Fingerprint(store.State);
var backward=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(store.State,BusinessStore.Json),BusinessStore.Json)!;
backward.CombatTestWorld!.Players[id].Combat!.Moves![1].TestRevisionBefore=respawn.TestRevisionBefore;
try{BusinessStore.Validate(backward);combat.Validate(backward,id);throw new Exception("system tie admitted");}
catch(InvalidDataException){Check(true,"move_respawn_revision_tie_rejected");}
Check(store.State.ActiveSkillWorld is null&&store.State.ActiveSkills.Count==0&&store.State.CombatSkills.Count==0&&store.State.CombatTestWorld.Players[id].SourcePrimary is null,"no_original_skill_executor_admitted");
Check(!System.Diagnostics.Process.GetCurrentProcess().Modules.Cast<System.Diagnostics.ProcessModule>().Any(m=>m.ModuleName.Contains("lua",StringComparison.OrdinalIgnoreCase)),"no_lua_native_module_loaded");
store.Dispose();
using(var reopened=new BusinessStore(Path.Combine(scratch,"main"),new HashSet<int>(WantedLifecycleWorlds.Default.Append(105)),maps,combatTestEnabled:true))
{
 var recovered=new CombatTestService(reopened,true,(_,_)=>null,_=>null,()=>true,time,rules.Sha256);combat.Validate(reopened.State,id);
 Check(recovered.IsSaved&&PreparedWholeTransition.Fingerprint(reopened.State)==before,"legal_interleave_disk_reload_exact_fingerprint");
}
Console.WriteLine("checks="+checks+"; casts=3; moves=2; respawns=1; no production changes");
sealed class Clock:TimeProvider{internal long Ms=1800000000000;public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeMilliseconds(Ms);}
