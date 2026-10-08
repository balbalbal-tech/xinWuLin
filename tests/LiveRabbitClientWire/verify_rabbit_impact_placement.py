#!/usr/bin/env python3
"""Read-only source/byte checks for NEW rabbit placement. No engine/parity claim."""
from pathlib import Path
import hashlib, json, math, re, sys

root = Path(__file__).resolve().parents[2]
checks = []
def check(condition, name):
    if not condition:
        raise AssertionError(name)
    checks.append(name)
def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

placement_path = root / 'client/SkillVisual/Presentation/luohan-rabbit-impact-placement-v1.json'
placement = json.loads(placement_path.read_text())
source = (root / 'client/SkillVisual/LuohanImpactPlacement.cs').read_text()
profile_path = root / 'client/SkillVisual/Source/luohan-unity.json'
profile = json.loads(profile_path.read_text())
provenance = json.loads((profile_path.parent / 'provenance.json').read_text())
expected_hash = re.search(r'RabbitConfigSha256 = "([0-9a-f]{64})"', source).group(1)
check(sha(placement_path) == expected_hash, 'new_configuration_matches_runtime_byte_pin')
check(placement['Id'] == 'new-monster10025-hit-anchor-v1' and placement['Socket'] == '$hit/0', 'separate_new_rabbit_identity')
check(placement['Model'] == 'res://assets/characters/monster_10025.gltf', 'rabbit_only_model')
for name, expected in provenance['derived'].items():
    check(sha(profile_path.parent / name) == expected, 'retained_original_derived_' + name)
first = profile['Particles'][1]['Position']
reflected = [first[0], first[1], -first[2]]
offset = placement['RootTranslation']
check(all(abs(a + b) < 1e-12 for a, b in zip(reflected, offset)), 'translation_is_negative_first_reflected_emitter')
check(profile['Particles'][2]['Position'] == first, 'first_original_pair_coincides')
check(profile['Particles'][0]['Capacity'] == 0, 'zero_capacity_root_not_mistaken_for_visible_emitter')
check([l['Delay'] for l in profile['Particles'][1:]] == [0, 0, .2, .4], 'original_burst_schedule')
bounds = [(min(v[i] for v in profile['MeshVertices']), max(v[i] for v in profile['MeshVertices'])) for i in range(3)]
check(all(abs(a + b) < 1e-7 for a, b in bounds), 'original_mesh_aabb_center_is_origin')
gltf_path = root / 'client/assets/characters/monster_10025.gltf'
check(sha(gltf_path) == '36a4fb4549ffee5ca39a829c7b0b1de9e350b861a91230113dbe9ee714eb9f13', 'original_rabbit_gltf_byte_identity')
nodes = json.loads(gltf_path.read_text())['nodes']
parent = next(n for n in nodes if n.get('name') == '$hit')
socket = next(nodes[i] for i in parent['children'] if nodes[i].get('name') == '0')
check(socket['translation'] == [0, .0076, -.0255] and socket['scale'] == [1, 1, 1], 'retained_socket_local_position_and_scale')
check(parent['translation'] == [0, 0, 0] and parent['scale'] == [1, 1, 1], 'retained_hit_parent_at_actor_origin')
for token in ['target.IsAncestorOf(socket)', 'socket.GlobalBasis.Orthonormalized()', 'socket.GlobalBasis.Determinant()',
              'rabbitParent.GlobalBasis.Y.DistanceTo(RabbitProjectionUp)', 'socket.Position.DistanceTo(RabbitSocketLocal)']:
    check(token in source, 'actual_chain_guard_' + token)
baseline = root.parent / 'candidate-ordinary-combat-20261008'
for name in (root / 'ORIGINAL_EFFECT_BYTE_PROTECTED_PATHS.txt').read_text().splitlines():
    check((root / name).read_bytes() == (baseline / name).read_bytes(), 'frozen_original_effect_unchanged_' + name)
later = []
for layer in profile['Particles'][1:]:
    p = layer['Position']; delta = [p[0] + offset[0], p[1] + offset[1], -p[2] + offset[2]]
    later.append({'layer': layer['Id'], 'relativeToSocket': delta, 'distance': math.sqrt(sum(x*x for x in delta))})
check(max(row['distance'] for row in later) < .344, 'preserved_later_bursts_have_documented_bounded_displacement')
report = {'success': True, 'checks': checks, 'count': len(checks), 'configurationSha256': sha(placement_path),
          'laterBurstPositions': later, 'scope': 'Source, derivation and byte checks only; no C# build, renderer, gameplay or native Unity execution.'}
if len(sys.argv) > 1:
    destination = Path(sys.argv[1]); destination.parent.mkdir(parents=True, exist_ok=True)
    destination.write_text(json.dumps(report, indent=2) + '\n')
print(json.dumps({'success': True, 'count': len(checks), 'configurationSha256': sha(placement_path)}))
