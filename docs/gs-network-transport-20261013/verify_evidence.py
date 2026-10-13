#!/usr/bin/env python3
"""Read-only verification of a supplied ELF. Never executes the source binary."""
import argparse,hashlib,json,pathlib,struct
p=argparse.ArgumentParser(description=__doc__)
p.add_argument('elf',type=pathlib.Path)
a=p.parse_args()
root=pathlib.Path(__file__).resolve().parent
m=json.loads((root/'EVIDENCE_MANIFEST.json').read_text())
b=a.elf.read_bytes()
assert hashlib.sha256(b).hexdigest()==m['source']['unpackedSha256'],'source SHA256 mismatch'
assert b[:6]==b'\x7fELF\x02\x01','expected ELF64 little endian'
ph=struct.unpack_from('<Q',b,32)[0]
sz,n=struct.unpack_from('<HH',b,54)
def read_va(addr,length):
 for i in range(n):
  typ,flags,offset,vaddr,physical,filesz,memsz,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*sz)
  if typ==1 and vaddr<=addr and addr+length<=vaddr+filesz:
   return b[offset+addr-vaddr:offset+addr-vaddr+length]
 raise ValueError('address outside file-backed PT_LOAD: '+hex(addr))
for f in m['functions']:
 start,end=int(f['start'],16),int(f['endExclusive'],16)
 assert hashlib.sha256(read_va(start,end-start)).hexdigest()==f['codeSha256'],f['start']
for w in m['byteWitnesses']+m['tables']:
 expected=bytes.fromhex(w['hex'])
 assert read_va(int(w['address'],16),len(expected))==expected,w['address']
print('PASS: source SHA256; %d code ranges; %d instruction witnesses; %d tables. No binary executed.'%(len(m['functions']),len(m['byteWitnesses']),len(m['tables'])))
