#!/usr/bin/env python3
"""Primary static checks only. The supplied ELF is never loaded/executed."""
import argparse,hashlib,importlib.util,json,struct
from pathlib import Path
def main():
    p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,required=True);a=p.parse_args()
    s=importlib.util.spec_from_file_location('setup_reader',a.reader);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);e=m.Elf(a.elf)
    r=json.loads(Path(__file__).with_name('source-checks.json').read_text())
    for row in r['instructions']:
        b=bytes.fromhex(row['bytes']);assert e.read(int(row['address'],16),len(b))==b,row['address']
    for row in r['calls']:
        addr=int(row['address'],16);b=e.read(addr,5);assert b[0]==0xe8 and addr+5+struct.unpack('<i',b[1:])[0]==int(row['target'],16),row['address']
    for row in r['functions']:
        addr,end=int(row['start'],16),int(row['endExclusive'],16);assert hashlib.sha256(e.read(addr,end-addr)).hexdigest()==row['sha256'],row['start']
    for row in r['imports']:
        addr=int(row['plt'],16);b=e.read(addr,6);got=addr+6+struct.unpack('<i',b[2:])[0]
        assert b[:2]==b'\xff\x25' and got==int(row['got'],16) and e.relocations[got]['symbol']==row['symbol']
    table=r['selectorTable'];addr=int(table['address'],16);assert e.read(addr,20).hex()==table['bytes']
    assert [addr+x for x in struct.unpack('<5i',e.read(addr,20))]==[int(row['target'],16) for row in table['entries']]
    for vt in r['vtables']:
        symbol=e.named(vt['symbol']);assert(symbol['address'],symbol['size'])==(int(vt['address'],16),vt['size'])
        for slot in vt['slots']:assert struct.unpack('<Q',e.read(symbol['address']+16+int(slot['offset'],16),8))[0]==int(slot['target'],16)
    print(json.dumps({'instructions':len(r['instructions']),'calls':len(r['calls']),'functions':len(r['functions']),'imports':len(r['imports']),'nativeExecuted':False},sort_keys=True))
if __name__=='__main__':main()
