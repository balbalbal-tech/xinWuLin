using System.Globalization;

namespace Jianxia2.Client.UI;

// NEW finite display adapter. No threshold lookup, level mutation or client-side progression.
public sealed record MobileExperienceDisplay(string Text, string Detail, double? Fraction)
{
    public static MobileExperienceDisplay Project(bool heroKnown, int? level, long? experience,
        bool growthAccepted, long? nextCost, Jianxia2.Shared.MobileTaskFlowExperienceDomain? taskFlowDomain = null)
    {
        string Number(long? value) => value?.ToString(CultureInfo.InvariantCulture) ?? "—";
        if (!heroKnown) return new("经验 — · 阈值未知", "等待当前角色的服务器等级和经验；旧角色数据不显示。", null);
        string prefix = "经验 " + Number(experience);
        string actual = $"当前服务器等级 {Number(level)}；经验 {Number(experience)}。";
        if (experience is < 0 || level is < 1)
            return new(prefix + " · 范围异常", actual + "收到非法等级或负经验，不裁值、不计算百分比。", null);
        if (!growthAccepted)
            return new(prefix + " · 阈值未知", actual + "当前会话未确认有限成长能力，下一等级阈值未知。", null);
        if (level is null || experience is null)
            return new(prefix + " · 等待同步", actual + "当前等级或经验未知，不计算百分比。", null);
        if(taskFlowDomain is not null)
        {
            if(level is not(1 or 2)||!taskFlowDomain.Contains(experience.Value))
                return new(prefix+" · 范围异常",actual+"超出本次服务器协商的任务奖励范围，不裁值。",null);
            return new(prefix+(level==2?" · 当前2级上限":experience>=10?" · 可请求手动升级":" · 未满足1→2成本"),actual+"任务v2按实际奖励收据累计；1→2仍需10经验，不自动升级、不扣除多余经验。",null);
        }
        if (level is not (1 or 2) || experience > 10)
            return new(prefix + " · 范围异常", actual + "超出已验证的本测试范围：等级1至2，经验0至10。不裁值、不计算百分比。", null);
        if (level == 2)
            return new(prefix + " · 测试2级上限", actual + "本测试只开放1级升至2级；已到当前测试上限。下一等级阈值未知，不显示下一等级进度。", null);
        if (nextCost is null)
            return new(prefix + " · 阈值未知", actual + "尚无本次已协商的1→2升级成本，不计算百分比。", null);
        if (nextCost != 10 || experience > nextCost)
            return new(prefix + " · 范围异常", actual + $"当前升级成本 {Number(nextCost)}，已验证1→2成本为10。数值不匹配，不裁值、不计算百分比。", null);
        double fraction = experience.Value / (double)nextCost.Value; // Both checked above; no clamp.
        return new(prefix + " / " + Number(nextCost) + "（1→2）",
            actual + $"当前已协商的NEW有限1→2成本 {Number(nextCost)}。达到成本也不会自动升级；可在背包角色页手动请求，服务器最终决定。", fraction);
    }
}
