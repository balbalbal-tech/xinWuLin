using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Training;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed partial class ActiveSkillService
{
    internal static void Validate(OnlineState state)
    {
        if(state.ActiveSkills is null||state.ActiveSkills.Count>AdventureInitialPolicy.MaximumPlayers||state.ActiveSkills.Values.Count(s=>s?.OrdinaryTraining is null)>MaximumQaOwners)throw new InvalidDataException("active_owner_schema");
        if(state.ActiveSkillWorld is not{ } world)
        {
            if(state.ActiveSkills.Count!=0||state.AdventurePlayers.Values.Any(p=>p.CombatResources is not null))throw new InvalidDataException("active_world_required");
            return;
        }
        if(world.Policy!=Policy||world.Revision is <1 or >1_000_000_000)throw new InvalidDataException("active_world_schema");
        if(state.AdventurePlayers.Any(k=>k.Value.CombatResources is not null&&!state.ActiveSkills.ContainsKey(k.Key)))throw new InvalidDataException("active_resource_owner_required");
        foreach(var (id,s) in state.ActiveSkills)
        {
            if(s?.Whole is not null){ValidateWholeOwner(state,id,s);continue;}
            if(s is null||s.DummyRenewals is not null||s.GasRecoveries is not null||s.SecondLesson is not null||id>uint.MaxValue-3_500_000_000U||s.CharacterId!=id||s.Policy!=Policy||s.Provenance!=Provenance||
                !state.Characters.TryGetValue(id,out var c)||!c.Account.StartsWith("qa35_",StringComparison.Ordinal)||
                !state.AdventurePlayers.TryGetValue(id,out var p)||!state.Gameplay.Actors.TryGetValue(id,out var a)||
                state.CombatSkills.ContainsKey(id)||s.Generation!=p.CharacterGeneration||s.Generation!=a.Generation||
                s.Revision is <1 or >AdventureInitialPolicy.MaximumRevision||s.InitialGas is <0 or >10||s.LastCastSequence is <0 or >32||s.LastEventId<0||
                s.Revision>1+4*s.LastCastSequence||
                s.CooldownUntilMs<0||s.PendingCastId is null||s.Learned is null||s.Learned.Count!=2||
                s.Learned.GetValueOrDefault(34) is not{Id:34,BaseLevel:1,EffectiveLevel:1}||s.Learned.GetValueOrDefault(35) is not{Id:35,BaseLevel:1,EffectiveLevel:1}||
                p.CombatResources is not{Policy:Policy,MaxGas:10,GasReductionSlot10e:0} r||r.Gas is <0 or >10||
                s.Casts is null||s.Casts.Count>32||s.Casts.Count!=s.LastCastSequence||s.Events is null||s.Events.Count>128)
                throw new InvalidDataException("active_owner_schema");
            var t=s.Target;
            if(t is null||t.Id!=3_500_000_000L+id||t.Generation!=1||t.Revision is <1 or >AdventureInitialPolicy.MaximumRevision||
                t.Revision>1+3*s.LastCastSequence||
                t.ModelResource!=10001||t.MaxHp!=120||t.Hp is <0 or >120||t.Lifecycle!=(t.Hp==0?"dead":"alive")||
                !AdventureInitialPolicy.PositionDomain(t.Position)||t.Position.Map!=100||t.Fetters is null||t.Fetters.Count>2||
                t.FetterCount!=t.Fetters.Count||t.StateFlags!=(t.FetterCount==0?0:2)||
                t.FetterCount==0&&t.FetterDeadlineMs!=0||t.FetterCount>0&&t.FetterDeadlineMs!=t.Fetters.Max(f=>f.DeadlineMs)||
                t.Hp==0&&t.FetterCount!=0||t.Fetters.Any(f=>f is null||f.DeadlineMs<0||!s.Casts.Any(x=>x.CastId==f.CastId)))
                throw new InvalidDataException("active_target_schema");
            int hp=120,gas=s.InitialGas;long sequence=0,previousAccepted=-CooldownMs;List<ActiveSkillEvent> allEvents=[];
            foreach(var cast in s.Casts)
            {
                if(cast is null||cast.Intent is null||cast.Intent.CastSequence!=++sequence||cast.CastId!=$"35-{id}-{s.Generation}-{sequence}"||
                    cast.Intent.SkillId!=35||cast.Intent.SkillLevel!=1||cast.Intent.CasterGeneration!=s.Generation||
                    cast.Intent.TargetId!=t.Id||cast.Intent.TargetGeneration!=t.Generation||cast.Intent.ExpectedRevision<1||cast.Intent.TargetRevision<1||
                    cast.Intent.Version!=1||cast.Intent.RequestId!=""||cast.IntentSha256!=Fingerprint(cast.Intent)||
                    cast.AcceptedMs<0||cast.AcceptedMs<previousAccepted+CooldownMs||cast.ImpactAtMs!=cast.AcceptedMs+ImpactDelayMs||
                    !AdventureInitialPolicy.PositionDomain(cast.CasterPosition)||!InRange(cast.CasterPosition,t.Position)||
                    cast.Status is not("pending" or "resolved" or "miss" or "interrupted")||
                    cast.GasBefore!=gas||cast.GasAfter!=gas-1||cast.GasAfter<0||
                    cast.Events is not{Count:>=1 and <=8}||cast.Events[0].Kind!="Cast")
                    throw new InvalidDataException("active_cast_schema");
                gas=cast.GasAfter;previousAccepted=cast.AcceptedMs;
                ValidateCastSchedule(cast,hp);
                if(cast.DamageTrace is { } trace)
                {
                    if(cast.Status!="resolved"||trace.HpBefore!=hp||trace.HpAfter!=hp-Math.Min(49,hp)||trace.Damage!=Math.Min(49,hp)||
                        trace.Attack!=100||trace.Factor!=95||trace.Defense!=new Type1Defense(18,28,46,46,49)||trace.Destiny!=1000||
                        !cast.Events.Any(e=>e.Kind=="Damage"&&e.Damage==trace.Damage&&e.HpBefore==hp&&e.HpAfter==trace.HpAfter)||
                        !cast.Events.Any(e=>e.Kind=="Hurt"&&e.Damage==trace.Damage&&e.HpBefore==hp&&e.HpAfter==trace.HpAfter))
                        throw new InvalidDataException("active_damage_receipt_schema");
                    hp=trace.HpAfter;
                    if((hp==0)!=cast.Events.Any(e=>e.Kind=="Death"))throw new InvalidDataException("active_death_receipt_schema");
                }
                else if(cast.Status=="resolved"||cast.Events.Any(e=>e.Kind is "Damage" or "Hurt" or "Death"))throw new InvalidDataException("active_missing_damage_receipt");
                foreach(var e in cast.Events)
                {
                    if(e is null||e.EventId<1||e.EventId>s.LastEventId||e.CastId!=cast.CastId||e.CasterId!=id||e.CasterGeneration!=s.Generation||
                        e.TargetId!=t.Id||e.TargetGeneration!=t.Generation||e.RootSkillId!=35||e.StageSkillId!=35||e.SkillLevel!=1||e.SourcePresentationId!=11069||
                        e.Revision<1||e.Revision>s.Revision||e.CompatibilityPolicy!=Policy||e.ServerTimeMs<cast.AcceptedMs||
                        e.Kind is not("Cast" or "Damage" or "Hurt" or "Death" or "Miss" or "Interrupted" or "FetterApplied" or "FetterExpired")||
                        e.HpBefore is <0 or >120||e.HpAfter is <0 or >120||e.Damage<0||
                        e.Kind=="Death"&&(e.Lifecycle!="dead"||e.HpAfter!=0)||e.Kind=="Hurt"&&e.Damage==0)
                        throw new InvalidDataException("active_event_schema");
                    allEvents.Add(e);
                }
            }
            if(hp!=t.Hp||gas!=r.Gas||allEvents.Count!=s.LastEventId||allEvents.Select(e=>e.EventId).Distinct().Count()!=allEvents.Count||
                s.CooldownUntilMs!=(s.Casts.Count==0?0:s.Casts[^1].AcceptedMs+CooldownMs)||
                !s.Events.SequenceEqual(allEvents.OrderBy(e=>e.EventId).TakeLast(128))||
                s.Casts.Count(x=>x.Status=="pending")!=(s.PendingCastId.Length==0?0:1)||
                s.PendingCastId.Length!=0&&!s.Casts.Any(x=>x.CastId==s.PendingCastId&&x.Status=="pending"))
                throw new InvalidDataException("active_authority_receipt_mismatch");
        }
        // Finite rounds own all revision increments. At most32 accepted casts
        // per owner, each contributing bounded Cast/impact/expiry transitions.
        // Reject impossible cold high revisions; legitimate worlds remain far
        // below arithmetic capacity even with every pending cast completing.
        if(world.Revision>1+state.ActiveSkills.Count+state.ActiveSkills.Values.Sum(s=>s.Revision-1))
            throw new InvalidDataException("active_world_revision_history_mismatch");
        if(OnlineSnapshotCapacity.ActiveSkillReserveBytes(state)>0&&OnlineSnapshotCapacity.ProtectedBytes(state)>OnlineSnapshotCapacity.MaximumBytes)
            throw new InvalidDataException("active_pending_snapshot_reservation_missing");
        if(OnlineSnapshotCapacity.ActiveSkillSegmentProtectedBytes(state)>2*1024*1024)
            throw new InvalidDataException("active_snapshot_budget");
    }

    private static void ValidateCastSchedule(StoredActiveCast cast,int hp)
    {
        if(cast.Events[0].ServerTimeMs!=cast.AcceptedMs||cast.Events[0].Lifecycle!="casting"||
            cast.Events[0].HpBefore!=hp||cast.Events[0].HpAfter!=hp||cast.Events[0].Damage!=0||
            cast.Events.Any(e=>e.GasBefore!=cast.GasBefore||e.GasAfter!=cast.GasAfter)||
            cast.Events.Zip(cast.Events.Skip(1)).Any(pair=>pair.First.EventId>=pair.Second.EventId||pair.First.ServerTimeMs>pair.Second.ServerTimeMs))
            throw new InvalidDataException("active_cast_event_order");
        var expected=new List<string>{"Cast"};
        if(cast.Status is "pending" or "interrupted")
        {
            if(cast.HitRate is not null||cast.HitDraw is not null||cast.FactorProbability is not null||cast.FactorDraw is not null||
                cast.FetterDraw is not null||cast.DamageTrace is not null||cast.SeedBefore!=0||cast.SeedAfter!=0)
                throw new InvalidDataException("active_unresolved_random_receipt");
            if(cast.Status=="interrupted")expected.Add("Interrupted");
        }
        else
        {
            int rate=TrainingArithmetic.HitRate(new(100,50,0,0,10,10,5,95));
            var hit=TrainingArithmetic.DrawProbability(cast.SeedBefore,rate);
            if(cast.HitRate!=rate||cast.HitDraw!=hit.Draw)throw new InvalidDataException("active_hit_receipt");
            if(!hit.Passed)
            {
                expected.Add("Miss");
                if(cast.Status!="miss"||cast.SeedAfter!=hit.NextSeed||cast.FactorProbability is not null||cast.FactorDraw is not null||cast.FetterDraw is not null||cast.DamageTrace is not null)
                    throw new InvalidDataException("active_miss_receipt");
            }
            else
            {
                var factor=TrainingArithmetic.DrawProbability(hit.NextSeed,100);
                var damage=ActiveSkillArithmetic.ResolvePrimary(100,hp,factor.NextSeed);
                var fetter=TrainingArithmetic.DrawProbability(damage.NextSeed,25);
                if(cast.Status!="resolved"||cast.FactorProbability!=100||cast.FactorDraw!=factor.Draw||cast.DamageTrace!=damage||cast.FetterDraw!=fetter.Draw||cast.SeedAfter!=fetter.NextSeed)
                    throw new InvalidDataException("active_source_arithmetic_receipt");
                expected.Add("Damage");expected.Add("Hurt");
                if(fetter.Passed&&damage.HpAfter>0)expected.Add("FetterApplied");
                if(damage.HpAfter==0)expected.Add("Death");
            }
        }
        if(cast.Events.Count>expected.Count&&expected.Contains("FetterApplied"))expected.Add("FetterExpired");
        if(!cast.Events.Select(e=>e.Kind).SequenceEqual(expected)||cast.Events.Skip(1).Any(e=>e.ServerTimeMs<cast.ImpactAtMs)||
            cast.Events.Any(e=>e.Kind=="FetterApplied"&&(e.StateFlags!=2||e.FetterCount is <1 or >2||e.FetterDeadlineMs!=e.ServerTimeMs+FetterDurationMs)))
            throw new InvalidDataException("active_cast_stage_order");
    }

    // No network opcode can create this ownership. A preparation/test executable
    // calls it under the production gate after ordinary authenticated creation.
    // This is explicitly a mature QA precondition, never teacher acquisition.
    internal void PrepareIsolatedQa(uint id,int initialGas=10,bool deferCommit=false)=>
        PrepareIsolatedQaCore(id,initialGas,deferCommit,prepareLegacySource:true);
    // Mode is explicit, not inferred from deferCommit. Only the private whole
    // preparation caller bypasses this legacy-primary source dependency.
    private void PrepareIsolatedQaCore(uint id,int initialGas,bool deferCommit,bool prepareLegacySource)
    {
        RejectLegacyWholeLifecycle(id);
        if(id>uint.MaxValue-3_500_000_000U||initialGas is <0 or >10||!IsSaved||state.ActiveSkills.ContainsKey(id)||state.CombatSkills.ContainsKey(id)||
            !state.Characters.TryGetValue(id,out var c)||!c.Account.StartsWith("qa35_",StringComparison.Ordinal)||
            !state.AdventurePlayers.TryGetValue(id,out var p)||p.Sect!=0||p.Route!=0||p.Experience!=0||p.CombatResources is not null||
            p.Inventory.Items.Count!=0||state.Gameplay.Actors[id].Level!=1)
            throw new InvalidDataException("active_qa_requires_fresh_isolated_character");
        if(state.ActiveSkills.Values.Count(s=>s.OrdinaryTraining is null)>=MaximumQaOwners)throw new InvalidDataException("active_qa_owner_capacity");
        if(!OnlineSnapshotCapacity.CanAdmit(state,2*SnapshotReserveBytes)||!OnlineSnapshotCapacity.CanAdmitActiveSkill(state,2*SnapshotReserveBytes))throw new InvalidDataException("active_snapshot_capacity");
        // Preserve all old admission errors before first-use source validation.
        // Load fully before the first player/owner/world write; failure is atomic.
        if(prepareLegacySource)legacySource=LegacyGs35OriginalParameters.Current;
        var a=state.Gameplay.Actors[id];p.Sect=1;p.Route=4;a.Level=12;
        p.CombatResources=new(){Gas=initialGas,MaxGas=10,GasReductionSlot10e=0};p.Revision++;a.Revision++;
        state.ActiveSkills.Add(id,new(){CharacterId=id,Generation=a.Generation,InitialGas=initialGas,Learned=new(){[34]=new(34,1,1),[35]=new(35,1,1)},
            Target=new(){Id=3_500_000_000L+id,Position=p.Position with{XQ16=p.Position.XQ16+3*AdventurePosition.Scale}}});
        state.ActiveSkillWorld!.Revision++;if(!deferCommit)Commit();
    }
}
