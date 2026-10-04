#!/usr/bin/env python3
"""Verify the five authorized, reversible shared changes against the accepted baseline."""
import difflib
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = 'docs/gs-foundation/player-construction-prefix40/evidence'
BASE = '2e27d28cafbeb082a083931acef80bfdfadacb38'
BEFORE = {
    'server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs': '0674327f7f42e469673687881bca8274ad92f4d0123a417256c9e012e06557d1',
    'server/GS/PlayerConstructionPrefix/PlayerPrefixSourceFacts.cs': 'c1a335da80323ae27934b58dd5664189aefea526c5122ee6eb0b9d75fbf1e778',
    'server/GS/PlayerConstructionPrefix/Recovered.GsPlayerConstructionPrefix.csproj': 'fcb7e879cd2658dc49679487f653fa6aaf62e20336d5d27e0a531d01be3dc5d6',
    'tests/GsFoundation.PlayerConstructionPrefix34/Program.cs': '8d4dc860253d2fac804cbe35e0a4ff2160626003a3583d7539883ad4b8158c46',
    'tests/GsFoundation.PlayerConstructionPrefix37/Program.cs': '37babee174c48c66ef533c7f3cf71dce3f826c5895e2874178c85988e3ac4a2a',
}
FACTORIES = {'New_ConstructPrefixAt4d9010', 'New_Construct34CallPrefixAt4d9010',
             'New_Construct37CallPrefixAt4d9010', 'New_Construct40CallPrefixAt4d9010'}
API_LINES = {
    34: '  var api=typeof(P).GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly);var names=new[]{nameof(P.New_ConstructPrefixAt4d9010),nameof(P.New_Construct34CallPrefixAt4d9010),nameof(P.New_Construct37CallPrefixAt4d9010),nameof(P.New_Construct40CallPrefixAt4d9010)};C(api.Select(x=>x.Name).Order().SequenceEqual(names.Order())&&api.All(x=>x.GetParameters().Length==1&&x.GetParameters()[0].ParameterType==typeof(New_PlayerMomentumGlobals)),"four explicitly named fixed public factories, no count/Ready/import flag");\n',
    37: '  var names=new[]{nameof(P.New_ConstructPrefixAt4d9010),nameof(P.New_Construct34CallPrefixAt4d9010),nameof(P.New_Construct37CallPrefixAt4d9010),nameof(P.New_Construct40CallPrefixAt4d9010)};var methods=typeof(P).GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly);C(methods.Select(x=>x.Name).Order().SequenceEqual(names.Order())&&methods.All(x=>x.GetParameters().Length==1&&x.GetParameters()[0].ParameterType==typeof(New_PlayerMomentumGlobals)),"exact four fixed factories with actual globals only");\n',
}

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def safe_path(root, relative):
    rel = Path(relative)
    if rel.is_absolute() or '..' in rel.parts or str(rel) != relative:
        raise ValueError('unsafe path ' + relative)
    result = root / rel
    result.resolve().relative_to(root.resolve())
    if result.is_symlink():
        raise ValueError('symlink file ' + relative)
    return result

def check_records(root, records):
    if len(records) != 5 or {x['path'] for x in records} != set(BEFORE):
        raise ValueError('exact five authorized shared paths required')
    for x in records:
        rel = x['path']
        if x['beforePath'] != EVIDENCE + '/before/' + rel or x['oldSha256'] != BEFORE[rel]:
            raise ValueError('accepted baseline identity ' + rel)
        if sha(safe_path(root, x['beforePath'])) != x['oldSha256'] or sha(safe_path(root, rel)) != x['newSha256']:
            raise ValueError('before/current SHA ' + rel)
        if x['oldSha256'] == x['newSha256']:
            raise ValueError('shared file is not changed ' + rel)
    for prefix in (34, 37):
        rel = f'tests/GsFoundation.PlayerConstructionPrefix{prefix}/Program.cs'
        before = (root / EVIDENCE / 'before' / rel).read_bytes().splitlines(keepends=True)
        after = (root / rel).read_bytes().splitlines(keepends=True)
        if len(before) != len(after):
            raise ValueError(f'old{prefix} test must have exactly one changed API line')
        changed = [i for i, (a, b) in enumerate(zip(before, after)) if a != b]
        if len(changed) != 1 or after[changed[0]].decode() != API_LINES[prefix]:
            raise ValueError(f'old{prefix} exact four named factory/globals-only API line')
        if set(re.findall(r'nameof\(P\.(\w+)\)', after[changed[0]].decode())) != FACTORIES:
            raise ValueError(f'old{prefix} factory inventory')
    return records

def verify(root):
    root = Path(root)
    manifest = json.loads((root / EVIDENCE / 'shared-delta.json').read_text())
    if manifest['baseCommit'] != BASE:
        raise ValueError('exact accepted base commit')
    records = check_records(root, manifest['changedFiles'])
    expected = ''
    for x in records:
        expected += ''.join(difflib.unified_diff(
            (root / x['beforePath']).read_text().splitlines(True),
            (root / x['path']).read_text().splitlines(True),
            fromfile='a/' + x['path'], tofile='b/' + x['path']))
    patch = root / EVIDENCE / 'shared.patch'
    if patch.read_bytes() != expected.encode():
        raise ValueError('exact reversible five-file diff')
    (root / 'runtime').mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(prefix='delta-check40-', dir=root / 'runtime') as temp:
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
    print('PASS: exactly5 shared files; immutable before bytes; old34/37 API-only lines; exact forward/reverse patch')
