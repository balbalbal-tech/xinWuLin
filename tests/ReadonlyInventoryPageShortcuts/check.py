"""Read-only source contract, not a native key-dispatch or behavior test."""
import argparse
from pathlib import Path

REL = 'client/UI/NewConfiguredSourceInventoryView.PageShortcut.cs'

def validate(text):
    required = [
        '(Key.Pageup, false) => previous', '(Key.Pagedown, false) => next',
        '(Key.Home, true) => first', '(Key.End, true) => last',
        'Pressed: true, Echo: false',
        'AltPressed: false, MetaPressed: false, ShiftPressed: false',
        'viewport.IsInputHandled()',
        'viewport.GuiGetFocusOwner() is not Button focused',
        '!LiveInventoryPageButton(focused)',
        'owner is null || !state.IsOpen || state.Display(owner) is null',
        '!IsVisibleInTree() || DetailOpen || !LiveInventoryPageButton(target)',
        '!ReferenceEquals(viewport.GuiGetFocusOwner(), focused)',
        'source is not null && GodotObject.IsInstanceValid(source)',
        '!source.IsQueuedForDeletion() && source.IsInsideTree() && source.IsVisibleInTree()',
        'button is not null && GodotObject.IsInstanceValid(button)',
        '!button.Disabled && !button.IsQueuedForDeletion() && button.IsInsideTree()',
        'button.IsVisibleInTree() && button.FocusMode != FocusModeEnum.None',
        'source.IsAncestorOf(button)',
        'viewport.SetInputAsHandled();',
        'target!.EmitSignal(Button.SignalName.Pressed);'
    ]
    for token in required:
        assert token in text, token
    assert text.count('.EmitSignal(') == 1
    for token in ['request(', 'Render(', 'page++', 'page--', 'GrabFocus(', 'SelectAll(']:
        assert token not in text, token
    assert text.index('state.Display(owner)') < text.index('viewport.SetInputAsHandled();') < text.index('.EmitSignal(')

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--root', type=Path, default=Path(__file__).resolve().parents[2])
    args = ap.parse_args()
    text = (args.root / REL).read_text()
    validate(text)
    for old, new in [
        ('(Key.Pageup, false) => previous', '(Key.Pageup, false) => next'),
        ('!button.Disabled && ', ''),
        ('!IsVisibleInTree() || DetailOpen || !LiveInventoryPageButton(target)', '!IsVisibleInTree() || !LiveInventoryPageButton(target)'),
        ('viewport.GuiGetFocusOwner() is not Button focused', 'viewport.GuiGetFocusOwner() is not Control focused')
    ]:
        assert old in text
        try:
            validate(text.replace(old, new))
        except AssertionError:
            continue
        raise AssertionError('source mutation was not rejected: ' + old)
    print('PASS inventory page shortcut source contract and 4 negative source mutations; no native execution')

if __name__ == '__main__':
    main()
