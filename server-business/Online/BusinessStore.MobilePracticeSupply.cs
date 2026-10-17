using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost;

// Explicit NEW practice-only refill. This is not an original MP/AP/Gas supply API.
internal sealed record MobilePracticeSupplyContact(
    [property:JsonRequired] string SessionEpoch,
    [property:JsonRequired] uint TargetUid,
    [property:JsonRequired] long CreationGeneration);
internal sealed record MobilePracticeSupplyReceipt(
    [property:JsonRequired] long Sequence,
    [property:JsonRequired] string OperationId,
    [property:JsonRequired] long AcceptedMs,
    [property:JsonRequired] long AfterCastSequence,
    [property:JsonRequired] MobilePracticeSupplyContact Contact,
    [property:JsonRequired] int GasBefore,
    [property:JsonRequired] int GasAdded,
    [property:JsonRequired] int GasAfter);

internal static partial class MobilePracticeSkillPolicy
{
    internal static void RequireSupplyContact(MobilePracticeSupplyContact contact)
    {
        if(contact is null||!ValidOperation(contact.SessionEpoch)||contact.TargetUid!=24849||contact.CreationGeneration<=0)
            throw new InvalidDataException("mobile_practice_supply_contact");
    }
}

internal sealed partial class BusinessStore
{
    // Caller proves actual contact/idle/token and keeps its captured lease and
    // contact validator through the existing whole-snapshot commit boundary.
    internal MobilePracticeSupplyReceipt StageMobilePracticeSupply(OnlineState next,uint id,int generation,
        string operationId,long now,MobilePracticeSupplyContact contact)
    {
        var metric=RequireMobilePracticeProposal(next,id,generation,now);
        var skill=metric.PracticeSkill??throw new InvalidOperationException("mobile_practice_not_learned");
        MobilePracticeSkillPolicy.Validate(next);
        MobilePracticeSkillPolicy.RequireSupplyContact(contact);
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId)||skill.Learning.OperationId==operationId||skill.SecondLearning?.OperationId==operationId||skill.FuhuLearning?.OperationId==operationId||skill.WenshuLearning?.OperationId==operationId||skill.WeituoLearning?.OperationId==operationId||skill.DaxumiLearning?.OperationId==operationId||
            skill.Casts.Any(c=>c.OperationId==operationId))throw new InvalidDataException("mobile_practice_supply_operation");
        if(skill.Supplies?.FirstOrDefault(r=>r.OperationId==operationId) is {} previous)
        {
            if(previous.Contact!=contact)throw new InvalidOperationException("mobile_practice_supply_replay_conflict");
            return previous;
        }
        var last=skill.Casts.LastOrDefault();
        if(last?.Status=="pending")throw new InvalidOperationException("mobile_practice_pending");
        if(skill.DaxumiLearning is {} daxumi&&now<daxumi.LearnedMs||skill.WeituoLearning is {} weituo&&now<weituo.LearnedMs||skill.WenshuLearning is {} wenshu&&now<wenshu.LearnedMs||now<skill.Learning.LearnedMs||skill.FuhuLearning is {} fuhu&&now<fuhu.LearnedMs||skill.SecondLearning is {} second&&now<second.LearnedMs||skill.Supplies?.Any(r=>now<r.AcceptedMs)==true||
            last is not null&&(now<last.CooldownUntilMs||last.Impacts.Any(i=>now<i.ResolvedMs)||last.MissileLedger?.Events.Any(e=>now<e.AcceptedMs)==true))
            throw new InvalidOperationException("mobile_practice_cooldown_or_clock");
        if(skill.Gas>=10)throw new InvalidOperationException("mobile_practice_gas_full");
        if(last is null||skill.Casts.Count>=32||(skill.Supplies?.Count??0)>=31)
            throw new InvalidOperationException("mobile_practice_history_capacity");
        var receipt=new MobilePracticeSupplyReceipt((skill.Supplies?.Count??0)+1L,operationId,now,last.Sequence,contact,
            skill.Gas,10-skill.Gas,10);
        PutMobilePractice(next,id,metric,skill with{Gas=10,Supplies=(skill.Supplies??[]).Append(receipt).ToArray()});
        return receipt;
    }
}
