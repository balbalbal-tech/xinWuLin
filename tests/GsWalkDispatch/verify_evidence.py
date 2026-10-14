#!/usr/bin/env python3
"""Static bytes only. No original ELF loading or execution. Optional whole-ELF pin."""
import argparse, hashlib, json, pathlib, re, tempfile, shutil
HERE=pathlib.Path(__file__).resolve().parent
PIN_SHA='149071080bc2fbea86bbc851d1ae191c7fe7587a8acbd0b7827ad0f5ca708e4a'
MEMBERS={'ranges.json',*[f'{x}.asm' for x in ('5ae9ee','5af3cc','5ae43e','5b6276','5b63e0','5aaec6','5bc85e','5bcb1e','5bbd96','5e9ea4','5ea5f0','5aa094')]}
def sha(b): return hashlib.sha256(b).hexdigest()
def verify(root, elf=None):
    pinbytes=(root/'evidence-pins.json').read_bytes()
    assert sha(pinbytes)==PIN_SHA,'pin manifest changed'
    pins=json.loads(pinbytes)
    assert set(pins)==MEMBERS,'pin membership'
    assert {p.name for p in (root/'evidence').iterdir()}==MEMBERS,'evidence membership'
    for n,h in pins.items():
        p=root/'evidence'/n
        assert p.is_file() and not p.is_symlink(),'nonregular evidence'
        assert sha(p.read_bytes())==h,f'pin: {n}'
    data=json.loads((root/'evidence/ranges.json').read_text())
    assert set(data['ranges'])=={x[:-4] for x in MEMBERS if x.endswith('.asm')},'range membership'
    raw=None
    if elf:
        raw=elf.read_bytes(); assert sha(raw)==data['elf_sha256'],'ELF pin'
    for key,r in data['ranges'].items():
        bs=bytes.fromhex(r['hex']); start=int(r['start'],16)
        assert len(bs)==r['length']==int(r['end_exclusive'],16)-start
        assert sha(bs)==r['sha256'],'range hash'
        observed={}
        for line in (root/'evidence'/f'{key}.asm').read_text().splitlines():
            m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}(?:\s+|$))+)',line)
            if not m: continue
            pc=int(m[1],16)
            for j,b in enumerate(bytes.fromhex(m[2])):
                assert pc+j not in observed,'overlap'
                observed[pc+j]=b
        assert set(observed)==set(range(start,start+len(bs))),f'ASM complete coverage {key}'
        assert bytes(observed[a] for a in range(start,start+len(bs)))==bs,f'ASM bytes {key}'
        if raw:
            off=int(r['file_offset'],16); assert raw[off:off+len(bs)]==bs
    assert set(data['tables'])=={'0x1387790','0x1387714','0x1c225c0'},'table membership'
    import struct
    for key,t in data['tables'].items():
        bs=bytes.fromhex(t['hex']); start=int(t['start'],16)
        assert sha(bs)==t['sha256'] and len(bs)==t['length']==int(t['end_exclusive'],16)-start
        if 'targets' in t:
            targets=[start+x[0] for x in struct.iter_unpack('<i',bs)]
            assert targets==[int(x,16) for x in t['targets']]
            if key=='0x1387790': assert targets[:2]==[0x5af2e1,0x5af2e1]
            else: assert targets[1:3]==[0x5ae4b8,0x5ae4cc]
        else: assert struct.unpack('<QQQQ',bs)==(0x5bc85e,0,0x5bcb1e,0)
        if raw:
            off=int(t['file_offset'],16);assert raw[off:off+len(bs)]==bs
    return len(data['ranges'])
def negative_tests():
    for case in ('byte','missing','extra','manifest'):
        with tempfile.TemporaryDirectory() as tmp:
            d=pathlib.Path(tmp);shutil.copytree(HERE/'evidence',d/'evidence');shutil.copyfile(HERE/'evidence-pins.json',d/'evidence-pins.json')
            p=d/'evidence/5b63e0.asm'
            if case=='byte': p.write_bytes(p.read_bytes()+b'x')
            if case=='missing': p.unlink()
            if case=='extra': (d/'evidence/extra.asm').write_text('')
            if case=='manifest': (d/'evidence-pins.json').write_text('{}')
            try: verify(d)
            except (AssertionError,FileNotFoundError): continue
            raise AssertionError('accepted tamper '+case)
if __name__=='__main__':
    ap=argparse.ArgumentParser();ap.add_argument('--elf',type=pathlib.Path);args=ap.parse_args()
    n=verify(HERE,args.elf);negative_tests();print(f'PASS {n} static ASM ranges + 3 dispatch/callback tables, exact membership/pins, four tamper negatives; no behavioral or live proof')
