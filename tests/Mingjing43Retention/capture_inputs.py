from pathlib import Path
import hashlib,json,sys
# This is a new portable wrapper, not a replacement for original execution receipts.
case,source,host,network,maps,lua,client,output,*rest=sys.argv[1:]
root=Path(__file__).resolve().parent
source,host,network,maps,lua,client=map(lambda p:Path(p).resolve(),[source,host,network,maps,lua,client])
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
expected=json.loads((root/'EXPECTED_PRODUCTION.json').read_text())
for f in expected['files']:
 p=client if f['role']=='Client' else host/f['filename']
 if digest(p)!=f['sha256']:raise RuntimeError('exact historical43 production pin mismatch: '+f['role'])
if digest(maps)!=expected['mapsSha256']:raise RuntimeError('exact original maps pin mismatch')
if digest(lua/'libbusiness_lua.so')!=expected['sourceBuiltLuaSha256']:raise RuntimeError('source-built Lua pin mismatch')
actualNetwork={str(p.relative_to(network)):digest(p) for p in network.rglob('*.cs')}
if actualNetwork!={f['path']:f['sha256'] for f in expected['networking']}:raise RuntimeError('exact production Networking set mismatch')
rows=[]
def add(p,domain,relative):
 if not p.is_file():raise FileNotFoundError(p)
 rows.append({'domain':domain,'path':str(relative),'bytes':p.stat().st_size,'sha256':digest(p)})
def tree(p,domain,suffix=None):
 for f in sorted(p.rglob('*')):
  rel=f.relative_to(p)
  if not f.is_file() or any(x in {'bin','obj','.git','.godot','__pycache__'} for x in rel.parts):continue
  if suffix and f.suffix not in suffix:continue
  add(f,domain,rel)
# Include complete source checkout input excluding generated outputs. No save contents are emitted.
tree(source,'source');tree(host,'host');tree(network,'networking',{'.cs'});tree(root,'portable')
add(maps,'maps',maps.name);add(lua/'libbusiness_lua.so','source-built-lua','libbusiness_lua.so');add(client,'client-alignment',client.name)
if case=='WorldCold':
 if len(rest)<2 or rest[0] not in {'standard','field','endurance'}:raise RuntimeError('WorldCold needs exact mode and an actual save directory')
 for i,d in enumerate(rest[1:]):
  for name in ['business-world.json','mobile-bootstrap-save.json']:add(Path(d).resolve()/name,'private-save-'+str(i),name)
elif rest:raise RuntimeError('unexpected extra owner/observer arguments')
result={'case':case,'scope':'Exact43 binaries and input bytes; no execution claim, private saves hash-only','files':rows}
out=Path(output);out.write_text(json.dumps(result,indent=2)+'\n')
print('PORTABLE_INPUT_PINS',len(rows),'exact')
