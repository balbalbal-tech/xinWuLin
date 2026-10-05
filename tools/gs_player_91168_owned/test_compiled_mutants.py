#!/usr/bin/env python3
"""A clean compiled baseline plus exactly fourteen intended assertion rejections."""
import argparse
import json
from pathlib import Path
import re
import signal
import check_whitelist as whitelist
import prepare_isolated_validation
import run_checks

ROOT = whitelist.ROOT
MEMBER = 'server/GS/PlayerChild91168/Recovered_PlayerChild91168.cs'
GLOBALS = 'server/GS/PlayerChild91168/New_KMeridianScriptIdGlobals.cs'
# Each entry has one exact source replacement and one exact intended FAIL label.
MUTANTS = [
    ('owner-reference', MEMBER,
     'member.ownerAt00 = Recovered_OwnerObservation<TOwner>.Known(player);',
     'member.ownerAt00 = Recovered_OwnerObservation<TOwner>.Known(null);',
     'public-actual-root-identity'),
    ('byte-zero', MEMBER, 'member.byteAt08 = 0;', 'member.byteAt08 = 1;', 'public-actual-byte-zero'),
    ('current-global-read', MEMBER, 'uint current = globals.ReadAtB979a3();',
     'uint current = 0;', 'public-cold-warm-highbit-trace'),
    ('nonzero-branch', MEMBER, 'bool nonzero = current != 0;',
     'bool nonzero = current == 0;', 'public-cold-warm-highbit-trace'),
    ('exact-path-hash', MEMBER, 'Recovered_KapkArchive.FilenameHash(SourcePath);',
     'Recovered_KapkArchive.FilenameHash(SourcePath[..^1]);', 'public-cold-warm-highbit-trace'),
    ('actual-global-store', MEMBER, 'globals.StoreAtB979be(hash);',
     'globals.StoreAtB979be(0);', 'public-cold-warm-highbit-result/actual-current-uint-and-unchecked-int'),
    ('signed-bit-preservation', GLOBALS, 'public int CurrentSignedValue => unchecked((int)currentValue);',
     'public int CurrentSignedValue => unchecked((int)(currentValue & 0x7fffffffU));',
     'public-cold-warm-highbit-result/actual-current-uint-and-unchecked-int'),
    ('zero-rehash-no-once-flag', GLOBALS, 'internal uint ReadAtB979a3() => currentValue;',
     'bool sawNonzero;\n    internal uint ReadAtB979a3()\n'
     '    { if (currentValue != 0) sawNonzero = true; return sawNonzero && currentValue == 0 ? 1U : currentValue; }',
     'reset-to-zero-cold-again-no-once-flag'),
    ('source-empty-completion', MEMBER, 'sourceEmptyPathCompleted = true;',
     'sourceEmptyPathCompleted = false;', 'public-cleanup/actual-source-and-new-cleanup-counts'),
    ('cleanup-global-preservation', MEMBER, 'sourceHelperCalls++;',
     'globals?.New_TestSetCurrent(0);\n        sourceHelperCalls++;',
     'public-cleanup/global-still-usable-and-unmodified/actual-current-uint-and-unchecked-int'),
    ('managed-owner-drop', MEMBER, 'if (ownerAt00.Value is not null) { ownerAt00 = default; newOwnerReferenceDrops++; }',
     'if (ownerAt00.Value is not null) { _ = ownerAt00; newOwnerReferenceDrops++; }', 'public-cleanup/lifetime'),
    ('managed-globals-drop', MEMBER, 'if (globals is not null) { globals = null; newGlobalsReferenceDrops++; }',
     'if (globals is not null) { _ = globals; newGlobalsReferenceDrops++; }', 'public-cleanup/lifetime'),
    ('stale-view-rejection', MEMBER, 'if (stage != New_Player91168Stage.Live)',
     'if (stage == New_Player91168Stage.Constructing)',
     'public-cleanup/released-unavailable/fields/expected-exact-ObjectDisposedException'),
    ('retained-rollback-member', MEMBER, 'new New_Player91168CleanupException<TOwner>(member, cleanup)',
     'new New_Player91168CleanupException<TOwner>(new Recovered_PlayerChild91168<TOwner>(globals), cleanup)',
     'retained-keeper-same-actual-member-and-fault')]


def selectors(root=ROOT):
    originals = {path: whitelist.safe_path(root, path).read_bytes() for path in {MEMBER, GLOBALS}}
    whitelist.require(len(MUTANTS) == 14 and len({row[0] for row in MUTANTS}) == 14,
                      'exact fourteen distinct bounded mutants required')
    for name, path, before, after, expected in MUTANTS:
        whitelist.require(originals[path].count(before.encode()) == 1 and before != after and expected,
                          'unique original source selector and explicit assertion required: ' + name)
    return originals


def behavioral_failure(code, stdout, stderr, expected, timed_out=False):
    """Only the exact intended explicit assertion can kill a compiled mutant."""
    text = (stdout + stderr).decode(errors='replace').lower()
    environment_markers = ('outofmemory', 'out of memory', 'filenotfoundexception',
        'fileloadexception', 'badimageformatexception', 'dllnotfoundexception', 'typeloadexception',
        'failed to create coreclr', 'failed to load', 'hostfxr', 'hostpolicy', 'segmentation fault',
        'accessviolationexception', 'stackoverflowexception', 'process timed out', 'timeoutexpired',
        'error cs', 'build failed', 'injectedfault:')
    assertions = re.findall(rb'^(?:Unhandled exception\. )?System\.Exception: FAIL: ([^\r\n]+)\r?$', stderr, re.M)
    unhandled = re.findall(rb'^Unhandled exception\. ([^\r\n]+)', stderr, re.M)
    intended = b'System.Exception: FAIL: ' + expected.encode()
    return (not timed_out and code in (1, -signal.SIGABRT) and assertions == [expected.encode()] and
            (not unhandled or unhandled == [intended]) and
            (code != -signal.SIGABRT or unhandled == [intended]) and
            not any(marker in text for marker in environment_markers))


def self_test():
    expected = 'intended assertion'
    failure = b'Unhandled exception. System.Exception: FAIL: intended assertion\n'
    whitelist.require(behavioral_failure(-signal.SIGABRT, b'', failure, expected), 'intended assertion abort recognized')
    whitelist.require(behavioral_failure(1, b'', failure, expected), 'intended assertion exit recognized')
    whitelist.require(behavioral_failure(1, b'', b'System.Exception: FAIL: intended assertion\n', expected),
                      'ordinary intended assertion recognized')
    for code, out, err, timeout in ((0, b'', failure, False), (None, b'', failure, True),
            (-signal.SIGKILL, b'', failure, False), (1, b'', b'error CS1002', False),
            (1, b'', failure.replace(b'intended', b'unrelated'), False),
            (-signal.SIGABRT, b'', b'System.Exception: FAIL: intended assertion\n', False),
            (-signal.SIGABRT, b'', failure + b'Unhandled exception. InjectedFault: unrelated\n', False),
            (1, b'Out of memory', failure, False), (1, b'', failure + b'System.OutOfMemoryException', False),
            (1, b'', failure + b'System.FileNotFoundException', False), (1, b'', failure + failure, False)):
        whitelist.require(not behavioral_failure(code, out, err, expected, timeout),
                          'unrelated/environment/build/timeout rejection cannot count as behavioral kill')
    clean = b'Build succeeded.\n    0 Warning(s)\n    0 Error(s)\n'
    whitelist.require(run_checks.build_counts(clean, b'')['cleanBuild'], 'explicit 0/0 build accepted')
    for stream in (b'', clean.replace(b'0 Warning', b'1 Warning'), clean.replace(b'0 Error', b'1 Error'),
                   clean.replace(b'Build succeeded.', b'Build failed.'), clean + clean):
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
        print('PASS: fourteen unique selectors; exact intended-assertion classifier; strict 0/0 build summaries; no managed execution')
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
    executions, results = [], []
    def save():
        (output / 'results.json').write_text(json.dumps(results, indent=2) + '\n')
    def run(label):
        code, stdout, stderr, timed_out = run_checks.invoke(run_checks.build_command(dotnet, 'Release'),
            label + '-build', tree, output, executions, args.timeout, build=True)
        counts = run_checks.build_counts(stdout, stderr)
        if code != 0 or timed_out or not counts['cleanBuild']:
            raise ValueError('clean build 0 warnings/0 errors required; build/environment failure is not a kill: ' + label)
        result = tree / ('runtime/gs-foundation/player-91168-owned/' + label + '-result.json')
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
    whitelist.require(len(results) == 15 and len(executions) == 30,
                      'exact compiled baseline plus fourteen intended assertion rejections required')
    (output / 'receipt.json').write_text(json.dumps(dict(schemaVersion=1, baselinePassed=True,
        mutantCount=14, intendedAssertionRejects=14, buildCount=15, buildWarnings=0, buildErrors=0,
        executions=30, sourcesRestored=True, testSourcesUnchanged=True, publishedDependenciesUnchanged=True,
        sharedProductionDeltaFiles=0, originalCodeExecuted=False), indent=2) + '\n')
    print('PASS: baseline plus14 compiled intended assertion rejects; all builds0/0; no environmental kills; bytes restored')


if __name__ == '__main__':
    main()
