using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Presentation only: the caller has already resolved the current target lifetime.
// Use the latest published row, never a predicted hit or cached selection HP.
internal static class NewConfiguredBasicAttackTargetText
{
    internal static string Format(NewConfiguredAll31HealthRow target) =>
        $"目标 {target.EntityId} · 气血 {target.Hp}/{target.MaxHp}";
}
