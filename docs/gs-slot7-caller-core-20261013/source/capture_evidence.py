#!/usr/bin/env python3
"""Capture only declared local functions from source ELF. Never run/emulate ELF."""
import hashlib,json,re,struct,subprocess
from pathlib import Path
R=Path(__file__).resolve().parent
E=R.parent/'gs-sync-static-20261013/SO2GameSvrD.unpacked.elf'
H='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ranges=[
('slot7_relation',0x53159a,0x5317c6),
('relation_record_lookup',0x96322a,0x9632d1),
('relation_evaluator',0x96a358,0x96a490),
('relation_pair_key',0x96a6e6,0x96a73f),
('name_hash',0xf566e9,0xf5676f),
('entry_constructor',0x5391ba,0x53920a),
('entry_vector_iterators',0x5392b6,0x539395),
('entry_vector_iterator_helpers',0x539552,0x53957c),
('record_pool_lookup',0x9693c0,0x9693fe),
('lookup_wrappers',0x9693fe,0x969476),
('record_index_find',0x969a72,0x969b58),
('record_name_comparator',0x96921e,0x96924c),
('record_index_lower_bound_helpers',0x969eaa,0x969fde),
('record_index_value_helpers',0x96a19f,0x96a1c3),
('record_index_root',0x4c0168,0x4c017a),
('record_index_children',0x4c0926,0x4c094a),
('evaluator_wrappers',0x9704e8,0x970586),
('override_find_end_erase',0x970658,0x97078e),
('override_lower_bound_helpers',0x970a00,0x970b28),
('override_value_helpers',0x970c8e,0x970cb2),
('override_comparator',0x45d3a8,0x45d3cc),
('override_root',0x4c02d0,0x4c02e2),
('override_children_destroy',0x4c0a58,0x4c0b02),
('override_allocator_destroy',0x4c1138,0x4c11e0),
('override_allocator_destroy_helpers',0x4c15b0,0x4c1608),
('override_allocator_noop',0x4c16ba,0x4c16c4),
('record_default_relation',0x95d242,0x95d254),
('record_key_field',0x4b9edc,0x4b9eee),
('import_strcmp',0x44bc18,0x44bc28),
('import_strcpy',0x44b3e8,0x44b3f8),
('import_tree_erase',0x44bce8,0x44bcf8),
]
data=E.read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest();assert sha(data)==H
ph=struct.unpack_from('<Q',data,32)[0];es,num=struct.unpack_from('<HH',data,54)
segs=[struct.unpack_from('<IIQQQQQQ',data,ph+i*es) for i in range(num)]
def read(a,n):
 for kind,_,off,base,_,sz,_,_ in segs:
  if kind==1 and base<=a and a+n<=base+sz:return data[off+a-base:off+a-base+n]
 raise ValueError(hex(a))
items=[];calls=[]
for name,a,b in ranges:
 p=R/'asm'/f'{name}.asm';txt=subprocess.check_output(['objdump','-d','-w','-Mintel',f'--start-address={a}',f'--stop-address={b}',str(E.relative_to(R.parent))],cwd=R.parent,text=True);p.write_text(txt)
 cursor=a;count=0
 for l in txt.splitlines():
  m=re.match(r'^\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)',l)
  if not m:continue
  va=int(m[1],16);bs=bytes.fromhex(m[2]);assert va==cursor and read(va,len(bs))==bs
  assert '(bad)' not in m[3] and '.byte' not in m[3]
  cursor+=len(bs);count+=1
  if m[3].startswith('call'):
   t=re.search(r'call\s+([0-9a-f]+)\s',m[3]);calls.append({'from':hex(va),'target':hex(int(t[1],16)) if t else m[3].split()[-1],'instruction':m[3],'bytes':bs.hex()})
 assert cursor==b,(name,hex(cursor),hex(b))
 items.append({'path':str(p.relative_to(R)),'start':hex(a),'end_exclusive':hex(b),'bytes':b-a,'instructions':count,'asm_sha256':sha(p.read_bytes()),'source_sha256':sha(read(a,b-a))})
reloc=subprocess.check_output(['readelf','-rW',str(E)],text=True)
lines=[l for l in reloc.splitlines() if any(t in l for t in ['0000000001e8e4c8 ',' strcmp@',' strcpy@','_ZSt28_Rb_tree_rebalance_for_erase'])]
(R/'RELOCATIONS.txt').write_text('\n'.join(lines)+'\n')
inputs=['attribute-scheduler-readiness-20261013/asm/slot7_relation.asm','attribute-scheduler-readiness-20261013/REPORT.md','gs-property-dispatch-20261013/REPORT.md','gs-property-dispatch-20261013/53159a.asm','gs-attribute-helper-closure-20261013/helpers/REPORT.md','gs-attribute-helper-closure-20261013/init/INIT_CONTRACT.json','gs-attribute-helper-closure-20261013/init/REPORT.md','gs-attribute-helper-closure-20261013/init/evidence/5312c8.asm','gs-attribute-helper-closure-20261013/init/evidence/5314a4.asm']
verified=[]
for q in inputs:
 p=R.parent/q
 if p.exists():verified.append({'path':q,'bytes':p.stat().st_size,'sha256':sha(p.read_bytes())})
(R/'INPUTS.json').write_text(json.dumps(verified,indent=2)+'\n')
(R/'EVIDENCE.json').write_text(json.dumps({'elf':str(E.relative_to(R.parent)),'elf_sha256':H,'scope':'Static source-byte evidence only; original GS never executed or emulated.','ranges':items,'direct_calls':calls,'global_got':{'address':'0x1e8e4c8','relocation':'R_X86_64_GLOB_DAT','symbol':'g_GlobalVariable','symbol_value':'0x1f67ea0','sender_offset':'0x130b20','record_manager_offset':'0x172cf0','relation_manager_offset':'0x1a2fb0'},'external_boundaries':['strcmp@GLIBC_2.2.5 via 0x44bc18','strcpy@GLIBC_2.2.5 via 0x44b3e8 (entry construction contextual only)','std::_Rb_tree_rebalance_for_erase via 0x44bce8','operator delete[](void*) 0x13543c0; allocator internals not reimplemented','_Unwind_Resume 0x44b828; abnormal control flow excluded','indirect sender reloaded from global+0x130b20 at 0x53174c']},indent=2)+'\n')
print(json.dumps({'ranges':len(items),'bytes':sum(x['bytes'] for x in items),'instructions':sum(x['instructions'] for x in items),'calls':len(calls)},indent=2))
