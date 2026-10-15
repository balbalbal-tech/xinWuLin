using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private object? _equipmentAppliedActor,_equipmentAppliedState;
    private MobileBootstrapViewBinding? _equipmentAppliedBinding;
    private long _equipmentAppliedRevision=-1;
    internal string MobileEquipmentDiagnostic { get; private set; } = "inactive";

    // Caller passes the current facade's state and this view's exact binding.
    // The preview profile is run-only. Inventory106 does not advance this
    // appearance snapshot: initial82 and successfully checked417 do.
    internal void ApplyMobileEquipment(MobileBootstrapViewBinding binding, MobileEquipmentState state)
    {
        if (!ReferenceEquals(binding, _mobileBinding) || !MobileCurrent(binding) ||
            !HeroReady || _player is null || !state.Active || state.Hero != binding.HeroGuid ||
            _mobileSnapshot is not { Entered: true } snapshot ||
            !_mobileActorCreations.TryGetValue(binding.HeroGuid, out var creation) ||
            !snapshot.ContainsCreation(binding.HeroGuid, creation)) return;
        if(ReferenceEquals(_equipmentAppliedActor,_player)&&ReferenceEquals(_equipmentAppliedState,state.Identity)&&ReferenceEquals(_equipmentAppliedBinding,binding)&&_equipmentAppliedRevision==state.AppearanceRevision)return;
        try
        {
            var equipment = OrdinaryPlayerEquipmentAppearance.Select(state.AppearanceEquipment);
            if (MobileEquipmentDiagnostic != equipment.Diagnostic)
            {
                MobileEquipmentDiagnostic = equipment.Diagnostic;
                if (equipment.UnmappedItems != 0)
                    GD.PushWarning("mobile_equipment:" + equipment.Diagnostic);
            }
            _player.ConfigureDirectSourceLocomotion();
            _player.SetCombatTestEquipmentAppearance(equipment.Weapon);
            _player.SetCombatTestClothingAppearance(equipment.UpperBody);
            _equipmentAppliedActor=_player;_equipmentAppliedState=state.Identity;_equipmentAppliedBinding=binding;_equipmentAppliedRevision=state.AppearanceRevision;
        }
        catch (Exception error)
        {
            // The existing map lifecycle reports a real load failure. It never
            // publishes a substitute model or keeps a misleading old weapon.
            FailMobilePresentation(binding, "mobile_equipment_failed", error);
        }
    }
}
