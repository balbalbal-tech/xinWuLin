using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

internal partial class SourceRolePreview
{
    private MobileEquipmentState? _mobileAppearanceOwner;
    private MobileHeroPresentation? _mobileAppearanceHero;
    private object? _mobileAppearanceIdentity;
    private long _mobileAppearanceRevision = -1;
    internal string MobileEquipmentPreviewDiagnostic { get; private set; } = "mobile_preview_avatar_not_ready";

    internal bool ApplyMobileEquipmentAppearance(MobileEquipmentState state, MobileHeroPresentation hero)
    {
        if (_released || _actor is null) return false;
        try
        {
            if (!state.Active || state.Hero != hero.Guid || hero.IsDead ||
                _actor.ModelPath != hero.ModelPath ||
                (state.FemaleDomain ? hero.AppearanceId != 10212 || hero.Gender != "female" : hero.AppearanceId != 1011 || hero.Gender != "male") ||
                _mobileAppearanceOwner is not null && (!ReferenceEquals(_mobileAppearanceOwner, state) ||
                    !ReferenceEquals(_mobileAppearanceIdentity, state.Identity) || !ReferenceEquals(_mobileAppearanceHero, hero)))
                throw new InvalidDataException("mobile_preview_owner_retired");
            _mobileAppearanceOwner = state; _mobileAppearanceIdentity = state.Identity; _mobileAppearanceHero = hero;
            if (_mobileAppearanceRevision == state.AppearanceRevision) return true;
            if (state.AppearanceRevision < 1 || state.AppearanceRevision < _mobileAppearanceRevision)
                throw new InvalidDataException("mobile_preview_appearance_revision");
            // Inventory106 and Begin/ACK revisions do not authorize appearance.
            // This exact projection is replaced only by initial82/checked417.
            var appearance = OrdinaryPlayerEquipmentAppearance.Select(state.AppearanceEquipment);
            if (appearance.UnmappedItems != 0) throw new InvalidDataException("mobile_preview_unmapped_equipment");
            _actor.ConfigureDirectSourceLocomotion();
            _actor.SetCombatTestEquipmentAppearance(appearance.Weapon);
            _actor.SetCombatTestClothingAppearance(appearance.UpperBody);
            if (_actor.EquippedAppearanceIdentity != (appearance.Weapon?.Identity ?? "unarmed") ||
                _actor.EquippedClothingResource != (appearance.UpperBody?.Resource ?? ""))
                throw new InvalidDataException("mobile_preview_equipment_not_loaded");
            _actor.UpdateState(Vector3.Zero, moving: false, dead: false, snap: true);
            _mobileAppearanceRevision = state.AppearanceRevision;
            MobileEquipmentPreviewDiagnostic = appearance.Diagnostic; return true;
        }
        catch (Exception error)
        {
            MobileEquipmentPreviewDiagnostic = error is InvalidDataException ? error.Message : error.GetType().Name;
            GD.PushWarning("MOBILE_ROLE_PREVIEW_FAILED " + MobileEquipmentPreviewDiagnostic);
            // Hide the entire candidate; never leave an old weapon/base substitute
            // looking like the authoritative equipment after a failed resource load.
            Release(); Visible = false; return false;
        }
    }
}
