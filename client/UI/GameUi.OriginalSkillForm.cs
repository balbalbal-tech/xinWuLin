using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private static readonly string[] OriginalSkillPages = ["$jiBenPage?", "$jinJiePage?", "$miJiPage?", "$fuMiJiPage?", "$shengHuoPage?"];
    private static readonly string[] OriginalSkillTabs = ["$jiBenBtn", "$jinJieBtn", "$miJiBtn", "$fuMiJiBtn", "$shengHuoBtn"];
    private int _originalSkillPage, _originalSkillCareer = 1, _originalWudangSlot = 5;
    private OptionButton? _originalSkillCareerPicker;
    private Label? _originalSkillState;
    private readonly Dictionary<Control, SourceScrollRegion> _originalChoiceScrolls = [];

    private void ShowOriginalSkillForm()
    {
        if (Page != "adventure" || !CombatTestSkillsAvailable) return;
        var panel = OpenRetainedPanel("LegacySkillForm", "combat-test-skills", exclusiveTextureLifetime: true);
        _combatTestSkillPanel = panel; panel.SetLegacyLayerOffset(1500);
        _combatTestPanelClicks.Clear(); _combatTestSkillRows.Clear(); _combatTestLevelRows.Clear(); _originalChoiceScrolls.Clear();
        _combatTestRowsScroll = null; _combatTestLevelsScroll = null; _combatTestChoice = null; _originalSkillPage = 0; _originalWudangSlot = 5;
        foreach (var (_, button) in panel.Buttons()) button.Disabled = true;
        foreach (var rootClose in panel.Objects("$closeBtn"))
            if (FirstButton(rootClose) is {} close) close.Disabled = false;
        for (int i = 0; i < OriginalSkillTabs.Length; i++)
        {
            int pageIndex = i;
            var owner = panel.Object(OriginalSkillTabs[i]) ?? throw new InvalidDataException("original_skill_tab_missing");
            var button = FirstButton(owner) ?? throw new InvalidDataException("original_skill_tab_button_missing");
            button.Disabled = false;
            // Captions, sprites, coordinates and sizes remain the original prefab values.
            BindCombatTestPanelClick(button, () =>
            {
                if (!CombatTestPanelCurrent(panel)) return;
                if (pageIndex == 1 && _originalSkillPage != 1) _originalWudangSlot = 5;
                _originalSkillPage = pageIndex; RenderOriginalSkillPage();
            }, "OriginalSkillPage" + i);
        }
        var helper = new VBoxContainer { Name = "TestSkillCareerBrowser", Position = new Vector2(12, 70), MouseFilter = MouseFilterEnum.Stop };
        panel.AddChild(helper);
        var careerPicker = new OptionButton { Name = "TestOnlyCareerPicker" }; _originalSkillCareerPicker = careerPicker;
        foreach (var career in OriginalSkillUiCatalog.Careers) careerPicker.AddItem("测试角色 · 查看流派：" + career.Name, career.Id);
        helper.AddChild(careerPicker); careerPicker.Select(_originalSkillCareer - 1);
        _originalSkillState = new Label { Name = "OriginalSkillServiceStatus", MouseFilter = MouseFilterEnum.Ignore };
        helper.AddChild(_originalSkillState);
        AddCombatTestSkillRangeControls(helper,panel);
        AddCombatTestSlotManager(helper,panel);
        AddCombatTestLearnedDirectory(helper,panel);
        careerPicker.ItemSelected += index =>
        {
            if (!CombatTestPanelCurrent(panel) || _combatTestSkillBook.Snapshot is not { CareerIdentityKnown: true, Faction: 0 }) return;
            _originalSkillCareer = careerPicker.GetItemId((int)index); RenderOriginalSkillPage();
        };
        panel.TreeExiting += () =>
        {
            if (!ReferenceEquals(_combatTestSkillPanel, panel)) return;
            _combatTestSkillPanel = null; _combatTestSkillPage = _combatTestChoice = null;
            _combatTestPanelClicks.Clear(); _combatTestSkillRows.Clear(); _combatTestLevelRows.Clear(); _originalChoiceScrolls.Clear();
            _originalSkillCareerPicker = null; _originalSkillState = null;
        };
        RenderOriginalSkillPage(); RefreshCombatTestSkillsHud();
    }

    private void RenderOriginalSkillPage()
    {
        if (_combatTestSkillPanel is not {} panel || !CombatTestPanelCurrent(panel)) return;
        _combatTestRowsEpoch++; _combatTestChoiceEpoch++;
        SelectCombatTestSkillRange(null);
        if (_combatTestChoice is {} previousChoice) previousChoice.Visible = false;
        for (int i = 0; i < OriginalSkillPages.Length; i++)
        {
            panel.SetVisible(OriginalSkillPages[i], i == _originalSkillPage);
            if (panel.Object(OriginalSkillTabs[i]) is {} tab && FirstButton(tab) is {} button) button.ButtonPressed = i == _originalSkillPage;
        }
        var page = panel.Object(OriginalSkillPages[_originalSkillPage]) ?? throw new InvalidDataException("original_skill_page_missing");
        _combatTestSkillPage = page;
        var snapshot = _combatTestSkillBook.Snapshot;
        bool testBrowser = snapshot is { CareerIdentityKnown: true, Faction: 0 };
        if (_originalSkillCareerPicker is {} picker) { picker.Visible = testBrowser; picker.Disabled = !CombatTestSkillsAvailable; }
        OriginalSkillCareer? career = snapshot is not { CareerIdentityKnown: true } ? null : testBrowser
            ? OriginalSkillUiCatalog.Careers.Single(c => c.Id == _originalSkillCareer)
            : OriginalSkillUiProjection.Career(snapshot.Faction, snapshot.Route);
        if (_originalSkillState is {} status) status.Text = !CombatTestSkillsAvailable ? "等待服务器已学技能同步" : career is null
            ? "等待服务器门派/路线身份；未自动猜选职业" : testBrowser ? "测试角色浏览原流派；已学习与等级以服务器为准" : career.Name;
        if (_originalSkillPage >= 2) { RenderOriginalUnavailablePage(page); return; }
        PrepareOriginalChoice(panel, page);
        VisibleIn(page, "$Tips", false);
        if (_originalSkillPage == 0) RenderOriginalBasicSkills(panel, page, career);
        else RenderOriginalAdvancedSkills(panel, page, career);
    }

    private void PrepareOriginalChoice(SourcePrefabView panel, Control page)
    {
        var choice = SourcePrefabView.ChildNamed(page, "$SpellChoseForm?") ?? throw new InvalidDataException("original_skill_choice_missing");
        if (!ReferenceEquals(choice, _combatTestChoice))
        {
            foreach (var row in _combatTestLevelRows.Skip(1)) if (GodotObject.IsInstanceValid(row))
            {
                foreach (var button in Tree(row).OfType<Button>()) if (_combatTestPanelClicks.Remove(button, out var action)) button.Pressed -= action;
                row.GetParent()?.RemoveChild(row); row.QueueFree();
            }
            _combatTestLevelRows.Clear(); _combatTestChoice = choice;
        }
        choice.Visible = false;
        if (!_originalChoiceScrolls.TryGetValue(choice, out var scroll))
        {
            var levels = choice.GetChildren().OfType<Control>().Single(c => c.HasMeta("unity_name") && c.GetMeta("unity_name").AsString() == "panel");
            scroll = panel.MakePanelScroll(levels, "OriginalSkillLevelsScroll") ?? throw new InvalidDataException("original_skill_levels_clip_missing"); _originalChoiceScrolls.Add(choice, scroll);
        }
        _combatTestLevelsScroll = scroll;
        foreach (var close in Tree(choice).Where(c => c.HasMeta("unity_name") && c.GetMeta("unity_name").AsString() == "$CloseBtn"))
            if (FirstButton(close) is {} button)
            {
                button.SetMeta("combat_test_choice_close", true); button.Disabled = false;
                BindCombatTestPanelClick(button, () => { if (CombatTestPanelCurrent(panel)) { choice.Visible = false; _combatTestChoiceEpoch++; } }, "OriginalSkillChoiceClose");
            }
    }

    private void RenderOriginalBasicSkills(SourcePrefabView panel, Control page, OriginalSkillCareer? career)
    {
        var grid = SourcePrefabView.ChildNamed(page, "$skillGrid?") ?? throw new InvalidDataException("original_basic_grid_missing");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("original_basic_template_missing");
        if (_combatTestSkillRows.Count == 0)
        {
            _combatTestSkillRows.Add(template);
            _combatTestSkillRows.Add(panel.CloneSubtree(template, grid)); _combatTestSkillRows.Add(panel.CloneSubtree(template, grid));
        }
        if (_combatTestRowsScroll is null)
        {
            var list = SourcePrefabView.ChildNamed(page, "ItemsView") ?? throw new InvalidDataException("original_basic_scroll_missing");
            _combatTestRowsScroll = panel.MakePanelScroll(list, "OriginalBasicSkillsScroll") ?? throw new InvalidDataException("original_basic_clip_missing");
        }
        panel.SetRichTextWithin(page, "$info", career?.Info ?? "等待服务器职业资料");
        SpriteIn(page, "$icon", career is null ? null : SourceIcons.Get(career.IconKey));
        var cell = panel.GridCell(grid); var origin = template.Position;
        for (int i = 0; i < _combatTestSkillRows.Count; i++)
        {
            var row = _combatTestSkillRows[i]; var study = career is null ? null : OriginalSkillUiProjection.Study(career.Id, 97 + i);
            row.Visible = study is not null; if (study is null) continue;
            row.Position = origin + new Vector2(0, i * cell.Y);
            var learned = OriginalSkillUiProjection.Learned(study, _combatTestSkillBook.Snapshot);
            TextIn(row, "$skillName", study.Name); TextIn(row, "$skillInfo", learned is null ? "未学习" : learned.Level + "级");
            SpriteIn(row, "$skillIcon", SourceIcons.Get(study.IconKey)); BindOriginalStudy(panel, page, row, study, learned);
        }
        _combatTestRowsScroll.RefreshBounds();
    }

    private void RenderOriginalAdvancedSkills(SourcePrefabView panel, Control page, OriginalSkillCareer? career)
    {
        foreach (var item in OriginalSkillUiCatalog.Careers) VisibleIn(page, "$" + item.ObjectField[2..], item.Id == career?.Id);
        foreach (string dormant in new[] { "$spellStonePartObj", "$SpellBagForm?", "$SpellitemBagForm?" }) VisibleIn(page, dormant, false);
        if (career is null) return;
        var branch = SourcePrefabView.ChildNamed(page, "$" + career.ObjectField[2..]) ?? throw new InvalidDataException("original_career_branch_missing");
        // Original career groups can be inactive in the serialized prefab; enable only this ancestor chain.
        for (Node? parent = branch.GetParent(); parent is Control control && !ReferenceEquals(control, page); parent = parent.GetParent()) control.Visible = true;
        var grid = SourcePrefabView.ChildNamed(branch, "$" + career.GridField[2..] + "?") ?? throw new InvalidDataException("original_career_grid_missing");
        int slot = 0;
        foreach (var row in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")))
        {
            var study = OriginalSkillUiProjection.Study(career.Id, ++slot); row.Visible = study is not null;
            if (study is null) continue;
            var learned = OriginalSkillUiProjection.Learned(study, _combatTestSkillBook.Snapshot);
            SpriteIn(row, "$Icon", SourceIcons.Get(study.IconKey)); SetOriginalSkillLevel(row, learned);
            VisibleIn(row, "$mask", learned is null); VisibleIn(row, "$upgrade", false); VisibleIn(row, "$study", false);
            BindOriginalStudy(panel, page, row, study, learned);
        }
        if (career.Id == 6)
        {
            var special = SourcePrefabView.ChildNamed(branch, "$wuDang_d_switchover_grid?") ?? throw new InvalidDataException("original_wudang_grid_missing");
            int index = _originalWudangSlot;
            foreach (var row in special.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")))
            {
                var study = OriginalSkillUiProjection.Study(6, index++);
                row.Visible = study is not null; if (study is null) continue;
                var learned = OriginalSkillUiProjection.Learned(study, _combatTestSkillBook.Snapshot);
                SpriteIn(row, "$Icon", SourceIcons.Get(study.IconKey)); SetOriginalSkillLevel(row, learned);
                VisibleIn(row, "$mask", learned is null); VisibleIn(row, "$upgrade", false); VisibleIn(row, "$study", false);
                BindOriginalStudy(panel, page, row, study, learned);
            }
            foreach (var (name, start) in new[] { ("water", 5), ("timber", 8), ("gold", 11), ("wind", 14), ("soil", 17), ("fire", 20) })
                if (SourcePrefabView.ChildNamed(branch, "$" + name + "Btn") is {} owner && FirstButton(owner) is {} button)
                {
                    button.Disabled = !CombatTestSkillsAvailable;
                    BindCombatTestPanelClick(button, () =>
                    {
                        if (!CombatTestPanelCurrent(panel) || !button.IsVisibleInTree()) return;
                        _originalWudangSlot = start; RenderOriginalSkillPage();
                    }, "OriginalWudang" + name);
                }
        }
    }

    private static void SetOriginalSkillLevel(Control row, CombatTestSkillView? learned)
    {
        if (SourcePrefabView.ChildComponent<Label>(row, "$level") is not {} label) return;
        // Original WugongSlot.ShowLevel: fontSize 30 and Text_Yellow FFFF00.
        label.AddThemeFontSizeOverride("font_size", 30);
        label.AddThemeColorOverride("font_color", new Color(1, 1, 0, 1));
        SourcePrefabView.SetSourceText(label, learned is null ? "" : learned.Level.ToString());
    }

    private void BindOriginalStudy(SourcePrefabView panel, Control page, Control row, OriginalSkillStudy study, CombatTestSkillView? learned)
    {
        long epoch = _combatTestSkillBook.Epoch, token = _combatTestRowsEpoch;
        foreach (var button in Tree(row).OfType<Button>())
        {
            button.Disabled = !CombatTestSkillsAvailable; button.TooltipText = study.Name + (learned is null ? " · 未学习或服务器映射未对应" : " · " + learned.Level + "级");
            BindCombatTestPanelClick(button, () =>
            {
                if (!CombatTestPanelEpoch(panel, epoch) || token != _combatTestRowsEpoch || !row.IsVisibleInTree() || !button.IsVisibleInTree()) return;
                // A new detail selection retires every prior level/slot callback,
                // including when this study is unlearned or passive.
                _combatTestChoiceEpoch++;
                if (_combatTestChoice is {} previousChoice) previousChoice.Visible = false;
                SelectCombatTestSkillRange(learned);
                VisibleIn(page, "$Tips", true);
                TextIn(page, "$SpellName", study.Name); panel.SetRichTextWithin(page, "$SpellDesc", study.Description.Replace("\\n", "\n"));
                TextIn(page, "$SpellUseLevel", learned is null ? "未学习或服务器映射未对应" : learned.Level + "级");
                panel.SetRichTextWithin(page, "$SpellDetail", study.Detail.Replace("\\n", "\n"));
                TextIn(page, "$UpdataNeed", learned is null ? "学习/升级服务尚未接入" : CombatTestExecutionText(learned));
                if (_originalSkillState is {} status) status.Text = study.Name + " · " + (learned is null ? "未学习或服务器映射未对应；学习/升级服务尚未接入" : CombatTestExecutionText(learned));
                VisibleIn(page, "$SpellSkillTable", false); VisibleIn(page, "$NextDetail", false);
                ReflowOrdinarySkillDetails(panel, page);
                foreach (string richName in new[] { "$SpellDesc", "$SpellDetail" })
                    if (SourcePrefabView.ChildNamed(page, richName) is {} owner && owner.GetChildren().OfType<Label>().FirstOrDefault() is {} source)
                        foreach (var rich in owner.GetChildren().OfType<RichTextLabel>()) { rich.Position = source.Position; rich.Size = source.Size; }
                if (!study.Passive && learned is not null && _combatTestSkillBook.Select(learned.SkillId)) ShowCombatTestSkillChoice(panel, learned, epoch);
            }, "OriginalStudy" + study.Id);
        }
    }

    private void RenderOriginalUnavailablePage(Control page)
    {
        foreach (string form in new[] { "$mijiRoleBagObj?", "$mijiAttrObj?", "$SpellChoseFormByMiji?", "$ShengHuoFuskillPage?" }) VisibleIn(page, form, false);
        if (_originalSkillState is {} status) status.Text = _originalSkillPage switch
        {
            2 => "秘籍：服务器秘籍装备/修炼资料尚未接入", 3 => "副秘籍：服务器资料尚未接入",
            _ => "生活：当前页面尚未接服务器生活技能；可在原生活技能入口查看已接项目"
        };
        if (_originalSkillPage is 2 or 3)
        {
            TextIn(page, "$bookName", "未同步秘籍"); TextIn(page, "$expProgressLbl", ""); TextIn(page, "$curHaveExp", "");
            VisibleIn(page, "$bookIcon", false); VisibleIn(page, "$expProgress", false); VisibleIn(page, "$ScrollView", false);
        }
        else
        {
            VisibleIn(page, "$fuSkillGrid?", false);
            foreach (var name in new[] { "$caijiDashi?", "$shengchanDashi?" })
                if (SourcePrefabView.ChildNamed(page, name) is {} group)
                { TextIn(group, "$skillValue", "未同步"); TextIn(group, "$skillLevel", ""); VisibleIn(group, "$ShulianSlider", false); VisibleIn(group, "$skillIcon", false); }
        }
    }
}
