using Jianxia2.Shared;

namespace Jianxia2.Client.UI;

/// <summary>NEW presentation-only hint for the server-projected native 11017 deadline.</summary>
public static class NativeBasicCooldownHint
{
    public static string Format(SkillState? skill, long estimatedServerUnixMs)
    {
        if (skill is null)
            return "自动普攻 · NEW 临时冷却提示不可用：服务器未提供 11017 状态（不表示已就绪）";

        long remaining = Math.Max(0, skill.ReadyAtUnixMs - estimatedServerUnixMs);
        return remaining > 0
            ? $"自动普攻 · NEW 临时冷却提示：服务器估算剩余 {Math.Ceiling(remaining / 100d) / 10:0.0} 秒"
            : "自动普攻 · NEW 临时冷却提示：服务器估算已就绪";
    }
}
