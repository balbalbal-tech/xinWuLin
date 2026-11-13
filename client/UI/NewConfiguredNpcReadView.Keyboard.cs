using Godot;

namespace Jianxia2.Client.UI;

public partial class NewConfiguredNpcReadView
{
    private Button? _keyboardClose;

    // NEW keyboard access is limited to the two existing read-only footer routes.
    // Upgrade/claim/training and unknown shortcut names retain their mouse-only contract.
    private IEnumerable<Button> ReadOnlyKeyboardTestButtons() => _testEntries
        .Where(x => GodotObject.IsInstanceValid(x.Button) && !x.Button.IsQueuedForDeletion() && (x.Button.Name.ToString() is "NewNpcTestInventoryRead" or "NewNpcTestCharacterRead"))
        .Select(x => x.Button);

    private bool RefreshTestEntryAvailability()
    {
        bool changed = false;
        foreach (var entry in _testEntries)
            if (GodotObject.IsInstanceValid(entry.Button) && !entry.Button.IsQueuedForDeletion())
            {
                bool disabled = _model.Pending || !entry.Current();
                if (entry.Button.Disabled != disabled) { entry.Button.Disabled = disabled; changed = true; }
            }
        return changed;
    }

    // NEW keyboard access to the existing read callbacks, not execution authority.
    private void UpdateKeyboardChoices(bool hadFocus)
    {
        var buttons = _buttons.Select(x => x.Button)
            .Concat(ReadOnlyKeyboardTestButtons())
            .Concat(_keyboardClose is null ? Array.Empty<Button>() : new[] { _keyboardClose })
            .Where(b => GodotObject.IsInstanceValid(b) && !b.Disabled && b.IsVisibleInTree()).ToArray();
        for (int i = 0; i < buttons.Length; i++)
        {
            var button = buttons[i];
            button.FocusMode = FocusModeEnum.All;
            // Retain source sprites; restore the theme's keyboard-only focus outline.
            button.RemoveThemeStyleboxOverride("focus");
            button.FocusNext = button.GetPathTo(buttons[(i + 1) % buttons.Length]);
            button.FocusPrevious = button.GetPathTo(buttons[(i + buttons.Length - 1) % buttons.Length]);
        }
        if (hadFocus && !buttons.Any(b => b == GetViewport().GuiGetFocusOwner())) _keyboardClose?.GrabFocus();
    }

    // Local reading only. These keys never change the server page or invoke a choice.
    public override void _UnhandledKeyInput(InputEvent input)
    {
        if (!_model.IsOpen || input is not InputEventKey { Pressed: true } key ||
            key.CtrlPressed || key.AltPressed || key.MetaPressed || key.ShiftPressed ||
            key.Keycode is not (Key.Pageup or Key.Pagedown or Key.Home or Key.End) ||
            GetViewport().GuiGetFocusOwner() is not { } focused || !IsAncestorOf(focused) ||
            _textScroll is not { } scroll || !GodotObject.IsInstanceValid(scroll) ||
            scroll.IsQueuedForDeletion() || !scroll.IsInsideTree() || !IsAncestorOf(scroll)) return;
        GetViewport().SetInputAsHandled();
        scroll.RefreshBounds();
        if (!_model.IsOpen || !ReferenceEquals(_textScroll, scroll) || !GodotObject.IsInstanceValid(scroll) || scroll.IsQueuedForDeletion() || !IsAncestorOf(scroll)) return;
        float page = Math.Max(1, scroll.Size.Y * .8f);
        scroll.SetOffset(key.Keycode switch
        {
            Key.Home => 0,
            Key.End => scroll.Maximum,
            Key.Pageup => scroll.Offset - page,
            _ => scroll.Offset + page
        });
    }

    private void RevealKeyboardChoice(Button button)
    {
        if (Input.IsMouseButtonPressed(MouseButton.Left) || _optionsScroll is not { } scroll || !GodotObject.IsInstanceValid(scroll) ||
            !scroll.IsAncestorOf(button) || button.Disabled) return;
        scroll.RefreshBounds();
        var bounds = SourcePrefabView.BoundsIn(button, scroll);
        float shift = bounds.Position.Y < 0 ? bounds.Position.Y : Math.Max(0, bounds.End.Y - scroll.Size.Y);
        if (shift != 0) scroll.SetOffset(scroll.Offset + shift);
    }
}
