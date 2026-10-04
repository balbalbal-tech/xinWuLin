#!/usr/bin/env python3
"""Read the pinned original ELF as data; no native execution or client-derived input."""
import argparse
import hashlib
import importlib.util
import json
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = ROOT / 'docs/gs-foundation/player-construction-prefix40/evidence'
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
HISTORICAL = {
    'player-construction-prefix/evidence/prefix-contract.json': '9591a7b3b01cdbb9fb47d0c027f32a6d257299219851a47a7f3ced041b3f57e1',
    'player-construction-prefix34/evidence/contract.json': 'f5865fd612bf2e459cb7f321ae607e90bb71ad3601442b6793cbceca40121e0a',
    'player-construction-prefix37/evidence/contract.json': 'fc5876206192e3837f0baddbc87b6a0fcd2f5fcb969bffec636439b63716fb30',
}
SPANS = [(0x4d9010, 0x4d9301, 753, 'a37da7c3a7aa90b22a236295eb02f8612a2ae5f6b5f9a32b9325171c453d2656'),
         (0x4d9301, 0x4d9313, 18, '7a35a0974b984037429eba3324f1fcabd56db300a3520294416f5345c0c0973f')]
ADDED = [(0x4d92d8, 0x4f367a, 0x875a8, 38436),
         (0x4d92ea, 0xa83328, 0x90be8, 668),
         (0x4d92fc, 0x4f2e1e, 0x90e88, 64)]
spec = importlib.util.spec_from_file_location('gs_static_reader', ROOT / 'tools/gs_network/verify_elf.py')
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)
Elf = module.Elf

class ChangedRead:
    def __init__(self, base, site):
        self.base, self.site = base, site
    def read(self, address, count):
        data = bytearray(self.base.read(address, count))
        if address <= self.site < address + count:
            data[self.site - address] ^= 1
        return bytes(data)

def verify(elf):
    contract = json.loads((EVIDENCE / 'contract.json').read_text())
    historical = []
    for rel, pin in HISTORICAL.items():
        data = (ROOT / 'docs/gs-foundation' / rel).read_bytes()
        if hashlib.sha256(data).hexdigest() != pin:
            raise ValueError('immutable historical source contract ' + rel)
        historical.append(json.loads(data))
    if contract['elfSha256'] != PIN or contract['fixedEntries'] != [33, 34, 37, 40]:
        raise ValueError('pinned ELF/four fixed entry contract')
    if len(contract['calls']) != 40 or len(contract['representedExtents']) != 40:
        raise ValueError('exact40 source calls and extents')
    if [(x['start'], x['endExclusive'], x['bytes'], x['sha256']) for x in contract['spans']] != SPANS:
        raise ValueError('exact753B fixed40 and18B next-call spans')
    added = [(x['site'], x['target'], x['thisOffset'], extent)
             for x, extent in zip(contract['calls'][37:], contract['representedExtents'][37:])]
    if added != ADDED:
        raise ValueError('three accepted source calls37-39')
    following = contract['nextCall']
    if (following['site'], following['target'], following['thisOffset']) != (0x4d930e, 0x92dba8, 0x90ec8):
        raise ValueError('next unconstructed member boundary')
    if contract['sameOwnerAt268'] is not True or contract['inventoryReductionFromComposition'] != 0 or contract['next90ec8Implemented'] is not False:
        raise ValueError('composition/source boundary metadata')
    for prior in [contract] + historical:
        if prior['elfSha256'] != PIN:
            raise ValueError('historical ELF pin')
        for span in prior['spans']:
            raw = elf.read(span['start'], span['endExclusive'] - span['start'])
            if len(raw) != span.get('bytes', span['endExclusive'] - span['start']) or hashlib.sha256(raw).hexdigest() != span['sha256'] or ('hex' in span and raw.hex() != span['hex']):
                raise ValueError('source span ' + hex(span['start']))
    for x in contract['calls'] + [following]:
        raw = elf.read(x['site'], 5)
        if raw.hex() != x['hex'] or raw[0] != 0xe8 or x['site'] + 5 + int.from_bytes(raw[1:], 'little', signed=True) != x['target']:
            raise ValueError('source call ' + hex(x['site']))
    for prior in historical:
        count = len(prior['calls'])
        if contract['calls'][:count] != prior['calls'] or contract['representedExtents'][:count] != prior['representedExtents'] or contract['calls'][count] != prior['nextCall']:
            raise ValueError('immutable historical first' + str(count) + ' facts')
        for witness in prior.get('witnesses', []):
            if elf.read(witness['site'], len(bytes.fromhex(witness['hex']))).hex() != witness['hex']:
                raise ValueError('retained historical witness')
    source = (ROOT / 'server/GS/PlayerConstructionPrefix/PlayerPrefixSourceFacts.cs').read_text()
    rows = [tuple(int(x, 0) for x in match) for match in re.findall(
        r'new\((\d+),(0x[0-9a-f]+),(0x[0-9a-f]+),(0x[0-9a-f]+),(\d+)\)', source)]
    if len(rows) != 40:
        raise ValueError('fixed40 source inventory')
    for index, (call, extent) in enumerate(zip(contract['calls'], contract['representedExtents'])):
        if rows[index] != (index, call['site'], call['target'], call['thisOffset'], extent):
            raise ValueError('actual source facts mapping ' + str(index))
    return contract

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf', required=True, type=Path)
    p.add_argument('--negative', action='store_true')
    a = p.parse_args()
    elf = Elf(a.elf)
    contract = verify(elf)
    if a.negative:
        sites = [x['site'] + 1 for x in contract['calls'] + [contract['nextCall']]]
        sites += [0x4d903a, 0x4d907c, 0x4d9287, 0x4d9299, 0x4d92ab,
                  0x4d92bd, 0x4d92cf, 0x4d92e1, 0x4d92f3, 0x4d9305]
        for site in sites:
            try:
                verify(ChangedRead(elf, site))
            except ValueError:
                continue
            raise ValueError('static mutation survived ' + hex(site))
        print('PASS:', len(sites), 'static negative cases; exact original ELF pinned')
    else:
        print('PASS: fixed40 span753B; immutable first33/34/37 contracts; same-self witness; next4d930e verified')

if __name__ == '__main__':
    main()
