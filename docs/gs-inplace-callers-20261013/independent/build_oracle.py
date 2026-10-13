#!/usr/bin/env python3
"""Source-first independent raw-read boundary fixtures. Never import production.
Frozen source-derived six caller models supply mathematical branch/store semantics.
This adapter resolves their semantic source reads into exact width/address/raw-bit
reads and adds slot1's previously hidden GOT/global-pool/pool-array native loads.
"""
import copy,datetime,gzip,hashlib,importlib.util,json,pathlib,re,struct,collections
ROOT=pathlib.Path(__file__).resolve().parent.parent
OUT=pathlib.Path(__file__).resolve().parent
ELFSHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
NPC=0x78912340; G=0x12340000; P=0x23450000; A=0x34560000; O=0x45670000
INPUTS={}; MODELS={}; COUNTS=collections.Counter(); EXCLUDED=[]
def sha(b):return hashlib.sha256(b).hexdigest()
def data(p):return gzip.decompress(p.read_bytes()) if p.suffix=='.gz' else p.read_bytes()
def load(p):return json.loads(data(p))
def record(p):
 p=p.resolve();raw=p.read_bytes();d=dict(path=str(p.relative_to(ROOT)),bytes=len(raw),sha256=sha(raw))
 if p.suffix=='.gz':z=gzip.decompress(raw);d.update(raw_bytes=len(z),raw_sha256=sha(z))
 INPUTS[d['path']]=d;return d
def module(n):
 p=ROOT/f'gs-slot{n}-readiness-20261013/oracle/oracle_model.py';record(p)
 spec=importlib.util.spec_from_file_location(f'old_slot{n}_source_oracle',p);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m

def verify_source():
 elf=ROOT/'gs-sync-static-20261013/SO2GameSvrD.unpacked.elf';e=elf.read_bytes();assert sha(e)==ELFSHA;record(elf)
 phoff=struct.unpack_from('<Q',e,32)[0];psz,pnum=struct.unpack_from('<HH',e,54);segments=[]
 for i in range(pnum):
  typ,flags,off,va,pa,sz,ms,align=struct.unpack_from('<IIQQQQQQ',e,phoff+i*psz)
  if typ==1:segments.append((va,va+sz,off))
 def get(va,size):
  for start,end,off in segments:
   if start<=va and va+size<=end:return e[off+va-start:off+va-start+size]
  raise AssertionError(hex(va))
 asmbytes=0;asminstr=0
 for n in range(1,7):
  base=ROOT/f'gs-slot{n}-readiness-20261013';oroot=base/'oracle'
  for name in ('REPORT.md','CONTRACT.json','EVIDENCE.json'):record(base/name)
  for p in sorted((base/'asm').glob('*.asm')):
   record(p)
   for line in p.read_text().splitlines():
    m=re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}(?:[ \t]+|$))+)',line)
    if m:
     va=int(m[1],16);b=bytes.fromhex(m[2]);assert get(va,len(b))==b,(p,hex(va));asmbytes+=len(b);asminstr+=1
  man=oroot/('FROZEN_BASE_MANIFEST.json' if n==5 else 'ORACLE_MANIFEST.json');d=load(man);record(man)
  for entry in d['files']:
   p=(base if n==3 else oroot)/entry['path']
   assert p.exists(),p
   r=record(p);assert r['sha256']==entry['sha256'],p
   if 'uncompressed_sha256' in entry:assert r['raw_sha256']==entry['uncompressed_sha256']
  MODELS[n]=module(n)
 record(ROOT/'gs-checker-composition-readiness-20261013/REPORT.md')
 record(ROOT/'gs-slot4-readiness-20261013/oracle/RESET_SPEC.json')
 return dict(elf_sha256=ELFSHA,asm_instructions=asminstr,asm_bytes=asmbytes,oracle_models_verified_against_original_freezes=6)

def raw_event(width,address,value,before):
 return dict(width=width,address=f'{address:016x}',value=f'{value&((1<<width)-1):0{width//4}x}',before=before)

def old_derive(n,inp):
 if n==1:return MODELS[n].evaluate(inp)
 if n==5:return MODELS[n].run_case(inp)
 return MODELS[n].derive(inp)

def convert(n,inp):
 """Expected raw reads carry full state, but input rows strip every expected state."""
 d=old_derive(n,inp);events=[];npc=NPC if n==5 or inp.get('npc_present',True) else 0
 if n==6 and npc:npc=int(inp['npc_handle_raw64_hex'],16)
 if n==5:
  before=d['initial_checker_hex'];after=d['final_checker_hex'];m=bytearray.fromhex(before)
  for e in d['events']:
   if e['kind'] in ('checker_write','external_test_write'):
    off=e['offset'];w=e['bits']//8;m[off:off+w]=e['value'].to_bytes(w,'little')
   elif e['kind']=='source_read':
    assert sha(m)==e['state_before_sha256'];name=e['source'];arg=e['arguments'];v=e['value'];w=e['bits']
    if name=='npc_flag':addr=npc+0x138
    elif name=='npc_owner_index':addr=npc+0x13c
    elif name=='global_object':addr=0x1e8e4c8
    elif name=='global_pool':addr=arg[0]+0x12a9e0
    elif name=='pool_count':addr=arg[0]+8
    elif name=='pool_array':addr=arg[0]
    elif name=='owner_entry':addr=arg[0]+8*arg[1]
    elif name=='owner_92a90':addr=arg[0]+0x92a90
    elif name.startswith('attribute_'):addr=npc+0x1c0+4*int(name[10:],16)
    else:raise AssertionError(name)
    events.append(raw_event(w,addr,v,m.hex()))
  assert m.hex()==after
  exit_='return' if d['stop']!='invalid_source_precondition' else 'guard'
  if d['stop']=='unsupported_source_domain':raise ValueError('old malformed count')
 else:
  before=inp['initial_checker_hex'];after=d['final_state']['checker_hex'];exit_='return'
  glob,pool,array,owner=G,P,A,O
  for e in d['observable_reads']:
   p=e['port'];b=e['state_before']['checker_hex']
   width=next((w for w in (16,32,64) if f'raw{w}_hex' in e),32)
   v=int(e[f'raw{width}_hex'],16) if f'raw{width}_hex' in e else e.get('value',0)
   if p=='flag':addr=npc+0x138
   elif p=='owner_index':addr=npc+0x13c
   elif p=='global':addr=0x1e8e4c8;glob=v
   elif p=='pool_pointer':addr=int(e['argument_raw64_hex'],16)+0x12a9e0;pool=v
   elif p=='pool_count':addr=pool+8
   elif p=='pool_array':addr=pool;array=v
   elif p=='pool_entry':
    if n==1:
     events.append(raw_event(64,pool,array,b));v=owner if e['present'] else 0;width=64
    addr=array+8*e['index'];owner=v
   elif p=='attr':addr=npc+0x1c0+4*e['index']
   elif p=='qword':addr=npc+0x1800
   elif p=='owner_value':addr=owner+0x87180
   elif p in ('direct16','direct32'):addr=npc+e['offset']
   elif p=='owner_field':addr=int(e['argument_raw64_hex'],16)+e['index']
   else:raise AssertionError(p)
   events.append(raw_event(width,addr,v,b))
   if n==1 and p=='owner_index':
    # 5ffbbf / 5ffbc6 precede leaf's 4d4f47 signed negative-index gate.
    events.append(raw_event(64,0x1e8e4c8,glob,b));events.append(raw_event(64,glob+0x12a9e0,pool,b))
 return dict(op='slot',slot=n,npc=f'{npc:016x}',reads=[{k:v for k,v in e.items() if k!='before'} for e in events]),dict(op='slot',before=before,after=after,events=events,exit=exit_)

def changed_initial(n,inp,before):
 r=copy.deepcopy(inp)
 if n==5:r['state_hex']=before;r.pop('cache_values',None)
 else:r['initial_checker_hex']=before
 return r

def reset(before,op,owner=0x9876543210):
 m=bytearray.fromhex(before)
 if op=='drain':m[0x1bc]=0
 else:
  spec=load(ROOT/'gs-slot4-readiness-20261013/oracle/RESET_SPEC.json')
  if op=='reset_full':m[0x1a0:0x1a8]=owner.to_bytes(8,'little')
  for s in spec['full_stores' if op=='reset_full' else 'partial_stores']:
   o=int(s['offset'],16);m[o:o+s['width']]=s['value'].to_bytes(s['width'],'little')
  if op=='reset_full':
   m[0x158:0x160]=m[0x150:0x158]
   for s in spec['full_bulk_zero']:
    o=int(s['offset'],16);m[o:o+s['size']]=bytes(s['size'])
 st=dict(op=op)
 if op=='reset_full':st['owner']=f'{owner:016x}'
 return st,dict(op=op,before=before,after=m.hex(),events=[],exit='return')

def envelope(id,category,steps):
 ins=[s[0] for s in steps];ex=[s[1] for s in steps]
 for a,b in zip(ex,ex[1:]):assert a['after']==b['before']
 return dict(id=id,category=category,before=ex[0]['before'],steps=ins),dict(id=id,steps=ex,after=ex[-1]['after'])

def contains_hooks(inp):return '"mutations"' in json.dumps(inp) or '"source_hooks"' in json.dumps(inp)

def get_rows(n):
 root=ROOT/f'gs-slot{n}-readiness-20261013/oracle'
 if n==5:
  p=root/'fixtures.jsonl';record(p);return [json.loads(x) for x in p.read_text().splitlines()]
 p=root/'source_scenarios.json';p=p if p.exists() else p.with_suffix('.json.gz');record(p);return load(p)['scenarios']

def build():
 source=[];guards=[];seeds={};legacy=collections.Counter()
 for n in range(1,7):
  seeds[n]=[]
  for row in get_rows(n):
   inp=row['case' if n==5 else 'input'];id=inp['id'] if n==5 else row['id']
   d=old_derive(n,inp)
   # Recompute the whole frozen source-derived expected document independently of new production.
   if n!=5:assert d==row['expected'],(n,id)
   else:
    assert d['final_checker_hex']==row['expected']['final_checker_hex'],id
    assert d['stop']==row['expected']['stop'],id
   legacy[n]+=1
   if contains_hooks(inp):EXCLUDED.append(dict(slot=n,id=id,reason='OLD explicit alias-writing probe; new API normal domain is read-only observation'));continue
   if n==5 and d['stop'] in ('invalid_source_precondition','unsupported_source_domain'):
    # Null owner cases are tested explicitly below; arbitrary invalid old named-port values are not raw-byte sources.
    EXCLUDED.append(dict(slot=n,id=id,reason=d['stop']));continue
   c=convert(n,inp);source.append(envelope(f's{n}_{id}',row.get('category','frozen_source_single'),[c]));seeds[n].append((id,inp,c))
  # Re-run every normal single case on exactly the returned backing; then count-only
  # drain and rerun. Sources are re-read; no expected cache is inserted into state.
  for id,inp,c in seeds[n]:
   d2=convert(n,changed_initial(n,inp,c[1]['after']))
   dr=reset(d2[1]['after'],'drain')
   d3=convert(n,changed_initial(n,inp,dr[1]['after']))
   source.append(envelope(f's{n}_same_state_drain_{id}','same_state_then_count_only_drain',[c,d2,dr,d3]))
  # Every normal single input is also exercised after partial and full resets.
  # This intentionally includes stale pairs, padding and source narrow recurrence.
  for id,inp,c in seeds[n]:
   pr=reset(c[1]['after'],'reset_partial');c2=convert(n,changed_initial(n,inp,pr[1]['after']))
   fr=reset(c2[1]['after'],'reset_full');c3=convert(n,changed_initial(n,inp,fr[1]['after']))
   invalid = []
   if n==5:
    for state in (pr[1]['after'],fr[1]['after']):
     invalid.extend(e for e in old_derive(n,changed_initial(n,inp,state))['events'] if e['kind']=='invalid_source_read' and e.get('reason')!='null resolved owner')
   if invalid:
    EXCLUDED.append(dict(slot=n,id=f'resets_{id}',reason='Extended reset reaches old named-port poison: '+str(invalid)))
   else:source.append(envelope(f's{n}_resets_{id}','same_state_partial_full_reset',[c,pr,c2,fr,c3]))
  # Every read position of one case per unique read/state signature, including
  # post-commit fault observation, is a managed test-boundary fault, not C++ ABI.
  chosen=[];seen=set()
  for id,inp,c in seeds[n]:
   signature=tuple((e['width'],e['address'],int(e['before'][0x1bc*2:0x1bc*2+2],16)) for e in c[1]['events'])
   if signature in seen:continue
   seen.add(signature);chosen.append((id,c))
  for id,c in chosen:
   for i,e in enumerate(c[1]['events']):
    st=copy.deepcopy(c[0]);st['reads']=st['reads'][:i+1];st['reads'][-1]['throw']=True
    ex=dict(op='slot',before=c[1]['before'],after=e['before'],events=copy.deepcopy(c[1]['events'][:i+1]),exit='read_fault');ex['events'][-1]['throw']=True
    guards.append(envelope(f's{n}_fault_{id}_{i}','NEW_raw_boundary_throw_prefix',[(st,ex)]))
  # NEW preconditions and original NPC-null branch ordering are separate.
  base=seeds[n][0][2][1]['before']
  for count in (6,127,128,255):
   m=bytearray.fromhex(base);m[0x1bc]=count;b=m.hex()
   for npc in (0,NPC):
    ret=n<=3 and npc==0;st=dict(op='slot',slot=n,npc=f'{npc:016x}',reads=[])
    ex=dict(op='slot',before=b,after=b,events=[],exit='return' if ret else 'guard')
    guards.append(envelope(f's{n}_malformed_count{count}_npc{npc}','NEW_count_guard_and_native_null_order',[(st,ex)]))
  for length in (0,447,449):
   b=(bytes.fromhex(base)+b'\x7e')[:length].hex()
   for npc in (0,NPC):
    st=dict(op='slot',slot=n,npc=f'{npc:016x}',reads=[]);ex=dict(op='slot',before=b,after=b,events=[],exit='return' if n<=3 and npc==0 else 'guard')
    guards.append(envelope(f's{n}_malformed_length{length}_npc{npc}','NEW_shape_guard_and_native_null_order',[(st,ex)]))
  for npc in (0,NPC):
   st=dict(op='slot',slot=n,npc=f'{npc:016x}',memory_null=True,reads=[]);ex=dict(op='slot',before=base,after=base,events=[],exit='return' if n<=3 and npc==0 else 'guard')
   guards.append(envelope(f's{n}_missing_memory_npc{npc}','NEW_missing_memory_guard_and_native_null_order',[(st,ex)]))
  # Valid checker plus null NPC must still not manufacture normal return in slots4..6.
  if n>=4:
   st=dict(op='slot',slot=n,npc='0000000000000000',reads=[]);ex=dict(op='slot',before=base,after=base,events=[],exit='guard')
   guards.append(envelope(f's{n}_null_npc','NEW_null_npc',[(st,ex)]))
 # All old slot5 null-owner fixtures retain their real prefix; do not count a made-up null-address read.
 for row in get_rows(5):
  inp=row['case'];d=old_derive(5,inp)
  if not contains_hooks(inp) and d['stop']=='invalid_source_precondition' and any(e.get('reason')=='null resolved owner' for e in d['events']):
   c=convert(5,inp);guards.append(envelope('s5_owner_null_'+inp['id'],'NEW_null_owner_at_stage4_prefix',[c]))
 # One real shared 448B backing crosses all six callers in source order, repeats,
 # and resets; input cache state never replaced between caller steps.
 for start in (0,1,2,3,4,5):
  before=seeds[1][0][2][1]['before'];b=bytearray.fromhex(before);b[0x1bc]=start;cur=b.hex();chain=[]
  selected={n:next((v for v in seeds[n] if any(e['before']!=v[2][1]['before'] for e in v[2][1]['events'])),seeds[n][-1]) for n in range(1,7)}
  for cycle in range(3):
   for n in range(1,7):
    c=convert(n,changed_initial(n,selected[n][1],cur));chain.append(c);cur=c[1]['after']
   r=reset(cur,['drain','reset_partial','reset_full'][cycle]);chain.append(r);cur=r[1]['after']
  source.append(envelope(f'shared_six_callers_count{start}','six_callers_shared_backing_and_resets',chain))
 normal=[]
 for pair in source:
  if any(s['exit']=='guard' for s in pair[1]['steps']):
   pair[0]['category']='NEW_null_owner_linked_prefix';guards.append(pair)
  else:normal.append(pair)
 source=normal
 return source,guards,dict(legacy_recomputed=dict(legacy),normal_seed_counts={n:len(v) for n,v in seeds.items()},excluded=EXCLUDED)

def write_rows(name,rows):
 raw=b''.join(json.dumps(x,separators=(',',':'),sort_keys=True).encode()+b'\n' for x in rows);z=gzip.compress(raw,mtime=0)
 p=OUT/name;p.write_bytes(z);return dict(path=p.name,bytes=len(z),sha256=sha(z),raw_bytes=len(raw),raw_sha256=sha(raw),rows=len(rows))

def main():
 proof=verify_source();source,guards,coverage=build();files=[]
 for name,pairs in [('source',source),('new_guards',guards)]:
  files.append(write_rows(f'{name}.inputs.jsonl.gz',[x[0] for x in pairs]));files.append(write_rows(f'{name}.expected.jsonl.gz',[x[1] for x in pairs]))
  coverage[name]=dict(cases=len(pairs),steps=sum(len(x[1]['steps']) for x in pairs),source_reads=sum(len(s['events']) for x in pairs for s in x[1]['steps']))
 (OUT/'COVERAGE.json').write_text(json.dumps(coverage,indent=2)+'\n')
 (OUT/'SOURCE_INPUTS.json').write_text(json.dumps(dict(proof=proof,files=list(INPUTS.values())),indent=2)+'\n')
 freeze=dict(frozen_at_utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),production_read_before_freeze=True,revision=2,revision_reason='Independent source-model self-audit moved 12 generated null-owner linked sequences to NEW file and omitted 1 reset extension that consumed an old POISON marker. No production result or actual was read to revise expectations; v1 freeze is retained.',source_elf_sha256=ELFSHA,source_proof=proof,files=files)
 for name in ('build_oracle.py','SOURCE_INPUTS.json','COVERAGE.json','SCHEMA.md'):
  p=OUT/name;b=p.read_bytes();freeze['files'].append(dict(path=name,bytes=len(b),sha256=sha(b)))
 (OUT/'FREEZE.json').write_text(json.dumps(freeze,indent=2)+'\n');print(json.dumps(dict(files=files,coverage={k:v for k,v in coverage.items() if k!='excluded'},proof=proof),indent=2))
if __name__=='__main__':main()
