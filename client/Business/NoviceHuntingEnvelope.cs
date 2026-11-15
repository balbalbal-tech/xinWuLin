using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Finite NEW quest273 adapter. Every HP/credit fact comes from the server.
internal static class NoviceHuntingEnvelope
{
    internal const string Policy = "new-novice279-282-finite-hunting-v1";
    internal const string DamagePolicy="new-novice279-canonical-damage-v2";
    internal const string Catalog = "3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3";
    internal static readonly Vec3[] Anchors = Enumerable.Range(1,10).Select(id=>new Vec3(64+(id-1)%5,0,75+(id-1)/5)).ToArray();
    private static bool Token(string? token, int length) => token is not null && token.Length == length && token.All(Uri.IsHexDigit);
    internal const string RecoveryCode="rabbit_commit_recovery_required";
    private static bool RecoveryShape(JsonElement value)=>value.ValueKind==JsonValueKind.Null||
        AdventureEnvelope.Object(value,"version","policyId","target","expectedPlayerRevision")&&
        AdventureEnvelope.Object(value.GetProperty("target"),"policyId","kind","characterId","characterGeneration","admission279Revision","localId","targetGeneration","gsMap","clientMap");
    internal static bool RecoveryValid(NoviceHuntingRecovery? recovery)=>recovery is {Version:2,PolicyId:NoviceHuntingRecovery.ContractPolicy,ExpectedPlayerRevision:>0}&&
        ActiveSkillEnvelope.ValidRabbitReference(recovery.Target)&&recovery.Target.Admission279Revision<=recovery.ExpectedPlayerRevision;
    internal static bool RecoveryMatches(NoviceHuntingRecovery recovery,uint character,int generation,long expectedRevision,int target,int targetGeneration,long admission)=>
        RecoveryValid(recovery)&&recovery.Target.CharacterId==character&&recovery.Target.CharacterGeneration==generation&&
        recovery.ExpectedPlayerRevision==expectedRevision&&recovery.Target.LocalId==target&&recovery.Target.TargetGeneration==targetGeneration&&
        recovery.Target.Admission279Revision==admission;
    internal static bool TryReply(Packet packet, out NoviceHuntingReply reply)
    {
        reply = null!;
        try
        {
            if (packet.Opcode is not (NoviceHuntingOp.Reply or NoviceHuntingOp.Changed)) return false;
            using var document = JsonDocument.Parse(packet.Payload); var root = document.RootElement;
            if (!AdventureEnvelope.Object(root,"version","requestId","requestOpcode","enabled","accepted","saved","wasReplay","code","state")&&
                !AdventureEnvelope.Object(root,"version","requestId","requestOpcode","enabled","accepted","saved","wasReplay","code","state","recovery"))return false;
            if(root.TryGetProperty("recovery",out var recoveryJson)&&!RecoveryShape(recoveryJson))return false;
            var state = root.GetProperty("state");
            if (state.ValueKind != JsonValueKind.Null)
            {
                if (!AdventureEnvelope.Object(state,"characterId","characterGeneration","revision","movementSession","positionRevision","session","sessionExpiresUnixMs","policyId","sourceCatalogSha256","adopted","questAccepted","questCompleted","attackDamage","attackCooldownMs","attackRange","serverUnixMs","nextAttackUnixMs","targets")&& !AdventureEnvelope.Object(state,"characterId","characterGeneration","revision","movementSession","positionRevision","session","sessionExpiresUnixMs","policyId","sourceCatalogSha256","adopted","questAccepted","questCompleted","attackDamage","attackCooldownMs","attackRange","serverUnixMs","nextAttackUnixMs","targets","damagePolicyId","combatPromotionRevision","admission279Revision")&& !AdventureEnvelope.Object(state,"characterId","characterGeneration","revision","movementSession","positionRevision","session","sessionExpiresUnixMs","policyId","sourceCatalogSha256","adopted","questAccepted","questCompleted","attackDamage","attackCooldownMs","attackRange","serverUnixMs","nextAttackUnixMs","targets","damagePolicyId","combatPromotionRevision","admission279Revision","practice")) return false;
                if(state.TryGetProperty("practice",out var practice)&&!ActiveSkillEnvelope.OptionalObject(practice,["beginRequestSha256","canBeginSkills","skillCode","grant"],"version","policyId","generation","completedLives","nextRoundUnixMs","canBegin","code"))return false;
                if(practice.ValueKind==JsonValueKind.Object&&practice.TryGetProperty("grant",out var grant)&&grant.ValueKind!=JsonValueKind.Null&&
                    !AdventureEnvelope.Object(grant,"version","policyId","amount","claimed","canClaim","code"))return false;
                var targets = state.GetProperty("targets");
                if (targets.ValueKind != JsonValueKind.Array || targets.GetArrayLength() > 10 || targets.EnumerateArray().Any(t =>
                    !ActiveSkillEnvelope.OptionalObject(t,["practiceTarget"],"targetId","generation","name","gsMap","clientMap","position","hp","maxHp","lootAvailable","pickedUp") ||
                    !AdventureEnvelope.Object(t.GetProperty("position"),"x","y","z")||t.TryGetProperty("practiceTarget",out var pr)&&!ActiveSkillEnvelope.PracticeShape(pr))) return false;
            }
            var parsed = packet.Json<NoviceHuntingReply>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.RequestId.Length > 128 || parsed.Code is null || parsed.Code.Length > 256 ||
                parsed.RequestOpcode is not (NoviceHuntingOp.StateRequest or NoviceHuntingOp.Attack or NoviceHuntingOp.Pickup or NoviceHuntingOp.Changed or OrdinaryPracticeOp.Begin or OrdinaryPracticeOp.ClaimGrant) ||
                parsed.Accepted && parsed.Recovery is null && (!parsed.Enabled || !parsed.Saved || parsed.State is null) || !parsed.Enabled && parsed.State is not null || parsed.State is { } s && !StateValid(s)) return false;
            if(parsed.Recovery is {} recovery)
            {
                // A possible post-replacement commit is neither a rejected attack
                // nor a saved HP result. It only retires this matching connection.
                if(packet.Opcode!=NoviceHuntingOp.Reply||parsed.RequestOpcode!=NoviceHuntingOp.Attack||!parsed.Enabled||!parsed.Accepted||
                    parsed.Saved||parsed.State is not null||parsed.Code!=RecoveryCode||!RecoveryValid(recovery))return false;
            }
            else if(parsed.Code==RecoveryCode)return false;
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
        if(s.DamagePolicyId is null||s.Admission279Revision<0||s.Admission279Revision>s.Revision||
            (s.DamagePolicyId==""?s.CombatPromotionRevision!=0:s.DamagePolicyId!=DamagePolicy||!s.Adopted||s.Admission279Revision<=0||s.CombatPromotionRevision<=s.Admission279Revision||s.CombatPromotionRevision>s.Revision))return false;
        if(s.Practice?.Grant is{} grant&&(grant.Version!=1||grant.PolicyId!="new-one-time-advanced-practice-grant-v1"||grant.Amount!=1000||
            grant.Code is null||grant.Code.Length>128||grant.CanClaim!=(grant.Code.Length==0)||grant.Claimed&&grant.CanClaim))return false;
        if(!s.Adopted)return s.Targets.Count==0&&s.Session.Length==0&&s.Practice is null;
        if(s.Practice is{} practice&&((practice.Version==1?practice.PolicyId!="new-ordinary-basic-practice-rounds-v1"||practice.BeginRequestSha256 is not null:practice.Version!=2||practice.PolicyId!="new-ordinary-skill-practice-round-v2"||practice.Generation<2||!Token(practice.BeginRequestSha256,64))||practice.SkillCode is null||practice.SkillCode.Length>128||practice.CanBeginSkills&&practice.SkillCode.Length!=0||practice.Generation is <1 or >129||practice.CompletedLives is <0 or >10||practice.NextRoundUnixMs<0||practice.Code is null||practice.Code.Length>128||practice.CanBegin!=(practice.Code.Length==0)||practice.Generation==1&&practice.CompletedLives!=0||practice.Generation>1&&(!s.QuestCompleted||practice.CompletedLives!=s.Targets.Count(t=>t.Hp==0))))return false;
        if(s.Targets.Count!=10||!s.Targets.Select(t=>t?.TargetId).Order().SequenceEqual(Enumerable.Range(1,10).Select(i=>(int?)i)))return false;
        return s.Targets.All(t=>(s.Practice?.Version==2?ActiveSkillEnvelope.ValidPracticeReference(t.PracticeTarget)&&t.PracticeTarget!.CharacterId==s.CharacterId&&t.PracticeTarget.CharacterGeneration==s.CharacterGeneration&&t.PracticeTarget.RoundGeneration==s.Practice.Generation&&t.PracticeTarget.LocalId==t.TargetId&&t.PracticeTarget.BeginRequestSha256==s.Practice.BeginRequestSha256:t.PracticeTarget is null)&&t is not null&&t.Generation==(s.Practice?.Generation??1)&&t.Name==(s.Practice is{Generation:>1}?"练功兔（NEW）":"小白兔")&&t.GsMap==100&&t.ClientMap==10025&&t.Position.IsFinite&&t.Position.Y==0&&Vec3.Distance(t.Position,Anchors[t.TargetId-1])<.00002f&&t.MaxHp==50&&(s.DamagePolicyId==DamagePolicy||s.Practice?.Version==2?t.Hp is >=0 and <=50:t.Hp is 0 or 10 or 20 or 30 or 40 or 50)&&(s.Practice is not{Generation:>1}||!t.LootAvailable&&!t.PickedUp&&(s.Practice.Version==2||t.Hp%10==0))&&(!t.LootAvailable||t.Hp==0&&!t.PickedUp)&&(!t.PickedUp||t.Hp==0));
    }
    internal static bool SameAuthority(NoviceHuntingState a, NoviceHuntingState b) => WireJson.Encode(Stable(a)).SequenceEqual(WireJson.Encode(Stable(b)));
    private static NoviceHuntingState Stable(NoviceHuntingState s) => s with { Session = "", SessionExpiresUnixMs = 0, ServerUnixMs = 0,Practice=s.Practice is{} p?p with{CanBegin=false,Code="",CanBeginSkills=false,SkillCode="",Grant=p.Grant is{} g?g with{CanClaim=false,Code=""}:null}:null };
    internal static bool Follows(NoviceHuntingState next, NoviceHuntingState? previous, uint character, int generation) =>
        StateValid(next) && next.CharacterId == character && next.CharacterGeneration == generation && (previous is null ||
            next.Revision > previous.Revision && (!previous.Adopted || next.Adopted) && (!previous.QuestCompleted || next.QuestCompleted) &&
                ((next.Practice?.Generation??1)>(previous.Practice?.Generation??1)||next.NextAttackUnixMs>=previous.NextAttackUnixMs) &&
                (previous.Admission279Revision==0||next.Admission279Revision==previous.Admission279Revision)&&
                (previous.DamagePolicyId==""||next.DamagePolicyId==previous.DamagePolicyId&&next.CombatPromotionRevision==previous.CombatPromotionRevision)&&
                (previous.Practice?.Grant?.Claimed!=true||next.Practice?.Grant?.Claimed==true)&&TargetsFollow(next,previous) ||
            next.Revision == previous.Revision && SameAuthority(next,previous));
    private static bool TargetsFollow(NoviceHuntingState next,NoviceHuntingState previous)
    {
        int before=previous.Practice?.Generation??1,after=next.Practice?.Generation??1;
        if(after<before||after>before+1)return false;
        if(after>before)return next.QuestCompleted&&previous.Targets.Count==10&&previous.Targets.All(t=>t.Hp==0)&&next.Targets.All(t=>t.Generation==after);
        return previous.Targets.All(t=>next.Targets.Any(n=>n.TargetId==t.TargetId&&n.Generation==t.Generation&&n.Position==t.Position&&n.PracticeTarget==t.PracticeTarget&&n.Hp<=t.Hp&&(!t.PickedUp||n.PickedUp)));
    }

}
