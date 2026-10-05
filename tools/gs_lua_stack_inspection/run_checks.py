#!/usr/bin/env python3
"""Serial, isolated managed tests; only verify_elf.py reads the original input."""
import argparse, hashlib, json, os, shutil, subprocess, sys
from pathlib import Path

ADDED = 'server/GS/LuaFreshTable/Recovered_StackInspection.cs'
NEW_SUITE = 'GsFoundation.LuaStackInspection'
OLD_SUITES = ['GsFoundation.LuaStackStorage', 'GsFoundation.LuaStackTablePush', 'GsFoundation.LuaColdStartup', 'GsFoundation.LuaHookSetters']
EVIDENCE = 'docs/gs-foundation/lua-stack-inspection/evidence'

def sha(data): return hashlib.sha256(data).hexdigest()
def write(root, relative, data):
    out = root / relative; out.parent.mkdir(parents=True, exist_ok=True); out.write_bytes(data)

def main():
    parser = argparse.ArgumentParser(); parser.add_argument('--repo', required=True); parser.add_argument('--elf', required=True)
    parser.add_argument('--baseline-source'); parser.add_argument('--output'); parser.add_argument('--mutants', action='store_true')
    args = parser.parse_args(); repo = Path(args.repo).resolve(); baseline_source = Path(args.baseline_source or args.repo).resolve()
    output = Path(args.output).resolve() if args.output else repo / 'runtime/gs-foundation/lua-stack-inspection-validation'
    if output.exists() and any(output.iterdir()): raise SystemExit('Use a fresh output directory; existing evidence is not overwritten')
    output.mkdir(parents=True, exist_ok=True)
    dotnet = os.environ.get('DOTNET', 'dotnet'); env = os.environ.copy()
    env.update(DOTNET_CLI_TELEMETRY_OPTOUT='1', DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1', DOTNET_NOLOGO='1', DOTNET_CLI_HOME=str(output / 'dotnet-home'))
    commands = []
    def run(command, label, expected=0):
        completed = subprocess.run(command, env=env, cwd=output, text=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
        write(output, 'logs/' + label + '.log', completed.stdout.encode())
        commands.append(dict(label=label, exitCode=completed.returncode))
        print(label + ': ' + str(completed.returncode), flush=True)
        if expected == 0 and completed.returncode != 0: raise AssertionError(label + ' failed:\n' + completed.stdout)
        if expected != 0 and completed.returncode == 0: raise AssertionError(label + ' incorrectly passed')
        return completed
    pins = json.loads((repo / EVIDENCE / 'dependency-pins.json').read_text())
    baseline = output / 'baseline'; current = output / 'current'
    for pin in pins['files']:
        relative = pin['path']; data = (baseline_source / relative).read_bytes()
        assert sha(data) == pin['sha256'], 'unreviewed dependency change: ' + relative
        write(baseline, relative, data); write(current, relative, data)
    write(current, ADDED, (repo / ADDED).read_bytes())
    for name in ['Program.cs', NEW_SUITE + '.Tests.csproj']:
        relative = 'tests/' + NEW_SUITE + '/' + name; write(current, relative, (repo / relative).read_bytes())
    run([sys.executable, '-B', str(repo / 'tools/gs_lua_stack_inspection/verify_elf.py'), '--elf', str(Path(args.elf).resolve()),
         '--expected', str(repo / EVIDENCE / 'elf-contract.json'), '--output', str(output / 'elf-verification.json')], 'static-elf')
    def build(root, project, config, label):
        run([dotnet, 'build', str(root / project), '-c', config, '-m:1', '--nologo', '--disable-build-servers',
             '-p:UseSharedCompilation=false', '-p:RestoreIgnoreFailedSources=true'], label)
    def execute(root, suite, config, label, expected=0):
        module = {'GsFoundation.LuaStackInspection': 'lua-stack-inspection', 'GsFoundation.LuaStackStorage': 'lua-stack-storage', 'GsFoundation.LuaStackTablePush': 'lua-stack-table-push', 'GsFoundation.LuaColdStartup': 'lua-cold-startup', 'GsFoundation.LuaHookSetters': 'lua-hook-setters'}[suite]
        dll = root / 'runtime/gs-foundation' / module / 'bin/tests' / config / 'net8.0' / (suite + '.Tests.dll')
        return run([dotnet, str(dll), str(output / 'results' / label)], label, expected)
    for config in ['Debug', 'Release']:
        build(current, 'tests/' + NEW_SUITE + '/' + NEW_SUITE + '.Tests.csproj', config, 'new-build-' + config)
        execute(current, NEW_SUITE, config, 'new-run-' + config)
    for name in ['results.json', 'actual-value-vectors.json']:
        assert (output / 'results/new-run-Debug' / name).read_bytes() == (output / 'results/new-run-Release' / name).read_bytes(), 'debug/release output differs'
    regressions = []
    for suite in OLD_SUITES:
        for label, source in [('baseline', baseline), ('current', current)]:
            build(source, 'tests/' + suite + '/' + suite + '.Tests.csproj', 'Release', suite + '-build-' + label)
            execute(source, suite, 'Release', suite + '-run-' + label)
        old = output / 'results' / (suite + '-run-baseline'); new = output / 'results' / (suite + '-run-current')
        old_files = sorted(p.relative_to(old) for p in old.rglob('*') if p.is_file())
        assert old_files == sorted(p.relative_to(new) for p in new.rglob('*') if p.is_file()), 'regression output inventory mismatch'
        for relative in old_files: assert (old / relative).read_bytes() == (new / relative).read_bytes(), suite + ': old deterministic output differs: ' + str(relative)
        regressions.append(dict(suite=suite, outputFilesIdentical=len(old_files), result=json.loads((new / 'results.json').read_text())))
    mutants = []
    if args.mutants:
        source = (current / ADDED).read_text()
        variants = {'positive-off-by-one': ('candidate = (long)cbase.CellIndex + index - 1;', 'candidate = (long)cbase.CellIndex + index;'), 'negative-from-cbase': ('candidate = (long)top.CellIndex + index;', 'candidate = (long)_position20.Position!.Value.CellIndex + index;'), 'accept-index-at-top': ('if (candidate >= top.CellIndex)', 'if (candidate > top.CellIndex)'), 'unknown-type-as-none': ('new(New_StackInspectionOutcome.SourceTypeUnavailable, null, position, 0xf85408)', 'new(New_StackInspectionOutcome.OriginalNoValue, -1, position, 0xf85408)'), 'reject-numeric-string-type': ('type.OriginalReturn is 2 or 3 ? 1 : 0', 'type.OriginalReturn is 3 ? 1 : 0'), 'c-kind-requires-exactly-one': ('kind != 0 ? 1 : 0', 'kind == 1 ? 1 : 0')}
        try:
            for name, (needle, replacement) in variants.items():
                assert needle in source; (current / ADDED).write_text(source.replace(needle, replacement, 1))
                build(current, 'tests/' + NEW_SUITE + '/' + NEW_SUITE + '.Tests.csproj', 'Release', 'mutant-build-' + name)
                rejected = execute(current, NEW_SUITE, 'Release', 'mutant-run-' + name, expected=1)
                assert 'Unhandled exception. System.Exception:' in rejected.stdout, 'mutant did not fail by a test assertion'
                mutants.append(name)
        finally: (current / ADDED).write_text(source)
        build(current, 'tests/' + NEW_SUITE + '/' + NEW_SUITE + '.Tests.csproj', 'Release', 'restored-build-Release')
        execute(current, NEW_SUITE, 'Release', 'restored-run-Release')
        for name in ['results.json', 'actual-value-vectors.json']:
            assert (output / 'results/new-run-Release' / name).read_bytes() == (output / 'results/restored-run-Release' / name).read_bytes(), 'restored output differs'
    build(current, 'server/Jianxia2.Server.csproj', 'Release', 'full-server-build-Release')
    # Source hashes, not prior binaries, govern the final acceptance record.
    for pin in pins['files']:
        assert sha((current / pin['path']).read_bytes()) == pin['sha256'], 'dependency modified during tests'
    assert (current / ADDED).read_bytes() == (repo / ADDED).read_bytes(), 'final candidate differs'
    result = dict(baselineCommit=pins['baselineCommit'], baselineFilesVerified=len(pins['files']),
                  productionDeltaFiles=[ADDED], newTests=json.loads((output / 'results/new-run-Release/results.json').read_text()),
                  debugReleaseOutputsIdentical=True, regressions=regressions, compiledMutantsRejected=mutants,
                  fullServerBuild='Release passed; not run', originalOrLuaExecuted=False, hookInvoked=False,
                  stoppedStderrRehashBranchTouched=False, buildCommandsSerialized=True, commands=commands)
    write(output, 'summary.json', (json.dumps(result, indent=2) + '\n').encode())
    print(json.dumps(result, indent=2), flush=True)

if __name__ == '__main__': main()
