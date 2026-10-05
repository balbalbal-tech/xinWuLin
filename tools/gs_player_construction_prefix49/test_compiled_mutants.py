#!/usr/bin/env python3
"""Fourteen bounded compiled NEW49 mutants; target assertions only, never incidental failures."""
import argparse
import json
from pathlib import Path
import re
import signal
import check_shared_delta as delta
import check_whitelist as whitelist
import prepare_isolated_validation
import run_checks

ROOT = whitelist.ROOT
SOURCE = 'server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs'
BOUNDARY = 'each old and NEW factory stops at its exact actual source boundary'
DIAGNOSTIC = 'NEW policy diagnostic preserves unknown original cleanup in every root state'
TYPES = 'exact actual suffix leaf types occupy direct owner slots46/47/48'
# Each tuple pins one unique production selector and the intended behavioral assertion.
MUTANTS = [
    ('old46 silently extends to49', 'return Construct(globals,FixedPrefix.Calls46,null);',
     'return Construct(globals,FixedPrefix.Calls49,null);', BOUNDARY),
    ('new49 incorrectly stops at46', 'return Construct(globals,FixedPrefix.Calls49,null);',
     'return Construct(globals,FixedPrefix.Calls46,null);', BOUNDARY),
    ('wrong actual910d0 factory', '46=>Recovered_PlayerChild910d0.Recovered_ConstructAtBcd1fc(),',
     '46=>Recovered_PlayerChild91130.Recovered_ConstructAt4f44a4(),', TYPES),
    ('wrong actual91130 factory', '47=>Recovered_PlayerChild91130.Recovered_ConstructAt4f44a4(),',
     '47=>Recovered_PlayerChild910d0.Recovered_ConstructAtBcd1fc(),', TYPES),
    ('91158 borrows a different root', 'Recovered_PlayerChild91158<New_PlayerConstructionPrefix>.Recovered_ConstructAtB8b8ac(this)',
     'Recovered_PlayerChild91158<New_PlayerConstructionPrefix>.Recovered_ConstructAtB8b8ac(new New_PlayerConstructionPrefix(globals!,FixedPrefix.Calls33))',
     'actual +91158 and +268 reference the same root'),
    ('new49 reports wrong pending call', 'PlayerPrefixSourceFacts.Calls[completed].Site:0x4d93c0',
     'PlayerPrefixSourceFacts.Calls[completed].Site:0x4d93d2', BOUNDARY),
    ('new49 publishes old46 stage', 'FixedPrefix.Calls49=>New_PlayerPrefixStage.PendingMemberAt4d93c0',
     'FixedPrefix.Calls49=>New_PlayerPrefixStage.PendingMemberAt4d937a', BOUNDARY),
    ('last actual returned member omitted from cleanup', 'for(int i=completed-1;i>=0;i--)',
     'for(int i=Math.Min(completed-1,47);i>=0;i--)', 'root drained all returned actual objects'),
    ('failed actual child ownership discarded', 'catch(Exception e){(errors??=[]).Add(e);}',
     'catch(Exception e){held[i]=null;(errors??=[]).Add(e);}', 'actual failed leaf cleanup retains root keeper'),
    ('910d0 observations fabricated as zero', 'case Recovered_PlayerChild910d0 c:return Scalar(c.ObserveRelativeByte(r).Value);',
     'case Recovered_PlayerChild910d0 c:return Scalar(0);', 'root and retained child views see every actual changed910d0 byte'),
    ('91130 observations fabricated as zero', 'case Recovered_PlayerChild91130 c:return Scalar(c.ObserveRelativeByte(r).Value);',
     'case Recovered_PlayerChild91130 c:return Scalar(0);', 'actual non-null header word stays Unknown without fabricated native bytes'),
    ('91158 borrowed owner bytes fabricated as zero',
     'var b15=c.ObserveRelativeByte(r);return b15.Kind==Recovered_Player91158ByteKind.OwnerReference?b15.Owner.IsKnown&&ReferenceEquals(b15.Owner.Value,this)?Symbol(New_PlayerPrefixByteKind.OwnerReference,target:0):default:Scalar(b15.Value);',
     'var b15=c.ObserveRelativeByte(r);return b15.Kind==Recovered_Player91158ByteKind.OwnerReference?Scalar(0):Scalar(b15.Value);',
     'all13 actual91158 bytes preserve same-root identity without invented native address'),
    ('unknown original910d0 cleanup falsely claimed executed', 'Recovered_Player910d0CleanupKnowledge.Unknown,false);',
     'Recovered_Player910d0CleanupKnowledge.Unknown,true);', DIAGNOSTIC),
    ('local root disposal destroys borrowed globals', 'globals=null;closing=false;',
     'globals?.Dispose();globals=null;closing=false;', 'NEW49 root cleanup preserves borrowed globals'),
]


def selectors(root=ROOT):
    original = delta.safe_path(root, SOURCE).read_bytes()
    delta.require(len(MUTANTS) == 14 and len({row[0] for row in MUTANTS}) == 14, 'exact fourteen distinct bounded mutants')
    for name, before, after, expected in MUTANTS:
        delta.require(original.count(before.encode()) == 1 and before != after and expected, 'unique behavioral selector: ' + name)
    return original


def assertion_line(stderr):
    return re.search(rb'^(?:Unhandled exception\. )?System\.Exception: FAIL: [^\r\n]+', stderr, re.M)


def behavioral_failure(code, stdout, stderr, expected, timed_out=False):
    raw = stdout + stderr
    text = raw.decode(errors='replace').lower()
    environment = ('outofmemory', 'out of memory', 'filenotfoundexception', 'fileloadexception',
        'badimageformatexception', 'dllnotfoundexception', 'typeloadexception', 'failed to create coreclr',
        'failed to load', 'hostfxr', 'hostpolicy', 'segmentation fault', 'accessviolationexception',
        'stackoverflowexception', 'process timed out', 'timeoutexpired', 'process killed')
    match = assertion_line(stderr)
    abort = code == -signal.SIGABRT and re.search(rb'^Unhandled exception\. System\.Exception: FAIL: [^\r\n]+', stderr, re.M) is not None
    unhandled = re.findall(rb'^Unhandled exception\. ([^\r\n]+)', stderr, re.M)
    return (not timed_out and (code == 1 or abort) and match is not None and
            match.group().decode(errors='replace').endswith(': ' + expected) and
            all(line.startswith(b'System.Exception: FAIL: ') for line in unhandled) and
            not any(marker in text for marker in environment))


def self_test():
    target = 'intended targeted assertion'
    failure = b'Unhandled exception. System.Exception: FAIL: bounded group: intended targeted assertion\n'
    delta.require(behavioral_failure(-signal.SIGABRT, b'', failure, target), 'actual unhandled assertion abort recognized')
    delta.require(behavioral_failure(1, b'', failure, target), 'explicit assertion exit1 recognized')
    delta.require(behavioral_failure(1, b'', b'System.Exception: FAIL: group: intended targeted assertion\n', target),
                  'ordinary explicit assertion exit1 recognized')
    cases = [
        (0, b'', failure, False), (None, b'', failure, True), (-signal.SIGKILL, b'', failure, False),
        (2, b'', failure, False), (1, b'', b'error CS1002', False),
        (1, b'', b'System.InvalidCastException: incidental exception\n', False),
        (1, b'', failure.replace(b'intended targeted assertion', b'unrelated assertion'), False),
        (-signal.SIGABRT, b'', b'System.Exception: FAIL: group: intended targeted assertion\nUnhandled exception. InjectedFault: unrelated abort\n', False),
        (1, b'Out of memory', failure, False), (1, b'', failure + b'System.OutOfMemoryException', False),
        (1, b'', failure + b'System.FileNotFoundException', False),
        (1, b'', failure + b'Unhandled exception. System.InvalidOperationException: incidental\n', False)]
    for code, out, err, timed_out in cases:
        delta.require(not behavioral_failure(code, out, err, target, timed_out), 'incidental/environment/non-target failure rejected')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check-selectors', action='store_true')
    parser.add_argument('--self-test', action='store_true')
    parser.add_argument('--settings', type=Path)
    parser.add_argument('--published-root', type=Path)
    parser.add_argument('--output', type=Path)
    parser.add_argument('--timeout', type=int, default=240)
    args = parser.parse_args()
    original = selectors()
    self_test()
    if args.check_selectors or args.self_test:
        print('PASS: fourteen unique bounded selectors; targeted assertion classifier rejects incidental/environment/timeout failures; no managed execution')
        return
    if args.settings is None or not args.settings.is_file() or args.output is None or args.published_root is None or args.timeout <= 0:
        parser.error('--settings, --published-root, --output and positive --timeout required')
    dotnet = run_checks.sdk(parser)
    golden = (ROOT / run_checks.GOLDEN).read_bytes()
    json.loads(golden)
    output = args.output.resolve()
    output.relative_to((ROOT / 'runtime').resolve())
    output.mkdir(parents=True, exist_ok=False)
    tree = output / 'source'
    paths = prepare_isolated_validation.copy_verified(ROOT, tree, args.published_root)
    preserved = {relative: delta.sha(delta.safe_path(ROOT, relative)) for relative in paths}
    executions, results = [], []
    def save():
        (output / 'results.json').write_text(json.dumps(results, indent=2) + '\n')
    def run(label):
        build_label = label + '-build'
        build = run_checks.invoke(run_checks.build_command(dotnet, run_checks.NEW, 'Release'),
                                  build_label, tree, output, executions, args.timeout)
        run_checks.require_success(build, build_label, True)
        result = output / (label + '-result.json')
        outcome = run_checks.invoke(run_checks.test_command(dotnet, run_checks.NEW, 'Release', tree,
            args.settings.resolve(), result), label + '-test', tree, output, executions, args.timeout)
        return (*outcome, result)
    try:
        with run_checks.managed_window():
            code, stdout, stderr, timed_out, result = run('baseline')
            delta.require(code == 0 and not timed_out and result.is_file() and result.read_bytes() == golden,
                          'passing compiled baseline and exact reviewed golden required')
            results.append(dict(name='baseline', buildExit=0, buildWarnings=0, buildErrors=0, testExit=0,
                goldenMatch=True, resultSha256=run_checks.digest(result.read_bytes())))
            save()
            for index, (name, before, after, expected) in enumerate(MUTANTS, 1):
                delta.safe_path(tree, SOURCE).write_bytes(original.replace(before.encode(), after.encode(), 1))
                code, stdout, stderr, timed_out, result = run(f'{index:02}')
                delta.require(behavioral_failure(code, stdout, stderr, expected, timed_out),
                              'survived or incidental/non-target failure: ' + name)
                results.append(dict(name=name, buildExit=0, buildWarnings=0, buildErrors=0, testExit=code,
                    behavioralRejection=True, expectedAssertion=expected,
                    diagnostic=assertion_line(stderr).group().decode(errors='replace')))
                save()
                print('PASS mutant: ' + name, flush=True)
    finally:
        delta.safe_path(tree, SOURCE).write_bytes(original)
        exact = all(delta.sha(delta.safe_path(root, relative)) == expected
                    for root in (ROOT, tree) for relative, expected in preserved.items())
        (output / 'preservation.json').write_text(json.dumps(dict(sourceRestoredByteExact=exact,
            allInputBytesPreserved=exact, originalSourceSha256=run_checks.digest(original),
            goldenSha256=run_checks.digest(golden)), indent=2) + '\n')
        delta.require(exact, 'all original and copied source/evidence/dependency bytes must be preserved')
    delta.require(len(results) == 15 and len(executions) == 30, 'one passing compiled baseline and fourteen targeted compiled rejections')
    print('PASS: golden baseline plus14 compiled targeted assertion rejections; zero build warnings/errors; all input bytes preserved')


if __name__ == '__main__':
    main()
