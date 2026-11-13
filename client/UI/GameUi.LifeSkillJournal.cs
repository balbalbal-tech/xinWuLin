using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private readonly LifeSkillJournal _lifeSkillJournal = new();
    private readonly List<Control> _lifeSkillRows = [];
    private readonly Dictionary<int, (Control Row, Button Button)> _lifeSkillRowPool = [];
    private readonly Dictionary<Button, Action> _lifeSkillClicks = [];
    private SourcePrefabView? _lifeSkillPoolPanel;
    private bool _lifeSkillPoolFailed;
    private bool _lifeSkillList;
    private int _lifeSkillPage, _lifeSkillSelected;
    private string _lifeSkillSignature = "";
    private long _lifeSkillRowsRevision;
    private uint _lifeSkillCharacter;
    private int _lifeSkillGeneration;
    public void ObserveLifeSkillJournal(BusinessActorState? state, bool current, bool family1Adopted = false)
    {
        _lifeSkillJournal.Observe(state, current, family1Adopted);
        _lifeSkillCharacter = _lifeSkillJournal.Available ? state!.CharacterId : 0;
        _lifeSkillGeneration = _lifeSkillJournal.Available ? state!.Generation : 0;
        if (_lifeSkillList && OrdinaryCraftingOpen) RenderLifeSkillJournal();
    }
    private void OpenLifeSkillJournal()
    {
        if (!OrdinaryCraftingOpen) return;
        string previousSignature = _lifeSkillSignature;
        _lifeSkillList = true; _lifeSkillPage = 0; _lifeSkillSelected = 0;
        RenderLifeSkillJournal();
        if (_lifeSkillSignature == previousSignature && _craftingPanel is {} p &&
            GodotObject.IsInstanceValid(p))
        {
            // Returning to the list still clears the selected detail even when
            // its unchanged rows can be reused. Empty/unavailable hints remain.
            p.SetVisible("$ShengHuoFuskillPage?", false);
            PresentLifeSkillJournalDetails(p);
        }
    }
    private void RenderLifeSkillJournal()
    {
        if (_craftingPanel is not {} p || !GodotObject.IsInstanceValid(p) ||
            !ReferenceEquals(_lifeSkillPoolPanel, p)) return;
        _lifeSkillPage = Math.Clamp(_lifeSkillPage, 0, _lifeSkillJournal.PageCount - 1);
        string signature = $"{_lifeSkillCharacter}:{_lifeSkillGeneration}:{_lifeSkillJournal.Available}:{_lifeSkillJournal.UnavailableReason}:{_lifeSkillPage}:" + string.Join(";", _lifeSkillJournal.Rows.Select(s => $"{s.Id}:{s.Level}:{s.Maximum}"));
        if (_lifeSkillPoolFailed) return;
        if (_lifeSkillSignature == signature) return;
        try
        {
            var grid = p.Object("$fuSkillGrid?") ?? throw new InvalidDataException("life_skill_grid_missing");
            var template = p.GridTemplate(grid) ?? throw new InvalidDataException("life_skill_template_missing");
            ValidateLifeSkillRowPool(grid);
            RetireLifeSkillRows();
            long rowRevision = _lifeSkillRowsRevision;
            if (_craftingFamily is {} family && GodotObject.IsInstanceValid(family)) family.Visible = false;
            p.SetVisible("$ShengHuoFuskillPage?", false);
            var cell = p.GridCell(grid);
            int index = 0;
            foreach (var skill in _lifeSkillJournal.Page(_lifeSkillPage))
            {
                if (skill.Id is not (1 or 3)) throw new InvalidDataException("life_skill_row_id");
                if (!_lifeSkillRowPool.TryGetValue(skill.Id, out var entry))
                {
                    if (_lifeSkillRowPool.Count >= 2) throw new InvalidDataException("life_skill_row_capacity");
                    var created = p.CloneSubtree(template, grid);
                    var createdButton = FirstButton(created) ?? throw new InvalidDataException("life_skill_row_button_missing");
                    entry = (created, createdButton);
                    _lifeSkillRowPool.Add(skill.Id, entry);
                }
                var row = entry.Row; var button = entry.Button;
                row.Visible = false;
                button.Disabled = true;
                row.Position = new Vector2(0, index++ * cell.Y);
                TextIn(row, "$skillName", LifeSkillJournal.Name(skill.Id));
                TextIn(row, "$skillLevel", $"{skill.Level}级");
                TextIn(row, "$skillValue", $"等级上限 {skill.Maximum}");
                VisibleIn(row, "$ShulianSlider", false); VisibleIn(row, "$skillIcon", false);
                button.Name = "LifeSkillJournal_" + skill.Id;
                button.TooltipText = $"服务器已学习 · GS生活技能 {skill.Id}\n{skill.Level} / {skill.Maximum}" + (skill.Id == 1 ? "\n点击查看窝头制造（新增适配入口）" : "\nGS采集族0 · 表名“收耕”/对话名“桑耕”\n当前只读；采集执行尚未恢复");
                Action current = () => SelectLifeSkillJournalRow(p, button, rowRevision, skill.Id);
                _lifeSkillClicks.Add(button, current); button.Pressed += current;
                _lifeSkillRows.Add(row); button.Disabled = false; row.Visible = true;
            }
            PresentLifeSkillJournalDetails(p);
            if (p.Component<Button>("$lastBtn") is {} previous) previous.Disabled = _lifeSkillPage == 0;
            if (p.Component<Button>("$nextBtn") is {} next) next.Disabled = _lifeSkillPage + 1 >= _lifeSkillJournal.PageCount;
            _lifeSkillSignature = signature;
        }
        catch (Exception failure)
        {
            FailLifeSkillRows(p, failure);
            throw;
        }
    }
    private void ValidateLifeSkillRowPool(Control grid)
    {
        foreach (var entry in _lifeSkillRowPool.Values)
            if (!GodotObject.IsInstanceValid(entry.Row) || entry.Row.IsQueuedForDeletion() ||
                !entry.Row.IsInsideTree() || !ReferenceEquals(entry.Row.GetParent(), grid) ||
                !GodotObject.IsInstanceValid(entry.Button) || entry.Button.IsQueuedForDeletion() ||
                !entry.Button.IsInsideTree() ||
                !(ReferenceEquals(entry.Row, entry.Button) || entry.Row.IsAncestorOf(entry.Button)))
                throw new InvalidDataException("life_skill_row_pool_invalid");
    }
    private void RetireLifeSkillRows()
    {
        ++_lifeSkillRowsRevision;
        foreach (var (button, action) in _lifeSkillClicks)
            if (GodotObject.IsInstanceValid(button)) button.Pressed -= action;
        _lifeSkillClicks.Clear();
        foreach (var entry in _lifeSkillRowPool.Values)
        {
            entry.Button.Notification((int)Control.NotificationScrollBegin);
            entry.Button.Disabled = true; entry.Button.TooltipText = "";
            entry.Row.Visible = false;
        }
        _lifeSkillRows.Clear();
    }
    private void FailLifeSkillRows(SourcePrefabView panel, Exception failure)
    {
        if (ReferenceEquals(_lifeSkillPoolPanel, panel))
        { _lifeSkillPoolFailed = true; ++_lifeSkillRowsRevision; }
        try
        {
            // A presentation/partial-clone failure must not close a replacement
            // panel. Never allocate another row in this failed owning view.
            if (ReferenceEquals(_craftingPanel, panel) && ReferenceEquals(_sourcePanel, panel))
                CloseModal();
        }
        catch (Exception cleanupFailure)
        {
            try { failure.Data["LifeSkillRowCleanupFailure"] = cleanupFailure; }
            catch { }
        }
    }
    private void ClearLifeSkillPanelState(SourcePrefabView panel)
    {
        if (!ReferenceEquals(_lifeSkillPoolPanel, panel)) return;
        ++_lifeSkillRowsRevision;
        foreach (var (button, action) in _lifeSkillClicks)
            if (GodotObject.IsInstanceValid(button)) button.Pressed -= action;
        _lifeSkillPoolPanel = null; _lifeSkillPoolFailed = false;
        _lifeSkillRows.Clear(); _lifeSkillRowPool.Clear(); _lifeSkillClicks.Clear();
        _lifeSkillList = false; _lifeSkillPage = 0; _lifeSkillSelected = 0; _lifeSkillSignature = "";
    }
    private bool LifeSkillJournalPanelCurrent(SourcePrefabView panel) =>
        _lifeSkillList && OrdinaryCraftingOpen && ReferenceEquals(_craftingPanel, panel) &&
        ReferenceEquals(_sourcePanel, panel) && GodotObject.IsInstanceValid(panel) &&
        !panel.IsQueuedForDeletion() && panel.IsInsideTree() && panel.IsVisibleInTree();
    private void SelectLifeSkillJournalRow(SourcePrefabView panel, Button button, long rowRevision, int skillId)
    {
        if (!LifeSkillJournalPanelCurrent(panel) || rowRevision != _lifeSkillRowsRevision ||
            !GodotObject.IsInstanceValid(button) || button.IsQueuedForDeletion() ||
            !button.IsInsideTree() || !button.IsVisibleInTree() || button.Disabled || !panel.IsAncestorOf(button) ||
            !_lifeSkillJournal.Rows.Any(skill => skill.Id == skillId)) return;
        if (skillId == 1) { OpenOrdinaryCrafting(); return; }
        _lifeSkillSelected = skillId;
        // Selection changes only the detail. Keep the unchanged rows and their
        // SourcePrefab registrations; real snapshot/page changes rebind the pool.
        PresentLifeSkillJournalDetails(panel);
    }
    private void PresentLifeSkillJournalDetails(SourcePrefabView p)
    {
        if (_lifeSkillJournal.Rows.FirstOrDefault(s => s.Id == _lifeSkillSelected) is {} selected)
        {
            p.SetVisible("$ShengHuoFuskillPage?", true);
            p.SetVisible("$SkiiShengcanPage?", false); p.SetVisible("$SkiiCaijiPage?", false);
            if (p.Object("$ShengHuoFuskillPage?") is {} selectedDetails)
                SetLifeSkillDetailTitle(selectedDetails, $"{LifeSkillJournal.Name(selected.Id)} · {selected.Level}级 / 上限{selected.Maximum}");
        }
        // Empty/unknown state uses the original detail title; no fake skill row.
        if (_lifeSkillJournal.Rows.Count == 0)
        {
            p.SetVisible("$ShengHuoFuskillPage?", true);
            p.SetVisible("$SkiiShengcanPage?", false); p.SetVisible("$SkiiCaijiPage?", false);
            if (p.Object("$ShengHuoFuskillPage?") is {} details)
                SetLifeSkillDetailTitle(details, _lifeSkillJournal.Available ? "尚未学习生活技能" : _lifeSkillJournal.UnavailableReason);
        }
    }
    private static void SetLifeSkillDetailTitle(Control details, string text)
    {
        // Only the admitted read-only title is used. Hide the source recipe
        // sidebar and unbound body instead of presenting an empty recipe form.
        VisibleIn(details, "Rgiht", false);
        if (SourcePrefabView.ChildNamed(details, "Bg") is {} background)
        {
            VisibleIn(background, "bg", false); VisibleIn(background, "subbg", false);
        }
        if (SourcePrefabView.ChildComponent<Label>(details, "$titleName") is not {} label) return;
        // Keep the source's fixed-width shrink-to-fit title. Detailed numeric
        // values stay in the source row and tooltip, not a clipped long heading.
        string heading = text.StartsWith("桑耕") ? "桑耕" : text == "尚未学习生活技能" ? "未学习" :
            text.Contains("来源") ? "待核实" : text.Contains("保存") ? "待保存" : "同步中";
        label.TooltipText = text;
        SourcePrefabView.SetSourceText(label, heading);
    }
    private void BindLifeSkillJournal(SourcePrefabView p)
    {
        if (ReferenceEquals(_lifeSkillPoolPanel, p)) return;
        if (_lifeSkillPoolPanel is {} previousPanel) ClearLifeSkillPanelState(previousPanel);
        _lifeSkillPoolPanel = p; _lifeSkillPoolFailed = false;
        ++_lifeSkillRowsRevision;
        _lifeSkillList = false; _lifeSkillPage = 0; _lifeSkillSelected = 0; _lifeSkillSignature = "";
        p.TreeExiting += () => ClearLifeSkillPanelState(p);
        p.Bind("$lastBtn", () => { if (LifeSkillJournalPanelCurrent(p) && _lifeSkillPage > 0) { _lifeSkillPage--; RenderLifeSkillJournal(); } }, "LifeSkillJournalPrevious");
        p.Bind("$nextBtn", () => { if (LifeSkillJournalPanelCurrent(p) && _lifeSkillPage + 1 < _lifeSkillJournal.PageCount) { _lifeSkillPage++; RenderLifeSkillJournal(); } }, "LifeSkillJournalNext");
    }
    private void ResetLifeSkillJournal()
    {
        try
        {
            if (_lifeSkillPoolPanel is {} p)
            {
                try
                {
                    var grid = p.Object("$fuSkillGrid?") ?? throw new InvalidDataException("life_skill_grid_missing");
                    ValidateLifeSkillRowPool(grid);
                    RetireLifeSkillRows();
                }
                catch (Exception failure) { FailLifeSkillRows(p, failure); throw; }
            }
        }
        finally
        {
            ++_lifeSkillRowsRevision; _lifeSkillCharacter = 0; _lifeSkillGeneration = 0;
            _lifeSkillJournal.Clear(); _lifeSkillList = false; _lifeSkillRows.Clear(); _lifeSkillSignature = ""; _lifeSkillPage = 0; _lifeSkillSelected = 0;
            // A live panel keeps its allocation ledger. Reset must not permit
            // another clone for IDs already allocated in this same view.
        }
    }
}
