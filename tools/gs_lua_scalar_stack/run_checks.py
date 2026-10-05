#!/usr/bin/env python3
"""Serial, isolated managed tests; only verify_elf.py reads the original input."""
import argparse, hashlib, json, os, shutil, subprocess, sys
from pathlib import Path

ADDED = 'server/GS/LuaFreshTable/Recovered_ScalarStack.cs'
NEW_SUITE = 'GsFoundation.LuaScalarStack'
OLD_SUITES = ['GsFoundation.LuaStackStorage', 'GsFoundation.LuaStackTablePush', 'GsFoundation.LuaStartupClosure', 'GsFoundation.LuaBaseOpenTail', 'GsFoundation.LuaBaseCompatibility', 'GsFoundation.LuaHostLibraryRegistration', 'GsFoundation.LuaUserdataInitialization', 'GsFoundation.LuaUserdataLibraryRegistration', 'GsFoundation.LuaStringReferences', 'GsFoundation.LuaStdioInput', 'GsFoundation.LuaStdioOutputAliases', 'GsFoundation.LuaColdStartup', 'GsFoundation.LuaHookSetters', 'GsFoundation.LuaStackInspection']
EVIDENCE = 'docs/gs-foundation/lua-scalar-stack/evidence'

def sha(data): return hashlib.sha256(data).hexdigest()
def write(root, relative, data):
    out = root / relative; out.parent.mkdir(parents=True, exist_ok=True); out.write_bytes(data)

def main():
    parser = argparse.ArgumentParser(); parser.add_argument('--repo', required=True); parser.add_argument('--elf', required=True)
    parser.add_argument('--baseline-source'); parser.add_argument('--output'); parser.add_argument('--mutants', action='store_true')
    args = parser.parse_args(); repo = Path(args.repo).resolve(); baseline_source = Path(args.baseline_source or args.repo).resolve()
    output = Path(args.output).resolve() if args.output else repo / 'runtime/gs-foundation/lua-scalar-stack-validation'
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
    deltas = {x['path']: x for x in json.loads((repo / EVIDENCE / 'compatibility-deltas.json').read_text())}
    for pin in pins['files']:
        relative = pin['path']; data = (baseline_source / relative).read_bytes()
        if relative in deltas and sha(data) != pin['sha256']:
            delta = deltas[relative]; assert sha(data) == delta['afterSha256'], 'unreviewed modified dependency'
            for change in reversed(delta['changes']):
                assert data.count(change['after'].encode()) == 1; data = data.replace(change['after'].encode(), change['before'].encode())
        assert sha(data) == pin['sha256'], 'unreviewed dependency change: ' + relative
        write(baseline, relative, data); write(current, relative, data)
    for relative, delta in deltas.items():
        original = (baseline / relative).read_text(); changed = original
        for change in delta['changes']:
            assert changed.count(change['before']) == 1; changed = changed.replace(change['before'], change['after'])
        assert changed.encode() == (repo / relative).read_bytes() and sha(changed.encode()) == delta['afterSha256'], 'unreviewed production delta'
        write(current, relative, changed.encode())
    write(current, ADDED, (repo / ADDED).read_bytes())
    for name in ['Program.cs', NEW_SUITE + '.Tests.csproj']:
        relative = 'tests/' + NEW_SUITE + '/' + name; write(current, relative, (repo / relative).read_bytes())
    run([sys.executable, '-B', str(repo / 'tools/gs_lua_scalar_stack/verify_elf.py'), '--elf', str(Path(args.elf).resolve()),
         '--expected', str(repo / EVIDENCE / 'elf-contract.json'), '--output', str(output / 'elf-verification.json')], 'static-elf')
    def build(root, project, config, label):
        run([dotnet, 'build', str(root / project), '-c', config, '-m:1', '--nologo', '--disable-build-servers',
             '-p:UseSharedCompilation=false', '-p:RestoreIgnoreFailedSources=true'], label)
    def execute(root, suite, config, label, expected=0):
        module = {'GsFoundation.LuaScalarStack': 'lua-scalar-stack', 'GsFoundation.LuaStackStorage': 'lua-stack-storage', 'GsFoundation.LuaStackTablePush': 'lua-stack-table-push', 'GsFoundation.LuaStartupClosure': 'lua-startup-closure', 'GsFoundation.LuaBaseOpenTail': 'lua-base-open-tail', 'GsFoundation.LuaBaseCompatibility': 'lua-base-compatibility-loop', 'GsFoundation.LuaHostLibraryRegistration': 'lua-host-library-registration', 'GsFoundation.LuaUserdataInitialization': 'lua-userdata-initialization', 'GsFoundation.LuaUserdataLibraryRegistration': 'lua-userdata-library-registration', 'GsFoundation.LuaStringReferences': 'lua-string-references', 'GsFoundation.LuaStdioInput': 'lua-stdio-input', 'GsFoundation.LuaStdioOutputAliases': 'lua-stdio-output-aliases', 'GsFoundation.LuaColdStartup': 'lua-cold-startup', 'GsFoundation.LuaHookSetters': 'lua-hook-setters', 'GsFoundation.LuaStackInspection': 'lua-stack-inspection'}[suite]
        dll = root / 'runtime/gs-foundation' / module / 'bin/tests' / config / 'net8.0' / (suite + '.Tests.dll')
        return run([dotnet, str(dll), str(output / 'results' / label)], label, expected)
    for config in ['Debug', 'Release']:
        build(current, 'tests/' + NEW_SUITE + '/' + NEW_SUITE + '.Tests.csproj', config, 'new-build-' + config)
        execute(current, NEW_SUITE, config, 'new-run-' + config)
    for name in ['results.json', 'scalar-vectors.json']:
        assert (output / 'results/new-run-Debug' / name).read_bytes() == (output / 'results/new-run-Release' / name).read_bytes(), 'debug/release output differs'
    regressions = []
    for suite in OLD_SUITES:
        for label, source in [('baseline', baseline), ('current', current)]:
            build(source, 'tests/' + suite + '/' + suite + '.Tests.csproj', 'Release', suite + '-build-' + label)
            execute(source, suite, 'Release', suite + '-run-' + label)
        old = output / 'results' / (suite + '-run-baseline'); new = output / 'results' / (suite + '-run-current')
        old_files = sorted(p.relative_to(old) for p in old.rglob('*') if p.is_file())
        assert old_files == sorted(p.relative_to(new) for p in new.rglob('*') if p.is_file()), 'regression output inventory mismatch'
        comparable = [Path('results.json')] if suite in ['GsFoundation.LuaStdioInput','GsFoundation.LuaStdioOutputAliases'] else old_files
        for relative in comparable: assert (old / relative).read_bytes() == (new / relative).read_bytes(), suite + ': deterministic output differs: ' + str(relative)
        regressions.append(dict(suite=suite, outputFilesIdentical=len(comparable), addressDependentOutputsNotComparedBytewise=[str(x)for x in old_files if x not in comparable], result=json.loads((new / 'results.json').read_text())))
    mutants = []
    if args.mutants:
        originals = {relative: (current / relative).read_text() for relative in list(deltas) + [ADDED]}
        variants = {'number-type-as-nil': ('Recovered_ScalarStack.cs', 'captured.CellIndex, number ? 2 : 1', 'captured.CellIndex, 1'), 'number-truncate-high32': ('Recovered_ScalarStack.cs', 'cell * 16 + 8, 8), bits);', 'cell * 16 + 8, 8), bits & 0xffffffffUL);'), 'nil-clears-payload': ('Recovered_ScalarStack.cs', '_cellWriteKinds![cell] |= 2; // no payload/padding clear', 'if (type == 1) _bytes!.AsSpan(cell * 16 + 8, 8).Clear();\n        _cellWriteKinds![cell] |= 2; // no payload/padding clear'), 'space-equality-accepted': ('Recovered_ScalarStack.cs', 'limit.CellIndex - top.CellIndex > requested', 'limit.CellIndex - top.CellIndex >= requested'), 'negative-top-missing-one': ('Recovered_ScalarStack.cs', '(long)top.CellIndex + index + 1', '(long)top.CellIndex + index'), 'outer-push-greater-or-equal': ('Recovered_ScalarStack.cs', 'if (comparedTop == limit)', 'if (comparedTop.CellIndex >= limit.CellIndex)'), 'old-table-keeps-number-bit': ('Recovered_StackTablePush.cs', '(_cellWriteKinds[cell] & ~32) | 1', '_cellWriteKinds[cell] | 1'), 'old-string-keeps-number-bit': ('Recovered_StringValue.cs', '(_cellWriteKinds[cell] & ~37) | 8', '(_cellWriteKinds[cell] & ~5) | 8'), 'old-closure-keeps-number-bit': ('Recovered_StartupClosure.cs', '(_cellWriteKinds[cell] & ~33) | 4', '(_cellWriteKinds[cell] & ~1) | 4'), 'old-userdata-keeps-number-bit': ('Recovered_Userdata.cs', '(_cellWriteKinds[cell] & ~45) | 16', '(_cellWriteKinds[cell] & ~13) | 16')}
        try:
            for name, (filename, needle, replacement) in variants.items():
                relative = 'server/GS/LuaFreshTable/' + filename; source = originals[relative]
                assert source.count(needle) == 1; (current / relative).write_text(source.replace(needle, replacement))
                build(current, 'tests/' + NEW_SUITE + '/' + NEW_SUITE + '.Tests.csproj', 'Release', 'mutant-build-' + name)
                rejected = execute(current, NEW_SUITE, 'Release', 'mutant-run-' + name, expected=1)
                assert 'Unhandled exception. System.Exception:' in rejected.stdout, 'mutant must fail by assertion'
                mutants.append(name); (current / relative).write_text(source)
        finally:
            for relative, source in originals.items(): (current / relative).write_text(source)
        build(current, 'tests/' + NEW_SUITE + '/' + NEW_SUITE + '.Tests.csproj', 'Release', 'restored-build-Release')
        execute(current, NEW_SUITE, 'Release', 'restored-run-Release')
        for name in ['results.json', 'scalar-vectors.json']:
            assert (output / 'results/new-run-Release' / name).read_bytes() == (output / 'results/restored-run-Release' / name).read_bytes(), 'restored output differs'
    build(current, 'server/Jianxia2.Server.csproj', 'Release', 'full-server-build-Release')
    # Source hashes, not prior binaries, govern the final acceptance record.
    for pin in pins['files']:
        expected_hash = deltas[pin['path']]['afterSha256'] if pin['path'] in deltas else pin['sha256']
        assert sha((current / pin['path']).read_bytes()) == expected_hash, 'dependency modified during tests'
    assert (current / ADDED).read_bytes() == (repo / ADDED).read_bytes(), 'final candidate differs'
    result = dict(baselineCommit=pins['baselineCommit'], baselineFilesVerified=len(pins['files']),
                  productionDeltaFiles=list(deltas) + [ADDED], newTests=json.loads((output / 'results/new-run-Release/results.json').read_text()),
                  debugReleaseOutputsIdentical=True, regressions=regressions, compiledMutantsRejected=mutants,
                  fullServerBuild='Release passed; not run', originalOrLuaExecuted=False, hookInvoked=False,
                  stoppedStderrRehashBranchTouched=False, buildCommandsSerialized=True, commands=commands)
    write(output, 'summary.json', (json.dumps(result, indent=2) + '\n').encode())
    print(json.dumps(result, indent=2), flush=True)

if __name__ == '__main__': main()
