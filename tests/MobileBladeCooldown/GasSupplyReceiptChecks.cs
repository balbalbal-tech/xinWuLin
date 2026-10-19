using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

// Eight bounded private-clone groups inside the existing finite TCP project.
internal static class GasSupplyReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);
        var liveOwner=state.MobileTumoCasts![id];
        var supply=liveOwner.GasSupplies!.First();
        var rows=liveOwner.Casts;
        var earlier=rows[checked((int)supply.AfterCastSequence-1)];
        var definition=MobileTumoDemoPolicy.DefinitionFor(state,earlier);
        int generation=state.AdventurePlayers[id].CharacterGeneration,checks=0;
        void Check(bool ok,string label){if(!ok)throw new InvalidOperationException("gas-supply-clone:"+label);checks++;Console.WriteLine("PASS gas-supply-clone "+label);}
        string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        string Token(string label)=>Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes("private-gas-supply-"+label)));
        bool Reject(OnlineState s,Action action,string? code=null)
        {
            string before=Json(s);bool refused=false;
            try{action();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException or OverflowException or NotSupportedException)
            {refused=code is null||e.Message==code;}
            return refused&&before==Json(s);
        }
        string OtherDomains(OnlineState s)=>Json(new{s.MobileMetricRecords,s.MobileBladeRootCombats,s.AdventurePlayers,s.Gameplay,s.MobileTumoWeapons,s.MobileDachengPassives,s.MobileTumoWorld});
        OnlineState BeforeSupply()
        {
            var s=Clone();var ledger=s.MobileTumoCasts![id];
            var kept=ledger.Casts.Take(checked((int)supply.AfterCastSequence)).ToList();
            var impacts=kept.SelectMany(c=>new[]{c.RootImpact,c.FollowupImpact}).OfType<StoredMobileBladeRootImpact>().ToArray();
            var rng=s.MobileBladeRootCombats![id];uint seed=rng.InitialProbabilitySeed,external=rng.InitialExternalSeed!.Value;
            foreach(var impact in impacts)
            {seed=impact.Trace.SeedAfter;external=impact.Trace.PhysicalAttack?.ExternalSeedAfter??impact.Trace.MagicAttack?.ExternalSeedAfter??external;}
            s.MobileBladeRootCombats[id]=rng with{ProbabilitySeed=seed,ExternalSeed=external,Revision=1+impacts.Length,
                DrawCount=impacts.Sum(x=>(long)x.Trace.DrawCount),ExternalDrawCount=impacts.Sum(x=>(long)(x.Trace.PhysicalAttack?.ExternalDrawCount??x.Trace.MagicAttack?.ExternalDrawCount??0))};
            s.MobileTumoCasts[id]=ledger with{Casts=kept,NextSequence=kept.Count+1,Revision=supply.OwnerRevisionBefore,
                Gas=supply.GasBefore.Current,GasRevision=supply.GasBefore.Revision,GasPolicyId=null,GasSupplies=null};
            MobileTumoDemoPolicy.Validate(s);return s;
        }
        MobileBladeGasSupplyReceipt Supply(OnlineState s,string tag,long? at=null)
        {
            var o=s.MobileTumoCasts![id];var gas=MobileTumoDemoPolicy.Gas(s,id)!;
            return MobileBladeGasSupplyStorePolicy.StageSupply(s,id,generation,Token(tag),Token("request-"+tag),at??supply.AcceptedMs,
                gas.Revision,gas.Current,o.Revision,supply.MovementSession,supply.MapId);
        }
        bool Invalid(Action<OnlineState> edit)
        {var s=Clone();edit(s);try{MobileTumoDemoPolicy.Validate(s);return false;}catch(Exception e)when(e is InvalidOperationException or InvalidDataException or OverflowException or NotSupportedException){return true;}}
        void EditSupply(OnlineState s,Func<MobileBladeGasSupplyReceipt,MobileBladeGasSupplyReceipt> change)
        {var o=s.MobileTumoCasts![id];s.MobileTumoCasts[id]=o with{GasSupplies=[change(o.GasSupplies![0]),..o.GasSupplies!.Skip(1)]};}
        MobileTumoDemoPolicy.Validate(state);
        Check(MobileBladeGasSupplyContract.IsReceiptValid(supply)&&supply.GasBefore.PolicyId==MobileLuohanRootContract.GasPolicyId&&
            supply.GasAfter.PolicyId==MobileBladeGasSupplyContract.GasPolicyId&&supply.GasAfter.Current==10&&
            earlier.GasAfter==supply.GasBefore&&rows.Any(c=>c.Sequence>supply.AfterCastSequence&&c.GasCost>0&&c.GasBefore!.PolicyId==supply.GasAfter.PolicyId)&&
            liveOwner.Version==50&&state.MobileBladeRootCombats![id].Version==50&&liveOwner.GasPolicyId==supply.GasAfter.PolicyId,
            "actual-legacy-policy-refill-then-new-policy-cast-same-catalog18-v50");

        var old=BeforeSupply();string oldJson=Json(old);var coldOld=JsonSerializer.Deserialize<OnlineState>(oldJson,BusinessStore.Json)!;
        MobileTumoDemoPolicy.Open(coldOld,true,true,true,false,true);MobileTumoDemoPolicy.Validate(coldOld);
        Check(coldOld.MobileTumoCasts![id].GasSupplies is null&&coldOld.MobileTumoCasts[id].GasPolicyId is null&&
            MobileTumoDemoPolicy.Gas(coldOld,id)==supply.GasBefore&&Json(coldOld)==oldJson&&
            MobileBladeRootCombatPolicy.EnduranceWorldEnabled(coldOld),"existing-v50-missing-fields-loads-without-refill-or-migration");

        var staged=BeforeSupply();string other=OtherDomains(staged),oldCasts=Json(staged.MobileTumoCasts![id].Casts);
        long nextSequence=staged.MobileTumoCasts[id].NextSequence,ready=MobileTumoDemoPolicy.ReadyAt(staged,id,definition);
        var added=Supply(staged,"success");MobileTumoDemoPolicy.Validate(staged);
        Check(other==OtherDomains(staged)&&oldCasts==Json(staged.MobileTumoCasts[id].Casts)&&
            staged.MobileTumoCasts[id].NextSequence==nextSequence&&MobileTumoDemoPolicy.ReadyAt(staged,id,definition)==ready&&
            added.OwnerRevisionAfter==added.OwnerRevisionBefore+1&&added.GasAfter.Revision==added.GasBefore.Revision+1&&
            added.GasAdded==10-added.GasBefore.Current&&staged.MobileTumoCasts[id].GasSupplies!.Count==1,
            "gas-only-two-revisions-no-resource-CD-RNG-equipment-or-cast-mutation");

        string same=Json(staged);
        var replay=MobileBladeGasSupplyStorePolicy.StageSupply(staged,id,generation,added.OperationId,added.RequestHash,0,-1,-1,-1,"",0);
        Check(replay==added&&Json(staged)==same&&
            Reject(staged,()=>MobileBladeGasSupplyStorePolicy.StageSupply(staged,id,generation,added.OperationId,Token("conflict"),supply.AcceptedMs,0,0,0,"",0),"blade_gas_supply_replay_conflict")&&
            Reject(staged,()=>Supply(staged,"already-full"),MobileBladeGasSupplyContract.FullError),
            "same-operation-read-only-replay-before-full-revision-time-and-conflict-refusal");

        var pending=BeforeSupply();var po=pending.MobileTumoCasts![id];var last=po.Casts[^1];
        pending.MobileTumoCasts[id]=po with{Revision=po.Revision-1,Casts=[..po.Casts.Take(po.Casts.Count-1),last with{Status="pending",EndedMs=0,Reason=""}]};
        var stale=BeforeSupply();var so=stale.MobileTumoCasts![id];
        Check(Reject(pending,()=>Supply(pending,"pending"),MobileBladeGasSupplyContract.PendingError)&&
            Reject(stale,()=>MobileBladeGasSupplyStorePolicy.StageSupply(stale,id,generation,Token("stale"),Token("stale-request"),supply.AcceptedMs,
                so.GasRevision!.Value-1,so.Gas!.Value,so.Revision,supply.MovementSession,supply.MapId),MobileBladeGasSupplyContract.StaleError)&&
            Reject(stale,()=>MobileBladeGasSupplyStorePolicy.StageSupply(stale,id,generation+1,Token("owner"),Token("owner-request"),supply.AcceptedMs,
                so.GasRevision!.Value,so.Gas!.Value,so.Revision,supply.MovementSession,supply.MapId),"blade_gas_supply_owner")&&
            Reject(stale,()=>Supply(stale,"clock",earlier.EndedMs-1),"blade_gas_supply_clock_rollback")&&
            Reject(stale,()=>MobileBladeGasSupplyStorePolicy.StageSupply(stale,id,generation,earlier.OperationId,earlier.RequestHash,supply.AcceptedMs,
                so.GasRevision!.Value,so.Gas!.Value,so.Revision,supply.MovementSession,supply.MapId),"blade_gas_supply_operation_conflict"),
            "pending-stale-owner-rollback-and-cast-operation-collision-refuse-without-write");

        Check(Invalid(s=>EditSupply(s,r=>r with{AfterCastSequence=r.AfterCastSequence+1}))&&
            Invalid(s=>EditSupply(s,r=>r with{OwnerRevisionBefore=r.OwnerRevisionBefore+1,OwnerRevisionAfter=r.OwnerRevisionAfter+1}))&&
            Invalid(s=>EditSupply(s,r=>r with{GasBefore=r.GasBefore with{Current=r.GasBefore.Current-1},GasAdded=r.GasAdded+1}))&&
            Invalid(s=>EditSupply(s,r=>r with{AcceptedMs=earlier.EndedMs-1}))&&
            Invalid(s=>EditSupply(s,r=>r with{PolicyId="unknown"}))&&
            Invalid(s=>EditSupply(s,r=>r with{MovementSession="unknown"}))&&
            Invalid(s=>{var o=s.MobileTumoCasts![id];s.MobileTumoCasts[id]=o with{GasPolicyId=null};})&&
            Invalid(s=>{var o=s.MobileTumoCasts![id];s.MobileTumoCasts[id]=o with{GasSupplies=null};}),
            "cold-rejects-order-owner-resource-policy-scope-and-missing-receipt-tampering");

        var empty=BeforeSupply();int ordinal=0;
        while(MobileTumoDemoPolicy.Gas(empty,id)!.Current>=definition.Requirement!.Amount)
        {
            var o=empty.MobileTumoCasts![id];long at=Math.Max(MobileTumoDemoPolicy.MaximumAcceptedMs(empty,id),MobileTumoDemoPolicy.ReadyAt(empty,id,definition));
            at=Math.Max(at,o.Casts[^1].EndedMs)+1;var metric=empty.MobileMetricRecords[id];
            var cast=MobileTumoDemoPolicy.StageAccept(empty,id,generation,Token("drain-"+ordinal),Token("drain-request-"+ordinal),checked((uint)(10000+ordinal)),at,
                metric.Resources.Mp,metric.Resources.MaxMp,earlier.TargetCreation,definition,earlier.TargetSessionEpoch,earlier.TargetUid);
            MobileTumoDemoPolicy.StageEnd(empty,id,cast.Sequence,at,true,"private_gas_drain");ordinal++;
            if(ordinal>10)throw new InvalidOperationException("private_drain_bound");
        }
        var eo=empty.MobileTumoCasts![id];var rngBefore=empty.MobileBladeRootCombats![id];long now=eo.Casts[^1].EndedMs;
        long stillReady=MobileTumoDemoPolicy.ReadyAt(empty,id,definition);var restored=Supply(empty,"empty-to-full",now);
        MobileTumoDemoPolicy.Validate(empty);
        Check(restored.GasBefore.Current==0&&restored.GasAdded==10&&restored.GasAfter.Current==10&&now<stillReady&&
            MobileTumoDemoPolicy.ReadyAt(empty,id,definition)==stillReady&&empty.MobileBladeRootCombats[id]==rngBefore&&
            Reject(empty,()=>{var m=empty.MobileMetricRecords[id];MobileTumoDemoPolicy.StageAccept(empty,id,generation,Token("not-CD-reset"),Token("not-CD-reset-request"),123456,now,
                m.Resources.Mp,m.Resources.MaxMp,earlier.TargetCreation,definition,earlier.TargetSessionEpoch,earlier.TargetUid);},"blade_root_cooldown"),
            "private-Gas-zero-refills-during-cooldown-without-resetting-it-or-RNG");

        var cold=Clone();string coldBefore=Json(cold);MobileTumoDemoPolicy.Open(cold,true,true,true,false,true);MobileTumoDemoPolicy.Validate(cold);
        var forged=BeforeSupply();var fo=forged.MobileTumoCasts![id];forged.MobileTumoCasts[id]=fo with{GasPolicyId=MobileBladeGasSupplyContract.GasPolicyId};
        bool forgery=Reject(forged,()=>MobileTumoDemoPolicy.Validate(forged));
        Check(coldBefore==Json(cold)&&forgery&&original==Json(state)&&
            MobileBladeGasSupplyStorePolicy.MaximumSupplies==MobileTumoDemoPolicy.MaximumCasts&&
            MobileTumoDemoPolicy.MaximumAcceptedMs(cold,id)>=supply.AcceptedMs,
            "cold-never-replays-supply-or-impact-no-policy-only-grant-no-live-mutation");
        return checks;
    }
}
