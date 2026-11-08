"""Read fixed tracked inputs and classify configuration scope, not runtime travel."""
import base64
import collections
import gzip
import hashlib
import json
from pathlib import Path
import subprocess
import sys

BASE = 'b40e2c87871573553ad2340f415fc12a3b67d7a2'
HERE = Path(__file__).resolve().parent

def scope_reason(row, configured, candidates):
    if row['sourceMapType'] != 1 or (row['destinationMapType'] if row['destinationMapType'] is not None else 1) != 1:
        return 'instance_type_unsupported'
    if row['destinationMapId'] is None:
        return 'destination_missing'
    if row['clientMapId'] not in configured or row['destinationMapId'] not in configured:
        return 'map_not_in_directory'
    if row['clientMapId'] not in candidates:
        return 'source_outside_navigation_candidate_set'
    if row['destinationMapId'] not in candidates:
        return 'target_outside_navigation_candidate_set'
    return 'candidate_pair_only_navigation_contact_unverified'

def run(repo):
    manifest = json.loads((HERE / 'inputs.json').read_text())
    checks, raw = {}, {}
    for p, digest in manifest.items():
        value = subprocess.check_output(['git', '-C', repo, 'show', BASE + ':' + p])
        raw[p] = value
        checks['identity:' + p] = hashlib.sha256(value).hexdigest() == digest
    def contains(p, needle):
        checks['source:' + needle] = needle in raw[p].decode('utf-8-sig')
    for p in ['client.bat', 'server.bat']:
        contains(p, '-All31Combat -All31SourceMotion -ManualLevel -CharacterDirectory')
    contains('scripts/Start-ConfiguredWorld.ps1', "if ($ManualLevel -and $StartMap -eq 0) { $StartMap = 25 }")
    contains('scripts/Start-ConfiguredWorld.ps1', "'config/configured-world/maps.NEW168-170.v1.json'")
    contains('server-business/Online/New_ConfiguredWorldEntry.cs', 'includeNewWorldGuides:true')
    contains('server-business/Online/New_ConfiguredWorldEntry.cs', 'all.WithPlayableRestriction(availability.Where(p=>p.Value is null)')
    contains('server-business/Online/New_ConfiguredWorldTravel.cs', 'foreach(var source in catalog.PlayableMaps)')
    contains('server-business/Online/New_ConfiguredWorldTravel.cs', '!catalog.ContainsSegment(current.ClientMapId,current.X,current.Z,portal.X,portal.Z)')
    contains('server-business/Online/New_ConfiguredAll31WorldSave.cs', 'SequenceEqual(All31Registry.AllowedMaps)')
    contains('client/Business/New_ConfiguredWorldMain.cs', 'configuration.Maps.Select(m=>new WorldMapCatalogMap')
    contains('client/UI/WorldMapCatalog.cs', 'if(mapId==fromMapId&&!route.Available)continue;')
    contains('shared/New_ConfiguredWorldNavigationUse.cs', 'map is 168 or 170')
    maps = json.loads(raw['config/configured-world/maps.NEW168-170.v1.json'])
    packed = json.loads(raw['config/new-configured-world/population.packed.v1.json'])
    compressed = base64.b64decode(packed['data'])
    decoded = gzip.decompress(compressed)
    checks['population_compressed_identity'] = len(compressed) == packed['compressedBytes'] and hashlib.sha256(compressed).hexdigest() == packed['compressedSha256']
    checks['population_decoded_identity'] = len(decoded) == packed['decodedBytes'] and hashlib.sha256(decoded).hexdigest() == packed['decodedSha256']
    pop = json.loads(decoded)
    rows = maps['maps']
    configured = {r['clientMapId'] for r in rows}
    native = {r['clientMapId'] for r in rows if r['availability'] == 'NativeNavigationAvailable'}
    road = {r['clientMapId'] for r in rows if r.get('experimentalNavigation') and r['clientMapId'] in (168, 170)}
    candidates = native | road
    portals = [e for e in pop['entities'] if e['role'] == 'Portal']
    records = [dict(source_id=e['sourceId'], source_map=e['clientMapId'], target_map=e['destinationMapId'], name=e['name'], scope_class=scope_reason(e, configured, candidates)) for e in portals]
    checks['baseline_counts'] = (len(rows), len(native), len(road), len(portals)) == (189, 29, 2, 295)
    checks['source_identity_not_original_gs'] = maps['originalGsPairingRecovered'] is False
    checks['coverage_not_original_verified'] = all(c['evidenceStatus'] == 'RetainedClientRowsNotOriginalVerified' for c in pop['coverage'])
    # Pure classification controls, never gameplay admission or a simulated Host.
    fixture = dict(sourceMapType=1, destinationMapType=1, clientMapId=25, destinationMapId=8)
    checks['fixture_candidate_pair'] = scope_reason(fixture, configured, candidates) == 'candidate_pair_only_navigation_contact_unverified'
    checks['fixture_missing_target'] = scope_reason(dict(fixture, destinationMapId=None), configured, candidates) == 'destination_missing'
    checks['fixture_unsupported_target'] = scope_reason(dict(fixture, destinationMapId=46), configured, candidates) == 'target_outside_navigation_candidate_set'
    checks['fixture_instance_gate'] = scope_reason(dict(fixture, destinationMapType=2), configured, candidates) == 'instance_type_unsupported'
    checks['fixture_unknown_map'] = scope_reason(dict(fixture, destinationMapId=9999), configured, candidates) == 'map_not_in_directory'
    output = dict(kind='static_configuration_scope_not_runtime_reachability', source_commit=BASE, passed=all(checks.values()), checks=checks,
        counts=dict(directory=len(rows), native_candidates=len(native), road_candidates=len(road), outside_candidates=len(configured-candidates), retained_portals=len(portals), source_in_candidates=sum(e['clientMapId'] in candidates for e in portals), both_in_candidates=sum(e['clientMapId'] in candidates and e['destinationMapId'] in candidates for e in portals)),
        candidate_map_ids=sorted(candidates), portal_scope_counts=dict(collections.Counter(r['scope_class'] for r in records)), retained_portal_scope=records)
    print(json.dumps(output, ensure_ascii=False, indent=2))
    return 0 if output['passed'] else 1

if __name__ == '__main__':
    sys.exit(run(sys.argv[1]))
