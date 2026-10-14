#!/usr/bin/env python3
"""Reproduce the bounded real Host/client bootstrap; requires approved SDK/native binaries."""
import argparse, hashlib, json, os, pathlib, subprocess
from verify_results import actual, projection, self_test

ROOT = pathlib.Path(__file__).resolve().parents[2]
PROJECT = ROOT / 'tests/MobileBootstrapHost/MobileBootstrapHost.csproj'
PROJECTION = ROOT / 'tests/MobileBootstrapHost/projection/test-projection.json'
MAP_SHA = '97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585'
NATIVE_SHA = 'bc11d3d25ae0ebb02032b9a0c576bb4d2095d5a09b07c7e32cceef6a50d3ae51'
DISPLAY_SHA = '84969d34e014c9861f85dbff4eaa14ee265b8b9fe1d620b6fe4d6cb6a758b40e'

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def require(condition, message):
    if not condition:
        raise RuntimeError(message)

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--sdk-root', type=pathlib.Path, required=True)
    parser.add_argument('--native-library', type=pathlib.Path, required=True)
    parser.add_argument('--maps', type=pathlib.Path, required=True)
    parser.add_argument('--output', type=pathlib.Path, required=True)
    args = parser.parse_args()
    sdk, native, maps, output = (p.resolve() for p in (args.sdk_root, args.native_library, args.maps, args.output))
    require(not output.exists(), 'Output must be fresh; earlier results are never overwritten')
    require(native.name == 'libbusiness_lua.so' and sha(native) == NATIVE_SHA, 'Expected the verified NEW local Lua5.5.1 bridge build')
    require(sha(maps) == MAP_SHA, 'Source maps package identity differs')
    require(sha(PROJECTION.parent / 'display-projection.json') == DISPLAY_SHA, 'Source display projection changed')
    projection(PROJECTION.read_bytes())
    guard = self_test()
    output.mkdir(parents=True)
    config = output / 'NuGet.Config'
    config.write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
    env = dict(os.environ, DOTNET_CLI_HOME=str(output / 'dotnet-home'), NUGET_PACKAGES=str(output / 'nuget'),
               DOTNET_CLI_TELEMETRY_OPTOUT='1', DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1', DOTNET_NOLOGO='1',
               DOTNET_CLI_USE_MSBUILD_SERVER='0', MSBUILDDISABLENODEREUSE='1', LD_LIBRARY_PATH=str(native.parent))
    dotnet = sdk / 'dotnet'
    commands = []
    def run(name, argv):
        commands.append([str(v) for v in argv])
        result = subprocess.run(commands[-1], cwd=ROOT, env=env, text=True, capture_output=True)
        (output / name).write_text(result.stdout + result.stderr)
        require(result.returncode == 0, f'{name} failed; see the isolated output log')
        return result.stdout
    require(run('sdk-version.txt', [dotnet, '--version']).strip() == '8.0.425', 'SDK version differs from the verified build')
    results = []
    for configuration in ('Debug', 'Release'):
        tag = configuration.lower()
        run(f'build-{tag}.log', [dotnet, 'build', PROJECT, '-c', configuration, '--configfile', config,
            '-m:1', '-p:BuildInParallel=false', '-p:UseSharedCompilation=false', '--disable-build-servers'])
        dll = PROJECT.parent / 'bin' / configuration / 'net8.0/Jianxia2.BusinessHost.Tests.dll'
        client_result = json.loads(run(f'client-only-{tag}.log', [dotnet, dll, '--client-only']))
        actual(client_result, 'client')
        run(f'real-host-{tag}.log', [dotnet, dll, ROOT, maps, PROJECTION, output / f'host-{tag}'])
        report = json.loads((output / f'host-{tag}/RESULT.json').read_text())
        actual(report, 'host')
        results.append(report)
    require(not list(output.glob('**/private-save*')), 'Private test stores were not cleaned')
    for path in ROOT.glob('**/obj/project.assets.json'):
        if any(part in ('inspection-baseline', 'validation') for part in path.parts):
            continue
        assets = json.loads(path.read_text())
        require(not any(row.get('type') == 'package' for row in assets.get('libraries', {}).values()), f'Unexpected external package: {path}')
    (output / 'guard-negative-tests.json').write_text(json.dumps(guard, indent=2) + '\n')
    summary = dict(status='PASS', clientFixtureTestsEach=21, configurations=['Debug', 'Release'], realHostTestsEach=min(r['tests'] for r in results),
                   nativeSha256=sha(native), mapsSha256=sha(maps), sourceDisplayProjectionSha256=DISPLAY_SHA,
                   testProjectionSha256=sha(PROJECTION), commands=commands,
                   scope='Real managed Host/TCP/native bridge and production GameConnection; headless-only bounded bootstrap; no Godot render claim')
    (output / 'REPRODUCTION_RESULT.json').write_text(json.dumps(summary, indent=2) + '\n')
    print(json.dumps({k:v for k,v in summary.items() if k != 'commands'}, indent=2))

if __name__ == '__main__':
    main()
