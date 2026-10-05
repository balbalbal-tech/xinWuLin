#!/usr/bin/env python3
"""Check exactly eight reversible changes and ten strictly bounded historical test lines."""
import difflib
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = 'docs/gs-foundation/player-construction-prefix49/evidence'
BASE = 'ae6646e6d4f6a05afd43e7c8ece09c0c6361753e'
BEFORE = {
    'server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs': '04ba8d1d1b50103ad0b74ebf9881cf8642490733472474da3bdbfe96bda70d19',
    'server/GS/PlayerConstructionPrefix/PlayerPrefixSourceFacts.cs': '192841cd38150a780e5818f571347524500812b5713c9e84a2f5237c0493141a',
    'server/GS/PlayerConstructionPrefix/Recovered.GsPlayerConstructionPrefix.csproj': 'c20495efb9771921d5438ec546d7218cd1d1241bd0e07a1f8178441754e188ba',
    'tests/GsFoundation.PlayerConstructionPrefix34/Program.cs': '6a19ce0dd07ffff1239e59a1fb00e662b336788c3fc195219319348b8cb35353',
    'tests/GsFoundation.PlayerConstructionPrefix37/Program.cs': '3723d19b955f77aaeb374ef80be9adb11193980c2d9a2c9c06bb5fd9fdecd54a',
    'tests/GsFoundation.PlayerConstructionPrefix40/Program.cs': '63379c0109a6e73023ea5b96b84bc5a54c2cb6e483a04fef207263a4f98e1229',
    'tests/GsFoundation.PlayerConstructionPrefix43/Program.cs': '8000847b0eb007fc40a48e82ab46fa9b9770addb8d9f8a4e33708bffc91806c0',
    'tests/GsFoundation.PlayerConstructionPrefix46/Program.cs': '10b85e15a6696bc5130b8d9213b046a63b0986d02fb645346fd9d03bae712531',
}
NEW_FACTORY = 'New_Construct49CallManagedCleanupPrefixAt4d9010'
FACTORIES = {'New_ConstructPrefixAt4d9010', NEW_FACTORY} | {f'New_Construct{n}CallPrefixAt4d9010' for n in (34, 37, 40, 43, 46)}
TEST_LINES = {34: [21], 37: [22], 40: [194, 196], 43: [159, 161], 46: [195, 197, 200, 201]}
TEST_EDITS = {}
for n, phrase in ((34, 'six explicitly named fixed public factories'), (37, 'exact six fixed factories'),
                  (40, 'exact six fixed public factories'), (43, 'exact six fixed factories'), (46, 'exact six fixed factories')):
    TEST_EDITS[n] = [('nameof(P.New_Construct46CallPrefixAt4d9010)',
                     'nameof(P.New_Construct46CallPrefixAt4d9010),' + ('' if n in (34, 37) else ' ') + f'nameof(P.{NEW_FACTORY})'),
                    (phrase, phrase.replace('six', 'seven'))]
TEST_EDITS[46] += [('Enum.GetNames<New_PlayerPrefixStage>().SequenceEqual(stages)', 'Enum.GetNames<New_PlayerPrefixStage>().Take(9).SequenceEqual(stages)'),
                   ('Enum.GetValues<New_PlayerPrefixStage>().Select', 'Enum.GetValues<New_PlayerPrefixStage>().Take(9).Select'),
                   ('PlayerPrefixSourceFacts.Calls.SequenceEqual(Calls)', 'PlayerPrefixSourceFacts.Calls.Take(46).SequenceEqual(Calls)')]


def require(condition, message):
    if not condition:
        raise ValueError(message)


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def safe_path(root, relative):
    root = Path(root).resolve()
    rel = Path(relative)
    require(not rel.is_absolute() and '..' not in rel.parts and str(rel) == relative,
            'unsafe relative path ' + relative)
    result = root / rel
    result.resolve().relative_to(root)
    require(not any((root / Path(*rel.parts[:i])).is_symlink() for i in range(1, len(rel.parts) + 1)),
            'symlink path ' + relative)
    return result


def check_records(root, records):
    root = Path(root)
    require(len(records) == 8 and {x['path'] for x in records} == set(BEFORE), 'exact eight shared paths required')
    for row in records:
        relative = row['path']
        require(row['beforePath'] == EVIDENCE + '/before/' + relative and row['oldSha256'] == BEFORE[relative],
                'accepted baseline identity ' + relative)
        require(sha(safe_path(root, row['beforePath'])) == row['oldSha256'] and
                sha(safe_path(root, relative)) == row['newSha256'] != row['oldSha256'], 'before/current hashes ' + relative)
    for n, edits in TEST_EDITS.items():
        relative = f'tests/GsFoundation.PlayerConstructionPrefix{n}/Program.cs'
        before = safe_path(root, EVIDENCE + '/before/' + relative).read_bytes()
        after = safe_path(root, relative).read_bytes()
        expected = before
        for old, new in edits:
            require(expected.count(old.encode()) == 1, f'unique old{n} selector')
            expected = expected.replace(old.encode(), new.encode(), 1)
        require(expected == after, f'old{n} differs outside exact approved substitutions')
        old_lines, new_lines = before.splitlines(keepends=True), after.splitlines(keepends=True)
        changed = [i for i, (a, b) in enumerate(zip(old_lines, new_lines), 1) if a != b]
        require(len(old_lines) == len(new_lines) and changed == TEST_LINES[n], f'old{n} exact physical changed lines')
        names = next(line.decode() for line in new_lines if re.search(r'\bnames\s*=', line.decode()))
        require(set(re.findall(r'nameof\(P\.(\w+)\)', names)) == FACTORIES, f'old{n} exact seven factories')
    return records


def verify(root=ROOT):
    root = Path(root)
    manifest = json.loads(safe_path(root, EVIDENCE + '/shared-delta.json').read_bytes())
    require(manifest['baseCommit'] == BASE, 'exact accepted base commit')
    records = check_records(root, manifest['changedFiles'])
    expected_edits = {str(n): dict(path=f'tests/GsFoundation.PlayerConstructionPrefix{n}/Program.cs',
        changedLines=TEST_LINES[n], exactSubstitutions=[list(pair) for pair in TEST_EDITS[n]]) for n in TEST_EDITS}
    require(manifest['testEdits'] == expected_edits and manifest['old33TestChanged'] is False,
            'strict historical test-edit metadata')
    require(manifest['originalStageValuesPreserved'] == list(range(9)) and
            manifest['newStage'] == dict(name='PendingMemberAt4d93c0', value=9) and
            manifest['newFactory'] == NEW_FACTORY and manifest['originalObservationRecordUnchanged'] is True and
            manifest['managedDiagnosticEntry'] == 'ObserveManagedCleanup' and manifest['perInstanceFieldsAdded'] == 0,
            'exact NEW49 shared boundary metadata')
    expected = ''.join(''.join(difflib.unified_diff(safe_path(root, x['beforePath']).read_text().splitlines(True),
        safe_path(root, x['path']).read_text().splitlines(True), fromfile='a/' + x['path'], tofile='b/' + x['path'])) for x in records)
    patch = safe_path(root, EVIDENCE + '/shared.patch')
    require(patch.read_bytes() == expected.encode(), 'exact eight-file reversible patch')
    runtime = root / 'runtime'
    runtime.mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(prefix='delta-check49-', dir=runtime) as temp:
        target = Path(temp)
        for row in records:
            dest = safe_path(target, row['path'])
            dest.parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(safe_path(root, row['beforePath']), dest)
        for reverse, key in ((False, 'newSha256'), (True, 'oldSha256')):
            subprocess.run(['patch', '-p1', '--batch', '--fuzz=0', *(['-R'] if reverse else []), '--input', str(patch)],
                           cwd=target, capture_output=True, check=True)
            for row in records:
                require(sha(safe_path(target, row['path'])) == row[key], 'patch direction ' + row['path'])
    return records


if __name__ == '__main__':
    verify()
    print('PASS: exact8 reversible shared changes; strict10 old-test lines (1/1/2/2/4); forward/reverse bytes verified')
