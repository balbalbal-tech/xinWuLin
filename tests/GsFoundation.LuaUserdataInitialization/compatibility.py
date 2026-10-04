from pathlib import Path
import hashlib,json
MANIFEST='docs/gs-foundation/lua-userdata-initialization/evidence/userdata-initialization-compatibility.json'
EVIDENCE='docs/gs-foundation/lua-userdata-initialization/evidence'
MANIFEST_SHA='e7591a9fac0c0f13fde7bf2dcac1a26a72b097d0b7a3d4f2bdbb9c086fdf0ddb'
BEFORE={'server/GS/LuaFreshTable/Recovered_BucketStorage.cs': 'b24e8c39fb5320ba554346655f0d8533c4ab5124f51a2b35143e7444ebaf1807', 'server/GS/LuaFreshTable/Recovered_StackTablePush.cs': '58c462781be0286b5afa03bdb5509bd1269c1d66998e1fea6e27033ebdb2a012', 'server/GS/LuaFreshTable/Recovered_StartupClosure.cs': '0e0e6e4b6b1770fd3a9b9c81ac8577d49ae6ba6ed56a4b7efbde80aa86a8c0e9', 'server/GS/LuaFreshTable/Recovered_StringValue.cs': '2c9241b98d15f2aac3d14e1459cd3416b8db46031b5233bd95768ee5ab71ca0b', 'server/GS/LuaFreshTable/Recovered_ColdStorage.cs': '23a475e02c9a909813a64263c9f159629eb8f9bcc330ba3285938eb2ad10ec68', 'server/GS/LuaContextArrayOwned/Recovered_HostLibraryRegistration.cs': '4a09f5b6f64309a21bfffe8e35d4b2397189c192cde527a8314784b2f3bc5e9e'}
NEW={'server/GS/LuaContextArrayOwned/Recovered_UserdataInitialization.cs', 'server/GS/LuaFreshTable/Recovered_Userdata.cs'}
MODULES=['LuaFreshTable','LuaContextArrayOwned','LuaContextSelection','LuaStringHash']
def sha(b):return hashlib.sha256(b).hexdigest()
def contract(repo):
 raw=(Path(repo)/MANIFEST).read_bytes()
 if sha(raw)!=MANIFEST_SHA:raise ValueError('Unreviewed compatibility manifest')
 c=json.loads(raw)
 if c['format']!=1 or {r['path']:r['beforeSha256']for r in c['changes']}!=BEFORE or {r['path']for r in c['newSources']}!=NEW or sum(len(r['replacements'])for r in c['changes'])!=6:raise ValueError('Unreviewed compatibility contract')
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
  if sha((repo/'docs/gs-foundation/lua-userdata-initialization/baseline'/row['path']).read_bytes())!=row['beforeSha256']:raise ValueError('Changed before source')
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
