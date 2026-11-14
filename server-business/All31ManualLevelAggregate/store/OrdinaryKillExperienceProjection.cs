using XinWuLin.All31Combat;
namespace XinWuLin.All31ManualLevel.Persistence;
// Pure projection shared by live validated root and recovery, not an authorization boundary.
internal static class OrdinaryKillExperienceProjection
{
    internal static OrdinaryKillExperienceEvidence FromValidatedMutation(string character,long connection,
        long playerLife,bool alive,long revision,int mapId,long mapEpoch,CombatSnapshot before,CombatMutation p)
    {
        var old=before.Targets.SingleOrDefault(t=>t.Identity.EntityId==p.EntityId);
        var target=p.After.Targets.SingleOrDefault(t=>t.Identity.EntityId==p.EntityId);
        if(!alive||playerLife<1||old is null||target is null||old.Identity!=target.Identity||old.Generation!=target.Generation||!OrdinaryKillExperienceSource.Eligible(target.Identity)||
           before.CharacterId!=character||p.After.CharacterId!=character||p.KillerCharacterId!=character||
           before.InstanceId!=p.After.InstanceId||before.MapId!=p.After.MapId||before.MapEpoch!=p.After.MapEpoch||
           p.After.MapId!=mapId||p.After.MapEpoch!=mapEpoch||
           p.BeforeCheckpoint!=NewCombatPolicy.Hash(before)||p.AfterCheckpoint!=NewCombatPolicy.Hash(p.After)||
           p.MutationSha256!=NewCombatPolicy.Hash(p with{MutationSha256=""})||p.BeforeRevision!=before.Revision||
           target.Revision!=checked(old.Revision+1)||p.Damage!=old.Hp-target.Hp)
            throw new InvalidDataException("kill_experience_exact_actual_delta");
        return new(character,p.KillerCharacterId!,playerLife,connection,alive,p.After.MapId,p.After.MapEpoch,
            p.After.InstanceId,target.Identity.EntityId,target.Identity.SpawnId,target.Identity.PrototypeId,target.Generation,
            target.Identity.BinarySpawnRowSha256,target.Identity.CanonicalDecodedSpawnSha256,target.Identity.Role,
            target.Identity.SourceTable,target.Identity.SourceJoinCombat,target.Identity.SourceUndead,p.Kind,old.Hp,target.Hp,
            p.Damage,p.DeathId??"",p.TransactionId,p.MutationSha256,p.BeforeCheckpoint,p.AfterCheckpoint,before.Revision,
            p.After.Revision,revision,checked(revision+1));
    }

}
