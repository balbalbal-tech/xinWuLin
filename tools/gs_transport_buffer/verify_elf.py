#!/usr/bin/env python3
"""Read-only KG_Buffer lifetime witness verification. Never load/execute the input."""
import argparse, hashlib, importlib.util, json, os, struct
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
EVIDENCE = ROOT / 'docs/gs-foundation/transport-buffer/evidence/source-checks.json'

def reader(path):
    spec = importlib.util.spec_from_file_location('kg_buffer_elf_reader', path)
    module = importlib.util.module_from_spec(spec); spec.loader.exec_module(module)
    return module

def verify(elf, report):
    def require(ok, why):
        if not ok: raise ValueError(why)
    require(report['elfSha256'] == PIN, 'source identity')
    for row in report['instructions']:
        a = int(row['address'], 16); b = bytes.fromhex(row['bytes'])
        require(elf.read(a, len(b)) == b, 'instruction ' + row['address'])
    for row in report['calls']:
        a = int(row['address'], 16); target = int(row['target'], 16); b = elf.read(a, 5)
        require(b[0] == 0xe8 and a + 5 + struct.unpack('<i', b[1:])[0] == target, 'call ' + row['address'])
    for row in report['boundedFunctions']:
        a, z = int(row['start'], 16), int(row['endExclusive'], 16)
        require(hashlib.sha256(elf.read(a, z-a)).hexdigest() == row['sha256'], 'function ' + row['start'])
    vt = report['vtable']; symbol = elf.named(vt['symbol']); start = int(vt['address'], 16)
    require((symbol['address'], symbol['size']) == (start, vt['size']), 'KG_Buffer symbol')
    require(int(vt['addressPoint'], 16) == start + 16, 'address point')
    for row in vt['slots']:
        require(struct.unpack('<Q', elf.read(start + 16 + int(row['offset'], 16), 8))[0] == int(row['target'], 16), 'vtable slot ' + row['offset'])
    got = report['constructorVtableGot']; actual = elf.relocations[int(got['address'], 16)]
    require(actual['symbol'] == got['symbol'] and actual['address'] == int(got['target'], 16) and actual['type'] == 6 and actual['addend'] == 0, 'constructor vtable relocation')
    return dict(instructions=len(report['instructions']), calls=len(report['calls']), functions=len(report['boundedFunctions']), slots=len(vt['slots']), nativeExecuted=False)

def main():
    p = argparse.ArgumentParser(description=__doc__); p.add_argument('--elf', type=Path, default=os.environ.get('GS_ELF'))
    p.add_argument('--reader', type=Path, default=os.environ.get('GS_NETWORK_VERIFIER', ROOT / 'tools/gs_network/verify_elf.py'))
    a = p.parse_args()
    if a.elf is None: p.error('--elf or GS_ELF required')
    print(json.dumps(verify(reader(a.reader).Elf(a.elf), json.loads(EVIDENCE.read_text())), sort_keys=True))
if __name__ == '__main__': main()
