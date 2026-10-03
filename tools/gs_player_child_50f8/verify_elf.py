#!/usr/bin/env python3
"""Independent source-byte proof with the previously published bounded symbolic analyzer."""
import argparse,hashlib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-child-50f8/evidence'
RANGES={0x4f3438:0x4f3456,0x4f40ba:0x4f40d4,0x4f6558:0x4f6572,0x4f9c5e:0x4f9cea,0x4fce2a:0x4fce44,0x4fce44:0x4fce85,0x4fe8ca:0x4fe8d4,
0x4f3456:0x4f3474,0x4f341e:0x4f3438,0x4f40ee:0x4f4151,0x4f65f6:0x4f6608,0x4f658c:0x4f65f5,0x4f40d4:0x4f40ee,0x4f6572:0x4f658c,0x4f9cea:0x4f9cf4}
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
def prepare(path):
 v=load('bounded',ROOT/'tools/gs_player_child_3a8/verify_elf.py');v.EXTENT=0x48
 elf=v.load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path);funcs={a:v.decode(elf,path,a,b) for a,b in RANGES.items()};return v,elf,funcs
def build(path):
 v,elf,funcs=prepare(path);ctor,memory=v.analyze(funcs,0x4f3438);cleanup,after=v.analyze(funcs,0x4f3456,memory)
 v.require(len(ctor['normalPaths'])==7 and len(ctor['calls'])==6 and len(ctor['writes'])==9 and not ctor['reads'],'complete normal closure')
 v.require(len(cleanup['normalPaths'])==8 and len(cleanup['calls'])==7 and not cleanup['writes'] and len(cleanup['reads'])==1,'complete fresh cleanup')
 v.require(cleanup['reads'][0]==dict(site=0x4f6602,offset=0x28,width=8,value=0),'fresh null-root read')
 v.require(after==memory and len(memory)==36 and max(memory)==0x47,'fresh effects/extent')
 prior_path=ROOT/'docs/gs-foundation/attribute-construction/evidence/normal-paths.json';prior=json.loads(prior_path.read_text());pf={r['entry']:r for r in prior['functions']};baseline={}
 for entry in v.TREE:
  rows=pf[entry]['normal'];end=max(a+len(bytes.fromhex(h)) for a,h,op in rows);d=v.decode(elf,path,entry,end)
  for a,h,op in rows:v.require(a in d and d[a][0]==h,'baseline byte identity')
  baseline[entry]=d
 ref,refmem=v.analyze(baseline,0x4f3ebe)
 normalized=lambda rows,base:[(r['offset']-base,r['width'],r['kind'],r['value']-base if r['kind']=='selfReference' else r['value']) for r in rows]
 v.require(normalized(ctor['writes'],0x18)==normalized(ref['writes'],0),'exact reused tree write effects')
 v.require(not ref['reads'] and len(ref['calls'])==5,'baseline normal closure')
 for a,h in {0x4d90d3:'488b45e84805f85000004889c7e853a30100',0x4f3448:'4883c018',0x4f3466:'4883c018',0x4d95c6:'e8e1894e00'}.items():v.require(elf.read(a,len(bytes.fromhex(h)))==bytes.fromhex(h),'real Player constructor/cleanup/later call')
 later=v.decode(elf,path,0x9c1fac,0x9c1feb)
 v.require(elf.read(0x9c1fe5,4)==bytes.fromhex('48895048'),'later owner store')
 v.require(not [s for s in elf.symbols if s['address']==0x4f3438 and s['symbol']],'unexpected exact root symbol')
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=hashlib.sha256(elf.data).hexdigest(),entry=0x4f3438,playerOffset=0x50f8,representedExtent=0x48,sourceSizeUnknown=True,sourceOriginalType=None,
  construction=ctor,freshCleanup=cleanup,scalarByteFacts=[[i,x] for i,x in sorted(memory.items()) if isinstance(x,int)],referenceByteFacts=[[i,x[1]] for i,x in sorted(memory.items()) if isinstance(x,tuple)],scalarByteCount=20,selfReferenceByteCount=16,unknownByteCount=36,
  reusedRepresentation=dict(sourceEntry=0x4f40ba,existingFactoryEntry=0x4f3ebe,exactNineWriteEffects=normalized(ctor['writes'],0x18),doesNotClaimSourceCalledExistingFactory=True),
  sourceNativeAllocationCountOnNormalAndFreshCleanup=0,nonfreshCleanupImplemented=False,
  functions=[dict(entry=a,endExclusive=b,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b in RANGES.items()],
  laterInitializerBoundary=dict(entry=0x9c1fac,call=0x4d95c6,implemented=False,actions='memset [0,0x14), DWORD zero +0x14, copies second argument owner to +0x48; tree is not constructed here',instructions=[[a,*row] for a,row in later.items()]),
  nextSourceConstructor=dict(playerOffset=0x5148,entry=0x54180c,call=0x4d90f2),nativeEhRoutingRecovered=False)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';dest=E/'construction-contract.json'
 if a.write:dest.write_text(out)
 elif dest.read_text()!=out:raise ValueError('contract differs')
 print('PASS: 7-function normal closure, 6 calls/9 writes, exact existing tree effect reuse; 8-function fresh cleanup, 7 calls/1 proved read/0 writes')
if __name__=='__main__':main()
