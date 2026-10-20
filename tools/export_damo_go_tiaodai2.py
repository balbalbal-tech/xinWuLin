#!/usr/bin/env python3
"""Source-only second Damo layer extraction; no mesh/texture synthesis.
Usage: export_damo_go_tiaodai2.py ORIGINAL_DIRECTORY RECOVERED_MATERIAL_DIRECTORY
       EXISTING_TIAODAI_PROFILE OUTPUT [--check]
"""
import argparse, hashlib, json, re
from pathlib import Path
import yaml
p = argparse.ArgumentParser()
for key in ('source', 'material', 'base', 'output'):
    p.add_argument(key, type=Path)
p.add_argument('--check', action='store_true')
a = p.parse_args()
def oid(b):
    return hashlib.sha1(b'blob ' + str(len(b)).encode() + b'\0' + b).hexdigest()
pins = {
    'sfx_sl_skr1006_sf.prefab': '9b7dbd15ff9c42e458efc530469c7b9c6e7aa24d',
    '对象002_0.asset': 'f8cf110f0a26f7cb9bc8ce33517b6b929c629e70',
    'fx_smoke_40_1_0.mat': 'f9324b3c44b853fb939adce16b615cb28f1f85bc',
    'fx_smoke_40_1_0.mat.meta': '2f3eb677af06bbea8dc0536c7ac8823b2ce59866',
    'fx_smoke_40_1.png': 'b08e6de65cf9b2a3111d1426462cc2b59f6bfd29',
    'fx_smoke_40_1.png.meta': '8bc8716915a96679d6c71e7b56e4771b0240e14c',
    'UnlitTransparent.shader': '9e010fc06967e2a399f2496d11df9a272ccca200',
    'UnlitTransparent.shader.meta': 'cbe0ff5482f95748f1f0c9abeb968cc3e28dd627',
}
def read(name):
    folder = a.source if name in ('sfx_sl_skr1006_sf.prefab', '对象002_0.asset') else a.material
    b = (folder / name).read_bytes()
    assert oid(b) == pins[name], name + ' source identity'
    return b
for name in pins:
    read(name)
def docs(b):
    s = re.sub(r'^%.*\n', '', b.decode(), flags=re.M)
    return {int(m[2]): (int(m[1]), yaml.safe_load(m[3]))
            for m in re.finditer(r'^--- !u!(\d+) &(\d+)\n(.*?)(?=^---|\Z)', s, re.M | re.S)}
d = docs(read('sfx_sl_skr1006_sf.prefab'))
go = 1303401524635136
def component(kind, name):
    return next((key, value[name]) for key, (t, value) in d.items()
                if t == kind and value[name]['m_GameObject']['fileID'] == go)
rid, renderer = component(199, 'ParticleSystemRenderer')
sid, s = component(198, 'ParticleSystem')
tid, tr = component(4, 'Transform')
assert d[go][1]['GameObject']['m_Name'] == 'tiaodai2' and d[go][1]['GameObject']['m_IsActive']
vec = lambda v, axes='xyz': [v[x] for x in axes]
def scalar(v):
    assert v['minMaxState'] == 0
    return v['scalar']
base_bytes = a.base.read_bytes()
assert hashlib.sha256(base_bytes).hexdigest() == '7510a23fa743d9c8bb96a5cd928fd74071d9ab1de795a485ca020e65501870b0'
base = json.loads(base_bytes)
parent = tr['m_Father']['fileID']
while parent:
    t = d[parent][1]['Transform']
    assert vec(t['m_LocalPosition']) == [0, 0, 0] and vec(t['m_LocalRotation'], 'xyzw') == [0, 0, 0, 1]
    assert vec(t['m_LocalScale']) == [1, 1, 1]
    parent = t['m_Father']['fileID']
assert vec(tr['m_LocalScale']) == [1, 1, 1]
assert vec(tr['m_LocalPosition']) == base['Position'] and vec(tr['m_LocalRotation'], 'xyzw') == base['Rotation']
assert renderer['m_RenderMode'] == 4 and renderer['m_RenderAlignment'] == 2
assert renderer['m_Mesh']['guid'] == base['Mesh']['Guid'] == 'cb61a7a22ce7dc34fa71dc487b0c5762'
assert all(m['guid'] == '17b69659ae1d704408a37d16a7966c5c' for m in renderer['m_Materials'])
assert len(renderer['m_Materials']) == 2 and renderer['m_SortingOrder'] == 2
assert vec(renderer['m_Pivot']) == vec(renderer['m_Flip']) == [0, 0, 0]
assert all(not x['enabled'] for k, x in s.items() if isinstance(x, dict) and 'enabled' in x
           and k not in ('InitialModule', 'EmissionModule', 'RotationModule', 'ColorModule', 'VelocityModule'))
assert s['moveWithTransform'] == 0 and s['scalingMode'] == 1 and s['simulationSpeed'] == 1
assert not s['looping'] and scalar(s['startDelay']) == 0
i, e, v, rotation = (s[k] for k in ('InitialModule', 'EmissionModule', 'VelocityModule', 'RotationModule'))
assert all(s[k]['enabled'] for k in ('InitialModule', 'EmissionModule', 'VelocityModule', 'RotationModule'))
assert i['size3D'] == i['rotation3D'] == 1 and i['maxNumParticles'] == 1
assert scalar(i['startSpeed']) == scalar(i['gravityModifier']) == i['randomizeRotationDirection'] == 0
assert [scalar(i[k]) for k in ('startRotationX', 'startRotationY', 'startRotation')] == [0, 0, 0]
assert scalar(i['startLifetime']) == base['ParticleLifetime']
assert [scalar(i[k]) for k in ('startSize', 'startSizeY', 'startSizeZ')] == base['StartSize']
assert scalar(e['rateOverTime']) == scalar(e['rateOverDistance']) == 0 and e['m_BurstCount'] == 1
burst = e['m_Bursts'][0]
assert burst['time'] == 0 and scalar(burst['countCurve']) == burst['cycleCount'] == burst['probability'] == 1
assert not v['inWorldSpace'] and rotation['separateAxes'] == 1
assert [scalar(v[k]) for k in ('x', 'y', 'z')] == base['LocalVelocity']
assert [scalar(rotation[k]) for k in ('x', 'y', 'curve')] == [0, 0, base['AngularVelocity']]
assert all(scalar(v[k]) == 0 for k in ('orbitalX', 'orbitalY', 'orbitalZ', 'orbitalOffsetX', 'orbitalOffsetY', 'orbitalOffsetZ', 'radial'))
assert scalar(v['speedModifier']) == 1
mat = docs(read('fx_smoke_40_1_0.mat'))[2100000][1]['Material']
tex = mat['m_SavedProperties']['m_TexEnvs'][0]['_MainTex']
assert mat['m_Shader']['guid'] == '90273b91ae034497a243136ba05af062'
assert tex['m_Texture']['guid'] == 'cc90c4c3eb0eae8468d4389d50795f97'
assert vec(tex['m_Scale'], 'xy') == [1, 1] and vec(tex['m_Offset'], 'xy') == [0, 0]
assert not mat['m_SavedProperties']['m_Floats'] and not mat['m_SavedProperties']['m_Colors']
profile = dict(Version=1, UnitySpellId=11038, Effect=base['Effect'], Layer='tiaodai2',
    LayerFileId=str(go), ParticleSystemFileId=str(sid), RendererFileId=str(rid), TransformFileId=str(tid),
    BaseProfile='damo-go-tiaodai.json', BaseProfileSha256=hashlib.sha256(base_bytes).hexdigest(),
    MeshGuid=base['Mesh']['Guid'], BurstCount=1, ParticleLifetime=base['ParticleLifetime'],
    Position=base['Position'], Rotation=base['Rotation'], StartSize=base['StartSize'],
    LocalVelocity=base['LocalVelocity'], AngularVelocity=base['AngularVelocity'],
    MaterialGuid='17b69659ae1d704408a37d16a7966c5c', Texture='fx_smoke_40_1.png',
    TextureGuid='cc90c4c3eb0eae8468d4389d50795f97', SourceGitBlobs=pins)
out = (json.dumps(profile, ensure_ascii=False, separators=(',', ':'), allow_nan=False) + '\n').encode()
if a.check:
    assert a.output.read_bytes() == out, 'derived_profile_drift'
else:
    a.output.parent.mkdir(parents=True, exist_ok=True)
    a.output.write_bytes(out)
print(json.dumps(dict(profileSha256=hashlib.sha256(out).hexdigest(), bytes=len(out), addedParticles=1, check=a.check)))
