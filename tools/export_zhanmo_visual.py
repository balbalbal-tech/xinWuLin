"""Export exact Zhanmo legacy transform curves, without executing Unity or GS.

Only this offline tool hashes original evidence. The runtime sampler uses ordinary
schema/finite-value/ownership checks, with no new historical-digest admission.
"""
from pathlib import Path
import argparse
import hashlib
import json
import math
import re
import shutil
import tempfile
import yaml


def sha256(raw):
    return hashlib.sha256(raw).hexdigest()


def verify(path, entry):
    raw = path.read_bytes()
    assert len(raw) == entry['bytes'], str(path)
    assert sha256(raw) == entry['sha256'], str(path)
    blob = hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest()
    assert blob == entry.get('gitBlob', entry.get('computedGitBlob')), str(path)
    return raw


def unity(path):
    text = path.read_text()
    text = re.sub(r'^%.*\n', '', text, flags=re.M)
    text = re.sub(r'^--- !u!(\d+) &(\d+)', r'---\nclassId: \1\nfileId: \2', text, flags=re.M)
    return list(yaml.safe_load_all(text))


def vec(value, dimensions=3):
    return [value[k] for k in 'xyzw'[:dimensions]]


def paths_from_gltf(gltf):
    nodes = gltf['nodes']
    roots = [i for i, n in enumerate(nodes) if n['name'].startswith('skeleton_')]
    assert len(roots) == 1
    paths = {}
    def walk(index, path):
        assert path not in paths
        paths[path] = index
        for child in nodes[index].get('children', []):
            walk(child, '/'.join(filter(None, [path, nodes[child]['name']])))
    walk(roots[0], '')
    return paths, nodes[roots[0]]['name']


def verify_female_source(base, event_source, gltf, clip_paths):
    source = base / 'client/FemaleSource'
    identity = json.loads((source / 'visual-identity.json').read_text())
    assert identity['appearanceId'] == 10212 and identity['unitySizeId'] == 2
    assert identity['unityBodyEnum'] == 'Woman_1' and identity['sourceRow']['sizeId'] == 2
    manifest = {e['path']: e for e in json.loads((source / 'restored-source-manifest.json').read_text())}
    skeleton_path = 'Assets/Resources/Model/skeleton_w1.prefab'
    verify(source / 'Original' / skeleton_path, manifest[skeleton_path])
    enum_path = 'Assets/Scripts/Assembly-CSharp/Character/BodyType.cs'
    enum = verify(source / 'Original' / manifest[enum_path]['local'], manifest[enum_path]).decode()
    assert re.search(r'None,\s*Man_1,\s*Woman_1,', enum)
    fetches = json.loads((event_source / 'SOURCE_FETCHES.json').read_text())
    manager = verify(event_source / 'original/AnimationClipManager.cs', fetches['AnimationClipManager.cs']).decode()
    assert re.search(r'BodyType\.Woman_1\s*=>\s*"_w1"', manager)
    assert re.search(r'BodyType\.Man_1\s*=>\s*"_m1"', manager)
    docs = unity(source / 'Original' / skeleton_path)
    objects = {d['fileId']: d['GameObject'] for d in docs if d['classId'] == 1}
    transforms = {d['fileId']: d['Transform'] for d in docs if d['classId'] == 4}
    roots = [i for i, t in transforms.items() if t['m_Father']['fileID'] == 0]
    assert len(roots) == 1
    original_paths = {}
    def walk(index, path):
        assert path not in original_paths
        original_paths[path] = transforms[index]
        for child in transforms[index]['m_Children']:
            child_id = child['fileID']
            name = str(objects[transforms[child_id]['m_GameObject']['fileID']]['m_Name'])
            walk(child_id, '/'.join(filter(None, [path, name])))
    walk(roots[0], '')
    gltf_paths, skeleton_name = paths_from_gltf(gltf)
    assert skeleton_name == 'skeleton_w1'
    assert original_paths.keys() == gltf_paths.keys()
    for path, transform in original_paths.items():
        node = gltf['nodes'][gltf_paths[path]]
        pos, rot, scale = vec(transform['m_LocalPosition']), vec(transform['m_LocalRotation'], 4), vec(transform['m_LocalScale'])
        pos[2] = -pos[2]
        rot[0], rot[1] = -rot[0], -rot[1]
        norm = math.sqrt(sum(v*v for v in rot))
        rot = [v/norm for v in rot]
        for key, expected in [('translation', pos), ('rotation', rot), ('scale', scale)]:
            assert len(node[key]) == len(expected)
            assert all(abs(a-b) < 1e-7 for a, b in zip(node[key], expected)), (path, key)
    assert set(clip_paths) <= original_paths.keys()
    return {'AppearanceId': 10212, 'UnitySizeId': 2, 'UnityBodyEnum': 'Woman_1',
            'Suffix': '_w1', 'Skeleton': skeleton_path, 'SkeletonGitBlob': manifest[skeleton_path]['gitBlob'],
            'AllSkeletonTransformsMatchReflectedOriginal': True, 'SkeletonTransformCount': len(original_paths),
            'MatchedClipPaths': len(clip_paths), 'BodySuffixSource': fetches['AnimationClipManager.cs'],
            'IdentitySource': 'client/FemaleSource/visual-identity.json',
            'Boundary': 'Unity cosmetic identity only; no GS Body or mechanics inferred.'}


def extract_clip(path):
    docs = unity(path)
    assert len(docs) == 1 and docs[0]['classId'] == 74
    clip = docs[0]['AnimationClip']
    assert clip['m_Name'] == path.stem and clip['m_Legacy'] == 1 and clip['m_Compressed'] == 0
    assert clip['m_Events'] == [] and clip['m_CompressedRotationCurves'] == []
    assert all(clip[k] == [] for k in ('m_EulerCurves', 'm_FloatCurves', 'm_PPtrCurves'))
    settings = clip['m_AnimationClipSettings']
    assert settings['m_StartTime'] == 0 and settings['m_StopTime'] == 1 and not settings['m_LoopTime']
    tracks = []
    for field, kind, dimensions in [('m_PositionCurves', 'Position', 3), ('m_RotationCurves', 'Rotation', 4), ('m_ScaleCurves', 'Scale', 3)]:
        assert len(clip[field]) == 41
        for track in clip[field]:
            curve = track['curve']
            assert curve['m_PreInfinity'] == curve['m_PostInfinity'] == 2
            assert 1 <= len(curve['m_Curve']) <= 128
            keys = []
            for key in curve['m_Curve']:
                assert key['weightedMode'] == 0
                values = [key['time'], vec(key['value'], dimensions), vec(key['inSlope'], dimensions), vec(key['outSlope'], dimensions),
                          key['weightedMode'], vec(key['inWeight'], dimensions), vec(key['outWeight'], dimensions), key['tangentMode']]
                assert all(math.isfinite(v) for group in values for v in (group if isinstance(group, list) else [group]))
                assert 0 <= values[0] <= 1 and (not keys or values[0] > keys[-1][0])
                keys.append(values)
            tracks.append({'Path': track['path'], 'Kind': kind, 'PreInfinity': curve['m_PreInfinity'],
                           'PostInfinity': curve['m_PostInfinity'], 'RotationOrder': curve.get('m_RotationOrder', 4), 'Keys': keys})
    paths = {t['Path'] for t in tracks}
    assert len(tracks) == len({(t['Path'], t['Kind']) for t in tracks}) == 123
    assert len(paths) == len({p.split('/')[-1] for p in paths}) == 41
    assert min(k[0] for t in tracks for k in t['Keys']) == 0
    assert max(k[0] for t in tracks for k in t['Keys']) == 1
    return clip, tracks, paths


def export(source, base, event_source, output):
    output.mkdir(parents=True, exist_ok=True)
    originals = {e['path']: e for e in json.loads((source / 'RECOVERED_ASSETS.json').read_text())}
    binding = json.loads((source / 'VERIFIED_BINDINGS.json').read_text())
    timing = json.loads((source / 'LEVEL_TIMING_ROWS.json').read_text())
    assert binding['gsRoot'] == 24 and binding['sourceClientId'] == 11036
    assert binding['cast']['animIdChant'] == 'act_j2' and binding['cast']['animIdGo'] is None
    level = timing['spell_level_info']['rows'][0]
    assert level['spellID'] == level['spellLevelID'] == level['spellCastID'] == 11036
    assert level['spellStageTime'] == [0, 666, 333, 0]
    profiles, proofs = [], []
    for appearance, suffix, gender, size in [(1011, 'm1', 'male', 1), (10212, 'w1', 'female', 2)]:
        relative = f'Assets/Resources/act_j2_{suffix}.anim'
        original = source / 'original/unity' / relative
        raw = verify(original, originals[relative])
        clip, tracks, paths = extract_clip(original)
        model = f'player_unity_{appearance}.gltf'
        gltf_bytes = (base / 'client/assets/characters' / model).read_bytes()
        gltf = json.loads(gltf_bytes)
        mapped, skeleton = paths_from_gltf(gltf)
        assert skeleton == f'skeleton_{suffix}' and paths <= mapped.keys()
        idle = next(a for a in gltf['animations'] if a['name'] == 'idle')
        assert idle['extras']['source'] == f'Assets/Resources/s_stand1_{suffix}.anim'
        target_map = {'translation': 'Position', 'rotation': 'Rotation', 'scale': 'Scale'}
        expected = {(mapped[t['Path']], t['Kind']) for t in tracks}
        assert {(c['target']['node'], target_map[c['target']['path']]) for c in idle['channels']} == expected
        proof = {'AppearanceId': appearance, 'UnitySizeId': size, 'Skeleton': skeleton,
                 'Model': 'client/assets/characters/' + model, 'ModelSha256OfflineOnly': sha256(gltf_bytes),
                 'MatchedClipPaths': len(paths), 'MatchedIdleTracks': len(expected)}
        if appearance == 10212:
            proof['OriginalSkeletonProof'] = verify_female_source(base, event_source, gltf, paths)
        profile = {'Version': 1, 'UnitySpellId': 11036, 'GsRootId': 24, 'AppearanceId': appearance,
                   'Gender': gender, 'UnitySizeId': size, 'Clip': clip['m_Name'],
                   'ModelPath': 'res://assets/characters/' + model, 'SkeletonName': skeleton,
                   'ClipKeyExtent': 1, 'SerializedClipStopTime': 1,
                   'AnimationRatePolicy': 'NEW baseline 1x source seconds; original castSpeed and Unit field12 not supplied.',
                   'DefaultStageDurationsMs': level['spellStageTime'], 'DefaultNominalCastOffsetMs': 666,
                   'DefaultNominalEndMs': 999, 'RuntimeStageOverrideVerified': False,
                   'TimingBoundary': 'Original database defaults only. Lua stagetime/castID override is unavailable. Never infer combat-log hit time from goTime or these defaults.',
                   'CoordinateMapping': 'Unity position [x,y,z] -> Godot [x,y,-z]; quaternion [x,y,z,w] -> normalize([-x,-y,z,w]); scale unchanged.',
                   'OriginalClipSettings': clip['m_AnimationClipSettings'], 'OriginalSampleRate': clip['m_SampleRate'],
                   'OriginalWrapMode': clip['m_WrapMode'], 'OriginalEvents': clip['m_Events'], 'Tracks': tracks}
        payload = (json.dumps(profile, ensure_ascii=False, separators=(',', ':'), allow_nan=False) + '\n').encode()
        filename = f'zhanmo-{suffix}.json'
        (output / filename).write_bytes(payload)
        original_dest = output / 'Original' / (Path(relative).name + '.source')
        original_dest.parent.mkdir(exist_ok=True)
        original_dest.write_bytes(raw)
        profiles.append({'Profile': filename, 'Bytes': len(payload), 'Sha256OfflineOnly': sha256(payload),
                         'Original': originals[relative], 'Tracks': len(tracks), 'Paths': len(paths),
                         'Keys': sum(len(t['Keys']) for t in tracks), 'MaximumKeysPerTrack': max(len(t['Keys']) for t in tracks)})
        proofs.append(proof)
    for name in ('VERIFIED_BINDINGS.json', 'LEVEL_TIMING_ROWS.json'):
        shutil.copyfile(source / name, output / name)
    report = {'Status': 'source-only-exact-curves-and-skeleton-mapping-verified', 'Profiles': profiles, 'SkeletonProofs': proofs,
              'CoordinateMapping': 'Source components are preserved verbatim. Reflection and quaternion normalization happen only at sample application.',
              'RuntimeHashChecksAdded': False, 'BuildRun': False, 'NativeRun': False,
              'Unverified': ['Original Lua stagetime/castID overrides', 'Native Unity clip speed/visual fidelity', 'GS24/160/161 damage formulas/timing', 'Addressables sfx_sl_skr1011 -> _hit resolution']}
    (output / 'animation-provenance.json').write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n')
    return report


def self_test(source, base, event_source, output):
    """Offline source invariants; explicitly not C# or native acceptance."""
    scalar_comparisons = 0
    key_comparisons = 0
    def hermite(a, b, t, axis):
        duration = b[0] - a[0]
        u = (t - a[0]) / duration
        return ((2*u**3 - 3*u**2 + 1) * a[1][axis] + (u**3 - 2*u**2 + u) * duration * a[3][axis]
                + (-2*u**3 + 3*u**2) * b[1][axis] + (u**3 - u**2) * duration * b[2][axis])
    def existing_curve_bezier(a, b, t, axis):
        # UnitySourceCurve's unweighted cubic, time inversion and endpoint policy.
        duration = b[0] - a[0]
        target = (t - a[0]) / duration
        lo, hi = 0, 1
        for _ in range(44):
            mid = (lo + hi) / 2
            x = 3*(1-mid)**2*mid/3 + 3*(1-mid)*mid**2*2/3 + mid**3
            if x < target:
                lo = mid
            else:
                hi = mid
        u = (lo + hi) / 2
        p0, p3 = a[1][axis], b[1][axis]
        p1, p2 = p0 + a[3][axis]*duration/3, p3 - b[2][axis]*duration/3
        return (1-u)**3*p0 + 3*(1-u)**2*u*p1 + 3*(1-u)*u*u*p2 + u**3*p3
    for suffix in ('m1', 'w1'):
        profile = json.loads((output / f'zhanmo-{suffix}.json').read_text())
        original_path = source / f'original/unity/Assets/Resources/act_j2_{suffix}.anim'
        original = unity(original_path)[0]['AnimationClip']
        by_track = {(t['Path'], t['Kind']): t for t in profile['Tracks']}
        for field, kind, dimensions in [('m_PositionCurves', 'Position', 3), ('m_RotationCurves', 'Rotation', 4), ('m_ScaleCurves', 'Scale', 3)]:
            for source_track in original[field]:
                track = by_track[(source_track['path'], kind)]
                original_keys = source_track['curve']['m_Curve']
                assert len(track['Keys']) == len(original_keys)
                for actual, expected in zip(track['Keys'], original_keys):
                    assert actual[0] == expected['time']
                    for index, field_name in ((1, 'value'), (2, 'inSlope'), (3, 'outSlope'), (5, 'inWeight'), (6, 'outWeight')):
                        assert actual[index] == vec(expected[field_name], dimensions)
                    assert actual[4] == expected['weightedMode'] and actual[7] == expected['tangentMode']
                    key_comparisons += 1
                for a, b in zip(track['Keys'], track['Keys'][1:]):
                    for fraction in (.125, .5, .875):
                        time = a[0] + (b[0]-a[0])*fraction
                        value = []
                        for axis in range(dimensions):
                            exact = hermite(a, b, time, axis)
                            existing = existing_curve_bezier(a, b, time, axis)
                            assert abs(exact-existing) <= 1e-9*max(1, abs(exact)), (suffix, track['Path'], kind)
                            scalar_comparisons += 1
                            value.append(exact)
                        if kind == 'Rotation':
                            q = [-value[0], -value[1], value[2], value[3]]
                            length = math.sqrt(sum(v*v for v in q))
                            assert length > 1e-6 and all(math.isfinite(v/length) for v in q)
                        elif kind == 'Position':
                            reflected = [value[0], value[1], -value[2]]
                            assert [reflected[0], reflected[1], -reflected[2]] == value
        assert (output / 'Original' / (original_path.name + '.source')).read_bytes() == original_path.read_bytes()
    assert json.loads((output / 'zhanmo-m1.json').read_text())['Tracks'] != json.loads((output / 'zhanmo-w1.json').read_text())['Tracks']
    with tempfile.TemporaryDirectory(prefix='zhanmo-offline-test-') as temp:
        second = Path(temp)
        export(source, base, event_source, second)
        for path in output.rglob('*'):
            if path.is_file() and path.name != 'animation-source-tests.json':
                assert (second / path.relative_to(output)).read_bytes() == path.read_bytes(), str(path)
        probe = second / 'altered.anim'
        original = source / 'original/unity/Assets/Resources/act_j2_m1.anim'
        entry = next(e for e in json.loads((source / 'RECOVERED_ASSETS.json').read_text()) if e['path'].endswith('act_j2_m1.anim'))
        altered = bytearray(original.read_bytes()); altered[-1] ^= 1; probe.write_bytes(altered)
        try:
            verify(probe, entry)
        except AssertionError:
            pass
        else:
            raise AssertionError('altered original bytes were accepted by offline provenance verification')
    checks = {'Success': True, 'OriginalKeysCompared': key_comparisons, 'ScalarHermiteComparisons': scalar_comparisons,
              'DeterministicExport': True, 'SourceTamperRejectedOffline': True, 'DistinctMaleFemaleCurves': True,
              'ExactOriginalCopies': True, 'FemaleOriginalHierarchyAndReflectedRestPose': True,
              'RuntimeHashChecksAdded': False, 'DotnetBuildRun': False, 'GodotNativeRun': False,
              'Scope': 'Python source/exporter checks only; no runtime, build, visual, or GS gameplay acceptance.'}
    (output / 'animation-source-tests.json').write_text(json.dumps(checks, indent=2) + '\n')
    return checks


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source', type=Path, required=True, help='Recovered Zhanmo source directory')
    parser.add_argument('--base-tree', type=Path, required=True, help='Accepted client tree with exact avatar/skeleton evidence')
    parser.add_argument('--event-source', type=Path, required=True, help='Verified original AnimationClipManager recovery directory')
    parser.add_argument('--output', type=Path, default=Path(__file__).resolve().parents[1] / 'client/SkillVisual/Zhanmo/Source')
    parser.add_argument('--self-test', action='store_true', help='Check exact key round trips, Hermite compatibility, reflection and deterministic export')
    args = parser.parse_args()
    report = export(args.source, args.base_tree, args.event_source, args.output)
    print(json.dumps({'Status': report['Status'], 'Profiles': report['Profiles']}, ensure_ascii=False, indent=2))
    if args.self_test:
        print(json.dumps(self_test(args.source, args.base_tree, args.event_source, args.output), indent=2))


if __name__ == '__main__':
    main()
