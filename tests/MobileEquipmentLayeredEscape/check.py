from pathlib import Path
b=Path("client/Business/BusinessMain.MobileEquipment.cs").read_text()
u=Path("client/UI/GameUi.MobileEquipmentInspection.cs").read_text()
p=Path("tests/MobileEquipmentLayeredEscape/Program.cs").read_text()
input_body=b[b.index("    private bool _mobileInspectionEscapeHeld;"):b.index("    private bool ToggleMobileEquipment()")]
close_body=u[u.index("    internal bool TryCloseMobileBagInspection()"):u.index("    private void CloseMobileBagInspectionFromTip")]
assert input_body in p and close_body in p, "Regenerate method snapshots after changing production"
assert "if (_ui.TryCloseMobileBagInspection()) _mobileInspectionEscapeHeld = true;" in input_body
assert "else _ui.ResetMobileEquipment();" in input_body
assert "if (!escape.Pressed || !escape.Echo) _mobileInspectionEscapeHeld = false;" in input_body
assert "else if (_mobileInspectionEscapeHeld)" in input_body
print("PASS exact production input/close-admission methods match controlled snapshots; static only")
