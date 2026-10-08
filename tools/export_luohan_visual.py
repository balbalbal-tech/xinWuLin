"""Deterministic extraction of verified original Unity bytes. No game authority."""
from pathlib import Path
import json, re, yaml, hashlib, struct, shutil
CANDIDATE=Path(__file__).resolve().parents[1]
ROOT=CANDIDATE.parent/'analysis-inputs/school-skills-20261006/client-vfx'
DEST=CANDIDATE/'client/SkillVisual'
SOURCE=ROOT/'original/unity'
def digest(b): return hashlib.sha256(b).hexdigest()
def unity(path):
    s=(SOURCE/path).read_text()
    s=re.sub(r'^%.*\n','',s,flags=re.M)
    s=re.sub(r'^--- !u!(\d+) &(\d+)',r'---\nclassId: \1\nfileId: \2',s,flags=re.M)
    return list(yaml.safe_load_all(s))
def vec(d): return [d[k] for k in ('x','y','z','w') if k in d]
def curve(c):
    assert c['minMaxState']==1
    m=c['maxCurve'];assert m['m_PreInfinity']==m['m_PostInfinity']==2
    return {'Multiplier':c['scalar'],'Keys':[[k['time'],k['value'],k['inSlope'],k['outSlope'],k['weightedMode'],k['inWeight'],k['outWeight']] for k in m['m_Curve']]}
def constant(c):
    assert c['minMaxState']==0
    return c['scalar']
prefab='Assets/AssetUse/Effect/sfx_sl_skr3003_hit.prefab'
docs=unity(prefab)
objects={d['fileId']:d['GameObject'] for d in docs if d['classId']==1}
trans={d['Transform']['m_GameObject']['fileID']:d['Transform'] for d in docs if d['classId']==4}
render={d['ParticleSystemRenderer']['m_GameObject']['fileID']:d['ParticleSystemRenderer'] for d in docs if d['classId']==199}
particles=[]
for d in docs:
    if d['classId']!=198: continue
    p=d['ParticleSystem'];i=p['InitialModule'];t=trans[p['m_GameObject']['fileID']];r=render[p['m_GameObject']['fileID']]
    e=p['EmissionModule'];cap=i['maxNumParticles']
    item={'Id':str(d['fileId']),'Position':vec(t['m_LocalPosition']),'Rotation':vec(t['m_LocalRotation']),'Scale':vec(t['m_LocalScale']),
      'Delay':constant(p['startDelay']),'Lifetime':constant(i['startLifetime']),'Capacity':cap,'Rate':constant(e['rateOverTime']),
      'Loop':bool(p['looping']),'Duration':p['lengthInSec'],'StartSize':constant(i['startSize']),'StartSpeed':constant(i['startSpeed']),
      'SimulationSpace':p['moveWithTransform'],'ScalingMode':p['scalingMode'],'RenderMode':r['m_RenderMode'],'RenderAlignment':r['m_RenderAlignment'],
      'SortingOrder':r['m_SortingOrder'],'SortingLayer':r['m_SortingLayerID'],
      'ShapeEnabled':bool(p['ShapeModule']['enabled']),'ShapeType':p['ShapeModule']['type'],
      'RendererEnabled':bool(r['m_Enabled']), 'GameObjectActive':bool(objects[p['m_GameObject']['fileID']]['m_IsActive']),
      'MaterialSlots':r['m_Materials'], 'MeshReference':r['m_Mesh'],
      'StartColor':i['startColor'], 'ColorModule':p['ColorModule'], 'TrailsEnabled':bool(p['TrailModule']['enabled']),
      'Bursts':[{'Time':b['time'],'Count':int(constant(b['countCurve']))} for b in e['m_Bursts']]}
    assert p['simulationSpeed']==1 and constant(e['rateOverDistance'])==0
    if cap:
        assert item['RendererEnabled'] and item['GameObjectActive'] and not item['TrailsEnabled']
        assert len(item['MaterialSlots'])==2 and item['MaterialSlots'][0]==item['MaterialSlots'][1]
        assert item['MeshReference']['guid']=='4183b32d51c0d4241aa1c89c53e70b19'
        assert cap==2 and not item['Loop'] and item['Rate']==0 and item['StartSpeed']==0
        assert item['RenderMode']==4 and item['RenderAlignment']==2 and item['SimulationSpace']==0 and item['ScalingMode']==1
        assert not item['ShapeEnabled'] and not i['size3D'] and not i['rotation3D']
        assert constant(i['gravityModifier'])==constant(i['startRotation'])==0
        assert not p['SizeModule']['separateAxes'] and not p['RotationModule']['separateAxes']
        assert all(b['probability']==1 and b['cycleCount']==1 for b in e['m_Bursts'])
        assert [k for k,v in p.items() if isinstance(v,dict) and k.endswith('Module') and v.get('enabled')] == ['InitialModule','EmissionModule','SizeModule','RotationModule','ColorModule','UVModule']
        uv=p['UVModule'];assert uv['animationType']==0 and uv['mode']==0 and uv['timeMode']==0 and uv['cycles']==1 and constant(uv['startFrame'])==0
        item|={'Size':curve(p['SizeModule']['curve']),'RotationVelocity':curve(p['RotationModule']['curve']),'Frame':curve(uv['frameOverTime']),'Tiles':[uv['tilesX'],uv['tilesY']]}
    else: assert item['Rate']==10 and item['ShapeType']==4
    particles.append(item)
mesh=unity('Assets/Mesh/pfq_yanwu_11.asset')[0]['Mesh']
v=mesh['m_VertexData'];assert v['m_VertexCount']==24 and mesh['m_IndexFormat']==0 and len(mesh['m_SubMeshes'])==1
b=bytes.fromhex(v['_typelessdata']);assert len(b)==24*48
verts=[list(struct.unpack_from('<12f',b,i*48)) for i in range(24)]
indices=list(struct.unpack('<36H',bytes.fromhex(mesh['m_IndexBuffer'])))
clip=unity('Assets/Resources/skill_sl_3011_m1.anim')[0]['AnimationClip'];tracks=[]
for field,kind in [('m_PositionCurves','Position'),('m_RotationCurves','Rotation'),('m_ScaleCurves','Scale')]:
    for c in clip[field]:
        keys=c['curve']['m_Curve'];assert all(k['weightedMode']==0 for k in keys)
        tracks.append({'Path':c['path'],'Kind':kind,'Keys':[[k['time'],vec(k['value']),vec(k['inSlope']),vec(k['outSlope'])] for k in keys]})
assert len(tracks)==123 and len({t['Path'] for t in tracks})==41 and len({t['Path'].split('/')[-1] for t in tracks})==41
assert clip['m_Events']==[] and not clip['m_AnimationClipSettings']['m_LoopTime']
key_end=max(k[0] for t in tracks for k in t['Keys'])
profile={'Version':2,'UnitySpellId':11069,'Name':'罗汉拳','Clip':'skill_sl_3011_m1','ClipDuration':key_end,'SerializedClipStopTime':clip['m_AnimationClipSettings']['m_StopTime'],'DurationPolicy':'Use actual legacy transform-key extent; preserve serialized settings stop separately, no GS timing inference','Effect':'sfx_sl_skr3003_hit','Socket':'$hit/0','EffectDuration':1.5,
'RootRotationPolicy':'Original HealthComponent resets effect world rotation to identity after instantiate; serialized prefab root rotation retained only in original bytes',
'MaterialSlotPolicy':'Slot0 renders particles; slot1 is Trail Material per official Unity2021.3 RendererModuleUI.cs at b052b1fe38b45d5aefa609a115c626ed2e74f3a6. Source TrailModule is disabled; no duplicate particle draw',
'ShaderColorPolicy':'Source UnlitTransparent shader does not consume particle COLOR, so original start color/gradient are retained but do not tint rendered pixels',
'Particles':particles,'MeshVertices':verts,'MeshIndices':indices,'Tracks':tracks}
out=DEST/'Source';out.mkdir(parents=True,exist_ok=True)
payload=(json.dumps(profile,ensure_ascii=False,separators=(',',':'))+'\n').encode();(out/'luohan-unity.json').write_bytes(payload)
texture=(SOURCE/'Assets/Texture2D/烟雾1_13.png').read_bytes();(out/'yanwu1_13.png').write_bytes(texture)
records=[]
files=[prefab,'Assets/Resources/skill_sl_3011_m1.anim','Assets/Mesh/pfq_yanwu_11.asset','Assets/Mesh/pfq_yanwu_11.asset.meta','Assets/Material/烟雾1_13.mat','Assets/Material/烟雾1_13.mat.meta','Assets/Texture2D/烟雾1_13.png','Assets/Texture2D/烟雾1_13.png.meta','Assets/Shader/UnlitTransparent.shader','Assets/Shader/UnlitTransparent.shader.meta','Assets/Scripts/Assembly-CSharp/Combat/Effect/EffectInstance.cs','Assets/Scripts/Assembly-CSharp/Combat/Effect/EffectInstance.cs.meta','Assets/Scripts/Assembly-CSharp/Resource/AddressableManager.cs','Assets/Scripts/Assembly-CSharp/Combat/HealthComponent.cs','Assets/Scripts/Assembly-CSharp/Combat/SpellExhibitionMgr.cs','Assets/Scripts/Assembly-CSharp/Character/AnimationClipManager.cs']
files.append('Assets/Scripts/Assembly-CSharp/Resource/GoLifeTime.cs')
files.append('Assets/Scripts/Assembly-CSharp/Character/AnimationComponent.cs')
for path in files:
    source=SOURCE/path
    if not source.exists():
        matches=list(SOURCE.rglob(Path(path).name));assert len(matches)==1;source=matches[0];path=str(source.relative_to(SOURCE))
    data=source.read_bytes();target=out/'Original'/(path+'.source');target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(data)
    records.append({'path':path,'packagedPath':str(target.relative_to(out)),'bytes':len(data),'gitBlob':hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest(),'sha256':digest(data)})
manifest={'repository':'balbalbal-tech/jianxia2','commit':'10997606fbcb870f23762487239e6a5fa9f7db72','boundary':'Original Unity presentation only. GS35 cross-version binding and gameplay acceptance are separate.','original':records,'derived':{'luohan-unity.json':digest(payload),'yanwu1_13.png':digest(texture)}}
(out/'provenance.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n')
export_bytes=(ROOT/'original/server/data/unity_skills.json').read_bytes()
assert digest(export_bytes)=='a155c0c712e12da40d23957fc6f25ee34e043792e04702dcb2302c3a9f905d9e'
record=next(s for s in json.loads(export_bytes)['skills'] if s['native']['spellID']==11069)
cast_evidence={'repository':'balbalbal-tech/xinWuLin','commit':'bab31f21e19f84fff887ca24a2725df02c8ebb85','source':'server/data/unity_skills.json','sourceGitBlob':'0dd5cde58559f31d53077998bb5fbb8b4c1670a0','sourceSha256':digest(export_bytes),'usage':'Unity presentation evidence only; never GS gameplay authority','spellId':11069,'name':record['name'],'script':record['native']['spellLevelScript'],'casts':record['casts'],'stageTimes':[l['spellStageTime'] for l in record['levels']]}
(out/'unity11069-cast-evidence.json').write_text(json.dumps(cast_evidence,ensure_ascii=False,indent=2)+'\n')
(DEST/'LuohanSourceHashes.cs').write_text('// Generated by prepare_luohan_visual.py from exact source bytes.\nnamespace Jianxia2.Client.SkillVisual;\ninternal static class LuohanSourceHashes\n{\n    internal const string Profile="'+digest(payload)+'";\n    internal const string Texture="'+digest(texture)+'";\n}\n')
print(json.dumps({'profileBytes':len(payload),'tracks':len(tracks),'meshVertices':len(verts),'particles':len(particles),'hashes':manifest['derived']},ensure_ascii=False))
