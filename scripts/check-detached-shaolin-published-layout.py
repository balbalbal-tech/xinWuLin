#!/usr/bin/env python3
"""Validate repository-root usage and closed host registration in a disposable fixture."""
from pathlib import Path
import json
import shutil
import subprocess
import sys
import tempfile

ROOT = Path(__file__).resolve().parents[1]
BASE = Path(sys.argv[1] if len(sys.argv) > 1 else '.').resolve()
HOST = Path('server-business/Online/Jianxia2.BusinessHost.csproj')
ORIGINAL = Path('server-business/Online/StarterStory/Resources/original')
with tempfile.TemporaryDirectory(prefix='shaolin-published-layout-') as temporary:
    fixture = Path(temporary)
    for folder in ['server-business/DetachedShaolinQuest', 'tests/DetachedShaolinQuest']:
        for source in (ROOT/folder).rglob('*'):
            relative = source.relative_to(ROOT)
            if source.is_file() and not any(p in ['bin', 'obj', '__pycache__'] for p in relative.parts):
                target = fixture/relative; target.parent.mkdir(parents=True, exist_ok=True)
                shutil.copyfile(source, target)
    verifier = Path('scripts/verify-detached-shaolin-source.py')
    (fixture/verifier).parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(ROOT/verifier, fixture/verifier)
    shutil.copytree(BASE/ORIGINAL, fixture/ORIGINAL)
    shutil.copyfile(BASE/HOST, fixture/HOST)
    accepted = subprocess.run([sys.executable, str(verifier), '.'], cwd=fixture, capture_output=True, text=True)
    if accepted.returncode != 0:
        raise RuntimeError('Repository-root source check failed in disposable merged layout')
    result = json.loads(accepted.stdout)
    assert result['status'] == 'PASS_SOURCE_ONLY' and result['verifiedFullOriginalFiles'] == 11
    host = fixture/HOST
    source = host.read_text()
    assert '</Project>' in source
    host.write_text(source.replace('</Project>', '<ItemGroup><ProjectReference Include="../DetachedShaolinQuest/DetachedShaolinQuest.csproj" /></ItemGroup></Project>'))
    rejected = subprocess.run([sys.executable, str(verifier), '.'], cwd=fixture, capture_output=True, text=True)
    assert rejected.returncode != 0 and 'Detached module must remain unregistered in BusinessHost' in rejected.stderr
print(json.dumps({'schema': 1, 'status': 'PASS_DISPOSABLE_MERGED_LAYOUT',
                  'repositoryRootCommand': 'python3 scripts/verify-detached-shaolin-source.py .',
                  'existingOnlineDirectoryAccepted': True, 'fullOriginalFilesVerified': 11,
                  'syntheticHostProjectReferenceRejected': True,
                  'baselineChanged': False, 'heavyBuildRun': False, 'privatePathsIncluded': False}, indent=2))
