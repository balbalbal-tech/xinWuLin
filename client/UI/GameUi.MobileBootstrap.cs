using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private MobileMapPresentation? _mobileHudMap;
    public event Func<bool>? MobileEquipmentToggleRequested;
    public bool MobileOwnerHpFixtureEnabled { get; set; }
    public bool MobileRepeatedUiEnabled { get; set; }
    public bool MobileOnePathUiEnabled { get; set; }
    private string MobileBootstrapScopeNotice => MobileOwnerHpFixtureEnabled ? "HP同步测试数据 / fixture：非真实战斗，不修改保存进度。" : MobileRepeatedUiEnabled ? "NEW 连续点击有限验证：空格停止；无自动纠偏，显示与服务端可能漂移。" : MobileOnePathUiEnabled
        ? "NEW 单路径：每次选角可点击地面移动一次；空格请求停止；战斗未开放。"
        : "NEW 静态联通：行走、战斗、技能和背包未开放。";

    // Uses the retained MainWindow art, without synthesizing any legacy actor,
    // movement/world revision, inventory bag, saved flag or gameplay binding.
    public void ShowMobileBootstrapWorld(MobileMapPresentation map)
    {
        if (Page == "adventure" && _mobileHudMap == map && _adventureHud is not null) return;
        ResetBusinessUi(); ResetAdventureWorld(); CloseModal(); HideSourceLoading();
        Page = "adventure"; Ui.Clear(_page); _sourceLogin = null; _sourceHud = null; _self = null; _snapshot = null;
        if (_sourceNotice is not null && GodotObject.IsInstanceValid(_sourceNotice)) _sourceNotice.Visible = false;
        CreateAdventureHudShell(); _mobileHudMap = map;
        var hud = _adventureHud!;
        hud.SetText("$playerName", "等待服务器角色"); hud.SetText("$HeroLevel", "—");
        string mapName = map.InstanceGuid.MapId == 25 ? "泉州" : $"地图{map.InstanceGuid.MapId}";
        hud.SetText("$timeLabel", mapName + (MobileRepeatedUiEnabled ? " · 连续点击验证" : MobileOnePathUiEnabled ? " · 单路径验证" : " · 静态联通"));
        void Bind(string name, Action action, string qa, string hint)
        {
            if (hud.Bind(name, () => {
                if (Page == "adventure" && _mobileHudMap == map && ReferenceEquals(hud, _adventureHud)) action();
            }, qa) is { } button)
            { button.Disabled = false; button.TooltipText = hint; button.FocusMode = FocusModeEnum.None; }
        }
        Bind("$menuBtn", ToggleAdventureHudMenu, "MobileBootstrapMenu", "系统菜单");
        Bind("$WorldMapBtn", ShowMobileMapTravelGuide, "MobileMapTravelGuide", "地图说明与步行门户（需明确点击，不会瞬移）");
        Bind("$bagBtn", () =>
        {
            if (MobileEquipmentToggleRequested?.Invoke() == true && _adventureHudMenu is { } menu) menu.Visible = false;
        }, "MobileEquipmentOpen", "背包与装备 · I / F4");
        Bind("$QuestListBtn", () =>
        {
            if (MobileTaskJournalToggleRequested?.Invoke() == true && _adventureHudMenu is { } menu) menu.Visible = false;
        }, "MobileTaskJournalOpen", "任务记录（只读） · F6");
        Bind("$Setting", () => AdventureLeaveRequested?.Invoke(), "MobileBootstrapReturn", "返回角色列表 · Esc");
        Bind("$Setting1", () => Logout?.Invoke(), "MobileBootstrapLogout", "退出登录");
        _status = new Label { Name = "MobileBootstrapStatus", Visible = false }; _page.AddChild(_status);
        ArrangeMobileBootstrapHud(hud);
        SetMobileBootstrapNotice($"正在载入{mapName}原场景…可按 Esc 返回角色列表");
    }

    public void UpdateMobileBootstrapWorld(MobileBootstrapSnapshot snapshot, bool geometryReady, bool heroReady, string npcStatus, MobileNativeClockPresentation? clock = null, Func<MobileMapTravelGuideSnapshot?>? mapGuide = null, long? nextLevelExperienceCost = null, bool manualLevelUpAccepted = false, MobileMotionPresentation? minimapMotion = null, bool minimapMotionCurrent = false, Jianxia2.Shared.MobileTaskFlowExperienceDomain? taskFlowDomain = null, Jianxia2.Client.Networking.OrdinaryObjects.New_OrdinaryRenderScope? minimapScope = null)
    {
        ObserveMobileHeroPortrait(snapshot);
        ObserveMobileMinimap(snapshot, minimapMotion, minimapMotionCurrent && geometryReady && heroReady, minimapScope);
        if (Page != "adventure" || _mobileHudMap is null || snapshot.Map != _mobileHudMap || _adventureHud is not { } hud) return;
        _mobileMapTravelGuideProvider = mapGuide;
        if (clock is not null) hud.SetText("$timeLabel", clock.DisplayText);
        if (snapshot.Entered && snapshot.Hero is { } hero)
        {
            hud.SetText("$playerName", snapshot.CurrentName(hero.Guid)); hud.SetText("$HeroLevel", snapshot.CurrentLevel?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "—");
            hud.SetText("$hpLbl", $"{snapshot.CurrentHp}/{snapshot.CurrentMaxHp}"); hud.SetFill("$myHpSlider/fg", snapshot.CurrentHpRatio);
        }
        else
        {
            hud.SetText("$playerName", "等待服务器角色"); hud.SetText("$HeroLevel", "—");
            hud.SetText("$hpLbl", "—"); hud.SetFill("$myHpSlider/fg", 0);
        }
        ObserveMobileExperience(snapshot, nextLevelExperienceCost, manualLevelUpAccepted, taskFlowDomain);
        // Original MainWindow.RefreshHPMP reads actual slots5/6. Null means the
        // current network owner has not supplied MP; zero is not an unknown marker.
        bool mpKnown = snapshot.Entered && snapshot.CurrentMp is not null && snapshot.CurrentMaxMp is not null;
        hud.SetText("$mpLbl", mpKnown ? $"{snapshot.CurrentMp}/{snapshot.CurrentMaxMp}" : "—");
        hud.SetFill("$myMpSlider/fg", mpKnown ? snapshot.CurrentMpRatio ?? 0 : 0);
        if (hud.Component<Label>("$mpLbl") is { } mpLabel)
            mpLabel.TooltipText = mpKnown ? "当前服务器角色内力 / 最大内力" : "等待当前服务器角色内力数据";
        // Original RefreshPhysicalPower reads AP/MaxAP slots11/12 (GS stamina).
        bool apKnown = snapshot.Entered && snapshot.CurrentAp is not null && snapshot.CurrentMaxAp is not null;
        hud.SetText("$JlLbl", apKnown ? $"{snapshot.CurrentAp}/{snapshot.CurrentMaxAp}" : "—");
        hud.SetFill("$myJlSlider/fg", apKnown ? snapshot.CurrentApRatio ?? 0 : 0);
        if (hud.Component<Label>("$JlLbl") is { } apLabel)
            apLabel.TooltipText = apKnown ? "服务器角色体力；当前仅入场快照，消耗与恢复未开放" : "等待当前服务器角色体力数据";
        string npcName = snapshot.Map.PortalTravel && snapshot.Map.InstanceGuid.MapId == 25 ? "普通NPC" : snapshot.Map.InstanceGuid.MapId == 8 ? "明教接引人司行方" : "野叟";
        string npc = !snapshot.Map.Definition.AllowsOrdinaryCreature ? "此地图未配置普通NPC" : npcStatus switch { "rendered" => npcName + "已显示", "loading" => npcName + "资源载入中", "removed" => npcName + "已移除", _ => "等待服务器" + npcName + "采样" };
        string mapName = snapshot.Map.InstanceGuid.MapId == 25 ? "泉州" : $"地图{snapshot.Map.InstanceGuid.MapId}";
        string phase = !geometryReady ? mapName + "场景载入中" : !snapshot.Entered ? "等待服务器进入确认" :
            !heroReady ? "等待角色资源" : mapName + "角色已显示";
        SetMobileBootstrapNotice(phase + "；" + npc + "。Esc 返回角色列表");
    }

    public void SetMobileBootstrapNotice(string message)
    {
        if (_mobileHudMap is null || Page != "adventure") return;
        string text = MobileBootstrapScopeNotice + "\n" + message;
        if (AdventureNotice != text) SetAdventureNotice(text);
        ApplyMobileSystemChat();
    }
    private void ResetMobileBootstrapHud() { ResetMobileTargetCycleHud(); ResetMobileMinimap(); ResetMobileHeroPortrait(); _mobileHudMap = null; _mobileSystemChatText = ""; _mobileMapTravelGuideProvider = null; CloseMobileMapTravelGuide(); }

    // A narrow NEW arrangement of the same source widgets. The larger legacy
    // arrangement binds gameplay, task tracking and an equipped bag, so it is
    // intentionally not entered by this read-only static display.
    private void ArrangeMobileBootstrapHud(SourcePrefabView hud)
    {
        var root = hud.Object("MainWindow") ?? throw new InvalidDataException("mobile_hud_source_missing");
        foreach (var child in root.GetChildren().OfType<Control>()) child.Visible = false;
        var regions = new Control { Name = "MobileBootstrapHudRegions", MouseFilter = MouseFilterEnum.Ignore };
        root.AddChild(regions); Ui.Fill(regions);
        Control Move(string name, Control parent, Vector2 position, Vector2 size, LayoutPreset anchor = LayoutPreset.TopLeft)
        {
            var item = hud.Object(name) ?? throw new InvalidDataException("mobile_hud_widget_missing");
            item.Reparent(parent, false); item.Visible = true; item.Scale = Vector2.One; item.Rotation = 0;
            Ui.Anchor(item, anchor, position, size); return item;
        }
        void Text(string name, Vector2 position, Vector2 size, LayoutPreset anchor = LayoutPreset.TopLeft, bool wrap = false)
        {
            Move(name, regions, position, size, anchor);
            if (hud.Component<Label>(name) is not { } label) throw new InvalidDataException("mobile_hud_label_missing");
            label.AutowrapMode = wrap ? TextServer.AutowrapMode.WordSmart : TextServer.AutowrapMode.Off;
            label.ClipText = true; label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            label.VerticalAlignment = VerticalAlignment.Center; Ui.Fill(label);
        }
        Text("$playerName", new(24, 16), new(430, 44));
        Move("$ptotoBtn", regions, new(8, 76), new(84, 84));
        Move("$bg", regions, new(24, 168), new(56, 60));
        Text("$HeroLevel", new(28, 181), new(48, 36));
        var hp = Move("$myHpSlider", regions, new(100, 76), new(304, 32));
        foreach (var child in hp.GetChildren().OfType<Control>()) Ui.Anchor(child, LayoutPreset.TopLeft, Vector2.Zero, hp.Size);
        var mp = Move("$myMpSlider", regions, new(100, 116), new(304, 32));
        foreach (var child in mp.GetChildren().OfType<Control>()) Ui.Anchor(child, LayoutPreset.TopLeft, Vector2.Zero, mp.Size);
        if (hud.At<SourcePrefabImage>("$myMpSlider/bg") is { } mpBackground)
        { mpBackground.Visible = true; mpBackground.Modulate = new Color(.18f, .18f, .18f, 1); }
        hud.SetText("$mpLbl", "—"); hud.SetFill("$myMpSlider/fg", 0);
        if (hud.Component<Label>("$mpLbl") is { } mpLabel) mpLabel.TooltipText = "等待当前服务器角色内力数据";
        var ap = Move("$myJlSlider", regions, new(100, 156), new(304, 32));
        foreach (var child in ap.GetChildren().OfType<Control>()) Ui.Anchor(child, LayoutPreset.TopLeft, Vector2.Zero, ap.Size);
        if (hud.At<SourcePrefabImage>("$myJlSlider/bg") is { } apBackground)
        { apBackground.Visible = true; apBackground.Modulate = new Color(.18f, .18f, .18f, 1); }
        hud.SetText("$JlLbl", "—"); hud.SetFill("$myJlSlider/fg", 0);
        if (hud.Component<Label>("$JlLbl") is { } apLabel) apLabel.TooltipText = "等待当前服务器角色体力数据";
        Text("$lblexp", new(100, 196), new(304, 36));
        if (hud.Component<Label>("$lblexp") is { } experience)
        { experience.AddThemeFontSizeOverride("font_size", 22); experience.MouseFilter = MouseFilterEnum.Pass; }
        var experienceBar = Move("$expSlider", regions, new(100, 235), new(304, 18));
        foreach (var child in experienceBar.GetChildren().OfType<Control>()) Ui.Anchor(child, LayoutPreset.TopLeft, Vector2.Zero, experienceBar.Size);
        if (hud.At<SourcePrefabImage>("$expSlider/Background1") is { } experienceBackground)
        { experienceBackground.Visible = true; experienceBackground.Modulate = new Color(.18f, .18f, .18f, 1); }
        // Never flash the source prefab's authored full fill before a known projection.
        experienceBar.Visible = false; hud.SetText("$lblexp", "经验 — · 阈值未知");
        Text("$timeLabel", new(-390, 18), new(366, 72), LayoutPreset.TopRight);
        Text("$chatLabel", new(24, -140), new(700, 116), LayoutPreset.BottomLeft, wrap: true);
        if (hud.Component<Label>("$chatLabel") is { } notice) { notice.MaxLinesVisible = 4; notice.AddThemeFontSizeOverride("font_size", 24); }
        if (hud.Component<SourcePrefabImage>("$menuBtn") is { } menu && hud.Component<SourcePrefabImage>("$Setting1") is { } settings)
        {
            menu.Texture = settings.Texture; menu.QueueRedraw();
            if (hud.Component<SourcePrefabImage>("$Setting") is { } back) back.Texture = settings.Texture;
        }
        _adventureHudMenu = new Control { Name = "MobileBootstrapSystemMenu", Visible = false, MouseFilter = MouseFilterEnum.Ignore };
        regions.AddChild(_adventureHudMenu);
        Ui.Anchor(_adventureHudMenu, LayoutPreset.BottomRight, new(-666, -246), new(540, 114));
        Caption("$menuBtn", "系统", regions, new(-118, -116), LayoutPreset.BottomRight);
        Caption("$Setting", "角色列表", _adventureHudMenu, Vector2.Zero, LayoutPreset.TopLeft);
        Caption("$Setting1", "退出登录", _adventureHudMenu, new(110, 0), LayoutPreset.TopLeft);
        Caption("$WorldMapBtn", "地图说明", _adventureHudMenu, new(220, 0), LayoutPreset.TopLeft);
        Caption("$bagBtn", "背包", _adventureHudMenu, new(330, 0), LayoutPreset.TopLeft);
        Caption("$QuestListBtn", "任务", _adventureHudMenu, new(440, 0), LayoutPreset.TopLeft);
        foreach (var label in SourcePrefabView.Descendants(regions).OfType<Label>())
        { label.AddThemeColorOverride("font_outline_color", Colors.Black); label.AddThemeConstantOverride("outline_size", 3); }
        foreach (var (name, button) in hud.Buttons())
        {
            button.FocusMode = FocusModeEnum.None;
            if (name is not ("$menuBtn" or "$Setting" or "$Setting1" or "$WorldMapBtn" or "$bagBtn" or "$QuestListBtn"))
            { button.Disabled = true; button.MouseFilter = MouseFilterEnum.Ignore; button.TooltipText = MobileBootstrapScopeNotice; }
        }
        BindMobileHeroPortrait(hud);
        BindMobileTargetCycle(hud, regions);
        BindMobileMinimap(regions);
        void Caption(string name, string title, Control parent, Vector2 position, LayoutPreset anchor)
        {
            var item = Move(name, parent, position, new(88, 104), anchor);
            foreach (var graphic in SourcePrefabView.Descendants(item).OfType<SourcePrefabImage>())
            {
                if (name is "$bagBtn" or "$QuestListBtn") graphic.PreserveAspect = true;
                else if (graphic.Texture is AtlasTexture atlas)
                    graphic.Texture = new AtlasTexture { Atlas = atlas.Atlas, Region = new Rect2(atlas.Region.Position,
                        new(atlas.Region.Size.X, atlas.Region.Size.Y * .72f)), FilterClip = true };
                Ui.Anchor(graphic, LayoutPreset.TopLeft, Vector2.Zero, new(88, 72)); graphic.QueueRedraw();
            }
            foreach (var child in item.GetChildren().OfType<Control>())
                if (child is not Button && child.HasMeta("unity_name")) Ui.Anchor(child, LayoutPreset.TopLeft, Vector2.Zero, new(88, 72));
            var caption = new Label { Name = "MobileBootstrapCaption", Text = title, Position = new(0, 76), Size = new(88, 28),
                HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
            caption.AddThemeFontOverride("font", hud.Component<Label>("$playerName")!.GetThemeFont("font"));
            caption.AddThemeFontSizeOverride("font_size", 23); item.AddChild(caption);
        }
    }
}
