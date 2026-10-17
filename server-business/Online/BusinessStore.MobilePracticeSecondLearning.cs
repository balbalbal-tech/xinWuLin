using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;

namespace Jianxia2.BusinessHost;

// NEW explicit L2 second lesson. No273 receipt, native acquisition or refill is implied.
internal sealed record MobilePracticeSecondLearningReceipt(
    [property:JsonRequired] string Policy,
    [property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int CharacterGeneration,
    [property:JsonRequired] int ActualLevel,
    [property:JsonRequired] int SkillId,
    [property:JsonRequired] int SkillLevel,
    [property:JsonRequired] string OperationId,
    [property:JsonRequired] long LearnedMs,
    [property:JsonRequired] MobilePracticeSupplyContact Contact,
    [property:JsonRequired] string SourceSha256,
    [property:JsonRequired] string ProfileSha256,
    [property:JsonRequired] StoredMobilePracticeSkill Prefix,
    [property:JsonRequired] string PrefixSha256);

internal static partial class MobilePracticeSkillPolicy
{
    internal const string SecondPolicy="new-mobile-l2-practice-gs36-lesson-v1";
    internal static string SecondSourceSha256=>AdventureInitialPolicy.Digest(
        "gs"+JiayeSource.Commit+":36="+JiayeSource.RootBlob+";179="+JiayeSource.ChildBlob+";180="+JiayeSource.ReplacementBlob);
    internal static string SecondProfileSha256=>AdventureInitialPolicy.Digest(ProfileSha256+":"+JsonSerializer.Serialize(JiayeSource.Clock,BusinessStore.Json));
    internal static string PracticeHash<T>(T value)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(value,BusinessStore.Json));
    internal static int RootSkill(MobilePracticeRootReceipt root)=>root.RootSkill switch
    {null=>35,36=>36,46=>46,39=>39,38=>38,41=>41,_=>throw new InvalidDataException("mobile_practice_root_skill")};
    internal static bool OwnsRoot(StoredMobilePracticeSkill owner,int skill)=>skill==35||skill==36&&owner.SecondLearning is not null||skill==46&&owner.FuhuLearning is not null||skill==39&&owner.WenshuLearning is not null||skill==38&&owner.WeituoLearning is not null||skill==41&&owner.DaxumiLearning is not null;
    internal static int CooldownMs(int rootSkill)=>rootSkill switch
    {35=>2000,36=>JiayeSource.Clock.CooldownMs,46=>2000,39=>2000,38=>2000,41=>2000,_=>throw new InvalidDataException("mobile_practice_root_skill")};
    internal static int ImpactDelayMs(MobilePracticeRootReceipt root,int stage)
    {
        if(MobilePracticeMissileSource.IsMissileRoot(RootSkill(root)))throw new InvalidOperationException("missile_uses_source_frames");
        if(RootSkill(root)==46)return stage==0?633:throw new InvalidDataException("mobile_practice_stage");
        if(stage is <0 or >1)throw new InvalidDataException("mobile_practice_stage");
        return RootSkill(root)==35?(stage==0?400:900):(stage==0?JiayeSource.Clock.FirstImpactMs:JiayeSource.Clock.ChildOneMainMs);
    }
    private static void ValidateSecondLearning(OnlineState s,uint id,StoredMobileMetric metric,StoredMobilePracticeSkill current,int lessonDepth)
    {
        if(current.SecondLearning is not {} r)return;
        var prefix=r.Prefix;
        if(r.Policy!=SecondPolicy||r.CharacterId!=id||r.CharacterGeneration!=metric.CharacterGeneration||r.ActualLevel!=2||r.SkillId!=36||r.SkillLevel!=1||
            !ValidOperation(r.OperationId)||r.SourceSha256!=SecondSourceSha256||r.ProfileSha256!=SecondProfileSha256||
            r.LearnedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||prefix is null||prefix.SecondLearning is not null||
            r.PrefixSha256!=PracticeHash(prefix)||prefix.Casts is null||prefix.Casts.Any(c=>c is null||c.RootSkill==36||c.Status=="pending")||
            current.Casts.Count<prefix.Casts.Count||(current.Supplies?.Count??0)<(prefix.Supplies?.Count??0))
            throw new InvalidDataException("mobile_practice_second_receipt");
        RequireSupplyContact(r.Contact);
        // Each prefix removes its own lesson; cross-lesson nesting is bounded to two.
        ValidateSkill(s,id,metric,prefix,lessonDepth+1);
        RequireOtherLessonPrefix(current,prefix,r.LearnedMs,r.OperationId);
        if(r.OperationId==prefix.FuhuLearning?.OperationId||prefix.FuhuLearning is {} previousLesson&&(r.LearnedMs<previousLesson.LearnedMs||PracticeHash(current.FuhuLearning)!=PracticeHash(previousLesson))||r.OperationId==prefix.Learning.OperationId||prefix.Casts.Any(c=>c.OperationId==r.OperationId)||prefix.Supplies?.Any(x=>x.OperationId==r.OperationId)==true||
            r.LearnedMs<prefix.Learning.LearnedMs||prefix.Casts.Any(c=>r.LearnedMs<c.CooldownUntilMs||c.Impacts.Any(i=>r.LearnedMs<i.ResolvedMs)||c.MissileLedger?.Events.Any(e=>r.LearnedMs<e.AcceptedMs)==true)||
            prefix.Supplies?.Any(x=>r.LearnedMs<x.AcceptedMs)==true||
            current.Policy!=prefix.Policy||PracticeHash(current.Learning)!=PracticeHash(prefix.Learning)||
            PracticeHash(current.Casts.Take(prefix.Casts.Count).ToArray())!=PracticeHash(prefix.Casts.ToArray())||
            PracticeHash((current.Supplies??[]).Take(prefix.Supplies?.Count??0).ToArray())!=PracticeHash((prefix.Supplies??[]).ToArray())||
            current.Casts.Skip(prefix.Casts.Count).Any(c=>c.AcceptedMs<r.LearnedMs)||
            (current.Supplies??[]).Skip(prefix.Supplies?.Count??0).Any(x=>x.AcceptedMs<r.LearnedMs))
            throw new InvalidDataException("mobile_practice_second_prefix");
    }
}

internal sealed partial class BusinessStore
{
    // Host must hold the actual accepted CombatSecond/contact lease through wholecommit.
    // This only stages a private proposal; it never publishes or sends a success itself.
    internal MobilePracticeSecondLearningReceipt StageMobilePracticeSecondLearn(OnlineState next,uint id,int generation,
        string operationId,long now,MobilePracticeSupplyContact contact)
    {
        var metric=RequireMobilePracticeProposal(next,id,generation,now);
        if(MobilePlayerDeathPolicy.IsDead(metric))throw new InvalidOperationException("mobile_practice_dead");
        var skill=metric.PracticeSkill??throw new InvalidOperationException("mobile_practice_not_learned");
        MobilePracticeSkillPolicy.Validate(next);MobilePracticeSkillPolicy.RequireSupplyContact(contact);
        if(skill.SecondLearning is {} previous)
        {
            if(previous.OperationId!=operationId||previous.Contact!=contact)throw new InvalidOperationException("mobile_practice_second_already_learned");
            return previous;
        }
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId)||operationId==skill.Learning.OperationId||operationId==skill.WenshuLearning?.OperationId||operationId==skill.FuhuLearning?.OperationId||
            skill.Casts.Any(c=>c.OperationId==operationId)||skill.Supplies?.Any(x=>x.OperationId==operationId)==true)
            throw new InvalidDataException("mobile_practice_second_operation");
        if(skill.WenshuLearning is {} wenshu&&now<wenshu.LearnedMs)throw new InvalidOperationException("mobile_practice_lesson_clock");
        if(skill.Casts.LastOrDefault()?.Status=="pending")throw new InvalidOperationException("mobile_practice_pending");
        if(skill.FuhuLearning is {} previousLesson&&now<previousLesson.LearnedMs||now<skill.Learning.LearnedMs||skill.Casts.Any(c=>now<c.CooldownUntilMs||c.Impacts.Any(i=>now<i.ResolvedMs)||c.MissileLedger?.Events.Any(e=>now<e.AcceptedMs)==true)||
            skill.Supplies?.Any(x=>now<x.AcceptedMs)==true)throw new InvalidOperationException("mobile_practice_cooldown_or_clock");
        MobilePracticeSkillPolicy.RequireNewLesson(skill,now,operationId);
        var prefix=JsonSerializer.Deserialize<StoredMobilePracticeSkill>(JsonSerializer.SerializeToUtf8Bytes(skill,BusinessStore.Json),BusinessStore.Json)
            ??throw new InvalidDataException("mobile_practice_second_prefix_copy");
        var receipt=new MobilePracticeSecondLearningReceipt(MobilePracticeSkillPolicy.SecondPolicy,id,generation,2,36,1,
            operationId,now,contact,MobilePracticeSkillPolicy.SecondSourceSha256,MobilePracticeSkillPolicy.SecondProfileSha256,
            prefix,MobilePracticeSkillPolicy.PracticeHash(prefix));
        PutMobilePractice(next,id,metric,skill with{SecondLearning=receipt});
        return receipt;
    }
}
