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
    internal static void Attach(SourcePrefabView tip)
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
