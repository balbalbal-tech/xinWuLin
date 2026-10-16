using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using System.Globalization;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action<MobileEquipmentState, MobileHeroPresentation>? MobileManualLevelUpRequested;
    private MobileHeroPresentation? _mobileGrowthHero;
    private int? _mobileGrowthLevel;
    private long? _mobileGrowthExperience, _mobileGrowthCost;
    private bool _mobileGrowthEnabled, _mobileGrowthCanRequest;
    private string _mobileGrowthDispatchNote = "";
    private Button? _mobileGrowthButton;

    private void ResetMobileGrowth()
    {
        _mobileGrowthHero = null; _mobileGrowthLevel = null;
        _mobileGrowthExperience = _mobileGrowthCost = null;
        _mobileGrowthEnabled = _mobileGrowthCanRequest = false;
        _mobileGrowthDispatchNote = ""; _mobileGrowthButton = null;
    }

    private void ObserveMobileGrowth(MobileBootstrapSnapshot? snapshot, bool enabled, bool canRequest, long? cost)
    {
        var hero = snapshot is { Entered: true } ? snapshot.Hero : null;
        int? level = hero is null ? null : snapshot!.CurrentLevel;
        long? experience = hero is null ? null : snapshot!.CurrentExperience;
        if (!ReferenceEquals(hero, _mobileGrowthHero) || level != _mobileGrowthLevel || experience != _mobileGrowthExperience)
            _mobileGrowthDispatchNote = "";
        _mobileGrowthHero = hero; _mobileGrowthLevel = level; _mobileGrowthExperience = experience;
        _mobileGrowthEnabled = enabled && hero is not null;
        _mobileGrowthCanRequest = _mobileGrowthEnabled && canRequest;
        _mobileGrowthCost = _mobileGrowthEnabled ? cost : null;
    }

    private void BindMobileGrowth(SourcePrefabView panel, MobileEquipmentState state, long epoch)
    {
        // Reuse the original RoleAttrPageForm button and EXP labels. These two
        // originally inactive rows are explicitly NEW level/request-state text,
        // never a reconstruction of Fighting or Charm values.
        panel.SetVisible("fighting", true); panel.SetText("fighting", "等级：");
        panel.SetVisible("charm", true); panel.SetText("charm", "升级：");
        panel.SetVisible("$FightingBtn", false); panel.SetVisible("$CharmBtn", false);
        panel.SetVisible("$ManuallevelupBtn", true);
        // The inactive source row ends beside the original 87px upgrade button.
        // Keep this NEW status text inside that gap rather than over its collider.
        if (panel.Component<Label>("$CharmLabel") is { } statusLabel)
        {
            var bounds = new Vector2(70, 30);
            statusLabel.SetMeta("unity_bound_text_rect", bounds); statusLabel.Size = bounds;
        }
        _mobileGrowthButton = panel.Bind("$ManuallevelupBtn", () =>
        {
            if (!MobileEquipmentOpen || !ReferenceEquals(_mobileEquipment, state) ||
                !ReferenceEquals(_mobileEquipmentPanel, panel) || epoch != _mobileEquipmentEpoch ||
                !state.Active || !_mobileGrowthCanRequest || _mobileGrowthHero is not { } hero) return;
            MobileManualLevelUpRequested?.Invoke(state, hero);
        }, "MobileRoleManualLevelUp");
        if (_mobileGrowthButton is { } button)
        { button.FocusMode = FocusModeEnum.None; button.MouseFilter = MouseFilterEnum.Stop; }
        RefreshMobileGrowth();
    }

    public void ShowMobileManualLevelUpDispatch(MobileHeroPresentation hero, bool queued)
    {
        if (!MobileEquipmentOpen || !ReferenceEquals(hero, _mobileGrowthHero)) return;
        // 622 has no request sequence or success ACK. Queue admission must not
        // change a displayed level, EXP, or claim that the server upgraded it.
        _mobileGrowthDispatchNote = queued
            ? "升级请求已加入发送队列；等级和经验以服务器数据为准"
            : "升级请求未发出，请确认当前连接和角色状态";
        RefreshMobileGrowth();
    }

    private void RefreshMobileGrowth()
    {
        if (!MobileEquipmentOpen || _mobileEquipmentPanel is not { } panel) return;
        string level = _mobileGrowthLevel?.ToString(CultureInfo.InvariantCulture) ?? "—";
        string experience = _mobileGrowthExperience?.ToString(CultureInfo.InvariantCulture) ?? "—";
        string cost = _mobileGrowthCost?.ToString(CultureInfo.InvariantCulture) ?? "—";
        string status = _mobileGrowthHero is null ? "未同步" : !_mobileGrowthEnabled ? "未开放" :
            _mobileGrowthLevel == 2 ? "已达上限" : _mobileGrowthLevel != 1 ? "暂不支持" :
            _mobileGrowthExperience is null || _mobileGrowthCost is null ? "未同步" :
            !_mobileGrowthCanRequest ? "不可请求" : _mobileGrowthExperience.Value < _mobileGrowthCost.Value ? "经验不足" : "可请求";
        string detail = $"等级 {level} · 经验 {experience} · 升级所需 {cost}\n{status}";
        if (_mobileGrowthEnabled) detail += "\n当前仅开放1级到2级；按钮发送原升级请求，服务器决定是否升级";
        if (_mobileGrowthDispatchNote.Length > 0) detail += "\n" + _mobileGrowthDispatchNote;
        panel.SetText("$FittingLabel", level); panel.SetText("$CharmLabel", status);
        panel.SetText("$PresentExpLabel", experience); panel.SetText("$NeedExpLabel", cost);
        foreach (string name in new[] { "$FittingLabel", "$CharmLabel", "$PresentExpLabel", "$NeedExpLabel" })
            if (panel.Component<Label>(name) is { } label)
            { label.TooltipText = detail; label.MouseFilter = MouseFilterEnum.Pass; }
        if (_mobileGrowthButton is { } button && GodotObject.IsInstanceValid(button))
        { button.Disabled = !_mobileGrowthCanRequest; button.TooltipText = detail; }
        if (panel.Component<SourcePrefabImage>("$ManuallevelupBtn") is { } image)
            image.Modulate = _mobileGrowthCanRequest ? Colors.White : new Color(.45f, .45f, .45f, .85f);
    }
}
