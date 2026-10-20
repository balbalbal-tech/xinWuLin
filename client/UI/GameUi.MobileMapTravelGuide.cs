using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Func<MobileMapPresentation, bool>? MobilePortalWalkRequested;
    private Func<MobileMapTravelGuideSnapshot?>? _mobileMapTravelGuideProvider;
    private SourcePrefabView? _mobileMapTravelGuidePanel;
    internal bool MobileMapTravelGuideOpen => _section == "mobile-map-travel-guide" && ModalOpen &&
        _mobileMapTravelGuidePanel is { } panel && GodotObject.IsInstanceValid(panel) && ReferenceEquals(panel, _sourcePanel);
    internal void CloseMobileMapTravelGuide()
    { if (MobileMapTravelGuideOpen) CloseModal(); _mobileMapTravelGuidePanel = null; }

    internal void ShowMobileMapTravelGuide()
    {
        if (Page != "adventure" || ModalOpen && !MobileMapTravelGuideOpen) return;
        // Read the owner now, not the map remembered when the menu was built.
        if (_mobileMapTravelGuideProvider?.Invoke() is not { } snapshot || snapshot.Map != _mobileHudMap)
        { SetAdventureNotice("当前地图尚未确认，请等待角色入场完成后查看。", prominent: true); return; }
        if (_adventureHudMenu is not null) _adventureHudMenu.Visible = false;
        var panel = OpenRetainedPanel("LegacyNpcMainWindow", "mobile-map-travel-guide", exclusiveTextureLifetime: true);
        _mobileMapTravelGuidePanel = panel; panel.Bind("$bgBtn", () => { });
        var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("mobile_map_guide_source_grid");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_map_guide_source_template"); template.Visible = false;
        var rich = panel.SetRichText("$connectLbl", GsText(snapshot.Describe()));
        bool campGuide = snapshot.EnduranceCampHint && snapshot.Map.InstanceGuid.MapId == 8;
        bool portalWalk = snapshot.CrossMapNegotiated && snapshot.Portal is not null;
        float row = panel.GridCell(grid).Y; int optionRows = 1 + (campGuide ? 1 : 0) + (portalWalk ? 1 : 0); Rect2? original = panel.PanelClip(grid); Rect2 bounds = original ?? default;
        if (rich is not null && original is Rect2 clip)
        {
            var owner = (Control)rich.GetParent(); var labelRect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
            float bottom = grid.Position.Y + clip.End.Y; float shown = Math.Min(rich.Size.Y, Math.Max(30, bottom - labelRect.Position.Y - 17 - row * optionRows));
            var content = new Control { Name = "MobileMapGuideText", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
            owner.AddChild(content); rich.Reparent(content, false); rich.Position = Vector2.Zero;
            var scroll = panel.MakeScroll(owner, new(content.Position, new(rich.Size.X, shown)), content, "MobileMapGuideTextScroll");
            scroll.ZIndex = rich.ZIndex; scroll.ZAsRelative = false;
            float top = labelRect.Position.Y + shown + 17 - grid.Position.Y; bounds = new(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
        }
        var item = panel.CloneSubtree(template, grid); item.Position = template.Position + new Vector2(0, bounds.Position.Y - (original?.Position.Y ?? 0));
        TextIn(item, "$nameLbl", "关闭说明");
        var button = FirstButton(item) ?? throw new InvalidDataException("mobile_map_guide_source_button"); button.Name = "MobileMapTravelGuideClose";
        button.Pressed += () => { if (MobileMapTravelGuideOpen && ReferenceEquals(panel, _mobileMapTravelGuidePanel)) CloseMobileMapTravelGuide(); };
        Control? refreshItem = null;
        if (campGuide)
        {
            refreshItem = panel.CloneSubtree(template, grid);
            refreshItem.Position = item.Position;
            item.Position += new Vector2(0, row);
            TextIn(refreshItem, "$nameLbl", "刷新营地方向（不移动）");
            var refreshButton = FirstButton(refreshItem) ?? throw new InvalidDataException("mobile_map_guide_refresh_button");
            refreshButton.Name = "MobileMapTravelGuideRefresh";
            refreshButton.Pressed += () =>
            {
                if (!MobileMapTravelGuideOpen || !ReferenceEquals(panel, _mobileMapTravelGuidePanel)) return;
                CloseMobileMapTravelGuide();
                ShowMobileMapTravelGuide(); // Rechecks current owner; never reuse a captured position.
            };
        }
        Control? walkItem = null;
        if (portalWalk)
        {
            walkItem = panel.CloneSubtree(template, grid);
            walkItem.Position = item.Position;
            item.Position += new Vector2(0, row);
            TextIn(walkItem, "$nameLbl", "步行至本图门户");
            var walkButton = FirstButton(walkItem) ?? throw new InvalidDataException("mobile_map_guide_walk_button");
            walkButton.Name = "MobileMapTravelGuideWalkPortal";
            walkButton.TooltipText = "仅本次真实寻路；新移动或空格停止。到达后由服务器校验转图，不会连跳。";
            walkButton.Pressed += () =>
            {
                if (!MobileMapTravelGuideOpen || !ReferenceEquals(panel, _mobileMapTravelGuidePanel) ||
                    _mobileMapTravelGuideProvider?.Invoke() is not { } current || current.Map != snapshot.Map) return;
                if (MobilePortalWalkRequested?.Invoke(snapshot.Map) == true) CloseMobileMapTravelGuide();
                else TextIn(walkItem, "$nameLbl", "路线或状态不可用（重试）");
            };
        }
        if (original is not null)
        {
            var options = new Control { Name = "MobileMapGuideOptions", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(options);
            var position = item.Position; item.Reparent(options, false); item.Position = position;
            if (refreshItem is not null) { var refreshPosition = refreshItem.Position; refreshItem.Reparent(options, false); refreshItem.Position = refreshPosition; }
            if (walkItem is not null) { var walkPosition = walkItem.Position; walkItem.Reparent(options, false); walkItem.Position = walkPosition; }
            panel.MakeScroll(grid, bounds, options, "MobileMapGuideOptionsScroll");
        }
        grid.GetParent().MoveChild(grid, -1);
    }
}
