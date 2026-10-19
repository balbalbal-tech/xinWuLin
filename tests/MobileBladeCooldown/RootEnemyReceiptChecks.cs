using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

// Eight private-clone groups supplement the real lethal/cold/revive TCP chain.
// They never replace the live enemy seed, move a live player or replay damage.
internal static class RootEnemyReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);int checks=0;
        var metric=state.MobileMetricRecords[id];var ledger=metric.RootEnemyCombat??throw new InvalidOperationException("root_enemy_actual_ledger_missing");
        var death=ledger.Deaths.Single();var revive=ledger.Revives.Single();var fatal=ledger.Counters.Single(c=>c.Sequence==death.CounterSequence);
        int generation=state.AdventurePlayers[id].CharacterGeneration;
        string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        void Check(bool value,string name){if(!value)throw new InvalidOperationException("root-enemy-clone:"+name);checks++;Console.WriteLine("PASS root-enemy-clone "+name);}
        bool Reject(OnlineState s,Action action)
        {
            string before=Json(s);bool rejected=false;
            try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException){rejected=true;}
            return rejected&&before==Json(s);
        }
        bool Invalid(Func<StoredMobileRootEnemyCombat,StoredMobileRootEnemyCombat> change)
        {
            var s=Clone();s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{RootEnemyCombat=change(ledger)};
            try{BusinessStore.Validate(s);return false;}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException){return true;}
        }
        BusinessStore.Validate(state);
        Check(ledger.PolicyId==MobileBladeEnemyCombatContract.PolicyId&&ledger.Version==1&&ledger.CharacterId==id&&ledger.Generation==generation&&
            ledger.Counters.Count is >=1 and <=32&&death.Sequence==1&&revive.DeathSequence==1&&revive.Method==2&&
            fatal.HpAfter==0&&fatal.AppliedDamage==fatal.HpBefore&&death.After.Resources.Hp==0&&revive.Before.Resources.Hp==0&&
            revive.After.Resources.Hp==53&&revive.After.Resources.MaxHp==105&&
            revive.After==(revive.Before with{Resources=revive.Before.Resources with{Hp=53}})&&!MobileRootEnemyCombatPolicy.IsDead(metric),
            "actual-single-lethal-death-explicit-method2-revive53-resources-preserved");
        uint seed=ledger.InitialSeed;bool exact=true;
        foreach(var c in ledger.Counters)
        {
            var replay=MobileNpc701RootSource.Resolve(c.HpBefore,seed);
            exact&=Json(replay)==Json(c.Trace)&&c.SeedBefore==seed&&c.AppliedDamage==replay.RawDamage&&c.HpAfter==c.HpBefore-replay.RawDamage;
            if(c.HpBefore<=100)exact&=Json(replay)==Json(MobileNpc701PracticeSource.Resolve(c.HpBefore,seed));
            seed=replay.NextSeed;
        }
        Check(exact&&seed==ledger.Seed&&ledger.Counters.All(c=>c.Source.Uid==28732&&c.Source.MapId==8&&c.Source.PrototypeId==1183&&c.Source.ModelId==4058),
            "actual-independent-enemy-seed-replay-source701-old100-arithmetic-equality");
        Check(Invalid(d=>d with{Seed=d.Seed^1})&&Invalid(d=>d with{Counters=d.Counters.Select((c,i)=>i==0?c with{Trace=c.Trace with{RawDamage=c.Trace.RawDamage+1}}:c).ToArray()}),
            "cold-seed-and-damage-tampering-rejected");
        Check(Invalid(d=>d with{Counters=d.Counters.Select((c,i)=>i==0?c with{Source=c.Source with{Uid=28733}}:c).ToArray()})&&
            Invalid(d=>d with{Counters=d.Counters.Select((c,i)=>i==0?c with{Source=c.Source with{CreationGeneration=c.Source.CreationGeneration+1}}:c).ToArray()}),
            "wrong-npc-and-cross-creation-cold-rejected");
        var dead=Clone();var dm=dead.MobileMetricRecords[id];
        dead.MobileMetricRecords[id]=dm with{RootEnemyCombat=ledger with{Revives=[],Revision=ledger.Revision-1},
            WorldPolicy=death.After.WorldPolicy,XBits=death.After.XBits,ZBits=death.After.ZBits,FacingXBits=death.After.FacingXBits,FacingZBits=death.After.FacingZBits,Resources=death.After.Resources};
        dead.AdventurePlayers[id].Hp=0;
        BusinessStore.Validate(dead);
        string deadBefore=Json(dead);var cast=dead.MobileTumoCasts![id].Casts.Last();var definition=MobileTumoDemoPolicy.DefinitionFor(dead,cast);
        long nextTime=Math.Max(revive.AcceptedMs,MobileTumoDemoPolicy.ReadyAt(dead,id,definition));
        Check(MobileRootEnemyCombatPolicy.IsDead(dead.MobileMetricRecords[id])&&MobileDachengPassivePolicy.PlayerEligible(dead,id)&&
            Reject(dead,()=>MobileTumoDemoPolicy.StageAccept(dead,id,generation,new string('a',64),new string('b',64),123456789,nextTime,
                dead.MobileMetricRecords[id].Resources.Mp,110,cast.TargetCreation,definition,cast.TargetSessionEpoch,cast.TargetUid,cast.TargetDefense))&&
            deadBefore==Json(dead),"cold-zero-health-admitted-but-new-cast-rejected-no-charge");
        var alive=Clone();
        Check(Reject(dead,()=>MobileRootEnemyCombatPolicy.StageRevive(dead,id,generation,revive.AcceptedMs,death.Sequence,1))&&
            Reject(alive,()=>MobileRootEnemyCombatPolicy.StageRevive(alive,id,generation,revive.AcceptedMs,death.Sequence,2)),
            "wrong-method-and-already-alive-revive-rejected");
        var prefix=Clone();var kept=ledger.Counters.Take(checked((int)fatal.Sequence-1)).ToArray();
        var pd=ledger with{Counters=kept,Deaths=[],Revives=[],Revision=1L+kept.Length,Seed=fatal.SeedBefore};
        var pm=prefix.MobileMetricRecords[id];prefix.MobileMetricRecords[id]=pm with{RootEnemyCombat=kept.Length==0?null:pd,Resources=pm.Resources with{Hp=1}};
        prefix.AdventurePlayers[id].Hp=1;
        var casts=prefix.MobileTumoCasts![id];var pending=casts.Casts[^1] with{Status="pending",EndedMs=0,Reason=""};
        prefix.MobileTumoCasts[id]=casts with{Revision=checked(casts.Revision-1),Casts=[..casts.Casts.Take(casts.Casts.Count-1),pending]};
        BusinessStore.Validate(prefix);
        string rng=Json(prefix.MobileBladeRootCombats![id]),equipment=Json(prefix.MobileTumoWeapons![id]);var resources=prefix.MobileMetricRecords[id].Resources;
        var beforeGas=MobileTumoDemoPolicy.Gas(prefix,id);long cooldown=MobileTumoDemoPolicy.ReadyAt(prefix,id,definition);
        var lethal=MobileRootEnemyCombatPolicy.StageCounter(prefix,id,generation,Math.Max(fatal.AcceptedMs,pending.AcceptedMs),fatal.CauseSequence,
            fatal.FirstPositiveOrdinal,fatal.Source,fatal.SeedBefore,1,105,fatal.ElapsedMilliseconds);
        BusinessStore.Validate(prefix);var ended=prefix.MobileTumoCasts[id].Casts[^1];
        Check(lethal.HpAfter==0&&prefix.MobileMetricRecords[id].Resources==(resources with{Hp=0})&&
            ended==(pending with{Status="cancelled",EndedMs=Math.Max(fatal.AcceptedMs,pending.AcceptedMs),Reason=MobileRootEnemyCombatPolicy.DeathReason})&&
            MobileTumoDemoPolicy.Gas(prefix,id)==beforeGas&&MobileTumoDemoPolicy.ReadyAt(prefix,id,definition)==cooldown&&
            Json(prefix.MobileBladeRootCombats[id])==rng&&Json(prefix.MobileTumoWeapons[id])==equipment,
            "private-lethal-same-proposal-cancels-pending-preserves-cost-CD-player-RNG-equipment");
        var early=Clone();var first=ledger.Counters[0];var em=early.MobileMetricRecords[id];
        early.MobileMetricRecords[id]=em with{RootEnemyCombat=null,Resources=em.Resources with{Hp=105}};early.AdventurePlayers[id].Hp=105;
        Check(Reject(early,()=>MobileRootEnemyCombatPolicy.StageCounter(early,id,generation,first.AcceptedMs,first.CauseSequence,first.FirstPositiveOrdinal,
            first.Source,first.SeedBefore,105,105,999))&&Reject(early,()=>MobileRootEnemyCombatPolicy.StageCounter(early,id,generation,first.AcceptedMs,
            first.CauseSequence,first.FirstPositiveOrdinal,first.Source,first.SeedBefore,105,105,40001))&&original==Json(state),
            "monotonic-minimum-and-duration-bound-rejected-no-live-mutation");
        return checks;
    }
    // This entry has no death/revive prerequisite. The Host passes a Gate-captured immutable state.
    internal static int RunChase(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);int checks=0;
        string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)??throw new InvalidDataException("chase_clone_null");
        void Check(bool ok,string label){if(!ok)throw new InvalidOperationException("root-chase-clone:"+label);checks++;Console.WriteLine("PASS root-chase-clone "+label);}
        bool Reject(OnlineState value,Action action)
        {
            string before=Json(value);bool denied=false;
            try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException){denied=true;}
            return denied&&before==Json(value);
        }
        var metric=state.MobileMetricRecords[id];var ledger=metric.RootEnemyCombat??throw new InvalidOperationException("actual_chase_ledger_missing");
        var first=ledger.Counters.First(c=>c.Chase is not null);var evidence=first.Chase!;
        int generation=state.AdventurePlayers[id].CharacterGeneration;
        bool Invalid(Func<MobileRootEnemyCounterReceipt,MobileRootEnemyCounterReceipt> change)
        {
            var value=Clone();value.MobileMetricRecords[id]=metric with{RootEnemyCombat=ledger with{Counters=ledger.Counters.Select(c=>c.Sequence==first.Sequence?change(c):c).ToArray()}};
            try{BusinessStore.Validate(value);return false;}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException){return true;}
        }
        BusinessStore.Validate(state);
        Check(ledger.CharacterId==id&&ledger.Generation==generation&&ledger.Counters.Count is >=1 and <=32&&
            evidence.PolicyId==MobileBladeEnemyChaseContract.PolicyId&&evidence.Version==1&&first.Source.Uid==28732&&first.Source.MapId==8&&
            first.ProfileSha256==MobileNpc701RootSource.ChaseProfileSha256&&first.ProfileSha256!=MobileNpc701RootSource.ProfileSha256,
            "actual-current-owner-chase-counter-and-distinct-profile");
        uint seed=ledger.InitialSeed;bool exact=true;
        foreach(var counter in ledger.Counters)
        {
            var replay=MobileNpc701RootSource.Resolve(counter.HpBefore,seed);
            exact&=Json(replay)==Json(counter.Trace)&&counter.SeedBefore==seed&&counter.HpAfter==counter.HpBefore-replay.RawDamage;
            seed=replay.NextSeed;
        }
        Check(exact&&seed==ledger.Seed,"actual-independent-enemy-RNG-replay-unchanged-arithmetic");
        Check(Invalid(c=>c with{Chase=evidence with{PolicyId="unknown"}})&&Invalid(c=>c with{Chase=evidence with{Version=2}})&&
            Invalid(c=>c with{ProfileSha256=MobileNpc701RootSource.ProfileSha256}),"unknown-chase-policy-or-stationary-digest-rejected");
        Check(Invalid(c=>c with{Chase=evidence with{NpcXBits=MobileMetricStorePolicy.Bits(0),NpcZBits=MobileMetricStorePolicy.Bits(0),TargetXBits=MobileMetricStorePolicy.Bits(4),TargetZBits=MobileMetricStorePolicy.Bits(0)}})&&
            Invalid(c=>c with{Chase=evidence with{NpcXBits=MobileMetricStorePolicy.Bits(double.NaN)}}),"out-of-three-metre-or-nonfinite-counter-proof-rejected");
        Check(Invalid(c=>c with{Chase=evidence with{StopCommandSequence=0}})&&Invalid(c=>c with{Chase=evidence with{LastPlanCoreFrame=0}})&&
            Invalid(c=>c with{Chase=evidence with{StopCoreFrame=evidence.LastPlanCoreFrame-1}})&&
            Invalid(c=>c with{Chase=evidence with{PlanCount=MobileBladeEnemyChaseContract.MaximumPlans+1}}),"missing-real-stop-and-plan-bounds-rejected");
        Check(Invalid(c=>c with{Chase=evidence with{TargetCreationGeneration=0}})&&Invalid(c=>c with{Chase=evidence with{TargetMovementSession=""}})&&
            Invalid(c=>c with{Source=c.Source with{Uid=28733}})&&Invalid(c=>c with{Source=c.Source with{CreationGeneration=c.Source.CreationGeneration+1}}),
            "player-identity-and-NPC-creation-boundaries-rejected");
        // A private reconstruction checks the actual first chase receipt with the same source/RNG.
        var prefix=Clone();var kept=ledger.Counters.Take(checked((int)first.Sequence-1)).ToArray();
        var priorDeaths=ledger.Deaths.Where(d=>d.CounterSequence<first.Sequence).ToArray();
        var priorRevives=ledger.Revives.Where(r=>priorDeaths.Any(d=>d.Sequence==r.DeathSequence)).ToArray();
        prefix.MobileMetricRecords[id]=metric with{Resources=metric.Resources with{Hp=first.HpBefore},RootEnemyCombat=kept.Length==0?null:
            ledger with{Revision=1L+kept.Length+priorRevives.Length,Seed=first.SeedBefore,Counters=kept,Deaths=priorDeaths,Revives=priorRevives}};
        prefix.AdventurePlayers[id].Hp=first.HpBefore;BusinessStore.Validate(prefix);
        string castBefore=Json(prefix.MobileTumoCasts![id]),playerSeedsBefore=Json(prefix.MobileBladeRootCombats![id]),equipmentBefore=Json(prefix.MobileTumoWeapons![id]);
        Check(Reject(prefix,()=>MobileRootEnemyCombatPolicy.StageCounter(prefix,id,generation,first.AcceptedMs,first.CauseSequence,first.FirstPositiveOrdinal,
            first.Source,first.SeedBefore,first.HpBefore,105,first.ElapsedMilliseconds,evidence with{StopCommandSequence=0}))&&
            Reject(prefix,()=>MobileRootEnemyCombatPolicy.StageCounter(prefix,id,generation,first.AcceptedMs,first.CauseSequence,first.FirstPositiveOrdinal,
            first.Source,first.SeedBefore,first.HpBefore,105,999,evidence)),"invalid-stop-or-early-time-rejected-before-mutation");
        var replayed=MobileRootEnemyCombatPolicy.StageCounter(prefix,id,generation,first.AcceptedMs,first.CauseSequence,first.FirstPositiveOrdinal,
            first.Source,first.SeedBefore,first.HpBefore,105,first.ElapsedMilliseconds,evidence);
        BusinessStore.Validate(prefix);
        var after=prefix.MobileMetricRecords[id];
        bool noDowngrade=Reject(prefix,()=>MobileRootEnemyCombatPolicy.StageCounter(prefix,id,generation,first.AcceptedMs+1000,first.CauseSequence,first.FirstPositiveOrdinal,
            first.Source,first.Trace.NextSeed,after.Resources.Hp,105,first.ElapsedMilliseconds+1000,null));
        bool noRetarget=Reject(prefix,()=>MobileRootEnemyCombatPolicy.StageCounter(prefix,id,generation,first.AcceptedMs+1000,first.CauseSequence,first.FirstPositiveOrdinal,
            first.Source,first.Trace.NextSeed,after.Resources.Hp,105,first.ElapsedMilliseconds+1000,evidence with{TargetCreationGeneration=evidence.TargetCreationGeneration+1}));
        Check(Json(replayed)==Json(first)&&noDowngrade&&noRetarget&&castBefore==Json(prefix.MobileTumoCasts[id])&&
            playerSeedsBefore==Json(prefix.MobileBladeRootCombats[id])&&equipmentBefore==Json(prefix.MobileTumoWeapons[id])&&original==Json(state),
            "actual-receipt-private-replay-no-downgrade-retarget-or-player-ledger-mutation");
        return checks;
    }
}
