using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;
internal sealed record MobilePracticeWeituoLearningReceipt(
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
    internal const string WeituoPolicy="new-mobile-l2-practice-gs38-missile-lesson-v1";
    internal static string WeituoSourceSha256=>AdventureInitialPolicy.Digest(WeituoSource.SourcePins);
    internal static string WeituoProfileSha256=>AdventureInitialPolicy.Digest(ProfileSha256+":"+MobilePracticeMissileSource.WeituoProfileSha256+":"+WeituoMissileSource.BinarySha256+":weituo38;gas2;subModifiers0;sourceFrameClock;independentNEWselector-v1;NEWcooldown2000ms");
    private static void ValidateWeituoLearning(OnlineState s,uint id,StoredMobileMetric metric,StoredMobilePracticeSkill current,int lessonDepth)
    {
        if(current.WeituoLearning is not {} r)
        {
            if(current.WeituoSelectionSeed is not null)throw new InvalidDataException("mobile_practice_selector_unlearned");
            return;
        }
        if(current.WeituoSelectionSeed is null)throw new InvalidDataException("mobile_practice_selector_missing");
        var prefix=r.Prefix;
        if(r.Policy!=WeituoPolicy||r.CharacterId!=id||r.CharacterGeneration!=metric.CharacterGeneration||r.ActualLevel!=2||r.SkillId!=38||r.SkillLevel!=1||
            !ValidOperation(r.OperationId)||r.SourceSha256!=WeituoSourceSha256||r.ProfileSha256!=WeituoProfileSha256||
            r.LearnedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||prefix is null||prefix.WeituoLearning is not null||
            r.PrefixSha256!=PracticeHash(prefix)||prefix.Casts is null||prefix.Casts.Any(c=>c is null||c.RootSkill==38||c.Status=="pending")||
            current.Casts.Count<prefix.Casts.Count||(current.Supplies?.Count??0)<(prefix.Supplies?.Count??0))
            throw new InvalidDataException("mobile_practice_weituo_receipt");
        RequireSupplyContact(r.Contact);
        // Each prefix removes one optional lesson; the shared recursion bound is explicit.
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
            throw new InvalidDataException("mobile_practice_weituo_prefix");
    }
}
internal sealed partial class BusinessStore
{
    // Host must hold the actual accepted CombatWeituo/contact lease through wholecommit.
    // This only stages a private proposal; it never publishes or sends a success itself.
    internal MobilePracticeWeituoLearningReceipt StageMobilePracticeWeituoLearn(OnlineState next,uint id,int generation,
        string operationId,long now,MobilePracticeSupplyContact contact,uint selectionSeed)
    {
        var metric=RequireMobilePracticeProposal(next,id,generation,now);
        if(MobilePlayerDeathPolicy.IsDead(metric))throw new InvalidOperationException("mobile_practice_dead");
        var skill=metric.PracticeSkill??throw new InvalidOperationException("mobile_practice_not_learned");
        MobilePracticeSkillPolicy.Validate(next);MobilePracticeSkillPolicy.RequireSupplyContact(contact);
        if(skill.WeituoLearning is {} previous)
        {
            if(previous.OperationId!=operationId||previous.Contact!=contact)throw new InvalidOperationException("mobile_practice_weituo_already_learned");
            return previous;
        }
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId)||operationId==skill.Learning.OperationId||operationId==skill.WeituoLearning?.OperationId||operationId==skill.SecondLearning?.OperationId||
            skill.Casts.Any(c=>c.OperationId==operationId)||skill.Supplies?.Any(x=>x.OperationId==operationId)==true)
            throw new InvalidDataException("mobile_practice_weituo_operation");
        if(skill.Casts.LastOrDefault()?.Status=="pending")throw new InvalidOperationException("mobile_practice_pending");
        if(skill.SecondLearning is {} previousLesson&&now<previousLesson.LearnedMs||now<skill.Learning.LearnedMs||skill.Casts.Any(c=>now<c.CooldownUntilMs||c.Impacts.Any(i=>now<i.ResolvedMs)||c.MissileLedger?.Events.Any(e=>now<e.AcceptedMs)==true)||
            skill.Supplies?.Any(x=>now<x.AcceptedMs)==true)throw new InvalidOperationException("mobile_practice_cooldown_or_clock");
        MobilePracticeSkillPolicy.RequireNewLesson(skill,now,operationId);
        var prefix=JsonSerializer.Deserialize<StoredMobilePracticeSkill>(JsonSerializer.SerializeToUtf8Bytes(skill,BusinessStore.Json),BusinessStore.Json)
            ??throw new InvalidDataException("mobile_practice_weituo_prefix_copy");
        var receipt=new MobilePracticeWeituoLearningReceipt(MobilePracticeSkillPolicy.WeituoPolicy,id,generation,2,38,1,
            operationId,now,contact,selectionSeed,MobilePracticeSkillPolicy.WeituoSourceSha256,MobilePracticeSkillPolicy.WeituoProfileSha256,
            prefix,MobilePracticeSkillPolicy.PracticeHash(prefix));
        PutMobilePractice(next,id,metric,skill with{WeituoLearning=receipt,WeituoSelectionSeed=selectionSeed});
        return receipt;
    }
}

internal static partial class MobilePracticeSkillPolicy
{
    private static bool MissileLessonCovers(StoredMobilePracticeSkill owner,MobilePracticeRootReceipt cast) => RootSkill(cast) switch
    {
        38 => owner.WeituoLearning is {} r && cast.Sequence > r.Prefix.Casts.Count && cast.AcceptedMs >= r.LearnedMs,
        39 => owner.WenshuLearning is {} r && cast.Sequence > r.Prefix.Casts.Count && cast.AcceptedMs >= r.LearnedMs,
        41 => owner.DaxumiLearning is {} r && cast.Sequence > r.Prefix.Casts.Count && cast.AcceptedMs >= r.LearnedMs,
        _ => false
    };
}
