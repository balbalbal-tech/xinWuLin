#!/usr/bin/env python3
"""Bounded static ELF verification; the original binary and its libraries are never executed."""
import argparse,hashlib,json,struct
from pathlib import Path

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,required=True);p.add_argument('--output',type=Path,required=True)
    args=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/actor-heartbeat/evidence';data=args.elf.read_bytes();checks=[]
    def check(ok,label):
        if not ok:raise AssertionError(label)
        checks.append(label)
    check(hashlib.sha256(data).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed original ELF identity')
    check(data[:6]==b'\x7fELF\x02\x01','ELF64 little endian')
    ph=struct.unpack_from('<Q',data,32)[0];size,count=struct.unpack_from('<HH',data,54)
    segments=[struct.unpack_from('<IIQQQQQQ',data,ph+i*size) for i in range(count)]
    def read(a,n):
        for t,f,o,v,pa,fs,ms,al in segments:
            if t==1 and v<=a and a+n<=v+fs:return data[o+a-v:o+a-v+n]
        raise AssertionError('unmapped address '+hex(a))
    w=json.loads((e/'elf-witness.json').read_text())
    for r in w['ranges']+w['typeNames']:
        b=bytes.fromhex(r['hex']);a=int(r['address'],16);check(read(a,len(b))==b,'original witness '+r['label'])
    def call(site,target):
        b=read(site,5);check(b[0]==0xe8 and site+5+struct.unpack_from('<i',b,1)[0]==target,f'call {site:x}->{target:x}')
    for s,t in [(0x6ce992,0x5aa094),(0x6ceaf0,0x5aa094),(0x6cec4e,0x7aae08),(0x6ced7c,0xe236ae),(0x6ced9e,0x44b9d8),(0x6cedf8,0x4dc0c2),(0x6cee5b,0xdef9fc),(0x4dc158,0x64f77a),(0x4dc274,0x4bb42e)]:call(s,t)
    for f in json.loads((e/'first-layer-calls.json').read_text()):
        last=0
        for c in f['calls']:
            site=int(c['site'],16);b=bytes.fromhex(c['bytes']);check(site>last and read(site,len(b))==b,'first-layer site '+c['site']);last=site
            if c['target'] is not None:check(site+5+struct.unpack_from('<i',b,1)[0]==int(c['target'],16),'relative target '+c['site'])
    for a,z,prefix in [(0x5aa0ba,0x5aae9f,b'\x0f\x84'),(0x5aa0e1,0x5aaea2,b'\x0f\x84'),(0x4dc282,0x4dce93,b'\x0f\x84'),(0x4dc362,0x4dce96,b'\x0f\x85')]:
        b=read(a,6);check(b[:2]==prefix and a+6+struct.unpack_from('<i',b,2)[0]==z,'early-return branch '+hex(a))
    for a,b in [(0x5aa0a8,'8b90e8180000'),(0x5aa0b5,'8b401c'),(0x5aa0ce,'8990e8180000'),(0x5aa0de,'83f80b'),(0x4dc132,'785e'),(0x4dc161,'c680bc00000000'),(0x4dc18b,'c680bc00000001')]:
        check(read(a,len(bytes.fromhex(b)))==bytes.fromhex(b),'decisive width/order '+hex(a))
    check(struct.unpack('<q',read(0x4dc0d7+3,4)+b'\xff'*4)[0]==-46800,'signed immediate subtraction -46800')
    check(struct.unpack('<Q',read(0x4dc0e0,8))[0]==0x1845c8a0ce512957,'signed division magic literal')
    check(struct.unpack('<i',read(0x4dc105,4))[0]==86400,'remainder divisor 86400')
    for addr,base,name in [(0x1c22590,0x1c20c50,'KNpc'),(0x1c20c50,0x1c20c70,'KCharacter'),(0x1c20e00,0x1c20c70,'KPlayer')]:
        check(struct.unpack('<Q',read(addr+16,8))[0]==base,'direct RTTI base '+name)
    for vt,ti,entry,name in [(0x1c22560,0x1c22590,0x5aa094,'KNpc'),(0x1c20ce0,0x1c20e00,0x4dc0c2,'KPlayer')]:
        slots=struct.unpack('<6Q',read(vt,48));check(slots[1]==ti and entry not in slots[2:],'named vtable does not name/directly contain heartbeat '+name)
    # Verify exported original class identity rather than accepting objdump's nearest-function label.
    sh=struct.unpack_from('<Q',data,40)[0];es,n=struct.unpack_from('<HH',data,58)
    sections=[struct.unpack_from('<IIQQQQIIQQ',data,sh+i*es) for i in range(n)];symbols={}
    for sec in sections:
        if sec[1]!=11:continue
        strings=sections[sec[6]];strings=data[strings[4]:strings[4]+strings[5]]
        for o in range(sec[4],sec[4]+sec[5],sec[9]):
            name,info,other,index,value,size=struct.unpack_from('<IBBHQQ',data,o)
            symbols[strings[name:strings.find(b'\0',name)].decode('ascii')]=(value,size)
    for name,address in [('_ZTV4KNpc',0x1c22560),('_ZTV7KPlayer',0x1c20ce0),('_ZTV10KCharacter',0x1c227a0),('_ZTV11KCoreObject',0x1c20b80)]:
        check(symbols.get(name)==(address,48),'dynsym original '+name)
    result=dict(status='PASS',checks=len(checks),originalGsExecuted=False,worlddbRead=False,method='static exact ELF bytes/rel32/RTTI/dynsym only',passed=checks)
    args.output.parent.mkdir(parents=True,exist_ok=True);args.output.write_text(json.dumps(result,indent=2)+'\n');print('ACTOR_STATIC_PASS checks='+str(len(checks)))
if __name__=='__main__':main()
