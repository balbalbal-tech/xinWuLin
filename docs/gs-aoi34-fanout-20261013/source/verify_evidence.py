#!/usr/bin/env python3
'''Pure static bytes/ELF/xref verification. No target-code execution or emulation.'''
from pathlib import Path
import argparse,hashlib,json,re,struct,subprocess
H=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,default=H.parent,help='Fallback workspace/dependency root');ap.add_argument('--elf',type=Path,help='Explicit original ELF location; hash must match');args=ap.parse_args();R=args.root.resolve()
m=json.loads((H/'EVIDENCE.json').read_text());ELF=args.elf.resolve() if args.elf else R/m['elf_path'];b=ELF.read_bytes()
assert hashlib.sha256(b).hexdigest()==m['elf_sha256']
p=struct.unpack_from('<Q',b,32)[0];e,n=struct.unpack_from('<HH',b,54);loads=[struct.unpack_from('<IIQQQQQQ',b,p+e*i) for i in range(n)]
def at(a,n):
 for t,f,o,v,_,z,mem,al in loads:
  if t==1 and v<=a and a+n<=v+z:return b[o+a-v:o+a-v+n]
 raise ValueError(hex(a))
rows=nb=0
for r in m['functions']:
 s,t=int(r['start'],16),int(r['end_exclusive'],16);a=(H/r['path']).read_bytes()
 assert hashlib.sha256(at(s,t-s)).hexdigest()==r['code_sha256']
 assert hashlib.sha256(a).hexdigest()==r['asm_sha256']
 for line in a.decode().splitlines():
  q=re.match(r'^\s*([0-9a-f]+):\s+((?:[0-9a-f]{2}(?:\s+|$))+)',line)
  if q:
   raw=bytes.fromhex(q[2]);assert at(int(q[1],16),len(raw))==raw;rows+=1;nb+=len(raw)
for r in m['frozen_inputs']:
 frozen=H/'dependencies'/r['path']
 if not frozen.is_file():frozen=R/r['path']
 assert hashlib.sha256(frozen.read_bytes()).hexdigest()==r['sha256']
for d in m['data']:assert at(int(d['va'],16),len(bytes.fromhex(d['raw_hex']))).hex()==d['raw_hex']
assert struct.unpack('<Q',at(0x1c1c7b8,8))[0]==0x4b9c55
assert struct.unpack('<Q',at(0x1c22580,8))[0]==0x5d74e8
assert 0x13ad840+struct.unpack('<i',at(0x13ad844,4))[0]==0x676ab6
# Independent relocation parse, compared with captured symbol values.
so=struct.unpack_from('<Q',b,40)[0];se,sn=struct.unpack_from('<HH',b,58);secs=[struct.unpack_from('<IIQQQQIIQQ',b,so+se*i) for i in range(sn)];observed={}
for sec in secs:
 if sec[1]!=4:continue
 sy=secs[sec[6]];ss=secs[sy[6]]
 for o in range(sec[4],sec[4]+sec[5],sec[9] or 24):
  a,i,ad=struct.unpack_from('<QQq',b,o)
  if hex(a) not in {x['got'] for x in m['relocations']}:continue
  sym=struct.unpack_from('<IBBHQQ',b,sy[4]+(i>>32)*sy[9]);st=ss[4]+sym[0];observed[hex(a)]=(i&0xffffffff,ad,hex(sym[4]),b[st:b.index(b'\0',st)].decode())
for r in m['relocations']:assert observed[r['got']]==(r['type'],r['addend'],r['symbol_value'],r['symbol'])
# Instruction witnesses that establish zeroing and the only constructor installs.
for a,h in {0x6483f4:'bad00a0000',0x6483f9:'be00000000',0x648411:'48899050020000',0x64841c:'48c7805802000000000000',0x648432:'488990d0060000',0x64843d:'48c780d806000000000000',0x6503aa:'488b0402',0x6503ae:'4885c0',0x6503b1:'0f8499000000',0x6d1543:'0fb600',0x6d1577:'8b55ac',0x6d159c:'8910',0x6d1666:'8910',0x64c371:'41b864000000'}.items():assert at(a,len(bytes.fromhex(h))).hex()==h,hex(a)
scan=json.loads((H/'TABLE_DIRECT_CALL_SCAN.json').read_text())['targets'];nsite=0;this_readers=0
for t in scan:
 assert 'this_uses' in t
 this_readers+=bool(t['this_uses'])
 for site in t['sites']:
  a=int(site['lea'],16);call=int(site['call'],16);assert at(a,7)==bytes.fromhex('488db850290000');assert at(a-7,3)==bytes.fromhex('488b05');assert a+struct.unpack('<i',at(a-4,4))[0]==0x1e8c9e8
  assert at(call,1)==b'\xe8';assert call+5+struct.unpack('<i',at(call+1,4))[0]==int(t['target'],16);assert site['got_base_matches'] and site['indexed_direct_call_matches'];nsite+=1
 a=subprocess.check_output(['objdump','-d','-M','intel',f'--start-address={int(t["target"],16)}',f'--stop-address={int(t["end"],16)}',str(ELF)],text=True);a=re.sub(' <[^>]*>','',a)
 portable=re.sub(r'^.*: +file format elf64-x86-64$', '', a, flags=re.M)
 assert hashlib.sha256(portable.encode()).hexdigest()==t['portable_disassembly_sha256']
assert len(scan)==159 and nsite==784 and this_readers==29
out={'status':'PASS_STATIC_EVIDENCE','elf_sha256':m['elf_sha256'],'ranges':len(m['functions']),'asm_rows':rows,'asm_bytes':nb,'frozen_inputs':len(m['frozen_inputs']),'relocations':len(m['relocations']),'data_witnesses':len(m['data']),'table_lea_direct_call_sites':nsite,'table_direct_callee_count':len(scan),'callee_saved_this_readers':this_readers,'default_modifier_34':'NULL after normal constructor; dispatcher does not call a function','whole_program_alias_write_exclusion':'NOT_PROVEN','implementation_tests':'NOT_RUN','gs_executed_or_emulated':False,'sdk_used':False,'production_changed':False,'git_library_host_used':False}
print(json.dumps(out,indent=2))
