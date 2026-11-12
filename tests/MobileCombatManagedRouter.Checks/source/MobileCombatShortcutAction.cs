namespace Jianxia2.Client.Business;

// Presentation routing only. The castable set is the existing business result;
// this model neither recomputes that qualification nor interprets error codes.
internal readonly record struct MobileCombatShortcutAction(bool Handled, bool RequestCast, int Skill, string Message)
{
    internal static MobileCombatShortcutAction Resolve(MobileCombatShortcutBook book, int slot,
        IReadOnlySet<int> castable, string? currentReason)
    {
        if (book.Resolve(slot) is not { } skill) return default;
        if (castable.Contains(skill)) return new(true, true, skill, "");
        return new(true, false, skill, string.IsNullOrWhiteSpace(currentReason)
            ? "当前技能状态尚不可提交，具体原因未同步；请等待服务器状态。" : currentReason);
    }
}
