using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

// Same harness compiles against the unmodified host for legacy-generate, then
// against the candidate for legacy-read. No production historical test hook.
if(args.Length!=3)throw new ArgumentException("SOURCE_ROOT OUTPUT MODE(area|legacy-generate|legacy-read)");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[1]),mode=args[2];
Directory.CreateDirectory(output);var checks=new List<string>();
void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks.Add(label);Console.WriteLine("PASS AREA_HOST "+label);}
QaEnvironment.Initialize(root);var rules=CombatTestCombatRules.Load(null);var clock=new AreaClock();
string save=Path.Combine(output,"private-save");
if(mode=="legacy-read")
{
    using var cold=QaEnvironment.OpenStore(save,true,rules);
    var state=cold.State;var combat=state.CombatTestWorld!.Players.Values.Single().Combat!;
    var old=JsonSerializer.Serialize(combat.Resolutions.Last(),BusinessStore.Json);
    Check(combat.Resolutions.Last().Intent.SkillId==2439&&!JsonDocument.Parse(old).RootElement.TryGetProperty("AreaPolicyId",out _),"actual_old_2439_row_without_area_policy");
    Check(combat.Events.Any(e=>e.SkillId==2439&&e.Kind is "Damage" or "Miss")&&!combat.Events.Any(e=>e.Kind is "AreaDamage" or "AreaMiss"),"cold_legacy_2439_exact_single_impact_replay");
    Check(old==File.ReadAllText(Path.Combine(output,"legacy-row.json")),"old_row_canonical_bytes_unchanged_after_read");
    Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(old)))==File.ReadAllText(Path.Combine(output,"legacy-row.sha256")),"old_row_hash_unchanged_after_read");
    cold.ValidateCombatTestExtra!(state);Check(true,"cold_old2439_full_ledger_validation");
    File.WriteAllText(Path.Combine(output,"legacy-read-report.json"),JsonSerializer.Serialize(checks));return;
}
if(Directory.Exists(save))throw new IOException("fresh_private_save_required");
using(var store=QaEnvironment.OpenStore(save,true,rules))
{
    var caller=new CombatTestCaller(1,1,"areahost",1);
    var service=new CombatTestService(store,true,(who,_)=>who==caller?null:"qa_owner_mismatch",who=>who==caller?null:"qa_contact_mismatch",()=>true,clock);
    QaEnvironment.HookService(service,rules,clock);
    var credentials=PasswordCredentials.Create(Guid.NewGuid().ToString("N"));
    store.State.Accounts.Add(caller.Account,new(){Username=caller.Account,Salt=credentials.Salt,PasswordHash=credentials.Hash});store.Save();
    string nonce=AdventureInitialPolicy.Digest("area-real-service");
    Check(store.CreateAdventurePlayer(caller.Account,AdventureInitialPolicy.CreationKey(caller.Account,nonce),nonce,
        AdventureInitialPolicy.RequestDigest("范围核验",1011,"male"),"范围核验",1011,"male",clock.GetUtcNow(),(_,_)=>()=>{})==1,"created_actual_canonical_character");
    int seq=100;CombatTestActionRequest? last=null;
    CombatTestActionRequest Request(string action,Func<CombatTestActionRequest,CombatTestActionRequest>? configure=null)
    {
        clock.Advance(1100);
        if(CombatTestService.RequiresNpc(action))Check(service.Open(caller).Accepted,"menu_"+action);
        var view=service.View(caller)!;
        var q=new CombatTestActionRequest{RequestId=(++seq).ToString("x32"),OperationId=seq.ToString("x32"),Action=action,
            Generation=caller.Generation,ExpectedActorRevision=view.ActorRevision,ExpectedPlayerRevision=view.PlayerRevision,
            ExpectedTestRevision=view.Revision,MenuToken=view.MenuToken};
        return configure is null?q:configure(q);
    }
    void Act(string action,Func<CombatTestActionRequest,CombatTestActionRequest>? configure=null)
    {last=Request(action,configure);var r=service.Command(caller,last);Check(r is{Accepted:true,Saved:true,WasReplay:false},"durable_"+action+":"+r.Code);}
    StoredCombatTestCombat Combat()=>store.State.CombatTestWorld!.Players[1].Combat!;
    string Fingerprint()=>JsonSerializer.Serialize(store.State,BusinessStore.Json);
    CombatTestActionRequest CastRequest()=>Request("cast-skill",q=>q with{CombatEpoch=Combat().Epoch,SkillId=2439,SkillLevel=1,
        TargetId=105002,TargetGeneration=Combat().Monsters[105002].Generation,ExpectedTargetRevision=Combat().Monsters[105002].Revision});
    Act("level-60");Act("learn-all-skills");Act("grant-equipment");Act("grant-appearance-weapons");
    var weapon=service.View(caller)!.Items.First(i=>i.Genre==0&&i.WeaponType==11);
    Act("equip",q=>q with{ItemInstanceId=weapon.InstanceId,ItemGeneration=weapon.Generation,EquipmentSlot=2});
    Act("travel-out",q=>q with{TargetMap=105});
    Check(Combat().Monsters.Count==80,"actual_dense_deployment_80");
    if(mode=="area")
    {
        // Pure production-selector fixtures use cloned snapshots only. Reflection
        // keeps this SAME harness compilable against the prechange assembly.
        var engine=new CombatTestCombatService(QaEnvironment.Catalog,rules);
        var selector=typeof(CombatTestCombatService).GetMethod("SelectAreaTargets",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;
        StoredCombatTestCombat Clone()=>JsonSerializer.Deserialize<StoredCombatTestCombat>(JsonSerializer.Serialize(Combat(),BusinessStore.Json),BusinessStore.Json)!;
        long[] Select(StoredCombatTestCombat c)=>((StoredCombatTestMonster[])selector.Invoke(engine,[c,c.Monsters[105002]])!).Select(m=>m.EntityId).ToArray();
        Check(Select(Clone()).SequenceEqual(new long[]{105002,105003,105001}),"production_selector_distance_id_order_real_los");
        var capped=Clone();var selectedCap=((StoredCombatTestMonster[])selector.Invoke(engine,[capped,capped.Monsters[105077]])!).Select(m=>m.EntityId).ToArray();
        Check(selectedCap.SequenceEqual(new long[]{105077,105079,105046}),"production_cap_three_excludes_fourth_in_range_los105054");
        var cloned=Clone();var foreign=JsonSerializer.Deserialize<StoredCombatTestMonster>(JsonSerializer.Serialize(cloned.Monsters[105003],BusinessStore.Json),BusinessStore.Json)!;
        foreign.EntityId=999999;cloned.Monsters.Add(foreign.EntityId,foreign);Check(!Select(cloned).Contains(999999),"foreign_entity_excluded");
        cloned=Clone();cloned.Monsters[105003].Hp=0;Check(!Select(cloned).Contains(105003),"dead_secondary_excluded");
        cloned=Clone();cloned.Monsters[105003].Generation=0;Check(!Select(cloned).Contains(105003),"invalid_generation_secondary_excluded");
        cloned=Clone();cloned.Monsters[105003].Position=new AdventurePosition(100,1000*65536,1000*65536);Check(!Select(cloned).Contains(105003),"cross_map_secondary_excluded");
        cloned=Clone();cloned.Monsters[105003].SourceKey="foreign";Check(!Select(cloned).Contains(105003),"foreign_source_secondary_excluded");
        Check(!Select(Clone()).Contains(105004),"nearby_wall_occluded_secondary_excluded");
        var policy=typeof(CombatTestCombatEvent).Assembly.GetType("Jianxia2.Shared.CombatTestAreaPolicy")!;
        var within=policy.GetMethod("WithinRadius")!;
        bool In(Vec3 point)=>(bool)within.Invoke(null,[new Vec3(0,0,0),point])!;
        Check(In(new(6,999,0))&&In(new(0,-999,6))&&In(new(MathF.BitDecrement(6),0,0))&&!In(new(MathF.BitIncrement(6),0,0)),"production_closed_xz_radius_exact_boundary_inside_outside_ignore_y");
    }
    var q=CastRequest();string before=Fingerprint();uint seedBefore=Combat().RandomSeed;
    if(mode=="area")
    {
        // Pure unpublished clone tests of the production Apply dispatcher.
        foreach(bool lethal in new[]{false,true})
        {
            var custom=rules with{HitPercent=lethal?100:0,LevelDamage=100};
            var clone=JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)!;
            var c=clone.CombatTestWorld!.Players[1].Combat!;c.RulesSha256=custom.Sha256;
            var pure=new CombatTestCombatService(QaEnvironment.Catalog,custom);
            int playerHp=clone.AdventurePlayers[1].Hp;
            Check(pure.Apply(clone,1,q,clock.GetUtcNow().ToUnixTimeMilliseconds())=="","pure_custom_rules_dispatch_"+lethal);
            var area=c.Events.Where(e=>e.OperationId==q.OperationId&&e.Kind is "AreaDamage" or "AreaMiss").ToArray();
            Check(area.Length==3&&area.All(e=>lethal?e.Kind=="AreaDamage"&&e.HpAfter==0:e.Kind=="AreaMiss"&&e.HpBefore==e.HpAfter),lethal?"pure_three_lethal_impacts":"pure_three_independent_misses");
            Check(lethal?clone.AdventurePlayers[1].Hp==playerHp:clone.AdventurePlayers[1].Hp<playerHp,"pure_main_only_retaliation_"+lethal);
        }
    }
    var invalids=new[]{q with{CombatEpoch=new string('f',32)},q with{TargetGeneration=q.TargetGeneration+1},
        q with{ExpectedTargetRevision=q.ExpectedTargetRevision+1},q with{ExpectedTestRevision=q.ExpectedTestRevision+1},
        q with{SkillLevel=2},q with{SkillId=0},q with{TargetId=999999},q with{OperationId="bad"}};
    foreach(var bad in invalids)Check(!service.Command(caller,bad).Accepted&&Fingerprint()==before,"invalid_request_nonmutating_"+checks.Count);
    // Failed persistence rolls back every affected NPC, RNG, resource, event and ledger byte.
    store.BeforeReplace=()=>throw new IOException("controlled_area_save_failure");
    var failed=service.Command(caller,q);store.BeforeReplace=null;
    Check(!failed.Accepted&&!failed.Saved&&Fingerprint()==before,"failed_save_full_snapshot_atomic_rollback");
    var first=service.Command(caller,q);Check(first is{Accepted:true,Saved:true},"actual_2439_cast_saved:"+first.Code);
    var events=Combat().Events.Where(e=>e.OperationId==q.OperationId).ToArray();
    if(mode=="legacy-generate")
    {
        Check(events.Any(e=>e.Kind is "Damage" or "Miss")&&!events.Any(e=>e.Kind is "AreaDamage" or "AreaMiss"),"prechange_actual2439_single_impact");
        string old=JsonSerializer.Serialize(Combat().Resolutions.Last(),BusinessStore.Json);
        Check(!JsonDocument.Parse(old).RootElement.TryGetProperty("AreaPolicyId",out _),"prechange_serialized_row_omits_new_field");
        File.WriteAllText(Path.Combine(output,"legacy-row.json"),old);
        File.WriteAllText(Path.Combine(output,"legacy-row.sha256"),Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(old))));
    }
    else
    {
        var hits=events.Where(e=>e.Kind is "AreaDamage" or "AreaMiss").ToArray();
        Check(hits.Length==3&&hits[0].TargetId==105002,"three_targets_primary_first_real_dense_map");
        uint expectedSeed=seedBefore;for(int i=0;i<3;i++){unchecked{expectedSeed^=expectedSeed<<13;expectedSeed^=expectedSeed>>17;expectedSeed^=expectedSeed<<5;}}
        Check(Combat().RandomSeed==expectedSeed,"three_independent_rng_draws_exact_order");
        Check(hits.Select(e=>e.TargetId).Distinct().Count()==3&&hits.All(e=>e.TargetGeneration==Combat().Monsters[e.TargetId].Generation),"per_target_identity_generation");
        Check(events[0].Kind=="Cast"&&events[^1].Kind=="Completed"&&events.Length<=6&&!events.Any(e=>e.Kind is "Hurt" or "Death"),"bounded_event_contract");
        Check(hits.All(e=>e.PlayerHpBefore==e.PlayerHpAfter)&&hits.All(e=>e.HpBefore-e.HpAfter==e.Damage),"per_target_hp_delta_player_unchanged");
        Check(events.All(e=>e.ManaBefore-events[0].ManaAfter==rules.ManaCost&&e.ManaAfter==events[0].ManaAfter),"one_mana_charge_shared_events");
        string after=Fingerprint();Check(service.Command(caller,q).WasReplay&&Fingerprint()==after,"duplicate_nonce_exact_no_mutation");
        // Real repeated commands bring at least one chosen NPC to death. No fixture HP mutation.
        for(int i=0;i<40&&Combat().Monsters[105002].Hp>0;i++)
        {var next=CastRequest();var result=service.Command(caller,next);Check(result.Accepted,"repeat_real_cast_"+i+":"+result.Code);}
        Check(Combat().Monsters[105002].Hp==0&&Combat().Events.Any(e=>e.Kind=="AreaDamage"&&e.HpAfter==0),"actual_area_lethal_event");
        var dead=Combat().Monsters.Values.Where(m=>m.Hp==0).Select(m=>(m.EntityId,m.Generation)).ToArray();
        Check(dead.Length>=1&&dead.All(t=>Combat().Monsters[t.EntityId].RespawnDueUnixMs is not null),"area_deaths_have_authoritative_respawn");
        clock.Advance(11000);var combatService=new CombatTestCombatService(QaEnvironment.Catalog,rules);
        var tick=service.TickRespawns(caller,combatService,()=>true);Check(tick.Accepted&&tick.Saved,"actual_atomic_respawn_tick");
        Check(dead.All(t=>Combat().Monsters[t.EntityId].Generation==t.Generation+1&&Combat().Monsters[t.EntityId].Hp>0),"area_targets_generation_advanced_after_respawn");
        var again=CastRequest();Check(service.Command(caller,again).Accepted,"area_cast_after_respawn");
        store.ValidateCombatTestExtra!(store.State);Check(true,"full_area_ledger_replay_before_close");
        // Tampering the policy cannot reinterpret a new row as a different skill/policy.
        var clone=JsonSerializer.Deserialize<OnlineState>(Fingerprint(),BusinessStore.Json)!;
        var row=clone.CombatTestWorld!.Players[1].Combat!.Resolutions.Last();
        var property=row.GetType().GetProperty("AreaPolicyId")!;property.SetValue(row,"unknown-area-policy");
        bool refused=false;try{store.ValidateCombatTestExtra!(clone);}catch(InvalidDataException){refused=true;}
        Check(refused,"unknown_area_policy_refused_by_replay");
    }
}
using(var cold=QaEnvironment.OpenStore(save,true,rules)){cold.ValidateCombatTestExtra!(cold.State);Check(true,"cold_store_full_ledger_replay");}
File.WriteAllText(Path.Combine(output,mode+"-report.json"),JsonSerializer.Serialize(checks,new JsonSerializerOptions{WriteIndented=true}));

internal sealed class AreaClock:TimeProvider
{
    private DateTimeOffset now=new(2026,10,13,12,0,0,TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow()=>now;
    internal void Advance(int ms)=>now=now.AddMilliseconds(ms);
}
