using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool TryReplayPractice(Peer peer,StarterStoryCaller caller,ushort op,string requestId,NoviceHuntingAttackRequest command)
    {
        if(op is not (OrdinaryPracticeOp.Begin or NoviceHuntingOp.Attack or OrdinaryPracticeOp.ClaimGrant))return false;
        var p=_store.State.AdventurePlayers[caller.CharacterId];if(p.OrdinaryPractice is not{} history)return false;
        string hash=OrdinaryPracticePolicy.CommandHash(command.Session,command.ExpectedRevision,command.TargetId,command.TargetGeneration,command.Version);
        if(history.Grant is{} grant&&(op==OrdinaryPracticeOp.ClaimGrant||grant.RequestId==requestId))
        {
            bool exact=op==OrdinaryPracticeOp.ClaimGrant&&grant.RequestId==requestId&&grant.RequestSha256==hash;
            SendNoviceHuntingReply(peer,op,requestId,exact,exact?"practice_grant_replayed":"practice_grant_already_claimed",caller);return true;
        }
        foreach(var r in history.Rounds)
        {
            if(r.RequestId==requestId)
            {bool exact=op==OrdinaryPracticeOp.Begin&&r.RequestSha256==hash;
             SendNoviceHuntingReply(peer,op,requestId,exact,exact?"":"ordinary_practice_request_conflict",caller);return true;}
            foreach(var h in r.SkillTimeline?.Impacts??[])if(h.BasicSource is not null&&h.RequestId==requestId)
            {bool exact=op==NoviceHuntingOp.Attack&&h.RequestSha256==hash;
             SendNoviceHuntingReply(peer,op,requestId,exact,exact?"":"ordinary_practice_request_conflict",caller);return true;}
            foreach(var h in r.Hits)if(h.RequestId==requestId)
            {bool exact=op==NoviceHuntingOp.Attack&&h.RequestSha256==hash;
             SendNoviceHuntingReply(peer,op,requestId,exact,exact?"":"ordinary_practice_request_conflict",caller);return true;}
        }
        return false;
    }
}
