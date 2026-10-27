using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? AdventureLeaveRequested, AdventureStopRequested;
    public string AdventureNotice { get; private set; } = "";
    private SourcePrefabView? _adventureHud;
    public void ShowAdventureWorld(BusinessActorState actor)
    {
        if (WantedEnvelopeProbeOnly) { Page = "adventure"; return; }
        ResetBusinessUi(); CloseModal(); HideSourceLoading();
        Page = "adventure"; Ui.Clear(_page); _sourceLogin = null; _sourceHud = null; _self = null; _snapshot = null;
        if (_sourceNotice is not null && GodotObject.IsInstanceValid(_sourceNotice)) _sourceNotice.Visible = false;
        _adventureHud = SourcePrefabView.Create(_page, "MainWindow"); _adventureHud.ShowRoot();
        foreach (var (name, button) in _adventureHud.Buttons())
        { button.Disabled = true; button.TooltipText = "此入口尚未开放"; }
        foreach (string name in new[] { "$heroMsgHint", "$mailMsgHint", "$cancelInteractiveBtn", "$commerceQuestbtn", "$btnMenuTweener", "$autoOn", "$autoOff", "$changeTempAcc", "$OtherActivityGrid", "$heroBuffGrid", "$posunIcon", "$HongQiRedDot", "$Manuallevelup" })
            _adventureHud.SetVisible(name, false);
        // These quantities have not been sent in the authenticated player wire
        // state. Do not fabricate a full health bar or a network/player count.
        foreach (string name in new[] { "$hpLbl", "$mpLbl", "$lblexp", "$JlLbl", "$WorldLevel" }) _adventureHud.SetText(name, "—");
        foreach (string name in new[] { "$myHpSlider/fg", "$myMpSlider/fg", "$myJlSlider/fg", "$expSlider/Foreground" }) _adventureHud.SetFill(name, 0);
        HideAdventureUnboundGraphics(_adventureHud);
        _adventureHud.SetText("$playerName", actor.Name); _adventureHud.SetText("$HeroLevel", actor.Level.ToString());
        _adventureHud.SetText("$timeLabel", "泉州");
        if(actor.Adventure is { } self) UpdateAdventurePlayer(self);
        void Bind(string name, Action action, string qa, string hint)
        {
            if (_adventureHud.Bind(name, action, qa) is { } button) { button.Disabled = false; button.TooltipText = hint; }
        }
        Bind("$menuBtn", () => _adventureHud?.SetVisible("$btnMenuTweener", !(_adventureHud.Object("$btnMenuTweener")?.Visible ?? false)), "AdventureMenu", "菜单");
        Bind("$Setting", () => AdventureLeaveRequested?.Invoke(), "AdventureReturn", "返回角色列表 · Esc");
        Bind("$Setting1", () => Logout?.Invoke(), "AdventureLogout", "退出登录");
        Bind("$moveBtn", () => AdventureStopRequested?.Invoke(), "AdventureStop", "停止行走 · 空格");
        _status = new Label { Name = "AdventureStatus", Visible = false }; _page.AddChild(_status);
        SetAdventureNotice("正在载入泉州…可按 Esc 返回角色列表");
        BindStarterStoryHud(_adventureHud);
    }
    public void UpdateAdventureWorld(BusinessActorState actor, AdventureMovementState movement)
    {
        if (Page != "adventure" || WantedEnvelopeProbeOnly) return;
        _adventureHud?.SetText("$playerName", actor.Name); _adventureHud?.SetText("$HeroLevel", actor.Level.ToString());
        _adventureHud?.SetText("$timeLabel", "泉州");
        if (_adventureHud?.Object("$timeLabel") is { } location)
            location.TooltipText = $"服务器位置 ({movement.XQ16 / 65536d:F2}, {movement.YQ16 / 65536d:F2})\n" + (movement.Saved ? "已保存" : "尚未确认保存");
    }
    public void UpdateAdventurePlayer(AdventurePlayerSummary self)
    {
        if (Page != "adventure" || WantedEnvelopeProbeOnly) return;
        _adventureHud?.SetText("$hpLbl", $"{self.Hp}/{self.MaxHp}");
        _adventureHud?.SetFill("$myHpSlider/fg", self.Hp / (double)self.MaxHp);
        _adventureHud?.SetText("$lblexp", self.Experience.ToString());
    }
    public void SetAdventureNotice(string message)
    {
        AdventureNotice = message;
        if (Page != "adventure" || WantedEnvelopeProbeOnly) return;
        _adventureHud?.SetText("$chatLabel", message);
        if (_status is not null && GodotObject.IsInstanceValid(_status)) _status.Text = message;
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
    public void ResetAdventureWorld() { _adventureHud = null; AdventureNotice = ""; }
}
