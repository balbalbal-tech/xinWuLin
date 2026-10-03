#!/usr/bin/env python3
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-cohort-5fa0/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
v=load('bounded',Path(__file__).with_name('bounded.py'))
RANGES={0x4f3598:0x4f35c4,0x4f24a4:0x4f24e6,0x4b9cc6:0x4b9cfa,0x4f35c4:0x4f3605,0x4f3530:0x4f3571,0x4b9c6a:0x4b9c9f,
0x517060:0x51707f,0x517080:0x517154,0x4b9cfa:0x4b9d40,0x4be8c0:0x4be8ea,
0x4f283c:0x4f28d8,0x68458c:0x6845b8,0x6845b8:0x6845e0,0x4f26e8:0x4f2714,0x4f2770:0x4f2798,0x4f27b6:0x4f27df,0x4f27e0:0x4f2810,
0x4f28d8:0x4f292f,0x4f2714:0x4f2749,0x4f268c:0x4f26c1}
MEMBERS=[(0x5fa0,0x4f3598,0x4f35c4,32),(0x5fd0,0x517060,None,76),(0x6028,0x4b9cfa,0x4be8c0,48),(0x6058,0x4f283c,0x4f28d8,0x7a8)]
GOTS={0x4b9cd2:0x1e8a8e8,0x4b9c7a:0x1e8a8e8,0x4f24c0:0x1e8bc60,0x4f3540:0x1e8bc60,0x4f35b4:0x1e8cce0,0x4f35d4:0x1e8cce0,
0x4f284f:0x1e8adf8,0x4f28e8:0x1e8adf8,0x68459c:0x1e8a6d0,0x4f269c:0x1e8a6d0,0x4f26f8:0x1e8a988,0x4f2724:0x1e8a988}
VTABLES=[(0x1e8a8e8,'_ZTV5KNode',0x1c20bc0),(0x1e8bc60,'_ZTV10KIndexNode',0x1c20de0),(0x1e8cce0,'_ZTV15KIndexEventNode',0x1c20d20),(0x1e8adf8,'_ZTV14KLifeSkillList',0x1c20d80),(0x1e8a6d0,'_ZTV20tagLifeSkillListInfo',0x1c20dc0),(0x1e8a988,'_ZTV17tagRecipeListInfo',0x1c20da0)]
MEMSET={0x6845d9:(('self',0x10),0,0x380),0x4f2791:(('self',0x398),0,0x404)}
def prepare(path):
 elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path);f={a:v.decode(elf,path,a,b) for a,b in RANGES.items()};v.MEMSET=MEMSET
 v.GOT={site:(next(row[1].split(',',1)[1] for rows in f.values() for a,row in rows.items() if a==site),elf.relocations[got]['address']) for site,got in GOTS.items()};return elf,f

def prove(f,member):
 off,entry,cleanup,extent=member;v.EXTENT=extent;ctor,m=v.analyze(f,entry);clean,after=v.analyze(f,cleanup,m) if cleanup else (None,m)
 expect={i:0 for i in range(extent)}
 if off==0x5fa0:
  expect.update({i:('vtable',0x1c20d30) for i in range(8)});v.require(m==expect and len(ctor['writes'])==7 and len(ctor['calls'])==2,'event node exact program')
  expect.update({i:('vtable',0x1c20bd0) for i in range(8)});v.require(after==expect and len(clean['writes'])==3 and len(clean['calls'])==2,'event/index/base cleanup')
 elif off==0x5fd0:
  for o,x in [(0x3c,0x8c9f),(0x1c,0xca8),(0x48,1)]:expect.update({o+i:(x>>(i*8))&255 for i in range(4)})
  v.require(m==expect and len(ctor['writes'])==18 and len(ctor['calls'])==1,'5fd0 null and seventeen constants')
 elif off==0x6028:
  for o in [0,24]:expect.update({o+i:('vtable',0x1c20bd0) for i in range(8)})
  expect.update({i:('self',24) for i in range(8,16)});expect.update({i:('self',0) for i in range(40,48)})
  v.require(m==expect and after==m and len(ctor['writes'])==8 and len(ctor['calls'])==2 and len(clean['writes'])==2,'exact dual-sentinel state')
 else:
  for i in range(0x79c,0x7a0):del expect[i]
  for o,a in [(0,0x1c20d90),(8,0x1c20dd0),(0x390,0x1c20db0)]:expect.update({o+i:('vtable',a) for i in range(8)})
  v.require(m==expect and after==m and len(ctor['writes'])==8 and len(ctor['calls'])==12,'life-skill exact repeated zero ranges/owner-null')
  v.require(len(clean['writes'])==3 and len(clean['calls'])==2,'life-skill reverse child cleanup')
 v.require(not ctor['reads'] and (not clean or not clean['reads']),'no input/native-object reads')
 return dict(playerOffset=off,entry=entry,cleanupEntry=cleanup,sourceDestructorRecovered=cleanup is not None,sourceOriginalType={0x5fa0:'KIndexEventNode',0x6058:'KLifeSkillList'}.get(off),sourceSizeUnknown=True,representedExtent=extent,construction=ctor,freshCleanup=clean,byteFacts=[[i,x] for i,x in sorted(m.items())],cleanupByteFacts=[[i,x] for i,x in sorted(after.items())] if clean else None,knownByteCount=len(m),unknownByteCount=extent-len(m)),m

def build(path):
 elf,f=prepare(path);members=[prove(f,m)[0] for m in MEMBERS];relocations=[]
 for got,symbol,address in VTABLES:
  r=elf.relocations[got];v.require(r['type']==6 and r['symbol']==symbol and r['address']==address and r['addend']==0,'exact vtable relocation');relocations.append(dict(got=got,relocation=r,addressPoint=address+16))
 inv=json.loads((ROOT/'docs/gs-foundation/player-construction/evidence/player-construction-contract.json').read_text());callers=inv['normal']['calls'][21:25]
 for c,m in zip(callers,MEMBERS):
  v.require(c['target']==m[1] and c['thisOffset']==m[0] and elf.read(c['site'],5).hex()==c['hex'],'real source-order caller');setup=elf.read(c['site']-13,18);v.require(setup[:6].hex()=='488b45e84805' and int.from_bytes(setup[6:10],'little')==m[0] and setup[10:13].hex()=='4889c7','this offset')
 witnesses=[]
 for site,m in [(0x4da048,MEMBERS[0]),(0x4da029,MEMBERS[2]),(0x4da00a,MEMBERS[3])]:
  c=next(c for c in inv['unwind']['calls'] if c['site']==site);v.require(c['target']==m[2] and elf.read(site,5).hex()==c['hex'],'cleanup caller');setup=elf.read(site-13,18);v.require(setup[:6].hex()=='488b45e84805' and int.from_bytes(setup[6:10],'little')==m[0] and setup[10:13].hex()=='4889c7','cleanup this');witnesses.append(dict(site=site,target=m[2],setupHex=setup.hex()))
 baseline=json.loads((ROOT/'docs/gs-foundation/character-construction/evidence/character-construction-contract.json').read_text())
 for row in baseline['functions']:
  if row['entry'] in (0x4f24a4,0x4b9cc6):v.require(hashlib.sha256(elf.read(row['entry'],row['endExclusive']-row['entry'])).hexdigest()==row['sha256'],'published KIndexNode exact source bytes')
 old=json.loads((ROOT/'docs/gs-foundation/intrusive-lists/evidence/elf-witness.json').read_text())
 for row in old['ranges']:
  if int(row['address'],16) in (0x4b9cc6,0x4b9cfa):v.require(elf.read(int(row['address'],16),row['length']).hex()==row['hex'],'published dual-list helper byte identity')
 plt=elf.read(0x44b268,6);v.require(plt[:2]==bytes.fromhex('ff25'),'memset PLT');got=0x44b26e+struct.unpack('<i',plt[2:])[0];r=elf.relocations[got];v.require(r['symbol']=='memset','memset import')
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=hashlib.sha256(elf.data).hexdigest(),members=members,callers=callers,cleanupCallWitness=witnesses,vtableIdentities=relocations,
 functions=[dict(entry=a,endExclusive=b,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b in RANGES.items()],
 memset=dict(plt=0x44b268,got=got,relocation=r,nativeBodyRecovered=False,managedPolicy='NEW explicit zero writes to exact proved intervals, including two repeated reset operations'),
 member5fd0Boundary=dict(sourceDestructorUnproved=True,notClaimedTrivial=True,managedDisposal='NEW owned representation release only'),sourceUnwindCalls=inv['unwind']['calls'],nativeEhRoutingRecovered=False,nativeAllocationReached=False,wholePlayerConstructed=False,playerCapacityChanged=False,nextSourceCall=inv['normal']['calls'][25])
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';dest=E/'construction-contract.json'
 if a.write:dest.write_text(out)
 else:v.require(dest.read_text()==out,'contract differs')
 print('PASS: four constructor profiles, three proved cleanups; 5fd0 destructor unproved; repeated memset exact ranges')
if __name__=='__main__':main()
