"""Read-only source-byte verification. No ELF execution, loading, or emulation.
Default uses finite bundled evidence. --elf PATH additionally verifies original ELF bytes.
"""
import argparse, hashlib, json, pathlib, re, struct
ROOT = pathlib.Path(__file__).resolve().parent
PIN_SHA = '1e6b0788821c5b48d8c28b5bc1faf41fb826399fc6648238934973f5574e20d1'
ELF_SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
def require(condition, message):
    if not condition: raise ValueError(message)
def sha(data): return hashlib.sha256(data).hexdigest()
def verify(root=ROOT, elf=None):
    pins_raw = (root/'evidence-pins.json').read_bytes()
    require(sha(pins_raw) == PIN_SHA, 'Independent evidence manifest pin mismatch')
    pins = json.loads(pins_raw)
    require(set(pins) == {p.relative_to(root).as_posix() for p in (root/'evidence').rglob('*') if p.is_file()}, 'Evidence file-set mismatch')
    for name, digest in pins.items(): require(sha((root/name).read_bytes()) == digest, 'Evidence tamper: '+name)
    e = json.loads((root/'evidence/EVIDENCE.json').read_text())
    require(e['elfSha256'] == ELF_SHA and len(e['ranges']) == 20 and len(e['data']) == 3, 'Evidence shape mismatch')
    ranges = []
    for r in e['ranges']:
        a,z=int(r['start'],16),int(r['endExclusive'],16); raw=bytes.fromhex(r['hex'])
        require(z-a == len(raw) == r['length'] and sha(raw) == r['sha256'], 'Raw range mismatch')
        asm=(root/'evidence/asm'/f'{a:x}.asm').read_bytes()
        require(sha(asm) == r['asmSha256'], 'ASM pin mismatch')
        shown=bytearray(); calls=[]
        for line in asm.decode().splitlines():
            m=re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )*[0-9a-f]{2})\s*\t?(.*)$',line)
            if not m: continue
            address=int(m[1],16); b=bytes.fromhex(m[2]); require(address == a+len(shown), 'ASM address gap'); shown.extend(b)
            if b[0] == 0xe8 and len(b)==5: calls.append({'site':hex(address),'target':hex(address+5+struct.unpack('<i',b[1:])[0])})
        require(shown == raw and calls == r['calls'], 'ASM/raw call mismatch')
        ranges.append((a,z,raw,r))
    def pin(address, expected):
        raw_expected=bytes.fromhex(expected)
        a,z,raw,_=next(r for r in ranges if r[0]<=address and address+len(raw_expected)<=r[1])
        require(raw[address-a:address-a+len(raw_expected)] == raw_expected, 'Semantic opcode pin '+hex(address))
    for address,expected in [(0x506164,'f30f2ac0'),(0x50616b,'0f5ac0'),(0x506173,'f20f2cc0'),
        (0x516eaa,'7e04'),(0x5bbe04,'837dd420'),(0x5bbe1a,'c745d41f000000'),
        (0x5e9f00,'c7401000000000'),(0x5e9f0b,'c7401400000000'),(0x5e9f16,'c7401c00000000'),
        (0x5e9f98,'c7401400000000'),(0x5e9fb2,'817dd8ff000000'),(0x5e9fbb,'b8ffffffff'),
        (0x600042,'7e31'),(0x6000c5,'7e31'),(0x60041e,'0f8465010000'),
        (0x6005c2,'889094000000'),(0x5f09a1,'7472'),(0x5f09aa,'8990b4000000'),(0x5f09bc,'745a')]: pin(address,expected)
    tables=json.loads((root/'evidence/DIRECTION_TABLES.json').read_text())
    for d in e['data']:
        raw=bytes.fromhex(d['hex']); require(sha(raw)==d['sha256'], 'Table byte pin')
        values=list(struct.unpack('<64i' if d['name'] in ('X','Y') else '<QQ',raw))
        require(values==d['values']==tables[d['name']], 'Table literal mismatch')
    require(tables['tablePointers']==[0x1e94bc0,0x1e94cc0], 'Pointer table mismatch')
    if elf is not None:
        b=pathlib.Path(elf).read_bytes();require(sha(b)==ELF_SHA,'Full ELF hash mismatch')
        phoff=struct.unpack_from('<Q',b,32)[0]; size,n=struct.unpack_from('<HH',b,54)
        segs=[struct.unpack_from('<IIQQQQQQ',b,phoff+i*size) for i in range(n)]
        for a,z,raw,r in ranges:
            seg=next(s for s in segs if s[0]==1 and s[3]<=a and z<=s[3]+s[5]);off=seg[2]+a-seg[3]
            require(off==int(r['fileOffset'],16) and b[off:off+len(raw)]==raw,'ELF range mismatch')
        for d in e['data']:
            off=int(d['fileOffset'],16);raw=bytes.fromhex(d['hex']);require(b[off:off+len(raw)]==raw,'ELF table mismatch')
    return {'ranges':20,'rangeBytes':sum(z-a for a,z,_,_ in ranges),'tableBytes':528,'fullElfChecked':elf is not None,'originalExecutedOrEmulated':False}
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--elf');a=p.parse_args();print(json.dumps(verify(elf=a.elf),sort_keys=True))
