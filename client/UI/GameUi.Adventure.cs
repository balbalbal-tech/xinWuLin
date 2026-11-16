using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? AdventureLeaveRequested, AdventureStopRequested;
    public string AdventureNotice { get; private set; } = "";
    private SourcePrefabView? _adventureHud;
    public void ShowAdventureWorld(BusinessActorState actor)
    {
        if (WantedEnvelopeProbeOnly) { RememberCombatTestHudActor(actor); Page = "adventure"; return; }
        ResetBusinessUi(); CloseModal(); HideSourceLoading();
        RememberCombatTestHudActor(actor);
        _roleBagIdentity = actor.Adventure;
        Page = "adventure"; Ui.Clear(_page); _sourceLogin = null; _sourceHud = null; _self = null; _snapshot = null;
        if (_sourceNotice is not null && GodotObject.IsInstanceValid(_sourceNotice)) _sourceNotice.Visible = false;
        CreateAdventureHudShell();
        _adventureHud!.SetText("$playerName", actor.Name); _adventureHud.SetText("$HeroLevel", actor.Level.ToString());
        _adventureHud.SetText("$timeLabel", actor.GsMap == 204 ? "少林" : "泉州");
        if(actor.Adventure is { } self) UpdateAdventurePlayer(self);
        void Bind(string name, Action action, string qa, string hint)
        {
            if (_adventureHud.Bind(name, action, qa) is { } button) { button.Disabled = false; button.TooltipText = hint; }
        }
        Bind("$menuBtn", ToggleAdventureHudMenu, "AdventureMenu", "系统菜单");
        Bind("$Setting", () => AdventureLeaveRequested?.Invoke(), "AdventureReturn", "返回角色列表 · Esc");
        Bind("$Setting1", () => Logout?.Invoke(), "AdventureLogout", "退出登录");
        Bind("$moveBtn", () => AdventureStopRequested?.Invoke(), "AdventureStop", "停止行走 · 空格");
        _status = new Label { Name = "AdventureStatus", Visible = false }; _page.AddChild(_status);
        SetAdventureNotice("正在载入" + (actor.GsMap == 204 ? "少林" : "泉州") + "…可按 Esc 返回角色列表");
        BindStarterStoryHud(_adventureHud); BindCombatSkillsHud(); BindActiveSkillsHud(); BindOrdinaryGrowthHud(); BindOrdinaryCraftingHud(); BindOrdinaryCombatHud();
        ArrangeAdventureHud(actor);ApplyCombatTestStatus();
        if (actor.GsMap == 204)
            foreach (var (name, button) in _adventureHud.Buttons())
                if (name is not ("$menuBtn" or "$Setting" or "$Setting1" or "$moveBtn")) { button.Disabled = true; button.TooltipText = "少林当前仅开放行走与净圆NEW返程"; }
    }
    // Shared visual-only shell. No actor state, feature controller or action binding.
    private void CreateAdventureHudShell()
    {
        _adventureHud = SourcePrefabView.Create(_page, "MainWindow"); _adventureHud.ShowRoot();
        foreach (var (name, button) in _adventureHud.Buttons())
        { button.Disabled = true; button.TooltipText = "此入口尚未开放"; }
        foreach (string name in new[] { "$heroMsgHint", "$mailMsgHint", "$cancelInteractiveBtn", "$commerceQuestbtn", "$btnMenuTweener", "$autoOn", "$autoOff", "$changeTempAcc", "$OtherActivityGrid", "$heroBuffGrid", "$posunIcon", "$HongQiRedDot" })
            _adventureHud.SetVisible(name, false);
        // These quantities have not been sent in the authenticated player wire
        // state. Do not fabricate a full health bar or a network/player count.
        foreach (string name in new[] { "$hpLbl", "$mpLbl", "$lblexp", "$JlLbl", "$WorldLevel" }) _adventureHud.SetText(name, "—");
        foreach (string name in new[] { "$myHpSlider/fg", "$myMpSlider/fg", "$myJlSlider/fg", "$expSlider/Foreground" }) _adventureHud.SetFill(name, 0);
        HideAdventureUnboundGraphics(_adventureHud);
    }
    public void UpdateAdventureWorld(BusinessActorState actor, AdventureMovementState movement)
    {
        RememberCombatTestHudActor(actor);
        if (Page != "adventure" || WantedEnvelopeProbeOnly) return;
        _adventureHud?.SetText("$playerName", actor.Name); _adventureHud?.SetText("$HeroLevel", OrdinaryGrowthDisplayedLevel(actor).ToString());
        UpdateAdventureHudLocation(actor, movement);
        _adventureHud?.SetText("$timeLabel", $"{AdventureMapProfiles.Find(movement.GsMap, movement.ClientMap)?.Name}\n世界坐标 {Math.Round(movement.Position.X)}/{Math.Round(movement.Position.Z)}");
        if (_adventureHud?.Object("$timeLabel") is { } location)
            location.TooltipText = $"GS服务器坐标 ({movement.XQ16 / 65536d:F2}, {movement.YQ16 / 65536d:F2})\n原场景世界 X/Z ({movement.Position.X:F2}, {movement.Position.Z:F2})\n" + (movement.Saved ? "已保存" : "尚未确认保存");
        ApplyCombatTestStatus();
    }
    public void UpdateAdventurePlayer(AdventurePlayerSummary self)
    {
        RememberCombatTestHudPlayer(self);
        if (Page != "adventure" || WantedEnvelopeProbeOnly) return;
        UpdateRoleBagIdentity(self);
        _adventureHud?.SetText("$hpLbl", $"{self.Hp}/{self.MaxHp}");
        _adventureHud?.SetFill("$myHpSlider/fg", self.Hp / (double)self.MaxHp);
        _adventureHud?.SetText("$lblexp", OrdinaryGrowthDisplayedExperience(self).ToString());
        ApplyCombatTestStatus();
    }
    // Identity is per logical notice write, including an equal-text write.
    private object _adventureNoticeWrite = new();
    public void SetAdventureNotice(string message, bool prominent = false)
    { WriteAdventureNotice(message, prominent); }
    public object WriteOwnedAdventureNotice(string message)
        => WriteAdventureNotice(message, false);
    // Pure ownership query: equal text from a newer logical write is not this notice.
    public bool OwnsAdventureNotice(object token)
        => GodotObject.IsInstanceValid(this) && Page == "adventure" && ReferenceEquals(_adventureNoticeWrite, token);
    public void ReplaceOwnedAdventureNotice(object token, string message)
        => ReplaceOwnedAdventureNotice(token, message, null);
    public void ReplaceOwnedAdventureNotice(object token, string message, Func<bool>? stillCurrent)
    {
        // Do not introduce a synchronous UI callback into intent cancellation.
        // Recheck ownership at delivery, after any newer operation has written.
        Callable.From(() =>
        {
            if (GodotObject.IsInstanceValid(this) && Page == "adventure" && (stillCurrent is null || stillCurrent()) && ReferenceEquals(_adventureNoticeWrite, token))
                SetAdventureNotice(message);
        }).CallDeferred();
    }
    public void ReplaceOwnedAdventureNoticeNow(object token, string message, Func<bool> stillCurrent)
    {
        if (GodotObject.IsInstanceValid(this) && Page == "adventure" && stillCurrent() && ReferenceEquals(_adventureNoticeWrite, token))
            SetAdventureNotice(message);
    }
    private object WriteAdventureNotice(string message, bool prominent)
    {
        var token = new object(); _adventureNoticeWrite = token;
        AdventureNotice = message;
        if (Page != "adventure" || WantedEnvelopeProbeOnly) return token;
        _adventureHud?.SetText("$chatLabel", message);
        if (!ReferenceEquals(_adventureNoticeWrite, token)) return token;
        var notice = _adventureHud?.Object("$chatLabel");
        if (!ReferenceEquals(_adventureNoticeWrite, token)) return token;
        if (notice is not null) notice.TooltipText = message;
        if (!ReferenceEquals(_adventureNoticeWrite, token)) return token;
        if (_status is not null && GodotObject.IsInstanceValid(_status)) _status.Text = message;
        if (!ReferenceEquals(_adventureNoticeWrite, token)) return token;
        if (prominent) ShowAdventureShortNotice(message);
        // Return this call's token, not a later reentrant writer's identity.
        return token;
    }
    private void ShowAdventureShortNotice(string message)
    {
        // NEW trigger for committed rewards/one-shot errors, using the original
        // PromptBubblingBox asset and existing foreground depth. No replacement UI.
        ShowSourceNotice(message); _noticeTime = 8;
        var notice = _sourceNotice ?? throw new InvalidDataException("adventure_notice_source_missing");
        var label = notice.Component<Label>("Label") ?? throw new InvalidDataException("adventure_notice_source_label_missing");
        var background = notice.Component<SourcePrefabImage>("Bg") ?? throw new InvalidDataException("adventure_notice_source_background_missing");
        // The original panel depth10000 is normalized to3000 by the retained
        // renderer. Keep original Bg0/Label1 order at3500/3501: adding3500
        // again would clamp both to4000 and draw the later Bg over white text.
        if (!label.HasMeta("unity_widget_z") || label.GetMeta("unity_widget_z").AsInt32() != 3001 ||
            !background.HasMeta("unity_widget_z") || background.GetMeta("unity_widget_z").AsInt32() != 3000)
            throw new InvalidDataException("adventure_notice_source_depth_binding");
        notice.SetLegacyLayerOffset(500);
        label.Name = "AdventureTransientNoticeText";
        if (label.GetParent() is not Control labelOwner || background.GetParent() is not Control backgroundOwner ||
            labelOwner.Position.DistanceSquaredTo(backgroundOwner.Position) > .000001f || labelOwner.Scale != backgroundOwner.Scale)
            throw new InvalidDataException("adventure_notice_source_anchor_binding");
        // Exact original Bg anchors target Label: left/right -20/+20,
        // bottom/top -4/+4. Follow its source ResizeFreely label at runtime.
        void FitBackground()
        {
            if (!GodotObject.IsInstanceValid(label) || !GodotObject.IsInstanceValid(background) || label.IsQueuedForDeletion() || background.IsQueuedForDeletion()) return;
            background.Position = label.Position - new Vector2(20, 4);
            background.Size = label.Size + new Vector2(40, 8);
        }
        if (!label.HasMeta("adventure_notice_anchor_bound"))
        {
            label.SetMeta("adventure_notice_anchor_bound", true);
            // ResizeFreely updates Size before its centered Position. Follow
            // both boundaries so a deferred text layout cannot leave Bg behind.
            label.ItemRectChanged += FitBackground;
        }
        FitBackground();
    }
    private static void HideAdventureUnboundGraphics(SourcePrefabView hud)
    {
        // Exact source dynamic-icon placeholders. Keep controls and authored
        // feature icons; only suppress the bg_0027 graphic without a binding.
        foreach (string name in new[] { "$ptotoBtn", "$taskBtn", "$ActivityShowBtn" })
        {
            if (hud.Component<SourcePrefabImage>(name) is { } graphic) graphic.Visible = false;
            if (hud.Component<Button>(name) is { } button) button.TooltipText = name == "$ptotoBtn" ? "角色头像尚未开放" : "此入口尚未开放";
        }
        if (hud.At<SourcePrefabImage>("$HongQi/bg") is { } iconBackground) iconBackground.Visible = false;
        // The original bar backgrounds reuse the colored fill texture. A zero
        // fill alone would still show full MP/JL/XP that the server never sent.
        if (hud.At<SourcePrefabImage>("$myHpSlider/bg") is { } hpBackground) hpBackground.Modulate = new Color(.18f, .18f, .18f, 1);
        foreach (string path in new[] { "$myMpSlider/bg", "$myJlSlider/bg", "$expSlider/Background1" })
            if (hud.At<SourcePrefabImage>(path) is { } background) background.Visible = false;
        foreach (var (name, text) in new[] { ("$mpLbl", "内力未开放"), ("$JlLbl", "精力未开放") })
        { hud.SetText(name, text); if (hud.Component<Label>(name) is { } label) label.TooltipText = "服务器尚未提供此数值"; }
    }
    public void ResetAdventureWorld()
    {
        ResetMobileBootstrapHud();
        ResetCombatTestStatus();ResetOrdinaryCombatUi(); ResetOrdinaryGrowthHud(); ResetAdventureHudData();
        _adventureNoticeWrite = new();
        _adventureHud = null; _adventureHudMenu = null; AdventureNotice = ""; _noticeTime = 0;
        if (_sourceNotice is not null && GodotObject.IsInstanceValid(_sourceNotice))
        { _sourceNotice.Visible = false; _sourceNotice.SetLegacyLayerOffset(3500); }
    }
}
