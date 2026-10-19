using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

// Called with an immutable same-Gate snapshot after the bounded real TCP chain.
// Every synthetic collision/miss/retire below is a private clone, not live evidence.
internal static class StaffOrdinaryRootReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);int checks=0;
        var rows=state.MobileTumoCasts![id].Casts;
        var normal=rows.Single(c=>c.SourceSkillId==6&&c.Status=="resolved");
        var cancelled=rows.Single(c=>c.SourceSkillId==6&&c.Status=="cancelled");
        var definition=OrdinaryRootDefinitions.ForStaff(state);int generation=state.AdventurePlayers[id].CharacterGeneration;
        var health=MobileBladeRootCombatPolicy.HealthPolicy(state);
        void Check(bool condition,string label){if(!condition)throw new InvalidOperationException("staff-ordinary-root-clone:"+label);checks++;Console.WriteLine("PASS staff-ordinary-root-clone "+label);}
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        string Json(OnlineState s)=>JsonSerializer.Serialize(s,BusinessStore.Json);
        bool Reject(OnlineState s,Action action,string? code=null)
        {
            string before=Json(s);bool rejected=false;
            try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException)
            {rejected=code is null||e.Message==code;}
            return rejected&&Json(s)==before;
        }
        string Token(string name)=>Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes("private-root-staff-ordinary-"+name)));
        long Time(OnlineState s)=>checked(Math.Max(MobileTumoDemoPolicy.MaximumAcceptedMs(s,id),Math.Max(MobileTumoDemoPolicy.ReadyAt(s,id,definition),s.MobileTumoCasts![id].Casts.Max(c=>c.EndedMs)))+2000);
        StoredMobileTumoCast Accept(OnlineState s,string tag,long now,long frame=1000000)
        {
            var m=s.MobileMetricRecords[id];return MobileTumoDemoPolicy.StageAccept(s,id,generation,Token(tag),Token("request-"+tag),123456789,now,
                m.Resources.Mp,m.Resources.MaxMp,normal.TargetCreation,definition,normal.TargetSessionEpoch,normal.TargetUid,
                ordinaryDispatchFrame:frame,ordinaryOrigin:normal.OrdinaryMissile!.Origin);
        }
        StoredMobileBladeRootImpact Impact(OnlineState s,StoredMobileTumoCast c,long now,long frame,MobileWenshuOrigin? point=null)=>
            MobileBladeRootCombatPolicy.StageImpact(s,id,generation,c.Sequence,now,1,c.TargetSessionEpoch!,c.TargetCreation,1,health.MaxHp,c.TargetUid,
                ordinaryTargetPoint:point??c.OrdinaryMissile!.Origin,ordinaryCoreFrame:frame);
        bool Invalid(Func<StoredMobileTumoCast,StoredMobileTumoCast> edit)
        {
            var s=Clone();var ledger=s.MobileTumoCasts![id];var altered=ledger.Casts.Select(c=>c.Sequence==normal.Sequence?edit(c):c).ToList();
            s.MobileTumoCasts[id]=ledger with{Casts=altered};
            try{MobileTumoDemoPolicy.Validate(s);return false;}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException){return true;}
        }
        var cold=Clone();BusinessStore.Validate(cold);
        Check(rows.Count==2&&rows.All(c=>c.ManaCost==0&&c.MpBefore==c.MpAfter&&c.GasCost==0&&c.GasBefore==c.GasAfter&&
            c.WeaponGuid==MobileFuhuWeaponCatalog.WireGuid(id)&&c.WeaponSerial==c.WeaponGuid&&c.PhysicalAttack is not null&&c.MagicAttack is null&&c.OrdinaryAttack is null&&c.OrdinaryMissile is not null)&&
            normal.OrdinaryMissile!.RetiredFrame is not null&&normal.EndedMs-normal.AcceptedMs>=1000&&cancelled.RootImpact is null&&
            MobileTumoDemoPolicy.Gas(cold,id) is{Current:10,Revision:1}&&MobileTumoDemoPolicy.CastVersion(cold)==50&&
            Json(cold)==original,"actual-two-zero-cost-receipts-cold-compatible-catalog18");

        var snapshot=normal.PhysicalAttack!;OrdinaryStaffRootCombatArithmetic.ValidateSource();
        var itemTest=Clone();MobileTumoEquipmentPolicy.StageSwap(itemTest,id,10,uint.MaxValue,false);
        OrdinaryStaffRootCombatArithmetic.ValidateSnapshot(itemTest,id,snapshot);
        bool empty=Reject(itemTest,()=>Accept(itemTest,"empty",Time(itemTest)),MobileBladeStaffBasicAttackContract.WeaponRequiredError);
        var replay=MobileTumoDemoPolicy.StageAccept(itemTest,id,generation,normal.OperationId,normal.RequestHash,normal.Serial,normal.AcceptedMs,
            normal.MpBefore,normal.MaxMp,normal.TargetCreation,definition,normal.TargetSessionEpoch,normal.TargetUid);
        var bladeTest=Clone();var bladeItem=MobileTumoEquipmentPolicy.Bag(bladeTest,id).Single(p=>p.Item.TypeId==1001);
        MobileTumoEquipmentPolicy.StageSwap(bladeTest,id,bladeItem.Slot,uint.MaxValue,true);
        bool bladeRejected=Reject(bladeTest,()=>Accept(bladeTest,"wrong-blade",Time(bladeTest)),MobileBladeStaffBasicAttackContract.WeaponRequiredError);
        var gloveTest=Clone();var gloveItem=MobileTumoEquipmentPolicy.Bag(gloveTest,id).Single(p=>p.Item.TypeId==1005);
        MobileTumoEquipmentPolicy.StageSwap(gloveTest,id,gloveItem.Slot,uint.MaxValue,true);
        bool gloveRejected=Reject(gloveTest,()=>Accept(gloveTest,"wrong-glove",Time(gloveTest)),MobileBladeStaffBasicAttackContract.WeaponRequiredError);
        var itemPair=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.DecodePair(snapshot.PhysicalPacked);
        var rebuiltItem=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.StaffTemplate,snapshot.ItemSeed,snapshot.CreationTime);
        Check(snapshot.Physical.Minimum==checked(5+itemPair.Minimum)&&snapshot.Physical.Maximum==checked(5+itemPair.Maximum)&&
            snapshot.PhysicalPacked==rebuiltItem.PhysicalPacked&&snapshot.MagicPacked==rebuiltItem.MagicPacked&&snapshot.WeaponSeries==rebuiltItem.Series&&
            snapshot.Detail==8&&snapshot.SourceInstanceId==3&&
            snapshot.SourceGeneration==1&&empty&&bladeRejected&&gloveRejected&&replay==normal,
            "real-staff-seed-time-rebuilt-physical-projection-replay-before-equipment-empty-blade-glove-rejected");

        var noCollision=Clone();long now=Time(noCollision),dispatch=1000000;var accepted=Accept(noCollision,"no-collision",now,dispatch);
        var rngBefore=noCollision.MobileBladeRootCombats![id];var gasBefore=MobileTumoDemoPolicy.Gas(noCollision,id);
        bool earlyActivate=Reject(noCollision,()=>MobileTumoDemoPolicy.StageOrdinaryActivate(noCollision,id,accepted.Sequence,now+4,dispatch+4));
        MobileTumoDemoPolicy.StageOrdinaryActivate(noCollision,id,accepted.Sequence,now+5,dispatch+5);
        bool sameFrame=Reject(noCollision,()=>Impact(noCollision,accepted,now+5,dispatch+5));
        var origin=accepted.OrdinaryMissile!.Origin;
        var cells=StaffBasicAttackMissileSource.CollisionCells(origin);
        int cx=origin.NativeX>>5,cy=origin.NativeY>>5;
        bool geometry=cells.Length==25&&cells.Select((cell,i)=>cell.X==cx-2+i/5&&cell.Y==cy-2+i%5&&
            StaffBasicAttackMissileSource.ContainsSelectedCollision(origin,origin with{NativeX=checked(cell.X*32),NativeY=checked(cell.Y*32)})).All(x=>x)&&
            !StaffBasicAttackMissileSource.ContainsSelectedCollision(origin,origin with{NativeX=checked((cx+3)*32)})&&
            !StaffBasicAttackMissileSource.ContainsSelectedCollision(origin,origin with{NativeX=checked((cx-3)*32)})&&
            !StaffBasicAttackMissileSource.ContainsSelectedCollision(origin,origin with{NativeY=checked((cy+3)*32)})&&
            !StaffBasicAttackMissileSource.ContainsSelectedCollision(origin,origin with{NativeY=checked((cy-3)*32)})&&
            !StaffBasicAttackMissileSource.ContainsSelectedCollision(origin,origin with{Region=checked(origin.Region+1)});
        bool wrongCell=Reject(noCollision,()=>Impact(noCollision,accepted,now+6,dispatch+6,origin with{NativeX=checked(origin.NativeX+96)}));
        MobileTumoDemoPolicy.StageOrdinaryRetire(noCollision,id,accepted.Sequence,now+11,dispatch+11);
        bool earlyEnd=Reject(noCollision,()=>MobileTumoDemoPolicy.StageEnd(noCollision,id,accepted.Sequence,now+999,false,"normal"));
        var noHit=MobileTumoDemoPolicy.StageEnd(noCollision,id,accepted.Sequence,now+1000,false,"normal");BusinessStore.Validate(noCollision);
        Check(geometry&&earlyActivate&&sameFrame&&wrongCell&&earlyEnd&&noHit.Status=="resolved"&&noHit.RootImpact is null&&
            noCollision.MobileBladeRootCombats[id]==rngBefore&&MobileTumoDemoPolicy.Gas(noCollision,id)==gasBefore,
            "private-source1-five-by-five-order-boundaries-delay5-life11-no-collision-no-RNG");

        var collision=Clone();now=Time(collision);accepted=Accept(collision,"collision",now,dispatch);
        MobileTumoDemoPolicy.StageOrdinaryActivate(collision,id,accepted.Sequence,now+5,dispatch+5);
        var impact=Impact(collision,accepted,now+6,dispatch+6,origin with{NativeX=checked((cx+2)*32),NativeY=checked((cy-2)*32)});
        bool duplicate=Reject(collision,()=>Impact(collision,accepted,now+6,dispatch+6));
        bool sameVisitRetire=Reject(collision,()=>MobileTumoDemoPolicy.StageOrdinaryRetire(collision,id,accepted.Sequence,now+6,dispatch+6));
        MobileTumoDemoPolicy.StageOrdinaryRetire(collision,id,accepted.Sequence,now+7,dispatch+7);
        MobileTumoDemoPolicy.StageEnd(collision,id,accepted.Sequence,now+1000,false,"normal");BusinessStore.Validate(collision);
        Check(duplicate&&sameVisitRetire&&impact.OrdinaryCollision is{CoreFrame:1000006}&&impact.AcceptedCoreFrame is null&&
            impact.Trace.PhysicalAttack?.ExternalDrawCount==(impact.Trace.Outcome=="hit"?2:0),"private-one-collision-next-visit-retire-single-RNG-commit");

        uint hitSeed=0,missSeed=0;bool foundHit=false,foundMiss=false;
        for(uint seed=0;seed<10000&&(!foundHit||!foundMiss);seed++)
        {
            var trace=OrdinaryStaffRootCombatArithmetic.Resolve(snapshot,health.MaxHp,seed,123,health,normal.DachengPassive);
            if(!foundHit&&trace.Outcome=="hit"){hitSeed=seed;foundHit=true;}
            if(!foundMiss&&trace.Outcome=="miss"){missSeed=seed;foundMiss=true;}
        }
        var hit=OrdinaryStaffRootCombatArithmetic.Resolve(snapshot,health.MaxHp,hitSeed,123,health,normal.DachengPassive);
        var miss=OrdinaryStaffRootCombatArithmetic.Resolve(snapshot,health.MaxHp,missSeed,123,health,normal.DachengPassive);
        var oldEmptySnapshot=OrdinaryRootCombatArithmetic.Capture(itemTest,id);
        var oldEmpty=OrdinaryRootCombatArithmetic.Resolve(oldEmptySnapshot,health.MaxHp,hitSeed,123,health,normal.DachengPassive);
        var oldBladeSnapshot=OrdinaryBladeRootCombatArithmetic.Capture(bladeTest,id);
        var oldBlade=OrdinaryBladeRootCombatArithmetic.Resolve(oldBladeSnapshot,health.MaxHp,hitSeed,123,health,normal.DachengPassive);
        var oldZhanmo=ZhanmoRootCombatArithmetic.ResolveSource(24,oldBladeSnapshot,health.MaxHp,hitSeed,123,health,normal.DachengPassive);
        var gloveSnapshot=OrdinaryGloveRootCombatArithmetic.Capture(gloveTest,id);
        var oldGlove=OrdinaryGloveRootCombatArithmetic.Resolve(gloveSnapshot,health.MaxHp,hitSeed,123,health,normal.DachengPassive);
        Check(foundHit&&foundMiss&&hit is{DrawCount:5}&&hit.RawFactor>=snapshot.Physical.Minimum&&hit.RawFactor<=snapshot.Physical.Maximum&&
            hit.PhysicalAttack is{ExternalSeedBefore:123,ExternalDrawCount:2} sample&&sample.ExternalSeedAfter!=123&&
            sample.SampledAttack==hit.RawFactor&&sample.EvaluatedRawFactor==hit.RawFactor&&sample.SampledWeapon>=itemPair.Minimum&&sample.SampledWeapon<=itemPair.Maximum&&
            miss is{Damage:0,DrawCount:1,RawFactor:null,Settlement:null}&&miss.PhysicalAttack is{ExternalSeedBefore:123,ExternalSeedAfter:123,ExternalDrawCount:0,SampledAttack:null,SampledWeapon:null}&&
            oldEmpty is{Damage:2,DrawCount:5,RawFactor:5}&&oldEmpty.OrdinaryAttack?.ExternalDrawCount==0&&
            oldBlade.SourceSkillId==3&&oldBlade.PhysicalAttack?.SampledAttack==oldZhanmo.PhysicalAttack?.SampledAttack&&
            oldBlade.RawFactor==oldBlade.PhysicalAttack?.SampledAttack&&oldBlade.RawFactor!=oldZhanmo.RawFactor&&
            oldGlove.SourceSkillId==2&&oldGlove.PhysicalAttack is not null&&oldGlove.MagicAttack is null&&
            oldGlove.RawFactor==oldGlove.PhysicalAttack.SampledAttack&&hit.SourceSkillId==6&&hit.MagicAttack is null,
            "private-GS6-physical-X100-hit5external2-miss1external0-old-GS1-GS2-GS3-GS24-independent");

        bool snapshotTamper=Invalid(c=>c with{PhysicalAttack=c.PhysicalAttack! with{Detail=3}});
        bool originTamper=Invalid(c=>c with{OrdinaryMissile=c.OrdinaryMissile! with{Origin=origin with{MapId=25}}});
        bool lifecycleTamper=Invalid(c=>c with{OrdinaryMissile=c.OrdinaryMissile! with{ActivatedFrame=c.OrdinaryMissile!.DispatchFrame+4}});
        bool digestTamper=Invalid(c=>c with{ConfigurationDigest=new string('0',64)});
        Check(snapshotTamper&&originTamper&&lifecycleTamper&&digestTamper,"private-cold-snapshot-origin-clock-config-tamper-rejected");

        var cancel=Clone();now=Time(cancel);accepted=Accept(cancel,"cancel",now,dispatch);rngBefore=cancel.MobileBladeRootCombats![id];
        var ended=MobileTumoDemoPolicy.StageEnd(cancel,id,accepted.Sequence,now+1,true,"private-leave-before-activation");
        bool afterCancel=Reject(cancel,()=>MobileTumoDemoPolicy.StageOrdinaryActivate(cancel,id,accepted.Sequence,now+5,dispatch+5));
        BusinessStore.Validate(cancel);var cancelCold=JsonSerializer.Deserialize<OnlineState>(Json(cancel),BusinessStore.Json)!;BusinessStore.Validate(cancelCold);
        Check(afterCancel&&ended.RootImpact is null&&ended.OrdinaryMissile?.ActivatedFrame is null&&cancel.MobileBladeRootCombats[id]==rngBefore&&
            Json(cancelCold)==Json(cancel),"private-cancel-keeps-zero-cost-receipt-clock-and-no-cold-replay");

        var frequency=Clone();bool early=Reject(frequency,()=>Accept(frequency,"early",cancelled.AcceptedMs),"blade_root_cooldown");
        var replayState=Clone();string beforeReplay=Json(replayState);
        var same=MobileTumoDemoPolicy.StageAccept(replayState,id,generation,normal.OperationId,normal.RequestHash,normal.Serial,normal.AcceptedMs,
            normal.MpBefore,normal.MaxMp,normal.TargetCreation,definition,normal.TargetSessionEpoch,normal.TargetUid);
        // Later legitimate Gas use/refill must count the ordinary activation and
        // retirement revisions when replaying its interleaved supply receipt.
        var supply=Clone();MobileTumoEquipmentPolicy.StageSwap(supply,id,10,uint.MaxValue,false);
        now=Time(supply);var emptyDefinition=OrdinaryRootDefinitions.For(supply);var emptyMetric=supply.MobileMetricRecords[id];
        var emptyCast=MobileTumoDemoPolicy.StageAccept(supply,id,generation,Token("old-empty"),Token("old-empty-request"),987654320,now,
            emptyMetric.Resources.Mp,emptyMetric.Resources.MaxMp,normal.TargetCreation,emptyDefinition,normal.TargetSessionEpoch,normal.TargetUid,
            ordinaryDispatchFrame:dispatch,ordinaryOrigin:origin);
        MobileTumoDemoPolicy.StageOrdinaryActivate(supply,id,emptyCast.Sequence,now+5,dispatch+5);
        Impact(supply,emptyCast,now+6,dispatch+6);
        MobileTumoDemoPolicy.StageOrdinaryRetire(supply,id,emptyCast.Sequence,now+7,dispatch+7);
        MobileTumoDemoPolicy.StageEnd(supply,id,emptyCast.Sequence,now+1067,false,"normal");BusinessStore.Validate(supply);
        var glove=MobileTumoEquipmentPolicy.Bag(supply,id).Single(p=>p.Item.TypeId==1005);
        MobileTumoEquipmentPolicy.StageSwap(supply,id,glove.Slot,uint.MaxValue,true);
        var gasDefinition=BladeRootEnduranceDefinitions.Find(11069)!;now=Time(supply);
        var m=supply.MobileMetricRecords[id];
        var gasCast=MobileTumoDemoPolicy.StageAccept(supply,id,generation,Token("gas"),Token("gas-request"),987654321,now,
            m.Resources.Mp,m.Resources.MaxMp,normal.TargetCreation,gasDefinition,normal.TargetSessionEpoch,normal.TargetUid);
        MobileTumoDemoPolicy.StageEnd(supply,id,gasCast.Sequence,now+1,true,"private-gas-cancel");
        var gas=MobileTumoDemoPolicy.Gas(supply,id)!;
        var supplied=MobileBladeGasSupplyStorePolicy.StageSupply(supply,id,generation,Token("supply"),Token("supply-request"),now+2,
            gas.Revision,gas.Current,supply.MobileTumoCasts![id].Revision,normal.TargetSessionEpoch!,8);
        BusinessStore.Validate(supply);
        Check(early&&same==normal&&Json(replayState)==beforeReplay&&supplied.GasAdded==1&&supplied.GasAfter.Current==10&&Json(state)==original,
            "private-frequency-replay-and-later-gas-refill-include-ordinary-revisions-no-live-mutation");
        return checks;
    }
}
