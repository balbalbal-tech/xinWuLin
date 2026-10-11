using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // NEW responsive arrangement of retained MainWindow widgets. Source JSON,
    // atlases, callbacks and authoritative values are unchanged. Empty source
    // placeholders and unbound features have no invisible world hit areas.
    private Control? _adventureHudMenu;
    private void ToggleAdventureHudMenu()
    {
        if (_adventureHudMenu is { } menu && GodotObject.IsInstanceValid(menu))
        {
            menu.Visible = !menu.Visible;
        }
    }
    private void ArrangeAdventureHud(Jianxia2.Shared.BusinessActorState actor)
    {
        if (_adventureHud is not { } hud || hud.Object("MainWindow") is not { } root) return;
        // Source containers have center pivots and nested offsets; keeping the
        // hierarchy while moving just a parent leaves HP/name outside the edge.
        // Reparent only retained widgets, then give each one an explicit cell.
        var originals = root.GetChildren().OfType<Control>().ToArray();
        foreach (var child in originals) child.Visible = false;
        var regions = new Control { Name = "AdventureHudRegions", MouseFilter = MouseFilterEnum.Ignore };
        root.AddChild(regions); Ui.Fill(regions);
        Control Move(string name, Control parent, Vector2 point, Vector2 size, LayoutPreset anchor = LayoutPreset.TopLeft)
        {
            var item = hud.Object(name) ?? throw new InvalidDataException("hud_source_missing:" + name);
            item.Reparent(parent, false); item.Visible = true; item.Scale = Vector2.One; item.Rotation = 0;
            Ui.Anchor(item, anchor, point, size); return item;
        }
        void TextCell(string name, Vector2 position, Vector2 size, bool wrap = false)
        {
            Move(name, regions, position, size);
            if (hud.Component<Label>(name) is { } label)
            {
                label.AutowrapMode = wrap ? TextServer.AutowrapMode.WordSmart : TextServer.AutowrapMode.Off;
                label.ClipText = true; label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
                label.VerticalAlignment = VerticalAlignment.Center; Ui.Fill(label);
            }
        }
        TextCell("$playerName", new(24, 16), new(430, 44));
        Move("$ptotoBtn", regions, new(16, 68), new(84, 84));
        if (hud.Component<Button>("$ptotoBtn") is { } portraitButton) portraitButton.Visible = false;
        if (hud.Component<SourcePrefabImage>("$ptotoBtn") is { } portrait) Ui.Fill(portrait);
        Move("$bg", regions, new(30, 160), new(56, 60));
        TextCell("$HeroLevel", new(34, 173), new(48, 36));
        BindAdventureHudData(actor, regions);
        foreach (var (name, y) in new[] { ("$myHpSlider", 70f), ("$myMpSlider", 108f), ("$myJlSlider", 146f) })
        {
            var bar = Move(name, regions, new(104, y), new(300, 30));
            foreach (var child in bar.GetChildren().OfType<Control>()) { Ui.Anchor(child, LayoutPreset.TopLeft, Vector2.Zero, bar.Size); }
        }
        Move("$expSlider", regions, new(104, 188), new(300, 16));
        if (hud.Object("$expSlider") is { } exp)
            foreach (var child in exp.GetChildren().OfType<Control>()) Ui.Anchor(child, LayoutPreset.TopLeft, Vector2.Zero, exp.Size);
        TextCell("$lblexp", new(176, 208), new(228, 32));
        var experienceCaption = new Label { Name = "HudExperienceCaption", Text = "经验", Position = new(104, 208), Size = new(70, 32), MouseFilter = MouseFilterEnum.Ignore };
        experienceCaption.AddThemeFontOverride("font", hud.Component<Label>("$lblexp")!.GetThemeFont("font"));
        experienceCaption.AddThemeFontSizeOverride("font_size", 25); regions.AddChild(experienceCaption);
        var level = Move("$Manuallevelup", regions, new(420, 188), new(46, 46));
        level.TooltipText = OrdinaryGrowthText;
        var location = Move("TimeBG", regions, new(-390, 18), new(366, 88), LayoutPreset.TopRight);
        if (hud.Object("$timeLabel") is { } time)
        { Ui.Anchor(time, LayoutPreset.TopLeft, new(12, 8), new(342, 72)); }
        if (hud.Component<Label>("$timeLabel") is { } locationText)
        { locationText.AutowrapMode = TextServer.AutowrapMode.Off; locationText.ClipText = true; locationText.HorizontalAlignment = HorizontalAlignment.Right; }
        if (hud.Component<SourcePrefabImage>("TimeBG") is { } timeBackground) timeBackground.Visible = false;
        // Reuse the original NGUI ChatPanel's nine-slice, not a synthesized
        // chat box. This frames actual notices only; sending is not connected.
        if (_ordinarySkillBar?.Object("$ChatPanel?") is { } sourceChat &&
            SourcePrefabView.ChildComponent<SourcePrefabImage>(sourceChat, "BG") is { } sourceMessageBackground)
        {
            sourceMessageBackground.Reparent(regions, false);
            sourceMessageBackground.Name = "HudNoticeSourceBackground";
            sourceMessageBackground.Visible = true; sourceMessageBackground.ZAsRelative = true;
            sourceMessageBackground.ZIndex = -1; sourceMessageBackground.Tint = new(1, 1, 1, .72f);
            Ui.Anchor(sourceMessageBackground, LayoutPreset.BottomLeft, new(16, -124), new(676, 108));
            var locationBackground = new SourcePrefabImage { Name = "HudLocationSourceBackground",
                Texture = sourceMessageBackground.Texture, Borders = sourceMessageBackground.Borders,
                ImageType = sourceMessageBackground.ImageType, Tint = new(1, 1, 1, .72f), ZIndex = -1 };
            regions.AddChild(locationBackground);
            Ui.Anchor(locationBackground, LayoutPreset.TopRight, new(-390, 18), new(366, 88));
        }
        var message = Move("$chatLabel", regions, new(32, -112), new(644, 84), LayoutPreset.BottomLeft);
        if (hud.Component<Label>("$chatLabel") is { } text)
        { text.AutowrapMode = TextServer.AutowrapMode.WordSmart; text.ClipText = true; text.MaxLinesVisible = 3; text.AddThemeFontSizeOverride("font_size", 26); text.VerticalAlignment = VerticalAlignment.Center; Ui.Fill(text); }
        // The task placeholder had its image hidden but its callback active.
        // Bind its already-supported journal action to the real quest artwork.
        if (hud.Component<SourcePrefabImage>("$taskBtn") is { } task && hud.Component<SourcePrefabImage>("$QuestListBtn") is { } questArt)
        { task.Texture = questArt.Texture; task.Visible = true; task.QueueRedraw(); }
        Captioned("$taskBtn", "任务", new(24, 268), LayoutPreset.TopLeft);
        BindAdventureHudTaskTracker(regions);
        Captioned("$AttributeBtn", "装备", new(-318, -116), LayoutPreset.BottomRight);
        Captioned("$bagBtn", "背包", new(-218, -116), LayoutPreset.BottomRight);
        Captioned("$skillFormBtn", "技能", new(-118, -116), LayoutPreset.BottomRight);
        if (hud.Component<SourcePrefabImage>("$menuBtn") is { } menuArt && hud.Component<SourcePrefabImage>("$Setting1") is { } settingsArt)
        { menuArt.Texture = settingsArt.Texture; menuArt.QueueRedraw();
          if (hud.Component<SourcePrefabImage>("$Setting") is { } returnArt) returnArt.Texture = settingsArt.Texture; }
        Captioned("$menuBtn", "系统", new(-118, -230), LayoutPreset.BottomRight);
        Captioned("$moveBtn", "停止", new(-118, -366), LayoutPreset.BottomRight);
        _adventureHudMenu = new Control { Name = "AdventureHudSystemMenu", Visible = false, MouseFilter = MouseFilterEnum.Ignore };
        regions.AddChild(_adventureHudMenu); Ui.Anchor(_adventureHudMenu, LayoutPreset.BottomRight, new(-336, -350), new(210, 114));
        Captioned("$Setting", "角色列表", Vector2.Zero, LayoutPreset.TopLeft, _adventureHudMenu);
        Captioned("$Setting1", "退出登录", new(110, 0), LayoutPreset.TopLeft, _adventureHudMenu);
        // Existing isolated diagnostic entrypoints stay available under System
        // until an ordinary-service snapshot hides them, never over the map title.
        int diagnosticRow = 0;
        foreach (var diagnostic in _page.GetChildren().OfType<Button>().Where(b => b.Name == "ActiveSkillsOpen" || b.Name == "CombatSkillsOpen").ToArray())
        { diagnostic.Reparent(_adventureHudMenu, false); Ui.Anchor(diagnostic, LayoutPreset.TopLeft, new(0, -100 + diagnosticRow++ * 46), new(220, 40)); }
        hud.SetVisible("$opened", false); hud.SetVisible("$closed", false);
        foreach (var label in SourcePrefabView.Descendants(regions).OfType<Label>())
        { label.AddThemeColorOverride("font_outline_color", Colors.Black); label.AddThemeConstantOverride("outline_size", 3); }
        if (hud.Component<SourcePrefabImage>("$Manuallevelup") is { } upgradeArt)
            upgradeArt.Modulate = OrdinaryGrowthCanUpgrade ? Colors.White : new Color(.45f, .45f, .45f, .85f);
        // All world-facing controls are now visible retained cells. Unavailable
        // social, riding, auto-combat and chat buttons remain hidden, not fake.
        foreach (var (_, button) in hud.Buttons()) button.FocusMode = FocusModeEnum.None;
        if (!CombatTestSkillHudOwnsSlots && _ordinarySkillBar is { } skills && skills.Object("MainWindow") is { } skillRoot)
        {
            foreach (var (slot, x) in new[] { (_ordinarySkillSlot, -76f), (_ordinaryJiayeSlot, 76f) })
            {
                if (slot is null) continue;
                slot.Reparent(skillRoot, false); slot.SetAnchorsPreset(LayoutPreset.BottomLeft);
                slot.Position = new(0, 0); slot.Scale = Vector2.One;
            }
            void FitSkills()
            {
                if (CombatTestSkillHudOwnsSlots || !ReferenceEquals(hud,_adventureHud) || !ReferenceEquals(skills,_ordinarySkillBar) ||
                    !GodotObject.IsInstanceValid(hud) || !GodotObject.IsInstanceValid(skills)) return;
                // NGUI and UGUI can have different aspect-ratio canvas origins.
                // Resolve through global coordinates on every resize.
                var canvas = skillRoot.GetGlobalTransform().AffineInverse();
                foreach (var (slot, x) in new[] { (_ordinarySkillSlot, -76f), (_ordinaryJiayeSlot, 76f) })
                    if (slot is not null && GodotObject.IsInstanceValid(slot) && slot.GetParent()==skillRoot)
                        slot.Position = canvas * (root.GetGlobalTransform() * new Vector2(root.Size.X / 2 + x, root.Size.Y - 88));
            }
            hud.Resized += () => Callable.From(FitSkills).CallDeferred(); FitSkills();
        }
        void Captioned(string name, string caption, Vector2 position, LayoutPreset anchor, Control? parent = null, bool crop = true)
        {
            var item = Move(name, parent ?? regions, position, new(88, 104), anchor);
            foreach (var graphic in SourcePrefabView.Descendants(item).OfType<SourcePrefabImage>())
            {
                if (graphic.Texture is AtlasTexture atlas && crop)
                {
                    // Original atlas art contains Vietnamese captions. Retain
                    // its upper icon pixels; provide the actual Chinese action
                    // below without modifying any texture bytes.
                    const float retainedHeight = .72f;
                    graphic.Texture = new AtlasTexture { Atlas = atlas.Atlas, Region = new Rect2(atlas.Region.Position, new(atlas.Region.Size.X, atlas.Region.Size.Y * retainedHeight)), FilterClip = true };
                }
                Ui.Anchor(graphic, LayoutPreset.TopLeft, Vector2.Zero, new(88, 72));
                graphic.QueueRedraw();
            }
            // Off/on children have source offsets; align their artwork and the
            // button to one identical cell, rather than leaving 12px dead edges.
            foreach (var child in item.GetChildren().OfType<Control>())
                if (child is not Button && child.HasMeta("unity_name")) Ui.Anchor(child, LayoutPreset.TopLeft, Vector2.Zero, new(88, 72));
            var label = new Label { Name = "HudCaption", Text = caption, Position = new(0, 76), Size = new(88, 28), HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
            label.AddThemeFontOverride("font", hud.Component<Label>("$playerName")!.GetThemeFont("font"));
            label.AddThemeFontSizeOverride("font_size", 23); label.AddThemeColorOverride("font_outline_color", Colors.Black); label.AddThemeConstantOverride("outline_size", 4); item.AddChild(label);
            item.SetMeta("hud_action_cell", true);
        }
    }
}
