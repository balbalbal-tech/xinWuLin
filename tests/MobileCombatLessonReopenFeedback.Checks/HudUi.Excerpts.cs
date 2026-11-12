using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    internal void ObserveMobileCombatShortcutSession(object connection, long connectionGeneration, long authenticationGeneration, uint character) =>
        _mobileCombatShortcuts.BeginSession(connection, connectionGeneration, authenticationGeneration, character);

    internal void ResetMobileCombatHud(bool clearShortcutSession = false)
    {
        ++_mobileCombatHudEpoch; _mobileCombatHudOwner = null;
        if (clearShortcutSession) _mobileCombatShortcuts.Clear(); else _mobileCombatShortcuts.Suspend();
        ResetMobileCombatShortcutFeedback(); ResetMobileCombatResourceFeedback(); CloseMobileCombatSkills(); _mobileCombatSkillsButton = null;
        _mobileCombatCastable.Clear(); _mobileCombatSlots.Clear();
        if (_mobileCombatHud is not { } old) return;
        _mobileCombatHud = null;
        if (!GodotObject.IsInstanceValid(old)) return;
        old.Visible = false; old.GetParent()?.RemoveChild(old); old.QueueFree();
    }

    // All levels come only from the current accepted server-owned learned book.
    // No launch flag, retained source slot or Learn submission grants ownership.
    internal void ObserveMobileCombatHud(object owner, int? learnedLevel, bool canCast,
        int? secondLearnedLevel, bool canCastSecond, int? fuhuLearnedLevel, bool canCastFuhu, int? wenshuLearnedLevel, bool canCastWenshu, string reason, MobileCombatCooldownSnapshot cooldown, int? weituoLearnedLevel, bool canCastWeituo, int? daxumiLearnedLevel, bool canCastDaxumi, long? currentMp)
    {
        if (WantedEnvelopeProbeOnly || Page != "adventure")
        { ResetMobileCombatHud(); return; }
        if (learnedLevel != 1)
        {
            _mobileCombatShortcuts.Observe(owner, null); CloseMobileCombatSkills();
            _mobileCombatCastable.Clear();
            if (_mobileCombatHud is { } unavailable && GodotObject.IsInstanceValid(unavailable)) unavailable.Visible = false;
            return;
        }
        if (!ReferenceEquals(_mobileCombatHudOwner, owner) || _mobileCombatHud is null ||
            !GodotObject.IsInstanceValid(_mobileCombatHud) || _mobileCombatHud.IsQueuedForDeletion())
        {
            ResetMobileCombatHud(); _mobileCombatHudOwner = owner;
            var source = SourcePrefabView.Create(_page, "LegacyMainWindow", exclusiveTextureLifetime: true);
            _mobileCombatHud = source;
            BindMobileCombatHudTooltips(source);
            source.RetainOnlySubtrees("BaseSkill1", "BaseSkill2", "BaseSkill3", "BaseSkill4", "BaseSkill5", "BaseSkillT1");
            var root = source.Object("MainWindow") ?? throw new InvalidDataException("mobile_combat_original_root_missing");
            foreach (var (_, button) in source.Buttons()) button.Disabled = true;
            var skillsButton = Ui.Button("战斗技能 K", () =>
            {
                if (ReferenceEquals(_mobileCombatHudOwner, owner) && ReferenceEquals(_mobileCombatHud, source))
                    ToggleMobileCombatSkills();
            }, new Vector2(168, 36));
            skillsButton.Name = "MobileCombatSkillsOpen"; root.AddChild(skillsButton); _mobileCombatSkillsButton = skillsButton;
            foreach (var identity in new[] { (Id: 35, Slot: "BaseSkill1", Icon: "UI_Skill:luo_han_quan"),
                (Id: 36, Slot: "BaseSkill2", Icon: "UI_Skill:jia_ye_tui"),
                (Id: 46, Slot: "BaseSkill3", Icon: "UI_Skill:fu_hu_qi_gong"),
                (Id: 39, Slot: "BaseSkill4", Icon: "UI_Skill:wen_shu_chu_yun_tui"),
                (Id: 38, Slot: "BaseSkill5", Icon: "UI_Skill:wei_tuo_quan"),
                (Id: 41, Slot: "BaseSkillT1", Icon: "UI_Skill:da_xu_mi_zhang") })
            {
                var slot = source.Object(identity.Slot) ?? throw new InvalidDataException("mobile_combat_original_slot_missing");
                _mobileCombatSlots.Add(identity.Id, slot);
                slot.Reparent(root, false); slot.Scale = Vector2.One; slot.Rotation = 0;
                slot.SetAnchorsPreset(LayoutPreset.TopLeft);
                foreach (string hidden in new[] { "SpellJoyStick", "$OnClicksfx", "$SpellCD", "BackGround" })
                    VisibleIn(slot, hidden, false);
                SpriteIn(slot, "$Icon", SourceIcons.Get(identity.Icon));
                TextIn(slot, "$level", "1"); TextIn(slot, "$CDTime", "");
                if (slot.GetChildren().OfType<Button>().FirstOrDefault() is { } collider)
                {
                    var key = Ui.Label("", 18, Ui.Gold); key.Name = "MobileCombatShortcutKey";
                    key.Position = collider.Position + new Vector2(4, 2); key.ZAsRelative = false;
                    key.ZIndex = Math.Min(4000, Tree(slot).OfType<CanvasItem>().Select(c => c.ZIndex).DefaultIfEmpty(0).Max() + 1);
                    slot.AddChild(key);
                }
                long epoch = _mobileCombatHudEpoch; int skillId = identity.Id;
                foreach (var button in Tree(slot).OfType<Button>())
                {
                    button.Name = "MobileCombatCast" + skillId;
                    button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
                    button.Pressed += () =>
                    {
                        if (epoch != _mobileCombatHudEpoch || !ReferenceEquals(_mobileCombatHudOwner, owner) ||
                            !ReferenceEquals(_mobileCombatHud, source) || !_mobileCombatSlots.TryGetValue(skillId, out var current) ||
                            !ReferenceEquals(current, slot) || !GodotObject.IsInstanceValid(slot) || !slot.IsVisibleInTree() ||
                            !button.IsVisibleInTree() || button.Disabled ||
                            Page != "adventure" || ModalOpen) return;
                        HandleMobileCombatShortcut(_mobileCombatShortcuts.SlotOf(skillId));
                    };
                }
            }
        }
        _mobileCombatHud!.Visible = true;
        long priorBookEpoch = _mobileCombatShortcuts.Epoch;
        _mobileCombatShortcuts.Observe(owner, new[] { (35, learnedLevel), (36, secondLearnedLevel),
            (46, fuhuLearnedLevel), (39, wenshuLearnedLevel), (38, weituoLearnedLevel), (41, daxumiLearnedLevel) }
            .Where(s => s.Item2 == 1).Select(s => s.Item1).ToArray());
        bool resourceChanged = ObserveMobileCombatResourceFeedback(currentMp);
        if ((priorBookEpoch != _mobileCombatShortcuts.Epoch || resourceChanged) && MobileCombatSkillsOpen)
            RenderMobileCombatSkillRows(preserveChoice: priorBookEpoch == _mobileCombatShortcuts.Epoch);
        if (_mobileCombatSkillsButton is { } open) { open.Visible = !ModalOpen; open.Disabled = !_mobileCombatShortcuts.Ready; }
        _mobileCombatCastable.Clear();
        ObserveSlot(35, learnedLevel, canCast, "罗汉拳");
        ObserveSlot(36, secondLearnedLevel, canCastSecond, "迦叶腿");
        ObserveSlot(46, fuhuLearnedLevel, canCastFuhu, "伏虎气功");
        ObserveSlot(39, wenshuLearnedLevel, canCastWenshu, "文殊出云腿");
        ObserveSlot(38, weituoLearnedLevel, canCastWeituo, "韦陀拳");
        ObserveSlot(41, daxumiLearnedLevel, canCastDaxumi, "大须弥掌");
        FitMobileCombatHud();
        ObserveMobileCombatShortcutFeedback(reason);
        void ObserveSlot(int id, int? level, bool allowed, string name)
        {
            var current = _mobileCombatSlots[id];
            current.Visible = !ModalOpen && level == 1;
            bool enabled = current.Visible && allowed;
            if (enabled) _mobileCombatCastable.Add(id);
            long remaining = cooldown.Known ? cooldown.RemainingMs : 0;
            TextIn(current, "$CDTime", remaining > 0 ? $"{Math.Ceiling(remaining / 100d) / 10:0.0}" : "");
            VisibleIn(current, "$SpellCD", remaining > 0);
            if (SourcePrefabView.ChildComponent<SourcePrefabImage>(current, "$SpellCD") is { } cd)
            {
                cd.Fill = cooldown.DurationMs > 0 ? (float)Math.Clamp(remaining / (double)cooldown.DurationMs, 0, 1) : 0;
                cd.QueueRedraw();
            }
            int shortcut = _mobileCombatShortcuts.SlotOf(id) + 1;
            if (current.GetNodeOrNull<Label>("MobileCombatShortcutKey") is { } key) key.Text = shortcut.ToString();
            current.TooltipText = "快捷" + shortcut + " · " + name + " · 1级\n" + reason + MobileCombatResourceDetail(id);
            foreach (var button in Tree(current).OfType<Button>())
            { button.Disabled = !current.Visible; RefreshMobileCombatLiveHudHint(button, current.TooltipText); }
            if (SourcePrefabView.ChildComponent<SourcePrefabImage>(current, "$Icon") is { } icon)
                icon.Modulate = enabled ? Colors.White : new Color(.45f, .45f, .45f, 1);
        }
    }

    private string MobileCombatSkillsStatusText =>
        "已确认学会且本连接支持的战斗技能。点击技能后选择快捷槽。\nNEW本会话换位；同角色复活、切图保留；换角色或断线恢复默认。\n数字键1—6与鼠标图标使用同一绑定。灰色图标可点击查看当前原因，不会提交施放。生活技能仍使用F5。\n" +
        _mobileCombatShortcutReason;
    private void ResetMobileCombatShortcutFeedback() => _mobileCombatShortcutReason = "";
    private void ObserveMobileCombatShortcutFeedback(string currentReason)
    {
        if (_mobileCombatShortcutReason == currentReason) return;
        _mobileCombatShortcutReason = currentReason;
        if (MobileCombatSkillsOpen && _mobileCombatSkillPanel is { } panel && panel.Object("$jiBenPage?") is { } page)
        {
            panel.SetRichTextWithin(page, "$info", MobileCombatSkillsStatusText);
            RefreshMobileCombatSkillStatusBounds();
        }
    }
    internal bool MobileCombatSkillsOpen => Page == "adventure" && ModalOpen && _section == "mobile-combat-skills" &&
        _mobileCombatSkillPanel is { } panel && GodotObject.IsInstanceValid(panel) && !panel.IsQueuedForDeletion() && ReferenceEquals(panel, _sourcePanel);

    internal void CloseMobileCombatSkills()
    {
        if (MobileCombatSkillsOpen) CloseModal();
        _mobileCombatSkillPanel = null; _mobileCombatSkillDetailId = null; _mobileCombatSkillRows.Clear(); _mobileCombatSkillClicks.Clear(); _mobileCombatSkillScroll = null; _mobileCombatSkillStatusScroll = null;
    }
    internal bool ToggleMobileCombatSkills()
    {
        if (MobileCombatSkillsOpen) { CloseMobileCombatSkills(); return true; }
        if (Page != "adventure" || ModalOpen || !_mobileCombatShortcuts.Ready || _mobileCombatHudOwner is null) return false;
        var panel = OpenRetainedPanel("LegacySkillForm", "mobile-combat-skills", exclusiveTextureLifetime: true);
        _mobileCombatSkillPanel = panel; _mobileCombatSkillDetailId = null; _mobileCombatSkillRows.Clear(); _mobileCombatSkillClicks.Clear();
        panel.SetLegacyLayerOffset(1500);
        foreach (var (_, button) in panel.Buttons()) button.Disabled = true;
        foreach (var close in panel.Objects("$closeBtn")) if (FirstButton(close) is { } button) button.Disabled = false;
        foreach (var page in new[] { "$jinJiePage?", "$miJiPage?", "$fuMiJiPage?", "$shengHuoPage?" }) panel.SetVisible(page, false);
        panel.SetVisible("$jiBenPage?", true);
        var basic = panel.Object("$jiBenPage?") ?? throw new InvalidDataException("mobile_combat_skill_page_missing");
        VisibleIn(basic, "$icon", false); VisibleIn(basic, "$Tips", false);
        var status = panel.SetRichTextWithin(basic, "$info", MobileCombatSkillsStatusText) ?? throw new InvalidDataException("mobile_combat_skill_status_missing");
        var list = SourcePrefabView.ChildNamed(basic, "ItemsView") ?? throw new InvalidDataException("mobile_combat_skill_scroll_missing");
        _mobileCombatSkillScroll = panel.MakePanelScroll(list, "MobileCombatSkillsScroll") ?? throw new InvalidDataException("mobile_combat_skill_clip_missing");
        BindMobileCombatSkillScrollCancellation(panel, _mobileCombatSkillScroll);
        // Keep the original status origin, width and font. Its NEW long text
        // scrolls inside the existing space above the authored item-list clip.
        var statusOwner = (Control)status.GetParent();
        var statusHost = (Control)statusOwner.GetParent();
        var statusBounds = SourcePrefabView.BoundsIn(status, statusHost);
        float listTop = (statusHost.GetGlobalTransform().AffineInverse() * _mobileCombatSkillScroll.GetGlobalTransform()).Origin.Y;
        var statusRect = new Rect2(statusBounds.Position, new Vector2(statusBounds.Size.X, listTop - statusBounds.Position.Y));
        if (statusRect.Size.Y <= 0) throw new InvalidDataException("mobile_combat_skill_status_bounds");
        _mobileCombatSkillStatusScroll = panel.MakeScroll(statusHost, statusRect, statusOwner, "MobileCombatSkillStatusScroll");
        RefreshMobileCombatSkillStatusBounds();
        BindMobileCombatSkillSlider(panel, basic, list, _mobileCombatSkillScroll);
        RenderMobileCombatSkillRows(); return true;
    }
}
