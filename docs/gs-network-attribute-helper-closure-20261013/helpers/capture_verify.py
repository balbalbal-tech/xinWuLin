#!/usr/bin/env python3
"""Static read-only ELF evidence verifier/capture. Never loads or executes GS.
Default verifies existing artifacts; --capture explicitly refreshes only this directory.
"""
import argparse,hashlib,json,pathlib,re,sqlite3,struct,subprocess
R=pathlib.Path(__file__).resolve().parent
p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=pathlib.Path,required=True);p.add_argument('--capture',action='store_true');p.add_argument('--index',type=pathlib.Path);a=p.parse_args()
b=a.elf.read_bytes(); SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
assert hashlib.sha256(b).hexdigest()==SHA
ph=struct.unpack_from('<Q',b,32)[0];es,nn=struct.unpack_from('<HH',b,54)
segs=[struct.unpack_from('<IIQQQQQQ',b,ph+i*es) for i in range(nn)]
def read(v,n):
 for t,f,o,lo,pa,sz,ms,al in segs:
  if t==1 and lo<=v and v+n<=lo+sz:return b[o+v-lo:o+v-lo+n]
 raise ValueError(hex(v))
ranges={0x531ff6:0x532334,0x532334:0x532849,0x53284a:0x5329b1,0x5329b2:0x532b2e,0x532b2e:0x532e00,0x532e00:0x5330b1,0x5330b2:0x5330c7,0x5330c8:0x5331aa,0x5331aa:0x53326c,0x52fc68:0x52ff94,0x52ff94:0x5302f7,0x5302f8:0x5305df,0x5305e0:0x530a03,0x530a04:0x530fb6,0x530fb6:0x5312c7,0x5317d4:0x5318cd,0x5318ce:0x531ff5}
rows={};manifest=[]
(R/'asm').mkdir(exist_ok=True)
for lo,hi in sorted(ranges.items()):
 f=R/'asm'/f'{lo:x}.asm'
 if a.capture:f.write_bytes(subprocess.check_output(['objdump','-d','-w','-M','intel',f'--start-address={lo}',f'--stop-address={hi}',str(a.elf)]))
 chunks=[]
 for line in f.read_text().splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)',line)
  if not m:continue
  va=int(m[1],16);raw=bytes.fromhex(m[2]);assert read(va,len(raw))==raw
  rows[va]=(raw,m[3].split(' <')[0]);chunks.append((va,raw))
 assert chunks[0][0]==lo and chunks[-1][0]+len(chunks[-1][1])==hi
 for (v,x),(w,y) in zip(chunks,chunks[1:]):assert v+len(x)==w
 manifest.append({'file':str(f.relative_to(R)),'start':hex(lo),'end_exclusive':hex(hi),'bytes':hi-lo,'source_sha256':hashlib.sha256(read(lo,hi-lo)).hexdigest(),'asm_sha256':hashlib.sha256(f.read_bytes()).hexdigest()})
# Complete relative switch tables, including every default slot.
tables=[]
for fn,va,base,n,default,tail in [(0x531ff6,0x136d8b8,0xf,51,0x5322ba,0x5322c1),(0x532334,0x136d984,0x11,27,0x5327cf,0x5327d6),(0x53284a,0x136d9f0,0x2f,13,0x532937,0x53293e),(0x5329b2,0x136da24,0x34,28,0x532ab4,0x532abb),(0x532b2e,0x136da94,0x42,73,0x532d86,0x532d8d),(0x532e00,0x136dbb8,0x1c,85,0x533037,0x53303e)]:
 raw=read(va,n*4);targets=[va+d for d in struct.unpack('<'+'i'*n,raw)]
 entries=[{'selector':hex(base+i),'target':hex(t),'default':t==default} for i,t in enumerate(targets)]
 tables.append({'function':hex(fn),'table_va':hex(va),'selector_base':hex(base),'count':n,'default_target':hex(default),'common_tail':hex(tail),'source_hex':raw.hex(),'source_sha256':hashlib.sha256(raw).hexdigest(),'entries':entries})
constants=[]
for va,n in [(0x1e95560,96),(0x1e8d988,8)]:
 raw=read(va,n);constants.append({'va':hex(va),'bytes':n,'source_hex':raw.hex(),'source_sha256':hashlib.sha256(raw).hexdigest()})
# Resolve GOT table pointer through SHT_RELA rather than assuming on-disk value.
sh=struct.unpack_from('<Q',b,40)[0];esz,nsec,_=struct.unpack_from('<HHH',b,58);secs=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*esz) for i in range(nsec)]
rel=[]
for s in secs:
 if s[1]!=4:continue
 st=secs[s[6]]
 for off in range(s[4],s[4]+s[5],s[9]):
  target,info,add=struct.unpack_from('<QQq',b,off)
  if target!=0x1e8d988:continue
  idx=info>>32;kind=info&0xffffffff;sym=struct.unpack_from('<IBBHQQ',b,st[4]+idx*st[9]);val=add if kind==8 else sym[4]+(add if kind==1 else 0)
  rel.append({'target':hex(target),'kind':kind,'resolved':hex(val),'relocation_bytes':b[off:off+24].hex(),'symbol_bytes':b[st[4]+idx*st[9]:st[4]+idx*st[9]+24].hex()})
assert len(rel)==1 and rel[0]['resolved']=='0x1e95560'
# Contract fields each tie to exact instruction text and source bytes.
contract=json.loads((R/'CONTRACT.json').read_text())
byfn={t['function']:t for t in tables}; witnessed=0
for fn in contract['switch_helpers']:
 tab=byfn[fn['function']]
 expected={r['selector']:r['target'] for r in fn['cases']}
 assert {e['selector']:e['target'] for e in tab['entries'] if not e['default']}==expected
 for case in fn['cases']:
  for witness in case['witnesses']:
   va=int(witness['va'],16);assert witness['instruction'] in rows[va][1],(hex(va),witness,rows[va]);witnessed+=1
for w in contract['other_witnesses']:
 va=int(w['va'],16);assert w['instruction'] in rows[va][1],(w,rows[va]);witnessed+=1
refs=[]
if a.capture:
 assert a.index,'--capture requires --index'
 c=sqlite3.connect(f'file:{a.index}?mode=ro',uri=True)
 for target in list(byfn)+['0x5330b2','0x5330c8','0x5331aa']:
  t=int(target,16)
  for site,caller,target_,callee,kind in c.execute('select site,caller,target,callee,kind from calls where target=? or callee=? order by site',(t,t)):
   assert site in rows and rows[site][0][0]==0xe8 and site+5+struct.unpack('<i',rows[site][0][1:])[0]==t
   refs.append({'target':target,'call_site':hex(site),'caller':hex(caller),'kind':kind,'source_hex':rows[site][0].hex()})
 (R/'DIRECT_CALLS.json').write_text(json.dumps(refs,indent=2)+'\n')
else:
 refs=json.loads((R/'DIRECT_CALLS.json').read_text())
 for r in refs:
  site=int(r['call_site'],16);t=int(r['target'],16);raw=read(site,5)
  assert raw.hex()==r['source_hex'] and raw[0]==0xe8 and site+5+struct.unpack('<i',raw[1:])[0]==t
out={'source_elf_sha256':SHA,'scope':'Static byte/table/call-site checks only; no execution, emulation, SDK, network, or runtime edits','functions':manifest,'switch_tables':tables,'constants':constants,'got_relocation':rel,'case_witnesses_checked':witnessed,'direct_call_sites_checked':len(refs),'contract_sha256':hashlib.sha256((R/'CONTRACT.json').read_bytes()).hexdigest()}
if a.capture:(R/'EVIDENCE.json').write_text(json.dumps(out,indent=2)+'\n')
else:assert out==json.loads((R/'EVIDENCE.json').read_text()),'Evidence mismatch'
print(json.dumps({'result':'PASS','function_ranges':len(manifest),'source_bytes_checked':sum(x['bytes'] for x in manifest),'switch_entries':sum(t['count'] for t in tables),'accepted_switch_cases':sum(len(f['cases']) for f in contract['switch_helpers']),'witnesses_checked':witnessed,'direct_call_sites_checked':len(refs)},indent=2))
