using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.NoviceHunting;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed partial class ActiveSkillService
{
    internal static void ValidateCapturedWholeOwner(OnlineState historical,uint id)
    {
        if(historical.AdventurePlayers[id].NoviceHunting?.Combat is not null||historical.ActiveSkills[id].OrdinaryTraining is null)
            throw new InvalidDataException("rabbit_captured_practice_owner_required");
        ValidateWholeOwner(historical,id,historical.ActiveSkills[id]);
    }
    private static void RequireWhole([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool condition,string code){if(!condition)throw new InvalidDataException("luohan_"+code);}
    private static void ValidateWholeProfile(LuohanQaProfile p)
    {
        RequireWhole(p is not null&&(p.Policy==LuohanWholePolicy.Id||OrdinaryCombat.OrdinaryCombatTrainingPolicy.IsProfileValid(p))&&p.ProbabilityRngContract=="source-u32-lcg-3877-29573-v1"&&p.SubRngContract=="retained-three-byte-sub-rng-v1"&&p.LevelPolicy=="new-root-frozen-child-current-level-v1","profile");
        RequireWhole(p!.Attack is >=1 and <=1000&&p.Hit is >=0 and <=10000&&p.Dodge is >=0 and <=10000&&
            p.FixedDefense is >=0 and <=10000&&p.PercentDefense is >=0 and <=100&&p.Penetration is >=0 and <=100&&
            p.EffectiveLevelDifference is >=-10 and <=10&&p.GasPercent is >=0 and <=100&&p.GasReduction is >=0 and <=100&&
            p.SubAttribute9f is >=-1000 and <=1000&&p.SubAdd105 is >=-1000 and <=1000&&p.SubAddE3 is >=-1000 and <=1000&&
            p.SubRecordSigned16 is >=short.MinValue and <=short.MaxValue&&p.SubByteBonus is >=0 and <=255&&
            p.FetterImmunity is 0 or 1&&p.TargetMaxHp is >=1 and <=10000,"profile_domain");
        var c=p.Clock;
        RequireWhole(c is not null&&c.Version=="new-luohan-clock-cleanup-v1"&&c.FirstImpactMs is >=1 and <=10000&&c.MainSpacingMs is >=1 and <=10000&&
            c.ChildOneMainMs>c.FirstImpactMs&&c.ChildTwoMainMs>c.FirstImpactMs+c.MainSpacingMs&&c.ChildTwoMainMs<=30000&&
            c.ChildOneMainMs<=c.ChildTwoMainMs&&c.CooldownMs>=c.ChildTwoMainMs&&c.CooldownMs<=60000&&c.FetterMs is >=1 and <=60000,"new_clock_domain");
        for(int l=1;l<=7;l++)foreach(int skill in new[]{35,177,178})_ = LuohanSource.Resolve(LuohanSource.Row(skill,l),p,p.TargetMaxHp,1);
    }
    private static void ValidateWholeOwner(OnlineState state,uint id,StoredActiveSkillOwner s)
    {
        var w=s.Whole!;ValidateWholeProfile(w.Profile);var q=w.Profile;bool ordinary=s.OrdinaryTraining is not null;
        if(ordinary)ValidateOrdinaryOwnerHeader(state,id,s);
        OrdinaryDummyRenewalPolicy.ValidateShape(state,id,s);int renewals=OrdinaryDummyRenewalPolicy.Count(s);
        OrdinaryEarlyGasRecoveryPolicy.ValidateShape(state,id,s.EarlyGasRecovery);
        OrdinaryGasRecoveryPolicy.ValidateShape(state,id,s.GasRecoveries);int recoveries=OrdinaryGasRecoveryPolicy.Receipts(s.GasRecoveries).Count;
        RequireWhole(w.InitialByteSeed<=0xffffff&&w.ByteSeed<=0xffffff,"byte_seed_domain");
        RequireWhole(s.CharacterId==id&&(ordinary||s.Policy==LuohanWholePolicy.Id&&s.Provenance==LuohanWholePolicy.Provenance)&&
            state.Characters.TryGetValue(id,out var c)&&(ordinary||c.Account.StartsWith("qa35_",StringComparison.Ordinal))&&
            state.AdventurePlayers.ContainsKey(id)&&state.Gameplay.Actors.ContainsKey(id)&&!state.CombatSkills.ContainsKey(id),"owner");
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var t=s.Target;bool mixed=p.NoviceHunting?.Combat is not null;
        if(mixed)LiveRabbitPolicy.ValidateOwner(state,id);
        RequireWhole(s.Generation==p.CharacterGeneration&&s.Generation==a.Generation&&s.Revision is >=1 and <=1000000&&
            s.Revision<=(s.SecondLesson is null?3:4)+(s.Ordinary35Upgrade is null?0:1)+(s.Ordinary36Upgrade is null?0:1)+16*s.LastCastSequence+renewals+recoveries+(s.EarlyGasRecovery is null?0:1)&&s.InitialGas is >=0 and <=10&&s.LastCastSequence is >=0 and <=32&&
            (ordinary?OrdinaryCombat.SecondCombatLessonPolicy.OwnershipValid(s):s.SecondLesson is null&&s.Learned is{Count:2}&&s.Learned.GetValueOrDefault(34) is{Id:34,BaseLevel:1,EffectiveLevel:1})&&
            s.Learned.GetValueOrDefault(35) is{Id:35,BaseLevel:>=1 and <=7,EffectiveLevel:>=1 and <=7}&&
            p.CombatResources is{MaxGas:10}&&p.CombatResources.Policy==s.Policy&&p.CombatResources.GasReductionSlot10e==q.GasReduction&&
            s.Casts is{Count:0}&&w.Casts is not null&&w.Casts.Count==s.LastCastSequence&&s.Events is not null&&s.Events.Count<=128,"owner_schema");
        RequireWhole(t is not null&&t.Id==3_500_000_000L+id&&t.Generation==1+renewals&&t.Revision>=1&&t.Revision<=3+16*s.LastCastSequence+renewals&&
            t.ModelResource==10001&&t.MaxHp==q.TargetMaxHp&&t.Hp>=0&&t.Hp<=t.MaxHp&&AdventureInitialPolicy.PositionDomain(t.Position)&&
            t.Lifecycle==(!w.TargetPresent?"despawned":t.Hp==0?"dead":"alive")&&t.Fetters is not null&&t.Fetters.Count<=96&&
            t.FetterCount==t.Fetters.Count&&t.StateFlags==(t.FetterCount==0?0:2)&&t.FetterDeadlineMs==(t.Fetters.Count==0?0:t.Fetters.Max(f=>f.DeadlineMs))&&
            (t.Hp>0&&w.TargetPresent||t.Fetters.Count==0),"target");
        RequireWhole(w.TargetLifecycle is not null&&w.TargetLifecycle.Count<=2&&w.TargetLifecycle.Select(x=>x.Reason).Distinct().Count()==w.TargetLifecycle.Count&&
            w.ExternalTargetDeath==w.TargetLifecycle.Any(x=>x.Reason=="external_target_death")&&w.TargetPresent==!w.TargetLifecycle.Any(x=>x.Reason=="target_despawned")&&
            w.TargetLifecycle.All(x=>x.ServerTimeMs>=0&&x.HpBefore>=0&&x.HpBefore<=q.TargetMaxHp&&x.HpAfter==(x.Reason=="external_target_death"?0:x.HpBefore)&&
                x.Reason is "external_target_death" or "target_despawned"&&(x.PendingCastId==""||w.Casts!.Any(c=>c.CastId==x.PendingCastId&&c.TerminalReason==x.Reason))),"target_lifecycle_receipts");
        int hp=q.TargetMaxHp,practiceHp=q.TargetMaxHp,gas=s.InitialGas;long sequence=0,lastAccepted=-q.Clock.CooldownMs;
        int practiceGeneration=1;long practiceDeathTime=-1;
        uint probability=w.InitialProbabilitySeed,bytes=w.InitialByteSeed;List<ActiveSkillEvent> all=[];
        foreach(var cast in w.Casts!)
        {
            var i=cast.Intent;bool rabbit=i?.RabbitTarget is not null;bool skillPractice=i?.PracticeTarget is not null;
            RequireWhole(!(rabbit&&skillPractice),"exclusive_target_domain");
            if(skillPractice)ValidatePracticeCastIdentity(state,id,s,cast);
            RequireWhole(!rabbit||mixed,"rabbit_scope_promotion_required");
            if(rabbit)RequireWhole(i!.RabbitTarget!.LocalId is >=1 and <=10&&i.RabbitTarget==LiveRabbitPolicy.Reference(p,i.RabbitTarget.LocalId),"rabbit_typed_reference");
            long targetId=skillPractice?i!.PracticeTarget!.LocalId:rabbit?i!.RabbitTarget!.LocalId:t!.Id;
            int targetGeneration=skillPractice?i!.PracticeTarget!.RoundGeneration:rabbit?1:practiceGeneration,targetMax=rabbit||skillPractice?50:q.TargetMaxHp;
            hp=skillPractice?OrdinaryPractice.OrdinaryPracticeSkillPolicy.HpBefore(p,i!.PracticeTarget!,i.PositionRevision):rabbit?LiveRabbitPolicy.HpAtRevision(p,(int)targetId,i!.PositionRevision):practiceHp;
            RequireWhole(i is not null&&i.CastSequence==++sequence&&(i.SkillId==35||i.SkillId==36&&PlayableSkillRegistry.Owned(s,36,i.SkillLevel))&&i.SkillLevel is >=1 and <=7&&(!ordinary||i.SkillLevel==OrdinaryCombat.Ordinary35UpgradePolicy.LevelAt(s,i.SkillId,i.CastSequence))&&
                i.CasterGeneration==s.Generation&&i.TargetId==targetId&&i.TargetGeneration==targetGeneration&&i.Version==1&&i.RequestId==""&&
                i.ExpectedRevision>0&&i.TargetRevision>0&&(!ordinary||i.MovementSession is{Length:OrdinaryCombatContract.MovementSessionHexLength}&&i.MovementSession.All(char.IsAsciiHexDigit)&&
                i.PositionRevision>s.OrdinaryTraining!.ExpectedPlayerRevision&&i.PositionRevision<p.Revision)&&cast.CastId==$"{i.SkillId}-{id}-{s.Generation}-{sequence}"&&cast.IntentSha256==Fingerprint(i)&&
                cast.AcceptedMs>=0&&cast.AcceptedMs>=lastAccepted+q.Clock.CooldownMs&&AdventureInitialPolicy.PositionDomain(cast.CasterPosition)&&
                cast.GasBefore==gas&&cast.GasCost==ActiveSkillArithmetic.GasCost(1,q.GasReduction,q.GasPercent,gas)&&cast.GasAfter==gas-cast.GasCost&&cast.GasAfter>=0&&
                cast.Status is "pending" or "completed"&&cast.Slots is not null&&cast.Events is{Count:>=1 and <=32},"cast");
            OrdinaryHeadgearDamage.ValidateCast(state,id,s,cast);
            lastAccepted=cast.AcceptedMs;gas=cast.GasAfter;var root=PlayableSkillRegistry.Row(i!.SkillId,i.SkillLevel);var clock=PlayableSkillRegistry.Clock(i.SkillId,q);
            RequireWhole(i.SkillId==35||s.SecondLesson is{} lesson&&i.CastSequence>lesson.PrefixOwner.LastCastSequence&&i.PositionRevision>lesson.Receipt.ExpectedPlayerRevision,"lesson_skill_fence");
            RequireWhole(cast.Slots!.Count==root.MissileCount+1&&cast.Events[0].Kind=="Cast"&&cast.Events[0].StageSlot==0&&
                cast.Events[0].ServerTimeMs==cast.AcceptedMs&&cast.Events[0].HpBefore==hp&&cast.Events[0].HpAfter==hp,"root_admission");
            int n=0;bool foundPending=false;
            foreach(var slot in cast.Slots)
            {
                n++;bool child=n==cast.Slots.Count;int number=child?3:n;
                RequireWhole(slot.Slot==number&&slot.RequestedSkill==(child?PlayableSkillRegistry.Child(i.SkillId):i.SkillId)&&slot.DueMs==cast.AcceptedMs+(child?(root.MissileCount==1?clock.ChildOneMainMs:clock.ChildTwoMainMs):clock.FirstImpactMs+(n-1)*clock.MainSpacingMs)&&
                    slot.Status is "pending" or "cancelled" or "resolved" or "rejected","slot");
                var events=cast.Events.Where(e=>e.StageSlot==slot.Slot&&e.Kind!="FetterExpired").ToArray();List<string> kinds=[];
                if(slot.Status is "pending" or "cancelled")
                {
                    if(slot.Status=="pending")foundPending=true;
                    RequireWhole(slot.ResolvedMs==0&&slot.Sub is null&&slot.Impact is null&&events.Length==0&&
                        (child?slot.StageSkill==0&&slot.DispatchLevel==0&&slot.Source is null:slot.StageSkill==i.SkillId&&slot.DispatchLevel==i.SkillLevel&&slot.Source==root),"unresolved_slot");
                    continue;
                }
                RequireWhole(!foundPending&&slot.ResolvedMs>=slot.DueMs&&slot.DispatchLevel is >=1 and <=7&&(!ordinary||slot.DispatchLevel==i.SkillLevel)&&PlayableSkillRegistry.StageValid(i.SkillId,slot.StageSkill)&&slot.Source==PlayableSkillRegistry.Row(slot.StageSkill,slot.DispatchLevel),"slot_dispatch");
                if(child)
                {
                    var sub=LuohanSubSelection.Resolve(PlayableSkillRegistry.Row(PlayableSkillRegistry.Child(i.SkillId),slot.DispatchLevel),q,bytes);
                    RequireWhole(slot.Sub==sub&&slot.StageSkill==sub.SelectedSkill,"sub_draw");bytes=sub.SeedAfter;kinds.Add("StageDispatched");
                }
                else RequireWhole(slot.StageSkill==i.SkillId&&slot.DispatchLevel==i.SkillLevel&&slot.Source==root&&slot.Sub is null,"main_source");
                if(slot.Status=="rejected")
                {RequireWhole(slot.Impact is null&&cast.TerminalReason=="child_target_rejected","rejected_slot");kinds.Add("StageRejected");}
                else
                {
                    var expected=LuohanSource.Resolve(slot.Source!,OrdinaryHeadgearDamage.Profile(rabbit||skillPractice?RabbitCombatPolicy.Profile:q,cast.HeadgearFocus),hp,probability);RequireWhole(slot.Impact==expected,"impact_arithmetic");probability=expected.SeedAfter;
                    if(expected.Damage is{} d)
                    {
                        kinds.Add("Damage");kinds.Add("Hurt");
                        RequireWhole(events.Where(e=>e.Kind is "Damage" or "Hurt").All(e=>e.HpBefore==hp&&e.HpAfter==d.HpAfter&&e.Damage==d.Damage),"hp_receipt");hp=d.HpAfter;
                        if(expected.FetterDraw<slot.Source!.StateProbabilityX&&q.FetterImmunity==0&&hp>0)kinds.Add("FetterApplied");
                        if(hp==0)kinds.Add("Death");
                    }
                    else kinds.Add("Miss");
                }
                RequireWhole(events.Select(e=>e.Kind).SequenceEqual(kinds)&&events.All(e=>e.ServerTimeMs==slot.ResolvedMs&&e.SkillLevel==slot.DispatchLevel&&e.StageSkillId==slot.StageSkill),"impact_event_order");
            }
            var terminal=cast.Events.Where(e=>e.Kind is "Interrupted" or "Completed").ToArray();
            if(cast.Status=="pending")RequireWhole(foundPending&&cast.TerminalReason==""&&cast.CompletedMs==0&&terminal.Length==0,"pending_cast");
            else
            {
                bool interrupt=cast.TerminalReason is "movement" or "logout" or "owner_dead" or "owner_changed" or "map_changed" or "target_despawned" or "target_changed" or "target_out_of_range" or "external_target_death" or "explicit_interrupt";
                RequireWhole(cast.TerminalReason is "resolved" or "target_dead" or "child_target_rejected"||interrupt,"terminal_reason");
                RequireWhole(!foundPending&&cast.CompletedMs>=cast.AcceptedMs&&terminal.Select(e=>e.Kind).SequenceEqual(interrupt?new[]{"Interrupted","Completed"}:new[]{"Completed"})&&
                    terminal.All(e=>e.StageSlot==0&&e.StageSkillId==i.SkillId&&e.SkillLevel==i.SkillLevel&&e.HpBefore==(cast.TerminalReason=="external_target_death"?0:hp)&&e.HpAfter==e.HpBefore&&e.TerminalReason==cast.TerminalReason&&e.ServerTimeMs==cast.CompletedMs),"exactly_once_completion");
            }
            long prev=0,time=cast.AcceptedMs;
            foreach(var e in cast.Events)
            {
                RequireWhole(e.EventId>prev&&e.ServerTimeMs>=time&&e.EventId<=s.LastEventId&&e.CastId==cast.CastId&&e.CasterId==id&&e.CasterGeneration==s.Generation&&
                    e.TargetId==targetId&&e.TargetGeneration==targetGeneration&&e.RabbitTarget==i.RabbitTarget&&e.PracticeTarget==i.PracticeTarget&&
                    (rabbit||skillPractice?e.PlayerRevision>0&&e.PlayerRevision<=p.Revision:e.PlayerRevision==0)&&e.RootSkillId==i.SkillId&&e.SkillLevel is >=1 and <=7&&PlayableSkillRegistry.StageValid(i.SkillId,e.StageSkillId)&&
                    e.SourcePresentationId==PlayableSkillRegistry.Presentation(i.SkillId,e.StageSkillId)&&e.CompatibilityPolicy==s.Policy&&e.Revision>=1&&e.Revision<=s.Revision&&
                    e.GasBefore==cast.GasBefore&&e.GasAfter==cast.GasAfter&&e.HpBefore>=0&&e.HpBefore<=targetMax&&e.HpAfter>=0&&e.HpAfter<=e.HpBefore&&
                    e.ImpactId==(e.StageSlot==0?"":$"{cast.CastId}:{e.StageSlot}")&&e.StateFlags is 0 or 2&&e.FetterCount is >=0 and <=96,"event");
                RequireWhole(e.Kind switch{
                    "Cast"=>e.StageSlot==0&&e.StageSkillId==i.SkillId&&e.SkillLevel==i.SkillLevel&&e.Lifecycle=="casting"&&e.Damage==0&&e.HpBefore==e.HpAfter,
                    "Damage" or "Hurt"=>e.StageSlot>0&&e.Damage>0&&e.HpAfter==e.HpBefore-e.Damage&&e.Lifecycle==(e.HpAfter==0?"hp-zero":"alive"),
                    "Death"=>e.StageSlot>0&&e.Damage==0&&e.HpBefore==0&&e.HpAfter==0&&e.Lifecycle=="dead",
                    "Completed"=>e.Lifecycle=="completed"&&e.Damage==0&&e.HpBefore==e.HpAfter,
                    "Interrupted"=>e.Lifecycle=="interrupted"&&e.Damage==0&&e.HpBefore==e.HpAfter,
                    "StageDispatched" or "StageRejected"=>e.StageSlot==3&&e.Lifecycle=="alive"&&e.Damage==0&&e.HpBefore==e.HpAfter,
                    "Miss"=>e.StageSlot>0&&e.Lifecycle=="alive"&&e.Damage==0&&e.HpBefore==e.HpAfter,
                    "FetterApplied" or "FetterExpired"=>e.StageSlot>0&&e.Lifecycle is "alive" or "dead" or "despawned"&&e.Damage==0&&e.HpBefore==e.HpAfter,
                    _=>false},"event_shape");
                if(e.Kind=="FetterApplied")RequireWhole(e.FetterDeadlineMs==e.ServerTimeMs+q.Clock.FetterMs&&e.FetterCount>0&&e.StateFlags==2,"fetter_application");
                if(e.Kind=="FetterExpired")RequireWhole(cast.Events.Any(x=>x.Kind=="FetterApplied"&&x.ImpactId==e.ImpactId&&e.ServerTimeMs>=x.FetterDeadlineMs)&&
                    cast.Events.Count(x=>x.Kind=="FetterExpired"&&x.ImpactId==e.ImpactId)==1,"fetter_expiry");
                if(rabbit)
                {
                    if(e.Kind=="Cast")RequireWhole(e.PlayerRevision==i.PositionRevision+1&&e.Revision==i.ExpectedRevision+1,"rabbit_admission_event_revision");
                    else if(e.StageSlot>0&&e.Kind!="FetterExpired")
                    {
                        var receipt=p.NoviceHunting!.Combat!.Receipts.Single(r=>r.Source?.Cast.CastId==cast.CastId&&r.Source.Slot==e.StageSlot);
                        RequireWhole(e.PlayerRevision==receipt.Revisions.PlayerAfter&&e.Revision==receipt.Revisions.ActiveAfter,"rabbit_stage_event_revision");
                    }
                    else if(e.Kind=="Completed"&&cast.TerminalReason is "target_dead" or "resolved")
                    {
                        var receipt=p.NoviceHunting!.Combat!.Receipts.Last(r=>r.Source?.Cast.CastId==cast.CastId);
                        RequireWhole(e.PlayerRevision==receipt.Revisions.PlayerAfter&&e.Revision==receipt.Revisions.ActiveAfter,"rabbit_completion_revision");
                    }
                    else RequireWhole(e.Revision>i.ExpectedRevision+1&&e.PlayerRevision>=i.PositionRevision+1,"rabbit_lifecycle_event_revision");
                }
                prev=e.EventId;time=e.ServerTimeMs;all.Add(e);
            }
            if(!rabbit&&!skillPractice)
            {
                practiceHp=hp;
                if(hp==0&&cast.Events.LastOrDefault(e=>e.Kind=="Death") is{} death)practiceDeathTime=death.ServerTimeMs;
            }
            OrdinaryDummyRenewalPolicy.Advance(s,sequence,ref practiceGeneration,ref practiceHp,practiceDeathTime);
            OrdinaryEarlyGasRecoveryPolicy.Advance(s.EarlyGasRecovery,s.GasRecoveries,sequence,w.Casts.Take(checked((int)sequence)).Max(c=>c.CompletedMs),ref gas);
            OrdinaryGasRecoveryPolicy.Advance(s.GasRecoveries,sequence,w.Casts.Take(checked((int)sequence)).Max(c=>c.CompletedMs),ref gas);
        }
        RequireWhole(t!.Generation==practiceGeneration&&t.Hp==(w.ExternalTargetDeath?0:practiceHp)&&p.CombatResources!.Gas==gas&&w.ProbabilitySeed==probability&&w.ByteSeed==bytes&&
            s.LastEventId==all.Count&&all.Select(e=>e.EventId).Order().SequenceEqual(Enumerable.Range(1,all.Count).Select(x=>(long)x))&&
            s.Events!.SequenceEqual(all.OrderBy(e=>e.EventId).TakeLast(128))&&s.CooldownUntilMs==(w.Casts!.Count==0?0:lastAccepted+q.Clock.CooldownMs)&&
            w.Casts.Count(c=>c.Status=="pending")== (s.PendingCastId.Length==0?0:1)&&
            (s.PendingCastId.Length==0||w.Casts.Any(c=>c.CastId==s.PendingCastId&&c.Status=="pending")),"authority_replay");
        if(mixed||p.OrdinaryPractice?.Rounds.Any(r=>r.SkillTimeline is not null)==true)
        {
            long playerFloor=0,activeFloor=0;
            foreach(var e in all.OrderBy(e=>e.EventId))
            {
                RequireWhole(e.Revision>=activeFloor,"mixed_event_active_revision_order");activeFloor=e.Revision;
                long? observed=e.RabbitTarget is not null||e.PracticeTarget is not null?e.PlayerRevision:
                    e.Kind=="Cast"?w.Casts.Single(c=>c.CastId==e.CastId).Intent.PositionRevision+1:null;
                if(observed is long revision)
                {RequireWhole(revision>=playerFloor&&revision<=p.Revision,"mixed_event_player_revision_order");playerFloor=revision;}
            }
        }
        var byTarget=new Dictionary<(int,int),Dictionary<string,long>>();
        foreach(var e in all.OrderBy(e=>e.EventId))
        {
            var key=e.PracticeTarget is{} pr?(pr.LocalId,pr.RoundGeneration):(e.RabbitTarget?.LocalId??0,1);
            if(!byTarget.TryGetValue(key,out var liveFetters)){liveFetters=[];byTarget.Add(key,liveFetters);}
            if(e.Kind=="FetterApplied")RequireWhole(liveFetters.TryAdd(e.ImpactId,e.ServerTimeMs+q.Clock.FetterMs),"status_duplicate_application");
            if(e.Kind=="FetterExpired")RequireWhole(liveFetters.Remove(e.ImpactId,out long deadline)&&e.ServerTimeMs>=deadline,"status_expiry_order");
            if(e.Kind=="Death"||e.Kind=="Interrupted"&&e.TerminalReason is "external_target_death" or "target_despawned")liveFetters.Clear();
            RequireWhole(e.FetterCount==liveFetters.Count&&e.StateFlags==(liveFetters.Count==0?0:2)&&e.FetterDeadlineMs==(liveFetters.Count==0?0:liveFetters.Values.Max()),"event_status_projection");
        }
        foreach(var round in p.OrdinaryPractice?.Rounds??[])
        {
            if(round.SkillTimeline is null)continue;
            foreach(var pair in round.SkillTimeline.Facets)
            {
                var facet=pair.Value;var expected=byTarget.GetValueOrDefault((pair.Key,round.Generation))??[];
                if(OrdinaryPractice.OrdinaryPracticeSkillPolicy.CurrentHealth(round)[pair.Key-1]==0)expected.Clear();
                RequireWhole(facet.Fetters.OrderBy(f=>f.CastId).SequenceEqual(expected.Select(f=>new StoredFetterApplication(f.Key,f.Value)).OrderBy(f=>f.CastId))&&
                    facet.FetterCount==expected.Count&&facet.StateFlags==(expected.Count==0?0:2)&&facet.FetterDeadlineMs==(expected.Count==0?0:expected.Values.Max()),"practice_fetter_authority");
                long count=round.SkillTimeline.Impacts.Count(x=>x.Target.LocalId==pair.Key);
                count+=all.Where(e=>e.PracticeTarget is{} target&&target.RoundGeneration==round.Generation&&target.LocalId==pair.Key&&e.Kind is "FetterExpired" or "StageRejected").Select(e=>e.Revision).Distinct().Count();
                RequireWhole(facet.Revision==1+count,"practice_target_revision");
            }
        }
        var practiceFetters=byTarget.GetValueOrDefault((0,1))??[];
        if(t.Hp==0||!w.TargetPresent)practiceFetters.Clear();
        RequireWhole(t.Fetters.OrderBy(f=>f.CastId).SequenceEqual(practiceFetters.Select(f=>new StoredFetterApplication(f.Key,f.Value)).OrderBy(f=>f.CastId)),"fetter_authority");
        if(mixed)
        {
            foreach(var rabbit in p.NoviceHunting!.Rabbits)
            {
                var facet=p.NoviceHunting.Combat!.Targets[rabbit.Id];
                var expected=byTarget.GetValueOrDefault((rabbit.Id,1))??[];
                if(rabbit.Hp==0)expected.Clear();
                RequireWhole(facet.Fetters.OrderBy(f=>f.CastId).SequenceEqual(expected.Select(f=>new StoredFetterApplication(f.Key,f.Value)).OrderBy(f=>f.CastId))&&
                    facet.FetterCount==expected.Count&&facet.StateFlags==(expected.Count==0?0:2)&&facet.FetterDeadlineMs==(expected.Count==0?0:expected.Values.Max()),"rabbit_fetter_authority");
                RequireWhole(facet.Revision==1+p.NoviceHunting.Combat.Receipts.Count(r=>r.Target.LocalId==rabbit.Id)+all.Count(e=>e.RabbitTarget?.LocalId==rabbit.Id&&e.Kind=="FetterExpired"),"rabbit_target_revision");
            }
        }
    }
}
