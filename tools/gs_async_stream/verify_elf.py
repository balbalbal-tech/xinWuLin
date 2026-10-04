#!/usr/bin/env python3
"""Read-only verification of source Async construction/fresh-cleanup witnesses."""
import argparse, hashlib, importlib.util, json, os, struct
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
EVIDENCE = ROOT/'docs/gs-foundation/async-stream/evidence/source-checks.json'
CTOR = [0x4a3a6d,0x4abc5b,0x4abc62,0x4abc6e,0x4abc7a,0x4abc85,0x4aa1a9,0x4aa1b0,0x4aa1cd,0x4aa1d6,0x4aa1e1,0x4aa1ed,0x4aa1f9,0x4aa205,0x4aa211,0x4aa21c,0x4aa228,0x4aa233,0x4aa23e,0x4aa249,0x4aa254,0x4aa263,0x4aa272,0x4aa27e,0x4aa28a,0x4aa295,0x4aa2a0]
CLEANUP = [0x4aa530,0x4aa53b,0x4aa546,0x4aa555,0x4aa564,0x4aa570,0x4aa57c,0x4aa587,0x4aa5ca,0x4aa5d5,0x4aa5e1,0x4aa5ec,0x4aa61c]
VPTR = {0x4a3a6d:0x1c20670,0x4abc5b:0x1c20990,0x4aa1a9:0x1c20790,0x4aa2c5:0x1c20790}
def reader(path):
    spec=importlib.util.spec_from_file_location('async_elf_reader',path); module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module);return module
def require(condition, why):
    if not condition: raise ValueError(why)
def decoded_store(elf, address, code):
    if address in VPTR:
        require(code==bytes.fromhex('488910'),'source vptr store')
        return 0,8,VPTR[address]
    if address==0x4aa1cd:
        require(elf.read(0x4aa1bc,4).hex()=='4883c040' and elf.read(0x4aa1c0,10).hex()=='ba10000000be00000000','memset address/count/value')
        require(code[0]==0xe8 and address+5+struct.unpack('<i',code[1:])[0]==0x44b268,'memset call')
        return 0x40,16,0
    width=8 if code[0]==0x48 else 4; i=1 if width==8 else 0
    require(code[i]==0xc7,'source immediate store opcode')
    modrm=code[i+1]
    if modrm==0x40: offset=struct.unpack('<b',code[i+2:i+3])[0]; imm=i+3
    elif modrm==0x80: offset=struct.unpack('<i',code[i+2:i+6])[0]; imm=i+6
    else: raise ValueError('source store addressing mode')
    require(len(code)==imm+4,'source store width')
    value=int.from_bytes(code[imm:],'little',signed=width==8) & ((1<<(width*8))-1)
    return offset,width,value
def verify(elf, report):
    require(report['elfSha256']==PIN,'source identity')
    for r in report['instructions']:
        b=bytes.fromhex(r['bytes']);require(elf.read(int(r['address'],16),len(b))==b,'instruction '+r['address'])
    for r in report['calls']:
        a=int(r['address'],16); b=elf.read(a,5)
        require(b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==int(r['target'],16),'call '+r['address'])
    for r in report['functions']:
        a,z=int(r['start'],16),int(r['endExclusive'],16)
        require(hashlib.sha256(elf.read(a,z-a)).hexdigest()==r['sha256'],'function '+r['start'])
    vt=report['vtable'];symbol=elf.named(vt['symbol']);require((symbol['address'],symbol['size'])==(0x1c20780,128),'Async symbol')
    for r in vt['slots']:
        require(struct.unpack('<Q',elf.read(0x1c20790+int(r['offset'],16),8))[0]==int(r['target'],16),'virtual slot')
    for r in report['vtableBindings']:
        actual=elf.relocations[int(r['got'],16)]
        require(actual['symbol']==r['symbol'] and actual['address']==int(r['target'],16) and actual['type']==6 and actual['addend']==0,'vtable binding')
    require(elf.named('_Znam')['address']==0x1355000 and elf.named('_ZdaPv')['address']==0x13543c0,'native allocation boundary symbols')
    model=report['fieldWriteModel']; known=bytearray(160)
    for name,addresses in [('constructor',CTOR),('freshCleanup',CLEANUP),('destructor',[0x4aa2c5])]:
        require([int(r['address'],16) for r in model[name]]==addresses,'source write order/completeness '+name)
        for r in model[name]:
            a=int(r['address'],16);b=bytes.fromhex(r['bytes']);require(elf.read(a,len(b))==b,'write bytes')
            expected=decoded_store(elf,a,b); require(expected==(r['offset'],r['length'],r['value']),'source write metadata')
            known[r['offset']:r['offset']+r['length']]=b'\1'*r['length']
        if name=='constructor': require(sum(known)==model['freshKnownBytes']==144 and not any(known[0x98:]),'constructor knownness')
        if name=='freshCleanup': require(sum(known)==model['afterCleanupKnownBytes']==148,'cleanup knownness')
    require(model['unknownRangesAfterCleanup']==[[44,48],[100,104],[156,160]],'unknown padding/tail ranges')
    for a,z in model['unknownRangesAfterCleanup']: require(not any(known[a:z]),'unknown range assigned')
    return dict(instructions=len(report['instructions']),calls=len(report['calls']),functions=len(report['functions']),virtualSlots=len(vt['slots']),fieldWrites=41,nativeExecuted=False)
def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    print(json.dumps(verify(reader(a.reader).Elf(a.elf),json.loads(EVIDENCE.read_text())),sort_keys=True))
if __name__=='__main__':main()
