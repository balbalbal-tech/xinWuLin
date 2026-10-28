"""Verify frozen base+delta, optionally materialize a NEW temporary directory.
No download, native execution, build, deletion, or production integration.
"""
import argparse,hashlib,json
from pathlib import Path

root=Path(__file__).resolve().parent
p=argparse.ArgumentParser()
p.add_argument('--base',required=True,type=Path)
p.add_argument('--output',type=Path)
p.add_argument('--verify-only',action='store_true')
a=p.parse_args()
if a.verify_only==bool(a.output):p.error('choose exactly one of --verify-only or --output')
sha=lambda b:hashlib.sha256(b).hexdigest()
def safe_join(root,name):
 rel=Path(name)
 if rel.is_absolute() or '..'in rel.parts:raise ValueError('unsafe manifest path')
 return root/rel
package=json.loads((root/'manifest.json').read_text())
for f in package['files']:
 b=safe_join(root,f['path']).read_bytes()
 assert len(b)==f['bytes']and sha(b)==f['sha256'],f['path']
mapping=json.loads((root/'publication-map.json').read_text())
base_bytes=(a.base/'manifest.json').read_bytes()
assert sha(base_bytes)==mapping['baseManifestSha256']
base=json.loads(base_bytes)
for f in base['files']:
 b=safe_join(a.base,f['path']).read_bytes()
 assert len(b)==f['bytes']and sha(b)==f['sha256'],f['path']
full_bytes=(root/'payload/manifest.json').read_bytes()
assert sha(full_bytes)==mapping['workingManifestSha256']
full=json.loads(full_bytes)
resolved=[]
for f in full['files']:
 path=safe_join(root/'payload',f['path'])
 if not path.is_file():path=safe_join(a.base,f['path'])
 b=path.read_bytes()
 assert len(b)==f['bytes']and sha(b)==f['sha256'],f['path']
 resolved.append((f,path))
if not a.verify_only:
 a.output.mkdir(parents=True,exist_ok=False) # cannot overwrite production/existing files
 for f,path in resolved:
  out=safe_join(a.output,f['path']);out.parent.mkdir(parents=True,exist_ok=True)
  out.write_bytes(path.read_bytes())
 (a.output/'manifest.json').write_bytes(full_bytes)
print(json.dumps({'status':'PASS','baseFiles':len(base['files']),
 'materializedFileCount':len(full['files']),'materialized':not a.verify_only,
 'originalExecuted':False,'productionBound':False}))
