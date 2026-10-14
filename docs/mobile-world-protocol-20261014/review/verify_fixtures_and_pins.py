from pathlib import Path
import hashlib,json
P=Path(__file__).parent; C=Path('/tmp/jianxia-mobile-world-codec-candidate-20261014')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
t=C/'tests/MobileWorldProtocol';f=t/'fixtures';m=json.loads((f/'manifest.json').read_text())
assert sha(f/'manifest.json')=='07753b5f521b4194121a2907ef5790a9929f6b0df1ffb304c34972f01bfeec48'
assert sha(t/'freeze_source_fixtures.py')=='d40c6af8620b64fb07f2fbab369e5a3b233a3e628d0d7751c3f05a00ab6a953c'
assert len(m['fixtures'])==53 and len(set(x['name'] for x in m['fixtures']))==53
assert {p.name for p in f.glob('*.bin')}=={x['file'] for x in m['fixtures']}
for x in m['fixtures']:assert sha(f/x['file'])==x['sha256'] and (f/x['file']).stat().st_size==x['bytes']
files=[]
for r in [C/'shared/MobileWorldProtocol',C/'tests/MobileWorldProtocol',C/'artifacts']:
 for p in sorted(r.rglob('*')):
  if p.is_file() and (p.suffix in ('.cs','.csproj','.log','.json','.sha256','.py') or p.name.endswith('.dll')):
   if ('obj' in p.relative_to(C).parts):continue
   if ('fixtures' in p.relative_to(C).parts) and p.name!='manifest.json':continue
   files.append({'path':str(p.relative_to(C)),'bytes':p.stat().st_size,'sha256':sha(p)})
(P/'CANDIDATE_PINS.json').write_text(json.dumps({'fixtureCount':53,'fixtureFreezeVerified':True,'files':files},indent=2)+'\n')
print('Verified frozen53fixture set and pinned',len(files),'source/project/artifact/PE files')
