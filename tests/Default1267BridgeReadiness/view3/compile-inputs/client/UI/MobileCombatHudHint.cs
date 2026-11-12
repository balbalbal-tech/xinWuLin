using Godot;
namespace Jianxia2.Client.UI;

/// <summary>View-owned read-only hint for an already interactive skill button.</summary>
public partial class MobileCombatHudHint : Control
{
    internal Func<bool>? PresentationBlocked { get; init; }
    internal bool ShowWhenDisabled { get; init; }

    private Button _button = null!;
    private PanelContainer _panel = null!;
    private Label _text = null!;
    private string _raw = "";
    private bool _dirty = true, _fits;
    private bool _applicationFocused = true, _windowFocused = true;
    private double _elapsed;
    private Vector2 _viewportSize;

    public override void _Ready()
    {
        _button = (Button)GetParent();
        MouseFilter = MouseFilterEnum.Ignore; FocusMode = FocusModeEnum.None; TopLevel = true;
        _panel = new PanelContainer { Name = "SkillHintPanel", MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _panel.AddThemeStyleboxOverride("panel", _button.GetThemeStylebox("panel", "TooltipPanel"));
        _text = new Label { Name = "SkillHintText", MouseFilter = MouseFilterEnum.Ignore };
        _text.AddThemeFontOverride("font", _button.GetThemeFont("font", "TooltipLabel"));
        _text.AddThemeColorOverride("font_color", _button.GetThemeColor("font_color", "TooltipLabel"));
        AddChild(_panel); _panel.AddChild(_text);
    }

    internal void Present(string raw, bool retire)
    {
        if (_raw != raw) { _raw = raw; _dirty = true; _panel.Hide(); }
        if (retire || raw.Length == 0) Retire();
    }

    private void Retire() { _elapsed = 0; _panel?.Hide(); }

    public override void _Notification(int what)
    {
        // Focus may change before Ready, and viewport hover can remain cached
        // while backgrounded. Each independent boundary must return first.
        switch (what)
        {
            case (int)NotificationThemeChanged: _dirty = true; Retire(); break;
            case (int)NotificationApplicationFocusOut: _applicationFocused = false; Retire(); break;
            case (int)NotificationApplicationFocusIn: _applicationFocused = true; Retire(); break;
            case (int)NotificationWMWindowFocusOut: _windowFocused = false; Retire(); break;
            case (int)NotificationWMWindowFocusIn: _windowFocused = true; Retire(); break;
        }
    }

    public override void _Process(double delta)
    {
        var viewport = GetViewport(); var bounds = viewport.GetVisibleRect();
        if (bounds.Size != _viewportSize) { _viewportSize = bounds.Size; _dirty = true; Retire(); }
        if (!_applicationFocused || !_windowFocused || PresentationBlocked?.Invoke() == true || _raw.Length == 0 || !IsVisibleInTree() || (_button.Disabled && !ShowWhenDisabled) ||
            _button.IsQueuedForDeletion() || !ReferenceEquals(viewport.GuiGetHoveredControl(), _button) || !PointerInsideCurrentOwner(viewport.GetMousePosition()))
        { Retire(); return; }
        _elapsed += delta;
        double delay = Math.Max(0, ProjectSettings.GetSetting("gui/timers/tooltip_delay_sec", .5).AsDouble());
        if (_elapsed < delay) return;
        if (_dirty) Fit(bounds);
        if (!_fits) return;
        _panel.Size = _panel.GetCombinedMinimumSize();
        Vector2 anchor = _button.GetGlobalRect().End + new Vector2(12, 12);
        _panel.Position = new Vector2(Math.Clamp(anchor.X, bounds.Position.X + 8, Math.Max(bounds.Position.X + 8, bounds.End.X - _panel.Size.X - 8)),
            Math.Clamp(anchor.Y, bounds.Position.Y + 8, Math.Max(bounds.Position.Y + 8, bounds.End.Y - _panel.Size.Y - 8)));
        _panel.Show();
    }

    // The viewport hover owner may remain cached while a scroll/layout moves
    // a row without mouse motion. Retire only the explanation, never input.
    private bool PointerInsideCurrentOwner(Vector2 point)
    {
        if (!Contains(_button, point)) return false;
        for (Node? node = _button.GetParent(); node is not null && node is not Viewport; node = node.GetParent())
            if (node is Control { ClipContents: true } clip && !Contains(clip, point)) return false;
        return true;

        static bool Contains(Control control, Vector2 point)
        {
            var transform = control.GetGlobalTransformWithCanvas();
            float determinant = transform.Determinant();
            if (!float.IsFinite(determinant) || determinant == 0) return false;
            Vector2 local = transform.AffineInverse() * point;
            return float.IsFinite(local.X) && float.IsFinite(local.Y) && new Rect2(Vector2.Zero, control.Size).HasPoint(local);
        }
    }

    private void Fit(Rect2 viewport)
    {
        _dirty = false; _fits = false;
        _panel.AddThemeStyleboxOverride("panel", _button.GetThemeStylebox("panel", "TooltipPanel"));
        _text.AddThemeColorOverride("font_color", _button.GetThemeColor("font_color", "TooltipLabel"));
        var font = _button.GetThemeFont("font", "TooltipLabel");
        _text.AddThemeFontOverride("font", font);
        int originalSize = Math.Max(1, _button.GetThemeFontSize("font_size", "TooltipLabel"));
        float contentWidth = viewport.Size.X - 16 - _panel.GetThemeStylebox("panel").GetMinimumSize().X;
        float width = Math.Max(1, Math.Min(480, Math.Min(viewport.Size.X - 32, contentWidth)));
        for (int size = originalSize; size >= Math.Min(originalSize, 12); size--)
        {
            var output = new System.Text.StringBuilder(); string line = "";
            var elements = System.Globalization.StringInfo.GetTextElementEnumerator(_raw);
            while (elements.MoveNext())
            {
                string element = elements.GetTextElement();
                if (element is "\n" or "\r" or "\r\n") { output.Append(line).Append('\n'); line = ""; continue; }
                string next = line + element;
                if (line.Length > 0 && font.GetStringSize(next, HorizontalAlignment.Left, -1, size).X > width)
                { output.Append(line).Append('\n'); line = element; }
                else line = next;
            }
            _text.AddThemeFontSizeOverride("font_size", size); _text.Text = output.Append(line).ToString(); _panel.ResetSize();
            Vector2 needed = _panel.GetCombinedMinimumSize();
            if (needed.X <= viewport.Size.X - 16 && needed.Y <= viewport.Size.Y - 16) { _fits = true; return; }
        }
        _text.Text = ""; _panel.Hide();
    }
}
