using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

// Called once after the real TCP chain has completed at least one Tumo and one
// Wubu action. All mutations below are private JSON clones, never live state.
internal static class BladeActionReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        int checks=0;
        void Check(bool ok,string name)
        {if(!ok)throw new Exception("blade receipt: "+name);Console.WriteLine("PASS receipt clone "+name);checks++;}
        static void Denied(Action action,string code)
        {
            try{action();}
            catch(InvalidDataException e)when(e.Message==code){return;}
            catch(InvalidOperationException e)when(e.Message==code){return;}
            throw new Exception("expected receipt rejection: "+code);
        }
        static string Json(OnlineState s)=>JsonSerializer.Serialize(s,BusinessStore.Json);
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(Json(state),BusinessStore.Json)!;
        static void ReplaceFirst(OnlineState s,uint owner,Func<StoredMobileTumoCast,StoredMobileTumoCast> change)
        {
            var ledger=s.MobileTumoCasts![owner];
            s.MobileTumoCasts[owner]=ledger with{Casts=[change(ledger.Casts[0]),..ledger.Casts.Skip(1)]};
        }
        MobileTumoDemoPolicy.Validate(state);
        var liveLedger=state.MobileTumoCasts![id];
        Check(MobileTumoDemoPolicy.WorldEnabled(state)&&liveLedger.Version==2&&
            liveLedger.Casts.Any(c=>c.DisplaySkillId==1038)&&liveLedger.Casts.Any(c=>c.DisplaySkillId==11027)&&
            liveLedger.Casts.All(c=>c.Status!="pending"&&MobileTumoDemoPolicy.DefinitionFor(c)==BladeActionDefinitions.Find(c.DefinitionId!))&&
            state.MobileTumoWeapons![id].Version==1&&state.AdventurePlayers[id].Inventory.Items.Count==1,
            "mixed real receipts have exact v2 definitions and retain the one source inventory");

        Func<StoredMobileTumoCast,StoredMobileTumoCast>[] missing=[
            c=>c with{SourceSkillId=null},c=>c with{DisplaySkillId=null},c=>c with{SkillLevel=null},
            c=>c with{ManaCost=null},c=>c with{DefinitionId=null},c=>c with{ConfigurationDigest=null}];
        foreach(var change in missing)
        {var s=Clone();ReplaceFirst(s,id,change);Denied(()=>MobileTumoDemoPolicy.Validate(s),"blade_action_cast_definition");}
        Check(true,"each nullable parse field is mandatory after v2 admission");
        Func<StoredMobileTumoCast,StoredMobileTumoCast>[] wrong=[
            c=>c with{SourceSkillId=c.SourceSkillId==2359?2360:2359},
            c=>c with{DisplaySkillId=c.DisplaySkillId==1038?11027:1038},c=>c with{SkillLevel=2},
            c=>c with{ManaCost=2},c=>c with{DefinitionId="not-a-catalog-definition"},
            c=>c with{ConfigurationDigest=new string('0',64)}];
        foreach(var change in wrong)
        {var s=Clone();ReplaceFirst(s,id,change);Denied(()=>MobileTumoDemoPolicy.Validate(s),"blade_action_cast_definition");}
        Check(true,"mismatched source display level cost name or configuration cannot enter the ledger");

        var legacy=Clone();
        legacy.MobileTumoWorld=new(){Version=1,Policy=MobileTumoDemoContract.RuntimeMode,
            Sha256=AdventureInitialPolicy.Digest(MobileTumoDemoContract.RuntimeMode+"|male1011-fresh-only|source2359-mobile1038-L1-MP1|real-one-blade0-3-53|portal25-8-existing|known28732|no-damage|new-stage0-666-266-stop1000")};
        var onlyTumo=legacy.MobileTumoCasts![id].Casts.First(c=>c.DisplaySkillId==1038);
        legacy.MobileTumoCasts[id]=legacy.MobileTumoCasts[id] with{Version=1,NextSequence=2,Casts=[onlyTumo with{
            Sequence=1,SourceSkillId=null,DisplaySkillId=null,SkillLevel=null,ManaCost=null,DefinitionId=null,ConfigurationDigest=null}]};
        var decoded=JsonSerializer.Deserialize<OnlineState>(Json(legacy),BusinessStore.Json)!;
        string unchanged=Json(decoded);
        Denied(()=>MobileTumoDemoPolicy.Open(decoded,true,true),MobileBladeActionContract.LegacySaveError);
        Check(MobileTumoDemoPolicy.IsLegacyWorld(decoded)&&!MobileTumoDemoPolicy.WorldEnabled(decoded)&&Json(decoded)==unchanged&&
            decoded.MobileTumoCasts![id].Casts[0].SourceSkillId is null,
            "old marker is readable for precise fresh-v2 guidance without mutation or implicit skill identity");

        var downgraded=Clone();downgraded.MobileTumoCasts![id]=downgraded.MobileTumoCasts[id] with{Version=1};
        Denied(()=>MobileTumoDemoPolicy.Validate(downgraded),"mobile_tumo_cast_ledger");
        var corrupt=Clone();corrupt.MobileTumoWorld=corrupt.MobileTumoWorld! with{Sha256=new string('0',64)};
        string corruptBefore=Json(corrupt);
        Denied(()=>MobileTumoDemoPolicy.Open(corrupt,true,true),"blade_action_fresh_world_required");
        Check(Json(corrupt)==corruptBefore,"v2 cannot downgrade its cast owner or rewrite an unrecognized marker");

        var replay=Clone();var first=replay.MobileTumoCasts![id].Casts[0];
        var definition=MobileTumoDemoPolicy.DefinitionFor(first);string replayBefore=Json(replay);
        var same=MobileTumoDemoPolicy.StageAccept(replay,id,replay.AdventurePlayers[id].CharacterGeneration,
            first.OperationId,first.RequestHash,first.Serial,first.AcceptedMs,first.MpBefore,first.MaxMp,first.TargetCreation,definition);
        var other=definition.DisplaySkillId==1038?BladeActionDefinitions.Wubu:BladeActionDefinitions.Tumo;
        Denied(()=>MobileTumoDemoPolicy.StageAccept(replay,id,replay.AdventurePlayers[id].CharacterGeneration,
            first.OperationId,first.RequestHash,first.Serial,first.AcceptedMs,first.MpBefore,first.MaxMp,first.TargetCreation,other),"mobile_tumo_cast_replay_conflict");
        Check(same==first&&Json(replay)==replayBefore,"one operation sequence replays exactly and cannot be reinterpreted as the other skill");

        var pending=Clone();var metric=pending.MobileMetricRecords[id];
        if(metric.Resources.Mp<1)throw new Exception("fixture requires actual remaining MP after bounded live actions");
        var accepted=MobileTumoDemoPolicy.StageAccept(pending,id,pending.AdventurePlayers[id].CharacterGeneration,
            new string('A',64),new string('B',64),uint.MaxValue,liveLedger.Casts.Max(c=>c.EndedMs)+1,
            metric.Resources.Mp,metric.Resources.MaxMp,first.TargetCreation,BladeActionDefinitions.Wubu);
        var beforeEnd=MobileTumoDemoPolicy.DefinitionFor(accepted);
        var ended=MobileTumoDemoPolicy.StageEnd(pending,id,accepted.Sequence,accepted.AcceptedMs+1,true,"fixture_cancel");
        MobileTumoDemoPolicy.Validate(pending);
        Check(ended.Status=="cancelled"&&MobileTumoDemoPolicy.DefinitionFor(ended)==beforeEnd&&ended.MpAfter==ended.MpBefore-1&&
            pending.MobileMetricRecords[id].Resources.Mp==metric.Resources.Mp-1,
            "accept and cancel preserve the same Wubu identity and single MP1 transaction");

        var history=Clone();var after=history.MobileTumoCasts![id].Casts.Last().MpAfter;
        var current=history.MobileMetricRecords[id];int changedMp=after==100?99:after+1;
        history.MobileMetricRecords[id]=current with{Resources=current.Resources with{Mp=changedMp}};
        MobileTumoDemoPolicy.Validate(history);
        Check(changedMp!=after&&history.MobileTumoCasts[id].Casts.Last().MpAfter==after,
            "historical debit receipts do not prohibit a different current MP from the existing regeneration producer");
        return checks;
    }
}
