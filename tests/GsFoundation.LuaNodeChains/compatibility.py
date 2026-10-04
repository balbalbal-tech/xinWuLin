from pathlib import Path
import hashlib,json
MANIFEST='docs/gs-foundation/lua-node-chains/evidence/node-chains-compatibility.json'
EVIDENCE='docs/gs-foundation/lua-node-chains/evidence'
MANIFEST_SHA='7680f1be920f96770f215fdb2f2cff2bdeb9c706cf703c6b0f5e787e741f492b'
BEFORE={'server/GS/LuaFreshTable/Recovered_TableNodeStrings.cs': '72a809c4ca87380649b102a58aa175b72ca9fcb098ce25b9558b3118feb660bb', 'server/GS/LuaFreshTable/Recovered_StartupClosure.cs': '7cc33618b41e3151235355994d2c8995e4a761a61b1375b78a415e62831588d5', 'server/GS/LuaFreshTable/Recovered_BaseClosure.cs': '265372b4ccbfe6539e506187fa88ccae35b2f4e0e4fa95dd6bf66acac59f46ef', 'server/GS/LuaFreshTable/Recovered_BaseValueCopy.cs': 'f30e228692db17386fca397e63c235e2315cc2891e2e4c47db5c2ee08bd8c55a', 'server/GS/LuaContextArrayOwned/Recovered_BaseRegistration.cs': '42b2ad9b949423ee0e5a4be2dad28a45414dcff49227cc1e1acb49c72b4f6fdb', 'server/GS/LuaContextArrayOwned/Recovered_ColdStartup.cs': 'd55760ee021e518c5aed1c5ca93e40fa960cffe7c0fb76fd37cd773b286375e0'}
NEW={'server/GS/LuaFreshTable/Recovered_NodeChains.cs'}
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
  if sha((repo/'docs/gs-foundation/lua-node-chains/baseline'/row['path']).read_bytes())!=row['beforeSha256']:raise ValueError('Changed before source')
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
