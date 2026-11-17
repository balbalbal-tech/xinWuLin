using Jianxia2.Shared;

namespace Jianxia2.Client.Business;

// Client UX only: an admitted, matching server projection can prevent an
// obviously out-of-range cast attempt. The host remains the cast authority.
internal static class OrdinarySkillRangeHintGate
{
    internal static bool CanAttempt(int skillId, ActiveSkillRootRangeHint? hint)
        => hint is null || hint.SkillId != skillId || hint.InRange;
}
