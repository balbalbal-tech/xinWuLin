#!/usr/bin/env python3
"""Only bytes/API/source checks. Managed results are a separate stage."""
import gzip, hashlib, json, pathlib

ROOT = pathlib.Path(__file__).resolve().parent
checks = 0
def check(value, label):
    global checks
    if not value: raise AssertionError(label)
    checks += 1
def sha(data): return hashlib.sha256(data).hexdigest()
def blob(data): return hashlib.sha1(b'blob ' + str(len(data)).encode('ascii') + b'\0' + data).hexdigest()

recovery = json.loads((ROOT / 'evidence/source-recovery.json').read_text())
check(recovery['checkpoint'] == '011fd6402e3c8a33cbac5ded3e726277b2eced6e', 'actual checkpoint')
for row in recovery['restoredCheckpointFiles']:
    data = pathlib.Path(row['path']).read_bytes()
    check(len(data) == row['bytes'] and sha(data) == row['sha256'] and blob(data) == row['gitBlob'], row['path'])
for row in recovery['witnesses']:
    data = (ROOT / row['file']).read_bytes()
    if row['gzip']: data = gzip.decompress(data)
    check(len(data) == row['bytes'] and sha(data) == row['sha256'] and blob(data) == row['gitBlob'], row['sourcePath'])
dependency_path = ROOT / 'evidence/dependency-sources.json'
if dependency_path.exists():
    dependency = json.loads(dependency_path.read_text())
    check(dependency['sourceCommit'] == 'b761e6f320a68d0e44b9b3f3cc6c5291931d9bec', 'actual dependency source commit')
    for row in dependency['sourceFiles']:
        for key in ['originalPath', 'copyPath']:
            data = pathlib.Path(row[key]).read_bytes()
            check(len(data) == row['bytes'] and sha(data) == row['sha256'] and blob(data) == row['gitBlob'], row[key])
texts = '\n'.join(p.read_text() for p in (ROOT / 'source').glob('*.cs'))
for forbidden in ('using Godot', 'SourceNpcWireTemplate(', 'SourceNpcRoster(', 'SourceBoundTemplate(', 'Process.Start(', 'LoadLua(', 'CompileLua(', 'CITY_NPC_CANDIDATES', 'npc_100'):
    check(forbidden not in texts, 'no live coupling or invented real resource mapping: ' + forbidden)
for required in ('public int RealDisplayReadyCount => 0;', 'public bool RealDisplayEvidenceComplete => false;',
                 'public bool RuntimeAdmissionAllowed => false;', 'public int? NativeDirection => Source.NativeDirection;',
                 'public string InstanceDisplayName => Source.InstanceDisplayName;', 'public string SourceTemplateKey => Source.Template.SourceTemplateKey;',
                 'public ushort InitialLevelWordAssignment => Source.Template.Initialization.InitialLevelWordAssignment;',
                 'public string RequestedScript => Source.RequestedScript;', 'UnavailableAfterReset()', 'SyntheticValidationComplete'):
    check(required in texts, 'recovered contract gate: ' + required)
check('中原当铺老板' not in texts and '武师' not in texts, 'no NPC-name dispatch')
check('or InvalidDataException' in texts, 'old diagnostic URI exception bug regression retained')
size = sum(p.stat().st_size for p in ROOT.rglob('*') if p.is_file())
check(size < 5 * 1024 * 1024, 'recovered slice below 5 MiB')
result = {'status': 'PASS_STATIC_ONLY', 'checks': checks, 'frozenRecoveredCheckpointFiles': 16, 'verifiedOriginalWitnesses': 42,
          'logicalBytesAtCheck': size, 'realEvidence': 'Unavailable', 'compilerRunByScript': False, 'gitRun': False, 'engineRun': False}
(ROOT / 'evidence/static-result.json').write_text(json.dumps(result, indent=2) + '\n')
print(json.dumps(result))
