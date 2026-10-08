#!/usr/bin/env python3
"""Byte-preservation proof using disposable Git repos only; no source Git writes."""
import hashlib
import json
import os
import shutil
import subprocess
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PREFIX = Path('client/assets/ui/source')
FILES = [PREFIX / ('Legacy' + name + '.json') for name in ['NpcStoreForm', 'BuyCostForm', 'NpcBackBuyForm']]
sha = lambda data: hashlib.sha256(data).hexdigest()

def git(cwd, *args):
    return subprocess.run(['git', '-C', str(cwd), *args], env={**os.environ, 'GIT_CONFIG_NOSYSTEM': '1'},
                          stdout=subprocess.PIPE, stderr=subprocess.PIPE, check=True).stdout

with tempfile.TemporaryDirectory(prefix='original-shop-byte-roundtrip-') as temp:
    repo, checkout = Path(temp) / 'fixture', Path(temp) / 'checkout'
    repo.mkdir()
    git(repo, 'init', '--quiet')
    git(repo, 'config', 'core.autocrlf', 'true')
    git(repo, 'config', 'user.name', 'Original shop byte fixture')
    git(repo, 'config', 'user.email', 'fixture@invalid')
    for relative in [PREFIX / '.gitattributes', *FILES]:
        (repo / relative).parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(ROOT / relative, repo / relative)
    (repo / 'control.txt').write_bytes(b'ordinary text control\n')
    git(repo, 'add', '--all')
    git(repo, 'commit', '--quiet', '-m', 'Temporary exact-byte round-trip fixture')
    git(repo, 'clone', '--quiet', '--no-hardlinks', '--config', 'core.autocrlf=true', str(repo), str(checkout))
    assert git(checkout, 'config', '--get', 'core.autocrlf').strip() == b'true'
    assert (checkout / 'control.txt').read_bytes() == b'ordinary text control\r\n', 'control must actually undergo CRLF conversion'
    results = []
    for relative in FILES:
        original = (ROOT / relative).read_bytes()
        staged = git(repo, 'show', 'HEAD:' + relative.as_posix())
        materialized = (checkout / relative).read_bytes()
        assert original == staged == materialized, str(relative)
        attr = git(checkout, 'check-attr', 'text', '--', relative.as_posix()).decode().strip()
        assert attr.endswith(': text: unset'), attr
        results.append({'path': relative.as_posix(), 'bytes': len(original), 'sourceSha256': sha(original),
                        'gitBlobSha256': sha(staged), 'crlfCheckoutSha256': sha(materialized), 'textAttribute': 'unset'})
    report = {'passed': True, 'scope': 'disposable local Git repositories only; source repository untouched',
              'autocrlf': True, 'positiveControlConvertedToCrlf': True, 'protectedFiles': results,
              'attributeScope': 'client/assets/ui/source/.gitattributes; three exact names only'}
    destination = ROOT / 'docs/OriginalShopPresentation/verification/autocrlf-roundtrip.json'
    destination.write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps({'passed': True, 'protectedFiles': len(results), 'positiveControlConvertedToCrlf': True}))
