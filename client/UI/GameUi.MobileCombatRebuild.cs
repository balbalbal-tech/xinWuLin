using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileCombatRebuildPanel;
    private object? _mobileCombatRebuildViewToken;
    private Button? _mobileCombatRebuildButton;
    internal bool MobileCombatRebuildOpen => _section == "mobile-combat-rebuild" && ModalOpen &&
        _mobileCombatRebuildPanel is { } panel && GodotObject.IsInstanceValid(panel) && ReferenceEquals(panel, _sourcePanel);
    internal bool MobileCombatRebuildCurrent(object token) => MobileCombatRebuildOpen && ReferenceEquals(token, _mobileCombatRebuildViewToken);
    internal void CloseMobileCombatRebuild()
    {
        if (MobileCombatRebuildOpen) CloseModal();
        _mobileCombatRebuildPanel = null; _mobileCombatRebuildViewToken = null; _mobileCombatRebuildButton = null;
    }
    internal void ShowMobileCombatRebuildError(string message)
    {
        if (!MobileCombatRebuildOpen || _mobileCombatRebuildPanel is not { } panel) return;
        panel.SetRichText("$connectLbl", GsText(message), "练习目标");
        if (_mobileCombatRebuildButton is { } button && GodotObject.IsInstanceValid(button)) button.Disabled = true;
    }
    internal void ShowMobileCombatRebuild(MobileCombatPracticeSnapshot snapshot, object token,
        New_OrdinaryRenderProjection target, long? targetGeneration, bool queryQueued, bool canRebuild, Func<bool> rebuild, Action close)
    {
        if (Page != "adventure" || !target.Dead || ModalOpen && !MobileCombatRebuildOpen) return;
        var panel = OpenRetainedPanel("LegacyNpcMainWindow", "mobile-combat-rebuild", exclusiveTextureLifetime: true);
        _mobileCombatRebuildPanel = panel; _mobileCombatRebuildViewToken = token; _mobileCombatRebuildButton = null;
        panel.Bind("$bgBtn", () => { });
        var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("mobile_combat_rebuild_source_grid");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_combat_rebuild_source_template");
        template.Visible = false;
        string status = !queryQueued ? "状态查询未发出，请关闭后重新选择当前尸体。" : snapshot.State switch
        {
            MobileCombatPracticeLoadState.Loading => "正在等待服务器目标状态或重建回复…",
            MobileCombatPracticeLoadState.Error => "重建未完成：" + snapshot.Error,
            MobileCombatPracticeLoadState.Ready when canRebuild => "可提交重建请求，请确认。是否执行仍由服务器检查。",
            MobileCombatPracticeLoadState.Ready => "当前不能提交重建；请停稳、等待施放结束后重新选择尸体。",
            _ => "服务器目标状态尚未取得。"
        };
        string name = string.IsNullOrEmpty(target.Name) ? "—" : target.Name;
        string hp = (target.Health64?.ToString() ?? "—") + "/" + (target.MaximumHealth64?.ToString() ?? "—");
        string text = name + "\n目标：" + target.Guid.Uid + "\n已死亡（服务器记录）\nHP：" + hp + "\n" + status +
            "\nNEW测试功能：请求移除当前尸体，再创建新的练习目标。不是原版复活或自动重生。\n提交不会本地恢复HP或生命；新目标出现后须重新选择。";
        var rich = panel.SetRichText("$connectLbl", GsText(text), "练习目标");
        float row = panel.GridCell(grid).Y;
        Rect2? original = panel.PanelClip(grid); Rect2 bounds = original ?? default;
        if (rich is not null && original is Rect2 clip)
        {
            var owner = (Control)rich.GetParent();
            var labelRect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
            float bottom = grid.Position.Y + clip.End.Y;
            float shown = Math.Min(rich.Size.Y, Math.Max(30, bottom - labelRect.Position.Y - 17 - row));
            var content = new Control { Name = "MobileCombatRebuildText", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
            owner.AddChild(content); rich.Reparent(content, false); rich.Position = Vector2.Zero;
            var scroll = panel.MakeScroll(owner, new(content.Position, new(rich.Size.X, shown)), content, "MobileCombatRebuildTextScroll");
            scroll.ZIndex = rich.ZIndex; scroll.ZAsRelative = false;
            float top = labelRect.Position.Y + shown + 17 - grid.Position.Y;
            bounds = new(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
        }
        Add("重建练习目标（NEW）", "MobileCombatRebuildTarget", 0,
            queryQueued && canRebuild && snapshot.State == MobileCombatPracticeLoadState.Ready && targetGeneration is > 0, () =>
        {
            bool queued = rebuild();
            if (queued && _mobileCombatRebuildButton is { } b && GodotObject.IsInstanceValid(b)) b.Disabled = true;
        }, true);
        Add("离开", "MobileCombatRebuildClose", 1, true, close, false);
        if (original is not null)
        {
            var content = new Control { Name = "MobileCombatRebuildOptions", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(content);
            foreach (var child in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray())
            { var position = child.Position; child.Reparent(content, false); child.Position = position; }
            panel.MakeScroll(grid, bounds, content, "MobileCombatRebuildOptionsScroll");
        }
        grid.GetParent().MoveChild(grid, -1);
        void Add(string text, string name, int index, bool enabled, Action action, bool rebuilding)
        {
            var item = panel.CloneSubtree(template, grid); item.Position = template.Position + new Vector2(0, bounds.Position.Y - (original?.Position.Y ?? 0) + index * row);
            TextIn(item, "$nameLbl", text);
            var button = FirstButton(item) ?? throw new InvalidDataException("mobile_combat_rebuild_source_button");
            button.Name = name; button.Disabled = !enabled;
            button.Pressed += () => { if (MobileCombatRebuildCurrent(token) && !button.Disabled) action(); };
            if (rebuilding) _mobileCombatRebuildButton = button;
        }
    }
}
