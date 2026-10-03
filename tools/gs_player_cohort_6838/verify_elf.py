#!/usr/bin/env python3
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-cohort-6838/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
v=load('bounded',Path(__file__).with_name('bounded.py'))
RANGES={0xaaa044:0xaaa04e,0xaaa04e:0xaaa058,
0x4f41c0:0x4f41da,0x4f66f2:0x4f670c,0x4f9e12:0x4f9e4f,0x4fcf68:0x4fcf82,0x4fe92c:0x4fe936,
0x4f41da:0x4f4248,0x4f679a:0x4f67a8,0x4f67a8:0x4f67d1,0x4f9e9e:0x4f9ec3,0x4fcfae:0x4fcfbc,0x4f670c:0x4f679a,0x4f9e6a:0x4f9e9e,0x4f66d8:0x4f66f2,0x4f9e50:0x4f9e6a,0x4fcf82:0x4fcf8c,0x4fcf8c:0x4fcfae,
0x7e6104:0x7e6129,0x7e612a:0x7e6153,0x7e6154:0x7e61b8,0x51eba8:0x51ebcf}
MEMBERS=[(0x6838,0xaaa044,0xaaa04e,0),(0x68c8,0x4f41c0,0x4f41da,24),(0x68f8,0x7e6104,None,0x40810),(0x47120,0x51eba8,None,0x40018)]
MEMSET={0x7e6171:(('self',0),0,0x40000),0x7e618d:(('self',0x40000),0,0x800)}
def prepare(path):
 elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path);f={a:v.decode(elf,path,a,b) for a,b in RANGES.items()};v.MEMSET=MEMSET;return elf,f

def compact(memory):
 rows=[]
 for off,value in sorted(memory.items()):
  if rows and rows[-1]['offset']+rows[-1]['length']==off and rows[-1]['value']==value:rows[-1]['length']+=1
  else:rows.append(dict(offset=off,length=1,value=value))
 return rows

def prove(f,member):
 off,entry,cleanup,extent=member;v.EXTENT=extent;ctor,m=v.analyze(f,entry);clean,after=v.analyze(f,cleanup,m) if cleanup else (None,m)
 if off==0x6838:v.require(not m and not ctor['calls'] and not ctor['writes'] and not clean['calls'] and not clean['writes'],'exact fully decoded empty bodies')
 elif off==0x68c8:
  v.require(m=={i:0 for i in range(24)} and after==m and len(ctor['calls'])==4 and len(ctor['writes'])==3,'three null words')
  v.require(len(clean['calls'])==9 and len(clean['reads'])==5 and not clean['writes'],'fresh-null vector cleanup')
 elif off==0x68f8:
  expected={i:0 for i in [*range(0x40802),*range(0x40804,0x40810)]};expected[0x40801]=1
  v.require(m==expected and len(ctor['calls'])==4 and len(ctor['writes'])==7,'two actual exact memset ranges and late tail writes')
  expected_program=[(0x7e6171,0,0x40000,0),(0x7e618d,0x40000,0x800,0),(0x7e6196,0x40800,1,0),(0x7e61a1,0x40801,1,1),(0x7e61ac,0x40804,4,0),(0x7e6146,0x40808,8,0),(0x7e6120,0x40800,1,0)]
  v.require([(w['site'],w['offset'],w['width'],w['value']) for w in ctor['writes']]==expected_program,'exact ordered store program')
 else:v.require(m=={i:0 for i in [*range(0x40008,0x4000c),*range(0x40010,0x40018)]} and not ctor['calls'] and len(ctor['writes'])==2,'sparse tail only; large prefix unknown')
 v.require(not ctor['reads'],'no incoming object reads')
 return dict(playerOffset=off,entry=entry,cleanupEntry=cleanup,sourceDestructorRecovered=cleanup is not None,sourceOriginalType=None,sourceSizeUnknown=True,representedExtent=extent,construction=ctor,freshCleanup=clean,byteRanges=compact(m),knownByteCount=len(m),unknownByteCount=extent-len(m)),m

def build(path):
 elf,f=prepare(path);members=[prove(f,m)[0] for m in MEMBERS]
 inv=json.loads((ROOT/'docs/gs-foundation/player-construction/evidence/player-construction-contract.json').read_text());callers=inv['normal']['calls'][25:29]
 for c,m in zip(callers,MEMBERS):
  v.require(c['target']==m[1] and c['thisOffset']==m[0] and elf.read(c['site'],5).hex()==c['hex'],'real source-order caller');setup=elf.read(c['site']-13,18);v.require(setup[:6].hex()=='488b45e84805' and int.from_bytes(setup[6:10],'little')==m[0] and setup[10:13].hex()=='4889c7','this offset')
 witnesses=[]
 for site,m in [(0x4d9feb,MEMBERS[0]),(0x4d9fcc,MEMBERS[1])]:
  c=next(c for c in inv['unwind']['calls'] if c['site']==site);v.require(c['target']==m[2] and elf.read(site,5).hex()==c['hex'],'cleanup caller');setup=elf.read(site-13,18);v.require(setup[:6].hex()=='488b45e84805' and int.from_bytes(setup[6:10],'little')==m[0] and setup[10:13].hex()=='4889c7','cleanup this');witnesses.append(dict(site=site,target=m[2],setupHex=setup.hex()))
 all_unwind=[]
 for c in inv['unwind']['calls']:
  setup=elf.read(c['site']-13,13);off=int.from_bytes(setup[6:10],'little') if setup[:6].hex()=='488b45e84805' and setup[10:13].hex()=='4889c7' else None;all_unwind.append(dict(**c,independentlyDecodedThisOffset=off))
 v.require(not any(c['independentlyDecodedThisOffset'] in (0x68f8,0x47120) for c in all_unwind),'no matched cleanup for latter two members')
 plt=elf.read(0x44b268,6);v.require(plt[:2]==bytes.fromhex('ff25'),'memset PLT');got=0x44b26e+struct.unpack('<i',plt[2:])[0];r=elf.relocations[got];v.require(r['symbol']=='memset','memset import')
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=hashlib.sha256(elf.data).hexdigest(),members=members,callers=callers,cleanupCallWitness=witnesses,
 functions=[dict(entry=a,endExclusive=b,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b in RANGES.items()],
 memset=dict(plt=0x44b268,got=got,relocation=r,nativeBodyRecovered=False,managedPolicy='NEW exact managed byte clears; actual owned byte backing; source knownness independent of CLR zeros'),
 unreachedNativeRelease=dict(guardSite=0x4f9e83,skippedCallSite=0x4f9e97,skippedHelper=0x4fcf8c,nativeCallSite=0x4fcfa7,nativeTarget=0x13543c0,targetSymbols=[x for x in elf.symbols if x["address"]==0x13543c0],bodyRecovered=False),sourceUnwindCalls=all_unwind,nativeEhRoutingRecovered=False,nativeAllocationReached=False,wholePlayerConstructed=False,playerCapacityChanged=False,nextSourceCall=inv['normal']['calls'][29])
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';dest=E/'construction-contract.json'
 if a.write:dest.write_text(out)
 else:v.require(dest.read_text()==out,'contract differs')
 print('PASS: four ordered constructor profiles, exact empty body, fresh-null vector cleanup; latter two native destructors unproved')
if __name__=='__main__':main()
