#!/usr/bin/env python3
"""Read-only static proof. Never loads or executes source machine code."""
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/ini-clear-recycle/evidence';READER=ROOT/'tools/gs_network/verify_elf.py'
RANGES={
'constructor':(0xf56c32,0xf56cd4),'destructor':(0xf56cd4,0xf56d7c),'deletingDestructor':(0xf56d7c,0xf56da2),
'factory':(0xf56da2,0xf56db8),'load':(0xf56db8,0xf56e72),'clearDispatch':(0xf5703c,0xf57056),
'lineSplit':(0xf57056,0xf5713a),'parse':(0xf57192,0xf572d0),'clear':(0xf572d0,0xf57404),'insert':(0xf578d6,0xf57c12),
'release':(0xf59222,0xf5925d),'baseDestructor':(0xf592c0,0xf592f6),'poolConstructor':(0xf59338,0xf59378),
'acquire':(0xf59378,0xf59450),'return':(0xf59450,0xf5952c),'poolDestructor':(0xf5952c,0xf5964c),
'xchg':(0xbd393b,0xbd395c),'arenaConstructor':(0xf60cec,0xf60d38),'arenaDestructor':(0xf60d38,0xf60d52),
'reserve':(0xf60d7a,0xf60e12),'nominalFree':(0xf60e12,0xf60e20),'newBlock':(0xf60e20,0xf60ec8),'arenaClear':(0xf60ec8,0xf60f3e),
'allocateBlock':(0xf60942,0xf609e3),'releaseBlock':(0xf609e3,0xf60a51),'copy':(0xf60a51,0xf60a7c),
'zero':(0xf60b5f,0xf60b84),'track':(0xf60c1c,0xf60c42),'insertTracked':(0xf5e1ee,0xf5e24e),'unlinkTracked':(0x4f2344,0x4f23a8)}
CHECKS={0xf59344:'c7402001000000',0xf5936a:'837dfc03',0xf593bf:'4889c7',0xf593f6:'bfa8000000',0xf59406:'bfa8000000',
0xbd394f:'488702',0xf594b2:'837dfc03',0xf594ce:'83f801',0xf594f8:'480500010000',
0xf60cfc:'be50000000',0xf60d2e:'c7405c00000100',0xf60d9c:'89505c',0xf60e34:'83f809',
0xf60ea3:'488b45e8c7405000000000',0xf60efD:'48c704d000000000',
0xf60f1e:'c7405000000000',0xf60f29:'c7405400000000',0xf60f34:'c7405800000000',
0xf573ea:'48c7403800000000',0xf571ed:'c7404000000000',0xf56e04:'83c004',
0xf579da:'be38000000',0xf57ac6:'be20000000',0xf60958:'83c020',0xf609bb:'488b45f8c7401cd2029649',
0xf60a11:'3dd2029649',0xf570e0:'c60000',0xf57130:'895040'}
CALLS={0xf59256:0xf59450,0xf5704f:0xf572d0,0xf57351:0xf60e12,0xf5736c:0xf60e12,0xf57383:0xf60e12,0xf573b2:0xf60e12,0xf573c9:0xf60e12,0xf573fd:0xf60ec8,0xf60eee:0xf609e3,0xf593c2:0xbd393b,0xf5949e:0xbd393b,0xf59419:0xf56c32,0xf56d8f:0xf56cd4,0xf56d9b:0x13543c0,0xf56cfc:0xf5703c,0xf56d2b:0xf60d38,0xf60d4b:0xf60ec8,0xf60964:0x1354b00,0xf609d4:0xf60c1c,0xf60a3b:0x4f2344,0xf60a47:0x13543c0,0xf57bb4:0xf60e12}
def need(v,m):
 if not v:raise ValueError(m)
def reader(path):
 need(hashlib.sha256(READER.read_bytes()).hexdigest()=='d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4','reader identity');s=importlib.util.spec_from_file_location('elf_reader',READER);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m.Elf(path)
def build(x):
 for a,b in CHECKS.items():need(x.read(a,len(bytes.fromhex(b)))==bytes.fromhex(b),f'instruction {a:x}')
 for a,b in CALLS.items():
  code=x.read(a,5);need(code[0]==0xe8 and a+5+struct.unpack('<i',code[1:])[0]==b,f'call {a:x}')
 need(x.read(0xf60e12,14).hex()=='554889e548897df8488975f0c9c3','complete nominal Free empty body')
 v=x.named('_ZTV8KIniFile');need(v['address']==0x1c265c0 and v['size']==280,'KIni vtable')
 slots={hex(i):struct.unpack('<Q',x.read(v['address']+16+i,8))[0] for i in (8,16,0x100)};need(list(slots.values())==[0xf5703c,0xf59222,0xf56d7c],'vtable cleanup chain')
 return dict(schemaVersion=1,elfSha256=x.PIN if hasattr(x,'PIN') else 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf',
  functions=[dict(name=n,start=a,end=b,sha256=hashlib.sha256(x.read(a,b-a)).hexdigest()) for n,(a,b) in RANGES.items()],
  instructions=[dict(address=a,bytes=b) for a,b in CHECKS.items()],calls=[dict(address=a,target=b) for a,b in CALLS.items()],
  cleanupVtable=slots,recycleGlobal=x.named('_ZN8KIniFile10ms_RecycleE'),sourceMode=1,cacheSlots=4,sourceBlockSlots=10,initialBlockSize=65536,
  clearRetains=['KIni.cursor+0x40','arena.blockSize+0x5c'],sectionBytes=56,keyBytes=32,instanceAllocationBytes=168,blockHeaderBytes=32,
  exactEmptyBody='0xf60e12',normalBusinessOrder=['Clear parsed chain','null section head','free arena blocks then null each slot','zero used/capacity/count','return same instance into four slots'],
  unresolvedNativeProviders=['1354b00','1355000','13543c0','f5efd3','4901400 process-global tracking','44b828 C++ unwind'],
  newLimits=dict(aggregateArenaBytes=16777216,inUseInstances=32),playerGateImplemented=False)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--write',action='store_true');a=p.parse_args();r=json.dumps(build(reader(a.elf)),indent=2)+'\n';f=E/'resource-contract.json'
 if a.write:f.write_text(r)
 else:need(f.read_text()==r,'static frozen contract mismatch')
 print('PASS:30 complete function spans, exact empty Free, cleanup/acquire/return/deleting vtable chain, source10/4 limits')
if __name__=='__main__':main()
