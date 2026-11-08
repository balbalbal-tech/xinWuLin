using Godot;

namespace Jianxia2.Client.UI;

public partial class NewConfiguredNpcReadView
{
    private Button? _keyboardClose;

    // NEW keyboard access to the existing read callbacks, not execution authority.
    private void UpdateKeyboardChoices(bool hadFocus)
    {
        var buttons = _buttons.Select(x => x.Button)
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
