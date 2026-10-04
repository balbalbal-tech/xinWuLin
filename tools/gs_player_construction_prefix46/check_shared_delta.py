#!/usr/bin/env python3
"""Verify seven authorized reversible changes, including strictly bounded old-test edits."""
import difflib
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = 'docs/gs-foundation/player-construction-prefix46/evidence'
BASE = '195caabc32d637e7a6fd64bc1e1eefe9d6692285'
BEFORE = {'server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs': 'e86e9b7a08908b6f9db824a90de5163c937a294cb962de9bfb6434dd03211b55', 'server/GS/PlayerConstructionPrefix/PlayerPrefixSourceFacts.cs': 'c08b3bd54e155e6c3d4cd0ab68999b0c84ee5c3da6de413b07910d07e727f5c4', 'server/GS/PlayerConstructionPrefix/Recovered.GsPlayerConstructionPrefix.csproj': '8a3a9bec54e3cc4652123681689c7a25adefa2ea68d06b5c44434b509334503b', 'tests/GsFoundation.PlayerConstructionPrefix34/Program.cs': '3e73e4316bc1e132cd2c0691c161a5c9eb82b4f7350ca7202f9ad5e2845cece4', 'tests/GsFoundation.PlayerConstructionPrefix37/Program.cs': '7863e7396c7c10d48cc6f7148742551171844057f648e8f3f2773d2ae646b094', 'tests/GsFoundation.PlayerConstructionPrefix40/Program.cs': '1bef23171f9dd51b2dc8e932e319401cc67eb6ea9adea647f76e048cbd8ddb40', 'tests/GsFoundation.PlayerConstructionPrefix43/Program.cs': '3183f4afbc722051aa56e9ac0e7a244886b78b904e96bd5c0a5996015f8d008c'}
FACTORIES = {'New_Construct37CallPrefixAt4d9010', 'New_Construct34CallPrefixAt4d9010', 'New_Construct46CallPrefixAt4d9010', 'New_Construct40CallPrefixAt4d9010', 'New_Construct43CallPrefixAt4d9010', 'New_ConstructPrefixAt4d9010'}
TEST_EDITS = {34: [('nameof(P.New_Construct43CallPrefixAt4d9010)}', 'nameof(P.New_Construct43CallPrefixAt4d9010),nameof(P.New_Construct46CallPrefixAt4d9010)}'), ('five explicitly named fixed public factories', 'six explicitly named fixed public factories')], 37: [('nameof(P.New_Construct43CallPrefixAt4d9010)}', 'nameof(P.New_Construct43CallPrefixAt4d9010),nameof(P.New_Construct46CallPrefixAt4d9010)}'), ('exact five fixed factories', 'exact six fixed factories')], 40: [('nameof(P.New_Construct43CallPrefixAt4d9010) };', 'nameof(P.New_Construct43CallPrefixAt4d9010), nameof(P.New_Construct46CallPrefixAt4d9010) };'), ('exact five fixed public factories', 'exact six fixed public factories')], 43: [('nameof(P.New_Construct43CallPrefixAt4d9010)];', 'nameof(P.New_Construct43CallPrefixAt4d9010), nameof(P.New_Construct46CallPrefixAt4d9010)];'), ('exact five fixed factories', 'exact six fixed factories'), ('Enum.GetValues<New_PlayerPrefixStage>().Select', 'Enum.GetValues<New_PlayerPrefixStage>().Take(8).Select'), ('PlayerPrefixSourceFacts.Calls.SequenceEqual(Calls)', 'PlayerPrefixSourceFacts.Calls.Take(43).SequenceEqual(Calls)')]}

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
    if len(records) != 7 or {x['path'] for x in records} != set(BEFORE):
        raise ValueError('exact seven authorized shared paths required')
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
        if len(old_lines) != len(new_lines) or len(changes) != {34:1,37:1,40:2,43:4}[prefix]:
            raise ValueError(f'old{prefix} exact changed-line count')
        api = next(line.decode() for line in new_lines if ' names=' in line.decode() or ' names =' in line.decode())
        if set(re.findall(r'nameof\(P\.(\w+)\)', api)) != FACTORIES:
            raise ValueError(f'old{prefix} exact six factory names')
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
        raise ValueError('exact reversible seven-file diff')
    (root / 'runtime').mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(prefix='delta-check46-', dir=root / 'runtime') as temp:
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
    print('PASS: exactly7 shared files; immutable before bytes; old34/37 one API line; old40 two API lines; old43 two API lines and bounded old enum/source table; exact forward/reverse patch')
