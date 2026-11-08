import hashlib,json,sys
from pathlib import Path
folder=Path(sys.argv[1]);raw=(folder/'magic_attenuation.original.txt').read_bytes();mapping=json.loads((folder/'RESOURCE_MAPPING.json').read_text())
assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()=='faceac7ae6f7f35213e7c1edc3748ee0b5cb9ee4'
rows=mapping['rows'];assert len(rows)==7
ids={r['id'] for r in rows};assert ids=={100,101,102,103,104,68,75}
for row in rows:
 assert bytes.fromhex(row['raw_name_slot']).split(b'\0',1)[0].decode('ascii')==row['name']
 assert row['name'].encode() in raw
assert not ({0x172,0x173}&ids)
print(json.dumps(dict(passed=True,originalBlob=mapping['blob'],ruleIDs=sorted(ids),absorptionRulesPresent=False,domain='successful fixed source row construction without subsequent additions; not live manager')))
