using Godot;
using System.Text.Json;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // Only the mobile basic-skill list opts in. The original serialized
    // UISlider references the list; no global prefab or row-drag adapter.
    private void BindMobileCombatSkillSlider(SourcePrefabView panel, Control basic,
        Control list, SourceScrollRegion scroll)
    {
        var owner = _mobileCombatHudOwner!;
        bool Current() => MobileCombatSkillsOpen && ReferenceEquals(panel, _mobileCombatSkillPanel) &&
            ReferenceEquals(owner, _mobileCombatHudOwner) && _mobileCombatShortcuts.Ready;
        MobileCombatSkillSlider.Bind(panel, basic, list, scroll, Current, () => _mobileCombatShortcuts.Epoch);
    }
}

// Original UISlider foreground press-offset + UIProgressBar thumb mapping,
// paired with the existing mobile scroll's normalized offset. No skill action.
internal partial class MobileCombatSkillSlider : SourceDepthButton
{
    private Control _slider = null!, _thumb = null!;
    private SourceScrollRegion _scroll = null!;
    private Func<bool> _current = null!;
    private Func<long> _epoch = null!;
    private Vector2 _bottom, _top;
    private bool _dragging;
    private long _pressedEpoch;
    private float _startValue, _startY;
    private Transform2D _pressedTransform, _pressedScreen;

    private static JsonElement Serialized(SourcePrefabView panel, Control owner, string field) =>
        panel.SerializedNode(owner).GetProperty("components").EnumerateArray()
            .Select(c => c.GetProperty("serialized")).Single(c => c.TryGetProperty(field, out _));

    internal static void Bind(SourcePrefabView panel, Control basic, Control list,
        SourceScrollRegion scroll, Func<bool> current, Func<long> epoch)
    {
        var slider = SourcePrefabView.ChildNamed(basic, "$slider") ?? throw new InvalidDataException("mobile_skill_slider_missing");
        var data = Serialized(panel, slider, "thumb");
        var component = panel.SerializedNode(slider).GetProperty("components").EnumerateArray()
            .Single(c => c.GetProperty("serialized").TryGetProperty("thumb", out _));
        var listData = Serialized(panel, list, "verticalScrollBar");
        if (listData.GetProperty("verticalScrollBar").GetProperty("fileID").ToString() != component.GetProperty("id").GetString() ||
            data.GetProperty("mFill").GetInt32() != 2 || data.GetProperty("numberOfSteps").GetInt32() != 0 ||
            data.GetProperty("direction").GetInt32() != 2 || data.GetProperty("mBG").GetProperty("fileID").GetInt64() != 0)
            throw new InvalidDataException("mobile_skill_slider_source_binding");
        var children = slider.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray();
        var thumb = children.Single(c => panel.SerializedNode(c).GetProperty("transform").GetProperty("_fileId").GetString() ==
            data.GetProperty("thumb").GetProperty("fileID").ToString());
        var foreground = children.Single(c => panel.SerializedNode(c).GetProperty("components").EnumerateArray().Any(v =>
            v.GetProperty("id").GetString() == data.GetProperty("mFG").GetProperty("fileID").ToString()));
        var foregroundComponent = panel.SerializedNode(foreground).GetProperty("components").EnumerateArray().Single(c =>
            c.GetProperty("id").GetString() == data.GetProperty("mFG").GetProperty("fileID").ToString());
        var rect = foregroundComponent.GetProperty("rect");
        var bounds = new Rect2(rect[0].GetSingle(), rect[1].GetSingle(), rect[2].GetSingle(), rect[3].GetSingle());
        var collider = panel.SerializedNode(thumb).GetProperty("components").EnumerateArray().Single(c => c.GetProperty("class").GetInt32() == 65).GetProperty("serialized");
        var size = collider.GetProperty("m_Size"); var center = collider.GetProperty("m_Center");
        if (collider.GetProperty("m_Enabled").GetInt32() != 1 || bounds.Size.Y <= 0)
            throw new InvalidDataException("mobile_skill_slider_source_collider");
        var hit = new MobileCombatSkillSlider
        {
            Name = "MobileCombatSkillSliderThumb", SourceView = panel, Flat = true,
            MouseFilter = MouseFilterEnum.Stop, FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.Drag,
            Size = new Vector2(size.GetProperty("x").GetSingle(), size.GetProperty("y").GetSingle()),
            _slider = slider, _thumb = thumb, _scroll = scroll, _current = current, _epoch = epoch,
            // mFill=BottomToTop: source value 0 is the bottom endpoint. Preserve
            // the authored orientation even though list value 0 is its top.
            _bottom = foreground.GetTransform() * new Vector2(bounds.GetCenter().X, bounds.End.Y),
            _top = foreground.GetTransform() * new Vector2(bounds.GetCenter().X, bounds.Position.Y),
            ZIndex = thumb.GetChildren().OfType<SourcePrefabImage>().Single().ZIndex, ZAsRelative = false
        };
        hit.Position = new Vector2(center.GetProperty("x").GetSingle(), -center.GetProperty("y").GetSingle()) - hit.Size / 2;
        foreach (string state in new[] { "normal", "hover", "pressed", "disabled", "focus", "hover_pressed" })
        { using var style = new StyleBoxEmpty(); hit.AddThemeStyleboxOverride(state, style); }
        thumb.AddChild(hit); panel.HitButtons.Add(hit);
        hit.GuiInput += hit.Pointer;
        scroll.Changed += hit.Sync;
        hit.TreeExiting += () => { scroll.Changed -= hit.Sync; panel.HitButtons.Remove(hit); hit._dragging = false; };
        hit.VisibilityChanged += () => { if (!hit.IsVisibleInTree()) hit._dragging = false; };
        hit.Sync();
    }

    private bool Current() => _current() && IsVisibleInTree() && !IsQueuedForDeletion() &&
        GodotObject.IsInstanceValid(_scroll) && !_scroll.IsQueuedForDeletion();
    private float Value => _scroll.Maximum > 0 ? _scroll.Offset / _scroll.Maximum : 0;
    private void Sync()
    {
        if (!Current()) { _dragging = false; return; }
        Disabled = _scroll.Maximum <= 0;
        var point = _bottom.Lerp(_top, Value);
        // Original UIProgressBar.SetThumbPosition rounds local x/y.
        _thumb.Position = new Vector2(MathF.Round(point.X), MathF.Round(point.Y));
        if (Disabled) _dragging = false;
    }
    private bool GestureCurrent() => Current() && !Disabled && _pressedEpoch == _epoch() &&
        _pressedTransform == _slider.GetGlobalTransformWithCanvas() && _pressedScreen == GetViewport().GetScreenTransform();
    public override void _Notification(int what)
    {
        if (what == NotificationApplicationFocusOut || what == NotificationWMWindowFocusOut)
            _dragging = false;
    }
    public override void _Process(double delta)
    { if (_dragging && !GestureCurrent()) _dragging = false; }
    private void Pointer(InputEvent input)
    {
        if (input is InputEventMouseButton { ButtonIndex: MouseButton.Left } button)
        {
            if (button.Pressed && Current() && !Disabled)
            {
                _pressedEpoch = _epoch(); _pressedTransform = _slider.GetGlobalTransformWithCanvas();
                _pressedScreen = GetViewport().GetScreenTransform();
                _startY = (_pressedTransform.AffineInverse() * (GetGlobalTransformWithCanvas() * button.Position)).Y;
                _startValue = Value; _dragging = true;
            }
            else _dragging = false;
            AcceptEvent(); return;
        }
        if (input is not InputEventMouseMotion motion || !_dragging) return;
        if (!GestureCurrent() || (motion.ButtonMask & MouseButtonMask.Left) == 0) { _dragging = false; return; }
        float y = (_pressedTransform.AffineInverse() * (GetGlobalTransformWithCanvas() * motion.Position)).Y;
        // Foreground mOffset preserves the grabbed point. Translation cancels
        // between press and motion; use the actual affine transform, not pixels.
        float value = Math.Clamp(_startValue + (y - _startY) / (_top.Y - _bottom.Y), 0, 1);
        _scroll.SetOffset(value * _scroll.Maximum); AcceptEvent();
    }
}
