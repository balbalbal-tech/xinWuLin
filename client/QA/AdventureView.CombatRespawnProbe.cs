using Godot;
namespace Jianxia2.Client.Business;
// Read-only QA inspection of the actual generation-aware presentation owner.
internal partial class AdventureView
{
    internal ulong QaRespawnRootId=>_combatRoot?.GetInstanceId()??0;
    internal bool QaRespawnSelect(long id)=>SelectCombatTestTarget(_combatProjection.Target(id));
    internal int QaRespawnActorCount=>_combatActors.Count;
}
