using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.SkillVisual;
namespace Jianxia2.Client.Business;

// NEW strict finite wire boundary. Never supplies gameplay values or guesses missing fields.
internal static class ActiveSkillEnvelope
{
    private static bool Text(string? value,int max=256)=>value is not null && value.Length<=max;
    private static bool Vector(JsonElement x)=>AdventureEnvelope.Object(x,"x","y","z") && x.EnumerateObject().All(p=>p.Value.TryGetSingle(out float f)&&float.IsFinite(f));
    private static bool EventShape(JsonElement e)=>OptionalObject(e,["rabbitTarget","practiceTarget","playerRevision"],"eventId","castId","kind","rootSkillId","stageSkillId","skillLevel","sourcePresentationId","casterId","casterGeneration","targetId","targetGeneration","revision","lifecycle","serverTimeMs","damage","hpBefore","hpAfter","gasBefore","gasAfter","fetterCount","stateFlags","fetterDeadlineMs","compatibilityPolicy","impactId","stageSlot","terminalReason")&&(!e.TryGetProperty("rabbitTarget",out var r)||RabbitShape(r))&&(!e.TryGetProperty("practiceTarget",out var pr)||PracticeShape(pr));
    private static bool EventsShape(JsonElement x)=>x.ValueKind==JsonValueKind.Array&&x.GetArrayLength()<=128&&x.EnumerateArray().All(EventShape);
    internal static bool StateShape(JsonElement s)
    {
        if(!OptionalObject(s,["practiceTargets","rabbitTargets","learnedSkills","dummyRenewals","gasRecoveries","rootRanges","earlyGasRecovery"],"version","requestId","movementSession","positionRevision","characterId","generation","revision","playerRevision","enabled","isolatedQaProfile","saved","code","compatibilityPolicy","provenance","hp","maxHp","gas","maxGas","skillId","skillLevel","casterPosition","nextCastSequence","cooldownUntilMs","serverTimeMs","pendingCastId","pendingImpactAtMs","lastEventId","target","events")||!Vector(s.GetProperty("casterPosition"))||!EventsShape(s.GetProperty("events")))return false;
        if(s.TryGetProperty("learnedSkills",out var learned)&&!LearnedShape(learned))return false;
        if(!OrdinaryDummyRenewalEnvelope.Shape(s)||!OrdinaryGasRecoveryEnvelope.Shape(s)||!OrdinaryEarlyGasCreditEnvelope.Shape(s))return false;
        if(s.TryGetProperty("practiceTargets",out var training)&&!(training.ValueKind==JsonValueKind.Array&&training.GetArrayLength()<=42&&training.EnumerateArray().All(TargetShape)))return false;
        if(s.TryGetProperty("rootRanges",out var hints)&&!(hints.ValueKind==JsonValueKind.Null||hints.ValueKind==JsonValueKind.Array&&hints.GetArrayLength()<=106&&hints.EnumerateArray().All(h=>AdventureEnvelope.Object(h,"targetKind","targetIndex","skillId","skillLevel","useRange","inRange"))))return false;
        var t=s.GetProperty("target");return (t.ValueKind==JsonValueKind.Null||TargetShape(t))&&(!s.TryGetProperty("rabbitTargets",out var rabbits)||rabbits.ValueKind==JsonValueKind.Array&&rabbits.GetArrayLength()<=10&&rabbits.EnumerateArray().All(TargetShape));
    }
    // Backwards-compatible optional extensions are still exact-shape checked.
    internal static bool OptionalObject(JsonElement value,string[] optional,params string[] required)
    {
        if(value.ValueKind!=JsonValueKind.Object)return false;
        var missing=required.ToHashSet(StringComparer.Ordinal);var allowed=missing.Concat(optional).ToHashSet(StringComparer.Ordinal);
        foreach(var field in value.EnumerateObject()){if(!allowed.Remove(field.Name))return false;missing.Remove(field.Name);}
        return missing.Count==0;
    }
    internal static bool LearnedShape(JsonElement skills)=>skills.ValueKind==JsonValueKind.Array&&skills.GetArrayLength()==2&&skills.EnumerateArray().All(x=>AdventureEnvelope.Object(x,"id","baseLevel","effectiveLevel"));
    internal static bool BothSkills(IReadOnlyList<CombatLearnedSkill>? skills)=>skills is {Count:2}&&skills[0] is {Id:35,BaseLevel:1 or 2} first&&first.EffectiveLevel==first.BaseLevel&&skills[1] is {Id:36,BaseLevel:1 or 2} second&&second.EffectiveLevel==second.BaseLevel&&(second.BaseLevel==1||first.BaseLevel==2);
    internal static bool Owns(ActiveSkillState state,int skill)=>skill==35&&state.Enabled||skill==36&&Ordinary(state)&&BothSkills(state.LearnedSkills);
    internal static string SkillName(int skill)=>skill==36?"迦叶腿":"罗汉拳";
    private static bool RabbitShape(JsonElement r)=>r.ValueKind==JsonValueKind.Null||AdventureEnvelope.Object(r,"policyId","kind","characterId","characterGeneration","admission279Revision","localId","targetGeneration","gsMap","clientMap");
    private static bool TargetShape(JsonElement t)=>OptionalObject(t,["rabbitTarget","practiceTarget"],"entityId","generation","revision","modelResource","hp","maxHp","lifecycle","position","fetterCount","stateFlags","fetterDeadlineMs")&&Vector(t.GetProperty("position"))&&(!t.TryGetProperty("rabbitTarget",out var r)||RabbitShape(r))&&(!t.TryGetProperty("practiceTarget",out var pr)||PracticeShape(pr));
    internal static bool PracticeShape(JsonElement r)=>r.ValueKind==JsonValueKind.Null||AdventureEnvelope.Object(r,"characterId","characterGeneration","creationSha256","roundGeneration","beginRequestSha256","localId");
    internal static bool ValidPracticeReference(PracticeTargetRef? r)=>r is{CharacterId:>0,CharacterGeneration:>0,RoundGeneration:>=2,LocalId:>=1 and <=10,CreationSha256.Length:64,BeginRequestSha256.Length:64}&&r.CreationSha256.All(Uri.IsHexDigit)&&r.BeginRequestSha256.All(Uri.IsHexDigit);
    private static bool ValidPracticeTarget(ActiveSkillTarget t,ActiveSkillState s)=>t.RabbitTarget is null&&ValidPracticeReference(t.PracticeTarget)&&t.PracticeTarget is{} r&&
        r.CharacterId==s.CharacterId&&r.CharacterGeneration==s.Generation&&t.EntityId==r.LocalId&&t.Generation==r.RoundGeneration&&t.Revision>0&&t.ModelResource==10025&&t.MaxHp==50&&t.Hp is >=0 and <=50&&t.Lifecycle==(t.Hp==0?"dead":"alive")&&
        t.Position==new Vec3(64+(r.LocalId-1)%5,0,75+(r.LocalId-1)/5)&&t.FetterCount is >=0 and <=96&&t.StateFlags is 0 or 2&&t.FetterDeadlineMs>=0;
    private static bool EventTargetValid(ActiveSkillEvent e)=>e.PracticeTarget is{} p?
        e.RabbitTarget is null&&ValidPracticeReference(p)&&p.CharacterId==e.CasterId&&p.CharacterGeneration==e.CasterGeneration&&p.LocalId==e.TargetId&&p.RoundGeneration==e.TargetGeneration&&e.PlayerRevision>0&&e.CompatibilityPolicy==ActiveSkillVisualAdapter.OrdinaryContract&&(e.RootSkillId==35?e.SkillLevel==2:e.SkillLevel is 1 or 2):
        (e.RabbitTarget is null?e.PlayerRevision==0:ValidRabbitReference(e.RabbitTarget)&&e.PlayerRevision>0&&e.CompatibilityPolicy==ActiveSkillVisualAdapter.OrdinaryContract&&e.SkillLevel is 1 or 2&&e.RabbitTarget.CharacterId==e.CasterId&&e.RabbitTarget.CharacterGeneration==e.CasterGeneration&&e.RabbitTarget.LocalId==e.TargetId&&e.RabbitTarget.TargetGeneration==e.TargetGeneration);
    internal const string RabbitPolicy="new-owned-gs35-novice-rabbit-v1";
    internal static bool ValidRabbitReference(OwnedRabbitTargetRef? r)=>r is {PolicyId:RabbitPolicy,Kind:"owned-novice-rabbit",CharacterId:>0,CharacterGeneration:>0,Admission279Revision:>0,LocalId:>=1 and <=10,TargetGeneration:1,GsMap:100,ClientMap:10025};
    internal static ActiveSkillTarget? TargetFor(ActiveSkillState s,OwnedRabbitTargetRef? r,PracticeTargetRef? practice=null)=>r is not null&&practice is not null?null:practice is not null?s.PracticeTargets?.SingleOrDefault(t=>t.PracticeTarget==practice):r is null?s.Target:s.RabbitTargets.SingleOrDefault(t=>t.RabbitTarget==r);
    internal static bool SameTarget(ActiveSkillEvent e,ActiveSkillTarget t)=>e.TargetId==t.EntityId&&e.TargetGeneration==t.Generation&&e.RabbitTarget==t.RabbitTarget&&e.PracticeTarget==t.PracticeTarget;
    internal static uint RenderId(ActiveSkillTarget t)=>t.PracticeTarget is{} pr?checked((uint)(910000+pr.LocalId)):t.RabbitTarget is {} r?checked((uint)(910000+r.LocalId)):checked((uint)t.EntityId);
    private static bool ValidRabbitTarget(ActiveSkillTarget t,ActiveSkillState s)=>t is not null&&t.PracticeTarget is null&&ValidRabbitReference(t.RabbitTarget)&&t.RabbitTarget is {} r&&
        r.CharacterId==s.CharacterId&&r.CharacterGeneration==s.Generation&&r.Admission279Revision<=s.PlayerRevision&&t.EntityId==r.LocalId&&t.Generation==r.TargetGeneration&&
        t.Revision>0&&t.ModelResource==10025&&t.MaxHp==50&&t.Hp is >=0 and <=50&&t.Lifecycle==(t.Hp==0?"dead":"alive")&&t.Position.IsFinite&&
        t.Position==new Vec3(64+(r.LocalId-1)%5,0,75+(r.LocalId-1)/5)&&t.FetterCount is >=0 and <=96&&t.StateFlags is 0 or 2&&t.FetterDeadlineMs>=0;
    internal static bool Ordinary(ActiveSkillState s)=>s.Enabled&&!s.IsolatedQaProfile&&s.SkillId==35&&s.SkillLevel is 1 or 2&&s.CompatibilityPolicy==ActiveSkillVisualAdapter.OrdinaryContract&&s.MovementSession.Length==OrdinaryCombatContract.MovementSessionHexLength&&s.MovementSession.All(Uri.IsHexDigit)&&s.PositionRevision>=0;
    internal static bool Whole(string policy)=>policy is ActiveSkillVisualAdapter.WholeContract or ActiveSkillVisualAdapter.OrdinaryContract;
    private static bool Metadata(ActiveSkillEvent e)
    {
        if(!Text(e.ImpactId,160)||!Text(e.TerminalReason,128))return false;
        int root=e.RootSkillId,presentation=root==36?11070:11069;
        bool child=root==36?e.StageSkillId is 179 or 180:e.StageSkillId is 177 or 178;
        if(root==36&&(e.CompatibilityPolicy!=ActiveSkillVisualAdapter.OrdinaryContract||e.SkillLevel is not(1 or 2)))return false;
        if(!Whole(e.CompatibilityPolicy))return e.CompatibilityPolicy==ActiveSkillVisualAdapter.Contract&&e.StageSkillId==35&&e.SkillLevel==1&&e.SourcePresentationId==11069&&e.ImpactId==""&&e.StageSlot==0&&e.TerminalReason=="";
        if(e.SkillLevel is <1 or >7||e.CompatibilityPolicy==ActiveSkillVisualAdapter.OrdinaryContract&&e.SkillLevel is not(1 or 2))return false;
        if(e.Kind is "Cast" or "Completed" or "Interrupted")
            return e.StageSkillId==root&&e.SourcePresentationId==presentation&&e.StageSlot==0&&e.ImpactId==""&&(e.Kind=="Cast"?e.TerminalReason=="":e.TerminalReason is "resolved" or "target_dead" or "child_target_rejected" or "movement" or "logout" or "owner_dead" or "owner_changed" or "map_changed" or "target_despawned" or "target_changed" or "target_out_of_range" or "external_target_death" or "explicit_interrupt");
        if(e.StageSkillId==root ? e.SourcePresentationId!=presentation||e.StageSlot<0||e.StageSlot>(root==36?1:2) : !child||e.SourcePresentationId!=0||e.StageSlot!=3)return false;
        if(e.Kind is "StageDispatched" or "StageRejected")
            return child&&(e.Kind=="StageRejected"?e.TerminalReason=="child_target_rejected":e.TerminalReason=="")&&e.ImpactId==$"{e.CastId}:3";
        if(e.TerminalReason!="")return false;
        return e.StageSlot>0&&e.ImpactId==$"{e.CastId}:{e.StageSlot}";
    }
    internal static bool Valid(ActiveSkillEvent e)=>e is not null&&e.EventId>0&&Text(e.CastId,128)&&e.CastId.Length>0&&e.RootSkillId is 35 or 36&&Metadata(e)&&
        EventTargetValid(e)&&
        e.CasterId>0&&e.CasterGeneration>0&&e.TargetId is >0 and <=uint.MaxValue&&e.TargetGeneration>0&&e.Revision>0&&e.ServerTimeMs>=0&&
        e.Damage>=0&&e.HpBefore>=0&&e.HpBefore<=(e.RabbitTarget is not null||e.PracticeTarget is not null?50:Whole(e.CompatibilityPolicy)?10000:120)&&e.HpAfter>=0&&e.HpAfter<=e.HpBefore&&e.GasBefore is >=0 and <=10&&e.GasAfter>=0&&e.GasAfter<=e.GasBefore&&
        e.FetterCount>=0&&e.FetterCount<=(Whole(e.CompatibilityPolicy)?96:32)&&e.StateFlags is 0 or 2&&e.FetterDeadlineMs>=0&&
        (e.Kind switch {
            "Cast"=>e.Lifecycle=="casting"&&e.Damage==0&&e.HpBefore==e.HpAfter,
            "Damage" or "Hurt"=>e.Damage>0&&e.Damage<=e.HpBefore&&e.HpBefore>0&&e.HpAfter==e.HpBefore-e.Damage&&e.Lifecycle==(e.HpAfter==0?"hp-zero":"alive"),
            "Death"=>e.Lifecycle=="dead"&&e.Damage==0&&e.HpBefore==0&&e.HpAfter==0,
            "Miss"=>e.Lifecycle=="alive"&&e.Damage==0&&e.HpBefore==e.HpAfter,
            "Interrupted"=>e.Lifecycle=="interrupted"&&e.Damage==0&&e.HpBefore==e.HpAfter,
            "Completed"=>Whole(e.CompatibilityPolicy)&&e.Lifecycle=="completed"&&e.Damage==0&&e.HpBefore==e.HpAfter,
            "StageDispatched" or "StageRejected"=>Whole(e.CompatibilityPolicy)&&e.Lifecycle=="alive"&&e.Damage==0&&e.HpBefore==e.HpAfter,
            "FetterApplied" or "FetterExpired"=>(e.Lifecycle is "alive" or "dead"||Whole(e.CompatibilityPolicy)&&e.Lifecycle=="despawned")&&e.Damage==0&&e.HpBefore==e.HpAfter,
            _=>false});
    internal static ActiveSkillTarget? RangeTarget(ActiveSkillState s,ActiveSkillRootRangeHint h)=>h.TargetKind switch
    {
        0 when h.TargetIndex==0=>s.Target,
        1 when h.TargetIndex>=0&&h.TargetIndex<s.RabbitTargets.Count=>s.RabbitTargets[h.TargetIndex],
        2 when h.TargetIndex>=0&&s.PracticeTargets is{} targets&&h.TargetIndex<targets.Count=>targets[h.TargetIndex],
        _=>null
    };
    private static bool ValidRootRanges(ActiveSkillState s)
    {
        if(s.RootRanges is null)return true;
        if(!Ordinary(s)||s.RootRanges.Count is <1 or >106||s.RootRanges.Any(h=>h is null)||
            s.RootRanges.Select(h=>(h.TargetKind,h.TargetIndex,h.SkillId)).Distinct().Count()!=s.RootRanges.Count)return false;
        foreach(var h in s.RootRanges)
        {
            if(h is null||h.SkillId is not(35 or 36)||h.UseRange<=0||h.SkillLevel is not(1 or 2)||
                h.SkillLevel!=(h.SkillId==35?s.SkillLevel:s.LearnedSkills?.SingleOrDefault(x=>x.Id==36)?.EffectiveLevel)||
                RangeTarget(s,h) is not{Hp:>0,Lifecycle:"alive"})return false;
        }
        return true;
    }
    internal static bool Valid(ActiveSkillState s)
    {
        if(s.Version!=1||!Text(s.MovementSession,64)||s.PositionRevision<0||!Text(s.RequestId,128)||s.CharacterId==0||s.Generation<=0||s.Revision<0||s.PlayerRevision<0||!Text(s.Code)||!Text(s.Provenance,2048)||!Text(s.CompatibilityPolicy)||
            s.Hp<0||s.MaxHp<s.Hp||s.Gas is <0||s.MaxGas is <0||s.Gas>s.MaxGas||!s.CasterPosition.IsFinite||s.NextCastSequence<0||s.CooldownUntilMs<0||s.ServerTimeMs<0||
            !Text(s.PendingCastId,128)||s.PendingImpactAtMs<0||s.LastEventId<0||s.Events is null||s.Events.Count>128||s.RabbitTargets is null||s.RabbitTargets.Count is not(0 or 10))return false;
        if(s.PracticeTargets is{} practiceTargets&&(practiceTargets.Count is <1 or >42||!Ordinary(s)||s.SkillLevel!=2||practiceTargets.Any(t=>!ValidPracticeTarget(t,s))||practiceTargets.Select(t=>t.PracticeTarget).Distinct().Count()!=practiceTargets.Count))return false;
        if(Ordinary(s)&&(s.SkillLevel==2&&(!BothSkills(s.LearnedSkills)||s.LearnedSkills![0].EffectiveLevel!=2)||s.LearnedSkills is {} learned&&(!BothSkills(learned)||learned[0].EffectiveLevel!=s.SkillLevel)))return false;
        if(!OrdinaryDummyRenewalEnvelope.Valid(s)||!OrdinaryGasRecoveryEnvelope.Valid(s)||!OrdinaryEarlyGasCreditEnvelope.Valid(s)||!ValidRootRanges(s))return false;
        if(s.LearnedSkills is not null&&(!BothSkills(s.LearnedSkills)||!Ordinary(s)))return false;
        if(!s.Enabled)return !s.IsolatedQaProfile&&s.Target is null&&s.CompatibilityPolicy==""&&s.Events.Count==0&&s.LastEventId==0&&s.PendingCastId==""&&s.PendingImpactAtMs==0&&s.RabbitTargets.Count==0;
        if(s.IsolatedQaProfile&&s.CompatibilityPolicy==ActiveSkillVisualAdapter.OrdinaryContract)return false;
        if(s.NextCastSequence<=0||(!s.IsolatedQaProfile&&!Ordinary(s))||s.Revision<=0||s.PlayerRevision<=0||s.MaxHp<=0||s.Gas is null or >10||s.MaxGas!=10||s.SkillId!=35||(Whole(s.CompatibilityPolicy)?s.SkillLevel is <1 or >7:s.SkillLevel!=1||s.CompatibilityPolicy!=ActiveSkillVisualAdapter.Contract)||s.Target is not{} t)return false;
        if(t.RabbitTarget is not null||t.PracticeTarget is not null||t.EntityId is <=0 or >uint.MaxValue||t.Generation<=0||t.Revision<=0||t.ModelResource!=10001||t.Hp<0||(Whole(s.CompatibilityPolicy)?t.MaxHp is <1 or >10000:t.MaxHp!=120)||t.Hp>t.MaxHp||(t.Lifecycle!=(t.Hp==0?"dead":"alive")&&!(Whole(s.CompatibilityPolicy)&&t.Lifecycle=="despawned"))||!t.Position.IsFinite||(t.FetterCount<0||t.FetterCount>(Whole(s.CompatibilityPolicy)?96:32))||t.StateFlags is not(0 or 2)||t.FetterDeadlineMs<0)return false;
        if(s.RabbitTargets.Count>0&&(!Ordinary(s)||s.RabbitTargets.Any(r=>!ValidRabbitTarget(r,s))||
            !s.RabbitTargets.Select(r=>r.EntityId).Order().SequenceEqual(Enumerable.Range(1,10).Select(i=>(long)i))||
            s.RabbitTargets.Select(r=>r.RabbitTarget!.Admission279Revision).Distinct().Count()!=1))return false;
        long previous=0;
        foreach(var e in s.Events)
        {
            if(e is null)return false;
            var eventTarget=TargetFor(s,e.RabbitTarget,e.PracticeTarget);
            if(eventTarget is null||!Valid(e)||!Owns(s,e.RootSkillId)||Ordinary(s)&&(e.RootSkillId==35?e.SkillLevel>s.SkillLevel:e.SkillLevel>(s.LearnedSkills?.SingleOrDefault(x=>x.Id==36)?.EffectiveLevel??0))||e.CompatibilityPolicy!=s.CompatibilityPolicy||(!Whole(s.CompatibilityPolicy)&&e.SkillLevel!=s.SkillLevel)||e.HpBefore>eventTarget.MaxHp||e.PlayerRevision>s.PlayerRevision||e.EventId<=previous||e.EventId>s.LastEventId||e.Revision>s.Revision||e.CasterId!=s.CharacterId||e.CasterGeneration!=s.Generation||!(e.PracticeTarget is not null?SameTarget(e,eventTarget):OrdinaryDummyRenewalEnvelope.EventMatches(s,e,eventTarget)))return false;
            previous=e.EventId;
        }
        if((s.PendingCastId.Length==0)!=(s.PendingImpactAtMs==0))return false;
        if(s.PendingCastId.Length>0)
        {
            var pending=s.Events.Where(e=>e.CastId==s.PendingCastId).ToArray();
            var starts=pending.Where(e=>e.Kind=="Cast").ToArray();
            var pendingTarget=starts.Length==1?TargetFor(s,starts[0].RabbitTarget,starts[0].PracticeTarget):null;
            if(pendingTarget is null||pendingTarget.Lifecycle!="alive"||s.NextCastSequence<=1||starts.Length!=1||s.PendingCastId!=$"{starts[0].RootSkillId}-{s.CharacterId}-{s.Generation}-{s.NextCastSequence-1}"||
                starts[0].GasAfter!=s.Gas||s.PendingImpactAtMs<=starts[0].ServerTimeMs)return false;
            if(Whole(s.CompatibilityPolicy))
            {
                if(pending.Any(e=>e.Kind is "Completed" or "Interrupted" or "StageRejected" or "Death"))return false;
                var receipts=new ActiveSkillEventReceipts();
                if(!receipts.SeedPending(s))return false;
            }
            else if(pending.Length!=1||starts[0].HpBefore!=pendingTarget.Hp||starts[0].HpAfter!=pendingTarget.Hp||s.PendingImpactAtMs<400||starts[0].ServerTimeMs!=s.PendingImpactAtMs-400)return false;
        }
        if(Whole(s.CompatibilityPolicy)&&s.Events.GroupBy(e=>e.CastId).Any(g=>g.Count(e=>e.Kind=="Cast")>1||g.Count(e=>e.Kind=="Completed")>1))return false;
        return true;
    }
    // Compare only fields shared by the two canonical projections. Different
    // player revisions may arrive in either order; status facets are skill-only.
    internal static bool AgreesWithHunting(ActiveSkillState active,NoviceHuntingState? hunting)
    {
        if(hunting?.Practice?.Version==2&&active.PlayerRevision==hunting.Revision)
        {
            if(active.CharacterId!=hunting.CharacterId||active.Generation!=hunting.CharacterGeneration||active.MovementSession!=hunting.MovementSession||
                hunting.Targets.Any(t=>t.PracticeTarget is null||TargetFor(active,null,t.PracticeTarget) is not{} target||target.Hp!=t.Hp))return false;
        }
        if(hunting is null||active.RabbitTargets.Count==0)return true;
        if(active.CharacterId!=hunting.CharacterId||active.Generation!=hunting.CharacterGeneration||active.MovementSession!=hunting.MovementSession||
            hunting.Admission279Revision>0&&active.RabbitTargets.Any(t=>t.RabbitTarget!.Admission279Revision!=hunting.Admission279Revision))return false;
        if(active.PlayerRevision!=hunting.Revision)return true;
        if(hunting.Practice is{Generation:>1})return hunting.QuestCompleted&&active.PositionRevision==hunting.PositionRevision&&
            active.RabbitTargets.All(t=>t.Generation==1&&t.Hp==0)&&
            (hunting.Practice.Version!=2||hunting.Targets.All(t=>t.PracticeTarget is not null&&TargetFor(active,null,t.PracticeTarget) is{} a&&a.Hp==t.Hp)); // Original domain remains immutable; V2 is separate.
        return active.PositionRevision==hunting.PositionRevision&&active.RabbitTargets.All(t=>hunting.Targets.Any(r=>r.TargetId==t.EntityId&&r.Generation==t.Generation&&r.Hp==t.Hp));
    }
    private static bool RabbitStatusOnlyAdvance(ActiveSkillState current,ActiveSkillState previous)
    {
        if(current.PlayerRevision!=previous.PlayerRevision||current.PositionRevision!=previous.PositionRevision)return false;
        var fresh=current.Events.Where(e=>e.EventId>previous.LastEventId).ToArray();
        if(fresh.Length==0||current.Revision-previous.Revision!=fresh.Length||current.LastEventId-previous.LastEventId!=fresh.Length)return false;
        return fresh.All(e=>e.Kind=="FetterExpired"&&(e.RabbitTarget is not null||e.PracticeTarget is not null)&&e.PlayerRevision==current.PlayerRevision&&
            e.HpBefore==e.HpAfter&&previous.Events.Any(a=>a.Kind=="FetterApplied"&&a.CastId==e.CastId&&a.ImpactId==e.ImpactId&&a.RabbitTarget==e.RabbitTarget&&a.PracticeTarget==e.PracticeTarget&&
                a.EventId<e.EventId&&a.FetterDeadlineMs<=e.ServerTimeMs)&&
            !previous.Events.Any(a=>a.Kind=="FetterExpired"&&a.ImpactId==e.ImpactId&&a.RabbitTarget==e.RabbitTarget&&a.PracticeTarget==e.PracticeTarget));
    }
    internal static bool Follows(ActiveSkillState current,ActiveSkillState? previous,uint character,int generation)
    {
        if(!Valid(current)||current.CharacterId!=character||current.Generation!=generation)return false;
        if(previous is null)return true;
        if(previous.LearnedSkills is not null&&(!BothSkills(current.LearnedSkills)||current.SkillLevel<previous.SkillLevel||current.LearnedSkills![1].EffectiveLevel<previous.LearnedSkills[1].EffectiveLevel))return false;
        if(previous.LearnedSkills is not null&&current.LearnedSkills is not null&&!previous.LearnedSkills.SequenceEqual(current.LearnedSkills)&&
            (current.Revision<=previous.Revision||current.PlayerRevision<=previous.PlayerRevision||current.PositionRevision<=previous.PositionRevision))return false;
        if(previous.LearnedSkills is null&&current.LearnedSkills is not null&&(current.Revision<=previous.Revision||current.PlayerRevision<=previous.PlayerRevision||current.PositionRevision<=previous.PositionRevision))return false;
        if(current.IsolatedQaProfile!=previous.IsolatedQaProfile||current.MovementSession!=previous.MovementSession||current.PositionRevision<previous.PositionRevision)return false;
        if(current.Revision<previous.Revision||current.PlayerRevision<previous.PlayerRevision||current.LastEventId<previous.LastEventId||current.ServerTimeMs<previous.ServerTimeMs||current.CooldownUntilMs<previous.CooldownUntilMs)return false;
        if(current.Target is{} t&&previous.Target is{} old&&(t.EntityId!=old.EntityId||t.Revision<old.Revision||!OrdinaryDummyRenewalEnvelope.Follows(current,previous)))return false;
        if(!OrdinaryGasRecoveryEnvelope.Follows(current,previous))return false;
        foreach(var oldPractice in previous.PracticeTargets??[])
        {
            var target=TargetFor(current,null,oldPractice.PracticeTarget);
            if(target is null)
            {
                if(current.Events.Any(e=>e.PracticeTarget==oldPractice.PracticeTarget)||current.PlayerRevision<=previous.PlayerRevision)return false;
                continue;
            }
            if(target.Hp>oldPractice.Hp||target.Revision<oldPractice.Revision||target.Revision==oldPractice.Revision&&target!=oldPractice)return false;
            if(target!=oldPractice&&current.PlayerRevision==previous.PlayerRevision&&!RabbitStatusOnlyAdvance(current,previous))return false;
        }
        bool statusOnly=RabbitStatusOnlyAdvance(current,previous);
        foreach(var oldRabbit in previous.RabbitTargets)
        {
            var rabbit=TargetFor(current,oldRabbit.RabbitTarget);
            if(rabbit is null||rabbit.Revision<oldRabbit.Revision||rabbit.Hp>oldRabbit.Hp)return false;
            if(statusOnly&&rabbit==oldRabbit&&current.Events.Any(e=>e.EventId>previous.LastEventId&&e.RabbitTarget==rabbit.RabbitTarget))return false;
            if(rabbit!=oldRabbit)
            {
                if(statusOnly)
                {
                    var expiry=current.Events.Where(e=>e.EventId>previous.LastEventId&&e.RabbitTarget==rabbit.RabbitTarget).ToArray();
                    if(expiry.Length==0||rabbit.Revision-oldRabbit.Revision!=expiry.Length||oldRabbit.FetterCount-rabbit.FetterCount!=expiry.Length||
                        rabbit.FetterCount!=expiry[^1].FetterCount||rabbit.StateFlags!=expiry[^1].StateFlags||rabbit.FetterDeadlineMs!=expiry[^1].FetterDeadlineMs||
                        (rabbit with{Revision=oldRabbit.Revision,FetterCount=oldRabbit.FetterCount,StateFlags=oldRabbit.StateFlags,FetterDeadlineMs=oldRabbit.FetterDeadlineMs})!=oldRabbit)return false;
                    continue;
                }
                long playerDelta=current.PlayerRevision-previous.PlayerRevision;
                if(playerDelta<=0||current.PositionRevision<=previous.PositionRevision||rabbit.Revision-oldRabbit.Revision>playerDelta)return false;
                // Legacy prefix has no combat facet yet. Only its fixed ten-point
                // basic hits may change HP while the projection stays at revision1.
                if(rabbit.Revision==oldRabbit.Revision&&!(rabbit.Revision==1&&oldRabbit.Hp%10==0&&rabbit.Hp%10==0&&
                    (oldRabbit.Hp-rabbit.Hp)/10<=playerDelta&&(rabbit with{Hp=oldRabbit.Hp,Lifecycle=oldRabbit.Lifecycle})==oldRabbit))return false;
            }
        }
        if(current.Revision==previous.Revision&&(current.LastEventId!=previous.LastEventId||current.PendingCastId!=previous.PendingCastId||current.NextCastSequence!=previous.NextCastSequence||current.Target!=previous.Target||(!current.RabbitTargets.SequenceEqual(previous.RabbitTargets)&&(current.PlayerRevision<=previous.PlayerRevision||current.PositionRevision<=previous.PositionRevision))||current.Gas!=previous.Gas||current.PendingImpactAtMs!=previous.PendingImpactAtMs||current.CooldownUntilMs!=previous.CooldownUntilMs||current.SkillLevel!=previous.SkillLevel||current.CompatibilityPolicy!=previous.CompatibilityPolicy))return false;
        return true;
    }
    internal static bool TryRead(Packet packet,out ActiveSkillState? state,out ActiveSkillReply? reply)
    {
        state=null;reply=null;
        try
        {
            using var doc=JsonDocument.Parse(packet.Payload);var root=doc.RootElement;
            if(packet.Opcode==ActiveSkillOp.Reply)
            {
                if(!AdventureEnvelope.Object(root,"version","requestId","requestOpcode","accepted","saved","wasReplay","code","state","events")||!EventsShape(root.GetProperty("events")))return false;
                var js=root.GetProperty("state");if(js.ValueKind!=JsonValueKind.Null&&!StateShape(js))return false;
                var r=packet.Json<ActiveSkillReply>();
                if(r.Version!=1||!Text(r.RequestId,128)||r.RequestId.Length==0||r.RequestOpcode!=ActiveSkillOp.Cast||!Text(r.Code)||r.Events is null||r.Events.Any(e=>!Valid(e))||r.Events.Select(e=>e.EventId).Distinct().Count()!=r.Events.Count||r.Accepted&&r.State is null||r.State is{} s&&(!Valid(s)||s.RequestId!=""))return false;
                state=r.State;reply=r;return true;
            }
            if(packet.Opcode is not(ActiveSkillOp.State or ActiveSkillOp.Changed)||!StateShape(root))return false;
            var parsed=packet.Json<ActiveSkillState>();if(!Valid(parsed))return false;state=parsed;return true;
        }
        catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
    }
}
