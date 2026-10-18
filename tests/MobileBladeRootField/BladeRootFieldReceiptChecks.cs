using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

// One call in the real Field29 TCP after two different admitted targets have
// completed. All negative edits below are private clones; no live seed/HP edits.
internal static class BladeRootFieldReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string before=JsonSerializer.Serialize(state,BusinessStore.Json);
        var ledger=state.MobileTumoCasts![id];
        var completed=ledger.Casts.Where(c=>c.RootImpact is not null&&c.Status!="pending").ToArray();
        if(completed.Select(c=>c.TargetUid).Distinct().Count()<2)
            throw new InvalidOperationException("blade_root_field_checks_require_two_actual_targets");
        var chosen=completed[0];
        uint other=MobileBladeRootFieldContract.TargetCatalog.First(d=>d.SpawnId!=chosen.TargetUid).SpawnId;
        int checks=0;
        void Check(bool value,string name)
        {if(!value)throw new InvalidOperationException("blade_root_field_clone:"+name);checks++;Console.WriteLine("PASS blade-root-field-clone "+name);}
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        void Replace(OnlineState next,Func<StoredMobileTumoCast,StoredMobileTumoCast> edit)
        {
            var owner=next.MobileTumoCasts![id];var values=owner.Casts.ToList();
            int index=checked((int)chosen.Sequence-1);values[index]=edit(values[index]);
            next.MobileTumoCasts[id]=owner with{Casts=values};
        }
        bool Reject(Action<OnlineState> edit)
        {
            var clone=Clone();edit(clone);
            try{MobileTumoDemoPolicy.Validate(clone);return false;}
            catch(InvalidDataException){return true;}
            catch(NotSupportedException){return true;}
        }

        var exact=Clone();MobileTumoDemoPolicy.Validate(exact);
        Check(MobileBladeRootCombatPolicy.FieldWorldEnabled(exact)&&!MobileBladeRootCombatPolicy.SingleWorldEnabled(exact)&&
            MobileTumoDemoPolicy.CastVersion(exact)==4&&exact.MobileBladeRootCombats![id].Version==4&&
            exact.MobileTumoWeapons![id]==state.MobileTumoWeapons![id]&&JsonSerializer.Serialize(exact,BusinessStore.Json)==before,
            "field-v4-roundtrip-one-blade");

        var catalog=MobileBladeRootFieldContract.TargetCatalog;
        var source=MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,true)
            .Where(d=>d.MapId==8&&d.PrototypeId==1183&&d.ModelId==4058).OrderBy(d=>d.SpawnId).ToArray();
        Check(catalog.Count==29&&catalog.SequenceEqual(source)&&catalog.Select(d=>d.SpawnId).Distinct().Count()==29&&
            catalog.All(d=>float.IsFinite(d.X)&&float.IsFinite(d.Y)&&float.IsFinite(d.Z)&&
                MobileBladeRootFieldContract.IsTarget(d.SpawnId))&&!MobileBladeRootFieldContract.IsTarget(45132)&&
            MobileBladeRootFieldContract.DirectoryDigest.Length==64,"one-exact-source-catalog-no-guide");

        Check(Reject(s=>Replace(s,c=>c with{TargetUid=null}))&&Reject(s=>Replace(s,c=>c with{TargetUid=0}))&&
            Reject(s=>Replace(s,c=>c with{TargetUid=45132}))&&Reject(s=>Replace(s,c=>c with{TargetUid=uint.MaxValue})),
            "accepted-uid-required-and-bounded");

        bool ReplayReject(uint uid,long creation)
        {
            var replay=Clone();string snapshot=JsonSerializer.Serialize(replay,BusinessStore.Json);bool rejected=false;
            try{MobileTumoDemoPolicy.StageAccept(replay,id,replay.AdventurePlayers[id].CharacterGeneration,
                chosen.OperationId,chosen.RequestHash,chosen.Serial,chosen.AcceptedMs,chosen.MpBefore,chosen.MaxMp,
                creation,MobileTumoDemoPolicy.DefinitionFor(replay,chosen),chosen.TargetSessionEpoch,uid);}
            catch(InvalidOperationException e){rejected=e.Message=="mobile_tumo_cast_replay_conflict";}
            return rejected&&JsonSerializer.Serialize(replay,BusinessStore.Json)==snapshot;
        }
        Check(Reject(s=>Replace(s,c=>c with{TargetUid=other}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{TargetUid=other}}))&&
            ReplayReject(other,chosen.TargetCreation)&&ReplayReject(chosen.TargetUid!.Value,chosen.TargetCreation+1),
            "accepted-impact-uid-and-replay-creation-must-agree");

        Check(Reject(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{TargetSessionEpoch=new string('A',31)}}))&&
            Reject(s=>Replace(s,c=>c with{TargetSessionEpoch=null}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{TargetCreation=c.TargetCreation+1}})),
            "uid-epoch-creation-remain-one-target");

        var wrong=Clone();var owner=wrong.MobileTumoCasts![id];var last=owner.Casts[^1];
        var pending=last with{Status="pending",EndedMs=0,Reason="",RootImpact=null};
        wrong.MobileTumoCasts[id]=owner with{Casts=[..owner.Casts.Take(owner.Casts.Count-1),pending]};
        uint wrongUid=catalog.First(d=>d.SpawnId!=pending.TargetUid).SpawnId;
        string wrongBefore=JsonSerializer.Serialize(wrong,BusinessStore.Json);bool wrongTarget=false;
        try{MobileBladeRootCombatPolicy.StageImpact(wrong,id,wrong.AdventurePlayers[id].CharacterGeneration,
            pending.Sequence,pending.AcceptedMs,1,pending.TargetSessionEpoch!,pending.TargetCreation,1,144,wrongUid);}
        catch(InvalidOperationException e){wrongTarget=e.Message=="blade_root_impact_stale_or_duplicate";}
        Check(wrongTarget&&JsonSerializer.Serialize(wrong,BusinessStore.Json)==wrongBefore,
            "actual-impact-target-mismatch-does-not-mutate-proposal");

        var old=Clone();old.MobileTumoWorld=new(){Version=3,Policy=MobileBladeRootCombatContract.RuntimeMode,Sha256=MobileBladeRootCombatPolicy.Hash};
        string oldBefore=JsonSerializer.Serialize(old,BusinessStore.Json);bool oldRejected=false,fieldRejected=false;
        try{MobileTumoDemoPolicy.Open(old,true,true,true,true);}
        catch(InvalidDataException e){oldRejected=e.Message==MobileBladeRootCombatPolicy.FieldSeparateFreshError;}
        var field=Clone();string fieldBefore=JsonSerializer.Serialize(field,BusinessStore.Json);
        try{MobileTumoDemoPolicy.Open(field,true,true,true);}
        catch(InvalidDataException e){fieldRejected=e.Message==MobileBladeRootCombatPolicy.SeparateFreshError;}
        Check(oldRejected&&fieldRejected&&JsonSerializer.Serialize(old,BusinessStore.Json)==oldBefore&&
            JsonSerializer.Serialize(field,BusinessStore.Json)==fieldBefore,"separate-fresh-markers-no-migration");

        Check(Reject(s=>{var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{DrawCount=rng.DrawCount+1};})&&
            Reject(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{MaximumHp=145}}))&&
            completed.All(c=>c.TargetUid==c.RootImpact!.TargetUid&&c.TargetSessionEpoch==c.RootImpact.TargetSessionEpoch&&
                c.TargetCreation==c.RootImpact.TargetCreation&&c.RootImpact.MaximumHp==144)&&
            JsonSerializer.Serialize(state,BusinessStore.Json)==before,"two-actual-target-replay-and-live-state-unchanged");
        return checks;
    }
}
