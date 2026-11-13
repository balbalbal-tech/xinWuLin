using Godot;

namespace Jianxia2.Client.UI;

// NEW display-only shortcuts. Reuse the existing local paging controls;
// never create an inventory request or reinterpret the displayed snapshot.
public partial class NewConfiguredSourceInventoryView
{
    public override void _ShortcutInput(InputEvent input)
    {
        if (input is not InputEventKey { Pressed: true, Echo: false,
                AltPressed: false, MetaPressed: false, ShiftPressed: false } key ||
            !IsInsideTree() || IsQueuedForDeletion() || !IsVisibleInTree() ||
            DetailOpen || source is null || !GodotObject.IsInstanceValid(source) ||
            source.IsQueuedForDeletion() || !source.IsInsideTree() || !source.IsVisibleInTree()) return;

        Button? target = (key.Keycode, key.CtrlPressed) switch
        {
            (Key.Pageup, false) => previous,
            (Key.Pagedown, false) => next,
            (Key.Home, true) => first,
            (Key.End, true) => last,
            _ => null
        };
        if (!LiveInventoryPageButton(target)) return;

        var viewport = GetViewport();
        if (viewport.IsInputHandled() ||
            viewport.GuiGetFocusOwner() is not Button focused ||
            !LiveInventoryPageButton(focused)) return;

        var owner = current();
        if (owner is null || !state.IsOpen || state.Display(owner) is null) return;
        if (!IsVisibleInTree() || DetailOpen || !LiveInventoryPageButton(target) ||
            !ReferenceEquals(viewport.GuiGetFocusOwner(), focused)) return;

        viewport.SetInputAsHandled();
        target!.EmitSignal(Button.SignalName.Pressed);
        // Render may replace rows or retire the owner. Do not restore focus or
        // otherwise touch the old controls after their existing callback runs.
    }

    private bool LiveInventoryPageButton(Button? button) =>
        source is not null && GodotObject.IsInstanceValid(source) &&
        !source.IsQueuedForDeletion() && source.IsInsideTree() && source.IsVisibleInTree() &&
        button is not null && GodotObject.IsInstanceValid(button) &&
        !button.Disabled && !button.IsQueuedForDeletion() && button.IsInsideTree() &&
        button.IsVisibleInTree() && button.FocusMode != FocusModeEnum.None &&
        source.IsAncestorOf(button);
}
