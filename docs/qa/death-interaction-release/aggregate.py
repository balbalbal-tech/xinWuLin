import pathlib,json,hashlib
R=pathlib.Path('recovery-2350');D=R/'death-interaction-release'
inputs=json.loads((D/'packages.json').read_text())
rows={}; receipts=[]
def row(path,source):
 b=pathlib.Path(source).read_bytes()
 return dict(path=path,source=source,bytes=len(b),sha256=hashlib.sha256(b).hexdigest(),gitBlob=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest())
for p in inputs:
 raw=(R/p).read_bytes();d=json.loads(raw);fs=d if isinstance(d,list) else d['files']
 receipts.append(dict(source=str(R/p),sha256=hashlib.sha256(raw).hexdigest(),files=len(fs)))
 for f in fs:
  x=row(f['path'],f['source']);assert x['sha256']==f['sha256'],f
  for k in ['bytes','gitBlob']:
   if k in f:assert x[k]==f[k],f
  assert not pathlib.PurePosixPath(x['path']).is_absolute() and '..' not in pathlib.PurePosixPath(x['path']).parts
  assert 'ordinary-death-owner' not in x['path'] and 'ordinary-death-display' not in x['path'],x
  if x['path'] in rows:assert rows[x['path']]['sha256']==x['sha256'],x
  rows[x['path']]=x
products=[p for p in rows if p.startswith('client/') or p.startswith('server/')]
assert set(products)=={'client/Business/NewAll31DeathInteractionGate.cs','client/World/ActorView.All31SourceMotion.cs','client/World/ActorView.cs','client/World/All31SourceMotionPresentation.cs'},products
(D/'INPUTS.json').write_text(json.dumps(dict(inputs=receipts,production=products),indent=2)+'\n')
for name in ['README.md','INPUTS.json','aggregate.py','packages.json']:
 x=row('docs/qa/death-interaction-release/'+name,str(D/name));rows[x['path']]=x
files=list(rows.values());(D/'PUBLICATION_MANIFEST.json').write_text(json.dumps(dict(status='VERIFIED_NOT_YET_PUBLISHED',productionCount=4,files=files),indent=2)+'\n')
print(json.dumps(dict(files=len(files),bytes=sum(x['bytes'] for x in files))))
