#!/usr/bin/env python3
"""Verify static source evidence; never executes the supplied legacy binary.
Usage: python verify_source.py /path/to/SO2GameSvrD.unpacked.elf
"""
import hashlib,json,pathlib,struct,sys
root=pathlib.Path(__file__).resolve().parent
if len(sys.argv)!=2:raise SystemExit(__doc__)
b=pathlib.Path(sys.argv[1]).read_bytes()
ev=json.loads((root/'EVIDENCE.json').read_text()); cat=json.loads((root/'ordinary-c2s-catalog.json').read_text())
assert hashlib.sha256(b).hexdigest()==ev['source']['elf_sha256'],'ELF source hash mismatch'
assert b[:6]==b'\x7fELF\x02\x01','Expected ELF64 little-endian'
po=struct.unpack_from('<Q',b,32)[0];ps,pn=struct.unpack_from('<HH',b,54)
def va(a,n):
 for i in range(pn):
  t,_,o,v,_,fs,_,_=struct.unpack_from('<IIQQQQQQ',b,po+i*ps)
  if t==1 and v<=a and a+n<=v+fs:return b[o+a-v:o+a-v+n]
 raise ValueError(f'Unmapped source range {a:#x}+{n}')
for r in ev['ranges']:
 a,e=int(r['start'],16),int(r['end'],16)
 assert hashlib.sha256(va(a,e-a)).hexdigest()==r['code_sha256'],r
for a,h in ev['byte_witnesses'].items():assert va(int(a,16),len(bytes.fromhex(h))).hex()==h,a
for r in ev['data_tables']:assert hashlib.sha256(va(int(r['address'],16),r['size'])).hexdigest()==r['sha256'],r
v=list(struct.unpack('<85i',va(0x1e98620,340)))
assert v==cat['size_table']['raw_values']
assert len(cat['entries'])==256
registered=[x for x in cat['entries'] if 'constructor_write' in x]
assert len(registered)==71
for x in registered:
 op=x['opcode']; a=int(x['constructor_write'],16)
 assert va(a,7)==bytes.fromhex('488990')+struct.pack('<i',op*16),(op,'constructor slot write')
 assert x['length']['table_value']==v[op-0x1f]
assert list(struct.unpack('<5Q',va(0x135b098,40)))==[0x486fb2,0x486ba1,0x486c18,0x486a9a,0x4874a8]
print(f'PASS: source SHA, {len(ev["ranges"])} function code hashes, {len(ev["byte_witnesses"])} byte witnesses, 85 length entries, 71 constructor slots, 5 state targets')
