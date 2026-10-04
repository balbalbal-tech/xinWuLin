#!/usr/bin/env python3
"""Read the pinned original ELF as data; preserve all prior prefix and accepted leaf witnesses."""
import argparse
import hashlib
import importlib.util
import json
from pathlib import Path
import re
import sys

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = ROOT / 'docs/gs-foundation/player-construction-prefix46/evidence'
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
HISTORICAL = {
    'player-construction-prefix/evidence/prefix-contract.json': '9591a7b3b01cdbb9fb47d0c027f32a6d257299219851a47a7f3ced041b3f57e1',
    'player-construction-prefix34/evidence/contract.json': 'f5865fd612bf2e459cb7f321ae607e90bb71ad3601442b6793cbceca40121e0a',
    'player-construction-prefix37/evidence/contract.json': 'fc5876206192e3837f0baddbc87b6a0fcd2f5fcb969bffec636439b63716fb30',
    'player-construction-prefix40/evidence/contract.json': 'ba2e3adb013f5505d55fc1c08b3e175f0d4a89c3ff1c7bc7101414dd0c09728a',
    'player-construction-prefix43/evidence/contract.json': 'de58b6739218aa36172ff39f1d45661da57ae5cd27bcb52f5806d96e39af2c8b',
}
LEAF = 'docs/gs-foundation/player-cohort-91048/evidence/contract.json'
LEAF_PIN = '09a2fda4d46017b86634bcc6086b5e926dbe2c4e9d0e1ba85edd7b0f7ff45e48'
SPANS = [(5083152, 5084013, 861, 'c93cf0f294e4db50d7775c144df6ea38da2d9d02666358ac520c9122b3f9f7a0'), (5083959, 5084013, 54, 'd14c3c7986f5735b9757885c1083ce2782f8b417a113863d8c7a44d732051509'), (5084013, 5084031, 18, '1ae84a25f3c77ada190331c6508f223fc869b962a6956833cf2b3ee76be49b8f')]
ADDED = [(5083972, 9971848, 593992, 24), (5083990, 11232990, 594016, 84), (5084008, 7985380, 594104, 8)]
NEXT = (0x4d937a,0xbcd1fc,0x910d0)
READER = 'tools/gs_network/verify_elf.py'
READER_PIN = 'd742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4'


def load_reader():
    if hashlib.sha256((ROOT / READER).read_bytes()).hexdigest() != READER_PIN:
        raise ValueError('accepted original static reader dependency')
    spec = importlib.util.spec_from_file_location('gs_static_reader46', ROOT / READER)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module.Elf

class ChangedRead:
    def __init__(self, base, site):
        self.base, self.site = base, site
    def read(self, address, count):
        data = bytearray(self.base.read(address, count))
        if address <= self.site < address + count:
            data[self.site - address] ^= 1
        return bytes(data)

def exact_span(elf, span):
    raw = elf.read(span['start'], span['endExclusive'] - span['start'])
    if (len(raw) != span.get('bytes', span['endExclusive'] - span['start'])
            or hashlib.sha256(raw).hexdigest() != span['sha256']
            or ('hex' in span and raw.hex() != span['hex'])):
        raise ValueError('source span ' + hex(span['start']))

def exact_call(elf, call):
    raw = elf.read(call['site'], 5)
    if raw.hex() != call['hex'] or raw[0] != 0xe8 or call['site'] + 5 + int.from_bytes(raw[1:], 'little', signed=True) != call['target']:
        raise ValueError('source call ' + hex(call['site']))

def verify(elf):
    contract = json.loads((EVIDENCE / 'contract.json').read_text())
    historical = []
    for rel, pin in HISTORICAL.items():
        data = (ROOT / 'docs/gs-foundation' / rel).read_bytes()
        if hashlib.sha256(data).hexdigest() != pin:
            raise ValueError('immutable historical source contract ' + rel)
        historical.append(json.loads(data))
    raw_leaf = (ROOT / LEAF).read_bytes()
    if hashlib.sha256(raw_leaf).hexdigest() != LEAF_PIN:
        raise ValueError('exact accepted standalone fresh-leaf contract')
    leaf = json.loads(raw_leaf)
    if contract['elfSha256'] != PIN or contract['fixedEntries'] != [33, 34, 37, 40, 43, 46]:
        raise ValueError('pinned ELF/six fixed entry contract')
    if len(contract['calls']) != 46 or len(contract['representedExtents']) != 46:
        raise ValueError('exact46 source calls and extents')
    if [(x['start'], x['endExclusive'], x['bytes'], x['sha256']) for x in contract['spans']] != SPANS:
        raise ValueError('exact861B fixed46,54B added,18B next-call spans')
    added = [(x['site'], x['target'], x['thisOffset'], extent)
             for x, extent in zip(contract['calls'][43:], contract['representedExtents'][43:])]
    if added != ADDED or [(x['site'],x['target'],x['thisOffset']) for x in contract['calls'][43:]] != [tuple(x) for x in leaf['sourceCalls']]:
        raise ValueError('three accepted source calls43-45')
    following = contract['nextCall']
    if (following['site'], following['target'], following['thisOffset']) != NEXT:
        raise ValueError('next unconstructed member boundary')
    if (contract['sameOwnerAt268'] is not True or contract['inventoryReductionFromComposition'] != 0
            or contract['independentlyUnresolvedMembers'] != 15 or contract['next910d0Implemented'] is not False):
        raise ValueError('composition/source boundary metadata')
    if contract['acceptedLeafContract'] != {'path': LEAF, 'sha256': LEAF_PIN}:
        raise ValueError('accepted fresh-only leaf dependency')
    for prior in [contract] + historical:
        if prior['elfSha256'] != PIN:
            raise ValueError('historical ELF pin')
        for span in prior['spans']:
            exact_span(elf, span)
    for call in contract['calls'] + [following]:
        exact_call(elf, call)
    for call, extent in zip(contract['calls'][43:], contract['representedExtents'][43:]):
        expected = bytes.fromhex('488b45e84805') + call['thisOffset'].to_bytes(4, 'little') + bytes.fromhex('4889c7')
        if elf.read(call['site'] - 13, 13) != expected:
            raise ValueError('exact actual member receiver ' + hex(call['site']))
    for prior in historical:
        count = len(prior['calls'])
        if (contract['calls'][:count] != prior['calls']
                or contract['representedExtents'][:count] != prior['representedExtents']
                or contract['calls'][count] != prior['nextCall']):
            raise ValueError('immutable historical first' + str(count) + ' facts')
        for witness in prior.get('witnesses', []):
            if elf.read(witness['site'], len(bytes.fromhex(witness['hex']))).hex() != witness['hex']:
                raise ValueError('retained historical witness')
    # Recheck the exact accepted fresh constructor/cleanup functions and caller witnesses.
    # This does not broaden those proofs into native EH or populated cleanup support.
    if leaf['elfSha256'] != PIN or leaf['independentUnresolvedAfterAcceptance'] != 15:
        raise ValueError('accepted fresh-only leaf boundary')
    for span in leaf['functions'] + leaf['callerSpans']:
        exact_span(elf, span)
    for key in ('sourceCalls', 'normalParentCleanupCalls', 'constructorEhCalls'):
        for site,target,offset in leaf[key]:
            raw=elf.read(site,5)
            if raw[0]!=0xe8 or site+5+int.from_bytes(raw[1:],'little',signed=True)!=target:
                raise ValueError('accepted leaf caller '+hex(site))
            expected=bytes.fromhex('488b45e84805')+offset.to_bytes(4,'little')+bytes.fromhex('4889c7')
            if elf.read(site-13,13)!=expected:
                raise ValueError('accepted leaf receiver '+hex(site))
    if [(x['entry'], x['playerOffset'], x['representedExtent']) for x in leaf['members']] != [(t, o, e) for _, t, o, e in ADDED]:
        raise ValueError('accepted fresh-leaf represented extents')
    source = (ROOT / 'server/GS/PlayerConstructionPrefix/PlayerPrefixSourceFacts.cs').read_text()
    rows = [tuple(int(x, 0) for x in match) for match in re.findall(
        r'new\((\d+),(0x[0-9a-f]+),(0x[0-9a-f]+),(0x[0-9a-f]+),(\d+)\)', source)]
    if len(rows) != 46:
        raise ValueError('fixed46 source inventory')
    for index, (call, extent) in enumerate(zip(contract['calls'], contract['representedExtents'])):
        if rows[index] != (index, call['site'], call['target'], call['thisOffset'], extent):
            raise ValueError('actual source facts mapping ' + str(index))
    return contract, leaf

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf', required=True, type=Path)
    p.add_argument('--negative', action='store_true')
    a = p.parse_args()
    elf = load_reader()(a.elf)
    contract, leaf = verify(elf)
    if a.negative:
        sites = [x['site'] + 1 for x in contract['calls'] + [contract['nextCall']]]
        sites += [0x4d903a, 0x4d907c, 0x4d9287, 0x4d9299, 0x4d92ab,
                  0x4d92bd, 0x4d92cf, 0x4d92e1, 0x4d92f3, 0x4d9305,
                  0x4d9317, 0x4d9329, 0x4d933b, 0x4d934d, 0x4d935f, 0x4d9371]
        sites += [span['start'] for span in leaf['functions']]
        if len(sites) != len(set(sites)):
            raise ValueError('distinct finite static mutation sites')
        for site in sites:
            try:
                verify(ChangedRead(elf, site))
            except ValueError:
                continue
            raise ValueError('static mutation survived ' + hex(site))
        print('PASS:', len(sites), 'static negative cases; exact original ELF pinned')
    else:
        print('PASS: fixed46 span861B; added54B; immutable first33/34/37/40/43 and fresh-leaf witnesses; next4d937a verified; independent gaps15; composition reduction0')

if __name__ == '__main__':
    main()
