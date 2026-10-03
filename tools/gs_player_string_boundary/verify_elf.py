#!/usr/bin/env python3
"""Verify only static ELF import/caller evidence; never loads the original program."""
import argparse, hashlib, importlib.util, json, struct, sys
from pathlib import Path
sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
E = ROOT / 'docs/gs-foundation/player-string-boundary/evidence'
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
CHECKS = {
 0x4d909d: '488b45e84805500300004889c7e8b91ef7ff488b45e848055c0300004889c7e8219c0100',
 0x44af68: 'ff25ea36a401681c000000e920feffff',
 0x4d9b6a: '488b45e8480550030000488d35a199e8004889c7e8c51cf7ff',
 0x44b848: 'ff257a32a40168aa000000e940f5ffff',
 0x4da1ca: '488b45e84805500300004889c7e8cc1ff7ff',
 0x44c1a8: 'ff25ca2da4016840010000e9e0ebffff',
 0x136351c: '00',
 0x1348cae: '488b7c24504c8b3dbe13b4004883ef184c39ff0f857b010000',
 0x134b756: '488b7c24104883ef18483b3d12e9b3007486',
 0x134b775: 'f00fc14710',
 0x134b787: 'e82c0710ff',
}
def require(ok, message):
 if not ok: raise ValueError(message)
def load_reader(path):
 spec=importlib.util.spec_from_file_location('gs_static_reader',path)
 m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m

def inspect(elf):
 data=elf.data;sections=elf.sections
 def blob(s):return data[s[4]:s[4]+s[5]]
 def string(b,offset):
  require(0<=offset<len(b),'string bounds');end=b.find(b'\0',offset)
  require(end>=offset,'unterminated string');return b[offset:end].decode('ascii')
 names=blob(sections[struct.unpack_from('<H',data,62)[0]])
 byname={string(names,s[0]):s for s in sections}
 dyn=byname['.dynsym'];ds=blob(sections[dyn[6]]);symbols=[]
 vs=blob(byname['.gnu.version']);require(len(vs)==dyn[5]//dyn[9]*2,'version table count')
 for i,off in enumerate(range(dyn[4],dyn[4]+dyn[5],dyn[9])):
  name,info,other,ndx,value,size=struct.unpack_from('<IBBHQQ',data,off)
  symbols.append(dict(index=i,name=string(ds,name),info=info,visibility=other,sectionIndex=ndx,address=value,size=size,versionIndex=struct.unpack_from('<H',vs,2*i)[0]))
 needs=[];v=blob(byname['.gnu.version_r']);off=0
 while True:
  ver,cnt,fn,aux,nxt=struct.unpack_from('<HHIII',v,off);rows=[];a=off+aux
  for _ in range(cnt):
   h,flags,other,name,anxt=struct.unpack_from('<IHHII',v,a)
   rows.append(dict(name=string(ds,name),index=other,flags=flags,hash=h));a+=anxt
  needs.append(dict(provider=string(ds,fn),revision=ver,versions=rows))
  if not nxt:break
  off+=nxt
 dynamic=[]
 for off in range(byname['.dynamic'][4],byname['.dynamic'][4]+byname['.dynamic'][5],16):
  tag,value=struct.unpack_from('<qQ',data,off)
  dynamic.append((tag,value))
  if tag==0:break
 neednames=[string(ds,v) for t,v in dynamic if t==1]
 version_by_index={r['index']:(n['provider'],r['name']) for n in needs for r in n['versions']}
 bysymbol={s['name']:s for s in symbols}
 def sym(name):
  s=dict(bysymbol[name]);s['versionProvider'],s['versionName']=version_by_index[s['versionIndex']&0x7fff];return s
 selected=[sym(n) for n in ['_ZNSsC1Ev','_ZNSsaSEPKc','_ZNSsD1Ev','_ZNSs4_Rep20_S_empty_rep_storageE']]
 return dict(needed=neednames,versionNeeds=needs,selectedSymbols=selected,
  hasRpath=any(t==15 for t,v in dynamic),hasRunpath=any(t==29 for t,v in dynamic),
  commentStrings=blob(byname['.comment']).rstrip(b'\0').decode().split('\0'),
  emptyStorageSection=dict(type=byname['.bss'][1],address=byname['.bss'][3],size=byname['.bss'][5]))

def validate(elf,facts):
 for va,h in CHECKS.items():require(elf.read(va,len(bytes.fromhex(h)))==bytes.fromhex(h),f'caller/inline byte mismatch {va:x}')
 syms={s['name']:s for s in facts['selectedSymbols']};c=syms['_ZNSsC1Ev'];storage=syms['_ZNSs4_Rep20_S_empty_rep_storageE']
 require(c['index']==27 and c['address']==0 and c['size']==0 and c['sectionIndex']==0 and c['info']==0x12 and c['visibility']==0,'constructor symbol identity')
 for s in syms.values():require(s['versionIndex']==2 and s['versionName']=='GLIBCXX_3.4' and s['versionProvider']=='libstdc++.so.6','symbol version/provider')
 require(facts['needed']==['libdl.so.2','libpthread.so.0','librt.so.1','libstdc++.so.6','libm.so.6','libgcc_s.so.1','libc.so.6','ld-linux-x86-64.so.2'],'DT_NEEDED order')
 require(not facts['hasRpath'] and not facts['hasRunpath'],'unexpected loader search path')
 require([(v['name'],v['index'],v['flags']) for n in facts['versionNeeds'] if n['provider']=='libstdc++.so.6' for v in n['versions']]==[('CXXABI_1.3',7,0),('GLIBCXX_3.4',2,0)],'libstdc++ version need')
 require(storage['index']==2738 and storage['address']==0x1f5af40 and storage['size']==32 and storage['sectionIndex']==35,'copy storage symbol')
 require(facts['emptyStorageSection']['type']==8 and facts['emptyStorageSection']['address']==0x1f5af40,'copy destination is NOBITS')
 expected=[(0x1e8e658,7,'_ZNSsC1Ev'),(0x1e8eac8,7,'_ZNSsaSEPKc'),(0x1e8ef78,7,'_ZNSsD1Ev'),(0x1e8a078,6,'_ZNSs4_Rep20_S_empty_rep_storageE'),(0x1f5af40,5,'_ZNSs4_Rep20_S_empty_rep_storageE')]
 relocs=[]
 for va,t,name in expected:
  r=elf.relocations[va];require(r['type']==t and r['symbol']==name and r['addend']==0,f'relocation mismatch {va:x}');relocs.append(dict(relocationAddress=va,**r))
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=PIN,constructorCall=dict(site=0x4d90aa,placement=0x350,plt=0x44af68,got=0x1e8e658,normalContinuation=0x4d90af,nextChildCall=0x4d90bc),
  dynamic=facts,relocations=relocs,byteWitnesses=[dict(address=a,bytes=h,sha256=hashlib.sha256(bytes.fromhex(h)).hexdigest()) for a,h in CHECKS.items()],
  laterAssignment=dict(site=0x4d9b7e,placement=0x350,plt=0x44b848,source=0x136351c,sourceFirstByte=0,implemented=False),
  constructorUnwindDestructor=dict(site=0x4da1d7,placement=0x350,plt=0x44c1a8,implemented=False),
  nativeConstructorBodyRecovered=False,nativeObjectSizeProved=False,nativeAllocationBehaviorProved=False,nativeGlobalEffectsProved=False,nativeUnwindBehaviorProved=False,
  providerRequirement='ELF64 little-endian x86-64 compatible libstdc++.so.6 symbol/version ABI; exact original file/build and runtime resolution unknown',
  originalProviderPresentInThisElf=False,languageSemanticAdapterImplemented=False)

def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',required=True,type=Path);p.add_argument('--reader',type=Path,default=ROOT/'tools/gs_network/verify_elf.py');p.add_argument('--write',action='store_true');a=p.parse_args()
 elf=load_reader(a.reader).Elf(a.elf);out=json.dumps(validate(elf,inspect(elf)),indent=2)+'\n';dest=E/'elf-boundary.json'
 if a.write:dest.write_text(out)
 else:require(dest.read_text()==out,'static evidence differs')
 print('PASS: exact versioned constructor, DT_NEEDED, COPY/GLOB_DAT/JUMP_SLOT, caller/inline witnesses; native provider remains unresolved')
if __name__=='__main__':main()
