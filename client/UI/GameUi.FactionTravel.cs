using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action<FactionTravelMenu>? FactionTravelChosen, FactionTravelQuestJournalRequested;
    public event Action? FactionTravelClosed, FactionTravelRetryLoad, FactionTravelRecoveryReturn, FactionTravelNavigation;
    private long _factionTravelUiEpoch;
    private bool _factionTravelRendering;
    private FactionTravelMenu? _factionTravelMenu;
    private (bool Allowed, string Binding)? _factionTravelFailure;
    public string FactionTravelText { get; private set; } = "";
    public bool FactionTravelOpen => _section == "faction-travel";
    private string _factionTravelQuestSummary = "";
    private bool _factionTravelQuestJournal;
    public void ShowFactionTravelMenu(FactionTravelMenu menu, string actor, string questSummary = "", bool allowQuestJournal = false)
    {
        if (FactionTravelOpen && ReferenceEquals(menu, _factionTravelMenu) &&
            questSummary == _factionTravelQuestSummary && allowQuestJournal == _factionTravelQuestJournal) return;
        _factionTravelMenu = menu; _factionTravelFailure = null;
        _factionTravelQuestSummary = questSummary; _factionTravelQuestJournal = allowQuestJournal;
        string name = menu.NpcKey == FactionTravelContract.Guide ? "门派接引人" : "净圆";
        string text = menu.Action == FactionTravelContract.Depart ? "前往少林。" :
            "返回本次出发地（NEW临时规则）。\n恢复本次去程记录的位置与战斗状态。此选项不同于净圆原有前往汴京的路线。";
        if (questSummary.Length > 0) text += "\n" + questSummary;
        var options = new List<(string Text, string Name, Action Action)> {
            (menu.Action == FactionTravelContract.Depart ? "前往少林" : "返回本次出发地（NEW临时规则）", "FactionTravelCommit", () => {
                if (ReferenceEquals(menu, _factionTravelMenu)) FactionTravelChosen?.Invoke(menu);
            }) };
        if (allowQuestJournal) options.Add(("查看任务283记录", "FactionTravelQuestJournal", () => {
            if (ReferenceEquals(menu, _factionTravelMenu)) FactionTravelQuestJournalRequested?.Invoke(menu);
        }));
        options.Add(("离开", "FactionTravelClose", () => FactionTravelClosed?.Invoke()));
        RenderFactionTravel(name, actor, text, options);
    }
    public void ShowFactionTravelLoadFailure(bool recoveryReturnAllowed, string loadBinding)
    {
        if (FactionTravelOpen && _factionTravelMenu is null && _factionTravelFailure == (recoveryReturnAllowed, loadBinding)) return;
        _factionTravelMenu = null; _factionTravelFailure = (recoveryReturnAllowed, loadBinding);
        var options = new List<(string Text, string Name, Action Action)> {
            ("重新载入地图", "FactionTravelRetryLoad", () => FactionTravelRetryLoad?.Invoke()) };
        if (recoveryReturnAllowed) options.Add(("返回本次出发地（NEW恢复规则）", "FactionTravelRecoveryReturn", () => FactionTravelRecoveryReturn?.Invoke()));
        options.Add(("返回角色列表", "FactionTravelLeave", () => AdventureLeaveRequested?.Invoke()));
        RenderFactionTravel("地图载入", "", recoveryReturnAllowed ?
            "少林场景未能载入。可以重试，或按本次已保存的旅程返回出发地（NEW临时恢复规则）。" :
            "地图未能载入。请修复资源后重试，或返回角色列表。", options);
    }
    private void RenderFactionTravel(string npc, string actor, string text, IReadOnlyList<(string Text, string Name, Action Action)> options,bool exclusiveTextureLifetime=false)
    {
        if (Page != "adventure") return;
        long epoch = ++_factionTravelUiEpoch; FactionTravelText = text;
        if (WantedEnvelopeProbeOnly) { _section = "faction-travel"; return; }
        _factionTravelRendering = true;
        try
        {
            var panel = OpenRetainedPanel("LegacyNpcMainWindow", "faction-travel",exclusiveTextureLifetime:exclusiveTextureLifetime); panel.Bind("$bgBtn", () => { });
            var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("travel_source_grid");
            var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("travel_source_option"); template.Visible = false;
            var rich = panel.SetRichText("$connectLbl", GsText(text), npc, actor);
            Rect2? original = panel.PanelClip(grid); Rect2 bounds = original ?? default; float row = panel.GridCell(grid).Y;
            if (rich is not null && original is Rect2 clip)
            {
                rich.Name = "FactionTravelText"; var owner = (Control)rich.GetParent();
                var rect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
                float shown = Math.Min(rich.Size.Y, Math.Max(30, grid.Position.Y + clip.End.Y - rect.Position.Y - 17 - row));
                var content = new Control { Name = "FactionTravelTextContent", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
                owner.AddChild(content); rich.Reparent(content, false); rich.Position = Vector2.Zero;
                var scroll = panel.MakeScroll(owner, new Rect2(content.Position, new Vector2(rich.Size.X, shown)), content, "FactionTravelTextScroll");
                scroll.ZIndex = rich.ZIndex; scroll.ZAsRelative = false;
                float top = rect.Position.Y + shown + 17 - grid.Position.Y;
                bounds = new Rect2(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
            }
            for (int i = 0; i < options.Count; i++)
            {
                var option = options[i]; var slot = panel.CloneSubtree(template, grid);
                slot.Position = template.Position + new Vector2(0, bounds.Position.Y - (original?.Position.Y ?? 0) + i * row);
                TextIn(slot, "$nameLbl", option.Text);
                var button = FirstButton(slot) ?? throw new InvalidDataException("travel_source_button");
                button.Name = option.Name; button.TooltipText = option.Text;
                button.Pressed += () => { if (FactionTravelOpen && epoch == _factionTravelUiEpoch) option.Action(); };
            }
            if (original is not null)
            {
                var content = new Control { Name = "FactionTravelOptions", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(content);
                foreach (var child in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray())
                { var position = child.Position; child.Reparent(content, false); child.Position = position; }
                panel.MakeScroll(grid, bounds, content, "FactionTravelOptionsScroll");
            }
        }
        finally { _factionTravelRendering = false; }
    }
    private void FactionTravelModalClosing()
    {
        if (_factionTravelRendering) return;
        if (!FactionTravelOpen) { FactionTravelNavigation?.Invoke(); return; }
        _factionTravelUiEpoch++; _factionTravelMenu = null; _factionTravelFailure = null; FactionTravelClosed?.Invoke();
    }
    public void CloseFactionTravelLocally()
    {
        _factionTravelUiEpoch++; _factionTravelMenu = null; _factionTravelFailure = null; FactionTravelText = "";
        if (!FactionTravelOpen) return;
        _factionTravelRendering = true;
        try { CloseModal(); if (WantedEnvelopeProbeOnly) _section = ""; }
        finally { _factionTravelRendering = false; }
    }
}
