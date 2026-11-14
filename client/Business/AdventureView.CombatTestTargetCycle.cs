using Godot;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    // Only currently admitted, rendered, living actors whose mesh intersects the
    // viewport participate. Occlusion and attack reach remain server decisions.
    internal bool TryCycleCombatTestTarget(bool reverse,out CombatTestTargetRef target)
    {
        target=null!;
        if(!CombatTestActorsReady||CurrentCombatViewBinding() is not{} binding||
            _combatProjection.Frame is not{} frame||frame.Binding!=binding)return false;
        var screen=GetViewport().GetVisibleRect();
        var ids=frame.Monsters.Where(m=>m.Alive&&m.Hp>0&&
            _combatActors.TryGetValue(m.EntityId,out var shown)&&
            TryCombatScreenBounds(shown.Actor,out var bounds)&&screen.Intersects(bounds))
            .Select(m=>m.EntityId).ToArray();
        long? next=CombatTestTargetCycle.Next(ids,_combatProjection.Selected?.EntityId,reverse);
        if(next is not long id||!ReferenceEquals(frame,_combatProjection.Frame)||
            CurrentCombatViewBinding()!=binding||!CombatTestActorsReady)return false;
        target=_combatProjection.Target(id)!;return target is not null;
    }
}
