"""Compile actual production callback methods unchanged against minimal UI doubles.

This is a callback-contract fixture, not Godot rendering or pointer-event coverage.
No copied callback body is maintained in the test. Method hashes identify the input.
"""
from pathlib import Path
import hashlib
import json
import sys

root, output = Path(sys.argv[1]), Path(sys.argv[2])
methods = [
    ("GameUi.OriginalSkillForm.cs", "    private void BindOriginalStudy(", "    private void RenderOriginalUnavailablePage("),
    ("GameUi.CombatTestSkills.cs", "    private void BindCombatTestPanelClick(", "    private static void CombatTestSourceCaption("),
    ("GameUi.CombatTestSkills.cs", "    private void ShowCombatTestSkillChoice(", None),
]
parts, receipts = [], []
for name, start, end in methods:
    path = root / "client/UI" / name
    if name == "GameUi.OriginalSkillForm.cs" and len(sys.argv) > 3 and sys.argv[3]:
        path = Path(sys.argv[3])
    source = path.read_text(encoding="utf-8")
    assert source.count(start) == 1, (name, start)
    begin = source.index(start)
    if end is None:
        method = source[begin:source.rfind("}")].rstrip()
    else:
        method = source[begin:source.index(end, begin)].rstrip()
    assert method.endswith("}"), (name, start)
    parts.append(method)
    receipts.append({"path": str(path), "source_sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
                     "method": start.strip(), "method_sha256": hashlib.sha256(method.encode()).hexdigest()})
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text("#nullable enable\nusing Godot;\nusing Jianxia2.Client.Business;\nnamespace Jianxia2.Client.UI;\npublic partial class GameUi\n{\n" + "\n".join(parts) + "\n}\n")
output.with_suffix(".inputs.json").write_text(json.dumps(receipts, indent=2) + "\n")
print("Extracted unchanged production callback methods:", len(parts))
