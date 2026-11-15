// Explicit narrow compile surface. Object copied exactly from actual AdventureEnvelope;
// visual policy constants copied from actual ActiveSkillVisualAdapter. No engine/service doubles.
using System.Text.Json;
namespace Jianxia2.Client.Business { internal static class AdventureEnvelope {
    internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }
} }
namespace Jianxia2.Client.SkillVisual { internal static class ActiveSkillVisualAdapter {
 public const string Contract="new-gs35-l1-primary-type1-fetter-host-v1";
 public const string WholeContract="new-gs35-seven-whole-cast-v1";
 public const string OrdinaryContract=Jianxia2.Shared.OrdinaryCombatContract.Policy;
} }

namespace Jianxia2.Client.Business { internal static class ActiveSkillEnvelope {
internal static bool Ordinary(Jianxia2.Shared.ActiveSkillState s)=>s.Enabled&&!s.IsolatedQaProfile&&s.SkillId==35&&s.SkillLevel is 1 or 2&&s.CompatibilityPolicy==Jianxia2.Client.SkillVisual.ActiveSkillVisualAdapter.OrdinaryContract&&s.MovementSession.Length==Jianxia2.Shared.OrdinaryCombatContract.MovementSessionHexLength&&s.MovementSession.All(Uri.IsHexDigit)&&s.PositionRevision>=0;
} }
