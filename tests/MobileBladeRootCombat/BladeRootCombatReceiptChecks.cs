using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

// Called once by the joint real TCP fixture after a completed root impact.
// Every mutation below is to an uncommitted clone. Live RNG is never forced.
internal static class BladeRootCombatReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string before=JsonSerializer.Serialize(state,BusinessStore.Json);
        var live=state.MobileTumoCasts![id].Casts.First(c=>c.RootImpact is not null&&c.Status!="pending");
        int count=0;
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException("blade_root_clone:"+name);count++;Console.WriteLine("PASS blade-root-clone "+name);}
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        bool Rejected(Action<OnlineState> edit)
        {
            var clone=Clone();edit(clone);
            try{MobileTumoDemoPolicy.Validate(clone);return false;}
            catch(InvalidDataException){return true;}
            catch(NotSupportedException){return true;}
        }
        void Replace(OnlineState clone,Func<StoredMobileTumoCast,StoredMobileTumoCast> edit)
        {
            var owner=clone.MobileTumoCasts![id];int index=checked((int)live.Sequence-1);
            var values=owner.Casts.ToList();values[index]=edit(values[index]);clone.MobileTumoCasts[id]=owner with{Casts=values};
        }

        var exact=Clone();MobileTumoDemoPolicy.Validate(exact);
        Check(MobileBladeRootCombatPolicy.WorldEnabled(exact)&&exact.MobileTumoCasts![id].Version==3&&
            exact.MobileTumoWeapons![id]==state.MobileTumoWeapons![id]&&
            JsonSerializer.Serialize(exact,BusinessStore.Json)==before,"roundtrip-replay-one-blade");

        Check(Rejected(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{TargetSessionEpoch=new string('A',31)}}))&&
            Rejected(s=>Replace(s,c=>c with{TargetSessionEpoch=null}))&&
            Rejected(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{TargetCreation=c.TargetCreation+1}})),"epoch-and-creation-bound");

        Check(Rejected(s=>Replace(s,c=>c with{DefinitionId=MobileBladeActionContract.TumoDefinitionId}))&&
            Rejected(s=>Replace(s,c=>c with{ConfigurationDigest=new string('0',64)}))&&
            Rejected(s=>Replace(s,c=>c with{SourceSkillId=c.SourceSkillId==2359?2360:2359})),"exact-combat-definition");

        Check(Rejected(s=>{var o=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=o with{ProbabilitySeed=unchecked(o.ProbabilitySeed+1)};})&&
            Rejected(s=>{var o=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=o with{DrawCount=o.DrawCount+1};})&&
            Rejected(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{Trace=c.RootImpact!.Trace with{RawFactor=c.RootImpact!.Trace.RawFactor+1}}})),"rng-and-derived-arithmetic-replay");

        var duplicate=Clone();var owner=duplicate.MobileTumoCasts![id];
        // Pick the actual final cast if it has impact; otherwise make only its
        // duplicate guard explicit in this private clone, without committing.
        var last=owner.Casts[^1];
        var duplicateCast=last with{Status="pending",EndedMs=0,Reason="",RootImpact=live.RootImpact,
            TargetCreation=live.TargetCreation,TargetSessionEpoch=live.TargetSessionEpoch};
        duplicate.MobileTumoCasts[id]=owner with{Casts=[..owner.Casts.Take(owner.Casts.Count-1),duplicateCast]};
        string duplicateBefore=JsonSerializer.Serialize(duplicate,BusinessStore.Json);bool duplicateRejected=false;
        try{MobileBladeRootCombatPolicy.StageImpact(duplicate,id,duplicate.AdventurePlayers[id].CharacterGeneration,last.Sequence,
            Math.Max(last.AcceptedMs,live.RootImpact!.ResolvedMs),live.RootImpact!.Frame,live.TargetSessionEpoch!,live.TargetCreation,
            live.RootImpact!.TargetRevision,live.RootImpact!.Trace.HpBefore);}
        catch(InvalidOperationException){duplicateRejected=true;}
        Check(duplicateRejected&&JsonSerializer.Serialize(duplicate,BusinessStore.Json)==duplicateBefore,"duplicate-impact-no-proposal-mutation");

        Check(Rejected(s=>Replace(s,c=>c with{Status="resolved",RootImpact=null}))&&
            Rejected(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{MaximumHp=145}})),"resolved-needs-exact-impact");

        var old=Clone();old.MobileTumoWorld=new(){Version=2,Policy=MobileBladeActionContract.RuntimeMode,Sha256=MobileTumoDemoPolicy.Hash};
        old.MobileBladeRootCombats=null;string oldBefore=JsonSerializer.Serialize(old,BusinessStore.Json);bool freshRequired=false;
        try{MobileTumoDemoPolicy.Open(old,true,true,true);}
        catch(InvalidDataException error){freshRequired=error.Message==MobileBladeRootCombatPolicy.SeparateFreshError;}
        Check(freshRequired&&JsonSerializer.Serialize(old,BusinessStore.Json)==oldBefore,"v2-save-requires-new-fresh");

        // Small fixed seeds exercise pure arithmetic only. Seed12's first draw
        // is97, a real miss under95%; seed0 consumes hit/factor/critical draws.
        var miss=BladeRootCombatArithmetic.Resolve(2359,1038,1,1,0,144,12);
        var tumo=BladeRootCombatArithmetic.Resolve(2359,1038,1,1,0,144,0);
        var wubu=BladeRootCombatArithmetic.Resolve(2360,11027,1,1,0,144,0);
        Check(miss.Outcome=="miss"&&miss.HitDraw.Draw==97&&miss.DrawCount==1&&miss.Damage==0&&miss.HpAfter==144&&
            tumo.RawFactor==200&&wubu.RawFactor==160&&tumo.DrawCount==3&&wubu.DrawCount==3&&
            tumo.Settlement is{CriticalChance:0,CriticalBonus:0,SeriesPercent:100}&&
            wubu.Settlement is{CriticalChance:0,CriticalBonus:0,SeriesPercent:100}&&
            JsonSerializer.Serialize(state,BusinessStore.Json)==before,"pure-miss-and-two-source-roots-live-unchanged");
        return count;
    }
}
