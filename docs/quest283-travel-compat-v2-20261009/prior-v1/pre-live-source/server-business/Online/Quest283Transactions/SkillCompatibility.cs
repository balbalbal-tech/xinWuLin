using System.Text.Json;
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
        OrdinaryCombatTrainingPolicy.IsProfileValid(s.Whole?.Profile)&&SecondCombatLessonPolicy.OwnershipValid(s));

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
        if(p.Quest283 is not{} quest||!state.ActiveSkills.TryGetValue(p.CharacterId,out var s))return;
        Require(OwnerSupported(state,p.CharacterId),"owner");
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
        }
    }

    internal static long LatestQuestTime(StoredAdventurePlayer p) =>
        Math.Max(p.Quest283?.Acceptance.Data.UnixMs??0,p.Quest283?.Completion?.Data.UnixMs??0);

    internal static void RequireRetainedQuestPrefix(StoredAdventurePlayer current,StoredAdventurePlayer prefix,long prefixActorRevision,long learnedAt)
    {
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
    internal static long LatestSkillTime(OnlineState state,uint id) => state.ActiveSkills.TryGetValue(id,out var s)?
        Math.Max(SecondCombatLessonPolicy.LatestRecordedTime(state.AdventurePlayers[id],s),s.SecondLesson?.Receipt.LearnedUnixMs??0):0;

    // GS36 captured an actual pre-learning EXP balance. Once283 is admitted, the
    // new acceptance may not introduce an unrelated EXP seed after that capture.
    // Skill learning itself is never an EXP source. Rabbit deaths are counted
    // once here, not both as impact receipts and as canonical death records.
    internal static void RequireExperienceFromPrefix(StoredAdventurePlayer p,StoredAdventurePlayer prefix)
    {
        if(p.Quest283 is null&&prefix.Quest283 is null)return;
        List<(long Revision,long? Before,long? After,long Cost)> events=[];
        foreach(var q in p.StarterTown?.Completions.Values.AsEnumerable()??[])events.Add((q.PlayerRevision,q.ExperienceBefore,q.ExperienceAfter,0));
        foreach(var q in p.NoviceHunting?.Completions.Values.AsEnumerable()??[])events.Add((q.Revision,q.ExpBefore,q.ExpAfter,0));
        foreach(var r in p.NoviceHunting?.Rabbits??[])if(r.DeathRevision>0)events.Add((r.DeathRevision,r.ExperienceBefore,r.ExperienceAfter,0));
        foreach(var g in p.OrdinaryGrowth?.Receipts??[])events.Add((checked(g.ExpectedPlayerRevision+1),null,null,g.Cost));
        foreach(var q in Receipts(p))events.Add((q.PlayerRevision,q.ExperienceBefore,q.ExperienceAfter,0));
        events=events.Where(x=>x.Revision>prefix.Revision).OrderBy(x=>x.Revision).ToList();
        Require(events.All(x=>x.Revision<=p.Revision)&&events.Select(x=>x.Revision).Distinct().Count()==events.Count,"prefix_experience_order");
        long exp=prefix.Experience;
        foreach(var x in events)
        {
            if(x.Before is{} before){Require(before==exp,"prefix_experience_before");exp=x.After!.Value;}
            else {Require(exp>=x.Cost,"prefix_experience_cost");exp=checked(exp-x.Cost);}
            Require(exp is >=0 and <=StarterStory.StarterStoryPolicy.ExperienceCap,"prefix_experience_domain");
        }
        Require(p.Experience==exp,"prefix_experience_tail");
    }
    internal static IEnumerable<Quest283ReceiptData> Receipts(StoredAdventurePlayer p) =>
        new[]{p.Quest283?.Acceptance,p.Quest283?.Completion}.OfType<StoredQuest283Receipt>().Select(x=>x.Data);
    private static string Hash<T>(T x)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(x,BusinessStore.Json));
    private static void Require(bool condition,string code){if(!condition)throw new InvalidDataException("quest283_skill_"+code);}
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
        return [state.ActiveSkills,s,s?.Learned,s?.OrdinaryTraining,second,s?.Whole,s?.Whole?.Casts,s?.Whole?.TargetLifecycle,s?.Target,
            second?.PrefixPlayer,second?.PrefixActor,second?.PrefixOwner,state.CombatSkills,state.CombatSkills.GetValueOrDefault(id)];
    }
    internal void RequireUnchanged(OnlineState state,uint id)
    {
        var now=Observe(state,id);
        if(held.Where((value,index)=>!ReferenceEquals(value,now[index])).Any())throw new InvalidOperationException("quest283_skill_identity_changed");
    }
}
