#!/usr/bin/env python3
"""Offline source rows and byte pins; no original gameplay execution."""
import hashlib,json,re
from pathlib import Path
root=Path(__file__).resolve().parents[2]
r=root/'server-business/Online/CombatTestItems/Resources'
pins={Path(i['path']).name:i for i in json.loads((r/'catalog.json').read_text())['files']}
code=(root/'client/Business/CombatTestSourceArmorDescription.cs').read_text()
rows=re.findall(r'\((\d+), (\d+)\) => \("([^"]+)", (\d+), "([0-9a-f]+)", "([^"]+)"\), // (\w+\.txt):(\d+)',code)
assert len(rows)==4
assert len({(d,p) for d,p,*_ in rows})==4
for d,p,name,slot,sha,text,file,line in rows:
    raw=(r/'original/settings/item'/file).read_bytes()
    cells=raw.decode('gbk').splitlines()[int(line)-1].split('\t')
    assert hashlib.sha256(raw).hexdigest()==sha==pins[file]['sha256']
    assert len(raw)==pins[file]['bytes']
    assert hashlib.sha1(f'blob {len(raw)}\0'.encode()+raw).hexdigest()==pins[file]['gitBlob']
    assert cells[:4]==[name,'0',d,p]
    assert cells[20]==text
    assert int(slot)=={'cloth.txt':1,'shoe.txt':3,'cap.txt':4,'ring.txt':5}[file]
print('ARMOR_SOURCE_COLUMN20 PASS 4 rows, 4 original byte/SHA/blob identities')
