#!/usr/bin/env python3
"""Verify this exact source/asset release; no server, client, native library or network is launched."""
from pathlib import Path
import argparse,hashlib,json
p=argparse.ArgumentParser();p.add_argument('--root',type=Path);a=p.parse_args()
here=Path(__file__).resolve().parent;root=(a.root or here.parents[1]).resolve();seen={};checks=0
def check(row):
 global checks
 rel=row['path'];path=Path(rel);q=(root/path).resolve()
 assert not path.is_absolute() and '..' not in path.parts and q.is_relative_to(root),rel
 assert q.is_file() and not (root/path).is_symlink(),rel
 b=q.read_bytes();assert hashlib.sha256(b).hexdigest()==row['sha256'],rel
 assert len(b)==row['bytes'],rel
 if 'gitBlobSha1' in row:assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==row['gitBlobSha1'],rel
 if rel in seen:assert seen[rel]==row['sha256'],rel
 seen[rel]=row['sha256'];checks+=1
m=json.loads((here/'FILES.json').read_text());assert m['schema']=='live-rabbit-public-files-v1'
for r in m['files']:check(r)
for file in ['INPUTS.json','ASSETS.json']:
 for r in json.loads((here/file).read_text())['files']:check(r)
a=json.loads((here/'ACCEPTANCE.json').read_text());assert a['passed'] and not a['originalGsExecuted'] and a['originalFullyCompletedSkills']==0
print(json.dumps({'passed':True,'checks':checks,'uniqueFiles':len(seen),'payloadFiles':len(m['files'])+1,'programsLaunched':False,'networkUsed':False,'executionEvidenceReplayed':False}))
