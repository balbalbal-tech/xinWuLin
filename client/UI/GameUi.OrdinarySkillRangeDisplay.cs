using System.Globalization;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // Pure presentation only. Business admits the exact selected target and parent
    // snapshot; null retires stale feedback. No scene setters or permission changes.
    internal static string OrdinarySkillRangeText(ActiveSkillRootRangeHint? hint)
    {
        if (hint is null)
            return "上次确认·主技能接取距离：待同步；不判断当前施放资格。";
        string skill = hint.SkillId.ToString(CultureInfo.InvariantCulture);
        string level = hint.SkillLevel.ToString(CultureInfo.InvariantCulture);
        string range = hint.UseRange.ToString(CultureInfo.InvariantCulture);
        return $"上次确认·主技能接取距离：{(hint.InRange ? "范围内" : "范围外")}（技能{skill}·等级{level}；原始范围{range}）\n仅为距离评价，非施放许可；不保证命中或子技能范围。";
    }
}
