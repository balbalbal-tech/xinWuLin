using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

// Only the first group describes the bounded actual TCP input. The remaining
// groups use private immutable clones and do not consume the live inventory.
internal static class RootMedicineReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);int checks=0;
        var owner=MobileRootMedicinePolicy.Find(state,id)??throw new InvalidOperationException("medicine_actual_owner_required");
        int generation=state.AdventurePlayers[id].CharacterGeneration;
        var hp=owner.Uses.Single(u=>u.ItemBefore.SourceInstanceId==4);var mp=owner.Uses.Single(u=>u.ItemBefore.SourceInstanceId==6);
        string Json(OnlineState s)=>JsonSerializer.Serialize(s,BusinessStore.Json);
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        string Token(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes("private-root-medicine-"+text)));
        void Check(bool value,string label){if(!value)throw new InvalidOperationException("root-medicine-clone:"+label);checks++;Console.WriteLine("PASS root-medicine-clone "+label);}
        bool Reject(OnlineState s,Action action,string? code=null)
        {
            string before=Json(s);bool rejected=false;
            try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException)
            {rejected=code is null||e.Message==code;}
            return rejected&&Json(s)==before;
        }
        bool Bad(OnlineState s){try{BusinessStore.Validate(s);return false;}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or OverflowException){return true;}}
        long Time(OnlineState s)
        {
            var medicine=MobileRootMedicinePolicy.Find(s,id);var enemy=s.MobileMetricRecords[id].RootEnemyCombat;
            return checked(new[]{s.AdventurePlayers[id].CreatedUtc.ToUnixTimeMilliseconds(),MobileTumoDemoPolicy.MaximumAcceptedMs(s,id),
                s.MobileTumoCasts![id].Casts.LastOrDefault()?.EndedMs??0,medicine?.Grant.AcceptedMs??0,medicine?.Uses.LastOrDefault()?.AcceptedMs??0,
                enemy?.Counters.LastOrDefault()?.AcceptedMs??0,enemy?.Revives.LastOrDefault()?.AcceptedMs??0}.Max()+2000);
        }
        MobileRootMedicineUseReceipt Use(OnlineState s,long instance,string tag,long? now=null)
        {
            var m=s.MobileMetricRecords[id];var item=MobileRootMedicinePolicy.Items(s,id).Single(i=>i.SourceInstanceId==instance);
            return MobileRootMedicinePolicy.StageUse(s,id,generation,Token(tag),Token("request-"+tag),now??Time(s),
                MobileRootMedicinePolicy.Revision(s,id),item,m.Resources.Hp,m.Resources.MaxHp,m.Resources.Mp,m.Resources.MaxMp,
                owner.Grant.MovementSession,checked((int)MobileMetricStorePolicy.MapOf(m).MobileMapId));
        }
        void Resources(OnlineState s,int life,int mana)
        {
            var m=s.MobileMetricRecords[id];s.MobileMetricRecords[id]=m with{Resources=m.Resources with{Hp=life,Mp=mana}};
            s.AdventurePlayers[id].Hp=life;
        }
        string UnchangedDomains(OnlineState s)=>JsonSerializer.Serialize(new{
            Casts=s.MobileTumoCasts![id],Rng=s.MobileBladeRootCombats![id],Weapons=s.MobileTumoWeapons![id],
            Enemy=s.MobileMetricRecords[id].RootEnemyCombat,Passive=s.MobileDachengPassives![id],
            Equipment=s.AdventurePlayers[id].Inventory.Equipment,
            WeaponItems=s.AdventurePlayers[id].Inventory.Items.Where(x=>x.Key<=3).ToArray(),
            WeaponSlots=s.AdventurePlayers[id].Inventory.BagSlots.Select((v,i)=>new{Value=v,Slot=i}).Where(x=>x.Value is>=1 and<=3).ToArray()},BusinessStore.Json);

        var cold=Clone();BusinessStore.Validate(cold);
        var items=MobileRootMedicinePolicy.Items(cold,id);
        Check(owner.Uses.Count==2&&owner.Revision==3&&owner.Grant.Items.Length==4&&
            owner.Grant.Items.Select(i=>i.Count).SequenceEqual(new uint[]{99,1,99,1})&&
            hp.ItemBefore.Count==99&&hp.ItemAfter?.Count==98&&mp.ItemBefore.Count==99&&mp.ItemAfter?.Count==98&&
            items.Select(i=>i.Count).SequenceEqual(new uint[]{98,1,98,1})&&
            MobileRootMedicinePolicy.HpUsed(cold,id)==1&&MobileRootMedicinePolicy.MpUsed(cold,id)==1&&
            cold.AdventurePlayers[id].Inventory.NextInstanceId==8&&Json(cold)==original,
            "actual-once100-each-four-stacks-one-real-use-each-cold-no-refill");

        MobileRootMedicinePolicy.ValidateSource();
        Check(MobileRootMedicinePolicy.RestoreLife(1,105)==64&&MobileRootMedicinePolicy.RestoreLife(100,105)==105&&
            MobileRootMedicinePolicy.RestoreMana(0,110)==66&&MobileRootMedicinePolicy.RestoreMana(100,110)==110&&
            Reject(Clone(),()=>MobileRootMedicinePolicy.RestoreLife(0,105))&&Reject(Clone(),()=>MobileRootMedicinePolicy.RestoreLife(105,105))&&
            Reject(Clone(),()=>MobileRootMedicinePolicy.RestoreMana(110,110))&&Reject(Clone(),()=>MobileRootMedicinePolicy.RestoreLife(1,100))&&
            Reject(Clone(),()=>MobileRootMedicinePolicy.RestoreMana(1,100)),"private-exact-source60-truncate-clamp-105-110-no-dead-or-old100-widening");

        var replay=Clone();var replayOwner=MobileRootMedicinePolicy.Find(replay,id)!;string replayBefore=Json(replay);
        var replayGrant=MobileRootMedicinePolicy.StageSupply(replay,id,generation,replayOwner.Grant.OperationId,replayOwner.Grant.RequestHash,
            replayOwner.Grant.AcceptedMs,0,replayOwner.Grant.MovementSession,replayOwner.Grant.MapId);
        var replayUse=MobileRootMedicinePolicy.StageUse(replay,id,generation,hp.OperationId,hp.RequestHash,hp.AcceptedMs,0,hp.ItemBefore,
            hp.HpBefore,hp.MaxHp,hp.MpBefore,hp.MaxMp,hp.MovementSession,hp.MapId);
        Check(replayGrant==replayOwner.Grant&&replayUse==replayOwner.Uses.Single(u=>u.OperationId==hp.OperationId)&&Json(replay)==replayBefore&&
            Reject(replay,()=>MobileRootMedicinePolicy.StageUse(replay,id,generation,hp.OperationId,Token("conflict"),hp.AcceptedMs,0,hp.ItemBefore,
                hp.HpBefore,hp.MaxHp,hp.MpBefore,hp.MaxMp,hp.MovementSession,hp.MapId),"root_medicine_replay_conflict")&&
            Reject(replay,()=>MobileRootMedicinePolicy.StageSupply(replay,id,generation,Token("twice"),Token("twice-hash"),Time(replay),
                replay.AdventurePlayers[id].Revision,owner.Grant.MovementSession,owner.Grant.MapId),MobileRootMedicineContract.SupplyError),
            "private-supply-and-use-replay-before-stale-gates-no-second-grant-conflicting-hash-rejected");

        var unclaimed=Clone();var unclaimedMetric=unclaimed.MobileMetricRecords[id];var inv=unclaimed.AdventurePlayers[id].Inventory;
        foreach(var i in owner.Grant.Items){inv.Items.Remove(i.SourceInstanceId);inv.BagSlots[(int)i.Slot]=0;}
        inv.NextInstanceId=4;unclaimed.MobileMetricRecords[id]=unclaimedMetric with{RootMedicine=null};BusinessStore.Validate(unclaimed);
        string domains=UnchangedDomains(unclaimed);var beforeResources=unclaimed.MobileMetricRecords[id].Resources;
        var newGrant=MobileRootMedicinePolicy.StageSupply(unclaimed,id,generation,Token("supply"),Token("supply-hash"),Time(unclaimed),
            unclaimed.AdventurePlayers[id].Revision,owner.Grant.MovementSession,owner.Grant.MapId);BusinessStore.Validate(unclaimed);
        var noSpace=Clone();var noSpaceInventory=noSpace.AdventurePlayers[id].Inventory;
        foreach(var i in owner.Grant.Items)noSpaceInventory.Items.Remove(i.SourceInstanceId);
        noSpaceInventory.NextInstanceId=4;for(int i=0;i<noSpaceInventory.BagSlots.Count;i++)noSpaceInventory.BagSlots[i]=1;
        noSpace.MobileMetricRecords[id]=noSpace.MobileMetricRecords[id] with{RootMedicine=null};
        Check(newGrant.Items.Select(i=>i.SourceInstanceId).SequenceEqual(new long[]{4,5,6,7})&&newGrant.Items.Select(i=>i.Slot).Distinct().Count()==4&&
            unclaimed.MobileMetricRecords[id].Resources==beforeResources&&UnchangedDomains(unclaimed)==domains&&
            Reject(noSpace,()=>MobileRootMedicinePolicy.StageSupply(noSpace,id,generation,Token("fullbag"),Token("fullbag-hash"),Time(noSpace),
                noSpace.AdventurePlayers[id].Revision,owner.Grant.MovementSession,owner.Grant.MapId),"root_medicine_four_free_slots_required"),
            "private-old-null-save-explicit-atomic-four-stack-grant-capacity-refusal-no-resource-or-combat-mutation");

        var exhaust=Clone();Resources(exhaust,1,0);BusinessStore.Validate(exhaust);
        domains=UnchangedDomains(exhaust);var before=exhaust.MobileMetricRecords[id];long pr=exhaust.AdventurePlayers[id].Revision,ar=exhaust.Gameplay.Actors[id].Revision;
        var hpOne=Use(exhaust,5,"hp-one");var mpOne=Use(exhaust,7,"mp-one");BusinessStore.Validate(exhaust);
        Check(hpOne.ItemAfter is null&&mpOne.ItemAfter is null&&hpOne.HpAfter==64&&mpOne.MpAfter==66&&
            !exhaust.AdventurePlayers[id].Inventory.Items.ContainsKey(5)&&!exhaust.AdventurePlayers[id].Inventory.Items.ContainsKey(7)&&
            exhaust.AdventurePlayers[id].Inventory.NextInstanceId==8&&MobileRootMedicinePolicy.Revision(exhaust,id)==5&&
            exhaust.AdventurePlayers[id].Revision==pr+2&&exhaust.Gameplay.Actors[id].Revision==ar+2&&exhaust.MobileMetricRecords[id].Revision==before.Revision+2&&
            (exhaust.MobileMetricRecords[id].Resources with{Hp=before.Resources.Hp,Mp=before.Resources.Mp})==before.Resources&&UnchangedDomains(exhaust)==domains,
            "private-one-stack-exhaustion-removes-real-item-keeps-grant-and-next8-only-own-revisions-resources-change");

        var full=Clone();Resources(full,105,110);BusinessStore.Validate(full);
        bool fullHp=Reject(full,()=>Use(full,4,"full-hp"),MobileRootMedicineContract.FullError);
        bool fullMp=Reject(full,()=>Use(full,6,"full-mp"),MobileRootMedicineContract.FullError);
        var stale=Clone();Resources(stale,1,0);var sm=stale.MobileMetricRecords[id];var si=MobileRootMedicinePolicy.Items(stale,id).Single(i=>i.SourceInstanceId==4);
        bool staleRejected=Reject(stale,()=>MobileRootMedicinePolicy.StageUse(stale,id,generation,Token("stale"),Token("stale-hash"),Time(stale),0,si,
            sm.Resources.Hp,105,sm.Resources.Mp,110,owner.Grant.MovementSession,owner.Grant.MapId),MobileRootMedicineContract.StaleError);
        var dead=Clone();var counter=dead.MobileMetricRecords[id].RootEnemyCombat?.Counters.FirstOrDefault()??throw new InvalidOperationException("actual-counter-source-required");
        dead.MobileMetricRecords[id]=dead.MobileMetricRecords[id] with{RootEnemyCombat=null};Resources(dead,1,0);BusinessStore.Validate(dead);
        uint seed=Enumerable.Range(1,1000).Select(x=>(uint)x).First(x=>MobileNpc701RootSource.Resolve(1,x).RawDamage==1);
        MobileRootEnemyCombatPolicy.StageCounter(dead,id,generation,Time(dead),counter.CauseSequence,counter.FirstPositiveOrdinal,counter.Source,seed,1,105,1000);
        BusinessStore.Validate(dead);
        bool deadRejected=Reject(dead,()=>Use(dead,4,"dead-hp"),MobileRootMedicineContract.DeadError)&&Reject(dead,()=>Use(dead,6,"dead-mp"),MobileRootMedicineContract.DeadError);
        Check(fullHp&&fullMp&&staleRejected&&deadRejected&&MobileRootEnemyCombatPolicy.IsDead(dead.MobileMetricRecords[id])&&dead.AdventurePlayers[id].Hp==0,
            "private-full-stale-and-source-valid-death-refuse-both-medicines-without-consumption-or-revival");

        var pending=Clone();Resources(pending,1,100);var prior=pending.MobileTumoCasts![id].Casts.First();var definition=MobileTumoDemoPolicy.DefinitionFor(pending,prior);
        uint weapon=definition.Requirement!.WeaponType;
        if(MobileTumoEquipmentPolicy.View(pending,id).Type!=weapon||!MobileTumoEquipmentPolicy.View(pending,id).Approved)
        {
            var bag=MobileTumoEquipmentPolicy.Bag(pending,id).Single(i=>i.Item.TypeId==weapon);
            MobileTumoEquipmentPolicy.StageSwap(pending,id,bag.Slot,uint.MaxValue,true);
        }
        long now=Math.Max(Time(pending),MobileTumoDemoPolicy.ReadyAt(pending,id,definition)+1);
        var pm=pending.MobileMetricRecords[id];
        MobileTumoDemoPolicy.StageAccept(pending,id,generation,Token("pending"),Token("pending-hash"),424242,now,pm.Resources.Mp,pm.Resources.MaxMp,
            prior.TargetCreation,definition,prior.TargetSessionEpoch,prior.TargetUid,prior.TargetDefense);
        BusinessStore.Validate(pending);
        bool pendingRejected=Reject(pending,()=>Use(pending,4,"pending-hp",now+1),MobileRootMedicineContract.PendingError);
        var tamper=Clone();var to=MobileRootMedicinePolicy.Find(tamper,id)!;
        tamper.MobileMetricRecords[id]=tamper.MobileMetricRecords[id] with{RootMedicine=to with{Uses=[to.Uses[0] with{HpAfter=0},..to.Uses.Skip(1)]}};
        var stackTamper=Clone();stackTamper.AdventurePlayers[id].Inventory.Items[4].Quantity=100;
        var policyTamper=Clone();policyTamper.MobileMetricRecords[id]=policyTamper.MobileMetricRecords[id] with{RootMedicine=owner with{ProfileSha256=new string('0',64)}};
        Check(pendingRejected&&Bad(tamper)&&Bad(stackTamper)&&Bad(policyTamper),
            "private-pending-refusal-and-cold-effect-stack-policy-tamper-fail-closed");

        var interleave=Clone();Resources(interleave,1,0);domains=UnchangedDomains(interleave);
        var use=Use(interleave,4,"interleave");BusinessStore.Validate(interleave);
        var restored=JsonSerializer.Deserialize<OnlineState>(Json(interleave),BusinessStore.Json)!;BusinessStore.Validate(restored);
        var outside=Clone();outside.Gameplay.Actors[id].Travel!.FightState=1;
        bool outsideRejected=Reject(outside,()=>Use(outside,4,"outside-domain"));
        Check(use.HpAfter==64&&UnchangedDomains(interleave)==domains&&Json(restored)==Json(interleave)&&
            outsideRejected&&original==Json(state),"private-existing-cast-gas-rng-enemy-and-equipment-ledgers-unchanged-cold-domain-refusal-no-live-mutation");
        return checks;
    }
}
