namespace Jianxia2.Client.Business;

// Read-only text projection. The existing per-slot business result is the only
// availability input; no resource, cooldown, learned-book or owner rule is copied.
internal static class MobileCombatSlotHint
{
    internal static string Common(string commonStatus) => "公共状态（不代表各技能可提交）：\n" + commonStatus;

    internal static string Compose(string commonStatus, bool allowed) => Common(commonStatus) + "\n" +
        (allowed ? "本技能：点击提交一次施放。" :
            "本技能当前不可提交；请等待服务器状态并满足现有施放条件。");
}
