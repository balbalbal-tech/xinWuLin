#!/usr/bin/env python3
"""Read data only. Never loads or executes GS machine code."""
import argparse,hashlib,json,struct
from pathlib import Path

def sha(b):return hashlib.sha256(b).hexdigest()

def main():
 ap=argparse.ArgumentParser();ap.add_argument('--elf',type=Path,required=True);args=ap.parse_args()
 root=Path(__file__).resolve().parent;m=json.loads((root/'EVIDENCE.json').read_text());b=args.elf.read_bytes()
 assert sha(b)==m['source']['elf_sha256'],'ELF identity'
 assert b[:6]==b'\x7fELF\x02\x01'
 phoff=struct.unpack_from('<Q',b,32)[0];ps,pn=struct.unpack_from('<HH',b,54)
 seg=[struct.unpack_from('<IIQQQQQQ',b,phoff+i*ps) for i in range(pn)]
 def read(a,n):
  for p in seg:
   if p[0]==1 and p[3]<=a and a+n<=p[3]+p[5]:return b[p[2]+a-p[3]:p[2]+a-p[3]+n]
  raise AssertionError(f'unmapped {a:x}+{n}')
 for f in m['functions']:
  a,e=int(f['start'],16),int(f['end'],16)
  assert sha(read(a,e-a))==f['code_sha256'],f['start']
  assert sha((root/f['asm']).read_bytes())==f['asm_sha256'],f['asm']
 for w in m['witnesses']:
  data=bytes.fromhex(w['bytes']);assert read(int(w['address'],16),len(data))==data,w['label']
 for t in m['tables']:
  a=int(t['address'],16);data=read(a,t['length']);assert data.hex()==t['bytes'],t['kind']
  if 'targets' in t:assert [hex(a+x) for x in struct.unpack('<'+'i'*(t['length']//4),data)]==t['targets']
 # ELF relocation names establishing actual pointer objects, rather than nearest labels.
 shoff=struct.unpack_from('<Q',b,40)[0];ss,sn=struct.unpack_from('<HH',b,58)
 sh=[struct.unpack_from('<IIQQQQIIQQ',b,shoff+i*ss) for i in range(sn)]
 roots_file=root/'registered-roots.json';assert sha(roots_file.read_bytes())==m['registered_roots_sha256']
 roots=json.loads(roots_file.read_text())['roots'];assert len(roots)==71
 wanted={0x1e8a8b0:(0x1e94dc0,'g_nSin'),0x1e8c050:(0x1e94dc8,'g_nCos')}
 wanted.update({int(h['got_slot'],16):(int(h['handler_address'],16),h['exact_mangled_symbol']) for h in roots});got={}
 for s in sh:
  if s[1]!=4:continue
  for off in range(s[4],s[4]+s[5],s[9]):
   a,info,addend=struct.unpack_from('<QQq',b,off)
   if a not in wanted:continue
   syms=sh[s[6]];sym=struct.unpack_from('<IBBHQQ',b,syms[4]+(info>>32)*syms[9]);strings=sh[syms[6]];start=strings[4]+sym[0]
   name=b[start:b.index(0,start)].decode();assert info&0xffffffff==6 and addend==0
   got[a]=(sym[4],name)
 assert got==wanted,'handler/trig GOT relocations'
 for h in roots:
  a=int(h['constructor_write'],16);load=int(h['constructor_load'],16);code=read(load,7)
  assert code.hex()==h['constructor_load_bytes'] and code[:3]==bytes.fromhex('488b15')
  assert load+7+struct.unpack('<i',code[3:])[0]==int(h['got_slot'],16)
  assert read(a,7)==bytes.fromhex('488990')+struct.pack('<i',h['opcode']*16)
  assert read(a,7).hex()==h['constructor_write_bytes']
  assert struct.unpack('<i',read(int(h['length_table_address'],16),4))[0]==h['length_table_value']
 scan=root/'registered-scan.json';assert sha(scan.read_bytes())==m['registered_scan_sha256'];calls=set()
 for result in json.loads(scan.read_text())['results']:
  for candidate in result['paths']:
   assert len(candidate['path'])<=3
   for caller,site,target in candidate['path']:
    a,t=int(site,16),int(target,16);code=read(a,5)
    assert code[0]==0xe8 and a+5+struct.unpack('<i',code[1:])[0]==t,(site,target)
    calls.add((a,t))
 handlers={h['opcode_hex']:h['handler_address'] for h in roots}
 for result in json.loads(scan.read_text())['results']:
  assert all(c['path'][0][0]==handlers[result['opcode']] for c in result['paths'])
 # Pure transcription checks: these do not execute or emulate the target ELF.
 y=struct.unpack('<64i',read(0x1e94bc0,256));x=struct.unpack('<64i',read(0x1e94cc0,256))
 assert [(x[i],y[i]) for i in (0,16,32,48)]==[(0,1024),(-1024,0),(0,-1024),(1024,0)]
 for k in (1,10,31):
  assert x[48]*k//1024==k and y[0]*k//1024==k
 assert 32*1024==0x8000
 def far(dx,dy,r=16):return dx*dx+dy*dy>=r*r
 assert not far(15,0) and far(16,0) and not far(11,11) and far(12,12)
 def normalize(grid,fixed):
  if fixed<0:return grid-1,fixed+0x8000
  if fixed>0x8000:return grid+1,fixed-0x8000
  return grid,fixed
 assert normalize(2,0x8000)==(2,0x8000);assert normalize(2,0x8001)==(3,1);assert normalize(2,-1)==(1,0x7fff)
 def segments(speed,a177):
  if a177==0 and speed>32:speed=31
  return [31]*(speed//31)+([speed%31] if speed%31 else [])
 assert segments(31,0)==[31];assert segments(32,0)==[31,1];assert segments(33,0)==[31];assert segments(63,1)==[31,31,1]
 print('PASS: ELF SHA-256 identity; no target binary execution.')
 print(f"PASS: {len(m['functions'])} local function hashes, asm hashes; {len(m['witnesses'])} instruction witnesses; {len(m['tables'])} tables; 71 handler and 2 trig GOT symbol relocations.")
 print(f'PASS: {len(calls)} distinct call edges in <=3-hop registered-handler candidate scan; static navigation only.')
 print('PASS: 71 registered roots matched; all constructor slots, GOT loads, and message length entries verified independently.')
 print('PASS: 1024 scale, cardinal direction, strict arrival/boundary, and 31/32/33 segmentation transcription checks.')
 print('LIMIT: Indirect dispatch, scripts, runtime delivery, same-version client, and dedicated position-correction loop remain unverified.')
if __name__=='__main__':main()
