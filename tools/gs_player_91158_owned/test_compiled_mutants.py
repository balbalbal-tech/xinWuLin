#!/usr/bin/env python3
"""Fourteen bounded compiled behavioral mutants; selector/self-test modes never run dotnet."""
import argparse
import json
from pathlib import Path
import re
import signal
import check_whitelist as whitelist
import prepare_isolated_validation
import run_checks

ROOT = whitelist.ROOT
SOURCE = 'server/GS/PlayerChild91158/Recovered_PlayerChild91158.cs'
MUTANTS = [
    ('replace actual typed Player reference with witnessed null',
     'member.ownerAt00 = Recovered_OwnerObservation<TOwner>.Known(player);',
     'member.ownerAt00 = Recovered_OwnerObservation<TOwner>.Known(null);'),
    ('wrong actual store history order', 'member.Wrote(1);', 'member.Wrote(2);'),
    ('write nonzero actual byte', 'member.byteAt0c = 0;', 'member.byteAt0c = 1;'),
    ('write nonzero actual dword', 'member.dwordAt08 = 0;', 'member.dwordAt08 = 1;'),
    ('expose dword before its source store',
     'writes.Count >= 3 ? dwordAt08 : null,', 'writes.Count >= 2 ? dwordAt08 : null,'),
    ('fabricate numeric owner pointer byte',
     'new(Recovered_Player91158ByteKind.OwnerReference, null, ownerAt00, offset)',
     'new(Recovered_Player91158ByteKind.OwnerReference, 0, ownerAt00, offset)'),
    ('fabricate knowledge outside thirteen proved bytes',
     'if (offset >= 13) return default;',
     'if (offset >= 13) return new(Recovered_Player91158ByteKind.Scalar, 0, default, null);'),
    ('omit completed source empty-path observation',
     'sourceEmptyPathCompleted = true;', 'sourceEmptyPathCompleted = false;'),
    ('drop actual reference before after-source boundary',
     'At(New_Player91158Point.AfterSourceCleanup, 0);',
     'ownerAt00 = default;\n        At(New_Player91158Point.AfterSourceCleanup, 0);'),
    ('dispose borrowed root during managed reference drop',
     'ownerAt00 = default;', 'if (ownerAt00.Value is IDisposable d) d.Dispose();\n        ownerAt00 = default;'),
    ('discard the same actual failed construction member',
     'new New_Player91158CleanupException<TOwner>(member, cleanup)',
     'new New_Player91158CleanupException<TOwner>(new Recovered_PlayerChild91158<TOwner>(), cleanup)'),
    ('omit actual managed owner reference drop', 'ownerAt00 = default;', '_ = ownerAt00;'),
    ('allow stale borrowed views after release',
     'if (stage != New_Player91158Stage.Live)', 'if (stage == New_Player91158Stage.Constructing)'),
    ('repeat already disposed cleanup',
     'if (stage == New_Player91158Stage.Disposed) return;',
     'if (stage == New_Player91158Stage.Disposed && cleanupAttempts < 0) return;')]


def selectors(root=ROOT):
    original = whitelist.safe_path(root, SOURCE).read_bytes()
    whitelist.require(len(MUTANTS) == 14 and len({row[0] for row in MUTANTS}) == 14,
                      'exact fourteen distinct bounded mutants required')
    for name, before, after in MUTANTS:
        whitelist.require(original.count(before.encode()) == 1 and before != after,
                          'unique original source selector required: ' + name)
    return original


def behavioral_failure(code, stdout, stderr, timed_out=False):
    text = (stdout + stderr).decode(errors='replace')
    environment_markers = ('outofmemory', 'out of memory', 'filenotfoundexception',
        'fileloadexception', 'badimageformatexception', 'dllnotfoundexception', 'typeloadexception',
        'failed to create coreclr', 'failed to load', 'hostfxr', 'hostpolicy', 'segmentation fault',
        'accessviolationexception', 'stackoverflowexception', 'process timed out', 'timeoutexpired')
    assertion = re.search(rb'^(?:Unhandled exception\. )?System\.Exception: FAIL: .+', stderr, re.M)
    assertion_abort = code == -signal.SIGABRT and re.search(
        rb'^Unhandled exception\. System\.Exception: FAIL: .+', stderr, re.M) is not None
    return (not timed_out and code is not None and code != 0 and
            (code > 0 or assertion_abort) and assertion is not None and
            not any(marker in text.lower() for marker in environment_markers))


def self_test():
    failure = b'Unhandled exception. System.Exception: FAIL: intentional assertion\n'
    whitelist.require(behavioral_failure(-signal.SIGABRT, b'', failure), 'assertion abort recognized')
    whitelist.require(behavioral_failure(1, b'', failure), 'assertion exit recognized')
    whitelist.require(behavioral_failure(1, b'', b'System.Exception: FAIL: explicit assertion\n'),
                      'ordinary explicit assertion exit recognized')
    for code, out, err, timeout in ((0, b'', failure, False), (None, b'', failure, True),
            (-signal.SIGKILL, b'', failure, False), (1, b'', b'error CS1002', False),
            (-signal.SIGABRT, b'', b'System.Exception: FAIL: earlier assertion\nUnhandled exception. InjectedFault: unmatched abort\n', False),
            (1, b'Out of memory', failure, False), (1, b'', failure + b'System.OutOfMemoryException', False),
            (1, b'', failure + b'System.FileNotFoundException', False)):
        whitelist.require(not behavioral_failure(code, out, err, timeout), 'nonbehavioral failure rejected')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check-selectors', action='store_true')
    parser.add_argument('--self-test', action='store_true')
    parser.add_argument('--published-root', type=Path)
    parser.add_argument('--output', type=Path)
    parser.add_argument('--timeout', type=int, default=240)
    args = parser.parse_args()
    original = selectors()
    if args.check_selectors or args.self_test:
        self_test()
        print('PASS: fourteen unique selectors; assertion classifier excludes environment/build/timeout failures; no managed execution')
        return
    if args.output is None or args.published_root is None or args.timeout <= 0:
        parser.error('--output, --published-root and a positive --timeout are required')
    dotnet = run_checks.sdk(parser)
    golden = (ROOT / run_checks.GOLDEN).read_bytes()
    output = args.output.resolve()
    output.relative_to((ROOT / 'runtime').resolve())
    output.mkdir(parents=True, exist_ok=False)
    tree = output / 'source'
    paths = prepare_isolated_validation.copy_verified(ROOT, tree, args.published_root)
    preserved = {path: whitelist.sha(whitelist.safe_path(ROOT, path)) for path in paths}
    executions, results = [], []
    def save():
        (output / 'results.json').write_text(json.dumps(results, indent=2) + '\n')
    def run(label):
        code, stdout, stderr, timed_out = run_checks.invoke(
            [dotnet, 'build', run_checks.PROJECT, '-c', 'Release', '-m:1'],
            label + '-build', tree, output, executions, args.timeout)
        if code != 0 or timed_out:
            raise ValueError('build/environment failure is not a behavioral rejection: ' + label)
        result = tree / ('runtime/gs-foundation/player-91158-owned/' + label + '-result.json')
        outcome = run_checks.invoke([dotnet, run_checks.DLL.format('Release'), result],
            label + '-test', tree, output, executions, args.timeout)
        return (*outcome, result)
    try:
        code, stdout, stderr, timed_out, result = run('baseline')
        if code != 0 or timed_out or not result.is_file() or result.read_bytes() != golden:
            raise ValueError('passing compiled baseline with exact reviewed JSON required')
        results.append(dict(name='baseline', buildExit=0, testExit=0, goldenMatch=True,
                            resultSha256=run_checks.digest(result.read_bytes())))
        save()
        for index, (name, before, after) in enumerate(MUTANTS, 1):
            (tree / SOURCE).write_bytes(original.replace(before.encode(), after.encode(), 1))
            code, stdout, stderr, timed_out, result = run(f'{index:02}')
            if not behavioral_failure(code, stdout, stderr, timed_out):
                raise ValueError('survived or nonbehavioral failure: ' + name)
            explicit = re.search(rb'^(?:Unhandled exception\. )?System\.Exception: FAIL: .+', stderr, re.M).group().decode()
            results.append(dict(name=name, buildExit=0, testExit=code, behavioralRejection=True, diagnostic=explicit))
            save()
            print('PASS mutant: ' + name, flush=True)
    finally:
        (tree / SOURCE).write_bytes(original)
        exact = all(whitelist.sha(whitelist.safe_path(root, path)) == expected
                    for root in (ROOT, tree) for path, expected in preserved.items())
        (output / 'preservation.json').write_text(json.dumps(dict(sourceRestoredByteExact=exact,
            allInputBytesPreserved=exact, originalSourceSha256=run_checks.digest(original),
            goldenSha256=run_checks.digest(golden)), indent=2) + '\n')
        whitelist.require(exact, 'original and copied source/evidence/dependency bytes must be preserved')
    whitelist.require(len(results) == 15 and len(executions) == 30,
                      'exact compiled baseline plus fourteen compiled assertion rejections required')
    print('PASS: baseline plus14 compiled explicit assertion rejects; no environmental kills; all original/copy input bytes preserved')


if __name__ == '__main__':
    main()
