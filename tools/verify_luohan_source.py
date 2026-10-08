"""Independent source-closure checks. No engine and no original GS execution."""
from pathlib import Path
import json, hashlib, re, struct, yaml
ROOT=Path(__file__).resolve().parents[1]
SOURCE=ROOT.parent/'analysis-inputs/school-skills-20261006/client-vfx/original/unity'
OUT=ROOT/'client/SkillVisual/Source'
checks=[]
def check(ok,name):
    if not ok: raise AssertionError(name)
    checks.append(name)
def sha(b): return hashlib.sha256(b).hexdigest()
def unity(path):
    text=(SOURCE/path).read_text()
    text=re.sub(r'^%.*\n','',text,flags=re.M)
    text=re.sub(r'^--- !u!(\d+) &(\d+)',r'---\nclassId: \1\nfileId: \2',text,flags=re.M)
    return list(yaml.safe_load_all(text))
def vec(d): return [d[k] for k in ('x','y','z','w') if k in d]
manifest=json.loads((OUT/'provenance.json').read_text())
expected=json.loads((ROOT.parent/'analysis-inputs/school-skills-20261006/client-vfx/luohan-visual-closure.json').read_text())['exactSource']
check(manifest['original']==expected['original'],'all_18_original_path_byte_sha256_gitblob_records_unchanged')
for item in manifest['original']:
    data=(OUT/item['packagedPath']).read_bytes()
    check(len(data)==item['bytes'] and sha(data)==item['sha256'],'original_bytes_'+item['path'])
    check(hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==item['gitBlob'],'original_git_blob_'+item['path'])
for file,hash_ in manifest['derived'].items(): check(sha((OUT/file).read_bytes())==hash_,'derived_'+file)
profile=json.loads((OUT/'luohan-unity.json').read_text())
check(profile['Version']==2 and profile['UnitySpellId']==11069,'source_profile_v2_identity')
docs=unity('Assets/AssetUse/Effect/sfx_sl_skr3003_hit.prefab')
particles={str(d['fileId']):d['ParticleSystem'] for d in docs if d['classId']==198}
objects={d['fileId']:d['GameObject'] for d in docs if d['classId']==1}
transforms={d['Transform']['m_GameObject']['fileID']:d['Transform'] for d in docs if d['classId']==4}
renderers={d['ParticleSystemRenderer']['m_GameObject']['fileID']:d['ParticleSystemRenderer'] for d in docs if d['classId']==199}
audit=[]
for layer in profile['Particles']:
    p=particles[layer['Id']]; r=renderers[p['m_GameObject']['fileID']]; t=transforms[p['m_GameObject']['fileID']]; g=objects[p['m_GameObject']['fileID']]
    check(layer['RendererEnabled']==bool(r['m_Enabled']) and layer['GameObjectActive']==bool(g['m_IsActive']),'visible_path_'+layer['Id'])
    check(layer['Position']==vec(t['m_LocalPosition']) and layer['Rotation']==vec(t['m_LocalRotation']) and layer['Scale']==vec(t['m_LocalScale']),'exact_transform_'+layer['Id'])
    check(not layer['TrailsEnabled'] and not p['TrailModule']['enabled'],'source_trail_disabled_'+layer['Id'])
    check(layer['MaterialSlots']==r['m_Materials'] and layer['MeshReference']==r['m_Mesh'],'material_and_mesh_refs_'+layer['Id'])
    check(layer['ColorModule']==p['ColorModule'] and layer['StartColor']==p['InitialModule']['startColor'],'full_original_color_modules_'+layer['Id'])
    check(layer['Capacity']==p['InitialModule']['maxNumParticles'] and layer['Delay']==p['startDelay']['scalar'] and layer['Lifetime']==p['InitialModule']['startLifetime']['scalar'],'capacity_delay_lifetime_'+layer['Id'])
    if layer['Capacity']:
        check(layer['RendererEnabled'] and layer['GameObjectActive'] and r['m_RenderMode']==4 and not p['ShapeModule']['enabled'],'visible_original_mesh_no_shape_override_'+layer['Id'])
        for exported,module,field in [('Size','SizeModule','curve'),('RotationVelocity','RotationModule','curve'),('Frame','UVModule','frameOverTime')]:
            curve=p[module][field]
            check(layer[exported]['Multiplier']==curve['scalar'] and layer[exported]['Keys']==[[k[x] for x in ('time','value','inSlope','outSlope','weightedMode','inWeight','outWeight')] for k in curve['maxCurve']['m_Curve']],'all_authored_curve_keys_'+layer['Id']+'_'+exported)
    audit.append({'name':g['m_Name'],'particleId':layer['Id'],'rendererEnabled':bool(r['m_Enabled']),'gameObjectActive':bool(g['m_IsActive']),'maxParticles':layer['Capacity'],'renderMode':r['m_RenderMode'],'materials':r['m_Materials'],'mesh':r['m_Mesh'],'visibleMeshPath':bool(layer['Capacity'])})
check(len(audit)==5 and sum(a['visibleMeshPath'] for a in audit)==4,'four_real_mesh_paths_and_zero_capacity_root')
mesh=unity('Assets/Mesh/pfq_yanwu_11.asset')[0]['Mesh'];data=bytes.fromhex(mesh['m_VertexData']['_typelessdata'])
check(profile['MeshVertices']==[list(struct.unpack_from('<12f',data,i*48)) for i in range(24)],'all_original_vertices_normals_tangents_uvs')
check(profile['MeshIndices']==list(struct.unpack('<36H',bytes.fromhex(mesh['m_IndexBuffer']))),'all_original_triangle_indices')
clip=unity('Assets/Resources/skill_sl_3011_m1.anim')[0]['AnimationClip']; tracks=[]
for field,kind in [('m_PositionCurves','Position'),('m_RotationCurves','Rotation'),('m_ScaleCurves','Scale')]:
    for curve in clip[field]:
        tracks.append({'Path':curve['path'],'Kind':kind,'Keys':[[k['time'],vec(k['value']),vec(k['inSlope']),vec(k['outSlope'])] for k in curve['curve']['m_Curve']]})
check(profile['Tracks']==tracks and len(tracks)==123,'all_123_original_animation_tracks_and_tangents')
check(profile['ClipDuration']==max(k[0] for t in tracks for k in t['Keys']) and profile['SerializedClipStopTime']==1,'separate_key_extent_and_unresolved_native_clip_length')
shader=(SOURCE/'Assets/Shader/UnlitTransparent.shader').read_text()
check('Blend SrcAlpha OneMinusSrcAlpha' in shader and 'ZWrite Off' in shader and 'Cull Off' in shader,'original_unlit_straight_alpha_no_depth_write_double_sided')
check(': COLOR' not in shader and 'tex2D(_MainTex, i.uv) * _Color' in shader,'original_shader_ignores_particle_color_no_invented_tint')
report={'success':True,'checks':len(checks),'assertions':checks,'particleAudit':audit,'originalHashesUnchanged':True,'profileSha256':manifest['derived']['luohan-unity.json'],'engineExecuted':False,'originalGSExecuted':False,'completeOriginalSkills':0,'remainingNativeDifferences':['Godot particle and quaternion evaluation are not certified Unity-bit-identical','New clip endpoint at key extent .4666667; native length and ending caller unresolved','New cleanup at 1.5 seconds; original destroy commented out','GS35→Unity11069 first-stage compatibility mapping is NEW; no GS177/178 animation binding']}
path=ROOT/'docs/active-skill/source-validation.json';path.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({k:v for k,v in report.items() if k not in ['assertions','particleAudit','remainingNativeDifferences']},ensure_ascii=False))
