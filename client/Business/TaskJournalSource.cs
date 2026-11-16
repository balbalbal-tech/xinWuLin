using System.Text;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Original Unity QuestDesc data are unprovided. These are explicitly labelled
// GS dialogues, verified at build-time; they never decide task/reward state.
public static partial class TaskJournalSource
{
    private sealed record SourceRow(string Name, string FromNpc, string ToNpc, string Accept, string Finish);
    public static string? Name(int task) => Rows.TryGetValue(task, out var row) ? row.Name : null;
    public static string Description(StarterStoryTaskState task, string playerName, string gender)
    {
        if (!Rows.TryGetValue(task.TaskId, out var source) || source.Name != task.Name)
            return "本任务的原始说明尚未核实。";
        string Render(string raw, string npc) => PlainText(raw.Replace("NpcName", npc, StringComparison.Ordinal)
            .Replace("PlayerName", SafeName(playerName), StringComparison.Ordinal)
            .Replace("<sex>", gender == "female" ? "女侠" : "大侠", StringComparison.Ordinal));
        // Names describe the matched original record, not a current world contact.
        string text = "原始记录接取人物：" + PlainText(source.FromNpc) + "\n原始记录交付人物：" + PlainText(source.ToNpc) +
            "\n以上仅为原始记录，不表示人物当前在场或任务可接取、交付。\n\n原始接取对白：\n" +
            (source.Accept.Length == 0 ? "原文为空。" : Render(source.Accept, source.FromNpc));
        if (task.Completed && source.Finish.Length > 0) text += "\n\n原始交付对白：\n" + Render(source.Finish, source.ToNpc);
        text += "\n\n原文记录；其中旧版操作与当前临时规则可能不同。";
        text += task.TaskId switch
        {
            274 => "\n当前差异：7001/7002原动作待核实；拜访武师推进标记，不授予或验证轻功。",
            279 => "\n当前差异：7003原奖励待核实；仓库采用另行启用的NEW规则，不能据此原文认定已开放。",
            281 => "\n当前差异：头饰包需另行打开，使用NEW固定基础头饰规则；装备资格以行囊“核对NEW头饰”的服务器确认结果为准。",
            _ => ""
        };
        return text;
    }
    private static string SafeName(string value) => string.IsNullOrWhiteSpace(value) ? "少侠" :
        new string(value.Take(64).Where(c => !char.IsControl(c)).Select(c => c switch
        { '<' => '＜', '>' => '＞', '[' => '［', ']' => '］', _ => c }).ToArray());
    public static string PlainText(string value)
    {
        if (value is null || value.Length > 8192) return "原文超出显示范围，暂不显示。";
        // Only exact verified color syntax is removed. Preserve actual source
        // key labels (ctrl, Enter, F6) and malformed tags as inert plain text.
        value = value.Replace("<color=green>", "", StringComparison.Ordinal)
            .Replace("<color=yellow>", "", StringComparison.Ordinal).Replace("<color>", "", StringComparison.Ordinal);
        var result = new StringBuilder(value.Length);
        foreach (char character in value)
            if (!char.IsControl(character) || character == '\n' || character == '\t')
                result.Append(character switch { '<' => '＜', '>' => '＞', '[' => '［', ']' => '］', _ => character });
        return result.ToString();
    }
}
