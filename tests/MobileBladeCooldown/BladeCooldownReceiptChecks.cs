using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

// Private state clones only. The Host runs the real accepted/rejected/expiry,
// cancellation and cold-login chain; these checks never alter its clock or RNG.
internal static class BladeCooldownReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);
        var all=state.MobileTumoCasts![id].Casts;
        var normal=all.FirstOrDefault(c=>c.Status=="resolved")??throw new InvalidOperationException("cooldown_checks_need_real_normal");
        var cancelled=all.FirstOrDefault(c=>c.Status=="cancelled")??throw new InvalidOperationException("cooldown_checks_need_real_cancel");
        var repeated=all.GroupBy(c=>c.DefinitionId).FirstOrDefault(g=>g.Count()>=2)??throw new InvalidOperationException("cooldown_checks_need_real_repeated_definition");
        int generation=state.AdventurePlayers[id].CharacterGeneration;int checks=0;
        var definitions=BladeRootEnduranceDefinitions.All;
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException("blade-cooldown-clone:"+name);checks++;Console.WriteLine("PASS blade-cooldown-clone "+name);}
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        bool RejectNoMutation(OnlineState s,Action action,string? code=null)
        {
            string before=JsonSerializer.Serialize(s,BusinessStore.Json);bool rejected=false;
            try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException)
            {rejected=code is null||e.Message==code;}
            return rejected&&before==JsonSerializer.Serialize(s,BusinessStore.Json);
        }
        void Replace(OnlineState s,long sequence,Func<StoredMobileTumoCast,StoredMobileTumoCast> edit)
        {var ledger=s.MobileTumoCasts![id];var rows=ledger.Casts.ToList();int n=checked((int)sequence-1);rows[n]=edit(rows[n]);s.MobileTumoCasts[id]=ledger with{Casts=rows};}
        bool Invalid(Func<StoredMobileTumoCast,StoredMobileTumoCast> edit)
        {var s=Clone();Replace(s,normal.Sequence,edit);try{MobileTumoDemoPolicy.Validate(s);return false;}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException){return true;}}
        OnlineState Prefix(long sequence)
        {
            var s=Clone();var ledger=s.MobileTumoCasts![id];var rows=ledger.Casts.Where(c=>c.Sequence<=sequence).ToList();
            var impacts=rows.SelectMany(c=>new[]{c.RootImpact,c.FollowupImpact}).OfType<StoredMobileBladeRootImpact>().ToArray();
            var rng=s.MobileBladeRootCombats![id];uint seed=rng.InitialProbabilitySeed;uint external=rng.InitialExternalSeed!.Value;
            foreach(var impact in impacts){seed=impact.Trace.SeedAfter;if(impact.Trace.PhysicalAttack is{} physical)external=physical.ExternalSeedAfter;}
            s.MobileBladeRootCombats[id]=rng with{ProbabilitySeed=seed,ExternalSeed=external,Revision=1+impacts.Length,
                DrawCount=impacts.Sum(x=>(long)x.Trace.DrawCount),ExternalDrawCount=impacts.Sum(x=>(long)(x.Trace.PhysicalAttack?.ExternalDrawCount??0))};
            s.MobileTumoCasts[id]=ledger with{Casts=rows,NextSequence=rows.Count+1,Revision=1+rows.Count+impacts.Length+rows.Count(c=>c.Status!="pending")};
            var metric=s.MobileMetricRecords[id];s.MobileMetricRecords[id]=metric with{Resources=metric.Resources with{Mp=rows.Count==0?all[0].MpBefore:rows[^1].MpAfter}};
            MobileTumoDemoPolicy.Validate(s);return s;
        }
        string Token(string tag)=>Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes("private-cooldown-clone-"+tag)));
        StoredMobileTumoCast Accept(OnlineState s,MobileBladeActionDefinition definition,long now,string tag)
        {
            var metric=s.MobileMetricRecords[id];return MobileTumoDemoPolicy.StageAccept(s,id,generation,Token(tag),Token("request-"+tag),123456789,now,
                metric.Resources.Mp,metric.Resources.MaxMp,normal.TargetCreation,definition,normal.TargetSessionEpoch,normal.TargetUid);
        }
        var exact=Clone();MobileTumoDemoPolicy.Validate(exact);
        int[] durations=[1500,5000,2000,4000,3000,8000,6500];
        Check(MobileTumoDemoPolicy.CastVersion(exact)==32&&exact.MobileBladeRootCombats![id].Version==32&&
            definitions.Select(d=>d.Cooldown!.DurationMs).SequenceEqual(durations)&&
            definitions.All(d=>d.Cooldown is{Version:1,PolicyId:MobileBladeCooldownContract.PolicyId}&&d.Cooldown.DurationMs>d.NormalStopMilliseconds)&&
            all.All(c=>c.Cooldown==MobileTumoDemoPolicy.DefinitionFor(state,c).Cooldown&&c.CooldownReadyAtMs==c.AcceptedMs+c.Cooldown!.DurationMs)&&
            repeated.Zip(repeated.Skip(1)).All(pair=>pair.Second.AcceptedMs>=pair.First.CooldownReadyAtMs)&&
            all.Select(c=>c.DefinitionId).Distinct().Count()>=2&&exact.MobileTumoWeapons![id]==state.MobileTumoWeapons![id]&&
            JsonSerializer.Serialize(exact,BusinessStore.Json)==original,
            "v32-exact-seven-NEW-tiers-real-repeat-boundary-one-blade-cold-roundtrip");

        Check(Invalid(c=>c with{Cooldown=null})&&Invalid(c=>c with{CooldownReadyAtMs=null})&&
            Invalid(c=>c with{Cooldown=c.Cooldown! with{PolicyId="unapproved"}})&&
            Invalid(c=>c with{Cooldown=c.Cooldown! with{Version=2}})&&
            Invalid(c=>c with{Cooldown=c.Cooldown! with{DurationMs=c.Cooldown!.DurationMs+1}})&&
            Invalid(c=>c with{CooldownReadyAtMs=c.CooldownReadyAtMs+1}),
            "cold-rejects-policy-version-duration-null-and-deadline-tamper");

        var boundary=Prefix(normal.Sequence);var definition=MobileTumoDemoPolicy.DefinitionFor(state,normal);long ready=normal.CooldownReadyAtMs!.Value;
        int mp=boundary.MobileMetricRecords[id].Resources.Mp;var beforeRng=boundary.MobileBladeRootCombats![id];
        bool early=RejectNoMutation(boundary,()=>Accept(boundary,definition,ready-1,"early"),MobileBladeCooldownContract.CooldownError);
        var accepted=Accept(boundary,definition,ready,"at-deadline");
        Check(early&&accepted.AcceptedMs==ready&&accepted.CooldownReadyAtMs==ready+definition.Cooldown!.DurationMs&&
            boundary.MobileMetricRecords[id].Resources.Mp==mp-definition.ManaCost&&boundary.MobileBladeRootCombats[id]==beforeRng,
            "deadline-minus1-no-mutation-exact-deadline-one-normal-MP-debit-no-RNG");
        MobileTumoDemoPolicy.StageEnd(boundary,id,accepted.Sequence,ready,true,"private_clone_cancel");MobileTumoDemoPolicy.Validate(boundary);

        var replay=Prefix(normal.Sequence);string beforeReplay=JsonSerializer.Serialize(replay,BusinessStore.Json);
        var prior=MobileTumoDemoPolicy.StageAccept(replay,id,generation,normal.OperationId,normal.RequestHash,normal.Serial,
            Math.Max(0,normal.AcceptedMs-1),0,0,normal.TargetCreation,definition,normal.TargetSessionEpoch,normal.TargetUid);
        Check(prior==normal&&JsonSerializer.Serialize(replay,BusinessStore.Json)==beforeReplay&&
            RejectNoMutation(replay,()=>MobileTumoDemoPolicy.StageAccept(replay,id,generation,normal.OperationId,Token("wrong-request"),normal.Serial,
                ready,mp,110,normal.TargetCreation,definition,normal.TargetSessionEpoch,normal.TargetUid),"mobile_tumo_cast_replay_conflict"),
            "same-operation-replays-before-clock-cooldown-resource-gates-conflict-rejected");

        var anchor=all.FirstOrDefault(c=>c.Status!="pending"&&c.EndedMs<c.CooldownReadyAtMs)
            ??throw new InvalidOperationException("cooldown_checks_need_ended_before_deadline");
        var independent=Prefix(anchor.Sequence);var used=independent.MobileTumoCasts![id].Casts.Select(c=>c.DefinitionId).ToHashSet();
        var other=definitions.First(d=>!used.Contains(d.DefinitionId));var anchorDefinition=MobileTumoDemoPolicy.DefinitionFor(state,anchor);
        long retained=MobileTumoDemoPolicy.ReadyAt(independent,id,anchorDefinition);
        var different=Accept(independent,other,anchor.EndedMs,"other-definition");
        Check(different.DefinitionId==other.DefinitionId&&MobileTumoDemoPolicy.ReadyAt(independent,id,anchorDefinition)==retained&&
            retained>anchor.EndedMs&&different.CooldownReadyAtMs==anchor.EndedMs+other.Cooldown!.DurationMs,
            "independent-other-definition-accepts-while-first-skill-remains-cooling");
        MobileTumoDemoPolicy.StageEnd(independent,id,different.Sequence,anchor.EndedMs,true,"private_clone_cancel");MobileTumoDemoPolicy.Validate(independent);

        var cancelledPrefix=Prefix(cancelled.Sequence);var cancelledDefinition=MobileTumoDemoPolicy.DefinitionFor(state,cancelled);
        long deadline=cancelled.CooldownReadyAtMs!.Value;
        Check(MobileTumoDemoPolicy.ReadyAt(cancelledPrefix,id,cancelledDefinition)==deadline&&
            RejectNoMutation(cancelledPrefix,()=>Accept(cancelledPrefix,cancelledDefinition,deadline-1,"after-cancel"),MobileBladeCooldownContract.CooldownError)&&
            all.All(c=>c.CooldownReadyAtMs==c.AcceptedMs+c.Cooldown!.DurationMs),
            "real-cancel-and-any-followup-preserve-first-acceptance-deadline");

        var rollback=Prefix(normal.Sequence);long latest=MobileTumoDemoPolicy.MaximumAcceptedMs(rollback,id);
        var unused=definitions.First(d=>d.DefinitionId!=definition.DefinitionId);string beforeRollback=JsonSerializer.Serialize(rollback,BusinessStore.Json);
        bool clockRejected=RejectNoMutation(rollback,()=>Accept(rollback,unused,latest-1,"rollback"),MobileBladeCooldownContract.ClockRollbackError);
        var cold=JsonSerializer.Deserialize<OnlineState>(beforeRollback,BusinessStore.Json)!;MobileTumoDemoPolicy.Validate(cold);
        Check(latest>0&&clockRejected&&MobileTumoDemoPolicy.ReadyAt(cold,id,definition)==ready&&
            MobileTumoDemoPolicy.MaximumAcceptedMs(cold,id)==latest&&
            RejectNoMutation(cold,()=>Accept(cold,definition,long.MaxValue,"overflow")),
            "UTC-rollback-rejects-new-cold-keeps-absolute-deadline-overflow-no-mutation");

        bool Old(int version,string runtime,string hash)
        {var s=Clone();s.MobileTumoWorld=new(){Version=version,Policy=runtime,Sha256=hash};return MobileBladeRootCombatPolicy.IsLegacyCatalogWorld(s)&&
            RejectNoMutation(s,()=>MobileTumoDemoPolicy.Open(s,true,true,true,false,true),MobileBladeRootCombatContract.CatalogFreshError);}
        Check(MobileBladeRootCombatPolicy.LegacyCatalog11Hash=="f7f6afa68fa236e6b2dd3e10996410572bfe179bcc34a5b3e450d67700c678e5"&&
            MobileBladeRootCombatPolicy.LegacyCatalog11FieldHash=="67ae661e90b20396d33dcf9e497189073d535843386521311867aa675d7abbe6"&&
            MobileBladeRootCombatPolicy.LegacyCatalog11EnduranceHash=="bc543ec777b856a15ae9e99fc04c449c1cf378782e50770600025a21f31064df"&&
            Old(27,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog11Hash)&&
            Old(28,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog11FieldHash)&&
            Old(29,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog11EnduranceHash)&&
            BladeActionDefinitions.All.All(d=>d.Cooldown is null)&&original==JsonSerializer.Serialize(state,BusinessStore.Json),
            "exact137-legacy27-to29-new-fresh-old-demo-null-live-state-untouched");
        return checks;
    }
}
