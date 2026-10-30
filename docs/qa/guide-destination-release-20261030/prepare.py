from pathlib import Path
import json,hashlib
B=Path('recovery-2350');H=B/'guide-destination-release';S=B/'integration-guide-destination/stage';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
packages=['client/guide1206-destination','ui-guide1206-destination','server/guide-goal-packet-boundary','integration-guide-destination'];rows={};components=[]
for n in packages:
 p=B/n/'PUBLICATION_MANIFEST.json';m=json.loads(p.read_text());components.append({'manifest':str(p),'sha256':sha(p),'files':len(m['files'])})
 for r in m['files']:
  f=Path(r['source']);assert sha(f)==r['sha256'] and f.stat().st_size==r['bytes'],str(f)
  assert r['path'] not in rows,r['path'];rows[r['path']]=r
prod=[r for p,r in rows.items() if not p.startswith(('docs/','tests/')) and p!='README.md'];assert len(prod)==9
for r in prod:assert sha(S/r['path'])==r['sha256']
build=json.loads((B/'integration-guide-destination/BUILD_RESULT.json').read_text());assert sha(S/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll')==build['hashes']['Client']=='3e55a75911e4e853bf1dd4a22079bef8177935c31909e387cc8ca801351b5fff'
(H/'COMPONENT_ORDER.json').write_text(json.dumps(components,indent=2)+'\n');(H/'PRODUCTION_MANIFEST.json').write_text(json.dumps({'files':prod},indent=2)+'\n')
for n in ['COMPONENT_ORDER.json','prepare.py','RELEASE.md']:
 if (H/n).exists():
  f=H/n;path='docs/qa/guide-destination-release-20261030/'+n;rows[path]={'path':path,'source':str(f),'sha256':sha(f),'bytes':f.stat().st_size}
p=H/'CANDIDATE_MANIFEST.json';p.write_text(json.dumps({'scope':'HOLD actual Main. Source9/fullClient100.22/pure84/UI29/defensiveHost12; no new Host product. Historical contracts remain explicit earlier-stage evidence.','files':list(rows.values())},indent=2)+'\n');print(len(rows),sha(p))
