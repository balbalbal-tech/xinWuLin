using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // NEW test-service projection. The learned list is never inferred from the
    // Unity catalogue. Source JiBenPage/SpellChoseForm own the retained artwork.
    public event Action<int,int>? CombatTestSkillCastRequested;
    private readonly CombatTestSkillBook _combatTestSkillBook = new();
    private SourcePrefabView? _combatTestSkillPanel;
    private Control? _combatTestSkillPage, _combatTestChoice;
    private SourceScrollRegion? _combatTestRowsScroll, _combatTestLevelsScroll;
    private readonly List<Control> _combatTestSkillRows = [], _combatTestLevelRows = [];
    private readonly Dictionary<Button,Action> _combatTestPanelClicks = [];
    private bool _combatTestSkillSuspended = true;
    private long _combatTestRowsEpoch, _combatTestChoiceEpoch;
    public bool CombatTestSkillsAvailable => !_combatTestSkillSuspended && _combatTestSkillBook.Ready;
    public bool CombatTestSkillsOpen => _section == "combat-test-skills" && ModalOpen;
    public IReadOnlyList<CombatTestSkillBinding?> CombatTestSkillBindings => _combatTestSkillBook.Bindings;
    private static long CombatTestUiNow => (long)Time.GetTicksMsec();

    public bool ObserveCombatTestSkills(CombatTestSkillBookSnapshot snapshot)
    {
        var old = _combatTestSkillBook.Snapshot;
        if (!_combatTestSkillBook.Observe(snapshot)) return false;
        if (old is not null && (old.CharacterId != snapshot.CharacterId || old.Generation != snapshot.Generation || old.MovementSession != snapshot.MovementSession)) RetireCombatTestSkillHud();
        _combatTestSkillSuspended = !snapshot.Saved;
        RefreshCombatTestSkillsHud();
        if (CombatTestSkillsOpen) RenderCombatTestSkillRows();
        return true;
    }
    public bool UpdateCombatTestSkillGates(long revision, long sequence, IReadOnlyList<CombatTestSkillGate> gates, bool intentResolved)
    {
        if (!_combatTestSkillBook.UpdateGates(revision, sequence, gates, CombatTestUiNow, intentResolved)) return false;
        bool wasSuspended = _combatTestSkillSuspended;
        _combatTestSkillSuspended = false;
        if (wasSuspended && CombatTestSkillsOpen) RenderCombatTestSkillRows();
        RefreshCombatTestSkillsHud();
        return true;
    }
    public void SuspendCombatTestSkills()
    {
        if (_combatTestSkillSuspended) return;
        _combatTestSkillSuspended = true; _combatTestSkillBook.Suspend();
        if (_combatTestChoice is {} choice && GodotObject.IsInstanceValid(choice)) choice.Visible = false;
        RefreshCombatTestSkillsHud();
        if (CombatTestSkillsOpen) RenderCombatTestSkillRows();
    }
    public void ResetCombatTestSkills()
    {
        _combatTestSkillSuspended = true; _combatTestSkillBook.Clear();
        if (CombatTestSkillsOpen) CloseModal();
        _combatTestSkillPanel = null; _combatTestSkillPage = _combatTestChoice = null;
        _combatTestSkillRows.Clear(); _combatTestLevelRows.Clear(); _combatTestPanelClicks.Clear();
        _combatTestRowsScroll = _combatTestLevelsScroll = null;
        RetireCombatTestSkillHud();
    }
    private bool CombatTestPanelCurrent(SourcePrefabView panel) =>
        CombatTestSkillsOpen && ReferenceEquals(_sourcePanel, panel) && ReferenceEquals(_combatTestSkillPanel, panel) &&
        GodotObject.IsInstanceValid(panel) && !panel.IsQueuedForDeletion();
    private bool CombatTestPanelEpoch(SourcePrefabView panel, long epoch) =>
        CombatTestPanelCurrent(panel) && CombatTestSkillsAvailable && _combatTestSkillBook.Epoch == epoch;
    private void BindCombatTestPanelClick(Button button, Action action, string name)
    {
        if (_combatTestPanelClicks.Remove(button, out var old)) button.Pressed -= old;
        button.Name = name; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
        button.Pressed += action; _combatTestPanelClicks[button] = action;
    }
    private static void CombatTestSourceCaption(Control control, string text)
    {
        foreach (var label in Tree(control).OfType<Label>()) SourcePrefabView.SetSourceText(label, text);
    }
    private static Texture2D? CombatTestKnownIcon(CombatTestSkillView? skill) => CombatTestSkillIcons.Get(skill);
    private static Texture2D? CombatTestDisplayIcon(CombatTestSkillView? skill) => skill is null ? null : CombatTestKnownIcon(skill) ?? CombatTestSkillIcons.GetUnmappedIcon();
    private static string CombatTestIconDescription(CombatTestSkillView skill) =>
        CombatTestSkillIcons.TryResolve(skill,out var identity) ? identity!.FamilyIcon
            ? "源系列图（GS"+identity.SourceGsSkillId+"）；当前派生技能无独立图标映射" : "已核原客户端技能图"
            : "原通用技能图；当前技能图标未对应";

    private static string CombatTestExecutionText(CombatTestSkillView skill) => skill.Passive ? "被动 · 仅已学习" :
        skill.Supported && skill.ExecutionKind == "test-proxy-single-impact" ? "测试代理执行" : "仅已学习 · 未实现施放";

    public void ShowCombatTestSkills()
    {
        if (Page != "adventure" || !CombatTestSkillsAvailable) return;
        // Exclusive lifetime is opt-in only for this independent modal. Its
        // graphics are never moved to the HUD and shared SourceIcons stay shared.
        var panel = OpenRetainedPanel("LegacySkillForm", "combat-test-skills", exclusiveTextureLifetime:true);
        _combatTestSkillPanel = panel; panel.SetLegacyLayerOffset(1500);
        _combatTestPanelClicks.Clear(); _combatTestSkillRows.Clear(); _combatTestLevelRows.Clear();
        foreach (var (_, button) in panel.Buttons()) button.Disabled = true;
        foreach (var page in new[]{"$jinJiePage?","$miJiPage?","$fuMiJiPage?","$shengHuoPage?"}) panel.SetVisible(page, false);
        panel.SetVisible("$jiBenPage?", true);
        _combatTestSkillPage = panel.Object("$jiBenPage?") ?? throw new InvalidDataException("combat_test_skill_source_page_missing");
        _combatTestChoice = SourcePrefabView.ChildNamed(_combatTestSkillPage, "$SpellChoseForm?") ?? throw new InvalidDataException("combat_test_skill_source_choice_missing");
        _combatTestChoice.Visible = false;
        foreach (var rootClose in panel.Objects("$closeBtn"))
            if (FirstButton(rootClose) is {} close) close.Disabled = false;
        // SourcePanels' generic close observes this metadata at invocation time.
        // Keep its identity fence and all other listeners; never disconnect all.
        foreach (var close in Tree(_combatTestChoice).Where(c => c.HasMeta("unity_name") && c.GetMeta("unity_name").AsString() == "$CloseBtn"))
            if (FirstButton(close) is {} button)
            {
                button.SetMeta("combat_test_choice_close", true); button.Disabled = false;
                BindCombatTestPanelClick(button, () => { if (CombatTestPanelCurrent(panel)) _combatTestChoice!.Visible = false; }, "CombatTestChoiceClose");
            }
        BindTab("$jiBenBtn", "全部", "CombatTestSkillFilterAll", () => _combatTestSkillBook.SetFilter(0, false));
        BindTab("$jinJieBtn", "门派", "CombatTestSkillFilterFaction", () => _combatTestSkillBook.CycleFaction(1));
        BindTab("$miJiBtn", "可执行", "CombatTestSkillFilterSupported", () => _combatTestSkillBook.SetFilter(_combatTestSkillBook.FactionFilter, !_combatTestSkillBook.SupportedOnly));
        BindTab("$fuMiJiBtn", "上一页", "CombatTestSkillPreviousPage", () => _combatTestSkillBook.ChangePage(-1));
        BindTab("$shengHuoBtn", "下一页", "CombatTestSkillNextPage", () => _combatTestSkillBook.ChangePage(1));
        var list = SourcePrefabView.ChildNamed(_combatTestSkillPage, "ItemsView") ?? throw new InvalidDataException("combat_test_skill_source_scroll_missing");
        _combatTestRowsScroll = panel.MakePanelScroll(list, "CombatTestSkillRowsScroll");
        ConfigureCombatTestSkillList(panel,_combatTestSkillPage,list,_combatTestRowsScroll);
        var levelPanel = _combatTestChoice.GetChildren().OfType<Control>().FirstOrDefault(c => c.HasMeta("unity_name") && c.GetMeta("unity_name").AsString() == "panel")
            ?? throw new InvalidDataException("combat_test_skill_source_levels_missing");
        _combatTestLevelsScroll = panel.MakePanelScroll(levelPanel, "CombatTestSkillLevelsScroll");
        panel.TreeExiting += () =>
        {
            if (!ReferenceEquals(_combatTestSkillPanel, panel)) return;
            _combatTestSkillPanel = null; _combatTestSkillPage = _combatTestChoice = null;
            _combatTestPanelClicks.Clear(); _combatTestSkillRows.Clear(); _combatTestLevelRows.Clear();
        };
        RenderCombatTestSkillRows();RefreshCombatTestSkillsHud();
        void BindTab(string source, string caption, string name, Action change)
        {
            var owner = panel.Object(source) ?? throw new InvalidDataException("combat_test_skill_source_tab_missing:"+source);
            CombatTestSourceCaption(owner, caption);
            if (FirstButton(owner) is not {} button) throw new InvalidDataException("combat_test_skill_source_tab_button_missing");
            button.Disabled = false; button.ToggleMode = false; button.ButtonGroup = null;
            button.TooltipText = "NEW服务端测试列表筛选/分页；沿用原技能页控件";
            BindCombatTestPanelClick(button, () => { if (!CombatTestPanelCurrent(panel) || !CombatTestSkillsAvailable) return; change(); RenderCombatTestSkillRows(); }, name);
        }
    }
    private void RenderCombatTestSkillRows()
    {
        if (_combatTestSkillPanel is not {} panel || !CombatTestPanelCurrent(panel) || _combatTestSkillPage is not {} page) return;
        var book = _combatTestSkillBook; long epoch = book.Epoch, rowsToken = ++_combatTestRowsEpoch; _combatTestChoiceEpoch++;
        if (_combatTestChoice is {} choice) choice.Visible = false;
        foreach (string name in new[]{"$SpellSkillTable","$NextDetail","$UpdataNeed"}) VisibleIn(page, name, false);
        TextIn(page, "$info", CombatTestSkillsAvailable ?
            $"已学{book.Snapshot!.Skills.Count} · {(book.FactionFilter==0?"全部门派":"门派"+book.FactionFilter)} · {(book.SupportedOnly?"可执行":"全部")} · {book.Page+1}/{book.PageCount}页\n点技能选等级和快捷槽 · 滚轮翻阅" : "等待服务器同步；暂不接受绑定/施放");
        var grid = SourcePrefabView.ChildNamed(page, "$skillGrid?") ?? throw new InvalidDataException("combat_test_skill_source_grid_missing");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("combat_test_skill_source_row_missing");
        if (_combatTestSkillRows.Count == 0)
        {
            _combatTestSkillRows.Add(template);
            for (int i=1; i<CombatTestSkillBook.PageSize; i++) _combatTestSkillRows.Add(panel.CloneSubtree(template, grid));
        }
        var skills = book.PageSkills;
        for (int i=0; i<_combatTestSkillRows.Count; i++)
        {
            var row = _combatTestSkillRows[i]; row.Visible = i < skills.Count;
            if (!row.Visible) continue;
            var skill = skills[i];LayoutCombatTestSkillRow(row,grid,i);
            TextIn(row,"$skillName",$"{skill.Name} · {skill.Level}级");
            TextIn(row,"$skillInfo",CombatTestExecutionText(skill));
            var icon = CombatTestDisplayIcon(skill); SpriteIn(row,"$skillIcon",icon); VisibleIn(row,"$skillIcon",icon is not null);
            CombatTestMissingIconLabel(row,CombatTestKnownIcon(skill),SourcePrefabView.ChildComponent<SourcePrefabImage>(row,"$skillIcon"),new Vector2(12,14),new Vector2(72,72));
            foreach (var button in Tree(row).OfType<Button>())
            {
                button.Disabled = !CombatTestSkillsAvailable;
                button.TooltipText = $"{skill.Name}\n{CombatTestExecutionText(skill)}\n武器：{skill.WeaponRequirement}\n{CombatTestIconDescription(skill)}";
                BindCombatTestPanelClick(button, () =>
                { if (!CombatTestPanelEpoch(panel,epoch) || rowsToken != _combatTestRowsEpoch || !row.IsVisibleInTree() || !button.IsVisibleInTree() || !book.Select(skill.SkillId)) return; RenderCombatTestSkillDetail(panel,page,skill); ShowCombatTestSkillChoice(panel,skill,epoch); }, "CombatTestLearnedSkill"+skill.SkillId);
            }
        }
        _combatTestRowsScroll?.RefreshBounds(); _combatTestRowsScroll?.ResetVertical(0);
        var selected = book.Skill(book.SelectedSkillId) ?? skills.FirstOrDefault();
        VisibleIn(page,"$Tips",selected is not null);
        if (selected is not null) RenderCombatTestSkillDetail(panel,page,selected);
    }
    private void RenderCombatTestSkillDetail(SourcePrefabView panel, Control page, CombatTestSkillView skill)
    {
        TextIn(page,"$SpellName",skill.Name+" · GS"+skill.SkillId);
        TextIn(page,"$SpellUseLevel",$"服务器已学习 {skill.Level}/{skill.MaximumLevel}级");
        TextIn(page,"$SpellDesc",CombatTestExecutionText(skill)+"\n武器要求："+skill.WeaponRequirement);
        TextIn(page,"$SpellDetail",$"门派{skill.Faction} · 路线{skill.Route}\n"+
            (skill.Supported ? "NEW单次物理代理；未接原连招、飞弹、持续效果。\n" : "不可施放："+skill.UnavailableCode+"\n")+
            $"服务器资料标记：{skill.VisualCoverage}\n"+
            (skill.SkillId is 35 or 36 ? "客户端表现：仅男1011；35/36对白兔10025接原动作/受击特效。其余四怪仅35动作实测，10001未验。\n" : skill.SkillId == 39 ? "客户端表现：男1011原动作；白兔10025原四层受击，采用NEW粒子调度/随机/旋转/mip兼容。动作按源StopTime1秒保留尾帧；未接原音效、连招与多击机制。\n" : "当前技能原动作/特效尚未绑定。\n")+CombatTestIconDescription(skill)+"\n"+
            "点已学等级，再点原九槽绑定。绑定仅本次会话；回城/重选需重绑。");
        ReflowOrdinarySkillDetails(panel,page);RenderCombatTestSelectedIcon(page,skill);
    }
    private static Rect2 CombatTestVisibleChoiceBounds(Control root)
    {
        bool found=false; Rect2 result=default;
        void Include(Rect2 r) { result=found?result.Merge(r):r; found=true; }
        void Visit(Control node,Transform2D transform)
        {
            if(!node.Visible)return;
            // A clipped level list contributes its authored viewport, never its
            // offscreen virtual rows. Otherwise 255 levels move the form away.
            if(node.ClipContents && node.Size.X>0 && node.Size.Y>0)
            { Include(transform*new Rect2(Vector2.Zero,node.Size)); return; }
            if(node is Label or RichTextLabel or SourcePrefabImage or Button && node.Size.X>0 && node.Size.Y>0)
                Include(transform*new Rect2(Vector2.Zero,node.Size));
            foreach(var child in node.GetChildren().OfType<Control>()) Visit(child,transform*child.GetTransform());
        }
        Visit(root,Transform2D.Identity);return result;
    }
    private void FitCombatTestChoice(Control choice)
    {
        // Unity opens this retained form dynamically; its serialized dormant
        // origin is offscreen. Translate the complete authored subtree only.
        var bounds=choice.GetGlobalTransform()*CombatTestVisibleChoiceBounds(choice);
        var screen=GetViewport().GetVisibleRect().Grow(-12);
        var delta=new Vector2(bounds.End.X>screen.End.X?screen.End.X-bounds.End.X:bounds.Position.X<screen.Position.X?screen.Position.X-bounds.Position.X:0,
            bounds.End.Y>screen.End.Y?screen.End.Y-bounds.End.Y:bounds.Position.Y<screen.Position.Y?screen.Position.Y-bounds.Position.Y:0);
        if(choice.GetParent() is Control parent)
        { var inverse=parent.GetGlobalTransform().AffineInverse(); choice.Position+=inverse*(bounds.Position+delta)-inverse*bounds.Position; }
    }
    private void ShowCombatTestSkillChoice(SourcePrefabView panel, CombatTestSkillView skill, long epoch)
    {
        if (_combatTestChoice is not {} choice || !CombatTestPanelEpoch(panel,epoch)) return;
        if (skill.Passive) { choice.Visible = false; return; }
        choice.Visible = true; long choiceToken=++_combatTestChoiceEpoch;
        var grid = SourcePrefabView.ChildNamed(choice,"$canUseSkillGrid?")!;
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("combat_test_skill_source_level_missing");
        if (_combatTestLevelRows.Count == 0)
        {
            foreach (var child in grid.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id"))) child.Visible = false;
            _combatTestLevelRows.Add(template);
        }
        while (_combatTestLevelRows.Count < skill.Level) _combatTestLevelRows.Add(panel.CloneSubtree(template,grid));
        var cell = panel.GridCell(grid); var origin = template.Position;
        var equip = SourcePrefabView.ChildNamed(choice,"$equipSkillGrid?")!; equip.Visible = false;
        for (int i=0; i<_combatTestLevelRows.Count; i++)
        {
            var row = _combatTestLevelRows[i]; row.Visible = i < skill.Level; if (!row.Visible) continue;
            int level = i+1; row.Position = origin+new Vector2(i%5*cell.X,i/5*cell.Y);
            TextIn(row,"$level",level.ToString()); VisibleIn(row,"$level",true); VisibleIn(row,"$select",false);
            if(SourcePrefabView.ChildComponent<Label>(row,"$level") is {} number)
            {
                // Source label starts outside its 90px cell; keep its original
                // font but bind up to three digits inside that existing cell.
                ((Control)number.GetParent()).Position=new Vector2(0,20);
                number.SetMeta("unity_fixed_layout",true);number.SetMeta("unity_bound_text_rect",new Vector2(80,30));
                number.Position=new Vector2(-40,-15);number.Size=new Vector2(80,30);number.ClipText=true;
                number.HorizontalAlignment=HorizontalAlignment.Center;number.VerticalAlignment=VerticalAlignment.Center;
            }
            var icon=CombatTestDisplayIcon(skill); SpriteIn(row,"$icon",icon); VisibleIn(row,"$icon",icon is not null);
            foreach (var button in Tree(row).OfType<Button>())
            {
                button.Disabled=false;
                button.TooltipText=skill.Name+" · "+level+"级\n"+CombatTestIconDescription(skill);
                BindCombatTestPanelClick(button, () =>
                {
                    if (!CombatTestPanelEpoch(panel,epoch) || !choice.Visible || choiceToken!=_combatTestChoiceEpoch || !row.IsVisibleInTree() || !button.IsVisibleInTree() || !_combatTestSkillBook.Select(skill.SkillId,level)) return;
                    foreach(var levelRow in _combatTestLevelRows) VisibleIn(levelRow,"$select",ReferenceEquals(row,levelRow));
                    equip.Visible=true; FitCombatTestChoice(choice);
                }, "CombatTestSkillLevel"+level);
            }
        }
        VisibleIn(equip,"BaseSkill0",false);
        for (int i=0;i<CombatTestSkillBook.SlotCount;i++)
        {
            int slot=i; var cellOwner=SourcePrefabView.ChildNamed(equip,"BaseSkill"+(i+1)) ?? throw new InvalidDataException("combat_test_skill_source_bind_slot_missing");
            cellOwner.Visible=true;
            foreach(var button in Tree(cellOwner).OfType<Button>())
            {
                button.Disabled=false; button.TooltipText="绑定快捷槽"+(slot+1);
                BindCombatTestPanelClick(button, () =>
                {
                    if (!CombatTestPanelEpoch(panel,epoch) || !choice.Visible || choiceToken!=_combatTestChoiceEpoch || !equip.Visible || !button.IsVisibleInTree() || _combatTestSkillBook.SelectedSkillId!=skill.SkillId || !_combatTestSkillBook.Bind(slot)) return;
                    choice.Visible=false; RefreshCombatTestSkillsHud();
                },"CombatTestBindSlot"+(slot+1));
            }
        }
        _combatTestLevelsScroll?.RefreshBounds(); _combatTestLevelsScroll?.SetOffset(0); FitCombatTestChoice(choice);
    }
}
