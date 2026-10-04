from pathlib import Path
import hashlib,json
MANIFEST='docs/gs-foundation/lua-host-library-registration/evidence/host-library-registration-compatibility.json'
EVIDENCE='docs/gs-foundation/lua-host-library-registration/evidence'
MANIFEST_SHA='d33e1b8b42465d547fcedd6164e112cfde58e91b2211d032f299443cbb9616b2'
BEFORE={'server/GS/LuaFreshTable/Recovered_StartupClosure.cs': '4a4236170fcf8f18986dca76ff3c1be99388f115d72cfac9098173a3567e512a', 'server/GS/LuaContextArrayOwned/Recovered_BaseCompatibility.cs': '4235874ec8f1f85b579aa2e20bf151c1be0a382731a4c62a3f8df15512f081d4'}
NEW={'server/GS/LuaContextArrayOwned/Recovered_HostLibraryRegistration.cs', 'server/GS/LuaFreshTable/Recovered_HostLibraryClosure.cs'}
MODULES=['LuaFreshTable','LuaContextArrayOwned','LuaContextSelection','LuaStringHash']
def sha(b):return hashlib.sha256(b).hexdigest()
def contract(repo):
 raw=(Path(repo)/MANIFEST).read_bytes()
 if sha(raw)!=MANIFEST_SHA:raise ValueError('Unreviewed compatibility manifest')
 c=json.loads(raw)
 if c['format']!=1 or {r['path']:r['beforeSha256']for r in c['changes']}!=BEFORE or {r['path']for r in c['newSources']}!=NEW or sum(len(r['replacements'])for r in c['changes'])!=2:raise ValueError('Unreviewed compatibility contract')
 return c
def reverse(data,row):
 if sha(data)!=row['afterSha256']:raise ValueError('Unreviewed after source '+row['path'])
 s=data.decode()
 for d in reversed(row['replacements']):
  if s.count(d['after'])!=1:raise ValueError('Delta is not unique')
  s=s.replace(d['after'],d['before'])
 b=s.encode()
 if sha(b)!=row['beforeSha256']:raise ValueError('Reverse delta does not recover original full file')
 return b
def validate_payload(repo,c):
 repo=Path(repo)
 for row in c['changes']:
  b=(repo/row['path']).read_bytes();reverse(b,row)
  if sha((repo/'docs/gs-foundation/lua-host-library-registration/baseline'/row['path']).read_bytes())!=row['beforeSha256']:raise ValueError('Changed before source')
 for row in c['newSources']+c['requiredEvidence']:
  if sha((repo/row['path']).read_bytes())!=row['sha256']:raise ValueError('Changed payload '+row['path'])
 d=json.loads((repo/EVIDENCE/'shared-delta.json').read_text())
 if d['changes']!=c['changes']:raise ValueError('Delta manifest differs')
def validate_foundation(foundation,c):
 f=Path(foundation);kinds=[]
 for row in c['changes']:
  digest=sha((f/row['path']).read_bytes())
  if digest==row['beforeSha256']:kinds.append(False)
  elif digest==row['afterSha256']:reverse((f/row['path']).read_bytes(),row);kinds.append(True)
  else:raise ValueError('Unreviewed shared source '+row['path'])
 if len(set(kinds))!=1:raise ValueError('Mixed before/after foundation')
 after=kinds[0]
 baseline=json.loads((Path(__file__).resolve().parents[2]/EVIDENCE/'dependency-baseline.json').read_text())['files']
 expected={r['path']for r in baseline if any(r['path'].startswith('server/GS/'+m+'/')for m in MODULES)and r['path'].endswith('.cs')}
 if after:expected|=NEW
 actual={str(p.relative_to(f))for m in MODULES for p in (f/'server/GS'/m).rglob('*.cs')}
 if actual!=expected:raise ValueError('Unreviewed assembly source set')
 if after:
  if not(f/MANIFEST).exists():raise ValueError('Missing reviewed compatibility manifest')
  if contract(f)!=c:raise ValueError('Compatibility manifest differs')
  validate_payload(f,c)
 else:
  if any((f/p).exists()for p in NEW):raise ValueError('New source on before foundation')
 for row in baseline:
  if sha(baseline_bytes(f,row['path'],c,after))!=row['sha256']:raise ValueError('Changed baseline dependency '+row['path'])
 return after
def baseline_bytes(foundation,path,c,after):
 b=(Path(foundation)/path).read_bytes()
 row=next((r for r in c['changes']if r['path']==path),None)
 return reverse(b,row)if after and row else b
