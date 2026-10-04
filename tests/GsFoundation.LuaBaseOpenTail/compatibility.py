from pathlib import Path
import hashlib,json
MANIFEST='docs/gs-foundation/lua-base-open-tail/evidence/base-open-tail-compatibility.json'
EVIDENCE='docs/gs-foundation/lua-base-open-tail/evidence'
MANIFEST_SHA='99eb77778ca9ba18b622d5cdfcda4eec45f7521fbb9d420d1cfee13f535f4914'
BEFORE={'server/GS/LuaFreshTable/Recovered_StackTablePush.cs': 'd29398c00debcbe1015c6b026d28122e7a9c05a68e8f86386bcd48011d225e71', 'server/GS/LuaFreshTable/Recovered_StartupClosure.cs': '2631d1e61bd41f1b0ca2ba60baa78398ae00728157545ba0f340a727f8f8478e', 'server/GS/LuaFreshTable/Recovered_TableNodeStrings.cs': '64af0646b5baccc4b9a15348a950013b09746fed5062f3debe985741795cf5f7', 'server/GS/LuaFreshTable/Recovered_BaseValueCopy.cs': '236464d77fb60d56b37e9991353142a90b16bccf7512535874bf9270e63083e6', 'server/GS/LuaFreshTable/Recovered_ColdStorage.cs': 'b654224bb96bdc6de37cd9d945c97e1708190b5f677258afb4a468740907cf30', 'server/GS/LuaContextArrayOwned/Recovered_BaseRegistration.cs': '5e2eaf052d552eddf8e41bb21aa8fd3846a5ca23a528dce7bf880df610e1f5d2'}
NEW={'server/GS/LuaContextArrayOwned/Recovered_BaseOpenTail.cs', 'server/GS/LuaFreshTable/Recovered_StringValue.cs'}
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
  if sha((repo/'docs/gs-foundation/lua-base-open-tail/baseline'/row['path']).read_bytes())!=row['beforeSha256']:raise ValueError('Changed before source')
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
