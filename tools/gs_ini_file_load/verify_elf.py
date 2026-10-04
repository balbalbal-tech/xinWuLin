#!/usr/bin/env python3
"""Exact static bytes and virtual-call order; never executes the original ELF."""
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/ini-file-load/evidence';PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES={'wrapper':(0xf56b28,0xf56be7),'factory':(0xf56da2,0xf56db8),'loadFile':(0xf56db8,0xf56e72),'parse':(0xf57192,0xf572d0),'lineSplit':(0xf57056,0xf5713a),'clearDispatch':(0xf5703c,0xf57056),'release':(0xf59222,0xf5925d),'reserve':(0xf60d7a,0xf60e12),'momentumOpenPrefix':(0xa8d3d4,0xa8d446)}
CALLS={0xf56b51:0xf55a87,0xf56b61:0xf56da2,0xf56b7f:0xf56db8,0xf56bd8:0xf56da2,0xf56db0:0xf59378,0xf56e14:0xf60d7a,0xf56e5c:0xf57192,0xf5721e:0xf57056,0xf5727e:0xf578d6,0xf5704f:0xf572d0,0xf59256:0xf59450,0xa8d3ff:0xf56b28}
CHECKS={0xf56b5f:'746a',0xf56b6f:'743b',0xf56b8b:'741f',0xf56b94:'4883c010',0xf56ba2:'ffd0',0xf56ba4:'48c745f000000000',0xf56bb3:'4883c060',0xf56bc1:'ffd0',0xf56bc3:'48c745f800000000',0xf56bd2:'837de000',0xf56bd6:'7409',0xf56dd0:'4883c008',0xf56dde:'ffd0',0xf56dee:'4883c028',0xf56dfc:'ffd0',0xf56e04:'83c004',0xf56e0b:'4883c248',0xf56e22:'7444',0xf56e2b:'488b00',0xf56e3f:'ffd0',0xf56e41:'3b45e4',0xf56e49:'741d',0xf56e61:'c745e001000000',0xf571ed:'c7404000000000',0xa8d3ee:'ba00000000',0xa8d3f3:'be00000000'}
SLOTS={0x1c265d8:0xf5703c,0x1c265e0:0xf59222,0x1c26850:0xf597e6,0x1c26878:0xf59b2c,0x1c268b0:0xf59ba0,0x1c2c610:0xf8129c,0x1c2c638:0xf814f4,0x1c2c670:0xf815a2}
def need(v,m):
 if not v:raise ValueError(m)
def elf(path):
 reader=ROOT/'tools/gs_network/verify_elf.py';need(hashlib.sha256(reader.read_bytes()).hexdigest()=='d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4','reader pin');s=importlib.util.spec_from_file_location('elf_reader',reader);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m.Elf(path)
def build(x):
 for a,t in CALLS.items():b=x.read(a,5);need(b[0]==232 and a+5+struct.unpack('<i',b[1:])[0]==t,f'call {a:x}')
 for a,b in CHECKS.items():need(x.read(a,len(bytes.fromhex(b))).hex()==b,f'instruction {a:x}')
 for a,t in SLOTS.items():need(struct.unpack('<Q',x.read(a,8))[0]==t,f'vtable slot {a:x}')
 need(x.relocations[0x1e8e4f8]['symbol']=='_ZN8KIniFile10ms_RecycleE','actual factory recycle GOT')
 need(x.read(0x148a6a0,30)==b'\\settings\\player\\momentum.ini\0','actual original path')
 return dict(schemaVersion=1,elfSha256=hashlib.sha256(x.data).hexdigest(),functions=[dict(name=n,start=a,end=z,sha256=hashlib.sha256(x.read(a,z-a)).hexdigest()) for n,(a,z) in RANGES.items()],calls=[dict(address=a,target=t) for a,t in CALLS.items()],instructions=[dict(address=a,bytes=b) for a,b in CHECKS.items()],virtualSlots=[dict(address=a,target=t) for a,t in SLOTS.items()],factoryRecycleRelocation=x.relocations[0x1e8e4f8],originalOrder=['Open path,0,0','nonnull file: actual INI acquire','INI Clear','file Length','same INI arena Allocate(length+4)','file Read(raw,length)','only count==length: Parse same raw slice, then return1','normal false: INI Release then local null','file Release then local null','return surviving INI or null'],newProfile=['closed VFS actual Missing only; observed missing input remains Unobserved elsewhere','8MiB bounded length, overflow/provider/allocator differences remain NEW','normal Read count marks only physical written prefix; extra4 unknown until parser writes','throwing Read has Unobserved count; physical writes retained, Parse not called','single exception identity preserved; multiple errors ordered operation/INI/file','generation-checked targeted emergency drain only for unpublished leases'],excluded=['nonzero file modes / third-argument fallback','original host/global initialization and native allocator/null/OOM/unwind equivalence','Player attempt gate and remaining member construction'])
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();x=elf(a.elf);need(hashlib.sha256(x.data).hexdigest()==PIN,'original ELF identity');value=json.dumps(build(x),indent=2)+'\n';f=E/'file-load-contract.json'
 if a.write:f.write_text(value)
 else:need(f.read_text()==value,'exact frozen source contract')
 print(f'PASS: {len(RANGES)} full spans, {len(CALLS)} direct calls, {len(CHECKS)} branch/store/call-site witnesses, {len(SLOTS)} virtual slots')
