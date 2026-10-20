using Jianxia2.Client.Business;
namespace Jianxia2.Client.World;
public partial class ActorView
{
    // Read-only QA observation uses the same socket/lifetime predicate as binding.
    internal bool Menu25SmokeEquipmentBound(CombatTestWeaponAppearance? expected) =>
        NativePresentation && expected is not null && EquippedAppearanceIdentity == expected.Identity &&
        HasCurrentWeaponAttachments(expected);
}
