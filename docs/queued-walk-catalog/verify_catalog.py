"""Independently verify original resource bytes and signed lookup projection."""
from pathlib import Path
import base64, hashlib, json
root=Path(__file__).resolve().parents[2]
metadata=json.loads((Path(__file__).parent/'SOURCE.json').read_text())
for item in metadata['files']:
    name=Path(item['path']).stem
    raw=base64.b64decode((root/'server/GS/WalkStep/Resources'/f'{name}.gbk.base64').read_bytes())
    assert len(raw)==item['size']
    assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==item['git_blob']
    assert hashlib.sha256(raw).hexdigest()==item['sha256']
    if name=='skills': skills=raw
rows=[line.split(b'\t') for line in skills.split(b'\r\n')[:-1]]
assert len(rows)==2896 and all(len(row)==61 for row in rows)
assert rows[0][0]==b'ID' and rows[0][7]==b'Type'
types={}
for row in rows[1:]:
    key,raw_type=int(row[0]),int(row[7])
    # Python % has different negative semantics; explicitly truncate quotient.
    kind=raw_type-int(raw_type/100)*100
    if 0<key<=65535 and -1<=kind<=50: types[key]=0 if kind==-1 else kind
assert len(types)==2895 and min(types)==1 and max(types)==30220
projection=bytes(types.get(key,-1)&255 for key in range(-32768,32768))
assert hashlib.sha256(projection).hexdigest()=='189abec673aae6025b3e6c65321cf807bee6de1a193907b6dcba1032c49011df'
print('PASS three original Git blobs; 2895 accepted IDs; exhaustive signed-WORD projection')
