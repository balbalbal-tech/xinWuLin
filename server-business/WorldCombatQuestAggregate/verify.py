#!/usr/bin/env python3
import json,hashlib,pathlib
root=pathlib.Path(__file__).resolve().parent;m=json.loads((root/'manifest.json').read_text())
for row in m['files']:
 p=root/row['path'];b=p.read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],row['path'];assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==row['gitBlob']
r=json.loads((root/'results/tests-final.json').read_text());assert r['status']=='PASS' and r['passed']==73 and r['failed']==0
s=json.loads((root/'results/final-source-pins.json').read_text())
for row in s['sourceFiles']:assert hashlib.sha256((root/row['path']).read_bytes()).hexdigest()==row['sha256']
print(json.dumps({'status':'PASS','files':len(m['files']),'storeTests':r['passed'],'windowsExecution':'NOT_RUN','engineExecution':'NOT_RUN'}))
