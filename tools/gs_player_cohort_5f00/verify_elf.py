#!/usr/bin/env python3
import argparse,hashlib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-cohort-5f00/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
v=load('bounded',Path(__file__).with_name('bounded.py'))
RANGES={0x4ffd78:0x4ffda1,0x506286:0x5062a0,0x5065a4:0x5065be,0x506b10:0x506b4d,0x506e1e:0x506e38,0x506f9c:0x506fa6,
0x4f3512:0x4f3530,0x4f4152:0x4f41c0,0x4f66a0:0x4f66ae,0x4f66ae:0x4f66d7,0x4f9dec:0x4f9e11,0x4fcf5a:0x4fcf68,0x4f6622:0x4f669f,0x4f9db8:0x4f9dec,0x4f6608:0x4f6622,0x4f9d9e:0x4f9db8,0x4fcf2e:0x4fcf38,
0x4f247e:0x4f24a4,0x53a1a0:0x53a247,
0x4f24a4:0x4f24e6,0x4b9cc6:0x4b9cfa,0x4f3530:0x4f3571,0x4b9c6a:0x4b9c9f,0x4b9cfa:0x4b9d40,0x4be8c0:0x4be8ea}
MEMBERS=[(0x5f00,0x4ffd78,0x4f3512,32),(0x5f28,0x4f247e,None,28),(0x5f48,0x4f24a4,0x4f3530,32),(0x5f70,0x4b9cfa,0x4be8c0,48)]
GOTS={0x4b9cd2:0x1e8a8e8,0x4b9c7a:0x1e8a8e8,0x4f24c0:0x1e8bc60,0x4f3540:0x1e8bc60}
def prepare(path):
 elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path);f={a:v.decode(elf,path,a,b) for a,b in RANGES.items()}
 v.GOT={site:(next(row[1].split(',',1)[1] for rows in f.values() for a,row in rows.items() if a==site),elf.relocations[got]['address']) for site,got in GOTS.items()};return elf,f

def prove(f,member):
 off,entry,cleanup,extent=member;v.EXTENT=extent;ctor,m=v.analyze(f,entry);extra={}
 if cleanup is None:
  reset,after=v.analyze(f,0x53a1a0,m);v.require(after==m and len(reset['writes'])==3 and len(reset['reads'])==1 and not reset['calls'],'fresh-null reset only');clean=None;extra['freshNullReset']=reset
 else:clean,after=v.analyze(f,cleanup,m)
 if off==0x5f00:
  v.require(m=={i:0 for i in range(32)} and after==m,'5f00 four null pointers');v.require(len(ctor['calls'])==5 and len(ctor['writes'])==4 and not ctor['reads'],'5f00 complete constructor');v.require(not clean['writes'] and len(clean['reads'])==5,'5f00 fresh cleanup')
 elif off==0x5f28:
  expect={i:0 for i in [*range(4),8,*range(16,28)]};v.require(m==expect and len(ctor['writes'])==4 and len(ctor['reads'])==1,'5f28 exact sparse fresh-null profile')
 elif off==0x5f48:
  expect={i:0 for i in range(32)};expect.update({i:('vtable',0x1c20df0) for i in range(8)});v.require(m==expect,'KIndexNode exact constructor')
  expect.update({i:('vtable',0x1c20bd0) for i in range(8)});v.require(after==expect and len(clean['writes'])==2,'derived/base cleanup vptr transitions')
 else:
  expect={i:0 for i in range(48)}
  for o in [0,24]:expect.update({o+i:('vtable',0x1c20bd0) for i in range(8)})
  expect.update({i:('self',24) for i in range(8,16)});expect.update({i:('self',0) for i in range(40,48)});v.require(m==expect and after==m and len(clean['writes'])==2,'dual-list exact identities/cleanup')
 return dict(playerOffset=off,entry=entry,cleanupEntry=cleanup,sourceDestructorRecovered=cleanup is not None,sourceOriginalType='KIndexNode' if off==0x5f48 else None,sourceSizeUnknown=True,representedExtent=extent,construction=ctor,freshCleanup=clean,byteFacts=[[i,x] for i,x in sorted(m.items())],cleanupByteFacts=[[i,x] for i,x in sorted(after.items())] if clean else None,knownByteCount=len(m),unknownByteCount=extent-len(m),**extra),m

def build(path):
 elf,f=prepare(path);members=[prove(f,m)[0] for m in MEMBERS]
 relocations=[]
 for got,symbol,address in [(0x1e8a8e8,'_ZTV5KNode',0x1c20bc0),(0x1e8bc60,'_ZTV10KIndexNode',0x1c20de0)]:
  r=elf.relocations[got];v.require(r['type']==6 and r['symbol']==symbol and r['address']==address and r['addend']==0,'exact vtable relocation');relocations.append(dict(got=got,relocation=r,addressPoint=address+16))
 inv=json.loads((ROOT/'docs/gs-foundation/player-construction/evidence/player-construction-contract.json').read_text());callers=inv['normal']['calls'][17:21]
 for c,m in zip(callers,MEMBERS):
  v.require(c['target']==m[1] and c['thisOffset']==m[0] and elf.read(c['site'],5).hex()==c['hex'],'real source-order caller');setup=elf.read(c['site']-13,18);v.require(setup[:6].hex()=='488b45e84805' and int.from_bytes(setup[6:10],'little')==m[0],'this offset')
 witnesses=[]
 for site,m in [(0x4da0a1,MEMBERS[0]),(0x4da082,MEMBERS[2]),(0x4da065,MEMBERS[3])]:
  c=next(c for c in inv['unwind']['calls'] if c['site']==site);v.require(c['target']==m[2] and elf.read(site,5).hex()==c['hex'],'cleanup caller');witnesses.append(dict(site=site,target=m[2],setupHex=elf.read(site-13,18).hex()))
 # Independently compare exact previously represented helper bytes, not names/template shape.
 baseline=json.loads((ROOT/'docs/gs-foundation/character-construction/evidence/character-construction-contract.json').read_text())
 for row in baseline['functions']:
  if row['entry'] in (0x4f24a4,0x4b9cc6):v.require(hashlib.sha256(elf.read(row['entry'],row['endExclusive']-row['entry'])).hexdigest()==row['sha256'],'published KIndexNode exact source bytes')
 old=json.loads((ROOT/'docs/gs-foundation/intrusive-lists/evidence/elf-witness.json').read_text())
 for row in old['ranges']:
  if int(row['address'],16) in (0x4b9cc6,0x4b9cfa):v.require(elf.read(int(row['address'],16),row['length']).hex()==row['hex'],'published dual-list helper byte identity')
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=hashlib.sha256(elf.data).hexdigest(),members=members,callers=callers,cleanupCallWitness=witnesses,vtableIdentities=relocations,
 functions=[dict(entry=a,endExclusive=b,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b in RANGES.items()],
 member5f28Boundary=dict(sourceDestructorUnproved=True,notClaimedTrivial=True,defaultNullReadSite=0x53a1b0,nonnullBranch=0x53a1b9,firstUnclosedOwnerRead=0x53a1c1,unclosedGlobalLookupCall=0x53a1ec,unclosedGlobalLookupTarget=0x4bb42e,managedDisposal='NEW owned representation release only, not a source reset/destructor no-op'),
 sourceUnwindCalls=inv['unwind']['calls'],nativeEhRoutingRecovered=False,nativeAllocationReached=False,wholePlayerConstructed=False,playerCapacityChanged=False,nextSourceCall=inv['normal']['calls'][21])
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';dest=E/'construction-contract.json'
 if a.write:dest.write_text(out)
 else:v.require(dest.read_text()==out,'contract differs')
 print('PASS: four independent constructor profiles, three proved fresh cleanups; 5f28 reset is separate and native destructor unproved')
if __name__=='__main__':main()
