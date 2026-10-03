#!/usr/bin/env python3
"""Read-only published-contract/pin and managed-observation checks. No original code execution."""
import argparse
import hashlib
import json
from pathlib import Path
import sys
sys.dont_write_bytecode = True


def require(value, message):
    if not value:
        raise ValueError(message)


def verify_dependencies(root, dependency_root):
    manifest = json.loads((root / 'docs/gs-foundation/ef8-managed-storage/evidence/source-manifest.json').read_text())
    for item in manifest['publishedDependencies']:
        p = dependency_root / item['path']
        require(hashlib.sha256(p.read_bytes()).hexdigest() == item['sha256'], 'dependency mismatch: ' + item['path'])
    contract = json.loads((dependency_root / 'docs/gs-foundation/ef8-allocation-contract/evidence/allocation-contract.json').read_text())
    catalog = json.loads((dependency_root / 'docs/gs-foundation/ef8-allocation-contract/evidence/successful-empty-paths.json').read_text())
    root_path = next(x['path'] for x in catalog['functions'] if x['entry'] == 0x58af20)
    instructions = {pc: (bytes_, text) for pc, bytes_, text in root_path}
    require(instructions[0x58afee][0] == '48c780a800000000000000', 'first late root store')
    require(instructions[0x58b000][0] == '48c780b000000000000000', 'second late root store')
    sites = [pc for pc, _, _ in root_path]
    require(sites.index(0x58afe2) < sites.index(0x58afee) < sites.index(0x58b000), 'temporary destructor before scalar stores')
    require(contract['heldState']['fullNpcPreservationProved'] is False, 'preservation boundary')
    require(manifest['representation']['nativeHooksExecuted'] is False, 'native runtime boundary')
    require(manifest['representation']['nativeAllocatorEquivalence'] is False, 'adaptation boundary')
    return contract, manifest


def verify_observations(contract, observation):
    require(observation['schemaVersion'] == 1, 'schema')
    require(observation['authority'] == 'NEW_MANAGED_MEMORY_ADAPTATION_OF_CONDITIONAL_LOCAL_EMPTY_CONSTRUCTOR', 'authority')
    events = observation['events']
    require(len(events) == 14, 'normal event count')
    allocated = {}; live = {}; cumulative = 0; peak = 0; requests = 0; released = 0
    for source, actual in zip(contract['lifetimeEvents'], events[:12], strict=True):
        allocation = source['action'] == 'allocate'
        require(actual['action'] == ('Allocate' if allocation else 'NormalTemporaryRelease'), 'event action')
        require(actual['bytes'] == source['requestedBytes'] and actual['site'] == source['sourceSite'], 'event size/site')
        role = source['phase'].removeprefix('destroy-')
        require(actual['role'].lower() == role, 'event role')
        require(actual['scalar'] is None, 'allocation scalar field')
        key = (role, source['resourceKind'])
        if allocation:
            requests += 1
            require(actual['ordinal'] == requests, 'distinct allocation ordinal')
            allocated[key] = requests; live[requests] = actual['bytes']; cumulative += actual['bytes']
        else:
            require(actual['ordinal'] == allocated[key] and actual['ordinal'] in live, 'release identity')
            del live[actual['ordinal']]; released += 1
        peak = max(peak, sum(live.values()))
    require((requests, cumulative, peak, sum(live.values()), released) == (8, 2264, 1696, 1132, 4), 'source-derived accounting')
    require(observation['counters'] == dict(AttemptedRequests=8, SuccessfulAllocations=8, CumulativeLogicalBytes=cumulative,
            PeakLiveLogicalBytes=peak, LiveLogicalBytes=sum(live.values()), ReleasedRegions=released), 'managed counters')
    for e, site, offset in zip(events[12:], [0x58afee, 0x58b000], [0xa8, 0xb0], strict=True):
        require(e == dict(action='RootScalarZero', role=None, ordinal=None, bytes=0, site=site, scalar=offset), 'late scalar event')
    require(observation['scalarUnknown'] == 176, 'unknown scalar count')
    require(observation['scalarKnownOffsets'] == list(range(0xa8, 0xb8)), 'scalar write set')
    require(len(observation['headers']) == 2, 'header count')
    for index, (source, h) in enumerate(zip(contract['layouts'], observation['headers'], strict=True)):
        require(h['elementWidth'] == source['elementWidth'], 'element width')
        require(h['headerEntry'] == [0x593632, 0x5939d6][index], 'actual copy header entry')
        require(h['mapBytes'] == source['mapRequestedBytes'] and h['nodeBytes'] == source['nodeRequestedBytes'], 'region sizes')
        require(h['mapOrdinal'] == [3, 7][index] and h['nodeOrdinal'] == [4, 8][index], 'held region identity')
        require(h['mapEntries'] == 8 and (h['current'], h['first'], h['last'], h['mapPosition']) ==
                (0, 0, source['nodeRequestedBytes'], 24), 'iterator relation')
        require(h['knownMapSlots'] == [3] and h['knownPayloadBytes'] == 0, 'unknown storage state')
    return dict(allocations=requests, normalReleases=released, cumulativeLogicalBytes=cumulative, peakLiveLogicalBytes=peak,
                retainedLogicalBytes=sum(live.values()), unwrittenScalarBytes=176)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--root', type=Path, default=Path(__file__).resolve().parents[2])
    p.add_argument('--dependency-root', type=Path)
    p.add_argument('--observations', type=Path)
    a = p.parse_args()
    contract, manifest = verify_dependencies(a.root, a.dependency_root or a.root)
    observation_path = a.observations or a.root / 'docs/gs-foundation/ef8-managed-storage/evidence/managed-observations.json'
    result = verify_observations(contract, json.loads(observation_path.read_text()))
    print(json.dumps({'publishedDependencies': len(manifest['publishedDependencies']), 'verified': result}, indent=2))

if __name__ == '__main__':
    main()
