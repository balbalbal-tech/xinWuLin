using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;
internal partial class AdventureView
{
    private OriginalTargetSelection? _combatTargetSelection;
    internal string CombatTargetSelectionDiagnostic=>_combatTargetSelection?.Diagnostic??"inactive";
    private void ClearCombatTargetSelection()
    {
        if(_combatTargetSelection is{} marker&&GodotObject.IsInstanceValid(marker))marker.Clear();
    }
    private void SyncCombatTargetSelection()
    {
        if(_combatProjection.Selected is not{} selected||_combatProjection.Frame is not{} frame||
            frame.Binding!=CurrentCombatViewBinding()||_held is null||!CombatTestActorsReady||
            !_combatActors.TryGetValue(selected.EntityId,out var shown)||shown.Generation!=selected.TargetGeneration||
            !frame.Monsters.Any(m=>m.EntityId==selected.EntityId&&m.Generation==selected.TargetGeneration&&m.Alive))
        {ClearCombatTargetSelection();return;}
        // The original PlayerController owns one effect and moves it to the
        // chosen target. Keep its owner outside ActorView to survive replacement.
        if(_combatTargetSelection is null||!GodotObject.IsInstanceValid(_combatTargetSelection)||_combatTargetSelection.IsQueuedForDeletion())
        {_combatTargetSelection=new OriginalTargetSelection{Name="OriginalChosenTarget_sfx_ty1003"};_held.AddChild(_combatTargetSelection);}
        var id=new OriginalTargetSelection.Identity(selected.AuthenticationEpoch,selected.ViewEpoch,selected.CharacterId,
            selected.CharacterGeneration,selected.MovementSession,selected.MapEpoch,selected.CombatEpoch,selected.EntityId,selected.TargetGeneration);
        _combatTargetSelection.Bind(id,shown.Actor);
    }
}
