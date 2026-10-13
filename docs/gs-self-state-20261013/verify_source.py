#!/usr/bin/env python3
"""Read-only static source check; usage: python verify_source.py <unpacked ELF>."""
import hashlib,json,pathlib,struct,sys
r=pathlib.Path(__file__).resolve().parent
if len(sys.argv)!=2:raise SystemExit(__doc__)
b=pathlib.Path(sys.argv[1]).read_bytes();e=json.loads((r/'EVIDENCE.json').read_text());c=json.loads((r/'SELF_STATE_CONTRACT.json').read_text())
assert hashlib.sha256(b).hexdigest()==e['source']['elf_sha256']
po=struct.unpack_from('<Q',b,32)[0];ps,pn=struct.unpack_from('<HH',b,54)
def va(a,n):
 for i in range(pn):
  t,_,o,v,_,fs,_,_=struct.unpack_from('<IIQQQQQQ',b,po+i*ps)
  if t==1 and v<=a and a+n<=v+fs:return b[o+a-v:o+a-v+n]
 raise ValueError(hex(a))
for x in e['ranges']:
 a,z=int(x['start'],16),int(x['end'],16);assert hashlib.sha256(va(a,z-a)).hexdigest()==x['code_sha256'],x
for a,h in e['byte_witnesses'].items():assert va(int(a,16),len(bytes.fromhex(h))).hex()==h,a
coverage=[]
for f in c['fields']:coverage.extend(range(f['offset'],f['offset']+f['width']))
assert sorted(coverage)==list(range(c['application_bytes'])) and len(coverage)==len(set(coverage))
assert c['application_bytes']==273
print(f'PASS: ELF SHA, {len(e["ranges"])} code ranges, {len(e["byte_witnesses"])} byte witnesses, 45 regions cover273 bytes without overlap (unknown regions retained)')
