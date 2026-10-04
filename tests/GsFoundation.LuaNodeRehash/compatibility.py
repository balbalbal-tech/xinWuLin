from pathlib import Path
import hashlib,json
MANIFEST='docs/gs-foundation/lua-node-rehash/evidence/node-rehash-compatibility.json'
EVIDENCE='docs/gs-foundation/lua-node-rehash/evidence'
MANIFEST_SHA='e1c91fbb8ef3af76612e838b5e31fb3ed1f16e62b9abbb33709b7021e0479a66'
BEFORE={'server/GS/LuaFreshTable/Recovered_FreshTable.cs': '24d410b0f48307de9cf1e6ba85d888acf377312e1035a41a38a89a492b77ae8d', 'server/GS/LuaFreshTable/Recovered_TagTable.cs': 'c06a156bc4d2190df08bf8aa97be23bc8b6c285df586a5e89ba5a325f417fc06', 'server/GS/LuaFreshTable/Recovered_NodeChains.cs': 'a6d42da34bec1ac3b2de3e11da7f30d391b4752808da8b802061ee710bf63f65', 'server/GS/LuaFreshTable/Recovered_TableNodeStrings.cs': '3e0a1b13338cf3e55bf7e90c3dcc3a597c3ca03bb4b3d519ed9e0441b4ffac5f', 'server/GS/LuaFreshTable/Recovered_StartupClosure.cs': 'eef724344190fef1b78c6a78cc641c21244f50b127b90164b5fc1ba26de582f5', 'server/GS/LuaFreshTable/Recovered_BaseClosure.cs': '2d8255a7f747cf30e98e5a635ee8704c659f80cbd66bfc8830bb82a163d78098', 'server/GS/LuaContextArrayOwned/Recovered_BaseRegistration.cs': '518b58b0608e9e083bb4f5ee72da671993881fd07f72efa213c8289d62f2e1fa', 'server/GS/LuaContextArrayOwned/Recovered_ColdStartup.cs': 'd215fac78b4844ec66e95b163bf090b21824851e8f8406bd04314f22686c3696', 'server/GS/LuaFreshTable/Recovered_ColdStorage.cs': '45f0bd1d1c0f48401e4d3731dbcf04242fe9db73261e13958ed1bc30d16c2721', 'server/GS/LuaContextArrayOwned/Recovered_ContextArrayOwner.cs': '1e8fa6541a2024d33ad88b8861b0d81b55f7a434b30dd2deae8928f1c73cfbeb'}
NEW={'server/GS/LuaFreshTable/Recovered_TableRehash.cs','server/GS/LuaFreshTable/Recovered_KeyPlacement.cs'}
MODULES=['LuaFreshTable','LuaContextArrayOwned','LuaContextSelection','LuaStringHash']
def sha(b):return hashlib.sha256(b).hexdigest()
def contract(repo):
 raw=(Path(repo)/MANIFEST).read_bytes()
 if sha(raw)!=MANIFEST_SHA:raise ValueError('Unreviewed compatibility manifest')
 c=json.loads(raw)
 if c['format']!=1 or {r['path']:r['beforeSha256']for r in c['changes']}!=BEFORE or {r['path']for r in c['newSources']}!=NEW or sum(len(r['replacements'])for r in c['changes'])!=10:raise ValueError('Unreviewed compatibility contract')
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
  if sha((repo/'docs/gs-foundation/lua-node-rehash/baseline'/row['path']).read_bytes())!=row['beforeSha256']:raise ValueError('Changed before source')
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
