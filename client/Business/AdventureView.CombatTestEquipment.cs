using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private readonly CombatTestEquipmentProjection _equipmentProjection=new();
    internal string CombatTestEquipmentDiagnostic { get; private set; }="inactive";
    private CombatTestEquipmentBinding? CurrentEquipmentBinding()
    {
        if(_exiting || _binding is not { } b)return null;
        var value=new CombatTestEquipmentBinding(b.Authentication,_epoch,b.Character,b.Generation,b.Session,b.MapEpoch,b.GsMap,b.ClientMap);
        return CombatTestEquipmentProjection.ValidBinding(value)?value:null;
    }
    internal bool ObserveCombatTestEquipment(CombatTestState state, AdventureMovementState movement,
        long authentication,string mapEpoch,long viewEpoch)
    {
        if(CurrentEquipmentBinding() is not { } current || _binding is not { } b || viewEpoch!=_epoch ||
            authentication!=b.Authentication || mapEpoch!=b.MapEpoch || movement.CharacterId!=b.Character ||
            movement.CharacterGeneration!=b.Generation || movement.Session!=b.Session || movement.GsMap!=b.GsMap ||
            movement.ClientMap!=b.ClientMap || movement.PolicyId!=b.Policy || movement.PolicyVersion!=b.PolicyVersion ||
            movement.NavigationSha256!=b.Navigation)return false;
        _equipmentProjection.Bind(current);
        if(!_equipmentProjection.TryApply(current,state,saved:true))
        {CombatTestEquipmentDiagnostic=_equipmentProjection.Diagnostic;return false;}
        SyncCombatTestEquipment();return true;
    }
    private void SyncCombatTestEquipment()
    {
        if(!IsReady || _player is null || _equipmentProjection.Frame is not { } frame || frame.Binding!=CurrentEquipmentBinding())return;
        try
        {
            _player.SetCombatTestEquipmentDisplay(frame.Weapon,frame.FallbackDisplay,frame.Equipped.SingleOrDefault(i=>i.EquipmentSlot==2)?.WeaponType??-1);
            _player.SetCombatTestClothingAppearance(frame.UpperBody);
            CombatTestEquipmentDiagnostic=frame.Diagnostic+";"+_player.EquipmentFallbackDiagnostic+";"+_player.EquippedClothingDiagnostic;
        }
        catch(Exception error)
        {
            // Cosmetics never prevent applying a saved gameplay snapshot.
            string diagnostic="original_equipment_load_failed:"+error.GetType().Name+":"+error.Message;
            if(CombatTestEquipmentDiagnostic!=diagnostic)GD.PushWarning(diagnostic);
            CombatTestEquipmentDiagnostic=diagnostic;
        }
    }
    internal void ClearCombatTestEquipment()
    {
        _equipmentProjection.Retire();CombatTestEquipmentDiagnostic="inactive";
        if(_player is not null && GodotObject.IsInstanceValid(_player) && !_player.IsQueuedForDeletion())
        {
            _player.SetCombatTestEquipmentAppearance(null);
            _player.SetCombatTestClothingAppearance(null);
        }
    }
}
