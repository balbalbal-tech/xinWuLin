"""Verify frozen source pins and optionally run three isolated map-binding test layers.

Only small test projects are built. An explicitly supplied, independently audited
Host product directory is copied for startup checks; the Host is never rebuilt.
"""
from pathlib import Path, PurePosixPath
import argparse
import hashlib
import json
import os
import shutil
import signal
import subprocess
import sys
import time

PACKAGE = Path(__file__).resolve().parent

def read_json(path):
    return json.loads(path.read_text(encoding='utf-8'))

def relative(value):
    p = PurePosixPath(value)
    if p.is_absolute() or not p.parts or any(x in ('..', '.') for x in p.parts) or '\\' in value:
        raise ValueError('non-canonical relative input path')
    return Path(*p.parts)

def identity(path):
    b = path.read_bytes()
    return {'bytes': len(b), 'sha256': hashlib.sha256(b).hexdigest()}

def verify(path, row):
    actual = identity(path)
    if actual != {k: row[k] for k in ('bytes', 'sha256')}:
        raise ValueError('byte pin mismatch: ' + str(path))
    if row.get('gitBlob'):
        b = path.read_bytes()
        if hashlib.sha1(b'blob ' + str(len(b)).encode() + b'\0' + b).hexdigest() != row['gitBlob']:
            raise ValueError('Git blob mismatch: ' + str(path))
    return actual

def dump(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

def migration_tests(repo, original, definitions, work):
    """Exercise the actual helper without compiling or modifying any supplied input."""
    work.mkdir(exist_ok=False)
    tool = repo / 'tools/source-map-runtime-bindings/prepare_launch.py'
    binding = repo / 'config/new-source-runtime-map-bindings-v1.json'
    base = read_json(original)
    checks = []
    def invoke(label, source, bind, inputs, target, succeeds, error_text=None):
        cmd = [sys.executable, str(tool), '--original', str(source), '--binding', str(bind),
               '--definition-inputs', str(inputs), '--output', str(target)]
        result = subprocess.run(cmd, capture_output=True, text=True, timeout=30)
        (work / (label + '.log')).write_text(result.stdout + result.stderr, encoding='utf-8')
        if (result.returncode == 0) != succeeds:
            raise ValueError('migration case failed: ' + label)
        if error_text and error_text not in result.stderr: raise ValueError('wrong rejection reason: ' + label)
        checks.append({'case': label, 'exit': result.returncode, 'expectedSuccess': succeeds})
    output = work / 'schema2.json'
    invoke('valid-fields-preserved', original, binding, definitions, output, True)
    migrated = read_json(output)
    assert {k: v for k, v in migrated.items() if k not in ('launchSchemaVersion', 'runtimeMapBinding')} == base
    assert migrated['launchSchemaVersion'] == 2
    assert migrated['runtimeMapBinding'] == {'configurationPath': str(binding.resolve()),
        'configurationSha256': identity(binding)['sha256'], 'definitionInputsRoot': str(definitions.resolve())}
    old = output.read_bytes()
    invoke('existing-output-rejected', original, binding, definitions, output, False)
    assert output.read_bytes() == old
    variants = {
        'duplicate-exact': json.dumps(base)[:-1] + ',"version":1}',
        'duplicate-casefold': json.dumps(base)[:-1] + ',"VERSION":1}',
        'duplicate-nested': json.dumps(base)[:-1] + ',"additionalMetadata":{"x":1,"X":2}}',
        'schema-already-present': json.dumps({**base, 'launchSchemaVersion': 2}),
        'binding-already-present': json.dumps({**base, 'runtimeMapBinding': {}}),
        'wrong-profile': json.dumps({**base, 'profile': 'not-the-source-profile'}),
    }
    for label, text in variants.items():
        source = work / (label + '.json'); source.write_text(text, encoding='utf-8')
        target = work / (label + '-output.json')
        invoke(label, source, binding, definitions, target, False, 'duplicate JSON property' if label.startswith('duplicate-') else None)
        assert not target.exists()
    bad_binding = work / 'wrong-binding.json'; bad_binding.write_bytes(binding.read_bytes() + b'\n')
    target = work / 'wrong-binding-output.json'
    invoke('wrong-binding-pin', original, bad_binding, definitions, target, False); assert not target.exists()
    bad_inputs = work / 'wrong-inputs'; bad_inputs.mkdir()
    requirements = read_json(PACKAGE / 'INPUT-REQUIREMENTS.json')
    for row in requirements['definitionWitnesses']:
        path = relative(row['path']); dest = bad_inputs / path; dest.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(definitions / path, dest)
    first = bad_inputs / relative(requirements['definitionWitnesses'][0]['path'])
    first.write_bytes(first.read_bytes() + b'\n')
    target = work / 'wrong-input-output.json'
    invoke('wrong-witness-pin', original, binding, bad_inputs, target, False); assert not target.exists()
    target = work / 'missing-input-output.json'
    invoke('missing-witness-root', original, binding, work / 'absent-inputs', target, False); assert not target.exists()
    dump(work / 'result.json', {'status': 'PASS', 'checks': len(checks), 'cases': checks,
        'originalFieldsPreserved': True, 'originalConfigurationUnchanged': read_json(original) == base})
    return output, len(checks)

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--checkout', type=Path, default=PACKAGE.parents[1])
    parser.add_argument('--definition-inputs', required=True, type=Path)
    parser.add_argument('--original-launch', type=Path)
    parser.add_argument('--execute', action='store_true')
    parser.add_argument('--migration-tests-only', action='store_true')
    parser.add_argument('--dotnet', type=Path)
    parser.add_argument('--host-bin', type=Path)
    parser.add_argument('--host-manifest', type=Path)
    parser.add_argument('--host-identity', type=Path)
    parser.add_argument('--maps', type=Path)
    parser.add_argument('--navigation', type=Path)
    parser.add_argument('--work-dir', type=Path)
    a = parser.parse_args()
    repo, definitions = a.checkout.resolve(), a.definition_inputs.resolve()
    files = read_json(PACKAGE / 'PACKAGE_FILES.json')['files']
    requirements = read_json(PACKAGE / 'REPOSITORY-REQUIREMENTS.json')
    external = read_json(PACKAGE / 'INPUT-REQUIREMENTS.json')
    tracked = {}
    def track(path, row=None):
        path = path.resolve(); info = verify(path, row) if row else identity(path)
        tracked[str(path)] = info
    for row in files: track(repo / relative(row['path']), row)
    track(PACKAGE / 'PACKAGE_FILES.json')
    # These four exact Shared dependencies are compiled directly, not substituted.
    dependencies = [row for row in requirements['originalDependencies'] if row['path'].startswith('shared/')]
    assert len(dependencies) == 4
    for row in dependencies: track(repo / relative(row['path']), row)
    for row in external['definitionWitnesses']: track(definitions / relative(row['path']), row)
    if not (a.execute or a.migration_tests_only):
        print('PASS declared source and four witness pins. No build, startup, or activation performed.')
        return
    if not a.work_dir or not a.original_launch:
        parser.error('execution requires --work-dir and --original-launch')
    work = a.work_dir.resolve()
    if work.exists() or work == repo or repo in work.parents or definitions in work.parents:
        raise ValueError('fresh output outside the repository and witness input tree required')
    original = a.original_launch.resolve(); track(original)
    work.mkdir(parents=True, exist_ok=False)
    if a.migration_tests_only:
        _, count = migration_tests(repo, original, definitions, work / 'migration')
        assert all(identity(Path(p)) == row for p, row in tracked.items())
        dump(work / 'result.json', {'status': 'PASS', 'migrationCases': count, 'inputsUnchanged': True})
        return
    for key in ['dotnet', 'host_bin', 'host_manifest', 'host_identity', 'maps', 'navigation']:
        if getattr(a, key) is None: parser.error('--execute requires --' + key.replace('_', '-'))
    dotnet = a.dotnet.resolve(); host = a.host_bin.resolve()
    track(dotnet); track(a.host_manifest); track(a.host_identity)
    host_rows = read_json(a.host_manifest)
    if len({row['path'] for row in host_rows}) != len(host_rows): raise ValueError('duplicate Host manifest path')
    for row in host_rows: track(host / relative(row['path']), row)
    dll_rows = {row['path']: row for row in host_rows if row['path'].endswith('.dll')}
    pdb_rows = {row['path']: row for row in host_rows if row['path'].endswith('.pdb')}
    audit = read_json(a.host_identity)
    if not audit['success'] or audit['errors'] or len(dll_rows) != 71 or len(pdb_rows) != 71 or len(audit['assemblies']) != 71:
        raise ValueError('independently audited 71-product Host closure required')
    for assembly in audit['assemblies']:
        assert dll_rows[assembly['name'] + '.dll']['sha256'] == assembly['dllSha256']
        assert pdb_rows[assembly['name'] + '.pdb']['sha256'] == assembly['pdbSha256']
    track(a.maps, external['mapsPackage'])
    nav_pin = next(row for row in external['tcpFixtureFiles'] if row['path'] == 'client/assets/maps/10008_quanzhoufuxi/navigation.json.gz')
    track(a.navigation, nav_pin)
    launch = read_json(original)
    for key in ['visualCatalogPath', 'visualEvidencePath']: track(Path(launch[key]))
    for row in launch['looseFiles']:
        path = Path(row['path']); info = identity(path)
        if info['sha256'] != row['sha256']: raise ValueError('launch loose input mismatch')
        track(path)
    dump(work / 'inputs-before.json', tracked)
    private_repo = work / 'repo'; private_host = work / 'host'
    for row in files + dependencies:
        relative_path = relative(row['path']); dest = private_repo / relative_path
        dest.parent.mkdir(parents=True, exist_ok=True); shutil.copyfile(repo / relative_path, dest)
    manifest_dest = private_repo / 'tools/source-map-runtime-bindings/PACKAGE_FILES.json'
    shutil.copyfile(PACKAGE / 'PACKAGE_FILES.json', manifest_dest)
    for row in host_rows:
        dest = private_host / relative(row['path']); dest.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(host / relative(row['path']), dest)
    repo_before = {str(p.relative_to(private_repo)): identity(p) for p in private_repo.rglob('*') if p.is_file()}
    env = {k: v for k, v in os.environ.items() if not k.startswith(('DOTNET_', 'COMPlus_', 'MSBUILD', 'MSBuild'))}
    env.update(DOTNET_ROOT=str(dotnet.parent), DOTNET_CLI_TELEMETRY_OPTOUT='1', DOTNET_NOLOGO='1',
        DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1', DOTNET_GENERATE_ASPNET_CERTIFICATE='false',
        DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='1', MSBUILDDISABLENODEREUSE='1', LANG='C.UTF-8', LC_ALL='C.UTF-8')
    for key in ['HOME', 'DOTNET_CLI_HOME', 'NUGET_PACKAGES', 'NUGET_SCRATCH', 'NUGET_HTTP_CACHE_PATH', 'TMPDIR']:
        path = work / 'environment' / key.lower(); path.mkdir(parents=True); env[key] = str(path)
    steps = []
    def step(command, name, timeout=240):
        start = time.monotonic(); dump(work / (name + '-command.json'), [str(x) for x in command])
        with (work / (name + '.log')).open('w', encoding='utf-8') as log:
            process = subprocess.Popen([str(x) for x in command], cwd=private_repo / 'tools/source-map-runtime-bindings',
                env=env, stdout=log, stderr=subprocess.STDOUT, start_new_session=True)
            try: code = process.wait(timeout=timeout)
            except subprocess.TimeoutExpired:
                os.killpg(process.pid, signal.SIGKILL); process.wait(); code = 124
            finally:
                try: os.killpg(process.pid, signal.SIGTERM)
                except ProcessLookupError: pass
        record = {'name': name, 'exit': code, 'seconds': round(time.monotonic() - start, 3)}
        steps.append(record); dump(work / 'steps.json', steps)
        if code: raise RuntimeError('step failed; see retained log: ' + name)
    def build(relative_project, name, extra=()):
        step([dotnet, 'build', private_repo / relative_project, '-c', 'Debug', '--configfile',
            private_repo / 'tools/source-map-runtime-bindings/NuGet.Config', '--artifacts-path', work / 'artifacts',
            '--disable-build-servers', '-m:1', '-nodeReuse:false', '-p:UseSharedCompilation=false',
            '-p:NuGetAudit=false', '-v:normal', *extra], name)
        log = (work / (name + '.log')).read_text()
        if '0 Warning(s)' not in log or '0 Error(s)' not in log: raise RuntimeError('expected clean build summary: ' + name)
    def built_dll(name):
        matches = [p for p in (work / 'artifacts/bin').rglob(name) if 'ref' not in p.parts]
        if len(matches) != 1: raise ValueError('ambiguous build output: ' + name)
        return matches[0]
    status = 'FAIL'; failure = None
    try:
        step([dotnet, '--version'], 'sdk-version', 30)
        if (work / 'sdk-version.log').read_text().strip() != '8.0.426': raise ValueError('recorded SDK 8.0.426 required')
        schema2, migration_count = migration_tests(private_repo, original, definitions, work / 'migration')
        build('tests/SourceMapDefinitions/SourceMapDefinitions.Tests.csproj', 'definition-build')
        step([dotnet, built_dll('SourceMapDefinitions.Tests.dll'), definitions, work / 'definition-result.json'], 'definition-tests')
        build('tests/SourceRuntimeMapBindings/RuntimeMapBindings.Tests.csproj', 'binding-build')
        step([dotnet, built_dll('RuntimeMapBindings.Tests.dll'), definitions,
            private_repo / 'config/new-source-runtime-map-bindings-v1.json', work / 'binding-scratch', work / 'binding-result.json'], 'binding-tests')
        build('tests/SourceRuntimeBindingStartup/SourceRuntimeBindingStartup.csproj', 'startup-build', ['-p:HostBin=' + str(private_host)])
        test = built_dll('SourceRuntimeBindingStartup.Tests.dll')
        shutil.copyfile(test, private_host / test.name); shutil.copyfile(test.with_suffix('.pdb'), private_host / test.with_suffix('.pdb').name)
        step([dotnet, 'exec', '--depsfile', private_host / 'Jianxia2.BusinessHost.deps.json', '--runtimeconfig',
            private_host / 'Jianxia2.BusinessHost.runtimeconfig.json', private_host / test.name,
            schema2, a.maps.resolve(), a.navigation.resolve(), work / 'startup-result'], 'startup-tests')
        definition = read_json(work / 'definition-result.json'); binding = read_json(work / 'binding-result.json')
        startup = read_json(work / 'startup-result/summary.json')
        assert definition['checks'] == 5231 and definition['requiredRejections'] == 46
        assert binding['checks'] == 2862 and binding['rejections'] == 758
        assert startup['checks'] == 29 and startup['rejected'] == 9 and startup['openedHostListener'] is False
        assert {str(p.relative_to(private_repo)): identity(p) for p in private_repo.rglob('*') if p.is_file()} == repo_before
        for row in host_rows: verify(private_host / relative(row['path']), row)
        assert {str(p.relative_to(private_host)) for p in private_host.rglob('*') if p.is_file()} == {r['path'] for r in host_rows} | {'SourceRuntimeBindingStartup.Tests.dll', 'SourceRuntimeBindingStartup.Tests.pdb'}
        status = 'PASS'
    except BaseException as error:
        failure = type(error).__name__ + ': ' + str(error)
        raise
    finally:
        after = {path: identity(Path(path)) for path in tracked}; dump(work / 'inputs-after.json', after)
        unchanged = after == tracked
        if not unchanged: status = 'FAIL'
        dump(work / 'result.json', {'status': status, 'steps': steps, 'frozenInputs': len(tracked), 'inputsUnchanged': unchanged,
            'failure': failure, 'hostRebuilt': False, 'priorAuditedHostAssemblies': 71,
            'tcpRepeated': False, 'godotUiRun': False, 'runtimeMapActivationChanged': False})
        if not unchanged: raise RuntimeError('frozen input changed')

if __name__ == '__main__':
    main()
