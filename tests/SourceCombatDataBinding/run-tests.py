#!/usr/bin/env python3
"""Run the unchanged A0 assertions against pinned prebuilt parent assemblies."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--baseline-binaries', required=True, type=Path)
parser.add_argument('--output', required=True, type=Path, help='New directory outside the repository; retained for inspection.')
parser.add_argument('--dotnet', default=os.environ.get('DOTNET', 'dotnet'))
args = parser.parse_args()
here = Path(__file__).resolve().parent
repo = here.parents[1]
binary = args.baseline_binaries.resolve()
output = args.output.resolve()
if output == repo or repo in output.parents or output == binary or binary in output.parents:
    parser.error('--output must be outside the repository and baseline assembly directory')
if output.exists():
    parser.error('--output must not already exist; prior evidence is never overwritten')
pins = json.loads((here / 'INPUT_PINS.json').read_text())
sha = lambda data: hashlib.sha256(data).hexdigest()
for relative, expected in pins['repositoryInputs'].items():
    if sha((repo / relative).read_bytes()) != expected:
        raise SystemExit('Pinned input mismatch: ' + relative)
for name, expected in pins['baselineAssemblies'].items():
    data = (binary / name).read_bytes()
    if len(data) != expected['bytes'] or sha(data) != expected['sha256']:
        raise SystemExit('Pinned parent assembly mismatch: ' + name)
output.mkdir(parents=True)
for name in ['fixtures', 'evidence', 'logs']:
    (output / name).mkdir()
shutil.copyfile(here / 'fixtures/npcs.original.txt.gz', output / 'fixtures/npcs.original.txt.gz')
for name in ['source-monster-visual-adapter-v1.json', 'source-monster-visual-evidence-v1.json']:
    shutil.copyfile(repo / 'config' / name, output / 'fixtures' / name)
env = dict(os.environ, DOTNET_CLI_HOME=str(output / '.dotnet-home'),
           DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1', DOTNET_CLI_TELEMETRY_OPTOUT='1',
           DOTNET_GENERATE_ASPNET_CERTIFICATE='false', MSBUILDDISABLENODEREUSE='1')
build = [args.dotnet, 'build', str(here / 'SourceCombatDataBinding.Tests.csproj'),
         '--configfile', str(here / 'NuGet.Config'), '-m:1', '-v:minimal',
         '-p:UseSharedCompilation=false', '-p:BuildProjectReferences=false',
         '-p:BaselineBinaryRoot=' + str(binary),
         '-p:BaseIntermediateOutputPath=' + str(output / 'obj') + os.sep,
         '-p:BaseOutputPath=' + str(output / 'build') + os.sep]
def execute(command, log_name):
    with (output / 'logs' / log_name).open('w') as log:
        result = subprocess.run(command, env=env, cwd=repo, stdout=log, stderr=subprocess.STDOUT)
    if result.returncode:
        raise SystemExit('Command failed (' + str(result.returncode) + '); inspect ' + str(output / 'logs' / log_name))
execute(build, 'build.log')
execute([args.dotnet, str(output / 'build/Debug/net8.0/SourceCombatDataBinding.Tests.dll'), str(output)], 'test.log')
result = json.loads((output / 'evidence/test-result.json').read_text())
if result['checks'] != 432 or result['result'] != 'PASS_READ_ONLY_A0' or not result['capabilitiesAllFalse']:
    raise SystemExit('Unexpected A0 result')
for name, expected in pins['baselineAssemblies'].items():
    copied = output / 'build/Debug/net8.0' / name
    if sha(copied.read_bytes()) != expected['sha256']:
        raise SystemExit('Executed dependency differs from pinned parent: ' + name)
receipt = {'result': 'PASS_PORTABLE_A0', 'checks': 432,
           'productionSha256': pins['repositoryInputs']['shared/SourceWorld/SourceCombatDataBinding.cs'],
           'testProgramSha256': pins['repositoryInputs']['tests/SourceCombatDataBinding/Program.cs'],
           'baselineAssemblies': pins['baselineAssemblies'], 'fullProductBuildRun': False,
           'routing': pins['routingFixture'], 'allGameplayCapabilities': False}
(output / 'PORTABLE_RESULT.json').write_text(json.dumps(receipt, indent=2) + '\n')
print(json.dumps(receipt))
