using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW finite QA wire boundary, never a client-side implementation of GS skill logic.
internal static class CombatSkillEnvelope
{
    internal static bool Command(ushort op) => op is CombatSkillOp.LearnOrUpgrade or CombatSkillOp.Remove or CombatSkillOp.Suspend or CombatSkillOp.Resume;
    private static bool Text(string? s, int maximum=512) => s is not null && s.Length <= maximum;
    private static bool StateShape(JsonElement s)
    {
        string[] names = ["version","requestId","characterId","generation","revision","playerRevision","enabled","isolatedQaProfile","contactAuthority","provenance","saved","code","sharedFrame","hp","maxHp","experience","cash","sect","route","playerLevel","learned","passiveActive","effectsEnabled","pointContribution","percentContribution","lastHealFrame","lastHealBefore","lastHealAfter","quote"];
        if (s.ValueKind != JsonValueKind.Object) return false;
        if (s.TryGetProperty("globalRandomSeed", out _)) names = [..names,"globalRandomSeed"];
        if (!AdventureEnvelope.Object(s,names)) return false;
        var learned=s.GetProperty("learned"); var q=s.GetProperty("quote");
        return learned.ValueKind==JsonValueKind.Array && learned.GetArrayLength()<=32 && learned.EnumerateArray().All(x=>AdventureEnvelope.Object(x,"id","baseLevel","effectiveLevel")) &&
            (q.ValueKind==JsonValueKind.Null || AdventureEnvelope.Object(q,"nextLevel","requiredPlayerLevel","experienceCost","cashCost","displayReputation","reputationEnforced","canLearn","code"));
    }
    internal static bool Valid(CombatSkillState s) => s.Version==1 && Text(s.RequestId,128) && s.CharacterId>0 && s.Generation>0 && s.Revision>=0 && s.PlayerRevision>=0 &&
        Text(s.ContactAuthority) && Text(s.Provenance,2048) && Text(s.Code) && s.SharedFrame>=0 && s.Hp>=0 && s.MaxHp>=s.Hp && s.Experience>=0 && s.Cash is null or >=0 &&
        s.PlayerLevel>=0 && s.Learned is {Count:<=32} && s.Learned.All(x=>x is not null && x.Id>0 && x.BaseLevel is >=0 and <=255 && x.EffectiveLevel is >=0 and <=255) &&
        s.Learned.Select(x=>x.Id).Distinct().Count()==s.Learned.Count && s.LastHealFrame>=0 && s.LastHealFrame<=s.SharedFrame && s.LastHealBefore>=0 && s.LastHealAfter>=0 &&
        (!s.Enabled || s.IsolatedQaProfile && s.Revision>0 && s.PlayerRevision>0 && s.MaxHp>0 && s.ContactAuthority=="new-isolated-qa-contact-no-original-npc-placement") &&
        (s.IsolatedQaProfile || s.GlobalRandomSeed==0) &&
        (s.Quote is not { } q || q.NextLevel is >=0 and <=8 && (q.NextLevel!=0 || !q.CanLearn && q.ExperienceCost==0 && q.CashCost==0) && q.RequiredPlayerLevel>=0 && q.ExperienceCost>=0 && q.CashCost>=0 && q.DisplayReputation>=0 && Text(q.Code));
    internal static bool TryState(Packet packet,out CombatSkillState state)
    {
        state=null!;
        if(packet.Opcode is not (CombatSkillOp.State or CombatSkillOp.Changed))return false;
        try { using var doc=JsonDocument.Parse(packet.Payload); if(!StateShape(doc.RootElement))return false; var s=packet.Json<CombatSkillState>();if(!Valid(s))return false;state=s;return true; }
        catch(Exception e) when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
    }
    internal static bool TryReply(Packet packet,out CombatSkillReply reply)
    {
        reply=null!;if(packet.Opcode!=CombatSkillOp.Reply)return false;
        try
        {
            using var doc=JsonDocument.Parse(packet.Payload);var root=doc.RootElement;
            if(!AdventureEnvelope.Object(root,"version","requestId","requestOpcode","accepted","saved","code","state","effects"))return false;
            var state=root.GetProperty("state");var effects=root.GetProperty("effects");
            if(state.ValueKind!=JsonValueKind.Null&&!StateShape(state) || effects.ValueKind!=JsonValueKind.Array || effects.GetArrayLength()>32 ||
                !effects.EnumerateArray().All(e=>AdventureEnvelope.Object(e,"kind","before","after","detail")))return false;
            var r=packet.Json<CombatSkillReply>();
            if(r.Version!=1 || !Text(r.RequestId,128) || r.RequestId.Length==0 || !Command(r.RequestOpcode) || !Text(r.Code) ||
                r.State is { } s && (!Valid(s)||s.RequestId.Length!=0) || r.Accepted && r.State is null || r.Effects is null ||
                r.Effects.Any(e=>e is null || !Text(e.Kind,128) || e.Kind.Length==0 || !Text(e.Detail,2048)))return false;
            reply=r;return true;
        }
        catch(Exception e) when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
    }
    // SharedFrame can advance without an owner mutation. Mutable owner fields
    // cannot change on an equal revision, even when the server clock advances.
    internal static bool Follows(CombatSkillState s,CombatSkillState? previous,uint owner,int generation)
    {
        if(s.CharacterId!=owner || s.Generation!=generation)return false;
        if(previous is null)return true;
        if(s.Revision<previous.Revision || s.PlayerRevision<previous.PlayerRevision || s.SharedFrame<previous.SharedFrame)return false;
        if(s.Revision!=previous.Revision)return true;
        if(s.PassiveActive!=previous.PassiveActive || s.EffectsEnabled!=previous.EffectsEnabled || s.PointContribution!=previous.PointContribution || s.PercentContribution!=previous.PercentContribution ||
            s.LastHealFrame!=previous.LastHealFrame || s.LastHealBefore!=previous.LastHealBefore || s.LastHealAfter!=previous.LastHealAfter || !s.Learned.SequenceEqual(previous.Learned))return false;
        if(s.PlayerRevision>previous.PlayerRevision)return true; // Story/equipment own the shared player revision.
        return s.Hp==previous.Hp && s.MaxHp==previous.MaxHp && s.Experience==previous.Experience && s.Cash==previous.Cash && s.PlayerLevel==previous.PlayerLevel && s.Sect==previous.Sect && s.Route==previous.Route;
    }
}
