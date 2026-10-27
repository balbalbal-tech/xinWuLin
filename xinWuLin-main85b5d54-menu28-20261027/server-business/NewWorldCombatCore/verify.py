#!/usr/bin/env python3
import hashlib,json,pathlib
p=pathlib.Path(__file__).resolve().parent
m=json.loads((p/'manifest.json').read_text())
for r in m['files']:
 b=(p/r['path']).read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256'],r['path']
 assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==r['gitBlob'],r['path']
t=json.loads((p/'evidence/tests.json').read_text());assert t['status']=='PASS' and t['failed']==0
x=json.loads((p/'config/monster1087-registry.v1.json').read_text());assert len(x['monsters'])==210 and len({v['entityId'] for v in x['monsters']})==210
assert all(v['role']=='Monster' and v['sourceTable']=='creature_spawn' and v['mapId']==1 and v['prototypeId']==1087 and v['binarySpawnRowSha256']!=v['canonicalDecodedSpawnSha256'] for v in x['monsters'])
print(json.dumps({'status':'PASS','files':len(m['files']),'tests':t['passed'],'monsters':210,'host':'NOT_RUN','persistence':'IN_MEMORY_TEST_ONLY','windows':'NOT_RUN','engine':'NOT_RUN'}))
