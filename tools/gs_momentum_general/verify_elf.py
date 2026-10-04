#!/usr/bin/env python3
"""Exact finite General block and independently closed 56-byte rule constructor."""
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/momentum-general/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
b=load('bounded',ROOT/'tools/gs_player_independent_87220/bounded.py')
KEYS=[0x148a6d6,0x148a6f8,0x148a70f,0x148a727,0x148a745,0x148a760,0x148a77c,0x148a791]
SITES=[0xa8d482,0xa8d4c1,0xa8d500,0xa8d53f,0xa8d57e,0xa8d5bd,0xa8d5f6,0xa8d62f]
RANGES={0xa940d0:0xa94128,0xa8d446:0xa8d631,0xa93fff:0xa9400e,0xa940ba:0xa940cf,0xa8d3d4:0xa8d446}
def build(path):
 elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path);functions={a:b.decode(elf,path,a,z) for a,z in RANGES.items()};g=elf.named('_ZN15KPlayerMomentum29ms_sGeneralMomentumChangeRuleE');b.require((g['address'],g['size'])==(0x367a920,56),'General original global extent');rel=elf.relocations[0x1e8ccb8];b.require(rel['symbol']==g['symbol'] and rel['type']==6 and rel['addend']==0,'General GOT identity')
 segment=next(p for p in elf.segments if p[0]==1 and p[3]+p[5]<=g['address'] and g['address']+56<=p[3]+p[6]);b.require(segment[1]==6,'writable zero-fill PT_LOAD')
 raw=elf.read(0x44b268,6);b.require(raw[:2]==b'\xff\x25','memset PLT');memsetGot=0x44b268+6+struct.unpack('<i',raw[2:])[0];b.require(elf.relocations[memsetGot]['symbol']=='memset','memset import identity')
 slots=[dict(slot=x,target=struct.unpack('<Q',elf.read(0x1c265d0+x,8))[0]) for x in [0x50,0x60]];b.require([x['target'] for x in slots]==[0xf57e12,0xf57f06],'concrete KIni scalar/pair slots')
 b.EXTENT=56;b.GOT={};b.MEMSET={0xa940ed:(('self',0),0,24),0xa94107:(('self',24),0,24),0xa94121:(('self',48),0,8)}
 proof,memory=b.analyze({0xa940d0:functions[0xa940d0]},0xa940d0,{i:0xa5 for i in range(56)});b.require(len(proof['calls'])==3 and len(proof['writes'])==3 and not proof['reads'] and all(memory[i]==0 for i in range(56)),'complete finite constructor effect')
 block=functions[0xa8d446];queries=[];previous=0xa8d446
 for i,(site,key) in enumerate(zip(SITES,KEYS)):
  rows={va:row for va,row in block.items() if previous<=va<=site};b.require(rows[site][0]=='ffd3','actual virtual call');regs={};current_slot=None
  for va,(h,op) in rows.items():
   raw=bytes.fromhex(h)
   if op.startswith('call'):
    if raw[0]==0xe8:b.require(va+5+struct.unpack('<i',raw[1:])[0]==0x45b94a,'only smart-pointer receiver access');regs['rax']=('ini',0)
    continue
   if op.startswith('mov    rdx,QWORD PTR [rip+'):
    target=va+len(raw)+struct.unpack('<i',raw[-4:])[0];b.require(target==0x1e8ccb8,'actual General output base');regs['rdx']=('general',0)
   elif op=='mov    rdx,QWORD PTR [rax]':b.require(regs.get('rax')==('ini',0),'concrete ini receiver');regs['rdx']=('vtable',0)
   elif op.startswith('add    rdx,0x'):
    b.require(regs.get('rdx')==('vtable',0),'vtable offset');current_slot=int(op.split(',')[1],16);regs['rdx']=('vtable',current_slot)
   elif op=='mov    rbx,QWORD PTR [rdx]':b.require(regs.get('rdx')==('vtable',current_slot),'function slot load')
   elif op.startswith('lea    r8,[rdx+'):regs['r8']=('general',int(op.split('+')[1][:-1],16))
   elif op.startswith('lea    rcx,[rdx+'):regs['rcx']=('general',int(op.split('+')[1][:-1],16))
   elif op=='mov    rcx,rdx':regs['rcx']=regs['rdx']
   elif op=='mov    ecx,0x0':regs['rcx']=0
   elif op.startswith('lea    rdx,[rip+') or op.startswith('lea    rsi,[rip+'):
    reg=op.split()[1].split(',')[0];regs[reg]=va+len(raw)+struct.unpack('<i',raw[-4:])[0]
  b.require(regs.get('rdx')==key and regs.get('rsi')==0x148a6f0,'exact key/section source operands')
  first=i*4 if i<6 else 0x30+(i-6)*4;second=0x18+i*4 if i<6 else None
  b.require(current_slot==(0x60 if i<6 else 0x50),'concrete getter slot')
  b.require(regs.get('r8')==('general',second if i<6 else first),'output address')
  b.require(regs.get('rcx')==(('general',first) if i<6 else 0),'first address/default argument')
  queries.append(dict(site=site,keyAddress=key,keyHex=elf.read(key,128).split(b'\0')[0].hex(),slot=current_slot,target=0xf57f06 if i<6 else 0xf57e12,firstOffset=first,secondOffset=second,defaultValue=None if i<6 else 0,ignoredReturn=True));previous=site+2
 b.require(not any(op.split()[0].startswith('j') for h,op in block.values()),'no return-driven General branch')
 b.require(functions[0xa93fff][0xa93fff][0]=='488b05b28c3f01' and functions[0xa93fff][0xa94006][1]=='mov    rdi,rax','static receiver global binding');b.require(elf.read(0xa94009,5)==b'\xe8'+struct.pack('<i',0xa940d0-0xa94009-5),'static constructor call');b.require(struct.unpack('<Q',elf.read(0x1c1ccd8,8))[0]==0xa940ba,'ctor table entry')
 return dict(schemaVersion=1,elfSha256=hashlib.sha256(elf.data).hexdigest(),originalGlobal=g,ruleTypeEvidence=elf.named('_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev'),memsetImport=dict(plt=0x44b268,got=memsetGot,relocation=elf.relocations[memsetGot]),iniVtableSlots=slots,got=dict(address=0x1e8ccb8,relocation=rel),zeroFill=dict(segmentVirtualAddress=segment[3],fileBytes=segment[5],memoryBytes=segment[6],nativeRuntimeObserved=False),constructor=dict(entry=0xa940d0,extent=56,proof=proof),staticGlobalBinding=dict(site=0xa94009,target=0xa940d0,ctorTableEntry=0x1c1ccd8,wrapper=0xa940ba,completeGlobalInitializerImplemented=False),generalQueries=queries,priorPolicy='actual owned constructor output or retained same-object values; unknown native global not imported',wholePlayerGapClosed=False,momentumFlagWritten=False,sourcePath=dict(address=0x148a6a0,hex=elf.read(0x148a6a0,64).split(b'\0')[0].hex()),functions=[dict(entry=a,endExclusive=z,completeFunction=a in [0xa940d0,0xa940ba],sha256=hashlib.sha256(elf.read(a,z-a)).hexdigest(),instructions=[[va,*row] for va,row in functions[a].items()]) for a,z in RANGES.items()])
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';f=E/'general-contract.json'
 if a.write:f.write_text(out)
 else:b.require(f.read_text()==out,'frozen static contract differs')
 print('PASS: complete 3-clear constructor and actual General 8-query operands/order; direct global constructor binding; no runtime global/flag claim')
if __name__=='__main__':main()
