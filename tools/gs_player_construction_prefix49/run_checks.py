#!/usr/bin/env python3
"""Finite serial NEW49 Debug/Release checks; optionally compare only the six old prefix suites."""
import argparse
from contextlib import contextmanager
import fcntl
import hashlib
import json
import os
from pathlib import Path
import re
import signal
import subprocess
import sys
import check_shared_delta as delta
import check_whitelist as whitelist

ROOT = whitelist.ROOT
CONFIGURATIONS = ('Debug', 'Release')
LEGACY = [('PlayerConstructionPrefix', 'player-construction-prefix'),
          ('PlayerConstructionPrefix34', 'player-construction-prefix34'),
          ('PlayerConstructionPrefix37', 'player-construction-prefix37'),
          ('PlayerConstructionPrefix40', 'player-construction-prefix40'),
          ('PlayerConstructionPrefix43', 'player-construction-prefix43'),
          ('PlayerConstructionPrefix46', 'player-construction-prefix46')]
NEW = ('PlayerConstructionPrefix49', 'player-construction-prefix49')
PROJECT = 'tests/GsFoundation.PlayerConstructionPrefix49/GsFoundation.PlayerConstructionPrefix49.Tests.csproj'
DLL = 'runtime/gs-foundation/player-construction-prefix49/bin/tests/{}/net8.0/GsFoundation.PlayerConstructionPrefix49.Tests.dll'
GOLDEN = whitelist.EVIDENCE + '/original-result.json'
ORACLE = 'docs/gs-foundation/momentum-specified/evidence/original-result.json'


def digest(raw):
    return hashlib.sha256(raw).hexdigest()


sha = digest


def sdk(parser):
    host = os.environ.get('DOTNET')
    if not host or not Path(host).is_absolute() or Path(host).name not in {'dotnet', 'dotnet.exe'} or not Path(host).is_file() or not os.access(host, os.X_OK):
        parser.error('DOTNET must identify an existing absolute approved managed SDK host; no installation or host discovery')
    return host


@contextmanager
def managed_window():
    directory = ROOT / 'runtime'
    directory.mkdir(exist_ok=True)
    with (directory / 'managed-window49.lock').open('a') as lock:
        try:
            fcntl.flock(lock, fcntl.LOCK_EX | fcntl.LOCK_NB)
        except BlockingIOError as error:
            raise ValueError('another NEW49 managed validation window is already active') from error
        try:
            yield
        finally:
            fcntl.flock(lock, fcntl.LOCK_UN)


def invoke(command, label, root, output, records, timeout=240):
    command = [str(value) for value in command]
    environment = dict(os.environ, DOTNET_CLI_UI_LANGUAGE='en', DOTNET_NOLOGO='1')
    process = subprocess.Popen(command, cwd=root, stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                               env=environment, start_new_session=True)
    try:
        stdout, stderr = process.communicate(timeout=timeout)
        code, timed_out = process.returncode, False
    except subprocess.TimeoutExpired:
        # End this build's child processes before releasing the serial managed window.
        try:
            os.killpg(process.pid, signal.SIGKILL)
        except ProcessLookupError:
            pass
        stdout, stderr = process.communicate()
        code, timed_out = None, True
    for stream, raw in (('stdout', stdout), ('stderr', stderr)):
        (output / (label + '.' + stream + '.txt')).write_bytes(raw)
    tail = '\n'.join((stdout + stderr).decode(errors='replace').rstrip().splitlines()[-4:])
    records.append(dict(check=label, command=command, exit=code, timedOut=timed_out,
        stdoutSha256=digest(stdout), stderrSha256=digest(stderr), tail=tail))
    (output / 'executions.json').write_text(json.dumps(records, indent=2) + '\n')
    print(label + ':\n' + tail, flush=True)
    return code, stdout, stderr, timed_out


def require_success(outcome, label, build=False):
    code, stdout, stderr, timed_out = outcome
    delta.require(code == 0 and not timed_out, 'timeout/environment/build/test failure: ' + label)
    if build:
        raw = stdout + stderr
        delta.require(re.search(rb'^\s*0 Warning\(s\)\s*$', raw, re.M) is not None and
                      re.search(rb'^\s*0 Error\(s\)\s*$', raw, re.M) is not None,
                      'build must explicitly report zero warnings and zero errors: ' + label)
    return stdout, stderr


def build_command(dotnet, suite, configuration):
    name, _ = suite
    return [dotnet, 'build', f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj',
            '-c', configuration, '-m:1', '-p:UseSharedCompilation=false', '-nodeReuse:false']


def test_command(dotnet, suite, configuration, root, settings, result):
    name, component = suite
    binary = f'runtime/gs-foundation/{component}/bin/tests/{configuration}/net8.0/GsFoundation.{name}.Tests.dll'
    # Each old Program.cs was inspected: old33/34/37/40/43/46 all accept exactly
    # settings PAK, specified-momentum oracle, result JSON. NEW49 accepts only two.
    if suite == NEW:
        return [dotnet, binary, settings, result]
    delta.require(suite in LEGACY, 'only six explicit historical prefix suites may execute')
    return [dotnet, binary, settings, Path(root) / ORACLE, result]


def golden_path(root, suite):
    return Path(root) / f'docs/gs-foundation/{suite[1]}/evidence/original-result.json'


def capture_inputs(root=ROOT):
    root = Path(root)
    rows = whitelist.verify_dependencies(root)
    paths = {row['path'] for row in rows} | set(delta.BEFORE)
    for scope in whitelist.SCOPES:
        for path in delta.safe_path(root, scope).rglob('*'):
            if path.is_file():
                relative = path.relative_to(root).as_posix()
                whitelist.source_only(relative)
                paths.add(relative)
    return {relative: delta.sha(delta.safe_path(root, relative)) for relative in paths}


def require_preserved(root, preserved):
    for relative, expected in preserved.items():
        delta.require(delta.sha(delta.safe_path(root, relative)) == expected, 'input modified during validation ' + relative)


def compare_before(output, before, root=ROOT):
    receipt = json.loads((before / 'baseline.json').read_bytes())
    delta.require(receipt.get('baseCommit') == delta.BASE and receipt.get('exactBaselineFiles') == 742 and
                  receipt.get('checks') == 24 and receipt.get('suites') == [suite[0] for suite in LEGACY] and
                  receipt.get('configurations') == list(CONFIGURATIONS) and receipt.get('goldenFixturesUnchanged') is True,
                  'completed exact742 baseline receipt required')
    executions = json.loads((before / 'executions.json').read_bytes())
    delta.require(len(executions) == 24 and all(row['exit'] == 0 and row['timedOut'] is False for row in executions),
                  'complete successful baseline raw execution records required')
    rows = []
    for configuration in CONFIGURATIONS:
        for suite in LEGACY:
            label = suite[0] + '-' + configuration
            row = dict(suite=suite[0], configuration=configuration)
            for extension, field in (('.stdout.txt', 'managedStdout'), ('.stderr.txt', 'managedStderr'), ('.json', 'resultJson')):
                old, current = (before / (label + extension)).read_bytes(), (output / (label + extension)).read_bytes()
                delta.require(old == current, f'exact baseline/current {field} mismatch: {label}')
                row[field + 'Equal'] = True
                row[field + 'Sha256'] = digest(current)
                if field == 'managedStdout':
                    row['commonExactManagedStdout'] = current.decode()
            delta.require((output / (label + '.json')).read_bytes() == golden_path(root, suite).read_bytes(),
                          'historical golden mismatch ' + label)
            rows.append(row)
    (output / 'before-current-comparison.json').write_text(json.dumps(dict(schemaVersion=1,
        baselineCommit=delta.BASE, exactBaselineFiles=742, historicalPrefixSuitesOnly=True,
        old33TestUnchanged=True, oldTestPhysicalChangedLines={'34': 1, '37': 1, '40': 2, '43': 2, '46': 4},
        allOtherOldTestLinesByteIdentical=True, notClaimingWholeMigratedTestArtifactsUnchanged=True,
        comparisons=rows), indent=2) + '\n')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--settings', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    parser.add_argument('--published-root', type=Path)
    parser.add_argument('--elf', type=Path, help='also run main-owned NEW49 static verifier, including bounded negatives')
    parser.add_argument('--before-results', type=Path)
    parser.add_argument('--bootstrap-new-golden', action='store_true', help='write only runtime/candidate-golden.json; never modify reviewed evidence')
    parser.add_argument('--timeout', type=int, default=240)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument('--new-only', action='store_true', help='default')
    mode.add_argument('--include-legacy', action='store_true', help='also compare all six fixed historical prefix suites')
    mode.add_argument('--legacy-only', action='store_true')
    args = parser.parse_args()
    dotnet = sdk(parser)
    delta.require(args.timeout > 0 and args.settings.is_file(), 'positive timeout and actual settings PAK required')
    output = args.output.resolve()
    output.relative_to((ROOT / 'runtime').resolve())
    legacy = args.include_legacy or args.legacy_only
    if legacy:
        delta.require(args.before_results is not None and (args.before_results / 'baseline.json').is_file(),
                      'complete --before-results required for exact old-suite comparison')
    suites = LEGACY if args.legacy_only else LEGACY + [NEW] if args.include_legacy else [NEW]
    old_new_golden = golden_path(ROOT, NEW).read_bytes() if golden_path(ROOT, NEW).exists() else None
    delta.require(not args.bootstrap_new_golden or (not args.legacy_only and old_new_golden is None),
                  'bootstrap requires absent NEW49 golden and a NEW49 run')
    goldens = {suite: golden_path(ROOT, suite).read_bytes() for suite in suites if golden_path(ROOT, suite).is_file()}
    delta.require(all(suite in goldens or suite == NEW and args.bootstrap_new_golden for suite in suites), 'reviewed suite golden required')
    whitelist.verify_dependencies(ROOT, args.published_root)
    delta.verify(ROOT)
    preserved = capture_inputs()
    output.mkdir(parents=True, exist_ok=False)
    records = []
    def run(command, label, build=False):
        return require_success(invoke(command, label, ROOT, output, records, args.timeout), label, build)
    try:
        with managed_window():
            if args.elf is not None and not args.legacy_only:
                run([sys.executable, '-B', 'tools/gs_player_construction_prefix49/verify_elf.py',
                     '--elf', args.elf.resolve(), '--negative'], 'static-and-negatives')
            for configuration in CONFIGURATIONS:
                for suite in suites:
                    label = suite[0] + '-' + configuration
                    run(build_command(dotnet, suite, configuration), suite[0] + '-build-' + configuration, True)
                    result = output / (label + '.json')
                    run(test_command(dotnet, suite, configuration, ROOT, args.settings.resolve(), result), label)
                    actual = result.read_bytes()
                    json.loads(actual)
                    if suite == NEW and args.bootstrap_new_golden and configuration == 'Debug':
                        goldens[suite] = actual
                        (output / 'candidate-golden.json').write_bytes(actual)
                    delta.require(actual == goldens[suite], 'exact golden JSON mismatch ' + label)
            for suite in suites:
                for stream in ('stdout', 'stderr'):
                    delta.require((output / (suite[0] + '-Debug.' + stream + '.txt')).read_bytes() ==
                                  (output / (suite[0] + '-Release.' + stream + '.txt')).read_bytes(),
                                  'exact Debug/Release raw stream mismatch ' + suite[0] + '/' + stream)
            if legacy:
                compare_before(output, args.before_results.resolve())
    finally:
        require_preserved(ROOT, preserved)
    expected = len(suites) * 4 + (1 if args.elf is not None and not args.legacy_only else 0)
    delta.require(len(records) == expected, 'finite exact execution count')
    (output / 'receipt.json').write_text(json.dumps(dict(schemaVersion=1, baseCommit=delta.BASE, checks=expected,
        suites=[suite[0] for suite in suites], configurations=list(CONFIGURATIONS), exactDebugReleaseJson=True,
        exactDebugReleaseStdout=True, exactDebugReleaseStderr=True, exactBaselineComparison=legacy,
        reviewedGoldenChanged=False, candidateGoldenOnly=args.bootstrap_new_golden, sourceInputsPreserved=True,
        noHistoricalComponentMatrix=True, originalGsExecuted=False), indent=2) + '\n')
    print(f'PASS: {expected} finite serial checks; exact Debug/Release JSON/stdout/stderr; input bytes unchanged')


if __name__ == '__main__':
    main()
