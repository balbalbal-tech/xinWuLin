using Godot;
namespace Jianxia2.Client.Business;
internal partial class AdventureView
{
    // Read-only native observation. No authority/HP/receipt mutation or manual clock.
    internal (int Hurt,int Death,int Damage,int Miss,int Chant) AreaLiveCounts =>
        (_combatTestVisual?.HurtCount??0,_combatTestVisual?.DeathCount??0,_combatTestVisual?.DamageTextCount??0,
         _combatTestVisual?.MissTextCount??0,_combatTestVisual?.ChantCount??0);
    internal int AreaLiveHeldLifeCount => _combatProjection.Frame is {} frame && _combatTestVisual is {} adapter ?
        frame.Monsters.Count(m=>_combatActors.TryGetValue(m.EntityId,out var shown)&&shown.Generation==m.Generation&&
            GodotObject.IsInstanceValid(shown.Actor)&&adapter.HoldsAreaLife(frame,m,shown.Actor)):0;
}
