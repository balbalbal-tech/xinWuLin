#!/usr/bin/env python3
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/momentum-owned-reader/evidence'
def module(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
RANGES={0x45b8e8:0x45b902,0x45bade:0x45bb20,0xa8dbd5:0xa8dc0c}
CALLS={0x45b8fb:0x45bade,0xa8dbe1:0x45b8e8,0xa8dbef:0x44b828,0xa8dbfb:0x45b8e8}
CHECKS={0x45baf4:'7428',0x45bb00:'4883c010',0x45bb11:'ffd0',0x45bb17:'48c70000000000'}
def build(x):
 for a,target in CALLS.items():
  c=x.read(a,5)
  if c[0]!=0xe8 or a+5+struct.unpack('<i',c[1:])[0]!=target:raise ValueError(f'call {a:x}')
 for a,expected in CHECKS.items():
  if x.read(a,len(bytes.fromhex(expected))).hex()!=expected:raise ValueError(f'instruction {a:x}')
 return dict(schemaVersion=1,elfSha256=hashlib.sha256(x.data).hexdigest(),
  functions=[dict(start=a,end=z,sha256=hashlib.sha256(x.read(a,z-a)).hexdigest()) for a,z in RANGES.items()],
  calls=[dict(address=a,target=t) for a,t in CALLS.items()],instructions=[dict(address=a,bytes=b) for a,b in CHECKS.items()],
  originalOrder=['same IIni reads General','section query / temporary / append / WorldID / next section','holder destructor','nonnull virtual slot0x10 Release','holder null after returned Release'],
  actualComposition=['existing Recovered_KIniLease live check','same owned General/vector/map loop','real Dispose -> KIni Clear -> same body mode1 recycle','return independent owner only after Release returns'],
  exceptionPolicy='NEW CLR finally: Release exception wins; unpublished rules destroyed; caller retains terminal lease/pool for cleanup',
  boundaries=['input is already parsed; no native file-open/get-length/read/file-release claim','no full native global initialization or attempt flag','CLR/provider/global tracking/unwind differences remain explicit'])
def check(root,elf):
 d=module('owned_delta',root/'tools/gs_momentum_owned_reader/delta.py');d.verify(root)
 reader=module('owned_reader_elf',root/'tools/gs_network/verify_elf.py').Elf(elf);actual=build(reader)
 if json.loads((root/'docs/gs-foundation/momentum-owned-reader/evidence/composition-contract.json').read_text())!=actual:raise ValueError('composition static contract')
 return reader
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args()
 if a.write:
  x=module('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(a.elf);(E/'composition-contract.json').write_text(json.dumps(build(x),indent=2)+'\n')
 else:check(ROOT,a.elf)
 print('PASS: original normal/unwind Release callsites and exact two-source composition delta')
