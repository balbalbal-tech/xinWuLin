#!/usr/bin/env python3
'''Static byte-pattern/direct-xref navigation only, no execution or emulation.'''
import argparse,struct,sqlite3,subprocess,re,json,collections,hashlib
from pathlib import Path
R=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,default=R.parent);args=ap.parse_args();ROOT=args.root.resolve()
E=ROOT/'gs-sync-static-20261013/SO2GameSvrD.unpacked.elf'; b=E.read_bytes()
C=sqlite3.connect('file:'+str(ROOT/'gs-sync-static-20261013/architecture.sqlite')+'?mode=ro',uri=True)
p=struct.unpack_from('<Q',b,32)[0];s,n=struct.unpack_from('<HH',b,54);calls=collections.defaultdict(list)
for j in range(n):
 t,f,o,v,_,z,m,l=struct.unpack_from('<IIQQQQQQ',b,p+j*s)
 if t!=1 or not f&1:continue
 d=b[o:o+z];i=0
 while (i:=d.find(bytes.fromhex('488db850290000'),i))>=0:
  call=i+7
  if d[call]==0xe8:
   target=v+call+5+struct.unpack_from('<i',d,call+1)[0]
   row=C.execute('select site,caller,target from calls where site=?',(v+call,)).fetchone()
   got_before=d[i-7:i]
   got_matches=got_before[:3]==bytes.fromhex('488b05') and v+i+struct.unpack('<i',got_before[3:])[0]==0x1e8c9e8
   calls[target].append({'lea':hex(v+i),'call':hex(v+call),'got_base_matches':got_matches,'indexed_direct_call_matches':bool(row and row[2]==target)})
  i+=1
out=[]
for target,sites in sorted(calls.items()):
 fn=C.execute('select end from functions where start=?',(target,)).fetchone()
 if not fn:out.append({'target':hex(target),'sites':sites,'missing_function':True});continue
 a=subprocess.check_output(['objdump','-d','-M','intel',f'--start-address={target}',f'--stop-address={fn[0]}',str(E)],text=True)
 a=re.sub(' <[^>]*>','',a)
 lines=[x.strip() for x in a.splitlines() if re.match(r'^\s*[0-9a-f]+:',x)]
 save=[x for x in lines[:20] if re.search(r'mov\s+QWORD PTR \[rbp-0x[0-9a-f]+\],rdi$',x)]
 if len(save)!=1:out.append({'target':hex(target),'sites':sites,'prologue_gap':save});continue
 slot=re.search(r'\[rbp-0x[0-9a-f]+\]',save[0]).group()
 reads=[]
 for j,line in enumerate(lines):
  if slot in line and line!=save[0]: reads.append('\n'.join(lines[j:j+16]))
 out.append({'target':hex(target),'end':hex(fn[0]),'sites':sites,'this_saved':save[0],'this_uses':reads,'disassembly_sha256':hashlib.sha256(a.encode()).hexdigest(),'portable_disassembly_sha256':hashlib.sha256(re.sub(r'^.*: +file format elf64-x86-64$', '', a, flags=re.M).encode()).hexdigest()})
(R/'TABLE_DIRECT_CALL_SCAN.json').write_text(json.dumps({'scope':'784 exact lea rdi,[rax+0x2950];call sites; indexed call match only, not complete alias/writer proof','targets':out},indent=2)+'\n')
print('targets',len(out),'sites',sum(len(x['sites']) for x in out),'methods_reading_this',sum(bool(x.get('this_uses')) for x in out),'gaps',[x['target'] for x in out if 'this_uses' not in x])
