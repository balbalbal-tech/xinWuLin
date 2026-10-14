#!/usr/bin/env python3
"""Read-only artifact integrity and 27-call alignment check. No SDK/GS execution."""
from pathlib import Path
import hashlib,json,re

root=Path(__file__).resolve().parent
pins=json.loads((root/'PINS.json').read_text())
for item in pins['files']:
    data=(root/item['path']).read_bytes()
    assert len(data)==item['bytes'],item['path']
    assert hashlib.sha256(data).hexdigest()==item['sha256'],item['path']

main=json.loads((root/'MAIN_READBACK.json').read_text())
for item in main['files']:
    data=(root/'main'/item['path']).read_bytes()
    blob=hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()
    assert blob==item['sha'],item['path']
for item in json.loads((root/'CANDIDATE_IDENTITIES.json').read_text()):
    data=(root/item['snapshot']).read_bytes()
    assert hashlib.sha256(data).hexdigest()==item['sha256'],item['component']

alignment=json.loads((root/'CALL_ALIGNMENT.json').read_text())
actual=[]
for segment in ('Prefix','WorkA','WorkB'):
    for line in (root/'source'/(segment+'.asm')).read_text().splitlines():
        match=re.match(r'\s*([0-9a-f]+):.*\bcall\s+([0-9a-f]+)\b',line)
        if match:actual.append((segment,'0x'+match[1],'0x'+match[2]))
expected=[(r['segment'],r['site'],r['target']) for r in alignment['calls']]
assert actual==expected
assert len(actual)==27
assert alignment['counts']=={'published':9,'candidate':4,'new_source_leaf':4,'mandatory':10}
assert all('ret' not in (root/'source'/(s+'.asm')).read_text() for s in ('Prefix','WorkA','WorkB'))
print(json.dumps({'artifactFilesVerified':len(pins['files']),'officialMainBlobsVerified':len(main['files']),
                  'candidateSnapshotsVerified':3,'staticCallsitesMatched':27,'counts':alignment['counts'],
                  'originalGsExecuted':False,'sdkInvoked':False,'integrationTestsRun':False},indent=2))
