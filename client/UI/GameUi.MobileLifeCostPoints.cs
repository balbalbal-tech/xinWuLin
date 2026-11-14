using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    internal event Action? MobileLifeCostPointQueryRequested;
    private SourcePrefabView? _mobileLifeCostOwner;
    private PanelContainer? _mobileLifeCostCard;
    private Button? _mobileLifeCostQuery;
    private Label? _mobileLifeCostText;
    private void BindMobileLifeCostPoints(SourcePrefabView owner)
    {
        ClearMobileLifeCostPoints(); _mobileLifeCostOwner = owner;
        // A NEW read-only overlay, not a replacement source-art widget or a balance meter.
        var card = new PanelContainer { Name = "MobileLifeCostPointReadOnly", ZIndex = 4000 };
        _mobileLifeCostCard = card; owner.AddChild(card);
        card.SetAnchorsPreset(Control.LayoutPreset.BottomWide);
        card.OffsetLeft = 24; card.OffsetRight = -24; card.OffsetTop = -168; card.OffsetBottom = -20;
        var column = new VBoxContainer(); card.AddChild(column);
        var button = new Button { Text = "服务端能力未确认，查询未启用", Disabled = true, CustomMinimumSize = new Vector2(0, 36) };
        _mobileLifeCostQuery = button; column.AddChild(button);
        var text = Ui.Wrap("服务端能力未确认，查询未启用。不会探测或自动发送请求。", 16);
        _mobileLifeCostText = text; column.AddChild(text);
        button.Pressed += () =>
        {
            if (!ReferenceEquals(_mobileLifeCostOwner, owner) || !ReferenceEquals(_mobileLifePanel, owner) ||
                !MobileLifeSkillJournalOpen || !GodotObject.IsInstanceValid(owner) || owner.IsQueuedForDeletion() ||
                !owner.IsVisibleInTree() || !GodotObject.IsInstanceValid(button) || button.IsQueuedForDeletion() ||
                !button.IsVisibleInTree() || button.Disabled) return;
            MobileLifeCostPointQueryRequested?.Invoke();
        };
        owner.TreeExiting += () => { if (ReferenceEquals(_mobileLifeCostOwner, owner)) ClearMobileLifeCostPoints(releaseCard: false); };
    }
    internal void UpdateMobileLifeCostPoints(MobileLifeCostPointSnapshot snapshot)
    {
        if (!MobileLifeSkillJournalOpen || !ReferenceEquals(_mobileLifeCostOwner, _mobileLifePanel) ||
            _mobileLifeCostQuery is not {} button || !GodotObject.IsInstanceValid(button) ||
            _mobileLifeCostText is not {} text || !GodotObject.IsInstanceValid(text)) return;
        button.Disabled = !snapshot.ServerCapabilityConfirmed || !snapshot.CanQuery || snapshot.State == MobileLifeCostPointLoadState.Loading;
        button.Text = !snapshot.ServerCapabilityConfirmed ? "服务端能力未确认，查询未启用" :
            snapshot.State == MobileLifeCostPointLoadState.Loading ? "正在查询…" :
            snapshot.LocalQueryLimitReached ? "本连接只读查询已达保护上限" : "查询资源增加记录";
        text.Text = !snapshot.ServerCapabilityConfirmed
            ? "服务端能力未确认，查询未启用。不会探测或自动发送请求。"
            : snapshot.State switch
        {
            MobileLifeCostPointLoadState.Loading => "正在查询增加记录；尚未获得本次结果。",
            MobileLifeCostPointLoadState.Loaded when snapshot.Info is {} info =>
                $"每日增加计数：精力 {info.DailyAddedJingLi} ／ 气力 {info.DailyAddedQiLi}\n" +
                $"物品增加计数：精力 {info.ItemAddedJingLi} ／ 气力 {info.ItemAddedQiLi}\n" +
                $"恢复字段原值 {info.NextRecoverTime}（单位与含义待核实；不作倒计时）。不是当前余额。",
            MobileLifeCostPointLoadState.Error when snapshot.Error == "timeout" => "查询超时，未获得资源记录。可手动重试。",
            MobileLifeCostPointLoadState.Error => "查询不可用，未获得资源记录（服务器支持尚未确认）。",
            _ => "尚未查询。此处只读增加计数，不是当前精力／气力余额。"
        };
    }
    private void ClearMobileLifeCostPoints(bool releaseCard = true)
    {
        var card = _mobileLifeCostCard;
        _mobileLifeCostOwner = null; _mobileLifeCostCard = null; _mobileLifeCostQuery = null; _mobileLifeCostText = null;
        if (releaseCard && card is not null && GodotObject.IsInstanceValid(card) && !card.IsQueuedForDeletion())
        { card.GetParent()?.RemoveChild(card); card.QueueFree(); }
    }
}
