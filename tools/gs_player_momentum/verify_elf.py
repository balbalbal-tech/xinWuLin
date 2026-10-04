#!/usr/bin/env python3
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-momentum/evidence';PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES={'constructor':(0xa8d350,0xa8d3d4),'loaderOpenPrefix':(0xa8d3d4,0xa8d446),'loaderFull':(0xa8d3d4,0xa8dc0c),'holderConstruct':(0x45b8d2,0x45b8e8),'holderDestroy':(0x45b8e8,0x45b902),'holderAssign':(0x45b902,0x45b932),'holderNonnull':(0x45b932,0x45b94a),'holderRead':(0x45b94a,0x45b95c),'holderClear':(0x45bade,0x45bb20),'globalConstructorBindings':(0xa93fff,0xa9406c),'playerCallsite':(0x4d923b,0x4d924d)}
CALLS={0x4d9248:0xa8d350,0xa8d36a:0xa8d3d4,0xa8d3cd:0x44b268,0xa8d3e9:0x45b8d2,0xa8d3ff:0xf56b28,0xa8d411:0x45b902,0xa8d41d:0x45b932,0xa8d43c:0x44ae68,0xa8dbe1:0x45b8e8,0xa8dbef:0x44b828,0xa8dbfb:0x45b8e8,0x45b8fb:0x45bade,0x45b919:0x45bade,0xa94009:0xa940d0,0xa94018:0xa94128,0xa94047:0x4f3ebe}
CHECKS={0x4d923f:'4805a8710800',0xa8d35c:'0fb6055ddec002',0xa8d363:'83f001',0xa8d368:'740c',0xa8d36f:'c6054adec00201',0xa8d37a:'48c70000000000',0xa8d385:'c7400800000000',0xa8d390:'c7400c0a000000',0xa8d39b:'c7401000000000',0xa8d3a6:'c7401400000000',0xa8d3b1:'c7401800000000',0xa8d3bc:'4883c01c',0xa8d3c0:'ba18000000',0xa8d3c5:'be00000000',0xa8d3ee:'ba00000000',0xa8d3f3:'be00000000',0xa8d422:'83f001',0xa8d427:'741d',0xa8d441:'e9ae070000',0xa8d631:'c745cc00000000',0x45b8de:'48c70000000000',0x45b926:'488910',0x45b941:'4885c0',0x45baf4:'7428',0x45bb00:'4883c010',0x45bb11:'ffd0',0x45bb17:'48c70000000000',0xa8dafa:'83e801',0xa8dafd:'8903',0xa8db55:'83e801',0xa8db58:'8903'}
GLOBALS={'_ZN15KPlayerMomentum29ms_sGeneralMomentumChangeRuleE':(0x367a920,56,0x1e8ccb8),'_ZN15KPlayerMomentum34ms_vecSpecifiedMomentumChangeRulesE':(0x367a960,24,0x1e8d540),'_ZN15KPlayerMomentum32ms_mapWorldID2SpecifiedRuleIndexE':(0x367a980,48,0x1e8d570)}
def need(v,m):
 if not v:raise ValueError(m)
def elf(path):
 p=ROOT/'tools/gs_network/verify_elf.py';need(hashlib.sha256(p.read_bytes()).hexdigest()=='d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4','reader pin');s=importlib.util.spec_from_file_location('r',p);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m.Elf(path)
def build(x):
 for a,t in CALLS.items():b=x.read(a,5);need(b[0]==232 and a+5+struct.unpack('<i',b[1:])[0]==t,f'call {a:x}')
 for a,b in CHECKS.items():need(x.read(a,len(bytes.fromhex(b))).hex()==b,f'branch/store {a:x}')
 symbols=[]
 for name,(a,n,got) in GLOBALS.items():
  s=x.named(name);need((s['address'],s['size'])==(a,n),'global identity');need(x.relocations[got]['symbol']==name,'global relocation');symbols.append(s)
 zero=[]
 for a,n in [(0x369b1c0,1),*[(a,n) for a,n,g in GLOBALS.values()]]:
  segments=[p for p in x.segments if p[0]==1 and p[1]&2 and p[3]+p[5]<=a and a+n<=p[3]+p[6]];need(len(segments)==1,'exact zero-fill producer');p=segments[0];zero.append(dict(address=a,size=n,zeroStart=p[3]+p[5],zeroEnd=p[3]+p[6]))
 for a,name in [(0x44b268,'memset'),(0x44ae68,'printf')]:b=x.read(a,6);need(b[:2]==b'\xff\x25','PLT jump');got=a+6+struct.unpack('<i',b[2:])[0];need(x.relocations[got]['symbol']==name,'exact external identity')
 path=x.read(0x148a6a0,30);format=x.read(0x148a6be,24);need(path==b'\\settings\\player\\momentum.ini\0','path');need(format.split(b'\0',1)[0]==b'Failed to load file: %s','diagnostic format')
 return dict(schemaVersion=1,elfSha256=hashlib.sha256(x.data).hexdigest(),functions=[dict(name=n,start=a,end=z,sha256=hashlib.sha256(x.read(a,z-a)).hexdigest()) for n,(a,z) in RANGES.items()],calls=[dict(address=a,target=t) for a,t in CALLS.items()],instructions=[dict(address=a,bytes=b) for a,b in CHECKS.items()],globals=symbols,zeroFill=zero,normalOrder=['read actual attempt byte','only byte1 skips helper','holder null, same-arena file loader','nonnull INI: in-place General then each temp/append/WorldID mapping','null INI: printf exact fixed diagnostic','actual holder Release, null only after normal return','helper normal return','store attempt byte1 including normal null input','null8B,+8zero,+c10,+10/+14/+18zero,memset+1c length24'],localLogicalExtent=52,nativeSizeofProved=False,laterBytes='unrepresented/unknown',diagnostic=dict(formatAddress=0x148a6be,pathAddress=0x148a6a0,formattedHex=(b'Failed to load file: '+path[:-1]).hex(),bytes=50,newline=False,nativeReturnIgnored=True),newBoundaries=['scoped actual managed global objects; no process native memory imported','same owner strict retries retain shared prefix; old fresh APIs unchanged','owned50B diagnostic destination is NEW, not libc/stdout equivalence','actual managed allocation/disposal/exception adapters, no native unwind or atexit equivalence','whole Player and source pool remain unconstructed'])
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();x=elf(a.elf);need(hashlib.sha256(x.data).hexdigest()==PIN,'ELF identity');s=json.dumps(build(x),indent=2)+'\n';q=E/'momentum-contract.json'
 if a.write:q.write_text(s)
 else:need(q.read_text()==s,'frozen source contract')
 print(f'PASS: {len(RANGES)} spans, {len(CALLS)} calls, {len(CHECKS)} instructions, exact global/BSS/import/diagnostic identities')
