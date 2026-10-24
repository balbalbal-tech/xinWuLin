#!/usr/bin/env python3
"""Synthetic sensitive-sentinel tests. Argument: checkout with reviewed production leaf."""
import json
import pathlib
import sys
import tempfile
import run

source = pathlib.Path(sys.argv[1]) / 'server/GS/WalkStep/HeldRootCurrentBridge.cs'
production_bytes = source.read_bytes()
inputs = json.loads((run.SUPPORT / 'SOURCE_INPUTS.json').read_text())
with tempfile.TemporaryDirectory(prefix='bridge-input-isolation-') as tmp:
    base = pathlib.Path(tmp)
    repo = base / 'checkout'
    for name in inputs:
        target = repo / name
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(production_bytes if name.endswith('/HeldRootCurrentBridge.cs') else b'fixture only\n')
    forbidden = [repo / 'runtime/saves', repo / 'runtime/logs', repo / 'server-business/private', repo / '.credentials']
    for folder in forbidden:
        folder.mkdir(parents=True, exist_ok=True)
        (folder / 'sensitive-sentinel.txt').write_text('SYNTHETIC-SECRET-NOT-A-REAL-CREDENTIAL')
    unexpected_source = repo / 'server/GS/WalkStep/LocalCredentials.cs'
    unexpected_source.write_text('SYNTHETIC-SECRET-UNLISTED-SOURCE')
    (repo / 'runtime/saves/link').symlink_to(unexpected_source)
    events = []
    active = [True]
    def audit(event, args):
        if active[0] and event in ('open', 'os.scandir', 'os.listdir') and args and isinstance(args[0], (str, bytes)):
            path = pathlib.Path(str(args[0])).absolute()
            if path == unexpected_source or any(path == root or root in path.parents for root in forbidden):
                events.append((event, str(path)))
                raise AssertionError('Attempted forbidden input access: ' + str(path))
    sys.addaudithook(audit)
    work, _ = run.prepare_sources(repo, base / 'output')
    active[0] = False
    copied = {p.relative_to(work).as_posix() for p in work.rglob('*') if p.is_file()}
    assert copied == set(inputs), copied.symmetric_difference(inputs)
    assert not events
    # Invalid output must not be created, even before any source reads.
    invalid = repo / 'should-not-exist' / 'output'
    try:
        run.prepare_sources(repo, invalid)
        raise AssertionError('Nested output was accepted')
    except ValueError as ex:
        assert 'outside' in str(ex)
    assert not (repo / 'should-not-exist').exists()
    # An allowed input replaced by a symlink must fail closed.
    allowed = repo / 'server/GS/WalkStep/HeldRootCurrentBridge.cs'
    allowed.unlink()
    allowed.symlink_to(unexpected_source)
    active[0] = True
    try:
        run.prepare_sources(repo, base / 'symlink-output')
        raise AssertionError('Symlink input was accepted')
    except ValueError as ex:
        assert 'Symlink' in str(ex)
    finally:
        active[0] = False
    assert not (base / 'symlink-output').exists()
    assert not events
    print(json.dumps({'status': 'passed', 'copiedReviewedFiles': len(inputs), 'forbiddenReadOrEnumerationEvents': 0,
                      'runtimeSavesSentinelCopied': False, 'unlistedCredentialsCopied': False,
                      'symlinkInputRejectedBeforeRead': True, 'nestedOutputRejectedBeforeMkdir': True}, indent=2))
