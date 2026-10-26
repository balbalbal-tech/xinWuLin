#!/usr/bin/env python3
"""Offline source/scene-double/API-metadata review. Never starts Godot or a listener."""
from pathlib import Path
import argparse
import hashlib
import json
import os
import re
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
REFERENCE = json.loads((HERE / 'reference.json').read_text(encoding='utf-8'))
PATHS = [entry['path'] for entry in REFERENCE['files']]


def sha(data):
    return hashlib.sha256(data).hexdigest()


def source_hash(path):
    return sha(path.read_text(encoding='utf-8').encode('utf-8'))


def read(path):
    return path.read_text(encoding='utf-8')


def write(path, text):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding='utf-8', newline='\n')


def apply_patch(originals, patch):
    """Strict in-memory unified-diff application; no filesystem target or patch executable."""
    files = dict(originals)
    lines = patch.splitlines(keepends=True)
    i = 0
    while i < len(lines):
        if not lines[i].startswith('--- a/'):
            raise ValueError('Unexpected patch header')
        name = lines[i][6:].rstrip('\n')
        i += 1
        if lines[i] != '+++ b/' + name + '\n' or name not in files:
            raise ValueError('Patch target is not a declared source file')
        i += 1
        original = files[name].splitlines(keepends=True)
        output, cursor = [], 0
        while i < len(lines) and lines[i].startswith('@@ '):
            match = re.match(r'@@ -(\d+)(?:,(\d+))? \+(\d+)(?:,(\d+))? @@', lines[i])
            if match is None:
                raise ValueError('Invalid unified-diff hunk')
            start = int(match.group(1)) - 1
            if start < cursor:
                raise ValueError('Overlapping patch hunks')
            output.extend(original[cursor:start])
            cursor = start
            i += 1
            removed = added = 0
            while i < len(lines) and not lines[i].startswith(('@@ ', '--- a/')):
                marker, content = lines[i][0], lines[i][1:]
                if marker in ' -':
                    if cursor >= len(original) or original[cursor] != content:
                        raise ValueError('Patch context differs: ' + name)
                    cursor += 1
                    removed += 1
                if marker in ' +':
                    output.append(content)
                    added += 1
                if marker not in ' +-':
                    raise ValueError('Unsupported patch content')
                i += 1
            if removed != int(match.group(2) or 1) or added != int(match.group(4) or 1):
                raise ValueError('Patch hunk count mismatch')
        output.extend(original[cursor:])
        files[name] = ''.join(output)
    return files


def merge_check():
    original = {name: read(HERE / 'baseline' / Path(name).name) for name in PATHS}
    for entry in REFERENCE['files']:
        assert sha(original[entry['path']].encode()) == entry['baselineSha256'], 'Baseline snapshot drift'
    presentation = read(HERE / 'patches/presentation-picking.patch')
    full = apply_patch(apply_patch(original, presentation), read(HERE / 'patches/main-full.patch'))
    themed = dict(original)
    main = 'client/Business/New_ConfiguredWorldMain.cs'
    themed[main] = themed[main].replace('var header=new HBoxContainer{Position=new Vector2(12,12)}',
                                      'var header=new HBoxContainer{Position=new Vector2(12,12),Theme=Ui.MakeTheme()}')
    clear_only = apply_patch(apply_patch(themed, presentation), read(HERE / 'patches/main-clear-only.patch'))
    assert full == clear_only, 'Two merge routes disagree'
    for entry in REFERENCE['files']:
        assert sha(full[entry['path']].encode()) == entry['revisedSha256'], 'Revised snapshot drift'
    return full, {'variants': ['base', 'header-already-applied'], 'exactReviewedSnapshotMatch': True,
                  'backend': 'strict in-memory unified-diff application', 'externalPatchExecutable': False,
                  'targetFilesystemWrites': False}


def extract_clear(controller):
    start = controller.index('    private void ClearWorld()')
    end, depth = controller.index('{', start) + 1, 1
    while depth:
        if controller[end] == '{': depth += 1
        elif controller[end] == '}': depth -= 1
        end += 1
    return controller[start:end]


def discover_sdk(dotnet):
    result = subprocess.run([dotnet, '--list-sdks'], capture_output=True, text=True, check=True)
    candidates = []
    for line in result.stdout.splitlines():
        match = re.match(r'(8\.\d+\.\d+) \[(.+)\]', line)
        if match:
            candidates.append((tuple(map(int, match.group(1).split('.'))), match.group(1), Path(match.group(2))))
    if not candidates:
        raise RuntimeError('An installed .NET 8 SDK is required; this runner never downloads SDKs/packages')
    _, version, directory = max(candidates)
    root = directory.parent
    compiler = directory / version / 'Roslyn/bincore/csc.dll'
    packs = list((root / 'packs/Microsoft.NETCore.App.Ref').glob('8.*/ref/net8.0'))
    if not compiler.is_file() or not packs:
        raise RuntimeError('Installed SDK does not provide the required local .NET 8 compiler/reference pack')
    refdir = max(packs, key=lambda p: tuple(map(int, p.parent.parent.name.split('.'))))
    runtimes = subprocess.run([dotnet, '--list-runtimes'], capture_output=True, text=True, check=True).stdout
    versions = re.findall(r'^Microsoft.NETCore.App (8\.\d+\.\d+) ', runtimes, re.M)
    if not versions:
        raise RuntimeError('An installed .NET 8 runtime is required')
    runtime = max(versions, key=lambda v: tuple(map(int, v.split('.'))))
    return compiler, sorted(refdir.glob('*.dll')), version, refdir.parent.parent.name, runtime


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--repo', type=Path, default=HERE.parent.parent)
    parser.add_argument('--dotnet', default=os.environ.get('DOTNET_HOST_PATH', 'dotnet'))
    parser.add_argument('--godotsharp', type=Path, help='Existing GodotSharp.dll; metadata only, never executed')
    parser.add_argument('--skip-api', action='store_true', help='Explicitly omit API compile, reported as not run')
    parser.add_argument('--presentation-dir', type=Path)
    parser.add_argument('--controller', type=Path)
    parser.add_argument('--policy', type=Path)
    parser.add_argument('--population-contract', type=Path)
    parser.add_argument('--config', type=Path)
    parser.add_argument('--use-patched-snapshot', action='store_true', help='Reconstruct the historical revised source instead of current repository source')
    parser.add_argument('--output', type=Path, help='Logs/evidence directory; defaults to repo/.artifacts/portal-presentation-review')
    args = parser.parse_args()
    repo = args.repo.resolve()
    output = (args.output or repo / '.artifacts/portal-presentation-review').resolve()
    if not args.skip_api and not args.godotsharp:
        parser.error('Supply --godotsharp PATH for API verification, or explicitly choose --skip-api')
    if args.use_patched_snapshot and (args.presentation_dir or args.controller):
        parser.error('--use-patched-snapshot cannot be combined with source/controller overrides')
    dotnet = shutil.which(args.dotnet) or args.dotnet
    compiler, refs, sdk_version, ref_version, runtime = discover_sdk(dotnet)
    policy = (args.policy or repo / 'client/Business/ConfiguredWorld/NewConfiguredPresentationPolicy.cs').resolve()
    contract = (args.population_contract or repo / 'shared/New_ConfiguredPopulationContract.cs').resolve()
    config = (args.config or repo / 'config/new-configured-world/population.v1.json').resolve()
    inputs = {'presentation-policy': policy, 'population-contract': contract, 'population-config': config}
    for role, path in inputs.items():
        if not path.is_file():
            parser.error('Missing ' + role + '; use the corresponding explicit path option')
    if not args.skip_api:
        args.godotsharp = args.godotsharp.resolve()
        if not args.godotsharp.is_file():
            parser.error('--godotsharp must point to an existing managed reference assembly')
    revised, merge = merge_check()
    output.mkdir(parents=True, exist_ok=True)
    write(output / 'merge-result.json', json.dumps(merge, indent=2) + '\n')
    summary = {'engineRun': False, 'nativeGodotLoaded': False, 'gpuRenderingVerified': False,
               'dotnetSdkVersion': sdk_version, 'net8ReferencePackVersion': ref_version,
               'net8RuntimeVersion': runtime, 'merge': merge, 'checks': {}}
    proof = {'sourceMode': 'patched-historical-snapshot' if args.use_patched_snapshot else 'repository-source',
             'inputs': [{'role': role, 'sha256': sha(path.read_bytes())} for role, path in inputs.items()],
             'harness': [{'file': name, 'sha256': sha((HERE / name).read_bytes())} for name in
                         ['Program.cs', 'Stubs.cs', 'ApiBoundaryStubs.cs', 'GlobalUsings.cs', 'run_review.py', 'reference.json']],
             'engineRun': False, 'nativeGodotLoaded': False}
    with tempfile.TemporaryDirectory(prefix='portal review-') as scratch:
        work = Path(scratch)
        substitutions = {str(work): '<temporary-build>', str(repo): '<repo>', str(HERE): '<tool>'}
        substitutions.update({str(path): '<' + role + '>' for role, path in inputs.items()})
        def redact(text):
            for source in sorted(substitutions, key=len, reverse=True):
                text = text.replace(source, substitutions[source])
            return text
        def compile_sources(name, files, executable, godot=None):
            artifact = work / name / ('check.dll')
            artifact.parent.mkdir(parents=True, exist_ok=True)
            options = ['-nologo', '-langversion:12', '-nullable:enable', '-nowarn:0414',
                       '-target:' + ('exe' if executable else 'library'), '-out:' + str(artifact)]
            options += ['-r:' + str(p) for p in refs]
            if godot: options += ['-r:' + str(godot)]
            options += [str(p) for p in files]
            rsp = artifact.parent / 'compile.rsp'
            write(rsp, '\n'.join('"' + value.replace('"', '\\"') + '"' for value in options) + '\n')
            result = subprocess.run([dotnet, str(compiler), '@' + str(rsp)], capture_output=True, text=True)
            write(output / (name + '-compile.log'), redact(result.stdout + result.stderr))
            if result.returncode:
                raise RuntimeError(name + ' compile failed; inspect output log')
            return artifact
        mode_files = {}
        for mode in ['baseline', 'fixed']:
            if mode == 'baseline':
                paths = {name: HERE / 'baseline' / Path(name).name for name in PATHS}
            elif args.use_patched_snapshot:
                paths = {name: work / 'revised' / name for name in PATHS}
                for name, path in paths.items(): write(path, revised[name])
            else:
                presentation = args.presentation_dir or repo / 'client/Business/ConfiguredWorld'
                paths = {name: (args.controller or repo / name) if name.endswith('/New_ConfiguredWorldMain.cs')
                         else presentation / Path(name).name for name in PATHS}
            for name, path in paths.items():
                if not path.is_file(): parser.error('Missing production source ' + name + '; supply source overrides or --use-patched-snapshot')
                substitutions[str(path.resolve())] = '<' + mode + ':' + name + '>'
            controller = read(paths['client/Business/New_ConfiguredWorldMain.cs'])
            method = extract_clear(controller)
            projection = next(line.strip().rstrip(',') for line in controller.splitlines() if 'roster.Where(e=>!e.Entity.IsPortal).Select' in line)
            harness = work / mode / 'MainClearHarness.cs'
            write(harness, '''using Godot;using Jianxia2.Client.Business.ConfiguredWorld;using Jianxia2.Client.World;
public class MainClearHarness:Node {
 NewConfiguredWorldPresentation? presentation;Node3D? world;MapLoader? map;ActorView? hero;Camera3D? camera;long mountedEpoch=1;bool ready=true;
 public Node3D Setup(){world=new Node3D();AddChild(world);map=new MapLoader();hero=new ActorView();camera=new Camera3D();return world;}
 public void RunClear()=>ClearWorld();public bool Reset=>world is null&&map is null&&hero is null&&camera is null&&presentation is null&&mountedEpoch==0&&!ready;
''' + method + '\n}\n')
            projection_file = work / mode / 'InputProjection.cs'
            write(projection_file, 'using Jianxia2.Client.Business.ConfiguredWorld;using Jianxia2.Shared.ConfiguredWorld;public static class InputProjection{public static IEnumerable<NewConfiguredEntityPresentation> Project(NewConfiguredEntityState[] roster)=>' + projection + ';}\n')
            presentation_sources = [paths[name] for name in PATHS if '/ConfiguredWorld/' in name]
            sources = [HERE / 'Stubs.cs', HERE / 'Program.cs', HERE / 'GlobalUsings.cs', harness,
                       policy, projection_file, contract] + presentation_sources
            artifact = compile_sources(mode, sources, True)
            write(artifact.with_suffix('.runtimeconfig.json'), json.dumps({'runtimeOptions': {'tfm': 'net8.0',
                  'framework': {'name': 'Microsoft.NETCore.App', 'version': runtime}}}))
            result = subprocess.run([dotnet, str(artifact), str(config)], capture_output=True, text=True)
            log = result.stdout + result.stderr
            write(output / (mode + '-result.log'), redact(log))
            count = re.search(r'ACTUAL_SOURCE_GRAPH_CHECKS passed=(\d+) failed=(\d+)', log)
            if count is None: raise RuntimeError(mode + ' did not reach its result; inspect output log')
            passed, failed = map(int, count.groups())
            failures = re.findall(r'^FAIL (.+)$', log, re.M)
            expected = REFERENCE[mode]
            assert (passed, failed, failures, result.returncode) == (expected['passed'], expected['failed'], expected['failedChecks'], 1 if failed else 0), mode + ' result differs from reviewed expectations'
            summary['checks'][mode] = {'passed': passed, 'failed': failed, 'expectedFailures': mode == 'baseline', 'exitCode': result.returncode}
            proof[mode] = {'sources': [{'logicalPath': name, 'normalizedLfSha256': source_hash(path),
                            'matchesReviewedSnapshot': source_hash(path) == next(e for e in REFERENCE['files'] if e['path'] == name)['baselineSha256' if mode == 'baseline' else 'revisedSha256']} for name, path in paths.items()],
                           'clearWorldSha256': sha(method.encode()), 'entryProjectionSha256': sha(projection.encode())}
            mode_files[mode] = (controller, method, presentation_sources)
            print(mode.upper() + ': ' + str(passed) + ' passed, ' + str(failed) + ' failed' + (' (expected regression reproduction)' if failed else ''))
        if args.skip_api:
            summary['checks']['api'] = {'status': 'not-run', 'reason': 'explicit --skip-api'}
            print('API: NOT RUN (explicit --skip-api)')
        else:
            controller, method, presentation_sources = mode_files['fixed']
            header = next(line.strip() for line in controller.splitlines() if 'var header=new HBoxContainer' in line)
            assert 'Theme=Ui.MakeTheme()' in header, 'Expected existing header theme'
            header_file, clear_file = work / 'api/HeaderApiCheck.cs', work / 'api/MainClearApiCheck.cs'
            write(header_file, 'using Godot;namespace HeaderCompileCheck;public static class HeaderCheck { public static HBoxContainer Build(){var canvas=new CanvasLayer();' + header + 'return header;}} internal static class Ui{public static Theme MakeTheme()=>null!;}\n')
            write(clear_file, 'using Godot;using Jianxia2.Client.Business.ConfiguredWorld;using Jianxia2.Client.World;public class MainClearApiCheck:Node{NewConfiguredWorldPresentation? presentation;Node3D? world;MapLoader? map;ActorView? hero;Camera3D? camera;long mountedEpoch;bool ready;\n' + method + '\n}\n')
            compile_sources('api', [HERE / 'ApiBoundaryStubs.cs', HERE / 'GlobalUsings.cs', policy, header_file, clear_file] + presentation_sources, False, args.godotsharp)
            summary['checks']['api'] = {'status': 'passed', 'exitCode': 0, 'realManagedMetadata': True, 'applicationBoundaryDoubles': True}
            proof['api'] = {'godotSharpSha256': sha(args.godotsharp.read_bytes()), 'headerSha256': sha(header.encode()), 'clearWorldSha256': sha(method.encode())}
            print('API: PASS (managed metadata only; native engine not loaded)')
    write(output / 'inputs.json', json.dumps(proof, indent=2) + '\n')
    write(output / 'summary.json', json.dumps(summary, indent=2) + '\n')
    print('MERGE: PASS (2 in-memory routes match reviewed snapshot; no integration target changed)')
    print('Evidence written to selected output directory; no native Godot/UI/GPU verification.')


if __name__ == '__main__':
    main()
