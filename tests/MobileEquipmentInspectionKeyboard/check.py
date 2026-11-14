"""Source-only regression: enable focus on three existing read-only buttons.

Run from repository root. This does not emulate Godot input or claim native QA.
"""
from pathlib import Path
import hashlib

p = Path('client/UI/GameUi.MobileEquipmentInspection.cs')
s = p.read_text()
edits = [
    ('button.Disabled = state.Busy; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.All;',
     'button.Disabled = state.Busy; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;'),
    ('if (tip.Bind("$closeBg", () => CloseMobileBagInspectionFromTip(tip, epoch), "MobileBagInspectionClose") is { } close)\n        { close.Disabled = false; close.FocusMode = FocusModeEnum.All; }',
     'if (tip.Bind("$closeBg", () => CloseMobileBagInspectionFromTip(tip, epoch), "MobileBagInspectionClose") is { } close) close.Disabled = false;'),
    ('refresh.MouseFilter = MouseFilterEnum.Stop; refresh.FocusMode = FocusModeEnum.All;',
     'refresh.MouseFilter = MouseFilterEnum.Stop; refresh.FocusMode = FocusModeEnum.None;'),
]
for after, before in edits:
    assert s.count(after) == 1, after
    s = s.replace(after, before, 1)
assert hashlib.sha256(s.encode()).hexdigest() == 'b13a72f5baefd0296974f909f880139f192f5c588f0ea1c7a93410ae322e8c3d', 'Unexpected callback/guard changes'
print('PASS: three existing controls are focusable; all other source and request guards unchanged. Source-only, no native input run.')
