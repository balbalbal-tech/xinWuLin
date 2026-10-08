using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Finite NEW quest273 adapter. Every HP/credit fact comes from the server.
internal static class StarterTrainingEnvelope
{
    internal const string Policy = "starter-training-targets-v1";
    internal const string Catalog = "0df625e0d71249c1a7b31e66f4022482151bebd3e1dcb01cfbe42e200d4006f7";
    internal static readonly Vec3[] Anchors = [new(64,0,78),new(65,0,76),new(68,0,76)];
    private static bool Token(string? token, int length) => token is not null && token.Length == length && token.All(Uri.IsHexDigit);
    internal static bool TryReply(Packet packet, out StarterTrainingReply reply)
    {
        reply = null!;
        try
        {
            if (packet.Opcode is not (StarterTrainingOp.Reply or StarterTrainingOp.Changed)) return false;
            using var document = JsonDocument.Parse(packet.Payload); var root = document.RootElement;
            if (!AdventureEnvelope.Object(root,"version","requestId","requestOpcode","enabled","accepted","saved","wasReplay","code","state")) return false;
            var state = root.GetProperty("state");
            if (state.ValueKind != JsonValueKind.Null)
            {
                if (!AdventureEnvelope.Object(state,"characterId","characterGeneration","revision","movementSession","positionRevision","session","sessionExpiresUnixMs","policyId","sourceCatalogSha256","adopted","questAccepted","questCompleted","killCount","requiredKills","triggerCompleted","attackDamage","attackCooldownMs","attackRange","serverUnixMs","nextAttackUnixMs","targets")) return false;
                var targets = state.GetProperty("targets");
                if (targets.ValueKind != JsonValueKind.Array || targets.GetArrayLength() > 3 || targets.EnumerateArray().Any(t =>
                    !AdventureEnvelope.Object(t,"targetId","generation","name","gsMap","clientMap","position","hp","maxHp","deathCredited") ||
                    !AdventureEnvelope.Object(t.GetProperty("position"),"x","y","z"))) return false;
            }
            var parsed = packet.Json<StarterTrainingReply>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.RequestId.Length > 128 || parsed.Code is null || parsed.Code.Length > 256 ||
                parsed.RequestOpcode is not (StarterTrainingOp.StateRequest or StarterTrainingOp.Attack or StarterTrainingOp.Changed) ||
                parsed.Accepted && (!parsed.Enabled || !parsed.Saved || parsed.State is null) || !parsed.Enabled && parsed.State is not null || parsed.State is { } s && !StateValid(s)) return false;
            if (packet.Opcode == StarterTrainingOp.Changed ? parsed.RequestOpcode != StarterTrainingOp.Changed || parsed.RequestId != "" || parsed.WasReplay :
                parsed.RequestOpcode == StarterTrainingOp.Changed || string.IsNullOrEmpty(parsed.RequestId)) return false;
            reply = parsed; return true;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException) { return false; }
    }
    internal static bool StateValid(StarterTrainingState s)
    {
        if (s.CharacterId == 0 || s.CharacterGeneration <= 0 || s.Revision <= 0 || s.PositionRevision != s.Revision ||
            !Token(s.MovementSession,32) || s.PolicyId != Policy || s.SourceCatalogSha256 != Catalog ||
            s.Session is null || !(s.Session.Length == 0 && s.SessionExpiresUnixMs == 0 || Token(s.Session,64) && s.SessionExpiresUnixMs > s.ServerUnixMs) ||
            s.ServerUnixMs <= 0 || s.NextAttackUnixMs < 0 || s.NextAttackUnixMs > s.ServerUnixMs && s.NextAttackUnixMs - s.ServerUnixMs > 300000 ||
            s.RequiredKills != 3 || s.AttackDamage != 10 || s.AttackCooldownMs != 700 || s.AttackRange != 1.5 ||
            s.KillCount is < 0 or > 3 || s.TriggerCompleted != (s.KillCount == 3) || s.QuestAccepted && s.QuestCompleted ||
            s.Adopted != (s.QuestAccepted || s.QuestCompleted) || s.QuestCompleted && !s.TriggerCompleted || s.Targets is null) return false;
        if (!s.Adopted) return s.Targets.Count == 0 && s.KillCount == 0 && s.Session.Length == 0;
        if (s.Targets.Count != 3 || !s.Targets.Select(t => t?.TargetId).Order().SequenceEqual(new int?[]{1,2,3})) return false;
        if (s.Targets.Any(t => t is null || t.Generation != 1 || t.Name != "新手练功木桩" || t.GsMap != 100 || t.ClientMap != 10025 ||
            !t.Position.IsFinite || t.Position.Y != 0 || Vec3.Distance(t.Position,Anchors[t.TargetId-1]) > .00002f ||
            t.MaxHp != 30 || t.Hp is not (0 or 10 or 20 or 30) || t.DeathCredited != (t.Hp == 0))) return false;
        return s.KillCount == s.Targets.Count(t => t.DeathCredited) && (s.QuestAccepted || s.Session.Length == 0);
    }
    internal static bool SameAuthority(StarterTrainingState a, StarterTrainingState b) => WireJson.Encode(Stable(a)).SequenceEqual(WireJson.Encode(Stable(b)));
    private static StarterTrainingState Stable(StarterTrainingState s) => s with { Session = "", SessionExpiresUnixMs = 0, ServerUnixMs = 0 };
    internal static bool Follows(StarterTrainingState next, StarterTrainingState? previous, uint character, int generation) =>
        StateValid(next) && next.CharacterId == character && next.CharacterGeneration == generation && (previous is null ||
            next.Revision > previous.Revision && (!previous.Adopted || next.Adopted) && (!previous.QuestCompleted || next.QuestCompleted) &&
                next.KillCount>=previous.KillCount && next.NextAttackUnixMs>=previous.NextAttackUnixMs &&
                previous.Targets.All(t=>next.Targets.Any(n=>n.TargetId==t.TargetId && n.Generation==t.Generation && n.Position==t.Position && n.Hp<=t.Hp)) ||
            next.Revision == previous.Revision && SameAuthority(next,previous));
}
