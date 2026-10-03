#!/usr/bin/env python3
import argparse,hashlib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-cohort-5b20/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
v=load('bounded',Path(__file__).with_name('bounded.py'))
RANGES={0x5100ac:0x5100de,0x5100de:0x510110,0x510110:0x510162,0xa6396c:0xa639a2,0xa639a2:0xa639d8,
0x52f1e4:0x52f35c,0x52f382:0x52f3a2,0x52f3a2:0x52f74e,0x53920a:0x539224,0x53942e:0x539448,0x539a78:0x539ab5,0x539d2e:0x539d48,0x539eca:0x539ed4,
0x539292:0x5392b6,0x53950e:0x539552,0x5394d6:0x5394e4,0x5394e4:0x53950d,0x539b04:0x539b29,0x539d74:0x539d82,
0x539224:0x539292,0x539448:0x5394d6,0x539ad0:0x539b04,0x539414:0x53942e,0x539ab6:0x539ad0,0x539d48:0x539d52,
0xdb8ddc:0xdb8e4b,0xdb8e4c:0xdb8ebb}
MEMBERS=[(0x5b20,0x5100ac,0x5100de,0x20),(0x5cd8,0xa6396c,0xa639a2,0x14),(0x5cf0,0x52f1e4,0x52f382,0x1bd),(0x5eb0,0xdb8ddc,0xdb8e4c,0x4c)]
GOTS={0x52f230:0x1e8e0e0,0x52f24a:0x1e8db90,0x52f265:0x1e89d50,0x52f280:0x1e8b0a8,0x52f29b:0x1e8dc50,0x52f2b6:0x1e8c458,0x52f2d1:0x1e8e058,0x52f2ec:0x1e89770,0x52f307:0x1e895d0,0x52f328:0x1e8dc98}
MEMSET={0x52f227:(('self',0),0,0xa0),0x52f6a8:(('self',0x17c),0,0x24),0x52f747:(('self',0x168),0,0x14),0xdb8e2a:(('self',0x28),0,0x19),0xdb8e44:(('self',0x10),0,0x18),0xdb8e9a:(('self',0x28),0,0x19),0xdb8eb4:(('self',0x10),0,0x18)}
def prepare(path):
 elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path);functions={a:v.decode(elf,path,a,b) for a,b in RANGES.items()};v.MEMSET=MEMSET
 v.GOT={site:(functions[0x52f1e4][site][1].split(',',1)[1],elf.relocations[got]['address']) for site,got in GOTS.items()};return elf,functions

def prove(functions,member):
 offset,entry,cleanup,extent=member;v.EXTENT=extent;ctor,m=v.analyze(functions,entry);clean,after=v.analyze(functions,cleanup,m)
 v.require(m==after,'fresh cleanup final values');v.require(not any(c['target'] in [0x13543c0,0x1354b00] for c in ctor['calls']+clean['calls']),'no native allocation/release path')
 if offset==0x5b20:
  expected={i:0 for i in list(range(15))+list(range(16,25))+list(range(28,32))};expected[12]=255;expected[14]=1;v.require(m==expected,'5b20 exact sparse bytes');v.require(len(ctor['writes'])==9 and len(clean['writes'])==9,'5b20 nine stores each')
 elif offset==0x5cd8:
  expected={i:0 for i in range(20)};expected[12]=1;v.require(m==expected,'5cd8 exact bytes');v.require(len(ctor['writes'])==4 and len(clean['writes'])==4,'5cd8 four stores each')
 elif offset==0x5eb0:
  expected={i:0 for i in list(range(0x41))+list(range(0x44,0x4c))};v.require(m==expected,'5eb0 exact ranges');v.require(len(ctor['writes'])==6 and len(clean['writes'])==6,'5eb0 four stores/two memset operations')
 else:
  holes=set([*range(0xa4,0xa8),*range(0xc2,0xc4),*range(0x10a,0x10c),*range(0x112,0x114),*range(0x132,0x134),*range(0x14c,0x150),*range(0x1a8,0x1bc)])
  expected={i:0 for i in range(0x1bd) if i not in holes};expected[0x146]=2
  for index,(operand,address) in enumerate(v.GOT.values()):expected.update({index*16+b:('function',address) for b in range(8)})
  v.require(m==expected and len(ctor['writes'])==92,'5cf0 exact sparse profile')
  v.require(all(m.get(i)==0 for i in range(0x150,0x168)),'fresh vector three nulls');v.require(m[0x146]==2 and m[0x147]==0,'source WORD2');v.require(len([x for x in ctor['writes'] if x['kind']=='functionIdentity'])==10,'ten symbolic function identities');v.require(not clean['writes'],'5cf0 null cleanup has no stores')
  v.require(all(c['target'] not in [x[1] for x in v.GOT.values()] for c in ctor['calls']+clean['calls']),'no callback execution')
 return dict(playerOffset=offset,entry=entry,cleanupEntry=cleanup,representedExtent=extent,sourceSizeUnknown=True,sourceOriginalType=None,construction=ctor,freshCleanup=clean,byteFacts=[[i,x] for i,x in sorted(m.items())],knownByteCount=len(m),unknownByteCount=extent-len(m)),m

def build(path):
 elf,functions=prepare(path);members=[prove(functions,m)[0] for m in MEMBERS];relocs=[]
 for site,got in GOTS.items():
  r=elf.relocations[got];v.require(r['type']==6 and r['addend']==0 and r['symbolType']==2 and r['symbol'].startswith('_ZN16KPlayerSyncCheck'),'function GOT relocation');relocs.append(dict(loadSite=site,got=got,relocation=r))
 plt=elf.read(0x44b268,6);v.require(plt[:2]==bytes.fromhex('ff25'),'memset PLT');import struct;got=0x44b26e+struct.unpack('<i',plt[2:])[0];r=elf.relocations[got];v.require(r['symbol']=='memset','exact memset import')
 inv=json.loads((ROOT/'docs/gs-foundation/player-construction/evidence/player-construction-contract.json').read_text());callers=[]
 for i,m in enumerate(MEMBERS):
  c=inv['normal']['calls'][13+i];v.require(c['target']==m[1] and c['thisOffset']==m[0] and elf.read(c['site'],5).hex()==c['hex'],'real source-order call');setup=elf.read(c['site']-13,18);v.require(setup[:4].hex()=='488b45e8' and setup[4:6].hex()=='4805' and int.from_bytes(setup[6:10],'little')==m[0] and setup[10:13].hex()=='4889c7','complete this setup');callers.append(c)
 cleanup_witness=[]
 for site,m in zip([0x4da11d,0x4da0fe,0x4da0df,0x4da0c0],MEMBERS):
  c=next(c for c in inv['unwind']['calls'] if c['site']==site);v.require(c['target']==m[2] and elf.read(site,5).hex()==c['hex'],'source cleanup call');setup=elf.read(site-13,18);v.require(setup[:6].hex()=='488b45e84805' and int.from_bytes(setup[6:10],'little')==m[0] and setup[10:13].hex()=='4889c7','cleanup this provenance');cleanup_witness.append(dict(site=site,target=m[2],playerOffset=m[0],setupHex=setup.hex()))
 v.require(not [s for s in elf.symbols if s['address'] in [m[1] for m in MEMBERS] and s['symbol']],'no original enclosing constructor type proven')
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=hashlib.sha256(elf.data).hexdigest(),members=members,callers=callers,cleanupCallWitness=cleanup_witness,functionIdentities=relocs,memset=dict(plt=0x44b268,got=got,relocation=r,nativeBodyRecovered=False,managedPolicy='NEW explicit zero writes to exact proved intervals'),functions=[dict(entry=a,endExclusive=b,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b in RANGES.items()],nativeEhRoutingRecovered=False,wholePlayerConstructed=False,nextSourceCall=inv['normal']['calls'][17])
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';dest=E/'construction-contract.json'
 if a.write:dest.write_text(out)
 else:v.require(dest.read_text()==out,'contract differs')
 print('PASS: four independent consecutive constructor/fresh-cleanup closures; symbolic function identities not executed; exact bounded memset ranges')
if __name__=='__main__':main()
