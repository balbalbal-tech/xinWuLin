"""Read-only, baseline-pinned documentation evidence check; not a gameplay test."""
import hashlib
import json
import pathlib
import subprocess
import sys

root = pathlib.Path(sys.argv[1]).resolve()
manifest = json.loads(pathlib.Path(__file__).with_name('manifest.json').read_text())
checks = []
head = subprocess.check_output(['git', '-C', str(root), 'rev-parse', 'HEAD'], text=True).strip()
checks.append(('exact_baseline', head == manifest['baseline']))
for path, expected in manifest['files'].items():
    checks.append(('sha256:' + path, hashlib.sha256((root / path).read_bytes()).hexdigest() == expected))
conditions = {
    'client.bat': ['-CharacterDirectory'],
    'server.bat': ['-CharacterDirectory'],
    'scripts/Start-ConfiguredWorld.ps1': ['ordinary-training-damage-careers-v3-guides1206-1209'],
    'client/UI/New_SourceRoleSelectionContract.cs': ['string OpaqueId,string Name,int Career'],
    'client/UI/New_SourceRoleSelectionView.cs': ['s.Rows.Length>64', 'r.Career is not(1 or 2 or 3)', '"$lv")!.Visible=false', '"$createTime")!.Visible=false'],
    'server-business/Online/CharacterDirectory/NewOrdinaryCharacterDirectory.cs': ['MaximumCharacters=16,MaximumSnapshots=4096'],
    'server-business/Online/CharacterDirectory/NewOrdinaryCharacterSelectionRetirements.cs': ['MaximumRecords=1024', 'gameplay.Dispose();', 'RecordRetired(scope);', 'actual!=requested'],
}
for path, needles in conditions.items():
    source = (root / path).read_text()
    for needle in needles:
        checks.append(('contains:' + path + ':' + needle, needle in source))
retirement = (root / 'server-business/Online/CharacterDirectory/NewOrdinaryCharacterSelectionRetirements.cs').read_text()
checks.append(('dispose_precedes_record', retirement.index('gameplay.Dispose();') < retirement.index('RecordRetired(scope);')))
passed = all(ok for _, ok in checks)
print(json.dumps({'baseline': head, 'kind': 'static_documentation_evidence_only', 'passed': passed, 'checks': [{'name': name, 'passed': ok} for name, ok in checks]}, ensure_ascii=False, indent=2))
sys.exit(0 if passed else 1)
