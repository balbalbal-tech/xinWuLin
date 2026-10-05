#!/usr/bin/env python3
"""Serial, isolated managed tests; only verify_elf.py reads the original input."""
import argparse, hashlib, json, os, shutil, subprocess, sys
from pathlib import Path

MODIFIED = 'server/GS/LuaFreshTable/Recovered_ColdStorage.cs'
ADDED = 'server/GS/LuaFreshTable/Recovered_HookSetters.cs'
NEW_SUITE = 'GsFoundation.LuaHookSetters'
OLD_SUITES = ['GsFoundation.LuaColdStartup', 'GsFoundation.LuaStdioOutputAliases']
EVIDENCE = 'docs/gs-foundation/lua-hook-setters/evidence'

def sha(data): return hashlib.sha256(data).hexdigest()
def write(root, relative, data):
    out = root / relative; out.parent.mkdir(parents=True, exist_ok=True); out.write_bytes(data)

def main():
    parser = argparse.ArgumentParser(); parser.add_argument('--repo', required=True); parser.add_argument('--elf', required=True)
    parser.add_argument('--baseline-source'); parser.add_argument('--output'); parser.add_argument('--mutants', action='store_true')
    args = parser.parse_args(); repo = Path(args.repo).resolve(); baseline_source = Path(args.baseline_source or args.repo).resolve()
    output = Path(args.output).resolve() if args.output else repo / 'runtime/gs-foundation/lua-hook-setters-validation'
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
        if relative == MODIFIED and sha(data) != pin['sha256']:
            data = data.replace(b'public sealed partial class Recovered_ColdStorage : IDisposable', b'public sealed class Recovered_ColdStorage : IDisposable')
        assert sha(data) == pin['sha256'], 'unreviewed dependency change: ' + relative
        write(baseline, relative, data); write(current, relative, data)
    before = (baseline / MODIFIED).read_bytes(); after = (repo / MODIFIED).read_bytes()
    assert after == before.replace(b'public sealed class Recovered_ColdStorage : IDisposable', b'public sealed partial class Recovered_ColdStorage : IDisposable'), 'only reviewed one-word ColdStorage delta allowed'
    write(current, MODIFIED, after); write(current, ADDED, (repo / ADDED).read_bytes())
    for name in ['Program.cs', NEW_SUITE + '.Tests.csproj']:
        relative = 'tests/' + NEW_SUITE + '/' + name; write(current, relative, (repo / relative).read_bytes())
    run([sys.executable, '-B', str(repo / 'tools/gs_lua_hook_setters/verify_elf.py'), '--elf', str(Path(args.elf).resolve()),
         '--expected', str(repo / EVIDENCE / 'elf-leaves.json'), '--output', str(output / 'elf-verification.json')], 'static-elf')
    def build(root, project, config, label):
        run([dotnet, 'build', str(root / project), '-c', config, '-m:1', '--nologo', '--disable-build-servers',
             '-p:UseSharedCompilation=false', '-p:RestoreIgnoreFailedSources=true'], label)
    def execute(root, suite, config, label, expected=0):
        module = {'GsFoundation.LuaHookSetters': 'lua-hook-setters', 'GsFoundation.LuaColdStartup': 'lua-cold-startup', 'GsFoundation.LuaStdioOutputAliases': 'lua-stdio-output-aliases'}[suite]
        dll = root / 'runtime/gs-foundation' / module / 'bin/tests' / config / 'net8.0' / (suite + '.Tests.dll')
        return run([dotnet, str(dll), str(output / 'results' / label)], label, expected)
    for config in ['Debug', 'Release']:
        build(current, 'tests/' + NEW_SUITE + '/' + NEW_SUITE + '.Tests.csproj', config, 'new-build-' + config)
        execute(current, NEW_SUITE, config, 'new-run-' + config)
    for name in ['results.json', 'exchange-vectors.json']:
        assert (output / 'results/new-run-Debug' / name).read_bytes() == (output / 'results/new-run-Release' / name).read_bytes(), 'debug/release output differs'
    regressions = []
    for suite in OLD_SUITES:
        for label, source in [('baseline', baseline), ('current', current)]:
            build(source, 'tests/' + suite + '/' + suite + '.Tests.csproj', 'Release', suite + '-build-' + label)
            execute(source, suite, 'Release', suite + '-run-' + label)
        old = output / 'results' / (suite + '-run-baseline'); new = output / 'results' / (suite + '-run-current')
        old_files = sorted(p.relative_to(old) for p in old.rglob('*') if p.is_file())
        assert old_files == sorted(p.relative_to(new) for p in new.rglob('*') if p.is_file()), 'regression output inventory mismatch'
        deterministic = old_files if suite == 'GsFoundation.LuaColdStartup' else [Path('results.json')]
        for relative in deterministic: assert (old / relative).read_bytes() == (new / relative).read_bytes(), suite + ': old deterministic result differs: ' + str(relative)
        # The accepted stdio suite owns real pinned temporary resources. Their actual
        # process addresses affect userdata bucket placement; raw phases/vectors are
        # deliberately preserved without claiming cross-process byte identity.
        variable = [str(p) for p in old_files if p not in deterministic]
        regressions.append(dict(suite=suite, outputFilesIdentical=len(deterministic),
                                addressDependentOutputsNotComparedBytewise=variable,
                                result=json.loads((new / 'results.json').read_text())))
    mutants = []
    if args.mutants:
        source = (current / ADDED).read_text()
        variants = {
            'return-new-instead-of-old': ('return previous;', 'return hookBits;'),
            'truncate-high32-bits': ('new(hookBits, 0xf87101)', 'new((ulong)(uint)(hookBits & 0xffffffffUL), 0xf87101)'),
            'cross-write-line-word': ('FieldB8 = new(hookBits, 0xf87101)', 'FieldC0 = new(hookBits, 0xf87101)'),
            'wrong-store-provenance': ('new(hookBits, 0xf87131)', 'new(hookBits, 0xf87101)'),
            'allow-disposed-write': ('ObjectDisposedException.ThrowIf(_disposed, this);', '// guard deliberately removed by test mutation')
        }
        try:
            for name, (needle, replacement) in variants.items():
                assert needle in source; (current / ADDED).write_text(source.replace(needle, replacement, 1))
                build(current, 'tests/' + NEW_SUITE + '/' + NEW_SUITE + '.Tests.csproj', 'Release', 'mutant-build-' + name)
                execute(current, NEW_SUITE, 'Release', 'mutant-run-' + name, expected=1); mutants.append(name)
        finally: (current / ADDED).write_text(source)
        build(current, 'tests/' + NEW_SUITE + '/' + NEW_SUITE + '.Tests.csproj', 'Release', 'restored-build-Release')
        execute(current, NEW_SUITE, 'Release', 'restored-run-Release')
        for name in ['results.json', 'exchange-vectors.json']:
            assert (output / 'results/new-run-Release' / name).read_bytes() == (output / 'results/restored-run-Release' / name).read_bytes(), 'restored output differs'
    build(current, 'server/Jianxia2.Server.csproj', 'Release', 'full-server-build-Release')
    # Source hashes, not prior binaries, govern the final acceptance record.
    for pin in pins['files']:
        if pin['path'] != MODIFIED: assert sha((current / pin['path']).read_bytes()) == pin['sha256'], 'dependency modified during tests'
    assert (current / MODIFIED).read_bytes() == after and (current / ADDED).read_bytes() == (repo / ADDED).read_bytes(), 'final candidate differs'
    result = dict(baselineCommit=pins['baselineCommit'], baselineFilesVerified=len(pins['files']),
                  productionDeltaFiles=[MODIFIED, ADDED], newTests=json.loads((output / 'results/new-run-Release/results.json').read_text()),
                  debugReleaseOutputsIdentical=True, regressions=regressions, compiledMutantsRejected=mutants,
                  fullServerBuild='Release passed; not run', originalOrLuaExecuted=False, hookInvoked=False,
                  stoppedStderrRehashBranchTouched=False, buildCommandsSerialized=True, commands=commands)
    write(output, 'summary.json', (json.dumps(result, indent=2) + '\n').encode())
    print(json.dumps(result, indent=2), flush=True)

if __name__ == '__main__': main()
