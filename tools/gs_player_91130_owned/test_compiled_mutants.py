#!/usr/bin/env python3
"""Fourteen bounded compiled behavioral mutants; selector mode never runs dotnet."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import signal
import subprocess
import check_whitelist as whitelist
import prepare_isolated_validation
import run_checks

ROOT = whitelist.ROOT
SOURCE = 'server/GS/PlayerChild91130/Recovered_PlayerChild91130.cs'
GUARD = 'if (rangeEnd is not null || rangeBegin is not null || capacity is not null || differenceBegin is not null ||\n                current00 is not null || current08 is not null || current10 is not null)'
MUTANTS = [
    ('wrong fixed header identity',
     'owner.header = Recovered_FreshVectorHeader.Recovered_ConstructAt4f6aee();',
     'owner.header = Recovered_FreshVectorHeader.Recovered_ConstructAt4f3bee();'),
    ('replace returned held header',
     'owner.At(New_Player91130Point.AfterHeaderConstruction, 0);',
     'owner.At(New_Player91130Point.AfterHeaderConstruction, 0);\n            owner.header = Recovered_FreshVectorHeader.Recovered_ConstructAt4f6aee();'),
    ('omit first actual cleanup read',
     'object? rangeEnd = RecordRead(0, actual.PointerAt08);',
     'object? rangeEnd = actual.PointerAt08;'),
    ('cache earlier begin for final cleanup read',
     'object? releaseBegin = RecordRead(4, actual.PointerAt00);',
     'object? releaseBegin = RecordRead(4, rangeBegin);'),
    ('branch on earlier begin rather than last begin',
     'bool nullBranchTaken = releaseBegin is null;',
     'bool nullBranchTaken = rangeBegin is null;'),
    ('fabricate zero capacity outside proved fresh operands',
     'sourceCapacityCount = capacity is null && differenceBegin is null ? 0 : null;',
     'sourceCapacityCount = 0;'),
    ('mislabel NEW domain refusal as original native edge',
     'refusal = New_Player91130Refusal.NewFreshDomain;',
     'refusal = New_Player91130Refusal.UnrecoveredNonNullRelease;\n                unrecoveredCallSite = 0x4f6e77; unrecoveredCallTarget = 0x4fa3ec;'),
    ('skip NEW fresh-domain guard', GUARD,
     'if (cleanupAttempts < 0 && (rangeEnd is not null || rangeBegin is not null || capacity is not null || differenceBegin is not null ||\n                current00 is not null || current08 is not null || current10 is not null))'),
    ('drop held header before fault edge',
     'At(New_Player91130Point.BeforeManagedDrop, 0);',
     'header = null;\n            At(New_Player91130Point.BeforeManagedDrop, 0);'),
    ('discard actual failed construction owner',
     'new New_Player91130CleanupException(owner, cleanup)',
     'new New_Player91130CleanupException(new Recovered_PlayerChild91130(), cleanup)'),
    ('erase retained construction source history',
     'reads.Clear(); sourceNullBranch = null; sourceCapacityCount = null;',
     'writes.Clear(); reads.Clear(); sourceNullBranch = null; sourceCapacityCount = null;'),
    ('allow stale borrowed views after disposal',
     'if (stage != New_Player91130Stage.Live)',
     'if (stage == New_Player91130Stage.Constructing)'),
    ('repeat cleanup after disposed',
     'if (stage == New_Player91130Stage.Disposed) return;',
     'if (stage == New_Player91130Stage.Disposed && cleanupAttempts < 0) return;'),
    ('fabricate current capacity instead of actual guard read',
     'object? current10 = actual.PointerAt10; newGuardReadCount++;',
     'object? current10 = null; newGuardReadCount++;')]


def selectors(root=ROOT):
    original = (Path(root) / SOURCE).read_bytes()
    if len(MUTANTS) != 14 or len({x[0] for x in MUTANTS}) != 14:
        raise ValueError('exact fourteen distinct bounded mutants required')
    for name, before, after in MUTANTS:
        if original.count(before.encode()) != 1 or before == after:
            raise ValueError('unique source selector required: ' + name)
    return original


def behavioral_failure(stderr):
    text = stderr.decode(errors='replace') if isinstance(stderr, bytes) else stderr
    environment_markers = (
        'OutOfMemoryException', 'out of memory', 'Out of memory', 'FileNotFoundException',
        'FileLoadException', 'BadImageFormatException', 'DllNotFoundException', 'TypeLoadException',
        'Failed to create CoreCLR', 'Failed to load', 'hostfxr', 'hostpolicy',
        'Segmentation fault', 'AccessViolationException', 'StackOverflowException',
        'Process timed out', 'TimeoutExpired')
    if any(marker in text for marker in environment_markers):
        return False
    return re.search(r'^(?:Unhandled exception\. )?System\.Exception: FAIL: .+', text, re.M) is not None


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check-selectors', action='store_true')
    parser.add_argument('--published-root', type=Path)
    parser.add_argument('--proof-root', type=Path)
    parser.add_argument('--output', type=Path)
    parser.add_argument('--timeout', type=int, default=240)
    args = parser.parse_args()
    original = selectors()
    if args.check_selectors:
        print('PASS: fourteen unique source-only behavioral mutant selectors; no managed execution')
        return
    if args.output is None or args.published_root is None:
        parser.error('--output and --published-root required for compiled mutants')
    dotnet = os.environ.get('DOTNET')
    if not dotnet:
        parser.error('DOTNET must identify the separately approved managed SDK host')
    if args.timeout <= 0:
        parser.error('--timeout must be positive')
    golden = (ROOT / run_checks.GOLDEN).read_bytes()
    output = args.output.resolve()
    output.relative_to((ROOT / 'runtime').resolve())
    output.mkdir(parents=True, exist_ok=False)
    tree = output / 'source'
    prepare_isolated_validation.copy_verified(ROOT, tree, args.published_root, args.proof_root)
    if (tree / SOURCE).read_bytes() != original or (tree / run_checks.GOLDEN).read_bytes() != golden:
        raise ValueError('copied source/golden must match exact reviewed bytes')
    records = []
    executions = []
    def save():
        (output / 'results.json').write_text(json.dumps(records, indent=2) + '\n')
        (output / 'executions.json').write_text(json.dumps(executions, indent=2) + '\n')
    def invoke(command, label):
        timed_out = False
        try:
            result = subprocess.run([str(x) for x in command], cwd=tree, capture_output=True, timeout=args.timeout)
            code, stdout, stderr = result.returncode, result.stdout, result.stderr
        except subprocess.TimeoutExpired as error:
            code, stdout, stderr = None, error.stdout or b'', error.stderr or b''
            timed_out = True
        (output / (label + '.stdout.txt')).write_bytes(stdout)
        (output / (label + '.stderr.txt')).write_bytes(stderr)
        executions.append(dict(check=label, exit=code, timedOut=timed_out,
            stdoutSha256=hashlib.sha256(stdout).hexdigest(), stderrSha256=hashlib.sha256(stderr).hexdigest()))
        save()
        if timed_out:
            raise ValueError('timeout is not a behavioral kill: ' + label)
        return code, stdout, stderr
    def run(label):
        code, stdout, stderr = invoke([dotnet, 'build', run_checks.PROJECT, '-c', 'Release', '-m:1'], label + '-build')
        if code != 0:
            raise ValueError('compile/environment failure is not a behavioral kill: ' + label + '\n' + (stdout + stderr).decode(errors='replace')[-1600:])
        result = tree / 'runtime/gs-foundation/player-91130-owned' / (label + '-result.json')
        code, stdout, stderr = invoke([dotnet, run_checks.DLL.format('Release'), result], label + '-test')
        return code, stdout, stderr, result
    try:
        code, stdout, stderr, result = run('baseline')
        if code != 0 or not result.is_file() or result.read_bytes() != golden:
            raise ValueError('passing compiled baseline with exact reviewed JSON required')
        records.append(dict(name='baseline', buildExit=0, testExit=0, goldenMatch=True,
            resultSha256=hashlib.sha256(result.read_bytes()).hexdigest(), diagnostic=stdout.decode(errors='replace').strip()))
        save()
        for index, (name, before, after) in enumerate(MUTANTS, 1):
            (tree / SOURCE).write_bytes(original.replace(before.encode(), after.encode(), 1))
            code, stdout, stderr, result = run(f'{index:02}')
            assertion_abort = code == -signal.SIGABRT and re.search(rb'^Unhandled exception\. System\.Exception: FAIL: ', stderr, re.M) is not None
            if code is None or code == 0 or (code < 0 and not assertion_abort) or not behavioral_failure(stderr):
                raise ValueError('survived or nonbehavioral failure: ' + name + '\n' + stderr.decode(errors='replace')[-2000:])
            explicit = next(line for line in stderr.decode(errors='replace').splitlines()
                if re.match(r'^(?:Unhandled exception\. )?System\.Exception: FAIL: ', line))
            records.append(dict(name=name, buildExit=0, testExit=code, behavioralRejection=True, diagnostic=explicit))
            save()
            print('PASS mutant: ' + name, flush=True)
    finally:
        (tree / SOURCE).write_bytes(original)
        preserved = ((tree / SOURCE).read_bytes() == original and (ROOT / SOURCE).read_bytes() == original
            and (ROOT / run_checks.GOLDEN).read_bytes() == golden and (tree / run_checks.GOLDEN).read_bytes() == golden)
        (output / 'preservation.json').write_text(json.dumps(dict(sourceRestoredByteExact=preserved,
            originalSourceSha256=hashlib.sha256(original).hexdigest(), goldenSha256=hashlib.sha256(golden).hexdigest()), indent=2) + '\n')
        if not preserved:
            raise ValueError('byte-exact source restoration and original/copied golden preservation required')
    if len(records) != 15 or len(executions) != 30:
        raise ValueError('exact compiled baseline plus fourteen compiled behavioral rejections required')
    print('PASS: baseline plus14 compiled explicit assertion rejects; no environment failure counted; source restored and golden preserved')


if __name__ == '__main__':
    main()
