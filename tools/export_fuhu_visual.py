#!/usr/bin/env python3
"""Export only pinned original presentation bytes. Never loads or executes GS."""
import argparse, hashlib, json, re, shutil
from pathlib import Path
import yaml

def digest(b): return hashlib.sha256(b).hexdigest()
def documents(path):
    text = re.sub(r'^%.*\n', '', path.read_text(encoding='utf-8'), flags=re.M)
    text = re.sub(r'^--- !u!\d+ &(-?\d+)', r'---\nUnityId: \1', text, flags=re.M)
    return list(yaml.safe_load_all(text))

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--original-root', type=Path, required=True)
    parser.add_argument('--pins', type=Path, required=True)
    parser.add_argument('--output-root', type=Path, required=True)
    args = parser.parse_args()
    pins = json.loads(args.pins.read_text())
    assert len(pins) == 10
    for entry in pins:
        raw = (args.original_root / entry['path']).read_bytes()
        assert len(raw) == entry['bytes'] and digest(raw) == entry['sha256']
        assert hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest() == entry['sha']
    clip = documents(args.original_root / 'Assets/Resources/skill_sl_2001_m1.anim')[0]['AnimationClip']
    assert clip['m_Name'] == 'skill_sl_2001_m1'
    tracks = []
    for field, kind in [('m_RotationCurves', 'Rotation'), ('m_PositionCurves', 'Position'), ('m_ScaleCurves', 'Scale')]:
        for curve in clip[field]:
            keys = []
            components = 'xyzw' if kind == 'Rotation' else 'xyz'
            for key in curve['curve']['m_Curve']:
                assert key.get('weightedMode', 0) == 0
                keys.append([key['time']] + [[key[name][axis] for axis in components] for name in ['value', 'inSlope', 'outSlope']])
            tracks.append({'Path': curve['path'], 'Kind': kind, 'Keys': keys})
    assert len(tracks) == 123 and len({t['Path'] for t in tracks}) == 41
    assert not clip['m_EulerCurves'] and not clip['m_FloatCurves'] and not clip['m_PPtrCurves']
    extent = max(k[0] for t in tracks for k in t['Keys'])
    assert extent == 1.0666667 and clip['m_AnimationClipSettings']['m_StopTime'] == 1
    effect = documents(args.original_root / 'Assets/AssetUse/Effect/sfx_sl_skr2001_hit.prefab')
    particle = next(d['ParticleSystem'] for d in effect if 'ParticleSystem' in d)
    renderer = next(d['ParticleSystemRenderer'] for d in effect if 'ParticleSystemRenderer' in d)
    assert particle['ShapeModule']['enabled'] == 1 and particle['ShapeModule']['type'] == 19
    assert particle['ShapeModule']['m_Sprite']['fileID'] == 0
    assert renderer['m_Materials'][0]['guid'] == '1769ee458054aa34cb9498f803bb6412'
    profile = {'Version': 1, 'GsRootId': 46, 'UnitySpellId': 11046,
        'Clip': clip['m_Name'], 'ClipKeyExtent': extent, 'SerializedClipStopTime': 1,
        'PlaybackPolicy': 'NEW full keyed 1.0666667s endpoint; original native clip length not verified',
        'Effect': 'sfx_sl_skr2001_hit', 'HitSocket': '$hit/1',
        'HitStatus': 'UnresolvedSpriteShape19NullReference',
        'HitPolicy': 'No substitute particle or inferred native empty-emission result',
        'Ready': None, 'Go': None, 'Missile': None, 'MissileHit': None,
        'DamageSoundCatalog': 'bwqC', 'MissileSoundGo': 'fhqgA',
        'Tracks': tracks, 'OriginalEffectDocuments': effect}
    output = args.output_root / 'client/SkillVisual/Fuhu/Source'
    output.mkdir(parents=True, exist_ok=True)
    encoded = (json.dumps(profile, ensure_ascii=False, separators=(',', ':')) + '\n').encode()
    (output / 'fuhu-source.json').write_bytes(encoded)
    for entry in pins:
        source = args.original_root / entry['path']
        dest = output / 'Original' / (entry['path'] + '.source')
        dest.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, dest)
    shutil.copyfile(args.original_root / 'Assets/OtherAssets/Audio/bwqC.ogg', output / 'bwqC.ogg')
    provenance = {'repository': 'balbalbal-tech/jianxia2', 'commit': '10997606fbcb870f23762487239e6a5fa9f7db72',
        'originalFiles': pins, 'profileSha256': digest(encoded),
        'boundary': 'Presentation only. Exact original assets do not close native null-sprite emission or GS scheduling.',
        'icon': {'id': 30025, 'key': 'UI_Skill:fu_hu_qi_gong', 'rect': [760,1102,48,48],
            'textureSha256': '2d6a19a9b3f1b89d90ab7de5e0afc18fb0ade7580db0b0b13d5dea9ad0eae947'},
        'unityShapeEvidence': [
            'https://github.com/Unity-Technologies/UnityCsReference/blob/2021.3/Modules/ParticleSystem/Managed/ParticleSystemEnums.cs#L93',
            'https://github.com/Unity-Technologies/UnityCsReference/blob/2021.3/Modules/ParticleSystemEditor/ParticleSystemModules/ShapeModuleUI.cs#L880']}
    (output / 'provenance.json').write_text(json.dumps(provenance, ensure_ascii=False, indent=2)+'\n')
    print(json.dumps({'profileBytes': len(encoded), 'profileSha256': digest(encoded), 'tracks': len(tracks), 'hitStatus': profile['HitStatus']}))

if __name__ == '__main__': main()
