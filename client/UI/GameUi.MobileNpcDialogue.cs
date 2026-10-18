using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileNpcPanel;
    private object? _mobileNpcPanelToken;
    private readonly List<Button> _mobileNpcChoices = [];
    private bool _mobileNpcCanChoose;
    internal bool MobileNpcMenuOpen => _section == "mobile-npc" && ModalOpen &&
        _mobileNpcPanel is { } panel && GodotObject.IsInstanceValid(panel) && ReferenceEquals(panel, _sourcePanel);
    internal bool MobileNpcMenuCurrent(object token) => MobileNpcMenuOpen && ReferenceEquals(_mobileNpcPanelToken, token);
    internal void CloseMobileNpcMenu()
    {
        if (MobileNpcMenuOpen) CloseModal();
        _mobileNpcPanel = null; _mobileNpcPanelToken = null; _mobileNpcChoices.Clear(); _mobileNpcCanChoose = false;
    }
    internal void SetMobileNpcMenuPending(bool pending)
    {
        if (!MobileNpcMenuOpen) return;
        foreach (var button in _mobileNpcChoices)
            if (GodotObject.IsInstanceValid(button)) button.Disabled = pending || !_mobileNpcCanChoose;
    }

    internal bool ShowMobileNpcMenu(MobileNpcDialogueSnapshot snapshot, object token, Func<int, bool> choose)
    {
        if (Page != "adventure" || snapshot.Pending || !snapshot.Active || !snapshot.CompletedSequence.HasValue ||
            !snapshot.EndOfResponse || ModalOpen && !MobileNpcMenuOpen) return false;
        var panel = OpenRetainedPanel("LegacyNpcMainWindow", "mobile-npc", exclusiveTextureLifetime: true);
        _mobileNpcPanel = panel; _mobileNpcPanelToken = token; _mobileNpcChoices.Clear(); _mobileNpcCanChoose = snapshot.Error == 0;
        panel.Bind("$bgBtn", () => { });
        var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("mobile_npc_source_grid");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_npc_source_template");
        template.Visible = false;
        // Same authored label/font/frame as the existing business NPC panel.
        // Raw name/body are joined here; missing Text4UI/gossip fallback is not invented.
        string text = string.IsNullOrEmpty(snapshot.Name) ? snapshot.Text ?? "" : snapshot.Name + "\n" + (snapshot.Text ?? "");
        var rich = panel.SetRichText("$connectLbl", GsText(text.Replace("\\n", "\n")), snapshot.Name ?? "");
        Rect2? original = panel.PanelClip(grid); Rect2 bounds = original ?? default;
        float row = panel.GridCell(grid).Y;
        if (rich is not null && original is Rect2 clip)
        {
            var owner = (Control)rich.GetParent();
            var labelRect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
            float bottom = grid.Position.Y + clip.End.Y, maximum = Math.Max(30, bottom - labelRect.Position.Y - 17 - row);
            float shown = Math.Min(rich.Size.Y, maximum);
            var content = new Control { Name = "MobileNpcText", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
            owner.AddChild(content); rich.Reparent(content, false); rich.Position = Vector2.Zero;
            var scroll = panel.MakeScroll(owner, new(content.Position, new(rich.Size.X, shown)), content, "MobileNpcTextScroll");
            scroll.ZIndex = rich.ZIndex; scroll.ZAsRelative = false;
            float top = labelRect.Position.Y + shown + 17 - grid.Position.Y;
            bounds = new(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
        }
        // Original RunFunc captures insertion index before stable order sorting.
        int display = 0; float start = bounds.Position.Y - (original?.Position.Y ?? 0);
        foreach (var option in snapshot.Options.OrderBy(value => value.Order))
        {
            var slot = panel.CloneSubtree(template, grid);
            slot.Position = template.Position + new Vector2(0, start + display++ * row);
            TextIn(slot, "$nameLbl", option.Text ?? "");
            var button = FirstButton(slot) ?? throw new InvalidDataException("mobile_npc_source_button");
            button.Name = "MobileNpcOption_" + option.Index;
            button.Pressed += () =>
            {
                if (!MobileNpcMenuCurrent(token) || button.Disabled || !_mobileNpcCanChoose) return;
                if (choose(option.Index)) SetMobileNpcMenuPending(true);
            };
            _mobileNpcChoices.Add(button);
        }
        if (original is not null)
        {
            var content = new Control { Name = "MobileNpcOptions", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(content);
            foreach (var child in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray())
            { var position = child.Position; child.Reparent(content, false); child.Position = position; }
            panel.MakeScroll(grid, bounds, content, "MobileNpcOptionsScroll").BindOptionButtonDrag();
        }
        // Preserve native hit ordering above the authored later full-panel background.
        grid.GetParent().MoveChild(grid, -1);
        SetMobileNpcMenuPending(false); return true;
    }
}
