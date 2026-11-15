using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// A separate GS combat ownership namespace. Never infer it from life-skill IDs.
internal static class OrdinaryCombatEnvelope
{
    internal const string Policy=OrdinaryCombatContract.Policy;
    internal const string Namespace=OrdinaryCombatContract.Namespace;
    private static bool Text(string? s,int length)=>s is not null&&s.Length<=length;
    internal static bool Token(string? s)=>s is {Length:OrdinaryCombatContract.TokenHexLength}&&s.All(Uri.IsHexDigit);
    internal static bool Learned(OrdinaryCombatState? s,int skill)=>Owned(s)&&s!.Learned.Any(x=>x.Id==skill);
    internal static bool Owned(OrdinaryCombatState? s)=>s is {Enabled:true,Saved:true,PolicyId:Policy,CombatNamespace:Namespace}&&
        s.Learned is {Count:>=1 and <=2}&&(s.Learned.Count==1?s.Learned[0] is {Id:35,BaseLevel:1,EffectiveLevel:1}:ActiveSkillEnvelope.BothSkills(s.Learned))&&UpgradeValid(s)&&Upgrade36Valid(s);
    private const string UpgradePolicy="new-ordinary-gs35-l1-to-l2-paid-lesson-v1";
    private static bool UpgradeValid(OrdinaryCombatState s)
    {
        if(s.Learned is null)return false;
        if(s.Upgrade35 is not {} u)return !s.Learned.Any(x=>x.Id==35&&x.EffectiveLevel!=1);
        if(!s.Enabled||u.Version!=1||u.PolicyId!=UpgradePolicy||u.CurrentLevel is not(1 or 2)||u.TargetLevel!=2||u.RequiredPlayerLevel!=15||
            u.ExperienceCost!=1500||u.CashCost!=750||u.CombatRevision<0||!Text(u.Code,256)||!Text(u.LearningToken,64)||u.ContactExpiresUnixMs<0||
            u.Completed!=(u.CurrentLevel==2)||u.Completed&&(s.Learned.Count!=2||s.Learned[0].EffectiveLevel!=2)||
            !u.Completed&&s.Learned.Any(x=>x.EffectiveLevel!=1))return false;
        if((u.LearningToken.Length==0)!=(u.ContactExpiresUnixMs==0)||u.LearningToken.Length>0&&!Token(u.LearningToken))return false;
        return !u.CanUpgrade||s.Saved&&!u.Completed&&s.Learned.Count==2&&u.Code==""&&Token(u.LearningToken)&&u.CombatRevision>0;
    }
    private static bool Upgrade36Valid(OrdinaryCombatState s)
    {
        if(s.Learned is null)return false;
        if(s.Upgrade36 is not{} u)return !s.Learned.Any(x=>x.Id==36&&x.EffectiveLevel!=1);
        if(!s.Enabled||u.Version!=1||u.PolicyId!="new-ordinary-gs36-l1-to-l2-paid-lesson-v1"||u.CurrentLevel is not(1 or 2)||u.TargetLevel!=2||u.RequiredPlayerLevel!=18||
            u.ExperienceCost!=2000||u.CashCost!=1000||u.CombatRevision<0||!Text(u.Code,256)||!Text(u.LearningToken,64)||u.ContactExpiresUnixMs<0||
            u.Completed!=(u.CurrentLevel==2)||u.Completed&&(s.Upgrade35?.Completed!=true||s.Learned.Count!=2||s.Learned[1].EffectiveLevel!=2)||
            !u.Completed&&s.Learned.Any(x=>x.Id==36&&x.EffectiveLevel!=1))return false;
        if((u.LearningToken.Length==0)!=(u.ContactExpiresUnixMs==0)||u.LearningToken.Length>0&&!Token(u.LearningToken))return false;
        return !u.CanUpgrade||s.Saved&&!u.Completed&&s.Upgrade35?.Completed==true&&s.Learned.Count==2&&u.Code==""&&Token(u.LearningToken)&&u.CombatRevision>0;
    }
    internal static bool Valid(OrdinaryCombatState s)
    {
        if(!UpgradeValid(s)||!Upgrade36Valid(s)||s.Version!=1||s.CharacterId==0||s.Generation<=0||s.ActorRevision<0||s.PlayerRevision<0||s.PositionRevision<0||
            !Text(s.RequestId,128)||!Text(s.Code,256)||!Text(s.Provenance,4096)||!Text(s.PolicyId,128)||!Text(s.CombatNamespace,128)||
            s.ContactKey!="martial-teacher"||!Text(s.MovementSession,64)||!Text(s.LearningToken,64)||s.ContactExpiresUnixMs<0||
            s.Learned is null||s.Learned.Count>2||s.Learned.Count==1&&s.Learned[0] is not {Id:35,BaseLevel:1,EffectiveLevel:1}||s.Learned.Count==2&&!ActiveSkillEnvelope.BothSkills(s.Learned)||s.OfferedSkillId is not(null or 36)||s.OfferedSkillId==36&&s.Learned.Count!=1)return false;
        if(!s.Enabled)return !s.CanLearn&&s.Learned.Count==0&&s.Combat is null&&s.LearningToken.Length==0&&s.OfferedSkillId is null;
        if(s.PolicyId!=Policy||s.CombatNamespace!=Namespace||s.MovementSession.Length!=OrdinaryCombatContract.MovementSessionHexLength||!s.MovementSession.All(Uri.IsHexDigit))return false;
        if((s.LearningToken.Length==0)!=(s.ContactExpiresUnixMs==0)||s.LearningToken.Length>0&&!Token(s.LearningToken))return false;
        if(s.CanLearn&&(!s.Saved||(s.OfferedSkillId==36?s.Learned.Count!=1:s.Learned.Count!=0)||!Token(s.LearningToken)))return false;
        if(s.Combat is {} c&&(!ActiveSkillEnvelope.Valid(c)||!ActiveSkillEnvelope.Ordinary(c)||c.RequestId!=""||c.CharacterId!=s.CharacterId||
            c.Generation!=s.Generation||c.SkillLevel!=(s.Upgrade35?.CurrentLevel??1)||c.MovementSession!=s.MovementSession||c.PositionRevision!=s.PositionRevision||s.Learned.Count==0||(s.Learned.Count==2?(!ActiveSkillEnvelope.BothSkills(c.LearnedSkills)||!s.Learned.SequenceEqual(c.LearnedSkills!)):c.LearnedSkills is not null)))return false;
        return s.Learned.Count==0?s.Combat is null:s.Combat is not null;
    }
    internal static bool Follows(OrdinaryCombatState s,OrdinaryCombatState? old,uint character,int generation,string movement,long position)
    {
        if(!Valid(s)||s.CharacterId!=character||s.Generation!=generation||s.Enabled&&(s.MovementSession!=movement||s.PositionRevision!=position))return false;
        if(old is null)return true;
        if((s.Combat?.DummyRenewals is not null||old.Combat?.DummyRenewals is not null||s.Combat?.GasRecoveries is not null||old.Combat?.GasRecoveries is not null)&&(s.Combat is null||!ActiveSkillEnvelope.Follows(s.Combat,old.Combat,character,generation)))return false;
        bool upgrade=old.Upgrade35?.Completed!=true&&s.Upgrade35 is {Completed:true}&&old.Learned.Count==2&&s.Learned.Count==2&&
            old.Learned[0].EffectiveLevel==1&&s.Learned[0].EffectiveLevel==2&&old.Learned[1]==s.Learned[1]&&s.ActorRevision>old.ActorRevision&&s.PlayerRevision>old.PlayerRevision;
        bool upgrade36=old.Upgrade36?.Completed!=true&&s.Upgrade36 is{Completed:true}&&old.Learned.Count==2&&s.Learned.Count==2&&
            old.Learned[1].EffectiveLevel==1&&s.Learned[1].EffectiveLevel==2&&old.Learned[0]==s.Learned[0]&&s.ActorRevision>old.ActorRevision&&s.PlayerRevision>old.PlayerRevision;
        if(!upgrade&&!upgrade36&&old.Learned.Any(x=>!s.Learned.Contains(x))||s.Learned.Count>old.Learned.Count&&(s.ActorRevision<=old.ActorRevision||s.PlayerRevision<=old.PlayerRevision))return false;
        if(s.ActorRevision<old.ActorRevision||s.PlayerRevision<old.PlayerRevision)return false;
        if(s.ActorRevision==old.ActorRevision&&s.PlayerRevision==old.PlayerRevision&&!s.Learned.SequenceEqual(old.Learned))return false;
        return true;
    }
    private static bool Shape(JsonElement s)
    {
        if(!ActiveSkillEnvelope.OptionalObject(s,["offeredSkillId","upgrade35","upgrade36"],"version","requestId","characterId","generation","actorRevision","playerRevision","enabled","saved","canLearn","code","policyId","combatNamespace","provenance","contactKey","learningToken","contactExpiresUnixMs","movementSession","positionRevision","learned","combat"))return false;
        if(s.TryGetProperty("offeredSkillId",out var offered)&&(!offered.TryGetInt32(out int id)||id!=36))return false;
        if(s.TryGetProperty("upgrade35",out var upgrade)&&upgrade.ValueKind!=JsonValueKind.Null&&!AdventureEnvelope.Object(upgrade,"version","policyId","currentLevel","targetLevel","requiredPlayerLevel","experienceCost","cashCost","completed","canUpgrade","code","combatRevision","learningToken","contactExpiresUnixMs"))return false;
        if(s.TryGetProperty("upgrade36",out var upgrade36)&&upgrade36.ValueKind!=JsonValueKind.Null&&!AdventureEnvelope.Object(upgrade36,"version","policyId","currentLevel","targetLevel","requiredPlayerLevel","experienceCost","cashCost","completed","canUpgrade","code","combatRevision","learningToken","contactExpiresUnixMs"))return false;
        var learned=s.GetProperty("learned");var combat=s.GetProperty("combat");
        return learned.ValueKind==JsonValueKind.Array&&learned.GetArrayLength()<=2&&learned.EnumerateArray().All(x=>AdventureEnvelope.Object(x,"id","baseLevel","effectiveLevel"))&&
            (combat.ValueKind==JsonValueKind.Null||ActiveSkillEnvelope.StateShape(combat));
    }
    internal static bool TryRead(Packet p,out OrdinaryCombatState? state,out OrdinaryCombatReply? reply)
    {
        state=null;reply=null;
        try
        {
            using var doc=JsonDocument.Parse(p.Payload);var root=doc.RootElement;
            if(p.Opcode is OrdinaryCombatOp.Reply or OrdinaryDummyRenewalOp.Reply or OrdinaryGasRecoveryOp.Reply)
            {
                if(!AdventureEnvelope.Object(root,"version","requestId","requestOpcode","accepted","saved","wasReplay","code","state"))return false;
                var value=root.GetProperty("state");if(value.ValueKind!=JsonValueKind.Null&&!Shape(value))return false;
                var r=p.Json<OrdinaryCombatReply>();
                if((p.Opcode==OrdinaryDummyRenewalOp.Reply)!=(r.RequestOpcode==OrdinaryDummyRenewalOp.Renew)||
                    (p.Opcode==OrdinaryGasRecoveryOp.Reply)!=(r.RequestOpcode==OrdinaryGasRecoveryOp.Recover))return false;
                if(r.Version!=1||!Text(r.RequestId,128)||r.RequestId.Length==0||r.RequestOpcode is not(OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn or Ordinary35UpgradeOp.Open or Ordinary35UpgradeOp.Commit or Ordinary36UpgradeOp.Open or Ordinary36UpgradeOp.Commit or OrdinaryDummyRenewalOp.Renew or OrdinaryGasRecoveryOp.Recover)||!Text(r.Code,256)||
                    r.Accepted&&r.State is null||r.State is {} s&&(!Valid(s)||s.RequestId.Length!=0))return false;
                state=r.State;reply=r;return true;
            }
            if(p.Opcode is not(OrdinaryCombatOp.State or OrdinaryCombatOp.Changed)||!Shape(root))return false;
            var parsed=p.Json<OrdinaryCombatState>();if(!Valid(parsed))return false;state=parsed;return true;
        }
        catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
    }
}
