using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.NoviceHunting;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed partial class ActiveSkillService
{
    internal const int WholeEventReserveBytes=2*1536,WholeSlotReserveBytes=6*WholeEventReserveBytes+4096,WholeTerminalReserveBytes=2*WholeEventReserveBytes+4096;
    internal static long RemainingWholeReserve(StoredActiveSkillOwner s)
    {
        var pending=s.Whole!.Casts.SingleOrDefault(c=>c.CastId==s.PendingCastId);
        return (long)s.Target.FetterCount*WholeEventReserveBytes+(pending is null?0:pending.Slots.Count(x=>x.Status=="pending")*WholeSlotReserveBytes+WholeTerminalReserveBytes)+
            (s.Whole.ExternalTargetDeath?0:1024)+(s.Whole.TargetPresent?1024:0);
    }
    internal static int PendingWholeReserve(int slots)=>slots*WholeSlotReserveBytes+WholeTerminalReserveBytes;
    internal bool WholeMode(uint id)=>state.ActiveSkills.TryGetValue(id,out var s)&&s.Whole is not null;
    private string WholeProfileCode(uint id,StoredActiveSkillOwner s)=>WholeProfileCode(state,id,s);
    private static string WholeProfileCode(OnlineState state,uint id,StoredActiveSkillOwner s)
    {
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];
        if(p.Hp<=0)return "active_caster_not_alive";
        if(p.CombatResources is null)return "active_resources_unknown";
        if(s.OrdinaryTraining is not null)return OrdinaryProfileCode(state,id,s);
        if(p.Sect!=1||p.Route!=4||a.Level<12)return "active_school_profile_changed";
        if(s.Learned.GetValueOrDefault(35) is not{EffectiveLevel:>=1 and <=7}||s.Learned.GetValueOrDefault(34) is not{BaseLevel:1,EffectiveLevel:1})return "active_skill_profile_changed";
        if(a.Level<LuohanSource.LearningLevels[s.Learned[35].EffectiveLevel-1])return "active_learning_level_profile_changed";
        if(p.Inventory.Equipment.Count!=0)return "active_equipment_profile_unsupported";
        return "";
    }
    // Keep a bounded wire history below the existing65531-byte frame cap,
    // including enough room for a full receipt in an idempotent Reply. A pending
    // cast's complete prefix always survives history trimming; gaps reconcile.
    private static ActiveSkillEvent[] WholeSnapshotEvents(StoredActiveSkillOwner s)
    {
        var required=s.PendingCastId.Length==0?Array.Empty<ActiveSkillEvent>():s.Whole!.Casts.Single(c=>c.CastId==s.PendingCastId).Events.ToArray();
        // V2 carries a full life reference and a matching target directory.
        // Bound optional history to16 (pending prefixes have <=16 events);
        // persistent cast history and the 32-cast admission cap are unchanged.
        int historyLimit=s.Whole!.Casts.Any(c=>c.Intent.PracticeTarget is not null)?16:32;
        var keep=required.ToDictionary(e=>e.EventId);
        foreach(var e in s.Events.AsEnumerable().Reverse())
        {
            if(keep.ContainsKey(e.EventId))continue;
            if(keep.Count>=historyLimit)break;
            keep[e.EventId]=e;
            if(WireJson.Encode(keep.Values.ToArray()).Length>24*1024){keep.Remove(e.EventId);break;}
        }
        return keep.Values.OrderBy(e=>e.EventId).ToArray();
    }
    private static long WholeNextDue(StoredActiveSkillOwner s)=>s.Whole?.Casts.SingleOrDefault(c=>c.CastId==s.PendingCastId)?.Slots.FirstOrDefault(x=>x.Status=="pending")?.DueMs??0;
    private ActiveSkillReply CastWhole(uint id,StoredActiveSkillOwner s,ActiveSkillCastRequest request,bool checkpoint)
    {
        var w=s.Whole!;string fingerprint=Fingerprint(request);
        if(request.CastSequence<=s.LastCastSequence)
        {
            var old=w.Casts.SingleOrDefault(c=>c.Intent.CastSequence==request.CastSequence);
            if(old is null)return Reply(id,false,"active_cast_sequence_retired");
            if(old.IntentSha256!=fingerprint)return Reply(id,false,"active_cast_sequence_conflict");
            return Reply(id,true,IsSaved?"active_replayed":"active_save_pending",old.Events.ToArray(),true);
        }
        if(!checkpoint)return Reply(id,false,"active_save_pending");
        string code=WholeProfileCode(id,s);if(code.Length>0)return Reply(id,false,code);
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var t=s.Target;var q=w.Profile;long now=Now;
        bool rabbit=request.RabbitTarget is not null;bool practiceSkill=request.PracticeTarget is not null;
        string practiceCode=PracticeCastCode(state,id,request);if(practiceCode.Length>0)return Reply(id,false,practiceCode);
        var selected=new WholeTarget(state,id,request.RabbitTarget,request.PracticeTarget);
        string rabbitCode=RabbitCastCode(state,id,request);if(rabbitCode.Length>0)return Reply(id,false,rabbitCode);
        int targetHp=selected.Hp;
        var targetPosition=selected.Position;
        if(!PlayableSkillRegistry.Owned(s,request.SkillId,request.SkillLevel)||request.SkillId==36&&request.SkillLevel!=OrdinaryCombat.Ordinary36UpgradePolicy.CurrentLevel(s))return Reply(id,false,"active_whole_skill_level_conflict");
        if(request.CastSequence!=s.LastCastSequence+1)return Reply(id,false,"active_cast_sequence_gap");
        if(s.LastCastSequence>=32)return Reply(id,false,"active_round_cast_capacity");
        if(request.ExpectedRevision!=s.Revision||request.CasterGeneration!=s.Generation)return Reply(id,false,"active_revision_conflict");
        if(!rabbit&&!practiceSkill&&(request.TargetId!=t.Id||request.TargetGeneration!=t.Generation||request.TargetRevision!=t.Revision))return Reply(id,false,"active_target_fence_conflict");
        if(!rabbit&&!practiceSkill&&(!w.TargetPresent||t.Lifecycle!="alive"||t.Hp<=0))return Reply(id,false,"active_target_dead");
        if(s.PendingCastId.Length>0)return Reply(id,false,"active_cast_pending");
        if(s.SecondLesson is{} second&&now<second.Receipt.LearnedUnixMs)return Reply(id,false,"active_clock_regressed");
        if(now<s.CooldownUntilMs)return Reply(id,false,"active_cooldown");
        if((rabbit||practiceSkill||p.NoviceHunting?.Combat is not null)&&w.Casts.SelectMany(c=>c.Events).Any(e=>e.ServerTimeMs>now))return Reply(id,false,"active_clock_regressed");
        if(!WholeInRange(p.Position,targetPosition,PlayableSkillRegistry.Row(request.SkillId,request.SkillLevel).UseRange))return Reply(id,false,"active_new_target_range_policy");
        if(s.Revision>AdventureInitialPolicy.MaximumRevision-96||t.Revision>AdventureInitialPolicy.MaximumRevision-96||
            p.Revision>AdventureInitialPolicy.MaximumRevision-8||a.Revision>AdventureInitialPolicy.MaximumRevision-8||state.ActiveSkillWorld!.Revision>1_000_000_000-96)
            return Reply(id,false,"active_revision_capacity");
        if(now<0||now>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-120000)return Reply(id,false,"active_time_capacity");
        var clock=PlayableSkillRegistry.Clock(request.SkillId,q);
        _ = checked(now+clock.CooldownMs);_ = checked(now+clock.ChildTwoMainMs+clock.FetterMs);
        int gas=p.CombatResources!.Gas,cost=ActiveSkillArithmetic.GasCost(1,q.GasReduction,q.GasPercent,gas);
        if(cost>gas)return Reply(id,false,"active_gas_insufficient");
        int slotsNeeded=request.SkillLevel<5?2:3;
        if(practiceSkill)
        {
            int existing=OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(p)+FactionTravel.FactionTravelPolicy.ReservedRevisions(p);
            if(p.Revision>AdventureInitialPolicy.MaximumRevision-existing-slotsNeeded-1||a.Revision>long.MaxValue-existing-slotsNeeded-1)
                return Reply(id,false,"practice_skill_revision_reserved");
        }
        int newReserve=PendingWholeReserve(slotsNeeded);
        if(practiceSkill)newReserve=checked(newReserve+(int)(slotsNeeded*OrdinaryPractice.OrdinaryPracticePolicy.HitReserveBytes));
        if(!OnlineSnapshotCapacity.CanAdmit(state,2*SnapshotReserveBytes+newReserve)||
            !OnlineSnapshotCapacity.CanAdmitActiveSkill(state,2*SnapshotReserveBytes,newReserve))
            return Reply(id,false,"active_snapshot_capacity");
        // All arithmetic/time admission checks precede mutation. Neither RNG draws
        // nor a source child call repeats the root-only resource debit.
        var headgear=OrdinaryHeadgearDamage.Capture(state,id,s,now);
        var source=PlayableSkillRegistry.Row(request.SkillId,request.SkillLevel);_ = LuohanSource.Resolve(source,OrdinaryHeadgearDamage.Profile(rabbit||practiceSkill?RabbitCombatPolicy.Profile:q,headgear),targetHp,w.ProbabilitySeed);
        long childDue=checked(now+(source.MissileCount==1?clock.ChildOneMainMs:clock.ChildTwoMainMs));
        var cast=new StoredLuohanCast{PracticeAdmissionActorRevision=practiceSkill?checked(a.Revision+1):0,CastId=$"{request.SkillId}-{id}-{s.Generation}-{request.CastSequence}",Intent=request with{RequestId=""},IntentSha256=fingerprint,
            HeadgearFocus=headgear,AcceptedMs=now,CasterPosition=p.Position,GasBefore=gas,GasAfter=gas-cost,GasCost=cost};
        for(int n=0;n<source.MissileCount;n++)cast.Slots.Add(new(){Slot=n+1,DueMs=checked(now+clock.FirstImpactMs+n*clock.MainSpacingMs),RequestedSkill=request.SkillId,StageSkill=request.SkillId,DispatchLevel=request.SkillLevel,Source=source});
        cast.Slots.Add(new(){Slot=3,DueMs=childDue,RequestedSkill=PlayableSkillRegistry.Child(request.SkillId)});
        StoredNoviceHunting? promoted=null;
        if(rabbit&&p.NoviceHunting!.Combat is null)
        {
            var capacityClone=System.Text.Json.JsonSerializer.Deserialize<OnlineState>(PreparedWholeTransition.Serialize(state),BusinessStore.Json)!;
            LiveRabbitPolicy.StagePromotion(capacityClone,id);
            if(!OnlineSnapshotCapacity.CanAdmit(capacityClone,2*SnapshotReserveBytes+newReserve))return Reply(id,false,"active_snapshot_capacity");
            promoted=capacityClone.AdventurePlayers[id].NoviceHunting;
        }
        if(rabbit){if(promoted is not null)p.NoviceHunting=promoted;cast.RabbitAdmissionActorRevision=checked(a.Revision+1);}
        if(practiceSkill){var timeline=OrdinaryPractice.OrdinaryPracticeSkillPolicy.Resolve(p,request.PracticeTarget!).SkillTimeline!;timeline.PendingCastId=cast.CastId;timeline.PendingImpactCommands=cast.Slots.Count;}
        p.CombatResources.Gas=cast.GasAfter;p.Revision++;a.Revision++;s.Revision++;
        s.LastCastSequence=request.CastSequence;s.PendingCastId=cast.CastId;s.CooldownUntilMs=checked(now+clock.CooldownMs);w.Casts.Add(cast);
        EmitWhole(state,s,cast,null,"Cast","casting",0,targetHp,targetHp,now);state.ActiveSkillWorld!.Revision++;
        if(wholeProposalContexts.ContainsKey(id))wholeUnsavedAdmission=(id,PreparedWholeTransition.Fingerprint(state));
        Commit();return Reply(id,true,IsSaved?"":"active_save_pending",cast.Events.ToArray());
    }
    private static bool WholeInRange(AdventurePosition a,AdventurePosition t,int range)
    {
        if(a.Map!=t.Map)return false;
        checked{long x=(a.XQ16-t.XQ16)*32/AdventurePosition.Scale,y=(a.YQ16-t.YQ16)*32/AdventurePosition.Scale;
            if(Math.Abs(x)>range+1||Math.Abs(y)>range+1)return false;
            return (int)Math.Sqrt((double)(float)(x*x+y*y))<=range;}
    }
    private static ActiveSkillEvent EmitWhole(OnlineState state,StoredActiveSkillOwner s,StoredLuohanCast c,StoredLuohanSlot? slot,string kind,string lifecycle,int damage,int before,int after,long now,string reason="")
    {
        var t=CastTarget(state,s,c);int root=c.Intent.SkillId,stage=slot?.StageSkill??root;
        var e=new ActiveSkillEvent(++s.LastEventId,c.CastId,kind,root,stage,slot?.DispatchLevel??c.Intent.SkillLevel,PlayableSkillRegistry.Presentation(root,stage),
            s.CharacterId,s.Generation,t.Id,t.Generation,s.Revision,lifecycle,now,damage,before,after,c.GasBefore,c.GasAfter,t.FetterCount,t.StateFlags,t.FetterDeadlineMs,s.Policy)
            {ImpactId=slot is null?"":$"{c.CastId}:{slot.Slot}",StageSlot=slot?.Slot??0,TerminalReason=reason,RabbitTarget=c.Intent.RabbitTarget,PracticeTarget=c.Intent.PracticeTarget,PlayerRevision=t.IsExternal?t.PlayerRevision:0};
        s.Events.Add(e);while(s.Events.Count>128)s.Events.RemoveAt(0);c.Events.Add(e);return e;
    }
    private static void CompleteWhole(OnlineState state,StoredActiveSkillOwner s,StoredLuohanCast cast,long now,string reason,bool interrupted)
    {
        if(cast.Status!="pending")return;
        if(cast.Intent.PracticeTarget is{} pr){var timeline=OrdinaryPractice.OrdinaryPracticeSkillPolicy.Resolve(state.AdventurePlayers[s.CharacterId],pr).SkillTimeline!;timeline.PendingCastId="";timeline.PendingImpactCommands=0;}
        var target=CastTarget(state,s,cast);
        // A backward wall-clock adjustment must not corrupt accepted history.
        now=Math.Max(now,cast.Events.Count==0?cast.AcceptedMs:cast.Events[^1].ServerTimeMs);
        foreach(var slot in cast.Slots.Where(x=>x.Status=="pending"))slot.Status="cancelled";
        if(interrupted)EmitWhole(state,s,cast,null,"Interrupted","interrupted",0,target.Hp,target.Hp,now,reason);
        cast.Status="completed";cast.TerminalReason=reason;cast.CompletedMs=now;s.PendingCastId="";
        EmitWhole(state,s,cast,null,"Completed","completed",0,target.Hp,target.Hp,now,reason);
    }
    internal void InterruptWhole(uint id,string reason)
    {
        RejectLegacyWholeLifecycle(id);
        if(reason is not("movement" or "logout" or "explicit_interrupt" or "map_changed"))throw new ArgumentOutOfRangeException(nameof(reason));
        if(!state.ActiveSkills.TryGetValue(id,out var s)||s.Whole is not{} w||s.PendingCastId.Length==0)return;
        if(reason=="logout"&&!w.Profile.Clock.CancelOnLogout||reason=="movement"&&!w.Profile.Clock.CancelOnMovement)return;
        // A failed prior checkpoint retains the exact cancellation in memory too;
        // no new intent can mutate while the combined checkpoint remains pending.
        s.Revision++;var c=w.Casts.Single(x=>x.CastId==s.PendingCastId);CompleteWhole(state,s,c,Now,reason,true);
        state.ActiveSkillWorld!.Revision++;Commit();wholeMutationNotices.Add(id);
    }
    private static bool StageWholeInterrupt(OnlineState state,uint id,string reason,long now,bool sessionReplacement=false)
    {
        if(reason is not("movement" or "logout" or "explicit_interrupt" or "map_changed"))throw new ArgumentOutOfRangeException(nameof(reason));
        if(!state.ActiveSkills.TryGetValue(id,out var s)||s.Whole is not{} w||s.PendingCastId.Length==0)return false;
        if(!sessionReplacement&&(reason=="logout"&&!w.Profile.Clock.CancelOnLogout||reason=="movement"&&!w.Profile.Clock.CancelOnMovement))return false;
        s.Revision++;var c=w.Casts.Single(x=>x.CastId==s.PendingCastId);CompleteWhole(state,s,c,now,reason,true);
        state.ActiveSkillWorld!.Revision++;return true;
    }
    internal void NotifyWholeTargetUnavailable(uint id,bool death)
    {
        RejectLegacyWholeLifecycle(id);
        if(!state.ActiveSkills.TryGetValue(id,out var s)||s.Whole is not{} w)return;
        if(death?w.ExternalTargetDeath:!w.TargetPresent)return;
        s.Revision++;s.Target.Revision++;
        w.TargetLifecycle.Add(new(death?"external_target_death":"target_despawned",Now,s.Target.Hp,death?0:s.Target.Hp,s.PendingCastId));
        if(death){w.ExternalTargetDeath=true;s.Target.Hp=0;s.Target.Lifecycle=w.TargetPresent?"dead":"despawned";}
        else{w.TargetPresent=false;s.Target.Lifecycle="despawned";}
        ClearWholeFetters(s.Target);
        if(s.PendingCastId.Length>0)CompleteWhole(state,s,w.Casts.Single(c=>c.CastId==s.PendingCastId),Now,death?"external_target_death":"target_despawned",true);
        state.ActiveSkillWorld!.Revision++;Commit();wholeMutationNotices.Add(id);
    }
    private static bool StageWholeTargetUnavailable(OnlineState state,uint id,bool death,long now)
    {
        if(!state.ActiveSkills.TryGetValue(id,out var s)||s.Whole is not{} w)return false;
        if(s.PendingCastId.Length>0&&w.Casts.Single(c=>c.CastId==s.PendingCastId).Intent is{} held&&(held.RabbitTarget is not null||held.PracticeTarget is not null))
            throw new InvalidOperationException("rabbit_target_lifecycle_owned_by_novice");
        if(death?w.ExternalTargetDeath:!w.TargetPresent)return false;
        s.Revision++;s.Target.Revision++;
        w.TargetLifecycle.Add(new(death?"external_target_death":"target_despawned",now,s.Target.Hp,death?0:s.Target.Hp,s.PendingCastId));
        if(death){w.ExternalTargetDeath=true;s.Target.Hp=0;s.Target.Lifecycle=w.TargetPresent?"dead":"despawned";}
        else{w.TargetPresent=false;s.Target.Lifecycle="despawned";}
        ClearWholeFetters(s.Target);
        if(s.PendingCastId.Length>0)CompleteWhole(state,s,w.Casts.Single(c=>c.CastId==s.PendingCastId),now,death?"external_target_death":"target_despawned",true);
        state.ActiveSkillWorld!.Revision++;return true;
    }
    private static void ClearWholeFetters(StoredActiveTarget t){t.Fetters.Clear();t.FetterCount=0;t.StateFlags=0;t.FetterDeadlineMs=0;}
    // The default remains the exact legacy batched tick. The proposal path sets
    // oneTransition to stop after one expiry, cancellation, or due source slot.
    private bool TickWhole(uint id,StoredActiveSkillOwner s,long now)=>AdvanceWholeTransition(state,id,s,now,false);
    internal static bool AdvanceWholeTransition(OnlineState state,uint id,StoredActiveSkillOwner s,long now,bool oneTransition)
    {
        if(state.AdventurePlayers[id].NoviceHunting?.Combat is not null||state.AdventurePlayers[id].OrdinaryPractice?.Rounds.Any(r=>r.SkillTimeline is not null)==true)return AdvanceMixedWholeTransition(state,id,s,now);
        var w=s.Whole!;var t=s.Target;bool changed=false;
        foreach(var expiry in t.Fetters.Where(f=>f.DeadlineMs<=now).ToArray())
        {
            if(!changed){s.Revision++;t.Revision++;changed=true;}
            t.Fetters.Remove(expiry);t.FetterCount=t.Fetters.Count;t.StateFlags=t.FetterCount==0?0:2;t.FetterDeadlineMs=t.Fetters.Count==0?0:t.Fetters.Max(x=>x.DeadlineMs);
            var owner=w.Casts.Single(c=>c.CastId==expiry.CastId.Split(':')[0]);
            var slot=owner.Slots.Single(x=>$"{owner.CastId}:{x.Slot}"==expiry.CastId);
            EmitWhole(state,s,owner,slot,"FetterExpired",t.Lifecycle,0,t.Hp,t.Hp,now);
            if(oneTransition)return true;
        }
        if(s.PendingCastId.Length==0)return changed;
        var cast=w.Casts.Single(c=>c.CastId==s.PendingCastId);var p=state.AdventurePlayers[id];
        string reason=p.Hp<=0?"owner_dead":p.CharacterGeneration!=s.Generation?"owner_changed":
            p.Position.Map!=cast.CasterPosition.Map?"map_changed":!w.TargetPresent?"target_despawned":t.Hp<=0?"external_target_death":
            w.Profile.Clock.CancelOnMovement&&p.Position!=cast.CasterPosition?"movement":WholeProfileCode(state,id,s).Length>0?"owner_changed":"";
        if(reason.Length>0)
        {if(!changed){s.Revision++;changed=true;}if(t.Hp<=0&&!w.ExternalTargetDeath){w.ExternalTargetDeath=true;t.Lifecycle="dead";w.TargetLifecycle.Add(new("external_target_death",now,0,0,cast.CastId));}if(t.Hp<=0||!w.TargetPresent)ClearWholeFetters(t);CompleteWhole(state,s,cast,now,reason,true);return true;}
        foreach(var slot in cast.Slots.Where(x=>x.Status=="pending"&&x.DueMs<=now).ToArray())
        {
            if(cast.Status!="pending")break;
            if(!changed){s.Revision++;t.Revision++;changed=true;}
            if(slot.RequestedSkill==cast.Intent.SkillId&&!WholeInRange(p.Position,t.Position,PlayableSkillRegistry.Row(cast.Intent.SkillId,cast.Intent.SkillLevel).UseRange))
            {CompleteWhole(state,s,cast,now,"target_out_of_range",true);break;}
            slot.ResolvedMs=now;
            if(PlayableSkillRegistry.IsChild(slot.RequestedSkill))
            {
                // Current level supplied by the owner at actual dispatch; no
                // alleged permanent original level snapshot is introduced.
                slot.DispatchLevel=s.OrdinaryTraining is null?s.Learned[cast.Intent.SkillId].EffectiveLevel:cast.Intent.SkillLevel;
                slot.Sub=LuohanSubSelection.Resolve(PlayableSkillRegistry.Row(PlayableSkillRegistry.Child(cast.Intent.SkillId),slot.DispatchLevel),w.Profile,w.ByteSeed);
                w.ByteSeed=slot.Sub.SeedAfter;slot.StageSkill=slot.Sub.SelectedSkill;slot.Source=PlayableSkillRegistry.Row(slot.StageSkill,slot.DispatchLevel);
                EmitWhole(state,s,cast,slot,"StageDispatched","alive",0,t.Hp,t.Hp,now);
            }
            if(!WholeInRange(p.Position,t.Position,slot.Source!.UseRange)||!PlayableSkillRegistry.ChildAdmitted(slot.StageSkill,w.Profile))
            {
                slot.Status="rejected";EmitWhole(state,s,cast,slot,"StageRejected","alive",0,t.Hp,t.Hp,now,"child_target_rejected");
                // Selected178 rejection is terminal: never fall back to177.
                CompleteWhole(state,s,cast,now,"child_target_rejected",false);break;
            }
            var result=LuohanSource.Resolve(slot.Source,OrdinaryHeadgearDamage.Profile(w.Profile,cast.HeadgearFocus),t.Hp,w.ProbabilitySeed);w.ProbabilitySeed=result.SeedAfter;slot.Impact=result;slot.Status="resolved";
            if(result.Damage is not{} damage)EmitWhole(state,s,cast,slot,"Miss","alive",0,t.Hp,t.Hp,now);
            else
            {
                t.Hp=damage.HpAfter;EmitWhole(state,s,cast,slot,"Damage",t.Hp==0?"hp-zero":"alive",damage.Damage,damage.HpBefore,t.Hp,now);
                EmitWhole(state,s,cast,slot,"Hurt",t.Hp==0?"hp-zero":"alive",damage.Damage,damage.HpBefore,t.Hp,now);
                // Published state103 handler ignores its supplied value. Our
                // upstream admission/order/immunity remain explicitly NEW;
                // Z0 alone is not treated as a no-state switch.
                if(result.FetterDraw<slot.Source.StateProbabilityX&&w.Profile.FetterImmunity==0&&t.Hp>0)
                {
                    long deadline=checked(now+w.Profile.Clock.FetterMs);t.Fetters.Add(new($"{cast.CastId}:{slot.Slot}",deadline));
                    t.FetterCount=t.Fetters.Count;t.StateFlags=2;t.FetterDeadlineMs=Math.Max(t.FetterDeadlineMs,deadline);
                    EmitWhole(state,s,cast,slot,"FetterApplied","alive",0,t.Hp,t.Hp,now);
                }
                if(t.Hp==0)
                {
                    t.Lifecycle="dead";ClearWholeFetters(t);EmitWhole(state,s,cast,slot,"Death","dead",0,0,0,now);
                    CompleteWhole(state,s,cast,now,"target_dead",false);break;
                }
            }
            if(cast.Slots.All(x=>x.Status!="pending"))CompleteWhole(state,s,cast,now,"resolved",false);
            if(oneTransition)break;
        }
        return changed;
    }
    internal void PrepareWholeQa(uint id,int level,LuohanQaProfile profile,uint probabilitySeed,uint byteSeed,int initialGas=10)
    {
        ValidateWholeProfile(profile);_ = LuohanSource.Row(35,level);
        PrepareIsolatedQaCore(id,initialGas,deferCommit:true,prepareLegacySource:false);var s=state.ActiveSkills[id];var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];
        s.Policy=LuohanWholePolicy.Id;s.Provenance=LuohanWholePolicy.Provenance;s.Learned[35]=new(35,level,level);a.Level=LuohanSource.LearningLevels[level-1];
        s.Whole=new(){Profile=profile,InitialProbabilitySeed=probabilitySeed,ProbabilitySeed=probabilitySeed,InitialByteSeed=byteSeed,ByteSeed=byteSeed};
        p.CombatResources!.Policy=LuohanWholePolicy.Id;p.CombatResources.GasReductionSlot10e=profile.GasReduction;
        s.Target.MaxHp=profile.TargetMaxHp;s.Target.Hp=profile.TargetMaxHp;Commit();
    }
}
