using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private SourcePrefabView? _mobileIronSpearClaimPanel;
    private object? _mobileIronSpearClaimToken;
    private Button? _mobileIronSpearClaimButton;
    internal bool MobileIronSpearClaimOpen => _section == "mobile-iron-spear-claim" && ModalOpen && _mobileIronSpearClaimPanel is { } p &&
        GodotObject.IsInstanceValid(p) && ReferenceEquals(p, _sourcePanel);
    internal bool MobileIronSpearClaimCurrent(object token) => MobileIronSpearClaimOpen && ReferenceEquals(token, _mobileIronSpearClaimToken);
    internal void CloseMobileIronSpearClaim()
    {
        if (MobileIronSpearClaimOpen) CloseModal();
        _mobileIronSpearClaimPanel = null; _mobileIronSpearClaimToken = null; _mobileIronSpearClaimButton = null;
    }
    internal void ShowMobileIronSpearClaimError(string message)
    {
        if (!MobileIronSpearClaimOpen || _mobileIronSpearClaimPanel is not { } panel) return;
        panel.SetRichText("$connectLbl", GsText(message), "野叟");
        DisableMobileIronSpearClaimButtons();
    }
    private void DisableMobileIronSpearClaimButtons()
    {
        if(_mobileIronSpearClaimButton is {} mp&&GodotObject.IsInstanceValid(mp))mp.Disabled=true;
    }
    internal void ShowMobileIronSpearClaim(MobileIronSpearSnapshot snapshot, object token, string actor, bool contactQueued, Func<bool> claim, Action close)
    {
        if (Page != "adventure" || ModalOpen && !MobileIronSpearClaimOpen) return;
        var panel = OpenRetainedPanel("LegacyNpcMainWindow", "mobile-iron-spear-claim", exclusiveTextureLifetime: true);
        _mobileIronSpearClaimPanel = panel; _mobileIronSpearClaimToken = token; _mobileIronSpearClaimButton = null;
        panel.Bind("$bgBtn", () => { });
        var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("mobile_iron-spear_source_grid");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_iron-spear_source_template"); template.Visible = false;
        var state = snapshot.Value;
        bool canClaim = contactQueued && snapshot.State == MobileIronSpearLoadState.Ready &&
            state is { Enabled: true, Saved: true, Claimed: false, CanClaim: true, ContactToken.Length: > 0 };
        string status = snapshot.State switch
        {
            MobileIronSpearLoadState.Loading => "正在等待服务器铁枪领取状态…",
            MobileIronSpearLoadState.Error => "铁枪领取操作未完成：" + snapshot.Error,
            MobileIronSpearLoadState.Ready when state is { Claimed: true } => "铁枪已领取（服务器保存记录），不能再次领取铁枪。",
            MobileIronSpearLoadState.Ready when canClaim => "服务器允许领取，请点击下方确认。",
            MobileIronSpearLoadState.Ready => "当前未获领取许可：" + (state?.Code ?? "状态未同步"),
            _ => "铁枪状态尚未取得"
        };
        string text = "野叟\n铁枪（NEW外观测试）\n" + status +
            "\n一次领取1把原铁枪外观，服务器保存后进入实际背包。\n使用原背包装备操作；不增加攻击属性，不改变技能数值。\n药品格6/7保留；重复领取不会增加数量。";
        var rich = panel.SetRichText("$connectLbl", GsText(text), "野叟", actor);
        float row = panel.GridCell(grid).Y; Rect2? original = panel.PanelClip(grid); Rect2 bounds = original ?? default;
        if (rich is not null && original is Rect2 clip)
        {
            var owner = (Control)rich.GetParent(); var rect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
            float shown = Math.Min(rich.Size.Y, Math.Max(30, grid.Position.Y + clip.End.Y - rect.Position.Y - 17 - row*2));
            var content = new Control { Name = "MobileIronSpearClaimText", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
            owner.AddChild(content); rich.Reparent(content, false); rich.Position = Vector2.Zero;
            var scroll = panel.MakeScroll(owner, new(content.Position, new(rich.Size.X, shown)), content, "MobileIronSpearClaimTextScroll");
            scroll.ZIndex = rich.ZIndex; scroll.ZAsRelative = false;
            float top = rect.Position.Y + shown + 17 - grid.Position.Y;
            bounds = new(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
        }
        Add(state is { Claimed: true } ? "铁枪已领取" : "领取铁枪1把（NEW外观测试）", "MobileIronSpearClaimConfirm", 0, canClaim,
            () => { if (claim()) DisableMobileIronSpearClaimButtons(); }, true);
        Add("离开", "MobileIronSpearClaimClose", 1, true, close, false);
        if (original is not null)
        {
            var content = new Control { Name = "MobileIronSpearClaimOptions", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(content);
            foreach (var child in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray())
            { var position = child.Position; child.Reparent(content, false); child.Position = position; }
            panel.MakeScroll(grid, bounds, content, "MobileIronSpearClaimOptionsScroll");
        }
        grid.GetParent().MoveChild(grid, -1);
        void Add(string label, string name, int index, bool enabled, Action action, bool primary)
        {
            var item = panel.CloneSubtree(template, grid); item.Position = template.Position + new Vector2(0, bounds.Position.Y - (original?.Position.Y ?? 0) + index * row);
            TextIn(item, "$nameLbl", label); var button = FirstButton(item) ?? throw new InvalidDataException("mobile_iron-spear_source_button");
            button.Name = name; button.Disabled = !enabled;
            button.Pressed += () => { if (MobileIronSpearClaimCurrent(token) && !button.Disabled) action(); };
            if (primary) { _mobileIronSpearClaimButton = button; }
        }
    }
}
