using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;
internal partial class AdventureView
{
    internal OriginalTargetSelection? QaOriginalTargetSelection=>_combatTargetSelection;
    internal CombatTestTargetRef? QaSelectionReference(long id)=>_combatProjection.Target(id);
    internal bool QaSelectionReferenceApply(CombatTestTargetRef? reference)=>SelectCombatTestTarget(reference);
    internal void QaSelectionSynchronize()=>SyncCombatTargetSelection();
    internal void QaSelectionHideMeshesForPixels()
    {
        void Hide(Node n){if(n is GeometryInstance3D g)g.Visible=false;foreach(Node child in n.GetChildren())Hide(child);}
        foreach(var item in _combatActors.Values)Hide(item.Actor);
        if(_player is not null)Hide(_player);
    }
}
