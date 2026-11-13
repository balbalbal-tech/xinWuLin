using Jianxia2.Shared.ConfiguredWorld;

namespace Jianxia2.Client.UI;

/// <summary>NEW source-preview presentation only. No quest state or execution authority.</summary>
public sealed class NewConfiguredNpcReadModel
{
    public sealed record Row(string Name, string Label, string Key, int Page, bool Enabled, bool Closes = false);
    public bool IsOpen { get; private set; }
    public bool Pending { get; private set; }
    public long Generation { get; private set; }
    public string Body { get; private set; } = "";
    public IReadOnlyList<Row> Rows { get; private set; } = Array.Empty<Row>();

    public void Show(NewConfiguredNpcReadResult result, bool quest1201InspectionEnabled = false, bool quest1202InspectionEnabled = false, bool quest1203InspectionEnabled = false, string? statusReasons = null, bool quest1204InspectionEnabled = false, IReadOnlySet<uint>? configuredInspectionQuests = null)
    {
        ArgumentNullException.ThrowIfNull(result);
        if(configuredInspectionQuests is not null&&(configuredInspectionQuests.Count>NewConfiguredTalkFamily.MaximumQuests||configuredInspectionQuests.Any(id=>id==0||id is 1201 or 1202 or 1203)))throw new InvalidDataException("normal_generic_inspection_catalog");
        if (result.Version != NewConfiguredNpcReadProtocol.Version || result.ExecutionEnabled ||
            result.ExecutionStatus != "unsupported-read-only" || result.Kind is not ("Menu" or "SourcePreview") ||
            result.Pages < 1 || result.Pages > 100000 || result.Page < 0 || result.Page >= result.Pages ||
            result.Lines is null || result.Choices is null || result.Lines.Length > NewConfiguredNpcReadProtocol.LinesPerPage ||
            result.Choices.Length > NewConfiguredNpcReadProtocol.ChoicesPerPage || result.NpcName is null ||
            result.Title is null || result.ChoiceKey is null || string.IsNullOrEmpty(result.MenuToken) ||
            result.Kind == "Menu" && result.ChoiceKey != "" || result.Kind == "SourcePreview" && result.ChoiceKey == "")
            throw new InvalidDataException("NEW NPC preview contract is invalid or not read-only.");
        if (result.Lines.Any(line => line is null || line.Length > NewConfiguredNpcReadProtocol.MaximumLineCharacters) ||
            result.Choices.Any(choice => choice is null || string.IsNullOrEmpty(choice.Key) || choice.Label is null || choice.Kind is null) ||
            result.Choices.Select(choice => choice.Key).Distinct(StringComparer.Ordinal).Count() != result.Choices.Length)
            throw new InvalidDataException("NEW NPC preview contains invalid source text or choices.");

        var rows = new List<Row>();
        for (int i = 0; i < result.Choices.Length; i++)
        {
            var choice = result.Choices[i];
            bool configuredInspection=configuredInspectionQuests?.Any(id=>choice.Key==$"quest:{id}:publisher"||choice.Key==$"quest:{id}:verifier")==true;
            bool inspection1204 = quest1204InspectionEnabled && choice.Key is "quest:1204:publisher" or "quest:1204:verifier";
            bool inspection1203 = quest1203InspectionEnabled && choice.Key is "quest:1203:publisher" or "quest:1203:verifier";
            bool inspection1202 = quest1202InspectionEnabled && choice.Key is "quest:1202:publisher" or "quest:1202:verifier";
            bool inspection = quest1201InspectionEnabled && choice.Key is "quest:1201:publisher" or "quest:1201:verifier";
            rows.Add(new("NewNpcReadChoice_" + i, (configuredInspection ? "[服务端任务核验] " : inspection1204 ? "[NEW1204 新角色核验] " : inspection1203 ? "[NEW1203 测试核验] " : inspection1202 ? "[NEW1202 核验入口] " : inspection ? "[NEW1201 核验入口] " : "[只读] ") + choice.Label, choice.Key, 0, true));
        }
        if (result.Page > 0) rows.Add(new("NewNpcReadPrevious", "上一页（只读）", result.ChoiceKey, result.Page - 1, true));
        if (result.Page + 1 < result.Pages) rows.Add(new("NewNpcReadNext", "下一页（只读）", result.ChoiceKey, result.Page + 1, true));
        if (result.Kind == "SourcePreview") rows.Add(new("NewNpcReadBack", "返回 NPC 源资料菜单", "", 0, true));
        rows.Add(new("NewNpcReadExecutionDisabled", configuredInspectionQuests is {Count:>0}
            ? "本菜单不执行；配置任务入口仅打开独立核验，接取/提交须另行确认并获服务器授权"
            : quest1204InspectionEnabled
            ? "本菜单不执行；NEW1204入口仅打开独立核验，接取/提交须另行确认并获服务器授权"
            : quest1203InspectionEnabled
            ? "本菜单不执行；1201/1202/1203须另行核验，1203仅NEW地点替代"
            : quest1202InspectionEnabled
            ? "本菜单不执行；1201/1202须另行核验，其余任务/功能仍只读"
            : quest1201InspectionEnabled
            ? "本菜单不执行；1201须另行核验，其余任务/功能未实现"
            : "接取 / 提交 / 功能执行：未实现，已禁用", "", 0, false));
        rows.Add(new("NewNpcReadClose", "关闭", "", 0, true, true));
        string body = result.Lines.Length == 0 ? "[源正文缺失；不生成替代对话]" : string.Join("\n", result.Lines);
        Body = result.NpcName + "\n" + result.Title + "\n" +
            $"NEW 只读源资料 · 第 {result.Page + 1}/{result.Pages} 页；不是可接任务状态\n" +
            (quest1203InspectionEnabled ? "NEW1203测试替代：暂不执行原陪同/战斗剧情，仅确认Guide2地点。1201/1202/1203入口均只打开独立服务端核验，接取/确认/提交须另行显式点击且获服务器授权；其他仍只读。\n" : quest1202InspectionEnabled ? "NEW 1201/1202入口仅打开独立服务端核验界面；不表示可接取/已完成。接取或提交须在任务界面明确点击且获服务器授权；其余任务和功能仍只读。\n" : quest1201InspectionEnabled ? "NEW 1201入口仅打开独立核验界面；不表示可接取/已完成，其余任务和功能仍只读。\n" : "") +
            "原 NGUI 色码适配显示；NpcName / PlayerName 占位符原样保留。\n" + body.Replace("\\n", "\n");
        if(configuredInspectionQuests is{Count:>0})Body+="\n标记为服务端任务核验的配置入口不表示已获资格：必须先读取当前角色/NPC状态，再由服务器授予每一步能力；其他来源菜单仍只读。";
        if(quest1204InspectionEnabled)Body+="\nNEW1204：此独立新角色模式的源任务核验入口；需在任务面板另行接取/确认最后对白/提交。旧只读状态列表不评估1204，以独立面板的服务端状态为准。";
        if (!string.IsNullOrEmpty(statusReasons)) Body += "\nNEW独立状态说明（不修改原资料，不产生任务权限）\n" + statusReasons;
        if (result.Kind == "Menu" && result.Choices.Length == 0) Body += "\nNEW · 本页没有来源选项；不代表没有任务，也不表示当前可接取或提交。";
        Rows = rows.AsReadOnly();
        Generation++;
        IsOpen = true;
        Pending = false;
    }

    public bool TryRead(long generation, string rowName, out string key, out int page)
    {
        key = ""; page = 0;
        if (!IsOpen || Pending || generation != Generation) return false;
        var row = Rows.FirstOrDefault(value => value.Name == rowName);
        if (row is null || !row.Enabled || row.Closes) return false;
        key = row.Key; page = row.Page; Pending = true; return true;
    }
    public bool CanClose(long generation) => IsOpen && generation == Generation;
    public void SetPending(bool pending) { if (IsOpen) Pending = pending; }
    public bool Close()
    {
        bool wasOpen = IsOpen;
        Generation++; IsOpen = false; Pending = false; Body = ""; Rows = Array.Empty<Row>();
        return wasOpen;
    }
}
