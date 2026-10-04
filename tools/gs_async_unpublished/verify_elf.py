#!/usr/bin/env python3
"""Small pinned data-only proofs for direct destruction and later dependency boundaries."""
import argparse, hashlib, importlib.util, json, os, struct
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
EVIDENCE = ROOT/'docs/gs-foundation/async-unpublished-owner/evidence/source-checks.json'
def reader(path):
    spec=importlib.util.spec_from_file_location('pinned_reader',path); m=importlib.util.module_from_spec(spec); spec.loader.exec_module(m); return m
def require(ok, why):
    if not ok: raise ValueError(why)
def verify(e,r):
    require(r['elfSha256']==PIN,'ELF pin')
    for item in r['regions']:
        a=int(item['address'],16); b=bytes.fromhex(item['bytes']); require(e.read(a,len(b))==b,item['name'])
    for item in r['calls']:
        a=int(item['address'],16); b=e.read(a,5); require(b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==int(item['target'],16),'call '+item['address'])
    for item in r['bindings']:
        actual=e.relocations[int(item['got'],16)]
        require(actual['symbol']==item['symbol'] and actual['address']==int(item['address'],16) and actual['type']==6 and actual['addend']==0,'binding')
    for item in r['functions']:
        require(hashlib.sha256(e.read(int(item['address'],16),item['size'])).hexdigest()==item['sha256'],item['name'])
    for item in r['allocationAliases']:
        for name in item['names']: require(e.named(name)['address']==int(item['address'],16),'allocation alias')
    # Exact complete function: stack argument moves, GOT vtable load +16, sole object store, return.
    require(e.read(0x4aa2ae,28).hex()=='554889e548897df8488b45f8488b1597f79d01488d5210488910c9c3','complete destructor instruction sequence')
    require(e.relocations[0x1e89a58]['symbol']=='_ZTV20KG_AsyncSocketStream' and e.relocations[0x1e89a58]['address']+16==0x1c20790,'derived vtable identity')
    # Initialized flag is zero before ADD/Init; only successful Init sets it to one.
    require(e.read(0x4ab53a,7).hex()=='c745d400000000','initial initialized flag zero')
    require(e.read(0x4ab6e6,14).hex()=='c745d0ffffffffc745d401000000','caller transfer stores')
    require(e.read(0x4ab70a,6).hex()=='837dd4007418','uninitialized skips UnInit')
    require(0x4ab710+struct.unpack('b',e.read(0x4ab70f,1))[0]==0x4ab728,'skip target')
    require(e.read(0x4ab750,6).hex()=='837dd0ff7411','only -1 skips caller close')
    require(e.read(0x4aa4c5,2).hex()=='742b' and e.read(0x4aa4e4,2).hex()=='ffd0','Init only releases actual nonnull buffer')
    require(e.read(0x4aa4ea,8).hex()=='48c7405800000000' and e.read(0x4aa4f6,7).hex()=='c7406000000000' and e.read(0x4aa501,8).hex()=='48c7406800000000','Init failure three possible stores')
    require(e.read(0x4aa49c,3).hex()=='895028' and e.read(0x4aa4a3,10).hex()=='c7809800000000000000','late fd and +98 source writes')
    return dict(regions=len(r['regions']),calls=len(r['calls']),bindings=len(r['bindings']),functions=len(r['functions']),nativeExecuted=False)
def main():
    p=argparse.ArgumentParser(); p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF')); p.add_argument('--reader',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py')); a=p.parse_args()
    if a.elf is None: p.error('set GS_ELF or --elf')
    print(json.dumps(verify(reader(a.reader).Elf(a.elf),json.loads(EVIDENCE.read_text())),sort_keys=True))
if __name__=='__main__': main()
