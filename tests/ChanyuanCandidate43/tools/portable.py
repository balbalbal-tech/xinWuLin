#!/usr/bin/env python3
"""Explicit binary-reference runner. New location is UNCOMPILED/UNRUN until separately granted."""
from pathlib import Path
import argparse, hashlib, json, os, subprocess, sys

HERE = Path(__file__).resolve().parents[1]
PROJECTS = {
    'Parent': 'Upgrade40To43/Parent/Parent.csproj',
    'Seed40': 'Upgrade40To43/Seed40/Seed40.csproj',
    'Upgrade43': 'Upgrade40To43/Upgrade43/Upgrade43.csproj',
    'CurrentV5Mingjing': 'CurrentV5Mingjing/Current43V5Mingjing.csproj',
    'ForeignCold': 'ForeignCold/Current43ForeignCold.csproj',
}

def need(value, code):
    if not value:
        raise RuntimeError(code)

def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def checked_path(value, kind):
    p = Path(value).expanduser().absolute()
    need(p.exists() and not p.is_symlink(), 'explicit_input_missing_or_symlink')
    need(p.is_dir() if kind == 'dir' else p.is_file(), 'explicit_input_kind')
    return p.resolve()

def safe_join(root, relative):
    p = Path(relative)
    need(not p.is_absolute() and '..' not in p.parts, 'relative_path_required')
    result = root / p
    need(not result.is_symlink() and result.resolve().is_relative_to(root.resolve()), 'input_path_escape')
    return result

def files(root, cs_only=False):
    got = []
    for p in root.rglob('*'):
        need(not p.is_symlink(), 'tree_symlink_forbidden')
        if p.is_file() and (not cs_only or p.suffix == '.cs' and not {'bin', 'obj'} & set(p.relative_to(root).parts)):
            got.append(p.relative_to(root).as_posix())
    return sorted(got)

def verify(roots, cold):
    source = json.loads((HERE / 'PACKAGE_SOURCE_PINS.json').read_text())
    for item in source['files']:
        p = safe_join(HERE, item['path'])
        need(p.stat().st_size == item['bytes'] and digest(p) == item['sha256'], 'portable_source_pin_mismatch')
    need(files(HERE) == sorted([x['path'] for x in source['files']] + ['PACKAGE_SOURCE_PINS.json']), 'portable_source_fileset_mismatch')
    pins = json.loads((HERE / 'INPUT_PINS.json').read_text())
    for item in pins['files']:
        if item['domain'] == 'readonly145' and not cold:
            continue
        root = roots[item['domain']]
        p = safe_join(root, item['path']) if item['path'] else root
        need(p.is_file() and p.stat().st_size == item['bytes'] and digest(p) == item['sha256'], 'production_or_private_input_pin_mismatch')
    for domain, expected in pins['fileSets'].items():
        need(files(roots[domain], domain.startswith('networking')) == expected, 'production_input_fileset_mismatch')
    return {'sourceFiles': len(source['files']), 'productionInputPins': len(pins['files']), 'coldInputChecked': cold}

def artifact_binding(artifacts):
    result = {}
    for name in PROJECTS:
        folder = artifacts / name
        need(folder.is_dir(), 'built_project_missing')
        result[name] = [{'path': rel, 'bytes': (folder / rel).stat().st_size, 'sha256': digest(folder / rel)} for rel in files(folder)]
    return result

def run():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('operation', choices=['verify', 'build', 'run-upgrade', 'run-current', 'run-cold'])
    for key in ['root40', 'root43', 'host40', 'host43', 'networking40', 'networking43', 'maps', 'native-lua-dir', 'dotnet', 'artifacts', 'evidence']:
        parser.add_argument('--' + key, required=True)
    parser.add_argument('--output')
    parser.add_argument('--readonly145')
    a = parser.parse_args()
    # All paths are public dependency/output paths. Synthetic credentials exist only in the unchanged BCL parent anonymous pipes.
    roots = {k: checked_path(getattr(a, k), 'dir') for k in ['root40', 'root43', 'host40', 'host43', 'networking40', 'networking43']}
    roots['maps'] = checked_path(a.maps, 'file')
    native = checked_path(a.native_lua_dir, 'dir')
    roots['native_lua'] = checked_path(str(native / 'libbusiness_lua.so'), 'file')
    dotnet = checked_path(a.dotnet, 'file')
    need(os.access(dotnet, os.X_OK), 'dotnet_not_executable')
    need(roots['root40'] != roots['root43'] and roots['host40'] != roots['host43'] and roots['networking40'] != roots['networking43'], 'old_new_dependencies_must_be_distinct')
    cold = a.operation == 'run-cold'
    if cold:
        need(a.readonly145 is not None, 'explicit_readonly145_required')
        roots['readonly145'] = checked_path(a.readonly145, 'dir')
    artifacts = Path(a.artifacts).absolute()
    evidence = Path(a.evidence).absolute()
    output = Path(a.output).absolute() if a.output else None
    protected = [HERE.resolve(), *[roots[k] for k in ['root40', 'root43', 'host40', 'host43', 'networking40', 'networking43']]]
    if cold:
        protected.append(roots['readonly145'])
    for location in [artifacts, evidence, *([output] if output else [])]:
        need(all(not location.resolve().is_relative_to(p) for p in protected), 'output_inside_protected_input')
    for x, y in [(artifacts, evidence), *([(artifacts, output), (evidence, output)] if output else [])]:
        need(not x.resolve().is_relative_to(y.resolve()) and not y.resolve().is_relative_to(x.resolve()), 'output_domains_must_not_overlap')
    need(not evidence.exists(), 'fresh_wrapper_evidence_required')
    evidence.mkdir(parents=True)
    original = 1
    stage = 'precheck'
    env = dict(os.environ)
    env['LD_LIBRARY_PATH'] = str(native)
    env['DOTNET_DbgEnableMiniDump'] = '0'
    def invoke(label, argv):
        nonlocal original
        with (evidence / (label + '.log')).open('x') as stream:
            result = subprocess.run(argv, stdout=stream, stderr=subprocess.STDOUT, env=env, check=False)
        (evidence / (label + '.exit')).write_text(str(result.returncode) + '\n')
        if result.returncode != 0:
            original = result.returncode if result.returncode > 0 else 128 - result.returncode
            raise RuntimeError('child_nonzero')
    try:
        (evidence / 'precheck.json').write_text(json.dumps(verify(roots, cold), indent=2) + '\n')
        if a.operation != 'verify':
            stage = 'dotnet_version'
            version = subprocess.run([str(dotnet), '--version'], stdout=subprocess.PIPE, stderr=subprocess.PIPE, env=env, check=False)
            need(version.returncode == 0 and version.stdout.strip() == b'8.0.415', 'exact_sdk_8_0_415_required')
            if a.operation == 'build':
                stage = 'build'
                need(not artifacts.exists(), 'fresh_artifacts_required')
                artifacts.mkdir(parents=True)
                for name, relative in PROJECTS.items():
                    stage = 'build_' + name
                    command = [str(dotnet), 'build', str(HERE / relative), '-m:1', '--disable-build-servers', '-p:UseSharedCompilation=false', '--nologo', '-o', str(artifacts / name), '-p:BaseIntermediateOutputPath=' + str(artifacts / 'obj' / name) + os.sep]
                    if name == 'Seed40':
                        command += ['-p:Host40Snapshot=' + str(roots['host40']), '-p:Networking40=' + str(roots['networking40'])]
                    elif name != 'Parent':
                        command += ['-p:Host43Snapshot=' + str(roots['host43'])]
                        if name != 'ForeignCold':
                            command += ['-p:Networking43=' + str(roots['networking43'])]
                    invoke(name, command)
                stage = 'bind_built_artifacts'
                (artifacts / 'BINDING.json').write_text(json.dumps({'status': 'ACTUAL_REFERENCE_BUILD_BINDING_ONLY_NOT_GAMEPLAY', 'sourcePinsSha256': digest(HERE / 'PACKAGE_SOURCE_PINS.json'), 'inputPinsSha256': digest(HERE / 'INPUT_PINS.json'), 'files': artifact_binding(artifacts)}, indent=2) + '\n')
            else:
                stage = 'verify_built_artifacts'
                binding = json.loads((artifacts / 'BINDING.json').read_text())
                need(binding['sourcePinsSha256'] == digest(HERE / 'PACKAGE_SOURCE_PINS.json') and binding['inputPinsSha256'] == digest(HERE / 'INPUT_PINS.json') and binding['files'] == artifact_binding(artifacts), 'built_artifact_binding_mismatch')
                need(output is not None and not output.exists(), 'fresh_private_output_required')
                stage = a.operation
                dll = 'Jianxia2.BusinessHost.Tests.dll'
                if a.operation == 'run-upgrade':
                    command = [str(dotnet), str(artifacts / 'Parent/Parent.dll'), str(dotnet), str(artifacts / 'Seed40' / dll), str(artifacts / 'Upgrade43' / dll), str(roots['root40']), str(roots['root43']), str(roots['maps']), str(output)]
                elif a.operation == 'run-current':
                    command = [str(dotnet), str(artifacts / 'CurrentV5Mingjing' / dll), str(roots['root43']), str(roots['maps']), str(output)]
                else:
                    command = [str(dotnet), str(artifacts / 'ForeignCold' / dll), str(roots['root43']), str(roots['maps']), str(roots['readonly145']), str(output)]
                invoke(a.operation, command)
        original = 0
    except Exception as error:
        # No arbitrary exception message, argv, secret DTO, or private save content is serialized.
        (evidence / 'wrapper-failure.json').write_text(json.dumps({'stage': stage, 'exceptionType': type(error).__name__, 'code': 'portable_operation_stopped'}) + '\n')
    finally:
        post = 1
        try:
            (evidence / 'postcheck.json').write_text(json.dumps(verify(roots, cold), indent=2) + '\n')
            post = 0
        except Exception as error:
            (evidence / 'postcheck-failure.json').write_text(json.dumps({'code': 'postcheck_failed', 'exceptionType': type(error).__name__}) + '\n')
        (evidence / 'operation.exit').write_text(str(original) + '\n')
        (evidence / 'postcheck.exit').write_text(str(post) + '\n')
        # Preserve original failure; a successful operation cannot hide failed postchecks.
        if original == 0 and post != 0:
            original = post
    return original

if __name__ == '__main__':
    try:
        exit_code = run()
    except Exception as error:
        print(json.dumps({'stage': 'public_input_validation', 'exceptionType': type(error).__name__, 'code': 'portable_preflight_stopped'}), file=sys.stderr)
        exit_code = 1
    sys.exit(exit_code)
