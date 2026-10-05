#!/usr/bin/env python3
"""Finite serial new adapter and Attribute before/after checks; no PAK or native run."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import check_shared_delta as delta
import prepare_history

ROOT = delta.ROOT
COMPONENT = 'player-91130-owned'
CONFIGURATIONS = ('Debug', 'Release')
PROJECT = 'tests/GsFoundation.PlayerChild91130/GsFoundation.PlayerChild91130.Tests.csproj'
DLL = 'runtime/gs-foundation/player-91130-owned/bin/tests/{}/net8.0/GsFoundation.PlayerChild91130.Tests.dll'
GOLDEN = delta.EVIDENCE + '/original-result.json'
LEGACY_PROJECT = 'tests/GsFoundation.AttributeConstruction/GsFoundation.AttributeConstruction.Tests.csproj'
LEGACY_DLL = 'runtime/gs-foundation/attribute-construction/bin/tests/{}/net8.0/GsFoundation.AttributeConstruction.Tests.dll'


def digest(data):
    return hashlib.sha256(data).hexdigest()


def execute(command, label, root, output, records, timeout=240):
    command = [str(x) for x in command]
    timed_out = False
    try:
        result = subprocess.run(command, cwd=root, capture_output=True, timeout=timeout)
        stdout, stderr, code = result.stdout, result.stderr, result.returncode
    except subprocess.TimeoutExpired as error:
        stdout, stderr, code = error.stdout or b'', error.stderr or b'', None
        timed_out = True
    (output / (label + '.stdout.txt')).write_bytes(stdout)
    (output / (label + '.stderr.txt')).write_bytes(stderr)
    tail = '\n'.join((stdout + stderr).decode(errors='replace').rstrip().splitlines()[-4:])
    records.append(dict(check=label, command=command, exit=code, timedOut=timed_out,
        stdoutSha256=digest(stdout), stderrSha256=digest(stderr), tail=tail))
    (output / 'results.json').write_text(json.dumps(records, indent=2) + '\n')
    print(label + ':\n' + tail, flush=True)
    if timed_out or code != 0:
        raise ValueError('timeout/environment/build/test failure: ' + label)
    return stdout, stderr


def verify_regression_files(root, after):
    expected = prepare_history.expected_files(ROOT)
    if after:
        expected[delta.SHARED] = delta.AFTER
    for relative, expected_hash in expected.items():
        if delta.sha(delta.safe_path(root, relative)) != expected_hash:
            raise ValueError('immutable Attribute regression source/evidence ' + relative)
    return expected


def verify_before_receipt(path):
    path = Path(path).resolve()
    receipt = json.loads((path / 'baseline.json').read_text())
    expected = prepare_history.expected_files(ROOT)
    if receipt != dict(schemaVersion=1, exactBaselineFiles=16, checks=4,
            suites=['AttributeConstruction'], configurations=list(CONFIGURATIONS),
            sourceSha256=expected, sourceAndFixtureBytesUnchanged=True,
            crossConfigurationStdoutEqual=True, crossConfigurationStderrEqual=True):
        raise ValueError('exact16-file, four-check baseline receipt required')
    records = json.loads((path / 'results.json').read_text())
    labels = [prefix + configuration for configuration in CONFIGURATIONS for prefix in ('AttributeConstruction-build-', 'AttributeConstruction-')]
    if len(records) != 4 or [x['check'] for x in records] != labels:
        raise ValueError('before requires exact four successful checks')
    for record in records:
        if record['exit'] != 0 or record['timedOut']:
            raise ValueError('before check failed')
        for stream in ('stdout', 'stderr'):
            if digest((path / (record['check'] + '.' + stream + '.txt')).read_bytes()) != record[stream + 'Sha256']:
                raise ValueError('before raw log digest mismatch')
    return path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', type=Path)
    parser.add_argument('--before-results', type=Path)
    parser.add_argument('--output', type=Path)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument('--new-only', action='store_true')
    mode.add_argument('--legacy-only', action='store_true')
    parser.add_argument('--bootstrap-new-golden', action='store_true')
    parser.add_argument('--timeout', type=int, default=240)
    args = parser.parse_args()
    dotnet = os.environ.get('DOTNET')
    if not dotnet:
        parser.error('DOTNET must identify the separately approved managed SDK host')
    run_new, run_legacy = not args.legacy_only, not args.new_only
    if run_new and args.elf is None:
        parser.error('--elf required for new static proof')
    if run_legacy and args.before_results is None:
        parser.error('--before-results required for exact Attribute before/after stdout and stderr')
    if args.bootstrap_new_golden and not run_new:
        parser.error('--bootstrap-new-golden only applies to the new suite')
    if args.timeout <= 0:
        parser.error('--timeout must be positive')
    output = (args.output or ROOT / 'runtime/gs-foundation/player-91130-owned/checks').resolve()
    output.relative_to((ROOT / 'runtime').resolve())
    output.mkdir(parents=True, exist_ok=False)
    before = verify_before_receipt(args.before_results) if run_legacy else None
    preserved = verify_regression_files(ROOT, after=True)
    golden = ROOT / GOLDEN
    old_golden = golden.read_bytes() if golden.exists() else None
    if run_new and ((args.bootstrap_new_golden and old_golden is not None) or (not args.bootstrap_new_golden and old_golden is None)):
        raise ValueError('bootstrap requires an absent new golden; ordinary verification requires the reviewed golden')
    records = []
    def run(command, label):
        return execute(command, label, ROOT, output, records, args.timeout)
    try:
        if run_new:
            run([sys.executable, '-B', 'tools/gs_player_91130_contract/verify_elf.py', '--elf', args.elf.resolve()], 'published-static-proof')
            run([sys.executable, '-B', 'tools/gs_player_91130_owned/check_adapter_contract.py'], 'adapter-contract')
            run([sys.executable, '-B', 'tools/gs_player_91130_owned/check_shared_delta.py'], 'shared-delta')
            for configuration in CONFIGURATIONS:
                run([dotnet, 'build', PROJECT, '-c', configuration, '-m:1'], 'build-' + configuration)
                result = output / ('managed-' + configuration + '.json')
                run([dotnet, DLL.format(configuration), result], 'managed-' + configuration)
                actual = result.read_bytes()
                if args.bootstrap_new_golden and configuration == 'Debug':
                    with golden.open('xb') as stream:
                        stream.write(actual)
                if actual != golden.read_bytes():
                    raise ValueError('new exact JSON golden mismatch ' + configuration)
            for stream in ('stdout', 'stderr'):
                if (output / ('managed-Debug.' + stream + '.txt')).read_bytes() != (output / ('managed-Release.' + stream + '.txt')).read_bytes():
                    raise ValueError('new Debug/Release full raw ' + stream + ' mismatch')
        if run_legacy:
            for configuration in CONFIGURATIONS:
                run([dotnet, 'build', LEGACY_PROJECT, '-c', configuration, '-m:1'], 'AttributeConstruction-build-' + configuration)
                label = 'AttributeConstruction-' + configuration
                run([dotnet, LEGACY_DLL.format(configuration)], label)
                for stream in ('stdout', 'stderr'):
                    if (output / (label + '.' + stream + '.txt')).read_bytes() != (before / (label + '.' + stream + '.txt')).read_bytes():
                        raise ValueError('Attribute full before/after raw ' + stream + ' mismatch ' + configuration)
    finally:
        for relative, expected_hash in preserved.items():
            if delta.sha(delta.safe_path(ROOT, relative)) != expected_hash:
                raise ValueError('Attribute source/fixture was modified ' + relative)
        if old_golden is not None and golden.read_bytes() != old_golden:
            raise ValueError('existing new golden modified')
    expected_count = (7 if run_new else 0) + (4 if run_legacy else 0)
    if len(records) != expected_count:
        raise ValueError('finite check count mismatch')
    (output / 'receipt.json').write_text(json.dumps(dict(schemaVersion=1, checks=expected_count,
        newSuite=run_new, attributeRegression=run_legacy, configurations=list(CONFIGURATIONS),
        newGoldenSha256=delta.sha(golden) if run_new else None,
        exactAttributeBeforeAfterRawStreams=run_legacy, sourceAndFixtureBytesUnchanged=True), indent=2) + '\n')
    print(f'PASS: {expected_count} finite checks; serial Debug/Release; exact new JSON/raw output and requested Attribute before/after raw comparison')


if __name__ == '__main__':
    main()
