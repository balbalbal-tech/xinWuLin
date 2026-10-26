#!/usr/bin/env python3
"""Read-only review of a completed, local Map168 acceptance run; no engine/network.

Usage: python -B independent_review.py WORKSPACE RUN_DIRECTORY
Reads only named evidence and two public save JSON documents, never the token.
The resulting JSON contains no save contents, inventory, account or credential.
"""
import collections
import hashlib
import itertools
import json
import math
import os
from pathlib import Path
import subprocess
import sys


def main():
    root = Path(sys.argv[1]).absolute()
    run = Path(sys.argv[2]).absolute()
    task = root / 'map168-runtime-acceptance-20261026'
    errors = []

    def need(value, label):
        if not value:
            errors.append(label)

    def read(path):
        path = Path(path)
        if '..' in path.parts:
            raise ValueError('parent_path_component_not_allowed')
        path.relative_to(root)
        path.resolve().relative_to(root.resolve())
        for item in [path, *path.parents]:
            if item == root:
                break
            if item.is_symlink():
                raise ValueError('symlink_not_allowed:' + str(item.relative_to(root)))
        if path.stat().st_size > 64 * 1024 * 1024:
            raise ValueError('input_budget_exceeded')
        return path.read_bytes()

    def sha(path):
        return hashlib.sha256(read(path)).hexdigest()

    def load(path):
        return json.loads(read(path))

    plan = load(task / 'qa/plan.json')
    probe = load(run / 'pointer-result.json')
    process = load(run / 'process-result.json')
    audit = load(run / 'navigation-audit.json')
    audit_dll = task / 'pure/bin/Release/net8.0/Map168Acceptance.dll'
    need(sha(audit_dll) == 'ca89f0c1973f1f85411fbb21852e962a0c727c33530057571b15f7aa651082ed', 'frozen_audit_binary')
    if errors:
        raise ValueError('frozen_audit_binary_mismatch')
    # Pinned, locally built geometry auditor; fixed-size input and output records,
    # errors limited to 1,000 by Program.cs; no engine, sockets or package restore.
    replay = subprocess.run([str(root / 'recovery-20261024/sdk/dotnet'), str(audit_dll), str(root),
                             'audit', str(run / 'pointer-result.json'), str(run / 'wire.jsonl')],
                            capture_output=True, timeout=60,
                            env={**os.environ, 'DOTNET_ROOT': str(root / 'recovery-20261024/sdk')})
    need(len(replay.stdout) + len(replay.stderr) <= 1048576, 'audit_output_budget')
    replay_audit = json.loads(replay.stdout)
    need(replay.returncode == 0 and replay_audit == audit, 'independent_navigation_replay')
    wire = [json.loads(line) for line in read(run / 'wire.jsonl').splitlines()]
    checks = probe['checks']
    need(process['status'] == 'PASS' and process['engineExit'] == 0 and
         process['navigationAuditExit'] == 0 and process['allOwnedProcessesStopped'], 'process_receipt')
    need(probe['status'] == 'PASS_PENDING_OFFLINE_NAVIGATION_AUDIT' and
         len(checks) > 1000 and all(c['passed'] for c in checks), 'probe_checks')
    need(probe['maps'] == [25, 168, 25], 'actual_map_sequence')
    need(probe['planSha256'] == sha(task / 'qa/plan.json'), 'plan_binding')
    need(audit['status'] == 'PASS' and audit['errorCount'] == 0 and
         audit['serverStrictRoadCheck'] and not audit['navigationRulesRelaxed'], 'navigation_audit')
    need(not probe['gpuPixelsVerified'] and not process['gpuPixelsVerified'] and
         not probe['productLogicOrStateModifiedByProbe'], 'honest_scope')
    for name in ['engine.log', 'host.log', 'observer.log']:
        lines = read(run / name).decode().splitlines()
        need(not any(line.startswith(('ERROR:', 'SCRIPT ERROR:', 'Traceback (')) for line in lines), 'no_errors:' + name)
    positions = [row for row in wire if row['direction'] == 's2c' and row['opcode'] in (63001, 63003)]
    moves = [row for row in wire if row['direction'] == 'c2s' and row['opcode'] == 63002]
    travels = [row for row in wire if row['direction'] == 'c2s' and row['opcode'] == 63004]
    rejects = [row for row in wire if row['direction'] == 's2c' and row['opcode'] == 63005]
    need([row['payload']['portalKey'] for row in travels] == ['NEW-guide:25:168', 'NEW-guide:168:25'], 'ordinary_guide_travel_wire')
    need(len(moves) == 33 and len(rejects) == 1 and rejects[0]['payload']['code'] == 'configured_world_no_path', 'move_reject_counts')
    need(len(probe['clicks']) == 32 and probe['crossMapOldPointerEventsInjected'] == 4, 'normal_ground_and_retired_pointer_counts')
    for row in wire:
        if row['opcode'] == 63000:
            need(row['payload'].get('accessToken') == '[REDACTED]', 'join_token_redacted')
    entries = []
    for row in positions:
        pos = row['payload']['position']
        if not entries or pos['mapEpoch'] != entries[-1]['position']['mapEpoch']:
            entries.append({'wireSeq': row['seq'], 'position': pos})
    need([entry['position']['mapEpoch'] for entry in entries] == [2, 3, 4], 'epochs')
    need([entry['position']['clientMapId'] for entry in entries] == [25, 168, 25], 'authority_map_sequence')
    entry = entries[1]['position']
    need(entry['x'] == plan['map168']['spawn']['x'] and entry['z'] == plan['map168']['spawn']['z'], 'exact_double_168_entry')
    rejection = rejects[0]
    previous = [row for row in positions if row['seq'] < rejection['seq']][-1]
    following = [row for row in positions if row['seq'] > rejection['seq']][0]
    need(previous['payload']['position'] == following['payload']['position'], 'boundary_no_pose_or_revision_change')
    need(rejection['payload']['revision'] == previous['payload']['position']['revision'], 'boundary_reject_revision')
    rapid = [click for click in probe['clicks'] if click['name'].startswith('rapid_')]
    after_rapid = next(click for click in probe['clicks'] if click['name'] == 'reset_anchor_after_rapid')
    rapid_moves = [row for row in moves if rapid[0]['wireBefore'] < row['seq'] <= after_rapid['wireBefore']]
    need(len(rapid_moves) == 2, 'three_clicks_only_first_and_last_transmitted')
    for click, row in zip([rapid[0], rapid[-1]], rapid_moves):
        need(math.hypot(row['payload']['targetX'] - click['target']['x'], row['payload']['targetZ'] - click['target']['z']) < .002, 'rapid_first_last_targets')
    observations = probe['mouseCoordinateObservations']
    dispatched = [o for o in observations if 'dispatchWorldError' in o]
    need(len(dispatched) == 32 and len(observations) == 36, 'normal_input_dispatch_evidence')
    need(max(o['dispatchWorldError'] for o in dispatched) < .002 and max(o['errorPixels'] for o in observations) < .01, 'normal_input_dispatch_precision')
    segments = []
    for key, values in itertools.groupby(probe['samples'], lambda s: (s['mapId'], s['heroInstanceId'])):
        samples = list(values)
        need(all(b['frame'] == a['frame'] + 1 for a, b in zip(samples, samples[1:])), 'each_render_frame_recorded')
        segments.append({'mapId': key[0], 'frames': [samples[0]['frame'], samples[-1]['frame']], 'sampleCount': len(samples)})
    road_positions = [row['payload']['position'] for row in positions if row['payload']['position']['clientMapId'] == 168]
    road_samples = [s for s in probe['samples'] if s['mapId'] == 168]
    intermediate = [s for s in road_samples if min(math.hypot(s['hero'][0] - p['x'], -s['hero'][2] - p['z']) for p in road_positions) > 1e-4]
    need(len(intermediate) > 100, 'smooth_presentation_not_only_authority_snapshots')
    need(probe['sourceRendering168'] == {'draws': 6094, 'textures': 98, 'allPinnedSourceDrawNamesMatched': True, 'gpuPixelsVerified': False}, 'source_rendering')
    native = plan['nativeMaps']
    need(len(native) == 29 and all(n['originalNativeNavigation'] and n['entryEqual'] for n in native), 'native29_preservation')
    for item in native:
        relative = Path('assets/maps') / item['resourceName'] / 'navigation.json.gz'
        need(sha(task / 'project' / relative) == item['navigationSha256'], 'native_navigation_asset:' + str(item['clientMapId']))
    source_map = task / 'project/assets/maps/10168_yanzhixiaozhu'
    for filename, field in [('map.json', 'mapSha256'), ('ground.json.gz', 'groundSha256'), ('rendering.json.gz', 'renderingSha256')]:
        need(sha(source_map / filename) == plan['render168'][field], 'source_map_hash:' + filename)
    texture_meta = load(source_map / 'map.json')['textures']
    for texture in texture_meta.values():
        need(texture['path'].startswith('res://assets/maps/textures/'), 'texture_path_scope')
        need(sha(task / 'project' / texture['path'][6:]) == texture['sha256'], 'source_texture_hash')
    need(sha(source_map / 'NEW-navigation168.json') == plan['candidateSha256'], 'road_hash')
    need(sha(task / 'config/configured-world/maps.NEW168.v1.json') == plan['configSha256'], 'isolated_config_hash')
    # Named public JSON only: never open, hash, copy or publish the access token.
    marker = load(run / 'isolated-save/new-configured-world.profile.json')
    character = load(run / 'isolated-save/new-configured-world.character.json')
    need(marker['profile'] == character['profile'] == 'new-configured-world-v1' and
         marker['catalogSha256'] == character['catalogSha256'] == plan['configSha256'], 'fresh_save_profile_config_binding')
    need(character['position'] == positions[-1]['payload']['position'], 'fresh_save_final_public_position')
    result = {
        'status': 'PASS' if not errors else 'FAIL', 'run': str(run.relative_to(root)),
        'runtimeScope': 'headless Godot 25 -> 168 -> 25; normal injected mouse events, TCP authority, public scene nodes',
        'checksPassed': sum(c['passed'] for c in checks), 'checksTotal': len(checks),
        'distinctCheckNames': len({c['name'] for c in checks}),
        'authorityEntries': entries, 'groundClicks': len(probe['clicks']), 'ordinaryMoveRequests': len(moves),
        'guideTravelRequests': len(travels), 'retiredWorldMouseEvents': probe['crossMapOldPointerEventsInjected'],
        'normalMousePressDispatches': len(observations), 'maximumDispatchWorldError': max(o['dispatchWorldError'] for o in dispatched),
        'maximumViewportPixelError': max(o['errorPixels'] for o in observations),
        'boundaryReject': {'requestSeq': rejection['seq']-1, 'rejectSeq': rejection['seq'], 'stateSeq': following['seq'],
                           'code': rejection['payload']['code'], 'poseAndRevisionUnchanged': previous['payload']['position'] == following['payload']['position']},
        'rapidWireSequences': [row['seq'] for row in rapid_moves],
        'renderFrameRuns': segments, 'roadFramesFartherThan1eMinus4FromAnyAuthoritySnapshot': len(intermediate),
        'snapshotDistanceThreshold': 0.0001, 'navigationAudit': audit,
        'independentNavigationReplayExit': replay.returncode, 'independentNavigationReplayMatchesRecorded': replay_audit == audit,
        'sourceDraws': 6094, 'decodedDistinctTextureResources': 98, 'textureFilesHashVerified': len(texture_meta),
        'nativeNavigationAssetsUnchanged': len(native), 'isolatedSaveProfileConfigVerified': True,
        'saveContentsPublished': False, 'tokenOpened': False, 'gpuPixelsVerified': False, 'physicalMouseHardwareVerified': False,
        'allOwnedProcessesStopped': process['allOwnedProcessesStopped'],
        'evidence': [{'sourcePath': str((run / name).relative_to(root)), 'sha256': sha(run / name)} for name in
                     ['pointer-result.json', 'wire.jsonl', 'navigation-audit.json', 'process-result.json', 'engine.log', 'host.log', 'observer.log']],
        'errors': errors}
    print(json.dumps(result, indent=2, ensure_ascii=False))
    return bool(errors)


if __name__ == '__main__':
    raise SystemExit(main())
