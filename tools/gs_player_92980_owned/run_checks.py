#!/usr/bin/env python3
"""Exactly seven serial checks; bootstrap emits a runtime candidate, never a fixture."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import signal
import subprocess
import sys
import check_whitelist as whitelist

ROOT = whitelist.ROOT
CONFIGURATIONS = ('Debug', 'Release')
PROJECT = 'tests/GsFoundation.PlayerChild92980/GsFoundation.PlayerChild92980.Tests.csproj'
DLL = 'runtime/gs-foundation/player-92980-owned/bin/tests/{}/net8.0/GsFoundation.PlayerChild92980.Tests.dll'
GOLDEN = whitelist.EVIDENCE + '/original-result.json'
PROCESS_ENV = {'DOTNET_CLI_UI_LANGUAGE': 'en-US', 'DOTNET_CLI_TELEMETRY_OPTOUT': '1',
               'DOTNET_NOLOGO': '1', 'MSBUILDDISABLENODEREUSE': '1', 'PYTHONDONTWRITEBYTECODE': '1',
               'DOTNET_GCHeapHardLimit': '0x20000000', 'DOTNET_PROCESSOR_COUNT': '2',
               'DOTNET_CLI_USE_MSBUILD_SERVER': '0', 'UseSharedCompilation': 'false'}


def digest(data):
    return hashlib.sha256(data).hexdigest()


def sdk(parser):
    dotnet = os.environ.get('DOTNET')
    if (not dotnet or Path(dotnet).name not in {'dotnet', 'dotnet.exe'} or not Path(dotnet).is_absolute()
            or not Path(dotnet).is_file() or not os.access(dotnet, os.X_OK)):
        parser.error('DOTNET must name an existing absolute approved SDK host; no automatic SDK installation')
    return dotnet


def build_command(dotnet, configuration):
    return [dotnet, 'build', PROJECT, '-c', configuration, '-m:1',
            '--disable-build-servers', '-p:UseSharedCompilation=false',
            '-p:BuildInParallel=false', '-nodeReuse:false']


def build_counts(stdout, stderr):
    text = (stdout + b'\n' + stderr).decode(errors='replace')
    warnings = re.findall(r'^\s*(\d+) Warning\(s\)\s*$', text, re.M)
    errors = re.findall(r'^\s*(\d+) Error\(s\)\s*$', text, re.M)
    return dict(warningCounts=[int(x) for x in warnings], errorCounts=[int(x) for x in errors],
                buildSucceeded=text.count('Build succeeded.') == 1,
                cleanBuild=warnings == ['0'] and errors == ['0'] and
                text.count('Build succeeded.') == 1 and 'Build failed.' not in text)


def invoke(command, label, root, output, records, timeout, build=False):
    command = [str(x) for x in command]
    environment = dict(os.environ, **PROCESS_ENV)
    environment_error, timed_out = None, False
    try:
        process = subprocess.Popen(command, cwd=root, stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                                   env=environment, start_new_session=True)
        try:
            stdout, stderr = process.communicate(timeout=timeout)
            code = process.returncode
        except subprocess.TimeoutExpired:
            timed_out = True
            os.killpg(process.pid, signal.SIGKILL)
            stdout, stderr = process.communicate()
            code = process.returncode
    except OSError as error:
        code, stdout, stderr, environment_error = None, b'', str(error).encode(), str(error)
    for stream, contents in (('stdout', stdout), ('stderr', stderr)):
        (output / (label + '.' + stream + '.txt')).write_bytes(contents)
    tail = '\n'.join((stdout + stderr).decode(errors='replace').rstrip().splitlines()[-4:])
    record = dict(check=label, command=command, cwd=str(Path(root).resolve()),
        environmentOverrides=PROCESS_ENV, exit=code, timedOut=timed_out,
        environmentError=environment_error, stdoutBytes=len(stdout), stderrBytes=len(stderr),
        stdoutSha256=digest(stdout), stderrSha256=digest(stderr), tail=tail)
    if build:
        record.update(build_counts(stdout, stderr))
    records.append(record)
    (output / 'executions.json').write_text(json.dumps(records, indent=2) + '\n')
    print(label + ':\n' + tail, flush=True)
    return code, stdout, stderr, timed_out


def capture_inputs(root, published):
    dependencies = whitelist.verify_dependencies(root, published)
    paths = whitelist.source_inventory(root) | {row['path'] for row in dependencies}
    return whitelist.pin_inventory(root, paths)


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
    golden = whitelist.safe_path(ROOT, GOLDEN)
    old_golden = golden.read_bytes() if golden.exists() else None
    whitelist.require(args.bootstrap_new_golden == (old_golden is None),
                      'bootstrap requires absent fixture; normal run requires a reviewed fixture')
    preserved = capture_inputs(ROOT, args.published_root)
    output.mkdir(parents=True, exist_ok=False)
    (output / 'source-pins.json').write_text(json.dumps(preserved, indent=2) + '\n')
    baseline = whitelist.published_baseline(ROOT)
    elf = args.elf.resolve()
    environment = dict(dotnetHost=dotnet, dotnetHostSha256=whitelist.sha(dotnet),
        overrides=PROCESS_ENV, buildConfigurations=list(CONFIGURATIONS),
        serialBuilds=True, msbuildServers=False,
        elfInput=dict(path=str(elf), bytes=elf.stat().st_size, sha256=whitelist.sha(elf)),
        publishedBaseline=baseline)
    (output / 'execution-environment.json').write_text(json.dumps(environment, indent=2) + '\n')
    records, candidate, build_evidence = [], None, {}
    def run(command, label, build=False):
        code, stdout, stderr, timed_out = invoke(command, label, ROOT, output, records, args.timeout, build)
        if timed_out or code != 0:
            raise ValueError('timeout/environment/build/test failure: ' + label)
        if build:
            counts = build_counts(stdout, stderr)
            whitelist.require(counts['cleanBuild'], 'explicit successful build with 0 warnings/0 errors required: ' + label)
            build_evidence[label] = counts
        return stdout, stderr
    try:
        run([sys.executable, '-B', 'tools/gs_player_92980_owned/check_whitelist.py',
             '--dependencies-only', '--published-root', args.published_root.resolve()], 'published-inputs')
        stdout, _ = run([sys.executable, '-B', 'tools/gs_player_92980_contract/verify_elf.py',
                        '--elf', elf], 'published-static-proof')
        static = json.loads(stdout)
        whitelist.require(static['status'] == 'PASS' and static['negativeTests'] == 84,
                          'published exact 84 static negatives required')
        run([sys.executable, '-B', 'tools/gs_player_92980_owned/check_contract.py'], 'adapter-contract')
        for configuration in CONFIGURATIONS:
            run(build_command(dotnet, configuration), 'build-' + configuration, build=True)
            result = output / ('managed-' + configuration + '.json')
            run([dotnet, DLL.format(configuration), result], 'managed-' + configuration)
            actual = result.read_bytes()
            json.loads(actual)
            if candidate is None:
                candidate = actual
            whitelist.require(actual == candidate, 'exact Debug/Release JSON mismatch')
            if old_golden is not None:
                whitelist.require(actual == old_golden, 'exact reviewed JSON mismatch ' + configuration)
        for stream in ('stdout', 'stderr'):
            whitelist.require((output / ('managed-Debug.' + stream + '.txt')).read_bytes() ==
                              (output / ('managed-Release.' + stream + '.txt')).read_bytes(),
                              'full Debug/Release raw ' + stream + ' mismatch')
        if args.bootstrap_new_golden:
            (output / 'runtimecandidate-golden.json').write_bytes(candidate)
    finally:
        exact = capture_inputs(ROOT, args.published_root) == preserved
        fixture_unchanged = golden.read_bytes() == old_golden if old_golden is not None else not golden.exists()
        (output / 'preservation.json').write_text(json.dumps(dict(sourceAndDependencyBytesUnchanged=exact,
            canonicalFixtureUnchanged=fixture_unchanged, sharedProductionDeltaFiles=0), indent=2) + '\n')
        whitelist.require(exact and fixture_unchanged, 'source/evidence/dependencies or canonical fixture changed')
    whitelist.require(len(records) == 7, 'exact seven finite checks required')
    (output / 'receipt.json').write_text(json.dumps(dict(schemaVersion=1, checks=7,
        configurations=list(CONFIGURATIONS), newSuiteOnly=True, sharedProductionDeltaFiles=0,
        publishedStaticCommit=baseline['publishedCommit'],
        acceptedStaticDependencyPinsSha256=whitelist.BASELINE_SHA, publishedStaticNegatives=84,
        resultSha256=digest(candidate), canonicalFixtureWritten=False,
        runtimeCandidateOnly=args.bootstrap_new_golden, exactDebugReleaseJson=True,
        exactDebugReleaseStdout=True, exactDebugReleaseStderr=True, builds=build_evidence,
        sourceAndDependencyBytesUnchanged=True, dotnetHost=dotnet,
        dotnetHostSha256=whitelist.sha(dotnet), originalCodeExecuted=False), indent=2) + '\n')
    print('PASS: seven finite new-only checks; clean serial Debug/Release; exact JSON/stdout/stderr; input bytes preserved')


if __name__ == '__main__':
    main()
