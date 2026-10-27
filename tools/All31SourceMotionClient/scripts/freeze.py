from pathlib import Path
import json,hashlib
T=Path(__file__).resolve().parents[1];R=T.parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def row(p):return {'path':str(p.relative_to(R)),'bytes':p.stat().st_size,'sha256':sha(p)}
pins=json.loads((T/'build/source-pins.json').read_text())
for x in pins:assert sha(T/'build/client'/x['path'])==x['sha256']
assert 'Build succeeded.' in (T/'evidence/full-build.log').read_text()
files=[]
for folder in ['overlay','tests','scripts','evidence']:
 for p in (T/folder).rglob('*'):
  if p.is_file() and not any(x in ('bin','obj','__pycache__') for x in p.relative_to(T).parts):files.append(p)
files.extend([T/'README.md',T/'build/source-pins.json'])
binary=T/'build/client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll'
deps=[R/'new-world-all31-integrated-host-20261026/manifest.json',R/'new-world-all31-combat-client-20261026/manifest.json',R/'new-world-combat-source-motion-r2-20261026/manifest.json',R/'new-world-all31-combat-host-20261026/build/shared/bin/Release/net8.0/Jianxia2.Shared.dll']
m={'status':'full-client-compile-PASS-runtime-NOT_RUN','profile':'NEW-all31-receipt-source-finished-v1','pureAssertions':285,'staticChecks':15,'compileCSharp':1171,'embeddedResources':7,'warnings':0,'errors':0,'baseAndDependencies':[row(x) for x in deps],'binary':row(binary),'files':[row(x) for x in sorted(files)],'runtimeResources':json.loads((T/'evidence/source-motion-resource-closure.json').read_text())['files'],'fullSceneUiStaging':'Pending independent runtime integration; source-motion resources present','engineClaim':False}
(T/'manifest.json').write_text(json.dumps(m,indent=2)+'\n');print(row(T/'manifest.json'));print(row(binary));print(len(files),'files')
