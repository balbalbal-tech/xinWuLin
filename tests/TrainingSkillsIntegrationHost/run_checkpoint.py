#!/usr/bin/env python3
"""Run one serialized validation command with exact source/binary evidence."""
from pathlib import Path
from datetime import datetime, timezone
import hashlib, json, os, subprocess, sys, time

ROOT = Path(__file__).resolve().parents[2]
if len(sys.argv) < 4:
    raise SystemExit('usage: run_checkpoint.py RESULT_DIRECTORY LABEL COMMAND...')
out = Path(sys.argv[1]).resolve(); out.mkdir(parents=True, exist_ok=True)
label = sys.argv[2]; command = sys.argv[3:]
tools = json.loads((ROOT.parent/'analysis-inputs/player-onboarding-20261006/ADVENTURE_TOOLS.json').read_text())
environment = dict(os.environ); environment.update(tools['environment'])
environment['PATH'] = str(Path(tools['dotnet']).parent) + os.pathsep + environment.get('PATH', '')
environment['DOTNET_CLI_TELEMETRY_OPTOUT'] = '1'
environment['DOTNET_SKIP_FIRST_TIME_EXPERIENCE'] = '1'
if command[0] == 'dotnet': command[0] = tools['dotnet']
native = Path(tools['native']).read_bytes()
assert hashlib.sha256(native).hexdigest() == tools['nativeSha256'], 'native library identity changed'

def hashes(paths):
    result=[]
    for path in sorted(set(paths)):
        if path.is_file():
            data=path.read_bytes()
            result.append(dict(path=str(path.relative_to(ROOT)), bytes=len(data), sha256=hashlib.sha256(data).hexdigest()))
    return result

def sources():
    source=[]
    for folder in ['server-business/Online', 'server-business/ModernLua', 'shared', 'client', 'tests/CityTour', 'tests/StarterStory',
                   'tests/CityTourHost', 'tests/StarterStoryHost', 'tests/StarterStoryClientWire', 'tests/AdventureClientWire',
                   'tests/CombatSkillHost','tests/CombatSkillClientWire','tests/CitySkillIntegration',
                   'tests/MergedGameplayHost','tests/TrainingSkillsIntegrationHost','tests/StarterTrainingHost','tests/StarterTrainingClient','tests/ActiveSkillHost','tests/FemaleCreationStory','tests/FemaleClientWire','server',
                   'server/GS/PassiveRegeneration1228','server/GS/PassiveAdmission1228','server/GS/Lifecycle','server/GS/AttributeFreshReset']:
        for path in (ROOT/folder).rglob('*'):
            if any(part in {'bin','obj','runtime','.godot','__pycache__','evidence'} or 'results' in part for part in path.relative_to(ROOT).parts):
                continue
            if path.is_file(): source.append(path)
    return source
before=hashes(sources())
(out/(label+'-source-before.json')).write_text(json.dumps(before,indent=2)+'\n')
started=datetime.now(timezone.utc).isoformat(); at=time.monotonic()
with (out/(label+'.log')).open('w') as log:
    run=subprocess.run(command,cwd=ROOT,env=environment,stdout=log,stderr=subprocess.STDOUT)
after=hashes(sources())
(out/(label+'-source-after.json')).write_text(json.dumps(after,indent=2)+'\n')
binaries=[]
for folder in ['server-business/Online/bin','server-business/ModernLua/bin','shared/bin','client/.godot/mono/temp/bin',
               'tests/CityTour/bin','tests/StarterStory/bin','tests/CityTourHost/bin','tests/StarterStoryHost/bin',
               'tests/StarterStoryClientWire/bin','tests/AdventureClientWire/bin','tests/CombatSkillHost/bin','tests/CombatSkillClientWire/bin',
               'tests/MergedGameplayHost/bin','tests/TrainingSkillsIntegrationHost/bin','tests/StarterTrainingHost/bin','tests/StarterTrainingClient/bin','tests/ActiveSkillHost/bin','tests/FemaleCreationStory/bin','server/bin',
               'server/GS/PassiveRegeneration1228/bin','server/GS/PassiveAdmission1228/bin','server/GS/Lifecycle/bin','server/GS/AttributeFreshReset/bin']:
    binaries += [p for p in (ROOT/folder).rglob('*') if p.is_file() and (p.suffix in {'.dll','.pdb','.so','.json'} or p.name.startswith('Jianxia2.'))]
(out/(label+'-binaries.json')).write_text(json.dumps(hashes(binaries),indent=2)+'\n')
result=dict(label=label,command=command,startedUtc=started,elapsedSeconds=round(time.monotonic()-at,3),exitCode=run.returncode,
            sourceUnchanged=before==after,sourceFiles=len(before),originalGsExecuted=False,godotExecuted="godot" in Path(command[0]).name.lower())
result['nativeLibrarySha256'] = tools['nativeSha256']
(out/(label+'-result.json')).write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps(result));print('\n'.join((out/(label+'.log')).read_text().splitlines()[-45:]))
raise SystemExit(run.returncode if before==after else 99)
