using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Finite NEW quest273 adapter. Every HP/credit fact comes from the server.
internal static class NoviceHuntingEnvelope
{
    internal const string Policy = "new-novice279-282-finite-hunting-v1";
    internal const string Catalog = "3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3";
    internal static readonly Vec3[] Anchors = Enumerable.Range(1,10).Select(id=>new Vec3(64+(id-1)%5,0,75+(id-1)/5)).ToArray();
    private static bool Token(string? token, int length) => token is not null && token.Length == length && token.All(Uri.IsHexDigit);
    internal static bool TryReply(Packet packet, out NoviceHuntingReply reply)
    {
        reply = null!;
        try
        {
            if (packet.Opcode is not (NoviceHuntingOp.Reply or NoviceHuntingOp.Changed)) return false;
            using var document = JsonDocument.Parse(packet.Payload); var root = document.RootElement;
            if (!AdventureEnvelope.Object(root,"version","requestId","requestOpcode","enabled","accepted","saved","wasReplay","code","state")) return false;
            var state = root.GetProperty("state");
            if (state.ValueKind != JsonValueKind.Null)
            {
                if (!AdventureEnvelope.Object(state,"characterId","characterGeneration","revision","movementSession","positionRevision","session","sessionExpiresUnixMs","policyId","sourceCatalogSha256","adopted","questAccepted","questCompleted","attackDamage","attackCooldownMs","attackRange","serverUnixMs","nextAttackUnixMs","targets")) return false;
                var targets = state.GetProperty("targets");
                if (targets.ValueKind != JsonValueKind.Array || targets.GetArrayLength() > 10 || targets.EnumerateArray().Any(t =>
                    !AdventureEnvelope.Object(t,"targetId","generation","name","gsMap","clientMap","position","hp","maxHp","lootAvailable","pickedUp") ||
                    !AdventureEnvelope.Object(t.GetProperty("position"),"x","y","z"))) return false;
            }
            var parsed = packet.Json<NoviceHuntingReply>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.RequestId.Length > 128 || parsed.Code is null || parsed.Code.Length > 256 ||
                parsed.RequestOpcode is not (NoviceHuntingOp.StateRequest or NoviceHuntingOp.Attack or NoviceHuntingOp.Pickup or NoviceHuntingOp.Changed) ||
                parsed.Accepted && (!parsed.Enabled || !parsed.Saved || parsed.State is null) || !parsed.Enabled && parsed.State is not null || parsed.State is { } s && !StateValid(s)) return false;
            if (packet.Opcode == NoviceHuntingOp.Changed ? parsed.RequestOpcode != NoviceHuntingOp.Changed || parsed.RequestId != "" || parsed.WasReplay :
                parsed.RequestOpcode == NoviceHuntingOp.Changed || string.IsNullOrEmpty(parsed.RequestId)) return false;
            reply = parsed; return true;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException) { return false; }
    }
    internal static bool StateValid(NoviceHuntingState s)
    {
        if (s.CharacterId == 0 || s.CharacterGeneration <= 0 || s.Revision <= 0 || s.PositionRevision != s.Revision ||
            !Token(s.MovementSession,32) || s.PolicyId != Policy || s.SourceCatalogSha256 != Catalog ||
            s.Session is null || !(s.Session.Length == 0 && s.SessionExpiresUnixMs == 0 || Token(s.Session,64) && s.SessionExpiresUnixMs > s.ServerUnixMs) ||
            s.ServerUnixMs <= 0 || s.NextAttackUnixMs < 0 || s.NextAttackUnixMs > s.ServerUnixMs && s.NextAttackUnixMs - s.ServerUnixMs > 300000 ||
            s.AttackDamage!=10 || s.AttackCooldownMs!=700 || s.AttackRange!=1.5 || s.QuestAccepted&&s.QuestCompleted || s.Adopted!=(s.QuestAccepted||s.QuestCompleted)||s.Targets is null)return false;
        if(!s.Adopted)return s.Targets.Count==0&&s.Session.Length==0;
        if(s.Targets.Count!=10||!s.Targets.Select(t=>t?.TargetId).Order().SequenceEqual(Enumerable.Range(1,10).Select(i=>(int?)i)))return false;
        return s.Targets.All(t=>t is not null&&t.Generation==1&&t.Name=="小白兔"&&t.GsMap==100&&t.ClientMap==10025&&t.Position.IsFinite&&t.Position.Y==0&&Vec3.Distance(t.Position,Anchors[t.TargetId-1])<.00002f&&t.MaxHp==50&&t.Hp is 0 or 10 or 20 or 30 or 40 or 50&&(!t.LootAvailable||t.Hp==0&&!t.PickedUp)&&(!t.PickedUp||t.Hp==0));
    }
    internal static bool SameAuthority(NoviceHuntingState a, NoviceHuntingState b) => WireJson.Encode(Stable(a)).SequenceEqual(WireJson.Encode(Stable(b)));
    private static NoviceHuntingState Stable(NoviceHuntingState s) => s with { Session = "", SessionExpiresUnixMs = 0, ServerUnixMs = 0 };
    internal static bool Follows(NoviceHuntingState next, NoviceHuntingState? previous, uint character, int generation) =>
        StateValid(next) && next.CharacterId == character && next.CharacterGeneration == generation && (previous is null ||
            next.Revision > previous.Revision && (!previous.Adopted || next.Adopted) && (!previous.QuestCompleted || next.QuestCompleted) &&
                next.NextAttackUnixMs>=previous.NextAttackUnixMs &&
                previous.Targets.All(t=>next.Targets.Any(n=>n.TargetId==t.TargetId && n.Generation==t.Generation && n.Position==t.Position && n.Hp<=t.Hp && (!t.PickedUp||n.PickedUp))) ||
            next.Revision == previous.Revision && SameAuthority(next,previous));
}
