#!/usr/bin/env python3
"""Verify narrowly scoped static source evidence. Never load, execute or emulate GS.
Default is read-only; --capture writes only SOURCE_EVIDENCE.json in this directory.
"""
import argparse,hashlib,json,pathlib,re,struct
R=pathlib.Path(__file__).resolve().parent
p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=pathlib.Path,required=True);p.add_argument('--capture',action='store_true');a=p.parse_args()
b=a.elf.read_bytes();sha='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';assert hashlib.sha256(b).hexdigest()==sha
ph=struct.unpack_from('<Q',b,32)[0];es,nn=struct.unpack_from('<HH',b,54)
segs=[struct.unpack_from('<IIQQQQQQ',b,ph+i*es) for i in range(nn)]
def read(v,n):
 for t,f,o,lo,pa,sz,ms,al in segs:
  if t==1 and lo<=v and v+n<=lo+sz:return b[o+v-lo:o+v-lo+n]
 raise ValueError(hex(v))
sources={0x5318ce:('../gs-attribute-helper-closure-20261013/helpers/asm/5318ce.asm',0x531ff5),0x5331aa:('../gs-attribute-helper-closure-20261013/helpers/asm/5331aa.asm',0x53326c),0x64e624:('../gs-network-contract-20261013/asm/64e624.asm',0x64e80b),0x5188ba:('asm/5188ba.asm',0x5188cb),0x5175e6:('asm/5175e6.asm',0x5175f7),0x4d4854:('asm/4d4854.asm',0x4d4865),0xd13e9e:('asm/d13e9e.asm',0xd13ee3),0xd13ee4:('asm/d13ee4.asm',0xd13f29),0x4b9eee:('asm/4b9eee.asm',0x4b9f07),0x5ffb94:('asm/5ffb94.asm',0x5ffbe0),0x4d483a:('asm/4d483a.asm',0x4d4854),0x4d48e2:('asm/4d48e2.asm',0x4d4906),0x4e3452:('asm/4e3452.asm',0x4e34a6),0x4d4f3c:('asm/4d4f3c.asm',0x4d4f79),0x4bb42e:('asm/4bb42e.asm',0x4bb46b)}
rows={};manifest=[];calls=[]
for lo,(path,hi) in sorted(sources.items()):
 data=(R/path).read_bytes();chunks=[]
 for line in data.decode().splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)',line)
  if not m:continue
  va=int(m[1],16);raw=bytes.fromhex(m[2]);ins=m[3].split(' <')[0];assert read(va,len(raw))==raw
  rows[va]=(raw,ins);chunks.append((va,raw))
  if ins.startswith('call '):
   assert raw[0]==0xe8 and len(raw)==5,'unexpected indirect call'
   dst=va+5+struct.unpack('<i',raw[1:])[0];assert dst in sources,('unclosed direct callee',hex(dst))
   calls.append({'site':hex(va),'caller':hex(lo),'target':hex(dst),'source_hex':raw.hex()})
 assert chunks[0][0]==lo and chunks[-1][0]+len(chunks[-1][1])==hi
 for (v,x),(w,y) in zip(chunks,chunks[1:]):assert v+len(x)==w
 manifest.append({'file':path,'start':hex(lo),'end_exclusive':hex(hi),'bytes':hi-lo,'source_sha256':hashlib.sha256(read(lo,hi-lo)).hexdigest(),'asm_sha256':hashlib.sha256(data).hexdigest()})
C=json.loads((R/'CONTRACT.json').read_text());assert C['source_elf_sha256']==sha
T=list(struct.unpack('<18I',read(0x1e95560,72)));assert [hex(t) for t in T]==C['table18']
callmap={x['site']:x['target'] for x in calls}
assert C['stage_order']==[0,1,3,2,4,5,6,8,7,9,10,11,12,13,14,15,16,17]
# Exact immediate index and matching helper call at all18 stages.
for stage in C['stages']:
 app=int(stage['append_site'],16);assert callmap[stage['append_site']]=='0x5331aa'
 assert rows[app-8][0]==b'\xbe'+struct.pack('<I',stage['index'])
 assert stage['wire_type']==hex(T[stage['index']]);assert stage['cache_offset']==hex(0x17c+2*stage['index'])
 for site in stage['first_read_call_sites']+stage['reread_call_sites_only_when_unequal']:assert site in callmap
# Literal source witnesses for widths, order-sensitive arithmetic, lookup, guard and null edges.
W={0x5318e6:'je     531fec',0x5318fb:'call   4b9eee',0x531910:'call   5ffb94',0x531990:'cmp    eax,DWORD PTR [rbp-0x3c]',0x531a78:'movsx  edx,al',0x531a86:'movsx  eax,al',0x531a89:'shl    eax,0x8',0x531a8c:'lea    eax,[rdx+rax*1]',0x531b60:'movzx  eax,WORD PTR [rax+0x18c]',0x531baa:'je     531c00',0x531c04:'add    rax,0x5fd0',0x531dc1:'shl    eax,0x4',0x531e80:'and    edx,0xfff',0x531e89:'and    eax,0xf0000',0x531e8e:'sar    eax,0x4',0x531ee8:'and    edx,0xfff',0x531ef1:'and    eax,0xf0000',0x531ef6:'sar    eax,0x4',0x531f54:'cmp    dx,ax',0x531f97:'cmp    ax,WORD PTR [rbp-0x12]',0x531f9d:'movsx  edx,WORD PTR [rbp-0x12]',0x5331c5:'jle    5331d1',0x5331e7:'mov    WORD PTR [rax+rcx*2+0xc],dx',0x53320a:'mov    eax,DWORD PTR [rax+rdx*4]',0x53321d:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x533248:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x53325f:'mov    BYTE PTR [rax+0x1bc],dl',0x4d484f:'mov    eax,DWORD PTR [rax+rdx*4]',0x4d48f1:'mov    edx,DWORD PTR [rax+0x1448]',0x5188c6:'mov    eax,DWORD PTR [rax+0x38]',0x5175f2:'mov    eax,DWORD PTR [rax+0x8]',0x4d4860:'mov    eax,DWORD PTR [rax+0xc]',0x4e346a:'jle    4e349f',0x4e3470:'mov    edx,DWORD PTR [rax+0x178]',0x4d4f4b:'js     4d4f72',0x4d4f57:'jle    4d4f72',0x4bb43d:'js     4bb464',0x4bb449:'jle    4bb464',0xd13eb4:'je     d13edc',0xd13eba:'mov    rax,QWORD PTR [rax]',0xd13ed4:'mov    eax,DWORD PTR [rax+0x19dc]',0xd13efa:'je     d13f22',0xd13f00:'mov    rax,QWORD PTR [rax]',0xd13f1a:'mov    eax,DWORD PTR [rax+0x19e0]'}
for v,ins in W.items():assert rows[v][1].startswith(ins),(hex(v),rows[v],ins)
# Verify ordered flag mask calls and unique output mapping with each immediate witnessed.
flag_calls=[int(x['site'],16) for x in calls if x['caller']=='0x64e624']
assert len(flag_calls)==13
for site,m in zip(flag_calls,C['flags_getter']['ordered_mask_to_output']):
 assert rows[site-8][0]==b'\xbe'+struct.pack('<I',int(m['source_mask'],16))
# Exact ELF loader relocation provenance. Raw GOT zeros are not runtime null pointers.
sh=struct.unpack_from('<Q',b,40)[0];esz,nsec,_=struct.unpack_from('<HHH',b,58);secs=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*esz) for i in range(nsec)]
rel=[]
for s in secs:
 if s[1]!=4:continue
 st=secs[s[6]];strs=secs[st[6]]
 for off in range(s[4],s[4]+s[5],s[9]):
  target,info,add=struct.unpack_from('<QQq',b,off)
  if target not in (0x1e8c9e8,0x1e8e4c8,0x1e8d988):continue
  idx=info>>32;kind=info&0xffffffff;symoff=st[4]+idx*st[9];sym=struct.unpack_from('<IBBHQQ',b,symoff);sstart=strs[4]+sym[0];send=b.index(0,sstart);name=b[sstart:send].decode();val=add if kind==8 else sym[4]+(add if kind==1 else 0)
  rel.append({'got':hex(target),'raw_hex':read(target,8).hex(),'kind':kind,'resolved':hex(val),'symbol':name,'relocation_hex':b[off:off+24].hex(),'symbol_hex':b[symoff:symoff+24].hex()})
assert len(rel)==3 and next(x for x in rel if x['got']=='0x1e8d988')['resolved']=='0x1e95560'
out={'elf_sha256':sha,'scope':'Static bytes, complete getter call graph, table/relocations and contract witnesses only; no execution/emulation or runtime equivalence claim','functions':manifest,'direct_call_sites':calls,'broadcast_table':{'va':'0x1e95560','count':18,'source_hex':read(0x1e95560,72).hex(),'values':[hex(x) for x in T]},'relocations':rel,'witnesses':[{'va':hex(v),'instruction':ins,'source_hex':rows[v][0].hex()} for v,ins in sorted(W.items())],'contract_sha256':hashlib.sha256((R/'CONTRACT.json').read_bytes()).hexdigest()}
if a.capture:(R/'SOURCE_EVIDENCE.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n')
else:assert out==json.loads((R/'SOURCE_EVIDENCE.json').read_text())
print(json.dumps({'result':'PASS','validation':'static source evidence only','functions':len(manifest),'source_bytes':sum(x['bytes'] for x in manifest),'closed_direct_calls':len(calls),'ordered_stages':len(C['stages']),'witnesses':len(W),'table_entries':18,'relocations':len(rel),'gs_executed_or_emulated':False},indent=2))
