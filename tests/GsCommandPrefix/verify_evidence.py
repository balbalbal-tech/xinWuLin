#!/usr/bin/env python3
"""Static data-only anchor validation; never loads or executes native GS."""
import json, hashlib, pathlib, sys
here=pathlib.Path(__file__).parent
pins=json.loads((here/'evidence-pins.json').read_text())
root=pathlib.Path(sys.argv[1] if len(sys.argv)>1 else here/'evidence')
e=json.loads((root/'EVIDENCE.json').read_text())
assert e['elfSha256']==pins['elfSha256']
ranges={x['name']:x for x in e['ranges']}
for p in pins['ranges']:
 r=ranges[p['name']]; b=bytes.fromhex(r['rawHex'])
 assert all(r[k]==v for k,v in p.items())
 assert hashlib.sha256(b).hexdigest()==p['sha256']
for a,h in pins['anchors'].items():
 a=int(a,16); expected=bytes.fromhex(h)
 r=next(r for r in ranges.values() if int(r['start'],16)<=a and a+len(expected)<=int(r['endExclusive'],16))
 b=bytes.fromhex(r['rawHex']); start=a-int(r['start'],16)
 assert b[start:start+len(expected)]==expected,(hex(a),b[start:start+len(expected)].hex(),h)
print(f"PASS {len(pins['ranges'])} pinned byte ranges / {len(pins['anchors'])} independent literal instruction anchors; static only")
