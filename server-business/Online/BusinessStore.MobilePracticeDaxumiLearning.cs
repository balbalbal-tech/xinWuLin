using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;
internal sealed record MobilePracticeDaxumiLearningReceipt(
 [property:JsonRequired] string Policy,[property:JsonRequired] uint CharacterId,
 [property:JsonRequired] int CharacterGeneration,[property:JsonRequired] int ActualLevel,
 [property:JsonRequired] int SkillId,[property:JsonRequired] int SkillLevel,
 [property:JsonRequired] string OperationId,[property:JsonRequired] long LearnedMs,
 [property:JsonRequired] MobilePracticeSupplyContact Contact,
 [property:JsonRequired] uint SelectionSeed,[property:JsonRequired] string SourceSha256,
 [property:JsonRequired] string ProfileSha256,[property:JsonRequired] StoredMobilePracticeSkill Prefix,
 [property:JsonRequired] string PrefixSha256);

internal static partial class MobilePracticeSkillPolicy
{
    internal const string DaxumiPolicy="new-mobile-l2-practice-gs41-missile-lesson-v1";
    internal static string DaxumiSourceSha256=>AdventureInitialPolicy.Digest(DaxumiSource.SourcePins);
    internal static string DaxumiProfileSha256=>AdventureInitialPolicy.Digest(ProfileSha256+":"+MobilePracticeMissileSource.DaxumiProfileSha256+":"+DaxumiMissileSource.BinarySha256+":daxumi41;gas2;subModifiers0;sourceFrameClock;independentNEWselector-v1;NEWcooldown2000ms");
    private static void ValidateDaxumiLearning(OnlineState s,uint id,StoredMobileMetric metric,StoredMobilePracticeSkill current,int lessonDepth)
    {
        if(current.DaxumiLearning is not {} r)
        {
            if(current.DaxumiSelectionSeed is not null)throw new InvalidDataException("mobile_practice_selector_unlearned");
            return;
        }
        if(current.DaxumiSelectionSeed is null)throw new InvalidDataException("mobile_practice_selector_missing");
        var prefix=r.Prefix;
        if(r.Policy!=DaxumiPolicy||r.CharacterId!=id||r.CharacterGeneration!=metric.CharacterGeneration||r.ActualLevel!=2||r.SkillId!=41||r.SkillLevel!=1||
            !ValidOperation(r.OperationId)||r.SourceSha256!=DaxumiSourceSha256||r.ProfileSha256!=DaxumiProfileSha256||
            r.LearnedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||prefix is null||prefix.DaxumiLearning is not null||prefix.WeituoLearning is null||
            r.PrefixSha256!=PracticeHash(prefix)||prefix.Casts is null||prefix.Casts.Any(c=>c is null||c.RootSkill==41||c.Status=="pending")||
            current.Casts.Count<prefix.Casts.Count||(current.Supplies?.Count??0)<(prefix.Supplies?.Count??0))
            throw new InvalidDataException("mobile_practice_daxumi_receipt");
        RequireSupplyContact(r.Contact);
        // Each prefix removes one optional lesson; all five optional lessons are bounded.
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
            throw new InvalidDataException("mobile_practice_daxumi_prefix");
    }
}
internal sealed partial class BusinessStore
{
    // Host must hold the actual accepted CombatDaxumi/contact lease through wholecommit.
    // This only stages a private proposal; it never publishes or sends a success itself.
    internal MobilePracticeDaxumiLearningReceipt StageMobilePracticeDaxumiLearn(OnlineState next,uint id,int generation,
        string operationId,long now,MobilePracticeSupplyContact contact,uint selectionSeed)
    {
        var metric=RequireMobilePracticeProposal(next,id,generation,now);
        if(MobilePlayerDeathPolicy.IsDead(metric))throw new InvalidOperationException("mobile_practice_dead");
        var skill=metric.PracticeSkill??throw new InvalidOperationException("mobile_practice_not_learned");
        if(skill.WeituoLearning is null)throw new InvalidOperationException("mobile_practice_daxumi_requires_weituo_learning");
        MobilePracticeSkillPolicy.Validate(next);MobilePracticeSkillPolicy.RequireSupplyContact(contact);
        if(skill.DaxumiLearning is {} previous)
        {
            if(previous.OperationId!=operationId||previous.Contact!=contact)throw new InvalidOperationException("mobile_practice_daxumi_already_learned");
            return previous;
        }
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId)||operationId==skill.Learning.OperationId||operationId==skill.DaxumiLearning?.OperationId||operationId==skill.SecondLearning?.OperationId||
            skill.Casts.Any(c=>c.OperationId==operationId)||skill.Supplies?.Any(x=>x.OperationId==operationId)==true)
            throw new InvalidDataException("mobile_practice_daxumi_operation");
        if(skill.Casts.LastOrDefault()?.Status=="pending")throw new InvalidOperationException("mobile_practice_pending");
        if(skill.SecondLearning is {} previousLesson&&now<previousLesson.LearnedMs||now<skill.Learning.LearnedMs||skill.Casts.Any(c=>now<c.CooldownUntilMs||c.Impacts.Any(i=>now<i.ResolvedMs)||c.MissileLedger?.Events.Any(e=>now<e.AcceptedMs)==true)||
            skill.Supplies?.Any(x=>now<x.AcceptedMs)==true)throw new InvalidOperationException("mobile_practice_cooldown_or_clock");
        MobilePracticeSkillPolicy.RequireNewLesson(skill,now,operationId);
        var prefix=JsonSerializer.Deserialize<StoredMobilePracticeSkill>(JsonSerializer.SerializeToUtf8Bytes(skill,BusinessStore.Json),BusinessStore.Json)
            ??throw new InvalidDataException("mobile_practice_daxumi_prefix_copy");
        var receipt=new MobilePracticeDaxumiLearningReceipt(MobilePracticeSkillPolicy.DaxumiPolicy,id,generation,2,41,1,
            operationId,now,contact,selectionSeed,MobilePracticeSkillPolicy.DaxumiSourceSha256,MobilePracticeSkillPolicy.DaxumiProfileSha256,
            prefix,MobilePracticeSkillPolicy.PracticeHash(prefix));
        PutMobilePractice(next,id,metric,skill with{DaxumiLearning=receipt,DaxumiSelectionSeed=selectionSeed});
        return receipt;
    }
}
