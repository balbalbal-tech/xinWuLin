from pathlib import Path
import json,hashlib,os
W=Path.cwd();T=W/'new-world-quest1203-host-20261026';D=T/'build/client'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def regular(p):
 for q in [p,*p.parents]:
  if q.is_symlink():raise RuntimeError('symlink forbidden '+str(q))
 if not p.is_file():raise RuntimeError('required resource missing '+str(p))
rows={}
def add(rel,source,size,digest):
 p=Path(rel)
 if p.is_absolute() or '..' in p.parts or p.parts[0]!='assets':raise RuntimeError('resource path scope')
 row=dict(path='client/'+rel,sourcePath=source,bytes=size,sha256=digest)
 if rel in rows and any(rows[rel][k]!=row[k] for k in ('bytes','sha256')):raise RuntimeError('resource pin conflict '+rel)
 rows.setdefault(rel,row)
for package in ['new-world-quest1201-host-20261026/manifest.json','new-world-quest1202-ui-20261026/manifest.json','new-world-quest1203-ui-20261026/manifest.json']:
 manifest=json.load(open(W/package))
 dependencies=manifest.get('existingAssetDependencies',manifest.get('runtimeAssetDependencies'))
 if not isinstance(dependencies,list) or not dependencies:raise RuntimeError('missing declared resource closure '+package)
 if 'quest1203-ui' in package and len(dependencies)!=6:raise RuntimeError('quest1203 six declared assets required')
 for r in dependencies:add(r['path'].removeprefix('client/'),r['sourcePath'],r['bytes'],r['sha256'])
for r in json.load(open(W/'new-world-combat-client-20261026/evidence/runtime-resource-pins.json')):add(r['resource'].removeprefix('res://'),r['source'],r['bytes'],r['sha256'])
# Verify the entire declared closure before writing anything.
for rel,r in rows.items():
 p=W/r['sourcePath'];regular(p)
 if p.stat().st_size!=r['bytes'] or sha(p)!=r['sha256']:raise RuntimeError('source pin '+rel)
 out=D/rel
 for q in [out,*out.parents]:
  if q.is_symlink():raise RuntimeError('target symlink '+str(q))
 if out.exists() and (not out.is_file() or sha(out)!=r['sha256']):raise RuntimeError('target mismatch '+rel)
for rel,r in rows.items():
 out=D/rel
 if not out.exists():out.parent.mkdir(parents=True,exist_ok=True);os.link(W/r['sourcePath'],out)
 regular(out);assert sha(out)==r['sha256'];r['runtimePath']=str(out.relative_to(W));r['physicalRegularFile']=True
proof=dict(passed=True,declaredClosures=['quest1201 TaskForm+DialogueForm','quest1202+1203 TaskForm6','combat HP atlas+Wulai GLTF buffer image'],uniqueResources=len(rows),rows=list(rows.values()))
(T/'results/resource-stage-proof.json').write_text(json.dumps(proof,indent=2)+'\n');print('declared resources verified',len(rows))
