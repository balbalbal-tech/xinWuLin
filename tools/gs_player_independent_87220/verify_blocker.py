#!/usr/bin/env python3
"""Pins the unimplemented preceding config boundary, not an execution/success surrogate."""
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-independent-87220/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
b=load('bounded',Path(__file__).with_name('bounded.py'))
RANGES={0xa8d350:0xa8d3d4,0xa8d3d4:0xa8dc0c,0xf57f06:0xf57fbd,0xa94142:0xa941bc,0xf574d0:0xf57587}
KEYS=[0x148a6d6,0x148a6f8,0x148a70f,0x148a727,0x148a745,0x148a760,0x148a77c,0x148a791]
def build(path):
 elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path);fs={a:b.decode(elf,path,a,z) for a,z in RANGES.items()};string=lambda a:elf.read(a,128).split(b'\0')[0]
 b.require(elf.read(0x4d9248,5)==b'\xe8'+struct.pack('<i',0xa8d350-0x4d9248-5),'actual blocked constructor call');b.require(string(0x148a6a0)==b'\\settings\\player\\momentum.ini','fixed original path')
 b.require(fs[0xa8d350][0xa8d35c][1]=='movzx  eax,BYTE PTR [rip+0x2c0de5d]','actual flag read');b.require(0xa8d35c+7+0x2c0de5d==0x369b1c0,'flag address')
 b.require(fs[0xa8d350][0xa8d363][1]=='xor    eax,0x1' and fs[0xa8d350][0xa8d368][1]=='je     a8d376','skip only for byte1')
 b.require(fs[0xa8d350][0xa8d36f][1]=='mov    BYTE PTR [rip+0x2c0de4a],0x1','flag1 after returning call; no success test')
 slots=[]
 for off,target in [(0x30,0xf574d0),(0x48,0xf57d70),(0x50,0xf57e12),(0x60,0xf57f06)]:
  actual=struct.unpack('<Q',elf.read(0x1c265d0+off,8))[0];b.require(actual==target,'KIniFile concrete vtable slot');slots.append(dict(slot=off,target=target,bytes=elf.read(0x1c265d0+off,8).hex()))
 refs=[]
 for got in [0x1e8ccb8,0x1e8d540,0x1e8d570]:refs.append(dict(got=got,relocation=elf.relocations[got]))
 direct=[];indirect=[]
 for va,(h,op) in fs[0xa8d3d4].items():
  raw=bytes.fromhex(h)
  if op.startswith('call'):
   if raw[0]==0xe8:direct.append(dict(site=va,target=va+5+struct.unpack('<i',raw[1:])[0]))
   else:indirect.append(dict(site=va,hex=h,operation=op))
 return dict(schemaVersion=1,elfSha256=hashlib.sha256(elf.data).hexdigest(),implemented=False,wholePlayerSourceOrderGap=True,blockedPlayerOffset=0x871a8,entry=0xa8d350,sourceCall=0x4d9248,flagAddress=0x369b1c0,flagValueNotObserved=True,flagOneDoesNotProveLoadSuccess=True,loader=0xa8d3d4,path=dict(address=0x148a6a0,hex=string(0x148a6a0).hex()),keys=[dict(address=x,hex=string(x).hex()) for x in KEYS],sectionName=string(0x148a6f0).decode('ascii'),sectionPattern=string(0x148a7b2).decode('ascii'),vtable=dict(addressPoint=0x1c265d0,slots=slots),globalObjects=refs,directCalls=direct,indirectCalls=indirect,
 sectionExists=dict(entry=0xf574d0,hashFunction=0xf5744e,normalizesBrackets=True,hashCollisionIdentityPreserved=True,foundReturn=1,missingReturn=0),pairGetter=dict(entry=0xf57f06,query=0xf57c12,capacity=64,missing='return0, preserve both outputs',foundWithoutComma='write first atoi, preserve second, return0',foundWithComma='write second atoi first, then first atoi, return1',generalCallerIgnoresStatus=True,specifiedReturn0CopiesBothGeneralFields=True),
 pending=dict(sectionExistsCall=0xa8dbc4,sectionExistsSlot=0x30,specifiedRuleAppendCall=0xa8d996,specifiedRuleAppendTarget=0xa94142,appendReallocationCall=0xa941b5,appendReallocationTarget=0xa94356,worldIdMapLookupCalls=[0xa8dae3,0xa8db3e],worldIdMapLookupTarget=0x4f3770,worldIdIndexStores=[0xa8dafd,0xa8db58],worldIdStringCall=0xa8d9d9,worldIdStringCapacity=512,worldIdTokenizer=0x44b208,rangeSeparator=0x2d,loaderNullBranch=0xa8d427,loaderNullDiagnosticCall=0xa8d43c,normalResourceReleaseCall=0xa8dbfb),
 functions=[dict(entry=a,endExclusive=z,sha256=hashlib.sha256(elf.read(a,z-a)).hexdigest(),instructions=[[va,h,op] for va,(h,op) in fs[a].items()]) for a,z in RANGES.items()])
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';f=E/'preceding-config-boundary.json'
 if a.write:f.write_text(out)
 else:b.require(f.read_text()==out,'blocker proof differs')
 print('PASS: original +871a8 config path/getters/global boundaries pinned; not implemented, flag1 is not load success')
if __name__=='__main__':main()
