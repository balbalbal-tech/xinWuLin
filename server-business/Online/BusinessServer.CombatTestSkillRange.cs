using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool _combatTestSkillRangeEnabled;
    private CombatTestCombatRules? _combatTestSkillRangeRules;
    private void SendCombatTestSkillRangeFailure(Peer peer,string id,string code) =>
        Send(peer,CombatTestSkillRangeOp.Reply,new CombatTestSkillRangeReply {
            RequestId=CombatTestSkillSyncCodec.IsSession(id)?id:"",Code=code,Accepted=false,Saved=false });
    private void HandleCombatTestSkillRange(Peer peer,Packet packet,string requestId)
    {
        if(!_combatTestSkillRangeEnabled || _combatTestSkillRangeRules is not {} rules)
        { SendCombatTestSkillRangeFailure(peer,requestId,"combat_test_range_disabled");return; }
        var q=Read<CombatTestSkillRangeRequest>(packet);
        if(!CombatTestSkillRangeContract.ValidRequest(q) || q.RequestId!=requestId || q.CatalogSha256!=CombatTestCatalog.Sha256 || q.RulesSha256!=rules.Sha256)
        { SendCombatTestSkillRangeFailure(peer,requestId,"combat_test_range_request_invalid");return; }
        var caller=CombatTestCallerFor(peer);
        if(caller is null || q.CharacterId!=caller.CharacterId || q.Generation!=caller.Generation ||
            !AuthorizeCombatTestSkillPublication(peer,caller) || !CombatTestSkillsDetached(peer,caller) || peer.SkillSync is not {} stream)
        { SendCombatTestSkillRangeFailure(peer,requestId,"combat_test_range_owner_required");return; }
        // Do not create, advance or negotiate a skill stream on this read route.
        var skills=_combatTest!.ViewSkills(caller);
        if(skills is null || stream.Session!=q.SkillSession || stream.Revision!=q.Revision || stream.Hash!=q.ContentSha256 ||
            CombatTestSkillSyncCodec.Hash(CombatTestSkillSyncCodec.Encode(skills))!=stream.Hash)
        { SendCombatTestSkillRangeFailure(peer,requestId,"combat_test_range_stream_stale");return; }
        var learned=skills.SingleOrDefault(s=>s.SkillId==q.SkillId);
        if(learned is null || !learned.Executable || q.Level>learned.Level ||
            !CombatTestCatalog.TryGet(q.SkillId,out var skill) || !CombatTestCombatService.Executable(skill))
        { SendCombatTestSkillRangeFailure(peer,requestId,"combat_test_range_skill_unavailable");return; }
        var reply=new CombatTestSkillRangeReply { RequestId=requestId,Accepted=true,Saved=true,
            CharacterId=caller.CharacterId,Generation=caller.Generation,SkillSession=stream.Session,Revision=stream.Revision,
            ContentSha256=stream.Hash,CatalogSha256=CombatTestCatalog.Sha256,SkillId=q.SkillId,Level=q.Level,
            RulesSha256=rules.Sha256,TargetRange=rules.TargetRangeLimit(skill.UseRange) };
        // The ordinary actor/ticket/selection-bound writer performs its own final write check.
        if(!AuthorizeCombatTestSkillPublication(peer,caller) || !ReferenceEquals(peer.SkillSync,stream) ||
            !CombatTestSkillRangeContract.Matches(q,reply))return;
        Send(peer,CombatTestSkillRangeOp.Reply,reply);
    }
}
