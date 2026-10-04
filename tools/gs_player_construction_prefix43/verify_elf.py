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
EVIDENCE = ROOT / 'docs/gs-foundation/player-construction-prefix43/evidence'
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
HISTORICAL = {
    'player-construction-prefix/evidence/prefix-contract.json': '9591a7b3b01cdbb9fb47d0c027f32a6d257299219851a47a7f3ced041b3f57e1',
    'player-construction-prefix34/evidence/contract.json': 'f5865fd612bf2e459cb7f321ae607e90bb71ad3601442b6793cbceca40121e0a',
    'player-construction-prefix37/evidence/contract.json': 'fc5876206192e3837f0baddbc87b6a0fcd2f5fcb969bffec636439b63716fb30',
    'player-construction-prefix40/evidence/contract.json': 'ba2e3adb013f5505d55fc1c08b3e175f0d4a89c3ff1c7bc7101414dd0c09728a',
}
LEAF = 'docs/gs-foundation/player-cohort-90ec8/evidence/contract.json'
LEAF_PIN = 'aa7adcc08ec602eb49af1637feb207edeeea1972293ae38333ecd4bb62f046d1'
SPANS = [(0x4d9010, 0x4d9337, 807, 'b888f81b9af4765500404c0117244216e40834bf22f37ef41c6d9acac3bf524a'),
         (0x4d9301, 0x4d9337, 54, '42abb10117fb86012f8ec7849d246ee78aa22693bcd0cd99b9d75b0228677bdf'),
         (0x4d9337, 0x4d9349, 18, '68f40dde59ddc7adaf25135e2eecc0ae3390676828021a6d1399bbec27f3fd51')]
ADDED = [(0x4d930e, 0x92dba8, 0x90ec8, 244),
         (0x4d9320, 0x4f2b8a, 0x90fc8, 16),
         (0x4d9332, 0x93c30c, 0x91008, 56)]
NEXT = (0x4d9344, 0x982888, 0x91048)
READER = 'tools/gs_network/verify_elf.py'
READER_PIN = 'd742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4'


def load_reader():
    if hashlib.sha256((ROOT / READER).read_bytes()).hexdigest() != READER_PIN:
        raise ValueError('accepted original static reader dependency')
    spec = importlib.util.spec_from_file_location('gs_static_reader43', ROOT / READER)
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
    if contract['elfSha256'] != PIN or contract['fixedEntries'] != [33, 34, 37, 40, 43]:
        raise ValueError('pinned ELF/five fixed entry contract')
    if len(contract['calls']) != 43 or len(contract['representedExtents']) != 43:
        raise ValueError('exact43 source calls and extents')
    if [(x['start'], x['endExclusive'], x['bytes'], x['sha256']) for x in contract['spans']] != SPANS:
        raise ValueError('exact807B fixed43,54B added,18B next-call spans')
    added = [(x['site'], x['target'], x['thisOffset'], extent)
             for x, extent in zip(contract['calls'][40:], contract['representedExtents'][40:])]
    if added != ADDED or contract['calls'][40:] != leaf['sourceCalls']:
        raise ValueError('three accepted source calls40-42')
    following = contract['nextCall']
    if (following['site'], following['target'], following['thisOffset']) != NEXT:
        raise ValueError('next unconstructed member boundary')
    if (contract['sameOwnerAt268'] is not True or contract['inventoryReductionFromComposition'] != 0
            or contract['independentlyUnresolvedMembers'] != 18 or contract['next91048Implemented'] is not False):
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
    for call, extent in zip(contract['calls'][40:], contract['representedExtents'][40:]):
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
    if leaf['elfSha256'] != PIN or leaf['independentUnresolvedAfterAcceptance'] != 18:
        raise ValueError('accepted fresh-only leaf boundary')
    for span in leaf['functions'] + leaf['callerSpans']:
        exact_span(elf, span)
    for key in ('sourceCalls', 'normalParentCleanupCalls', 'constructorEhCalls', 'internalCalls'):
        for call in leaf[key]:
            exact_call(elf, call)
    if [(x['entry'], x['playerOffset'], x['representedExtent']) for x in leaf['members']] != [(t, o, e) for _, t, o, e in ADDED]:
        raise ValueError('accepted fresh-leaf represented extents')
    source = (ROOT / 'server/GS/PlayerConstructionPrefix/PlayerPrefixSourceFacts.cs').read_text()
    rows = [tuple(int(x, 0) for x in match) for match in re.findall(
        r'new\((\d+),(0x[0-9a-f]+),(0x[0-9a-f]+),(0x[0-9a-f]+),(\d+)\)', source)]
    if len(rows) != 43:
        raise ValueError('fixed43 source inventory')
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
                  0x4d9317, 0x4d9329, 0x4d933b]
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
        print('PASS: fixed43 span807B; added54B; immutable first33/34/37/40 and fresh-leaf witnesses; next4d9344 verified; independent gaps18; composition reduction0')

if __name__ == '__main__':
    main()
