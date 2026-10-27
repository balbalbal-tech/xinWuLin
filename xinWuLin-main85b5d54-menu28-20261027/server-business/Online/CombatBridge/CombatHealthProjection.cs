using XinWuLin.NewWorldCombat;
using XinWuLin.NewWorldCombat.Health;
namespace XinWuLin.NewWorldCombatHostBridge;
public static class CombatHealthProjection
{
    // Called while the Host still holds the same serialized commit/connection gate.
    // Lifecycle generation is the view's life ordinal; unique death identity remains core instance+entity+generation.
    public static HealthPage[] BuildCommittedView(CombatSnapshot snapshot,string committedCheckpoint)
    {
        if(snapshot.PolicyId!=NewCombatPolicy.Id||snapshot.MapId!=NewCombatPolicy.MapId||snapshot.RuntimeMapId!=NewCombatPolicy.RuntimeMapId||NewCombatPolicy.Hash(snapshot)!=committedCheckpoint)throw new InvalidDataException("combat_projection_not_committed_snapshot");
        return HealthReplication.Build(snapshot.InstanceId,snapshot.MapEpoch,snapshot.Revision,VerifiedMonsterRegistry.FileSha256,
            snapshot.Targets.Select(t=>new HealthRow(t.Identity.EntityId,t.Generation,t.Generation,t.Revision,t.Hp,NewCombatPolicy.MaximumHp)).ToArray());
    }
}
