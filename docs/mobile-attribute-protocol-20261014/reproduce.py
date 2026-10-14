#!/usr/bin/env python3
"""Reproduce the attribute codec from published repository paths, offline and isolated."""
import argparse
import hashlib
import json
import os
import pathlib
import shutil
import subprocess
import sys

DOCS = pathlib.Path(__file__).resolve().parent
REL_DOCS = pathlib.PurePosixPath('docs/mobile-attribute-protocol-20261014')
PINNED_FIXTURE_SHA = '807f644f517d03d1afdfb69bc19bdd4c23ebbb71ad3cb9fde255330e0657355c'


def require(test, message):
    if not test:
        raise RuntimeError(message)


def verified_path(repo, row):
    name = pathlib.PurePosixPath(row['path'])
    require(not name.is_absolute() and '..' not in name.parts, 'Unsafe manifest path')
    path = repo.joinpath(*name.parts)
    require(path.resolve().is_relative_to(repo), f'Input escapes repository: {name}')
    require(path.is_file() and not path.is_symlink(), f'Missing or symbolic input: {name}')
    data = path.read_bytes()
    require(len(data) == row['bytes'], f'Input byte count changed: {name}')
    require(hashlib.sha256(data).hexdigest() == row['sha256'], f'Input SHA256 changed: {name}')
    return path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--repo-root', type=pathlib.Path, required=True)
    parser.add_argument('--sdk-root', type=pathlib.Path)
    parser.add_argument('--out', type=pathlib.Path)
    parser.add_argument('--verify-only', action='store_true')
    args = parser.parse_args()
    repo = args.repo_root.resolve()
    require(repo.is_dir(), 'Repository root is missing')
    manifest = json.loads((DOCS / 'PUBLISH_MANIFEST.json').read_text())
    inputs = manifest['publish_files'] + manifest['required_existing_files']
    for row in inputs:
        verified_path(repo, row)
    fixture = repo / str(REL_DOCS) / 'fixtures/source-cases.jsonl'
    require(hashlib.sha256(fixture.read_bytes()).hexdigest() == PINNED_FIXTURE_SHA,
            'Source fixture differs from pinned identity')
    require(sum(1 for _ in fixture.open()) == 6557, 'Source fixture coverage changed')
    require(not any(pathlib.PurePosixPath(x['path']).name == 'Shared.csproj' for x in manifest['publish_files']),
            'Broad shared project is outside this overlay')
    if args.verify_only:
        print(json.dumps({'status': 'PASS_PREFLIGHT_ONLY', 'published_files': len(manifest['publish_files']),
                          'existing_dependency_files': len(manifest['required_existing_files']),
                          'fixture_cases': 6557, 'sdk_executed': False}, indent=2))
        return
    require(args.sdk_root is not None and args.out is not None, 'Execution requires --sdk-root and a fresh --out')
    sdk = args.sdk_root.resolve()
    dotnet = sdk / 'dotnet'
    require(dotnet.is_file(), 'SDK dotnet executable is missing')
    output = args.out.absolute()
    require(not output.exists(), 'Output path must not exist; no reuse or cleanup of old results')
    require(not output.resolve().is_relative_to(repo) and not repo.is_relative_to(output.resolve()),
            'Output and repository paths must not contain each other')
    output.mkdir(parents=True)
    tree = output / 'build-tree'
    # Only the three standard projects are staged. No Host or broad Shared.csproj build.
    for row in inputs:
        name = row['path']
        if not name.startswith(('shared/MobileAttributeProtocol/', 'shared/MobileWorldProtocol/',
                                'tests/MobileAttributeProtocol.Tests/')):
            continue
        source = verified_path(repo, row)
        target = tree / name
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, target)
    environment = os.environ.copy()
    environment.update(DOTNET_ROOT=str(sdk), DOTNET_CLI_HOME=str(output / 'dotnet-home'),
                       NUGET_PACKAGES=str(output / 'nuget'), DOTNET_CLI_TELEMETRY_OPTOUT='1',
                       DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1', DOTNET_NOLOGO='1',
                       MSBUILDDISABLENODEREUSE='1', DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER='1')
    commands = []

    def run(argv, log):
        commands.append(argv)
        result = subprocess.run(argv, cwd=tree, env=environment, text=True,
                                stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
        (output / log).write_text(result.stdout)
        require(result.returncode == 0, f'Command failed; see {output / log}')
        return result.stdout

    version = run([str(dotnet), '--version'], 'sdk-version.txt').strip()
    require(version == '8.0.425', 'This proof is pinned to .NET SDK8.0.425')
    project = tree / 'tests/MobileAttributeProtocol.Tests/MobileAttributeProtocol.Tests.csproj'
    run([str(dotnet), 'restore', str(project), '--configfile', str(repo / str(REL_DOCS) / 'offline.NuGet.Config'),
         '--disable-parallel'], 'restore.log')
    comparisons = []
    for configuration in ('Debug', 'Release'):
        name = configuration.lower()
        run([str(dotnet), 'build', str(project), '-c', configuration, '--no-restore', '-m:1',
             '-p:BuildInParallel=false', '--disable-build-servers',
             '-p:UseSharedCompilation=false', '-p:CheckForOverflowUnderflow=true', '-nodeReuse:false'],
            f'build-{name}.log')
        dll = tree / f'tests/MobileAttributeProtocol.Tests/bin/{configuration}/net8.0/MobileAttributeProtocol.Tests.dll'
        actual = output / f'actual-{name}.jsonl'
        run([str(dotnet), str(dll), str(fixture), str(actual)], f'test-{name}.log')
        comparison = run([sys.executable, str(repo / str(REL_DOCS) / 'tests/compare_actual.py'), str(actual)],
                         f'compare-{name}.json')
        comparisons.append(json.loads(comparison))
    assets = []
    for asset in sorted(tree.glob('**/obj/project.assets.json')):
        metadata = json.loads(asset.read_text())
        packages = [name for name, value in metadata['libraries'].items() if value['type'] == 'package']
        require(not packages, f'External package appeared: {asset}')
        assets.append(str(asset.relative_to(tree)))
    require(len(assets) == 3, 'Expected exactly three project asset graphs')
    # Recheck source identity after execution, without writing any repository file.
    for row in inputs:
        verified_path(repo, row)
    report = {'status': 'PASS', 'sdk_version': version, 'configurations': ['Debug', 'Release'],
              'comparisons': comparisons, 'package_count': 0, 'assets': assets,
              'repository_inputs_unchanged': True, 'commands': commands,
              'original_GS_executed': False, 'scope': 'Three isolated protocol/test projects only'}
    (output / 'REPRODUCTION_RESULT.json').write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps(report, indent=2))


if __name__ == '__main__':
    main()
