using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Independent read-only cache; never owns a cast/skill-sync pending slot or sequence.
internal sealed class CombatTestSkillRangeCache
{
    internal sealed record Scope(string Owner, uint CharacterId, int Generation, string Session, long Revision, string Hash, string Catalog, string Rules);
    internal sealed record Entry(double? Range, string Code);
    private readonly Dictionary<(int Id,int Level),Entry> entries = [];
    private Scope? scope;
    internal CombatTestSkillRangeRequest? Pending { get; private set; }
    private long sent;
    internal void SetScope(Scope? current)
    { if (scope == current) return; scope = current; Pending = null; entries.Clear(); }
    internal bool CanQuery(int id,int level) => scope is not null && Pending is null && entries.Count < 64 && !entries.ContainsKey((id,level));
    internal Entry? Read(int id,int level) => entries.GetValueOrDefault((id,level));
    internal CombatTestSkillRangeRequest? Begin(int id,int level,long now)
    {
        if (!CanQuery(id,level) || scope is not {} s || now < 0) return null;
        var q = new CombatTestSkillRangeRequest { RequestId=Guid.NewGuid().ToString("N"),CharacterId=s.CharacterId,Generation=s.Generation,
            SkillSession=s.Session,Revision=s.Revision,ContentSha256=s.Hash,CatalogSha256=s.Catalog,RulesSha256=s.Rules,SkillId=id,Level=level };
        if (!CombatTestSkillRangeContract.ValidRequest(q)) return null;
        entries[(id,level)] = new(null,"waiting"); sent=now; Pending=q; return q;
    }
    internal void Fail(string code)
    { if(Pending is {} q)entries[(q.SkillId,q.Level)]=new(null,code);Pending=null; }
    internal void Tick(long now)
    { if(Pending is not null && (now<sent || now-sent>=5000))Fail("timeout"); }
    internal bool Observe(CombatTestSkillRangeReply reply)
    {
        if(Pending is not {} q || reply.RequestId!=q.RequestId)return false;
        if(CombatTestSkillRangeContract.Matches(q,reply))entries[(q.SkillId,q.Level)]=new(reply.TargetRange,"");
        else entries[(q.SkillId,q.Level)]=new(null,reply.Version==1 && reply.RequestOpcode==CombatTestSkillRangeOp.Query && !reply.Accepted ? "unavailable" : "invalid_reply");
        Pending=null;return true;
    }
}
