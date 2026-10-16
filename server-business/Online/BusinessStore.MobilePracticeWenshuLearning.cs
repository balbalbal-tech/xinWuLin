using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;
internal static partial class MobilePracticeSkillPolicy
{
    internal const string WenshuPolicy="new-mobile-l2-practice-gs39-missile-lesson-v1";
    internal static string WenshuSourceSha256=>AdventureInitialPolicy.Digest("gs5988037:39=ec51f078563d9cd891a73d6aea9d664ee093d5bd;184=0ad3ed79ca1490a3014257062d54c3512fb9280e;185=f8425b2d41303bb55d4126482db38808821dea18");
    internal static string WenshuProfileSha256=>AdventureInitialPolicy.Digest(ProfileSha256+":"+MobileWenshuCollision.ProfileSha256+":"+MobileWenshuCollision.SourceSha256+":wenshu39;gas2;subModifiers0;sourceFrameClock;independentNEWselector-v1;NEWcooldown2000ms");
    private static void ValidateWenshuLearning(OnlineState s,uint id,StoredMobileMetric metric,StoredMobilePracticeSkill current,int lessonDepth)
    {
        if(current.WenshuLearning is not {} r)
        {
            if(current.SelectionSeed is not null)throw new InvalidDataException("mobile_practice_selector_unlearned");
            return;
        }
        if(current.SelectionSeed is null)throw new InvalidDataException("mobile_practice_selector_missing");
        var prefix=r.Prefix;
        if(r.Policy!=WenshuPolicy||r.CharacterId!=id||r.CharacterGeneration!=metric.CharacterGeneration||r.ActualLevel!=2||r.SkillId!=39||r.SkillLevel!=1||
            !ValidOperation(r.OperationId)||r.SourceSha256!=WenshuSourceSha256||r.ProfileSha256!=WenshuProfileSha256||
            r.LearnedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||prefix is null||prefix.WenshuLearning is not null||
            r.PrefixSha256!=PracticeHash(prefix)||prefix.Casts is null||prefix.Casts.Any(c=>c is null||c.RootSkill==39||c.Status=="pending")||
            current.Casts.Count<prefix.Casts.Count||(current.Supplies?.Count??0)<(prefix.Supplies?.Count??0))
            throw new InvalidDataException("mobile_practice_wenshu_receipt");
        RequireSupplyContact(r.Contact);
        // Each prefix removes its own lesson; cross-lesson nesting is bounded to two.
        ValidateSkill(s,id,metric,prefix,lessonDepth+1);
        RequireOtherLessonPrefix(current,prefix,r.LearnedMs,r.OperationId);
        if(r.OperationId==prefix.SecondLearning?.OperationId||prefix.SecondLearning is {} previousLesson&&(r.LearnedMs<previousLesson.LearnedMs||PracticeHash(current.SecondLearning)!=PracticeHash(previousLesson))||r.OperationId==prefix.Learning.OperationId||prefix.Casts.Any(c=>c.OperationId==r.OperationId)||prefix.Supplies?.Any(x=>x.OperationId==r.OperationId)==true||
            r.LearnedMs<prefix.Learning.LearnedMs||prefix.Casts.Any(c=>r.LearnedMs<c.CooldownUntilMs||c.Impacts.Any(i=>r.LearnedMs<i.ResolvedMs)||c.MissileLedger?.Events.Any(e=>r.LearnedMs<e.AcceptedMs)==true)||
            prefix.Supplies?.Any(x=>r.LearnedMs<x.AcceptedMs)==true||
            current.Policy!=prefix.Policy||PracticeHash(current.Learning)!=PracticeHash(prefix.Learning)||
            PracticeHash(current.Casts.Take(prefix.Casts.Count).ToArray())!=PracticeHash(prefix.Casts.ToArray())||
            PracticeHash((current.Supplies??[]).Take(prefix.Supplies?.Count??0).ToArray())!=PracticeHash((prefix.Supplies??[]).ToArray())||
            current.Casts.Skip(prefix.Casts.Count).Any(c=>c.AcceptedMs<r.LearnedMs)||
            (current.Supplies??[]).Skip(prefix.Supplies?.Count??0).Any(x=>x.AcceptedMs<r.LearnedMs))
            throw new InvalidDataException("mobile_practice_wenshu_prefix");
    }
}
internal sealed partial class BusinessStore
{
    // Host must hold the actual accepted CombatWenshu/contact lease through wholecommit.
    // This only stages a private proposal; it never publishes or sends a success itself.
    internal MobilePracticeWenshuLearningReceipt StageMobilePracticeWenshuLearn(OnlineState next,uint id,int generation,
        string operationId,long now,MobilePracticeSupplyContact contact,uint selectionSeed)
    {
        var metric=RequireMobilePracticeProposal(next,id,generation,now);
        if(MobilePlayerDeathPolicy.IsDead(metric))throw new InvalidOperationException("mobile_practice_dead");
        var skill=metric.PracticeSkill??throw new InvalidOperationException("mobile_practice_not_learned");
        MobilePracticeSkillPolicy.Validate(next);MobilePracticeSkillPolicy.RequireSupplyContact(contact);
        if(skill.WenshuLearning is {} previous)
        {
            if(previous.OperationId!=operationId||previous.Contact!=contact)throw new InvalidOperationException("mobile_practice_wenshu_already_learned");
            return previous;
        }
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId)||operationId==skill.Learning.OperationId||operationId==skill.WenshuLearning?.OperationId||operationId==skill.SecondLearning?.OperationId||
            skill.Casts.Any(c=>c.OperationId==operationId)||skill.Supplies?.Any(x=>x.OperationId==operationId)==true)
            throw new InvalidDataException("mobile_practice_wenshu_operation");
        if(skill.Casts.LastOrDefault()?.Status=="pending")throw new InvalidOperationException("mobile_practice_pending");
        if(skill.SecondLearning is {} previousLesson&&now<previousLesson.LearnedMs||now<skill.Learning.LearnedMs||skill.Casts.Any(c=>now<c.CooldownUntilMs||c.Impacts.Any(i=>now<i.ResolvedMs)||c.MissileLedger?.Events.Any(e=>now<e.AcceptedMs)==true)||
            skill.Supplies?.Any(x=>now<x.AcceptedMs)==true)throw new InvalidOperationException("mobile_practice_cooldown_or_clock");
        MobilePracticeSkillPolicy.RequireNewLesson(skill,now,operationId);
        var prefix=JsonSerializer.Deserialize<StoredMobilePracticeSkill>(JsonSerializer.SerializeToUtf8Bytes(skill,BusinessStore.Json),BusinessStore.Json)
            ??throw new InvalidDataException("mobile_practice_wenshu_prefix_copy");
        var receipt=new MobilePracticeWenshuLearningReceipt(MobilePracticeSkillPolicy.WenshuPolicy,id,generation,2,39,1,
            operationId,now,contact,selectionSeed,MobilePracticeSkillPolicy.WenshuSourceSha256,MobilePracticeSkillPolicy.WenshuProfileSha256,
            prefix,MobilePracticeSkillPolicy.PracticeHash(prefix));
        PutMobilePractice(next,id,metric,skill with{WenshuLearning=receipt,SelectionSeed=selectionSeed});
        return receipt;
    }
}
