#!/usr/bin/env python3
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-independent-87220/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
v=load('bounded',Path(__file__).with_name('bounded.py'))
RANGES={0x4e8970:0x4e89f0,0x4f2e02:0x4f2e0c,
0x4f4248:0x4f4262,0x4f67d2:0x4f67ec,0x4f9ec4:0x4f9f50,0x4fcfbc:0x4fcfd6,0x4fe936:0x4fe940,0x4fcfd6:0x4fd017,
0x4f362c:0x4f3646,0x4f427c:0x4f42df,0x4f6870:0x4f6882,0x4f6806:0x4f686f,0x4f4262:0x4f427c,0x4f67ec:0x4f6806,0x4f9f50:0x4f9f5a,
0x4f2db6:0x4f2ddb,0x4f3a40:0x4f3a5a,0x4f5d76:0x4f5d90,0x4f967a:0x4f9706,0x4fcaaa:0x4fcac4,0x4fe7e8:0x4fe7f2,0x4fcac4:0x4fcb05,
0x4f3646:0x4f3660,0x4f2d9c:0x4f2db6,0x4f3a74:0x4f3ad7,0x4f5e14:0x4f5e26,0x4f5daa:0x4f5e13,0x4f3a5a:0x4f3a74,0x4f5d90:0x4f5daa,0x4f9706:0x4f9710,
0x4f3ebe:0x4f3ed8,0x4f620e:0x4f6228,0x4f9984:0x4f9a10,0x4fcc5e:0x4fcc78,0x4fcc78:0x4fccb9,0x4fe85e:0x4fe868}
MEMBERS=[(0x87220,0x4e8970,0x4f2e02,56),(0x87260,0x4f4248,0x4f362c,48),(0x872b0,0x4f2db6,0x4f3646,52)]
GOTS={0x4e89a2:0x1e8bd68,0x4e89bc:0x1e89860,0x4e89d7:0x1e8d798};FUNCTIONS=[(0x1e8bd68,'_ZN19KPlayerRestrictions27_ProcessUseItemRestrictionsEi',0x4f2e0c),(0x1e89860,'_ZN19KPlayerRestrictions37_ProcessUseEquipMagicAttrRestrictionsEi',0x4e8bb0),(0x1e8d798,'_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi',0x4e8e82)]
def prepare(path):
 elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path);f={a:v.decode(elf,path,a,b) for a,b in RANGES.items()};v.MEMSET={0x4e8999:(('self',0),0,48)}
 v.GOT={site:(f[0x4e8970][site][1].split(',',1)[1],elf.relocations[got]['address']) for site,got in GOTS.items()};return elf,f

def prove(f,member):
 off,entry,cleanup,extent=member;v.EXTENT=extent;ctor,m=v.analyze(f,entry);clean,after=v.analyze(f,cleanup,m);v.require(after==m,'fresh cleanup preserves exact state')
 if off==0x87220:
  expected={i:0 for i in range(56)}
  for i,(_,_,address) in enumerate(FUNCTIONS):expected.update({16*i+b:('function',address) for b in range(8)})
  v.require(m==expected and len(ctor['writes'])==8 and len(ctor['calls'])==1 and not ctor['reads'],'exact symbolic function stores and zeros');v.require(not clean['writes'] and not clean['reads'] and not clean['calls'],'fully decoded empty cleanup')
 else:
  v.EXTENT=48;base,bm=v.analyze(f,0x4f3ebe);v.EXTENT=extent
  shape=lambda w:(w['offset'],w['width'],w['kind'],w['value'])
  v.require([shape(w) for w in ctor['writes'][:9]]==[shape(w) for w in base['writes']],'independent exact nine-write equality to reused header')
  expected=dict(bm)
  if off==0x872b0:expected.update({i:0 for i in range(48,52)})
  v.require(m==expected and len(ctor['writes'])==(9 if off==0x87260 else 10) and not ctor['reads'],'tree/padding exact normal state')
  v.require(not clean['writes'] and len(clean['reads'])==1 and clean['reads'][0]['offset']==16,'fresh-null root read only')
 return dict(playerOffset=off,entry=entry,cleanupEntry=cleanup,representedExtent=extent,sourceSizeUnknown=True,sourceOriginalType=None,construction=ctor,freshCleanup=clean,byteFacts=[[i,x] for i,x in sorted(m.items())],knownByteCount=len(m),unknownByteCount=extent-len(m)),m

def build(path):
 elf,f=prepare(path);members=[prove(f,m)[0] for m in MEMBERS];identities=[]
 for got,symbol,address in FUNCTIONS:
  r=elf.relocations[got];v.require(r['type']==6 and r['symbolType']==2 and r['symbol']==symbol and r['address']==address and r['addend']==0,'exact function identity relocation');identities.append(dict(got=got,relocation=r))
 inv=json.loads((ROOT/'docs/gs-foundation/player-construction/evidence/player-construction-contract.json').read_text());callers=inv['normal']['calls'][30:33]
 for c,m in zip(callers,MEMBERS):
  v.require(c['target']==m[1] and c['thisOffset']==m[0] and elf.read(c['site'],5).hex()==c['hex'],'real member caller');setup=elf.read(c['site']-13,18);v.require(setup[:6].hex()=='488b45e84805' and int.from_bytes(setup[6:10],'little')==m[0] and setup[10:13].hex()=='4889c7','this offset')
 witnesses=[]
 for site,m in zip([0x4d9fad,0x4d9f8e,0x4d9f6f],MEMBERS):
  c=next(c for c in inv['unwind']['calls'] if c['site']==site);setup=elf.read(site-13,18);v.require(c['target']==m[2] and elf.read(site,5).hex()==c['hex'] and setup[:6].hex()=='488b45e84805' and int.from_bytes(setup[6:10],'little')==m[0],'cleanup witness');witnesses.append(dict(site=site,target=m[2],setupHex=setup.hex()))
 old=json.loads((ROOT/'docs/gs-foundation/character-construction/evidence/character-construction-contract.json').read_text())
 for row in old['functions']:
  if row['entry'] in [0x4f3ebe,0x4f620e,0x4f9984,0x4fcc5e,0x4fcc78,0x4fe85e]:v.require(hashlib.sha256(elf.read(row['entry'],row['endExclusive']-row['entry'])).hexdigest()==row['sha256'],'published reused factory source bytes')
 plt=elf.read(0x44b268,6);v.require(plt[:2]==bytes.fromhex('ff25'),'memset PLT');got=0x44b26e+struct.unpack('<i',plt[2:])[0];r=elf.relocations[got];v.require(r['symbol']=='memset','memset import')
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=hashlib.sha256(elf.data).hexdigest(),members=members,callers=callers,cleanupCallWitness=witnesses,functionIdentities=identities,functions=[dict(entry=a,endExclusive=b,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b in RANGES.items()],memset=dict(plt=0x44b268,got=got,relocation=r,nativeBodyRecovered=False),nativeEhRoutingRecovered=False,nativeAllocationReached=False,wholePlayerConstructed=False,precedingSourceOrderBlocker=inv['normal']['calls'][29],doesNotCrossPrecedingBlocker=True,nextSourceCall=inv['normal']['calls'][33])
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';dest=E/'construction-contract.json'
 if a.write:dest.write_text(out)
 else:v.require(dest.read_text()==out,'contract differs')
 print('PASS: three independent constructors and fresh cleanups; preceding +871a8 remains blocked; symbolic functions never executed')
if __name__=='__main__':main()
