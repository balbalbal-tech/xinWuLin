#!/usr/bin/env python3
"""Static byte/relocation verification only; does not execute or emulate the ELF."""
import hashlib,json,mmap,re,struct
from pathlib import Path
HERE=Path(__file__).resolve().parent;ROOT=HERE.parent
ELF=ROOT/'gs-sync-static-20261013/SO2GameSvrD.unpacked.elf'
IDENTITY='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
def digest(p):
 h=hashlib.sha256()
 with p.open('rb') as f:
  for b in iter(lambda:f.read(1024*1024),b''):h.update(b)
 return h.hexdigest()
def main():
 assert digest(ELF)==IDENTITY
 sources=[];total=0;rows=0
 with ELF.open('rb') as f,mmap.mmap(f.fileno(),0,access=mmap.ACCESS_READ) as data:
  assert data[:6]==b'\x7fELF\x02\x01'
  phoff=struct.unpack_from('<Q',data,32)[0];phsize,phnum=struct.unpack_from('<HH',data,54)
  loads=[struct.unpack_from('<IIQQQQQQ',data,phoff+i*phsize) for i in range(phnum)]
  def at(a,n):
   for p in loads:
    if p[0]==1 and p[3]<=a and a+n<=p[3]+p[5]:return data[p[2]+a-p[3]:p[2]+a-p[3]+n]
   raise AssertionError(f'unmapped file range {a:x}+{n}')
  for path in sorted((HERE/'asm').glob('*.asm')):
   spans=[]
   for line in path.read_text().splitlines():
    m=re.match(r'^\s*([0-9a-f]+):\s+((?:[0-9a-f]{2}(?:\s+|$))+)',line)
    if not m:continue
    addr=int(m[1],16);raw=bytes.fromhex(m[2]);assert at(addr,len(raw))==raw,(path,hex(addr));spans.append((addr,raw))
   assert spans
   for (a,b),(c,d) in zip(spans,spans[1:]):assert a+len(b)==c,(path,'noncontiguous range')
   raw=b''.join(b for a,b in spans)
   sources.append({'path':str(path.relative_to(ROOT)),'asm_sha256':digest(path),'range_start':hex(spans[0][0]),'range_end_exclusive':hex(spans[-1][0]+len(spans[-1][1])),'instruction_rows':len(spans),'machine_bytes':len(raw),'machine_sha256':hashlib.sha256(raw).hexdigest()})
   total+=len(raw);rows+=len(spans)
  shoff=struct.unpack_from('<Q',data,40)[0];shsize,shnum=struct.unpack_from('<HH',data,58)
  secs=[struct.unpack_from('<IIQQQQIIQQ',data,shoff+i*shsize) for i in range(shnum)]
  reloc=[]
  wanted={0x1e8e4c8:'g_GlobalVariable',0x1e8c9e8:'g_GlobalFunction'}
  for s in secs:
   if s[1]!=4:continue
   syms=secs[s[6]];strings=secs[syms[6]]
   for off in range(s[4],s[4]+s[5],s[9] or 24):
    target,info,addend=struct.unpack_from('<QQq',data,off)
    if target not in wanted:continue
    sym=struct.unpack_from('<IBBHQQ',data,syms[4]+(info>>32)*syms[9])
    start=strings[4]+sym[0];end=data.find(b'\0',start);name=data[start:end].decode()
    assert name==wanted[target] and (info&0xffffffff)==6 and addend==0
    reloc.append({'got_va':hex(target),'type':info&0xffffffff,'symbol':name,'symbol_value':hex(sym[4]),'addend':addend})
  assert len(reloc)==2
  globals={0x1e955a8:0x72,0x1e955ac:10,0x1e955b4:0x191,0x1e955b8:0x72,0x1e955bc:10}
  for a,v in globals.items():assert struct.unpack('<I',at(a,4))[0]==v
 result={'status':'PASS','scope':'ELF file identity, instruction bytes, GOT relocation identities and original slot9 default-global snapshot only','elf_sha256':IDENTITY,'asm_files':len(sources),'instruction_rows':rows,'machine_bytes':total,'sources':sources,'got_relocations':reloc,'slot9_default_globals':{hex(a):v for a,v in globals.items()},'production_changed':False,'sdk_used':False,'native_executed_or_emulated':False}
 (HERE/'STATIC_VERIFICATION.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k not in ['sources']},indent=2))
if __name__=='__main__':main()
