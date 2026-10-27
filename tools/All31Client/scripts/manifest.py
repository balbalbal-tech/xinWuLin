from pathlib import Path
import json,hashlib,xml.etree.ElementTree as E
T=Path(__file__).resolve().parents[1];R=T.parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
files=[]
for d in ['overlay','scripts','tests','evidence']:
 for p in sorted((T/d).rglob('*')):
  if p.is_file() and not any(x in ['bin','obj','__pycache__'] for x in p.relative_to(T).parts):files.append(p)
files += [T/'README.md',T/'build/source-pins.json',T/'build/actual-compile-inputs.txt',T/'build/actual-reference-inputs.txt',T/'build/actual-resource-inputs.txt']
entries=[{'path':str(p.relative_to(T)),'bytes':p.stat().st_size,'sha256':sha(p)} for p in files]
refs=[R/'new-world-source-motion-host-r2-20261026/manifest.json',R/'new-world-all31-combat-host-20261026/overlay/shared/New_ConfiguredAll31CombatProtocol.cs',R/'new-world-all31-combat-host-20261026/overlay/shared/New_ConfiguredWorldContract.cs',R/'new-world-all31-combat-host-20261026/build/shared/bin/Release/net8.0/Jianxia2.Shared.dll',R/'new-world-all31-combat-host-20261026/overlay/config/new-configured-world/all31-monster-registry.v1.json']
assert all(p.exists() for p in refs),refs
for p in (T/'overlay/client').rglob('*.cs'):assert p.read_bytes()==(T/'build/client'/p.relative_to(T/'overlay/client')).read_bytes()
log=(T/'evidence/client-build.log').read_text();assert 'Build succeeded.' in log and '0 Warning(s)' in log and '0 Error(s)' in log
root=E.parse(T/'build/client/Client.csproj').getroot()
m={'kind':'isolated All31 client actual compiled source overlay; no engine claim','productionOverlayFiles':len(list((T/'overlay/client').rglob('*.cs'))),'compileInputs':len(root.findall('.//Compile')),'embeddedInputs':len(root.findall('.//EmbeddedResource')),'pureAssertions':619,'staticChecks':16,'runtimeExtra':'explicit config/new-configured-world/all31-monster-registry.v1.json pinned a679; no added art/model','entries':entries,'dependencies':[{'path':str(p.relative_to(R)),'bytes':p.stat().st_size,'sha256':sha(p)} for p in refs],'serverAuthorityAssembliesReferenced':False,'engineExecuted':False,'totalBytes':sum(e['bytes'] for e in entries)}
p=T/'manifest.json';p.write_text(json.dumps(m,ensure_ascii=False,indent=2)+'\n');print(len(entries),m['totalBytes'],sha(p))
