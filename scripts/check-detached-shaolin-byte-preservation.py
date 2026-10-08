#!/usr/bin/env python3
"""Actual disposable local Git tests; never operate an existing repository or remote."""
from pathlib import Path
import hashlib
import json
import os
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[1]
MODULE = 'server-business/DetachedShaolinQuest'
ATTR = MODULE + '/.gitattributes'
FILES = [MODULE + '/Resources/sources.json', MODULE + '/Resources/original/settings/item/quest.txt']
MODES = ['true', 'input', 'false']
EXPECTED = {
    FILES[0]: (2639, '666f7c731e91f95a441c31d1cc89590b854e1f4b095b5d584a83ded81bfad927'),
    FILES[1]: (334979, 'ac86bcdf2e2c5262da90306a66609b37b220cfab66901eaaf136e9c7fa8b78e5'),
}
# Never inherit repository selectors, config injection, credentials or hooks.
env = {k: v for k, v in os.environ.items() if not k.startswith('GIT_')}
env.update(GIT_CONFIG_NOSYSTEM='1', GIT_CONFIG_GLOBAL=os.devnull, GIT_TERMINAL_PROMPT='0')

def identity(data):
    return {'bytes': len(data), 'sha256': hashlib.sha256(data).hexdigest(),
            'gitBlob': hashlib.sha1(f'blob {len(data)}\0'.encode('ascii') + data).hexdigest()}

def git(workdir, *args):
    result = subprocess.run(['git', *args], cwd=workdir, env=env, stdout=subprocess.PIPE, stderr=subprocess.PIPE)
    if result.returncode != 0:
        raise RuntimeError(f'isolated Git command failed with exit {result.returncode}: {args[0]}')
    return result.stdout

originals = {path: (ROOT/path).read_bytes() for path in FILES}
for path, data in originals.items():
    assert (len(data), hashlib.sha256(data).hexdigest()) == EXPECTED[path], path
add_rows, checkout_rows = [], []
with tempfile.TemporaryDirectory(prefix='shaolin-byte-proof-') as temporary:
    temp = Path(temporary)
    empty_template = temp/'empty-template'; empty_template.mkdir()
    for added_mode in MODES:
        work = temp/('add-' + added_mode); work.mkdir()
        git(work, 'init', '-q', '--template=' + str(empty_template))
        git(work, 'config', 'user.name', 'Byte Preservation Fixture')
        git(work, 'config', 'user.email', 'byte-preservation@example.invalid')
        git(work, 'config', 'core.autocrlf', added_mode)
        git(work, 'config', 'core.safecrlf', 'false')
        git(work, 'config', 'commit.gpgsign', 'false')
        for path in [ATTR, *FILES]:
            target = work/path; target.parent.mkdir(parents=True, exist_ok=True); shutil.copyfile(ROOT/path, target)
        attrs = git(work, 'check-attr', 'text', '--', *FILES).decode().splitlines()
        assert len(attrs) == 2 and all(line.endswith(': text: unset') for line in attrs)
        git(work, 'add', '--', ATTR, *FILES)
        git(work, 'commit', '-q', '-m', 'Disposable byte-preservation fixture')
        assert not git(work, 'remote').strip()
        for path in FILES:
            committed = git(work, 'cat-file', 'blob', 'HEAD:' + path)
            assert committed == originals[path], (added_mode, path)
            add_rows.append({'addAutocrlf': added_mode, 'path': path, 'attributesText': 'unset', 'status': 'PASS', **identity(committed)})
        for checkout_mode in MODES:
            git(work, 'config', 'core.autocrlf', checkout_mode)
            for path in FILES:
                (work/path).unlink()
            git(work, 'checkout', 'HEAD', '--', *FILES)
            for path in FILES:
                data = (work/path).read_bytes()
                assert data == originals[path], (added_mode, checkout_mode, path)
                checkout_rows.append({'addAutocrlf': added_mode, 'checkoutAutocrlf': checkout_mode,
                                      'path': path, 'status': 'PASS', **identity(data)})
print(json.dumps({'schema': 1, 'status': 'PASS_ACTUAL_ISOLATED_GIT_ROUNDTRIP',
                  'protectedFiles': 2, 'committedBlobChecks': len(add_rows),
                  'checkoutByteChecks': len(checkout_rows), 'autocrlfModes': MODES,
                  'productionRepositoryChanged': False, 'rootAttributesChanged': False,
                  'remoteConfigured': False, 'networkUsed': False,
                  'addCommitBlobResults': add_rows, 'checkoutResults': checkout_rows}, ensure_ascii=False, indent=2))
