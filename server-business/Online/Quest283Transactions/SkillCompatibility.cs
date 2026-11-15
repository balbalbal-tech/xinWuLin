using System.Text.Json;
using System.Diagnostics.CodeAnalysis;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.Quest283Transactions;

// NEW narrow compatibility between existing source-linked ordinary35/36 lessons
// and quest283. This grants no skill or contact and rewrites no historic receipt.
internal static class Quest283SkillCompatibility
{
    internal static bool OwnerSupported(OnlineState state,uint id) =>
        !state.CombatSkills.ContainsKey(id)&&(!state.ActiveSkills.TryGetValue(id,out var s)||
        s.OrdinaryTraining is not null&&s.Policy==OrdinaryCombatTrainingPolicy.Id&&
        OrdinaryCombatTrainingPolicy.IsProfileValid(s.Whole?.Profile)&&s.Whole?.Casts is not null&&s.Whole.TargetLifecycle is not null&&s.Target is not null&&s.Casts is not null&&s.Events is not null&&SecondCombatLessonPolicy.OwnershipValid(s));

    // Persisted work only. The eventual same-gate Host must separately reject
    // runtime retained/unsaved whole proposals and all other pending producers.
    internal static bool PersistedIdle(OnlineState state,uint id) =>
        !state.ActiveSkills.TryGetValue(id,out var s)||s.PendingCastId.Length==0&&s.Whole is not null&&
        s.Whole.Casts.All(c=>c.Status=="completed")&&s.Target.FetterCount==0&&
        (state.AdventurePlayers[id].NoviceHunting?.Combat?.Targets.Values.All(t=>t.FetterCount==0)??true);

    internal static bool FinishMapFightSupported(StoredAdventurePlayer p,LearningActor a) =>
        p.Position.Map==100&&a.Map==100&&a.Travel is{FightState:0} ||
        p.Position.Map==204&&a.Map==204&&a.Travel is{FightState:1}&&
        FactionTravel.FactionTravelPolicy.Away(p)&&FactionTravel.FactionTravelPolicy.CurrentBindingValid(p);

    internal static void ValidateLessonOrder(OnlineState state,StoredAdventurePlayer p)
    {
        foreach(var q in Receipts(p))
        foreach(var t in p.FactionTravel?.Receipts??[])
        {
            bool questBefore=q.ActorRevision<=t.Data.Request.ExpectedActorRevision&&q.PlayerRevision<=t.Data.Request.ExpectedPlayerRevision;
            bool travelBefore=q.Request.ExpectedActorRevision>=t.Data.ActorRevision&&q.Request.ExpectedPlayerRevision>=t.Data.PlayerRevision;
            Require(questBefore&&q.UnixMs<=t.Data.UnixMs||travelBefore&&q.UnixMs>=t.Data.UnixMs,"travel_revision_time_order");
        }
        // A quest and rabbit damage are separate persisted steps. Their two
        // revision axes must agree, and equal millisecond timestamps are legal.
        // Legacy hits never recorded an actor revision: validate only evidence
        // actually retained, rather than manufacturing the missing axis.
        foreach(var q in Receipts(p))
        {
            foreach(var hit in p.NoviceHunting?.Hits??[])
            {
                Require(hit is not null,"basic_hit_shape");
                bool questBefore=q.PlayerRevision<hit.Revision;
                bool hitBefore=hit.Revision<=q.Request.ExpectedPlayerRevision;
                Require(questBefore&&q.UnixMs<=hit.UnixMs||hitBefore&&q.UnixMs>=hit.UnixMs,"legacy_basic_revision_time_order");
            }
            foreach(var damage in p.NoviceHunting?.Combat?.Receipts??[])
            {
                Require(damage is not null&&damage.Revisions is not null,"basic_receipt_shape");
                var r=damage.Revisions;
                bool questBefore=q.PlayerRevision<=r.PlayerBefore&&q.ActorRevision<=r.ActorBefore;
                bool damageBefore=r.PlayerAfter<=q.Request.ExpectedPlayerRevision&&r.ActorAfter<=q.Request.ExpectedActorRevision;
                Require(questBefore&&q.UnixMs<=damage.UnixMs||damageBefore&&q.UnixMs>=damage.UnixMs,"basic_revision_time_order");
            }
        }
        if(p.Quest283 is not{} quest||!state.ActiveSkills.TryGetValue(p.CharacterId,out var s))return;
        Require(OwnerSupported(state,p.CharacterId),"owner");
        foreach(var q in Receipts(p))
        foreach(var cast in s.Whole!.Casts)
        {
            Require(cast is not null&&cast.Intent is not null&&cast.Events is not null&&cast.Events.All(e=>e is not null),"cast_shape");
            bool before=q.PlayerRevision<=cast.Intent.PositionRevision;
            bool after=q.Request.ExpectedPlayerRevision>cast.Intent.PositionRevision;
            Require(before&&q.UnixMs<=cast.AcceptedMs||after&&cast.Status=="completed"&&
                q.UnixMs>=cast.CompletedMs&&cast.Events.All(e=>e.ServerTimeMs<=q.UnixMs&&e.PlayerRevision<=q.Request.ExpectedPlayerRevision),"cast_revision_time_order");
        }
        foreach(var lesson in new[]{s.OrdinaryTraining,s.SecondLesson?.Receipt}.OfType<StoredOrdinaryCombatLesson>())
        {
            bool finishBeforeLesson=false;
            foreach(var receipt in new[]{quest.Acceptance,quest.Completion}.OfType<StoredQuest283Receipt>())
            {
                var q=receipt.Data;
                bool questBefore=q.ActorRevision<=lesson.ExpectedActorRevision&&q.PlayerRevision<=lesson.ExpectedPlayerRevision;
                bool lessonBefore=q.Request.ExpectedActorRevision>lesson.ExpectedActorRevision&&q.Request.ExpectedPlayerRevision>lesson.ExpectedPlayerRevision;
                Require(questBefore&&q.UnixMs<=lesson.LearnedUnixMs||lessonBefore&&q.UnixMs>=lesson.LearnedUnixMs,"revision_time_order");
                if(q.Action=="finish")finishBeforeLesson=questBefore;
            }
            Require(lesson.SectAtLearning==(finishBeforeLesson?1:0)&&lesson.RouteAtLearning==0,"learning_faction_order");
            Require(ReplayExperience(p,checked(lesson.ExpectedPlayerRevision+1),p.Revision,lesson.ExperienceAtLearning)==p.Experience,"lesson_experience_tail");
            var accept=quest.Acceptance.Data;
            if(accept.PlayerRevision<=lesson.ExpectedPlayerRevision)
                Require(ReplayExperience(p,accept.PlayerRevision,lesson.ExpectedPlayerRevision,accept.ExperienceAfter)==lesson.ExperienceAtLearning,"lesson_experience_before");
        }
    }

    internal static long LatestQuestTime(StoredAdventurePlayer p) =>
        Math.Max(Math.Max(p.Quest283?.Acceptance.Data.UnixMs??0,p.Quest283?.Completion?.Data.UnixMs??0),
            Math.Max(Math.Max(p.Quest293?.Acceptance.Data.UnixMs??0,p.Quest293?.Completion?.Data.UnixMs??0),
                Math.Max(Math.Max(p.Quest294?.Acceptance.Data.UnixMs??0,p.Quest294?.Completion?.Data.UnixMs??0),Math.Max(p.Quest295?.Acceptance.Data.UnixMs??0,p.Quest295?.Completion?.Data.UnixMs??0))));

    internal static void RequireRetainedQuestPrefix(StoredAdventurePlayer current,StoredAdventurePlayer prefix,long prefixActorRevision,long learnedAt)
    {
        Quest293Transactions.Quest293History.RequireRetainedPrefix(current,prefix,prefixActorRevision,learnedAt);
        Quest294Transactions.Quest294History.RequireRetainedPrefix(current,prefix,prefixActorRevision,learnedAt);
        Quest295Transactions.Quest295History.RequireRetainedPrefix(current,prefix,prefixActorRevision,learnedAt);
        var old=prefix.Quest283;var now=current.Quest283;
        if(old is not null)
        {
            Require(now is not null&&old.Version==now.Version&&old.PolicyId==now.PolicyId&&old.SourcePrizeSha256==now.SourcePrizeSha256&&old.MainTaskSlB==now.MainTaskSlB,"prefix_owner");
            Require(Hash(old.Acceptance)==Hash(now!.Acceptance),"acceptance_prefix");
            if(old.Completion is not null)Require(now.Completion is not null&&Hash(old.Completion)==Hash(now.Completion),"completion_prefix");
        }
        if(now is null)return;
        foreach(var receipt in new[]{old is null?now.Acceptance:null,old?.Completion is null?now.Completion:null}.OfType<StoredQuest283Receipt>())
            Require(receipt.Data.Request.ExpectedPlayerRevision>prefix.Revision&&receipt.Data.Request.ExpectedActorRevision>prefixActorRevision&&receipt.Data.UnixMs>=learnedAt,"appended_after_lesson");
    }
    internal static long LatestCompatibleTime(OnlineState state,uint id) => Math.Max(
        FactionTravel.FactionTravelPolicy.Last(state.AdventurePlayers[id])?.Data.UnixMs??0,
        state.ActiveSkills.TryGetValue(id,out var s)?Math.Max(SecondCombatLessonPolicy.LatestRecordedTime(state.AdventurePlayers[id],s),s.SecondLesson?.Receipt.LearnedUnixMs??0):0);

    // GS36 captured an actual pre-learning EXP balance. Once283 is admitted, the
    // new acceptance may not introduce an unrelated EXP seed after that capture.
    // Skill learning itself is never an EXP source. Rabbit deaths are counted
    // once here, not both as impact receipts and as canonical death records.
    internal static void RequireExperienceFromPrefix(StoredAdventurePlayer p,StoredAdventurePlayer prefix)
    {
        if(p.Quest283 is null&&prefix.Quest283 is null)return;
        Require(ReplayExperience(p,prefix.Revision,p.Revision,prefix.Experience)==p.Experience,"prefix_experience_tail");
    }
    internal static void RequireUpgradeExperienceTail(StoredAdventurePlayer p,long afterRevision,long experience)
    {Require(ReplayExperience(p,afterRevision,p.Revision,experience)==p.Experience,"upgrade_experience_tail");}
    internal static long ExperienceFromPrefixAt(StoredAdventurePlayer p,StoredAdventurePlayer prefix,long revision)
    {Require(revision>=prefix.Revision&&revision<=p.Revision,"practice_experience_cut");return ReplayExperience(p,prefix.Revision,revision,prefix.Experience);}
    private static long ReplayExperience(StoredAdventurePlayer p,long afterRevision,long throughRevision,long experience)
    {
        List<(long Revision,long? Before,long? After,long Cost)> events=[];
        foreach(var h in OrdinaryPractice.OrdinaryPracticePolicy.Deaths(p))events.Add((checked(h.ExpectedPlayerRevision+1),h.ExperienceBefore,h.ExperienceAfter,0));
        if(p.Ordinary35Upgrade is{} upgrade)events.Add((checked(upgrade.ExpectedPlayerRevision+1),upgrade.ExperienceBefore,upgrade.ExperienceAfter,0));
        if(p.Ordinary36Upgrade is{} upgrade36)events.Add((checked(upgrade36.ExpectedPlayerRevision+1),upgrade36.ExperienceBefore,upgrade36.ExperienceAfter,0));
        foreach(var q in p.StarterTown?.Completions.Values.AsEnumerable()??[])events.Add((q.PlayerRevision,q.ExperienceBefore,q.ExperienceAfter,0));
        foreach(var q in p.NoviceHunting?.Completions.Values.AsEnumerable()??[])events.Add((q.Revision,q.ExpBefore,q.ExpAfter,0));
        foreach(var r in p.NoviceHunting?.Rabbits??[])if(r.DeathRevision>0)events.Add((r.DeathRevision,r.ExperienceBefore,r.ExperienceAfter,0));
        foreach(var g in p.OrdinaryGrowth?.Receipts??[])events.Add((checked(g.ExpectedPlayerRevision+1),null,null,g.Cost));
        foreach(var q in Receipts(p).Where(q=>q.ChangesExperience))events.Add((q.PlayerRevision,q.ExperienceBefore,q.ExperienceAfter,0));
        events=events.Where(x=>x.Revision>afterRevision&&x.Revision<=throughRevision).OrderBy(x=>x.Revision).ToList();
        Require(events.All(x=>x.Revision<=p.Revision)&&events.Select(x=>x.Revision).Distinct().Count()==events.Count,"prefix_experience_order");
        long exp=experience;
        var observed=p.Quest293?.Acceptance.Data;
        var checkpoint=new Quest293Transactions.Quest293BalanceCheckpoint(observed is null?null:(observed.PlayerRevision,observed.ExperienceBefore,observed.ExperienceAfter),afterRevision,throughRevision);
        var observed294=p.Quest294?.Acceptance.Data;
        var checkpoint294=new Quest294Transactions.Quest294BalanceCheckpoint(observed294 is null?null:(observed294.PlayerRevision,observed294.ExperienceBefore,observed294.ExperienceAfter),afterRevision,throughRevision);
        var observed295=p.Quest295?.Acceptance.Data;
        var checkpoint295=new Quest295Transactions.Quest295BalanceCheckpoint(observed295 is null?null:(observed295.PlayerRevision,observed295.ExperienceBefore,observed295.ExperienceAfter),afterRevision,throughRevision);
        foreach(var x in events)
        {
            checkpoint.Before(x.Revision,exp);
            checkpoint294.Before(x.Revision,exp);
            checkpoint295.Before(x.Revision,exp);
            if(x.Before is{} before){Require(before==exp,"prefix_experience_before");exp=x.After!.Value;}
            else {Require(exp>=x.Cost,"prefix_experience_cost");exp=checked(exp-x.Cost);}
            Require(exp is >=0 and <=StarterStory.StarterStoryPolicy.ExperienceCap,"prefix_experience_domain");
        }
        checkpoint.Complete(exp);
        checkpoint294.Complete(exp);
        checkpoint295.Complete(exp);
        return exp;
    }
    // Typed projection for ordering and replay only, never another task receipt.
    //293 acceptance contributes revisions but is not a fabricated zero-XP event.
    internal static IEnumerable<Quest293Transactions.QuestHistoryEvent> Receipts(StoredAdventurePlayer p) =>
        new[]{p.Quest283?.Acceptance,p.Quest283?.Completion}.OfType<StoredQuest283Receipt>()
            .Select(x=>new Quest293Transactions.QuestHistoryEvent(new(x.Data.Request.ExpectedActorRevision,x.Data.Request.ExpectedPlayerRevision),
                x.Data.ActorRevision,x.Data.PlayerRevision,x.Data.UnixMs,x.Data.ExperienceBefore,x.Data.ExperienceAfter,true))
            .Concat(Quest293Transactions.Quest293History.Events(p)).Concat(Quest294Transactions.Quest294History.Events(p)).Concat(Quest295Transactions.Quest295History.Events(p));
    private static string Hash<T>(T x)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(x,BusinessStore.Json));
    private static void Require([DoesNotReturnIf(false)] bool condition,string code){if(!condition)throw new InvalidDataException("quest283_skill_"+code);}
}

// Identity is needed in addition to values for the ordinary owner we promise to
// preserve. Anchors are short-lived, under the caller's one synchronous Host gate.
internal sealed class Quest283SkillIdentity
{
    private readonly object?[] held;
    internal Quest283SkillIdentity(OnlineState state,uint id)=>held=Observe(state,id);
    private static object?[] Observe(OnlineState state,uint id)
    {
        var s=state.ActiveSkills.GetValueOrDefault(id);var second=s?.SecondLesson;
        return [state.ActiveSkills,s,s?.Learned,s?.OrdinaryTraining,second,second?.Receipt,s?.Whole,s?.Whole?.Casts,s?.Whole?.TargetLifecycle,s?.Target,s?.Casts,s?.Events,
            second?.PrefixPlayer,second?.PrefixActor,second?.PrefixOwner,state.CombatSkills,state.CombatSkills.GetValueOrDefault(id)];
    }
    internal void RequireUnchanged(OnlineState state,uint id)
    {
        var now=Observe(state,id);
        if(held.Where((value,index)=>!ReferenceEquals(value,now[index])).Any())throw new InvalidOperationException("quest283_skill_identity_changed");
    }
}
