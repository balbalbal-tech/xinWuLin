using Godot;
namespace Jianxia2.Client.UI;

// NEW bounded presentation adapter for the original description label.
// It sends no inventory intents and owns no state beyond its containing tooltip.
public partial class CombatTestItemDescriptionScroll : ScrollContainer
{
    private SourcePrefabView? _tip;
    private Label? _label;
    private Vector2 _origin;
    private float _width;
    internal static void Attach(SourcePrefabView tip, bool keyboardOrigin = false)
    {
        if (tip.Component<Label>("$itemDes") is not { } label || label.GetParent() is not Control parent) return;
        var scroll = new CombatTestItemDescriptionScroll
        {
            Name = "CombatTestItemDescriptionScroll", _tip = tip, _label = label,
            _origin = label.Position, _width = label.Size.X,
            Position = label.Position, Size = label.Size, ZIndex = label.ZIndex,
            MouseFilter = MouseFilterEnum.Stop, MouseForcePassScrollEvents = false, FocusMode = FocusModeEnum.None,
            HorizontalScrollMode = ScrollMode.Disabled, VerticalScrollMode = ScrollMode.Auto,
            FollowFocus = false
        };
        parent.AddChild(scroll);
        label.Reparent(scroll, false); label.Position = Vector2.Zero; label.ZIndex = 0;
        label.SizeFlagsHorizontal = SizeFlags.ExpandFill; label.SizeFlagsVertical = SizeFlags.Fill;
        label.MouseFilter = MouseFilterEnum.Ignore;
        scroll.GetVScrollBar().FocusMode = FocusModeEnum.None;
        scroll.GetVScrollBar().MouseForcePassScrollEvents = false;
        scroll.UpdateBounds();
        // Preserve mouse-open behavior. Keyboard-open details retain a local
        // reading focus without enabling inventory actions or background cells.
        if (keyboardOrigin)
        {
            scroll.FocusMode = FocusModeEnum.All;
            scroll.GrabFocus();
        }
    }
    public override void _GuiInput(InputEvent input)
    {
        if (!HasFocus() || !IsVisibleInTree() || IsQueuedForDeletion() ||
            _tip is not { } tip || !GodotObject.IsInstanceValid(tip) || tip.IsQueuedForDeletion() ||
            input is not InputEventKey key || key.AltPressed || key.CtrlPressed || key.MetaPressed || key.ShiftPressed) return;
        // A held accept key belongs to this read-only modal, never world Stop.
        if (key.IsAction("ui_accept", exactMatch: true)) { AcceptEvent(); return; }
        if (!key.Pressed) return;
        var bar = GetVScrollBar();
        double last = Math.Max(0, bar.MaxValue - bar.Page);
        double page = Math.Max(1, bar.Page - 24);
        double? next = key.Keycode switch
        {
            Key.Pagedown => bar.Value + page,
            Key.Pageup => bar.Value - page,
            Key.Home => 0,
            Key.End => last,
            _ => null
        };
        if (next is null) return;
        bar.Value = Math.Clamp(next.Value, 0, last);
        AcceptEvent(); // Boundaries do not forward navigation to the world.
    }
    public override void _Process(double delta) => UpdateBounds();
    private void UpdateBounds()
    {
        if (_tip is not { } tip || !GodotObject.IsInstanceValid(tip) || tip.IsQueuedForDeletion() ||
            _label is not { } label || !GodotObject.IsInstanceValid(label) || !IsVisibleInTree()) return;
        Position = _origin;
        var rect = GetGlobalRect();
        float bottom = GetViewportRect().End.Y - 20;
        foreach (var button in Buttons(tip))
        {
            if (!button.IsVisibleInTree() || !button.Name.ToString().StartsWith("CombatTestItemAction_", StringComparison.Ordinal)) continue;
            var action = button.GetGlobalRect();
            if (action.Position.X < rect.End.X && action.End.X > rect.Position.X && action.Position.Y > rect.Position.Y)
                bottom = Math.Min(bottom, action.Position.Y - 8);
        }
        float scale = Math.Abs(GetGlobalTransformWithCanvas().Scale.Y);
        if (!float.IsFinite(scale) || scale <= 0) return;
        float available = Math.Max(1, (bottom - rect.Position.Y) / scale);
        float height = Math.Max(1, Math.Min(label.GetMinimumSize().Y, available));
        var wanted = new Vector2(_width, height);
        if (!Size.IsEqualApprox(wanted)) Size = wanted;
    }
    private static IEnumerable<Button> Buttons(Node node)
    {
        foreach (var child in node.GetChildren())
        {
            if (child is Button button) yield return button;
            foreach (var nested in Buttons(child)) yield return nested;
        }
    }
}
