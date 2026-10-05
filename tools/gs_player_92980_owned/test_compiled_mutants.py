#!/usr/bin/env python3
"""A clean compiled baseline plus exactly six intended assertion rejections."""
import argparse
import json
from pathlib import Path
import signal
import check_whitelist as whitelist
import prepare_isolated_validation
import run_checks

ROOT = whitelist.ROOT
MEMBER = 'server/GS/PlayerChild92980/Recovered_PlayerChild92980.cs'
# Each entry has one exact source replacement and one exact intended FAIL label.
MUTANTS = [
    ('first-zero-store', MEMBER, 'member.dwordAt00 = 0;', 'member.dwordAt00 = 1;',
     'prefix-actual-dword-00'),
    ('third-allones-store', MEMBER, 'member.dwordAt08 = uint.MaxValue;', 'member.dwordAt08 = 0;',
     'prefix-actual-dword-08'),
    ('last-two-store-order', MEMBER,
     '            member.At(New_Player92980Point.BeforeSourceWrite, 1);\n'
     '            member.dwordAt04 = 0;\n'
     '            member.Wrote(1);\n'
     '            member.At(New_Player92980Point.BeforeSourceWrite, 2);\n'
     '            member.dwordAt08 = uint.MaxValue;\n'
     '            member.Wrote(2);',
     '            member.At(New_Player92980Point.BeforeSourceWrite, 2);\n'
     '            member.dwordAt08 = uint.MaxValue;\n'
     '            member.Wrote(2);\n'
     '            member.At(New_Player92980Point.BeforeSourceWrite, 1);\n'
     '            member.dwordAt04 = 0;\n'
     '            member.Wrote(1);',
     'constructor-hook-order'),
    ('cleanup-clears-actual-dword', MEMBER,
     '        Recovered_EmptyCleanupAtC713c2();',
     '        dwordAt08 = 0;\n        Recovered_EmptyCleanupAtC713c2();',
     'cleanup-preserves-actual-dwords'),
    ('stale-view-rejection', MEMBER,
     'public Recovered_Player92980Fields CopyFields() => member.CopyFields();',
     'public Recovered_Player92980Fields CopyFields() => member.New_TestFields;',
     'stale-view-rejected-at-cleanup-start'),
    ('retained-rollback-member', MEMBER, 'new New_Player92980CleanupException(member, cleanup)',
     'new New_Player92980CleanupException(new Recovered_PlayerChild92980(), cleanup)',
     'retained-same-actual-member')]


def selectors(root=ROOT):
    originals = {path: whitelist.safe_path(root, path).read_bytes() for path in {MEMBER}}
    whitelist.require(len(MUTANTS) == 6 and len({row[0] for row in MUTANTS}) == 6,
                      'exact six distinct bounded mutants required')
    for name, path, before, after, expected in MUTANTS:
        whitelist.require(originals[path].count(before.encode()) == 1 and before != after and expected,
                          'unique original source selector and explicit assertion required: ' + name)
    return originals


def behavioral_failure(code, stdout, stderr, expected, timed_out=False):
    """Reject every outcome except one intended assertion and its stack frames."""
    try:
        output = stdout.decode('utf-8')
        error = stderr.decode('utf-8')
    except UnicodeDecodeError:
        return False
    text = (output + error).lower()
    environment_markers = ('outofmemory', 'out of memory', 'filenotfoundexception',
        'fileloadexception', 'badimageformatexception', 'dllnotfoundexception', 'typeloadexception',
        'failed to create coreclr', 'failed to load', 'hostfxr', 'hostpolicy', 'segmentation fault',
        'accessviolationexception', 'stackoverflowexception', 'process timed out', 'timeoutexpired',
        'error cs', 'build failed', 'injectedfault:')
    lines = error.splitlines()
    plain = 'System.Exception: FAIL: ' + expected
    unhandled = 'Unhandled exception. ' + plain
    return (not timed_out and code in (1, -signal.SIGABRT) and len(lines) >= 1 and
            lines[0] in (plain, unhandled) and
            (code != -signal.SIGABRT or lines[0] == unhandled) and
            all(not line.strip() or line.startswith('   at ') for line in lines[1:]) and
            text.count('fail: ') == 1 and 'exception' not in output.lower() and
            not any(marker in text for marker in environment_markers))


def self_test():
    expected = 'intended assertion'
    failure = b'Unhandled exception. System.Exception: FAIL: intended assertion\n'
    whitelist.require(behavioral_failure(-signal.SIGABRT, b'', failure, expected), 'intended assertion abort recognized')
    whitelist.require(behavioral_failure(1, b'', failure, expected), 'intended assertion exit recognized')
    whitelist.require(behavioral_failure(1, b'', b'System.Exception: FAIL: intended assertion\n', expected),
                      'ordinary intended assertion recognized')
    whitelist.require(behavioral_failure(-signal.SIGABRT, b'',
        failure + b'   at Program.Check(Boolean condition, String label)\n   at Program.Main(String[] args)\n',
        expected), 'intended assertion with ordinary stack frames recognized')
    for code, out, err, timeout in ((0, b'', failure, False), (None, b'', failure, True),
            (-signal.SIGKILL, b'', failure, False), (1, b'', b'error CS1002', False),
            (1, b'', failure.replace(b'intended', b'unrelated'), False),
            (-signal.SIGABRT, b'', b'System.Exception: FAIL: intended assertion\n', False),
            (-signal.SIGABRT, b'', failure + b'Unhandled exception. InjectedFault: unrelated\n', False),
            (1, b'Out of memory', failure, False), (1, b'', failure + b'System.OutOfMemoryException', False),
            (1, b'', failure + b'System.FileNotFoundException', False), (1, b'', failure + failure, False),
            (1, b'', failure + b'System.InvalidOperationException: unrelated\n', False),
            (1, b'Unhandled exception. System.Exception: unrelated\n', failure, False),
            (1, b'FAIL: unrelated\n', failure, False), (1, b'', failure + b'\xff', False),
            (1, b'', failure, True)):
        whitelist.require(not behavioral_failure(code, out, err, expected, timeout),
                          'unrelated/environment/build/timeout rejection cannot count as behavioral kill')
    clean = b'Build succeeded.\n    0 Warning(s)\n    0 Error(s)\n'
    whitelist.require(run_checks.build_counts(clean, b'')['cleanBuild'], 'explicit 0/0 build accepted')
    for stream in (b'', clean.replace(b'0 Warning', b'1 Warning'), clean.replace(b'0 Error', b'1 Error'),
                   clean.replace(b'Build succeeded.', b'Build failed.'), clean + clean,
                   clean + b'Build failed.\n', clean + b'Build succeeded.\n'):
        whitelist.require(not run_checks.build_counts(stream, b'')['cleanBuild'], 'missing/unclean build summary rejected')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check-selectors', action='store_true')
    parser.add_argument('--self-test', action='store_true')
    parser.add_argument('--published-root', type=Path)
    parser.add_argument('--output', type=Path)
    parser.add_argument('--timeout', type=int, default=240)
    args = parser.parse_args()
    originals = selectors()
    if args.check_selectors or args.self_test:
        self_test()
        print('PASS: six unique selectors; exact intended-assertion classifier; strict 0/0 build summaries; no managed execution')
        return
    if args.output is None or args.published_root is None or args.timeout <= 0:
        parser.error('--output, --published-root and a positive --timeout are required')
    dotnet = run_checks.sdk(parser)
    golden = whitelist.safe_path(ROOT, run_checks.GOLDEN).read_bytes()
    output = args.output.resolve()
    output.relative_to((ROOT / 'runtime').resolve())
    output.mkdir(parents=True, exist_ok=False)
    tree = output / 'source'
    paths = prepare_isolated_validation.copy_verified(ROOT, tree, args.published_root)
    preserved = whitelist.pin_inventory(ROOT, paths)
    (output / 'source-pins.json').write_text(json.dumps(preserved, indent=2) + '\n')
    baseline = whitelist.published_baseline(ROOT)
    (output / 'execution-environment.json').write_text(json.dumps(dict(dotnetHost=dotnet,
        dotnetHostSha256=whitelist.sha(dotnet), overrides=run_checks.PROCESS_ENV,
        buildConfigurations=['Release'], serialBuilds=True, msbuildServers=False,
        publishedBaseline=baseline), indent=2) + '\n')
    executions, results = [], []
    def save():
        (output / 'results.json').write_text(json.dumps(results, indent=2) + '\n')
    def run(label):
        code, stdout, stderr, timed_out = run_checks.invoke(run_checks.build_command(dotnet, 'Release'),
            label + '-build', tree, output, executions, args.timeout, build=True)
        counts = run_checks.build_counts(stdout, stderr)
        if code != 0 or timed_out or not counts['cleanBuild']:
            raise ValueError('clean build 0 warnings/0 errors required; build/environment failure is not a kill: ' + label)
        result = tree / ('runtime/gs-foundation/player-92980-owned/' + label + '-result.json')
        outcome = run_checks.invoke([dotnet, run_checks.DLL.format('Release'), result],
            label + '-test', tree, output, executions, args.timeout)
        return (*outcome, result, counts)
    try:
        code, stdout, stderr, timed_out, result, counts = run('baseline')
        whitelist.require(code == 0 and not timed_out and result.is_file() and result.read_bytes() == golden,
                          'passing compiled baseline with exact reviewed JSON required before any mutation')
        results.append(dict(name='baseline', buildExit=0, testExit=0, build=counts, goldenMatch=True,
                            resultSha256=run_checks.digest(result.read_bytes())))
        save()
        for index, (name, path, before, after, expected) in enumerate(MUTANTS, 1):
            original = originals[path]
            mutation = original.replace(before.encode(), after.encode(), 1)
            target = whitelist.safe_path(tree, path)
            whitelist.require(whitelist.pin_inventory(tree, paths) == preserved, 'copied inputs changed before ' + name)
            target.write_bytes(mutation)
            try:
                code, stdout, stderr, timed_out, result, counts = run(f'{index:02}-{name}')
                whitelist.require(behavioral_failure(code, stdout, stderr, expected, timed_out),
                                  'survived, unrelated assertion, or nonbehavioral failure: ' + name)
                current = whitelist.pin_inventory(tree, paths)
                expected_pins = dict(preserved)
                expected_pins[path] = dict(bytes=len(mutation), sha256=run_checks.digest(mutation))
                whitelist.require(current == expected_pins, 'unexpected copied source/dependency/test change: ' + name)
                results.append(dict(name=name, path=path, sourceSha256=run_checks.digest(original),
                    mutatedSourceSha256=run_checks.digest(mutation), buildExit=0, build=counts, testExit=code,
                    behavioralRejection=True, expectedAssertion='FAIL: ' + expected,
                    actualAssertion='FAIL: ' + expected, intendedAssertionMatched=True))
                save()
            finally:
                target.write_bytes(original)
            print('PASS intended mutant: ' + name, flush=True)
    finally:
        for path, original in originals.items():
            whitelist.safe_path(tree, path).write_bytes(original)
        exact = all(whitelist.pin_inventory(root, paths) == preserved for root in (ROOT, tree))
        copied_inventory = whitelist.source_inventory(tree, scoped=False) == set(paths)
        original_inventory = run_checks.capture_inputs(ROOT, args.published_root) == preserved
        (output / 'preservation.json').write_text(json.dumps(dict(sourceRestoredByteExact=exact,
            allInputBytesPreserved=exact, copiedSourceInventoryUnchanged=copied_inventory,
            originalSourceInventoryUnchanged=original_inventory, goldenSha256=run_checks.digest(golden),
            originalSourceSha256={path: run_checks.digest(raw) for path, raw in originals.items()},
            sharedProductionDeltaFiles=0), indent=2) + '\n')
        whitelist.require(exact and copied_inventory and original_inventory,
                          'original/copy input inventory and all source/evidence/dependency/test bytes must be preserved')
    whitelist.require(len(results) == 7 and len(executions) == 14,
                      'exact compiled baseline plus six intended assertion rejections required')
    (output / 'receipt.json').write_text(json.dumps(dict(schemaVersion=1, baselinePassed=True,
        mutantCount=6, intendedAssertionRejects=6, buildCount=7, buildWarnings=0, buildErrors=0,
        executions=14, sourcesRestored=True, testSourcesUnchanged=True, publishedDependenciesUnchanged=True,
        publishedStaticCommit=baseline['publishedCommit'], dotnetHost=dotnet,
        dotnetHostSha256=whitelist.sha(dotnet),
        sharedProductionDeltaFiles=0, originalCodeExecuted=False), indent=2) + '\n')
    print('PASS: baseline plus6 compiled intended assertion rejects; all builds0/0; no environmental kills; bytes restored')


if __name__ == '__main__':
    main()
