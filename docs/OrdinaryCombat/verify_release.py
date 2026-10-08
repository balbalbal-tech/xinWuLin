#!/usr/bin/env python3
"""Read-only exact source, build-input and asset verification. Starts no programs."""
from pathlib import Path
import argparse,hashlib,json
p=argparse.ArgumentParser();p.add_argument('--root',type=Path);a=p.parse_args()
root=(a.root or Path(__file__).resolve().parents[2]).resolve();here=Path(__file__).resolve().parent
manifest=json.loads((here/'FILES.json').read_text());assert manifest['schema']=='ordinary-combat-public-files-v1'
seen=set();checked=0
def check(row):
 global checked
 rel=row['path'];q=(root/rel).resolve();assert not Path(rel).is_absolute() and '..' not in Path(rel).parts and q.is_relative_to(root),rel
 assert q.is_file() and not (root/rel).is_symlink(),rel
 data=q.read_bytes();assert hashlib.sha256(data).hexdigest()==row['sha256'],rel
 if 'bytes' in row:assert len(data)==row['bytes'],rel
 checked+=1
for row in manifest['files']:
 assert row['path'] not in seen,row['path'];seen.add(row['path']);check(row)
for file in ['validation/client-build-inputs.json','validation/client-assets.json']:
 for row in json.loads((here/file).read_text())['files']:check(row)
for row in json.loads((here/'source/manifest.json').read_text()):
 q=here/'source'/row['path'];data=q.read_bytes();assert hashlib.sha256(data).hexdigest()==row['sha256'],row['path']
 assert hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==row['gitBlob'],row['path'];checked+=1
print(json.dumps({'passed':True,'checks':checked,'payloadFiles':len(manifest['files'])+1,'sourceWitnesses':7,'programsLaunched':False}))
