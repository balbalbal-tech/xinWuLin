#!/usr/bin/env python3
"""Verify six authorized reversible changes, including strictly bounded old-test edits."""
import difflib
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = 'docs/gs-foundation/player-construction-prefix43/evidence'
BASE = '16bd514c135e23e1ee1bda4491c8725bf73d430c'
BEFORE = {
    'server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs': '271261f7d6914f146d6fbc3f6ee226a0117227ce97b1ce1e19a9ffa7606efcfe',
    'server/GS/PlayerConstructionPrefix/PlayerPrefixSourceFacts.cs': '575a0152443eb777de89367158b823e45dd147b7fd54e618f22164cf1b345254',
    'server/GS/PlayerConstructionPrefix/Recovered.GsPlayerConstructionPrefix.csproj': '86115ba8af4773b2971e13fd115bc67f4aeca05dd3eab1b635c873b12290f66f',
    'tests/GsFoundation.PlayerConstructionPrefix34/Program.cs': 'ba3422ed20ffc807d0f3eac52c9f74ca337ae72aebeed665560cb87d0b606b9d',
    'tests/GsFoundation.PlayerConstructionPrefix37/Program.cs': '6855def15f6babce5dba3b31b18b5e1e62143152b823dc3ad68da9d8d3dc7daf',
    'tests/GsFoundation.PlayerConstructionPrefix40/Program.cs': 'ed9b6cb4d4d436b25a95dd6cbda4b0f0a20f31d1a00a3b64cfa3d72f9656ce33',
}
FACTORIES = {'New_ConstructPrefixAt4d9010', 'New_Construct34CallPrefixAt4d9010',
             'New_Construct37CallPrefixAt4d9010', 'New_Construct40CallPrefixAt4d9010',
             'New_Construct43CallPrefixAt4d9010'}
TEST_EDITS = {
    34: [('nameof(P.New_Construct40CallPrefixAt4d9010)}', 'nameof(P.New_Construct40CallPrefixAt4d9010),nameof(P.New_Construct43CallPrefixAt4d9010)}'),
         ('"four explicitly named fixed public factories, no count/Ready/import flag"', '"five explicitly named fixed public factories, no count/Ready/import flag"')],
    37: [('nameof(P.New_Construct40CallPrefixAt4d9010)}', 'nameof(P.New_Construct40CallPrefixAt4d9010),nameof(P.New_Construct43CallPrefixAt4d9010)}'),
         ('"exact four fixed factories with actual globals only"', '"exact five fixed factories with actual globals only"')],
    40: [('nameof(P.New_Construct40CallPrefixAt4d9010) };', 'nameof(P.New_Construct40CallPrefixAt4d9010), nameof(P.New_Construct43CallPrefixAt4d9010) };'),
         ('"exact four fixed public factories, actual globals only"', '"exact five fixed public factories, actual globals only"'),
         ('PlayerPrefixSourceFacts.Calls.SequenceEqual(Calls)', 'PlayerPrefixSourceFacts.Calls.Take(40).SequenceEqual(Calls)')],
}

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def safe_path(root, relative):
    root = Path(root).resolve()
    rel = Path(relative)
    if rel.is_absolute() or '..' in rel.parts or str(rel) != relative:
        raise ValueError('unsafe path ' + relative)
    result = root / rel
    result.resolve().relative_to(root)
    if any((root / Path(*rel.parts[:i])).is_symlink() for i in range(1, len(rel.parts) + 1)):
        raise ValueError('symlink path ' + relative)
    return result

def check_records(root, records):
    root = Path(root)
    if len(records) != 6 or {x['path'] for x in records} != set(BEFORE):
        raise ValueError('exact six authorized shared paths required')
    for x in records:
        rel = x['path']
        if x['beforePath'] != EVIDENCE + '/before/' + rel or x['oldSha256'] != BEFORE[rel]:
            raise ValueError('accepted baseline identity ' + rel)
        if sha(safe_path(root, x['beforePath'])) != x['oldSha256'] or sha(safe_path(root, rel)) != x['newSha256']:
            raise ValueError('before/current SHA ' + rel)
        if x['oldSha256'] == x['newSha256']:
            raise ValueError('shared file is not changed ' + rel)
    for prefix, edits in TEST_EDITS.items():
        rel = f'tests/GsFoundation.PlayerConstructionPrefix{prefix}/Program.cs'
        before = safe_path(root, EVIDENCE + '/before/' + rel).read_bytes()
        after = safe_path(root, rel).read_bytes()
        expected = before
        for old, new in edits:
            if expected.count(old.encode()) != 1:
                raise ValueError(f'unique old{prefix} authorized selector')
            expected = expected.replace(old.encode(), new.encode(), 1)
        if after != expected:
            raise ValueError(f'old{prefix} changed outside exact authorized API/source-prefix substitutions')
        old_lines, new_lines = before.splitlines(keepends=True), after.splitlines(keepends=True)
        changes = [i for i, (a, b) in enumerate(zip(old_lines, new_lines)) if a != b]
        if len(old_lines) != len(new_lines) or len(changes) != (3 if prefix == 40 else 1):
            raise ValueError(f'old{prefix} exact changed-line count')
        api = next(line.decode() for line in new_lines if 'var names=' in line.decode() or 'var names =' in line.decode())
        if set(re.findall(r'nameof\(P\.(\w+)\)', api)) != FACTORIES:
            raise ValueError(f'old{prefix} exact five factory names')
    return records

def verify(root):
    root = Path(root)
    manifest = json.loads((root / EVIDENCE / 'shared-delta.json').read_text())
    if manifest['baseCommit'] != BASE:
        raise ValueError('exact accepted base commit')
    records = check_records(root, manifest['changedFiles'])
    expected = ''.join(''.join(difflib.unified_diff(
        (root / x['beforePath']).read_text().splitlines(True),
        (root / x['path']).read_text().splitlines(True),
        fromfile='a/' + x['path'], tofile='b/' + x['path'])) for x in records)
    patch = root / EVIDENCE / 'shared.patch'
    if patch.read_bytes() != expected.encode():
        raise ValueError('exact reversible six-file diff')
    (root / 'runtime').mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(prefix='delta-check43-', dir=root / 'runtime') as temp:
        target = Path(temp)
        for x in records:
            path = target / x['path']
            path.parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(root / x['beforePath'], path)
        for reverse, key in ((False, 'newSha256'), (True, 'oldSha256')):
            subprocess.run(['patch', '-p1', '--batch', '--fuzz=0', *(['-R'] if reverse else []),
                            '--input', str(patch.resolve())], cwd=target, text=True,
                           capture_output=True, check=True)
            for x in records:
                if sha(target / x['path']) != x[key]:
                    raise ValueError('patch direction ' + x['path'])
    return records

if __name__ == '__main__':
    verify(ROOT)
    print('PASS: exactly6 shared files; immutable before bytes; old34/37 one API line; old40 two API lines and first40 facts bound; exact forward/reverse patch')
