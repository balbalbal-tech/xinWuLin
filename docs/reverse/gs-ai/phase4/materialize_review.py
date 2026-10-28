"""Verify/copy ONLY analysis artifacts. No native execution, build, fetch or deletion."""
import argparse,hashlib,json
from pathlib import Path
root=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
p=argparse.ArgumentParser();p.add_argument('--base',required=True,type=Path);g=p.add_mutually_exclusive_group(required=True);g.add_argument('--verify-only',action='store_true');g.add_argument('--output',type=Path);a=p.parse_args()
meta=json.loads((root/'publication-map.json').read_text());package=json.loads((root/'manifest.json').read_text())
for x in package['files']:
 b=(root/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'],x['path']
b=(a.base/'manifest.json').read_bytes();assert sha(b)==meta['baseMaterializedManifestSha256'],'base must be the exact materialized Phase3 analysis tree'
base=json.loads(b)
for x in base['files']:
 b=(a.base/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'],x['path']
fullBytes=(root/'payload/manifest.json').read_bytes();assert sha(fullBytes)==meta['fullMaterializedManifestSha256'];full=json.loads(fullBytes)
sources=[]
for x in full['files']:
 src=root/'payload'/x['path']
 if not src.is_file():src=a.base/x['path']
 b=src.read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'],x['path'];sources.append((x['path'],src))
if a.output:
 assert not a.output.exists(),'refusing an existing destination';a.output.mkdir(parents=True)
 for path,src in sources:
  dest=a.output/path;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(src.read_bytes())
 (a.output/'manifest.json').write_bytes(fullBytes)
print(json.dumps({'status':'PASS','packageFilesChecked':len(package['files']),'baseFilesChecked':len(base['files']),'materializedFilesVerified':len(sources),'wroteMaterializedCopy':bool(a.output),'originalExecuted':False}))
