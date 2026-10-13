#!/usr/bin/env python3
"""Read-only verification of slot7 static evidence. Never runs/emulates GS."""
import argparse,hashlib,json,re,struct,subprocess
from pathlib import Path
R=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,required=True);a=p.parse_args();data=a.elf.read_bytes();e=json.loads((R/'EVIDENCE.json').read_text());assert sha(data)==e['elf_sha256']
 off=struct.unpack_from('<Q',data,32)[0];es,n=struct.unpack_from('<HH',data,54);segs=[struct.unpack_from('<IIQQQQQQ',data,off+i*es) for i in range(n)]
 def read(va,n):
  for k,_,fo,ba,_,sz,_,_ in segs:
   if k==1 and ba<=va and va+n<=ba+sz:return data[fo+va-ba:fo+va-ba+n]
  raise AssertionError(hex(va))
 rows={};total=0
 for x in e['ranges']:
  raw=(R/x['path']).read_bytes();assert sha(raw)==x['asm_sha256'];lo,hi=int(x['start'],16),int(x['end_exclusive'],16);assert sha(read(lo,hi-lo))==x['source_sha256'];cur=lo;cnt=0
  for line in raw.decode().splitlines():
   m=re.match(r'^\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)',line)
   if not m:continue
   va=int(m[1],16);bs=bytes.fromhex(m[2]);assert va==cur and read(va,len(bs))==bs;cur+=len(bs);rows[va]=m[3];cnt+=1
  assert cur==hi and cnt==x['instructions'];total+=hi-lo
 witnesses={
 0x5315b9:'je     5317b8',0x5315d2:'js     5317bb',0x5315e9:'je     5317be',
 0x531616:'DWORD PTR [rax+0x80]',0x53161e:'shr    eax,0x1f',0x531623:'je     531774',
 0x531646:'call   96324c',0x531670:'call   96324c',0x531679:'cmp    QWORD PTR [rbp-0x28],0x0',
 0x5316a0:'call   96a358',0x5316be:'DWORD PTR [rbp-0x14],0x1',0x5316f4:'DWORD PTR [rax+0x80],edx',
 0x5316fa:'BYTE PTR [rbp-0x50],0x88',0x53170d:'call   f566e9',0x531712:'DWORD PTR [rbp-0x4f],eax',
 0x531728:'call   f566e9',0x53172d:'DWORD PTR [rbp-0x4b],eax',0x53173c:'DWORD PTR [rax+0x80]',0x531742:'DWORD PTR [rbp-0x47],eax',
 0x53174c:'QWORD PTR [rax+0x130b20]',0x531757:'QWORD PTR [rdx+0x1a0]',0x53175e:'DWORD PTR [rdx+0x2fc]',0x531768:'edx,0xd',0x531772:'call   rax',0x531774:'lea    rax,[rbp-0x40]',
 0x531792:'call   5392dc',0x539360:'[rax+0x84]',0x5392ec:'[rax+0x8]',
 0x9632b6:'DWORD PTR [rax+0x8]',0x9693cf:'js     9693f6',0x9693db:'jle    9693f6',
 0x969240:'strcmp@plt',0x969247:'setg   al',0x45d3c6:'setb   al',
 0x96a393:'DWORD PTR [rbp-0x4],0x4',0x96a406:'call   95d242',0x95d24e:'DWORD PTR [rax+0x78]',
 0x96a41c:'QWORD PTR [rax+0x10]',0x96a423:'je     96a441',0x96a439:'QWORD PTR [rax]',0x96a43f:'jle    96a448',
 0x96a45d:'DWORD PTR [rax+0x8]',0x96a477:'call   970560',0x96a483:'call   95d242',
 0x97075c:'_Rb_tree_rebalance_for_erase',0x970773:'call   4c0a7c',0x970788:'QWORD PTR [rax+0x28],rdx',
 0x4b9ee8:'DWORD PTR [rax+0xc]',0x96a71e:'jge    96a72e',0x96a723:'shl    eax,0x10',0x96a726:'add    eax,DWORD PTR [rbp-0x8]',
 0xf5671a:'movsx  eax,BYTE PTR [rbp-0x5]',0xf56726:'edx,0x8000000b',0xf5672c:'setae  al',0xf56749:'neg    DWORD PTR [rbp-0xc]',0xf56768:'eax,0x12345678',
 0x5391df:'strcpy@plt',0x5391f6:'strcpy@plt',0x539202:'DWORD PTR [rax+0x80],edx'}
 for va,t in witnesses.items():assert t in rows[va],(hex(va),t,rows.get(va))
 for x in json.loads((R/'INPUTS.json').read_text()):
  q=(R.parent/x['path']).read_bytes();assert len(q)==x['bytes'] and sha(q)==x['sha256']
 reloc=subprocess.check_output(['readelf','-rW',str(a.elf)],text=True)
 for l in (R/'RELOCATIONS.txt').read_text().splitlines():assert l in reloc
 ranges=[(int(x['start'],16),int(x['end_exclusive'],16)) for x in e['ranges']]
 outside=set()
 for x in e['direct_calls']:
  va=int(x['from'],16);assert read(va,len(bytes.fromhex(x['bytes']))).hex()==x['bytes'];t=x['target']
  if not t.startswith('0x') or not any(lo<=int(t,16)<hi for lo,hi in ranges):outside.add(t)
 assert outside=={'0x13543c0','0x44b828','rax'}
 print(json.dumps({'result':'PASS','scope':'Static source-byte verification, not original GS execution or runtime equivalence.','elf_sha256':e['elf_sha256'],'ranges':len(e['ranges']),'bytes_verified':total,'instructions':len(rows),'witnesses':len(witnesses),'direct_calls':len(e['direct_calls']),'outside_captured_calls':sorted(outside),'input_files_verified':len(json.loads((R/'INPUTS.json').read_text()))},indent=2))
if __name__=='__main__':main()
