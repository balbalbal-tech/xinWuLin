using Godot;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Func<bool>? MobileTaskJournalToggleRequested;
    private SourcePrefabView? _mobileTaskJournalPanel;
    private Control? _mobileTaskJournalRow;
    private Button? _mobileTaskJournalRefresh;
    private MobileTaskJournalDisplay? _mobileTaskJournalDisplay;
    internal bool MobileTaskJournalOpen => Page == "adventure" && _section == "mobile-task-journal" && ModalOpen &&
        _mobileTaskJournalPanel is { } panel && GodotObject.IsInstanceValid(panel) && ReferenceEquals(panel, _sourcePanel);

    internal void OpenMobileTaskJournal(Action refresh)
    {
        if (Page != "adventure" || ModalOpen && !MobileTaskJournalOpen) return;
        var panel = OpenRetainedPanel("LegacyQuestListForm", "mobile-task-journal", exclusiveTextureLifetime: true);
        _mobileTaskJournalPanel = panel; _mobileTaskJournalDisplay = null;
        panel.SetLegacyLayerOffset(1500);
        // No ordinary quest binding: all original actions start disabled.
        foreach (var (_, button) in panel.Buttons()) { button.Disabled = true; button.MouseFilter = MouseFilterEnum.Ignore; }
        foreach (string name in new[] { "$recommendQuest", "questReward", "$rewardTable", "$questRewardGrid?" }) panel.SetVisible(name, false);
        panel.SetVisible("$questInfo", true);
        if (panel.Object("$questListTable?") is { } table && panel.GridTemplate(table) is { } group)
        { TextIn(group, "$name", "当前已开放任务"); VisibleIn(group, "$showBtn", false); VisibleIn(group, "$hideBtn", false); }
        var grid = panel.Object("$Grid?") ?? throw new InvalidDataException("mobile_journal_source_grid");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_journal_source_row");
        template.Visible = false;
        _mobileTaskJournalRow = panel.CloneSubtree(template, grid); _mobileTaskJournalRow.Position = template.Position;
        VisibleIn(_mobileTaskJournalRow, "$SelectOnObj", true);
        foreach (var button in Tree(_mobileTaskJournalRow).OfType<Button>()) { button.Disabled = true; button.MouseFilter = MouseFilterEnum.Ignore; }
        // NEW read-only adapter of the original 120x30 action label; no abandon handler is installed.
        panel.SetText("$giveUpBtn", "【刷新】");
        _mobileTaskJournalRefresh = panel.Bind("$giveUpBtn", () =>
        { if (MobileTaskJournalOpen && ReferenceEquals(panel, _mobileTaskJournalPanel)) refresh(); }, "MobileTaskJournalRefresh");
        if (_mobileTaskJournalRefresh is { } buttonRefresh)
        { buttonRefresh.MouseFilter = MouseFilterEnum.Stop; buttonRefresh.TooltipText = "只查询服务器任务状态，不接取或交付"; }
        foreach (var close in panel.Objects("$closeBtn")) if (FirstButton(close) is { } button)
        { button.Disabled = false; button.MouseFilter = MouseFilterEnum.Stop; }
        if (panel.Object("Scroll View") is { } left) panel.MakePanelScroll(left, "MobileTaskJournalListScroll", true);
        if (panel.Object("$rightScrollView") is { } right) panel.MakePanelScroll(right, "MobileTaskJournalDetailScroll", true);
    }

    internal void UpdateMobileTaskJournal(MobileTaskJournalDisplay display)
    {
        if (!MobileTaskJournalOpen || _mobileTaskJournalPanel is not { } panel || _mobileTaskJournalDisplay == display) return;
        _mobileTaskJournalDisplay = display;
        if (_mobileTaskJournalRow is { } row) { row.Visible = display.Known; TextIn(row, "$name", display.Name); }
        panel.SetText("$questName", display.Name); panel.SetText("$questStatus", display.Status);
        panel.SetText("$questDesc", "NEW mobile只读任务记录\n" + display.Detail);
        if (_mobileTaskJournalRefresh is { } refresh) refresh.Disabled = !display.CanRefresh;
        if (panel.Object("$questInfo") is { } info) panel.ReflowSourceTable(info);
    }

    internal void CloseMobileTaskJournal()
    {
        if (MobileTaskJournalOpen) CloseModal();
        _mobileTaskJournalPanel = null; _mobileTaskJournalRow = null;
        _mobileTaskJournalRefresh = null; _mobileTaskJournalDisplay = null;
    }
}
