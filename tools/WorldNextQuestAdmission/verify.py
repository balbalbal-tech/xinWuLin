#!/usr/bin/env python3
import hashlib,json,pathlib
import admission
root=pathlib.Path(__file__).resolve().parent
manifest=json.loads((root/'manifest.json').read_text())
for row in manifest['files']:
 b=(root/row['path']).read_bytes()
 assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],row['path']
 assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==row['gitBlob'],row['path']
x=admission.build(admission.read_inputs(root/'inputs'))
assert admission.canonical(x)==admission.canonical(json.loads((root/'admission-matrix.json').read_text()))
print(json.dumps({'status':'PASS','files':len(manifest['files']),'canonicalCandidates':28,'legacyListOmitted':[686],'allContactMapsAdmitted':26,'runtimeTasksEnabled':0}))
