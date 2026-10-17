"""Compile exact production HUD status methods. No rendered Godot/pointer claim."""
from pathlib import Path
import hashlib
import json
import sys

production, output = Path(sys.argv[1]), Path(sys.argv[2])
root = production
if len(sys.argv) > 3 and sys.argv[3]:
    root = Path(sys.argv[3])
parts, receipts = [], []
for name, method, end in [
    ("GameUi.MobileMedicineShortcut.cs", "MobileMedicineShortcutStatus", "BuildMobileMedicineShortcutHud"),
    ("GameUi.MobileHpMedicineShortcut.cs", "MobileHpMedicineShortcutStatus", "BuildMobileHpMedicineShortcutHud"),
]:
    path = root / "client/UI" / name
    source = path.read_text()
    begin = "    private static string " + method + "("
    assert source.count(begin) == 1
    text = source[source.index(begin):source.index("    private void " + end + "(")].rstrip()
    assert text.endswith("}")
    parts.append(text)
    receipts.append({"path": str(path), "source_sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
                     "method": method, "method_sha256": hashlib.sha256(text.encode()).hexdigest()})
path = production / "client/UI/GameUi.MobileMedicine.cs"
source = path.read_text()
begin = "    private void ObserveMobileMedicineFeedback("
assert source.count(begin) == 1
text = source[source.index(begin):source.index("    internal void ResetMobileMedicineBag(")].rstrip()
parts.append(text)
receipts.append({"path": str(path), "source_sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
                 "method": "ObserveMobileMedicineFeedback", "method_sha256": hashlib.sha256(text.encode()).hexdigest()})
output.parent.mkdir(parents=True, exist_ok=True)
doubles = """
    private readonly MobileMedicineFeedback _mobileMedicineFeedback = new();
    internal readonly List<(string Message, bool Prominent)> Notices = [];
    private void SetAdventureNotice(string message, bool prominent = false) => Notices.Add((message, prominent));
    internal void Emit(object owner, object hero, MobileMedicineSnapshot snapshot) => ObserveMobileMedicineFeedback(owner, hero, snapshot);
"""
output.write_text("#nullable enable\nusing Jianxia2.Client.Networking.MobileBootstrap;\nnamespace Jianxia2.Client.UI;\npublic partial class GameUi\n{\n" + doubles + "\n".join(parts) + "\n}\n")
output.with_suffix(".inputs.json").write_text(json.dumps(receipts, indent=2) + "\n")
print("Extracted unchanged production status/notice methods:", len(parts))
