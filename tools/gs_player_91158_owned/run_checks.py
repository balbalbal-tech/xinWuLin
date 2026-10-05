#!/usr/bin/env python3
"""Seven finite serial checks: inputs, static/adapter proof, and new Debug/Release only."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import check_whitelist as whitelist

ROOT = whitelist.ROOT
CONFIGURATIONS = ('Debug', 'Release')
PROJECT = 'tests/GsFoundation.PlayerChild91158/GsFoundation.PlayerChild91158.Tests.csproj'
DLL = 'runtime/gs-foundation/player-91158-owned/bin/tests/{}/net8.0/GsFoundation.PlayerChild91158.Tests.dll'
GOLDEN = whitelist.EVIDENCE + '/original-result.json'


def digest(data):
    return hashlib.sha256(data).hexdigest()


def sdk(parser):
    dotnet = os.environ.get('DOTNET')
    if (not dotnet or Path(dotnet).name not in {'dotnet', 'dotnet.exe'} or not Path(dotnet).is_absolute()
            or not Path(dotnet).is_file() or not os.access(dotnet, os.X_OK)):
        parser.error('DOTNET must name an existing absolute approved SDK host; no automatic SDK installation')
    return dotnet


def invoke(command, label, root, output, records, timeout):
    command = [str(x) for x in command]
    try:
        result = subprocess.run(command, cwd=root, capture_output=True, timeout=timeout)
        code, stdout, stderr, timed_out = result.returncode, result.stdout, result.stderr, False
    except subprocess.TimeoutExpired as error:
        code, stdout, stderr, timed_out = None, error.stdout or b'', error.stderr or b'', True
    for stream, contents in (('stdout', stdout), ('stderr', stderr)):
        (output / (label + '.' + stream + '.txt')).write_bytes(contents)
    tail = '\n'.join((stdout + stderr).decode(errors='replace').rstrip().splitlines()[-4:])
    records.append(dict(check=label, command=command, exit=code, timedOut=timed_out,
        stdoutSha256=digest(stdout), stderrSha256=digest(stderr), tail=tail))
    (output / 'executions.json').write_text(json.dumps(records, indent=2) + '\n')
    print(label + ':\n' + tail, flush=True)
    return code, stdout, stderr, timed_out


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', required=True, type=Path)
    parser.add_argument('--published-root', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    parser.add_argument('--bootstrap-new-golden', action='store_true')
    parser.add_argument('--timeout', type=int, default=240)
    args = parser.parse_args()
    dotnet = sdk(parser)
    if args.timeout <= 0:
        parser.error('--timeout must be positive')
    output = args.output.resolve()
    output.relative_to((ROOT / 'runtime').resolve())
    output.mkdir(parents=True, exist_ok=False)
    golden = ROOT / GOLDEN
    old_golden = golden.read_bytes() if golden.exists() else None
    if args.bootstrap_new_golden != (old_golden is None):
        raise ValueError('bootstrap requires absent golden; ordinary verification requires reviewed golden')
    preserved = {row['path']: row['sha256'] for row in whitelist.verify_dependencies(ROOT, args.published_root)}
    for scope in whitelist.SCOPES:
        for path in (ROOT / scope).rglob('*'):
            if path.is_file():
                relative = path.relative_to(ROOT).as_posix()
                preserved[relative] = whitelist.sha(whitelist.safe_path(ROOT, relative))
    records = []
    def run(command, label):
        code, stdout, stderr, timed_out = invoke(command, label, ROOT, output, records, args.timeout)
        if timed_out or code != 0:
            raise ValueError('timeout/environment/build/test failure: ' + label)
        return stdout, stderr
    try:
        run([sys.executable, '-B', 'tools/gs_player_91158_owned/check_whitelist.py',
             '--dependencies-only', '--published-root', args.published_root.resolve()], 'published-inputs')
        run([sys.executable, '-B', 'tools/gs_player_91158_contract/verify_elf.py',
             '--elf', args.elf.resolve()], 'published-static-proof')
        run([sys.executable, '-B', 'tools/gs_player_91158_owned/check_contract.py'], 'adapter-contract')
        for configuration in CONFIGURATIONS:
            run([dotnet, 'build', PROJECT, '-c', configuration, '-m:1'], 'build-' + configuration)
            result = output / ('managed-' + configuration + '.json')
            run([dotnet, DLL.format(configuration), result], 'managed-' + configuration)
            actual = result.read_bytes()
            json.loads(actual)
            if args.bootstrap_new_golden and configuration == 'Debug':
                with golden.open('xb') as stream:
                    stream.write(actual)
            if actual != golden.read_bytes():
                raise ValueError('exact reviewed JSON mismatch ' + configuration)
        for stream in ('stdout', 'stderr'):
            if (output / ('managed-Debug.' + stream + '.txt')).read_bytes() != (output / ('managed-Release.' + stream + '.txt')).read_bytes():
                raise ValueError('full Debug/Release raw ' + stream + ' mismatch')
    finally:
        for relative, expected in preserved.items():
            if whitelist.sha(whitelist.safe_path(ROOT, relative)) != expected:
                raise ValueError('source/evidence changed during validation: ' + relative)
        if old_golden is not None and golden.read_bytes() != old_golden:
            raise ValueError('reviewed golden modified')
    if len(records) != 7:
        raise ValueError('exact seven finite checks required')
    (output / 'receipt.json').write_text(json.dumps(dict(schemaVersion=1, checks=7,
        configurations=list(CONFIGURATIONS), newSuiteOnly=True, sharedProductionDeltaFiles=0,
        goldenSha256=whitelist.sha(golden), exactDebugReleaseJson=True,
        exactDebugReleaseStdout=True, exactDebugReleaseStderr=True,
        sourceAndDependencyBytesUnchanged=True, originalCodeExecuted=False), indent=2) + '\n')
    print('PASS: seven finite new-only checks; serial Debug/Release exact JSON/stdout/stderr; all input bytes preserved')


if __name__ == '__main__':
    main()
