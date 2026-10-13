#!/usr/bin/env python3
"""Read-only original ELF and complete asm validation. Does not execute/emulate GS."""
import argparse,hashlib,json,re,struct,subprocess
from pathlib import Path
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES=[('slot9_caller',0x5317d4,0x5318cd),('attribute_getter',0x4d483a,0x4d4854),('npc_player_flag',0x4b9eee,0x4b9f07),('npc_owner_resolver',0x5ffb94,0x5ffbe0),('indexed_helper',0x5330c8,0x5331aa)]
WITNESSES={0x5317e5:'cmp QWORD PTR [rbp-0x30],0x0',0x5317ea:'je 5318c6',0x5317ff:'call 4b9eee',0x53180b:'je 53181d',0x531814:'call 5ffb94',0x531819:'mov QWORD PTR [rbp-0x20],rax',0x53181d:'mov DWORD PTR [rbp-0x14],0x0',0x53183a:'movzx eax,WORD PTR [rax+rdx*2+0x8]',0x53183f:'movsx ebx,ax',0x53185b:'call 4d483a',0x531860:'cmp ebx,eax',0x531867:'je 5318ab',0x531882:'call 4d483a',0x531887:'mov edx,eax',0x53189d:'call 5330c8',0x5318a2:'test eax,eax',0x5318a9:'jne 5318c5',0x5318ab:'add DWORD PTR [rbp-0x14],0x1',0x5318b8:'setl al',0x5318bd:'jne 531829',0x4d484c:'movsxd rdx,edx',0x4d484f:'mov eax,DWORD PTR [rax+rdx*4]',0x4b9efa:'mov eax,DWORD PTR [rax+0x138]',0x4b9f00:'and eax,0x200',0x5ffba7:'call 4b9eee',0x5ffbd2:'call 4d4f3c',0x5330e3:'jle 5330ef',0x533105:'js 533112',0x533110:'jle 53311c',0x533132:'mov WORD PTR [rax+rcx*2+0x8],dx',0x53315b:'mov WORD PTR [rax+rcx*2+0x8],dx',0x533186:'mov WORD PTR [rax+rcx*2+0x8],dx',0x53319d:'mov BYTE PTR [rax+0x1bc],dl'}
def need(ok,msg):
 if not ok:raise AssertionError(msg)
def norm(s):return ' '.join(s.split('#',1)[0].split(' <',1)[0].split())
def parse(text):
 rows=[]
 for line in text.splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)',line)
  if m:rows.append({'va':hex(int(m[1],16)),'source_hex':bytes.fromhex(m[2]).hex(),'instruction':norm(m[3])})
 return rows
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--elf',type=Path,required=True);a=ap.parse_args();base=Path(__file__).resolve().parent
 raw=a.elf.read_bytes();need(hashlib.sha256(raw).hexdigest()==PIN,'ELF identity')
 phoff=struct.unpack_from('<Q',raw,32)[0];psz,pnum=struct.unpack_from('<HH',raw,54)
 loads=[struct.unpack_from('<IIQQQQQQ',raw,phoff+i*psz) for i in range(pnum)]
 def at(va,n):
  hits=[raw[p[2]+va-p[3]:p[2]+va-p[3]+n] for p in loads if p[0]==1 and p[3]<=va and va+n<=p[3]+p[5]]
  need(len(hits)==1,f'PT_LOAD {va:x}');return hits[0]
 evidence={'elf_sha256':PIN,'functions':[]};allrows={}
 for name,lo,hi in RANGES:
  text=subprocess.check_output(['objdump','-d','-w','-M','intel',f'--start-address={lo}',f'--stop-address={hi}',str(a.elf)],text=True)
  rows=parse(text);need(rows==parse((base/'asm'/f'{name}.asm').read_text()),name+' full asm')
  pos=lo
  for r in rows:
   n=len(bytes.fromhex(r['source_hex']));need(int(r['va'],16)==pos and at(pos,n).hex()==r['source_hex'],name+' continuity/bytes');pos+=n
  need(pos==hi,name+' coverage');allrows.update({int(r['va'],16):r for r in rows})
  evidence['functions'].append({'name':name,'start':hex(lo),'end_exclusive':hex(hi),'bytes':hi-lo,'sha256':hashlib.sha256(at(lo,hi-lo)).hexdigest(),'instructions':rows})
 for va,want in WITNESSES.items():need(allrows[va]['instruction']==want,f'witness {va:x}')
 globals=[(0x1e955a8,0x72),(0x1e955ac,10),(0x1e955b4,0x191),(0x1e955b8,0x72),(0x1e955bc,10)]
 evidence['default_globals']=[{'va':hex(va),'raw_hex':at(va,4).hex(),'value':v} for va,v in globals]
 for va,v in globals:need(struct.unpack('<I',at(va,4))[0]==v,'default global')
 for va,target in [(0x531842,0x1e955b4),(0x531869,0x1e955b4),(0x531889,0x1e955b8),(0x5318af,0x1e955bc),(0x5330f2,0x1e955a8),(0x533107,0x1e955ac)]:
  b=bytes.fromhex(allrows[va]['source_hex']);need(va+len(b)+struct.unpack('<i',b[-4:])[0]==target,'RIP global')
 caller=evidence['functions'][0]['instructions']
 calls=[r['instruction'] for r in caller if r['instruction'].startswith('call ')]
 need(calls==['call 4b9eee','call 5ffb94','call 4d483a','call 4d483a','call 5330c8'],'all caller calls')
 local_owner=[r for r in caller if '[rbp-0x20]' in r['instruction']]
 need([r['va'] for r in local_owner]==['0x5317f0','0x531819'],'owner local written but never read')
 expected=['loop_index\tgetter_signed_index\tcache_offset\twire_selector\tnpc_relative_dword_offset']
 for i in range(10):expected.append(f'{i}\t{0x191+i:x}\t{0x168+2*i:x}\t{0x72+i:x}\t{0x1c0+4*(0x191+i):x}')
 need((base.parent.parent/'tests/GsSlot9AttributeCaller/INDEX_MAP.tsv').read_text().splitlines()==expected,'all10 index projection')
 saved=json.loads((base/'SOURCE_MAP.json').read_text())
 need(saved==evidence,'embedded evidence')
 contract=json.loads((base/'CONTRACT.json').read_text())
 root=base.parent.parent
 for f in contract['pinned_artifacts']:
  path=root/f['path'];need(path.is_file(),'missing '+f['path'])
  need(hashlib.sha256(path.read_bytes()).hexdigest()==f['sha256'],'artifact identity '+f['path'])
 traces=json.loads((root/'tests/GsSlot9AttributeCaller/TRACE_SCENARIOS.json').read_text())
 need(traces['schema']=='slot9-static-trace-proposals-v1' and len(traces['cases'])==12,'independent trace fixture schema/count')
 result={'result':'PASS','static_only':True,'native_execution_or_emulation':False,'functions':len(RANGES),'bytes':sum(h-l for _,l,h in RANGES),'instructions':sum(len(x['instructions']) for x in evidence['functions']),'semantic_witnesses':len(WITNESSES),'caller_direct_calls':len(calls),'mapping_rows':10,'elf_sha256':PIN,'pinned_artifacts':len(contract['pinned_artifacts']),'independent_trace_cases':len(traces['cases'])}
 print(json.dumps(result,indent=2))
if __name__=='__main__':main()
