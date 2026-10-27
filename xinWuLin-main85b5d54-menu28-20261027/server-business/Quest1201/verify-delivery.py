#!/usr/bin/env python3
"""Offline verify final delivery bytes and the three component test results."""
import hashlib,json,pathlib,sys
root=pathlib.Path(__file__).resolve().parent
m=json.loads((root/'delivery-manifest.json').read_text())
for f in m['files']:
 p=root/f['path']; b=p.read_bytes()
 assert len(b)==f['bytes'] and hashlib.sha256(b).hexdigest()==f['sha256'],f['path']
 assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==f['gitBlob'],f['path']
latest=json.loads((root/'recovery-verification/latest.json').read_text())
rp=root/latest['run']/'receipt.json'; assert hashlib.sha256(rp.read_bytes()).hexdigest()==latest['receiptSha256']
r=json.loads(rp.read_text());assert r['status']=='PASS' and r['sourceUnchanged']
assert {(x['name'],x['passed'],x['failed'],x['exitCode']) for x in r['checks']}=={('storage',54,0,0),('authority',68,0,0),('durability',50,0,0)}
for f in r['sourcePins']:
 assert hashlib.sha256((root/f['path']).read_bytes()).hexdigest()==f['sha256'],f['path']
print(json.dumps({'status':'PASS','files':len(m['files']),'componentChecks':172,'windowsNativeExecution':'NOT_RUN','engineExecution':'NOT_RUN'}))
