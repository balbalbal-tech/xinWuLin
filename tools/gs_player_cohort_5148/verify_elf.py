#!/usr/bin/env python3
"""Independent finite source proof for two owned prerequisites; third allocation boundary only."""
import argparse,hashlib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-cohort-5148/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
v=load('bounded',Path(__file__).with_name('bounded.py'))
A={0x54180c:0x54188b,0x743c20:0x743c61,0x743df2:0x743e4a,0x4f3474:0x4f34d1}
A.update({a:b for a,b in v.RANGES.items() if a in v.TREE or a in [0x4f33a6,0x4f3ef2,0x4f62ac,0x4f6242,0x4f3ed8,0x4f6228,0x4f9a10,0x743c62,0x743d86]})
B={0x80133c:0x80139b,0x4b9cfa:0x4b9d40,0x4b9cc6:0x4b9cfa,0x4f34d2:0x4f3511,0x4be8c0:0x4be8ea,0x4b9c6a:0x4b9c9f}
BOUNDARY={0x868254:0x86827d,0x870704:0x87075a,0x4a27ac:0x4a27d7,0xf60fc2:0xf6108d,0xf60f78:0xf60fc2,0x86827e:0x86829c,0x87075a:0x870774,0x4a27d8:0x4a27f2}
def prepare(path):
 elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path)
 funcs={a:v.decode(elf,path,a,b) for a,b in (A|B).items()};return elf,funcs

def prove(funcs,key):
 v.EXTENT=0x78 if key=='5148' else 0x100;entry,cleanup=(0x54180c,0x4f3474) if key=='5148' else (0x80133c,0x4f34d2)
 ctor,m=v.analyze(funcs,entry);clean,after=v.analyze(funcs,cleanup,m)
 v.require(after==m,'fresh cleanup state preservation')
 if key=='5148':
  v.require(len(ctor['calls'])==8 and len(ctor['writes'])==20 and len(ctor['reads'])==1,'5148 normal closure')
  v.require(ctor['reads']==[dict(site=0x743e02,offset=0x18,width=8,value=0)],'fresh reset reads only constructed null pointer')
  v.require(len(clean['calls'])==9 and len(clean['writes'])==5 and len(clean['reads'])==2,'5148 cleanup closure')
  v.require(len(m)==80 and sum(isinstance(x,tuple) for x in m.values())==16,'5148 knownness')
 else:
  v.require(len(ctor['calls'])==15 and len(ctor['writes'])==42 and not ctor['reads'],'51c8 normal closure')
  v.require([c['thisOffset'] for c in ctor['calls'] if c['target']==0x4b9cfa]==[i*48 for i in range(5)],'five independent lists')
  v.require(len(clean['calls'])==15 and len(clean['writes'])==10 and not clean['reads'],'51c8 cleanup closure')
  v.require([c['thisOffset'] for c in clean['calls'] if c['target']==0x4be8c0]==[i*48 for i in reversed(range(5))],'reverse list destruction')
  v.require(len(m)==256 and sum(isinstance(x,tuple) for x in m.values())==160,'51c8 knownness')
 expected={}
 if key=='5148':
  for lo,hi in [(8,20),(24,52),(64,68),(80,84),(88,120)]:expected.update({i:0 for i in range(lo,hi)})
  for lo in [8,48]:expected.update({i:255 for i in range(lo,lo+4)})
  expected[64]=1
  expected.update({i:('self',80) for i in range(96,112)})
 else:
  expected={i:0 for i in range(256)}
  for base in range(0,240,48):
   for off in [0,24]:expected.update({base+off+i:('vtable',0x1c20bd0) for i in range(8)})
   expected.update({base+8+i:('self',base+24) for i in range(8)})
   expected.update({base+40+i:('self',base) for i in range(8)})
 v.require(m==expected,'exact scalar/reference knownness and values')
 return dict(entry=entry,playerOffset=int(key,16),representedExtent=v.EXTENT,sourceSizeUnknown=True,sourceOriginalType=None,construction=ctor,freshCleanup=clean,byteFacts=[[i,x] for i,x in sorted(m.items())],nativeAllocationCount=0,unknownByteCount=v.EXTENT-len(m)),m

def build(path):
 elf,funcs=prepare(path);a,ma=prove(funcs,'5148');b,mb=prove(funcs,'51c8')
 r=elf.relocations[0x1e8a8e8];v.require(r==dict(type=6,addend=0,symbol='_ZTV5KNode',address=0x1c20bc0,size=32,symbolType=1),'KNode GOT relocation')
 # Exact helper bytes already represented in unchanged published dependencies.
 iw=json.loads((ROOT/'docs/gs-foundation/intrusive-lists/evidence/elf-witness.json').read_text())
 for row in iw['ranges']:
  if int(row['address'],16) in (0x4b9cc6,0x4b9cfa):v.require(elf.read(int(row['address'],16),row['length']).hex()==row['hex'],'reused dual-list exact source bytes')
 old=json.loads((ROOT/'docs/gs-foundation/player-child-3a8/evidence/construction-contract.json').read_text())
 hashes={x['entry']:x['sha256'] for x in old['functions']}
 for entry in v.TREE+[0x743c20,0x743c62,0x743d86]:v.require(hashlib.sha256(elf.read(entry,A[entry]-entry)).hexdigest()==hashes[entry],'existing exact helper identity')
 original=json.loads((ROOT/'docs/gs-foundation/player-construction/evidence/player-construction-contract.json').read_text())
 for site,target,offset in [(0x4d90f2,0x54180c,0x5148),(0x4d9104,0x80133c,0x51c8),(0x4d9116,0x868254,0x52d8)]:
  row=next(x for x in original['normal']['calls'] if x['site']==site);v.require(row['target']==target and row['thisOffset']==offset,'original caller provenance');v.require(elf.read(site,5).hex()==row['hex'],'original call bytes')
 # Verify complete caller setup, not merely branch destinations.
 v.require(elf.read(0x4d90e5,54).hex()=='488b45e84805485100004889c7e815870600488b45e84805c85100004889c7e833823200488b45e84805d85200004889c7e839f13800','three caller this offsets')
 boundary={a:v.decode(elf,path,a,z) for a,z in BOUNDARY.items()}
 v.require(boundary[0x870704][0x870723][0]=='be28000000','40 entries')
 v.require(boundary[0xf60fc2][0xf61006][0]=='e8f53a3f00','native allocation target 1354b00')
 v.require(boundary[0xf60fc2][0xf6101f][0]=='745d','allocation-null bypass retained')
 v.require(not any(s['symbol'] and s['address'] in (0x54180c,0x80133c,0x868254) for s in elf.symbols),'no unproved original enclosing type name')
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=hashlib.sha256(elf.data).hexdigest(),members=[a,b],symbolicVtable=dict(got=0x1e8a8e8,relocation=r,addressPoint=0x1c20bd0),
 functions=[dict(entry=x,endExclusive=y,sha256=hashlib.sha256(elf.read(x,y-x)).hexdigest()) for x,y in (A|B).items()],
 nextAllocationBoundary=dict(originalAllocatorAliases=[s for s in elf.symbols if s['address'] in (0x1354b00,0x13543c0)],playerOffset=0x52d8,entry=0x868254,implemented=False,normalCalls=['86826b -> 870704 at +8','87071a -> 4a27ac','87072b -> f60fc2, ESI=40','f60ff5 -> f60f78 (fresh-null)','f61006 -> 1354b00, RDI=320'],success='stores backing identity at child+8, capacity 40 at +10, 40 pairs of DWORD i in backing [0,320); root+0 null after helper returns',nullResult='stores null backing; capacity remains constructor-proved zero; root+0 null; caller ignores boolean return',unknown='child offsets >=0x18 remain unwritten by the inspected constructor; sizeof, native allocator hooks/global/failure/ABI rules and full EH routes remain unknown',cleanup='86827e -> 87075a -> 4a27d8 -> f60f78; null skips release; nonnull reaches 13543c0 (native delete[] wrapper), not yet modeled',instructions=[dict(entry=x,rows=[[a,*row] for a,row in rows.items()]) for x,rows in boundary.items()]),
 laterPhaseBoundaries=['541960 (owner+reset+allocation) is separate and unimplemented','80139c, called at Player 4d95ac, copies owner +f0 and zeros +100,+104,+108; separate and unimplemented'],nativeEhRoutingRecovered=False,wholePlayerConstructed=False)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';dest=E/'construction-contract.json'
 if a.write:dest.write_text(out)
 else:v.require(dest.read_text()==out,'contract differs')
 print('PASS: independently closed 5148 and 51c8 construction/fresh cleanup; 52d8 allocation boundary retained')
if __name__=='__main__':main()
