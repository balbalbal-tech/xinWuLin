import pathlib,json,hashlib
B=pathlib.Path('recovery-2350'); O=B/'client/wild-proximity-peer-review'; base=B/'integration-guide-destination/stage'; stage=B/'server/wild-proximity-pilot/stage'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
m=json.loads((B/'server/wild-proximity-pilot/PRODUCTION_CANDIDATE.json').read_text()); rows=[]
for f in m['files']:
 p=pathlib.Path(f['source']); assert sha(p)==f['sha256']==sha(stage/f['path'])
 if f['beforeSha256']:assert sha(base/f['path'])==f['beforeSha256']
 else:assert not (base/f['path']).exists()
 rows.append(f)
unchanged=[]
for folder in ['config/new-configured-world','server-business/Online/OrdinaryReaction','config/skill-configuration']:
 for p in sorted((base/folder).rglob('*')):
  if p.is_file():
   rel=p.relative_to(base)
   assert sha(p)==sha(stage/rel),str(rel)
   unchanged.append({'path':str(rel),'sha256':sha(p)})
for rel in ['server-business/Online/New_ConfiguredWorldHost.cs','server-business/Online/New_ConfiguredWorldHostEntry.cs']:
 if (base/rel).exists():
  assert sha(base/rel)==sha(stage/rel);unchanged.append({'path':rel,'sha256':sha(base/rel)})
(O/'AUDIT.json').write_text(json.dumps({'result':'PASS_STATIC_EXACT_INPUTS','productSources':rows,'unchangedInputs':unchanged,'runtimeExecuted':False},indent=2)+'\n')
print('PASS six candidate sources and',len(unchanged),'unchanged baseline inputs; no runtime executed')
