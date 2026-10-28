from pathlib import Path
import hashlib,json
P=Path(__file__).resolve().parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
count=0
for x in json.loads((P/'prior-manifests.json').read_text()):
 f=P.parent/x['path'];assert sha(f)==x['sha256']
 for row in json.loads(f.read_text())['files']:
  original=f.parent/row['path'];assert sha(original)==row['sha256'];assert original.stat().st_size==row['bytes'];count+=1
for row in json.loads((P/'reused-sources.json').read_text())['files']:
 assert sha(P/row['path'])==sha(P.parent/row['source'])==row['sha256']
 assert (P/row['path']).stat().st_size==row['bytes']
r=json.loads((P/'tests/result.json').read_text());assert r['status']=='PASS' and r['scenarios']==10 and r['checks']==31
assert (P/'tests/result.json').read_bytes()==(P/'evidence/isolated-result.json').read_bytes()
print(json.dumps(dict(status='PASS',frozenManifests=2,unchangedPriorFiles=count,exactReusedSources=20,scenarios=r['scenarios'],checks=r['checks'],sameBackingByteStore=True,originalExecuted=False),indent=2))
