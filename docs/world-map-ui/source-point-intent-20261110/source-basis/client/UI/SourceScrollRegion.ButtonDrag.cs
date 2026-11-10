using Godot;

namespace Jianxia2.Client.UI;

public partial class SourceScrollRegion
{
    // Opt-in adapter for the source NPC row's UIDragScrollView. Other source
    // lists keep their existing input path. Six screen pixels is a NEW finite
    // click/drag boundary, not a recovered NGUI threshold.
    private const float OptionDragThresholdPixels = 6;
    private bool _optionDragBound, _optionRowDragging;
    private Button? _optionPressed;
    private Vector2 _optionStartCanvas, _optionStartScreen;
    private Transform2D _optionRegionTransform, _optionScreenTransform;
    private float _optionStartOffset;

    public void BindOptionButtonDrag()
    {
        if (_optionDragBound || _content is null) return;
        _optionDragBound = true;
        foreach (var button in SourcePrefabView.Descendants(_content).OfType<Button>())
        {
            button.GuiInput += input => ObserveOptionButton(button, input);
            button.TreeExiting += () => CancelOptionGesture(button);
            button.VisibilityChanged += () =>
            { if (!button.IsVisibleInTree()) CancelOptionGesture(button); };
        }
        TreeExiting += () => CancelOptionGesture();
        VisibilityChanged += () => { if (!IsVisibleInTree()) CancelOptionGesture(); };
    }

    private void CancelOptionGesture(Button? owner = null)
    {
        if (owner is not null && !ReferenceEquals(owner, _optionPressed)) return;
        if (_optionPressed is { } pressed && GodotObject.IsInstanceValid(pressed))
            pressed.Notification(checked((int)Control.NotificationScrollBegin));
        _optionPressed = null;
        _optionRowDragging = false;
    }

    private void ObserveOptionButton(Button button, InputEvent input)
    {
        if (!IsVisibleInTree() || IsQueuedForDeletion() || _content is null ||
            !GodotObject.IsInstanceValid(button) || button.IsQueuedForDeletion() ||
            !button.IsVisibleInTree() || !_content.IsAncestorOf(button))
        { CancelOptionGesture(button); return; }

        if (input is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } down)
        {
            CancelOptionGesture();
            _optionPressed = button;
            _optionRegionTransform = GetGlobalTransformWithCanvas();
            _optionScreenTransform = GetViewport().GetScreenTransform();
            _optionStartCanvas = button.GetGlobalTransformWithCanvas() * down.Position;
            _optionStartScreen = _optionScreenTransform * _optionStartCanvas;
            _optionStartOffset = Offset;
            // Leave this press to BaseButton. Its real Disabled state, release
            // action mode and the existing callback token remain authoritative.
            return;
        }
        if (!ReferenceEquals(_optionPressed, button)) return;
        if (_optionRegionTransform != GetGlobalTransformWithCanvas() ||
            _optionScreenTransform != GetViewport().GetScreenTransform())
        { CancelOptionGesture(); return; }

        if (input is InputEventMouseMotion motion)
        {
            if ((motion.ButtonMask & MouseButtonMask.Left) == 0)
            { CancelOptionGesture(); return; }
            var canvas = button.GetGlobalTransformWithCanvas() * motion.Position;
            if (!_optionRowDragging && (_optionScreenTransform * canvas).DistanceTo(_optionStartScreen) >= OptionDragThresholdPixels)
            {
                _optionRowDragging = true;
                // Godot 4.6.3 BaseButton handles this notification by cancelling
                // press_attempt. Do not toggle Disabled or synthesize a click.
                button.Notification(checked((int)Control.NotificationScrollBegin));
            }
            if (_optionRowDragging)
            {
                var inverse = _optionRegionTransform.AffineInverse();
                RefreshBounds();
                SetOffset(_optionStartOffset + (inverse * _optionStartCanvas).Y - (inverse * canvas).Y);
                button.AcceptEvent();
            }
        }
        else if (input is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } up)
        {
            var canvas = button.GetGlobalTransformWithCanvas() * up.Position;
            if ((_optionScreenTransform * canvas).DistanceTo(_optionStartScreen) >= OptionDragThresholdPixels)
                button.Notification(checked((int)Control.NotificationScrollBegin));
            _optionPressed = null;
            _optionRowDragging = false;
            // Let BaseButton see the real release and clear pressed/focus state.
            // A dragged row already has press_attempt=false; a short click still
            // uses its original Pending/Disabled/current-token callback guards.
        }
    }
}
