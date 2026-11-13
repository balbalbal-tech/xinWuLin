using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private readonly LifeSkillJournal _lifeSkillJournal = new();
    private readonly List<Control> _lifeSkillRows = [];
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
        if (_craftingPanel is not {} p || !GodotObject.IsInstanceValid(p)) return;
        _lifeSkillPage = Math.Clamp(_lifeSkillPage, 0, _lifeSkillJournal.PageCount - 1);
        string signature = $"{_lifeSkillCharacter}:{_lifeSkillGeneration}:{_lifeSkillJournal.Available}:{_lifeSkillJournal.UnavailableReason}:{_lifeSkillPage}:" + string.Join(";", _lifeSkillJournal.Rows.Select(s => $"{s.Id}:{s.Level}:{s.Maximum}"));
        if (_lifeSkillSignature == signature) return;
        _lifeSkillSignature = signature;
        long rowRevision = ++_lifeSkillRowsRevision;
        foreach (var row in _lifeSkillRows) if (GodotObject.IsInstanceValid(row)) { row.GetParent()?.RemoveChild(row); row.QueueFree(); }
        _lifeSkillRows.Clear();
        if (_craftingFamily is {} family && GodotObject.IsInstanceValid(family)) family.Visible = false;
        p.SetVisible("$ShengHuoFuskillPage?", false);
        if (p.Object("$fuSkillGrid?") is not {} grid || p.GridTemplate(grid) is not {} template) return;
        var cell = p.GridCell(grid);
        int index = 0;
        foreach (var skill in _lifeSkillJournal.Page(_lifeSkillPage))
        {
            var row = p.CloneSubtree(template, grid); _lifeSkillRows.Add(row);
            row.Position = new Vector2(0, index++ * cell.Y);
            TextIn(row, "$skillName", LifeSkillJournal.Name(skill.Id));
            TextIn(row, "$skillLevel", $"{skill.Level}级");
            TextIn(row, "$skillValue", $"等级上限 {skill.Maximum}");
            VisibleIn(row, "$ShulianSlider", false); VisibleIn(row, "$skillIcon", false);
            if (FirstButton(row) is {} button)
            {
                button.Name = "LifeSkillJournal_" + skill.Id;
                button.Disabled = false;
                button.TooltipText = $"服务器已学习 · GS生活技能 {skill.Id}\n{skill.Level} / {skill.Maximum}" + (skill.Id == 1 ? "\n点击查看窝头制造（新增适配入口）" : skill.Id == 3 ? "\nGS采集族0 · 表名“收耕”/对话名“桑耕”\n当前只读；采集执行尚未恢复" : "\n分类未闭合 · 仅显示服务器记录");
                button.Pressed += () => SelectLifeSkillJournalRow(p, button, rowRevision, skill.Id);
            }
        }
        PresentLifeSkillJournalDetails(p);
        if (p.Component<Button>("$lastBtn") is {} previous) previous.Disabled = _lifeSkillPage == 0;
        if (p.Component<Button>("$nextBtn") is {} next) next.Disabled = _lifeSkillPage + 1 >= _lifeSkillJournal.PageCount;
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
        // SourcePrefab registrations; real snapshot/page changes still rebuild.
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
        ++_lifeSkillRowsRevision;
        _lifeSkillList = false; _lifeSkillPage = 0; _lifeSkillSelected = 0; _lifeSkillSignature = ""; _lifeSkillRows.Clear();
        p.Bind("$lastBtn", () => { if (LifeSkillJournalPanelCurrent(p) && _lifeSkillPage > 0) { _lifeSkillPage--; RenderLifeSkillJournal(); } }, "LifeSkillJournalPrevious");
        p.Bind("$nextBtn", () => { if (LifeSkillJournalPanelCurrent(p) && _lifeSkillPage + 1 < _lifeSkillJournal.PageCount) { _lifeSkillPage++; RenderLifeSkillJournal(); } }, "LifeSkillJournalNext");
    }
    private void ResetLifeSkillJournal()
    {
        ++_lifeSkillRowsRevision; _lifeSkillCharacter = 0; _lifeSkillGeneration = 0;
        _lifeSkillJournal.Clear(); _lifeSkillList = false; _lifeSkillRows.Clear(); _lifeSkillSignature = ""; _lifeSkillPage = 0; _lifeSkillSelected = 0;
    }
}
