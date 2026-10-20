#!/usr/bin/env python3
"""Exact source-only extraction for Damo Go's one resource-closed layer (1 of 6).
Usage: export_damo_go_tiaodai.py ORIGINAL_DIRECTORY UNITY_SKILLS_JSON OUTPUT [--check]
Requires PyYAML. No art synthesis, guessed GUID, new emitter, timing or gameplay.
"""
import argparse, hashlib, json, re, struct
from pathlib import Path
import yaml
p=argparse.ArgumentParser();p.add_argument('source',type=Path);p.add_argument('skills',type=Path);p.add_argument('output',type=Path);p.add_argument('--check',action='store_true');a=p.parse_args()
def oid(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
pins={'sfx_sl_skr1006_sf.prefab':'9b7dbd15ff9c42e458efc530469c7b9c6e7aa24d','对象002_0.asset':'f8cf110f0a26f7cb9bc8ce33517b6b929c629e70','达摩武经A_0.mat':'2857e6ec177fe337011a9ea9b330d0954919365b','UnlitTransparent.shader':'9e010fc06967e2a399f2496d11df9a272ccca200','达摩武经A_0.png':'13e554e3ae2f4bf810a0e3323a46ac5504fc4854'}
def read(name):
 b=(a.source/name).read_bytes();assert oid(b)==pins[name],name+' source identity';return b
for name in pins:read(name)
def docs(b):
 s=re.sub(r'^%.*\n','',b.decode(),flags=re.M)
 return {int(m[2]):(int(m[1]),yaml.safe_load(m[3])) for m in re.finditer(r'^--- !u!(\d+) &(\d+)\n(.*?)(?=^---|\Z)',s,re.M|re.S)}
d=docs(read('sfx_sl_skr1006_sf.prefab'));go=1396980283526611
r=next(v['ParticleSystemRenderer'] for t,v in d.values() if t==199 and v['ParticleSystemRenderer']['m_GameObject']['fileID']==go)
s=next(v['ParticleSystem'] for t,v in d.values() if t==198 and v['ParticleSystem']['m_GameObject']['fileID']==go)
tr=next(v['Transform'] for t,v in d.values() if t==4 and v['Transform']['m_GameObject']['fileID']==go)
vec=lambda v,axes='xyz':[v[x] for x in axes]
# Both ancestors are exact identity, so no hierarchy transform is omitted.
parent=tr['m_Father']['fileID']
while parent:
 t=d[parent][1]['Transform'];assert vec(t['m_LocalPosition'])==[0,0,0] and vec(t['m_LocalRotation'],'xyzw')==[0,0,0,1] and vec(t['m_LocalScale'])==[1,1,1];parent=t['m_Father']['fileID']
fx=next(v['MonoBehaviour'] for t,v in d.values() if t==114)
assert fx['m_fDuration']==1.5 and not fx['m_bLoop'] and not fx['m_CantRotate']
assert r['m_RenderMode']==4 and r['m_RenderAlignment']==2 and r['m_Mesh']['guid']=='cb61a7a22ce7dc34fa71dc487b0c5762'
assert r['m_Materials'][0]['guid']=='6fbc3b605179c6843ae96c4c89dd8589' and vec(r['m_Pivot'])==[0,0,0] and vec(r['m_Flip'])==[0,0,0]
assert all(not x['enabled'] for k,x in s.items() if isinstance(x,dict) and 'enabled' in x and k not in ['InitialModule','EmissionModule','RotationModule','ColorModule','VelocityModule'])
def scalar(v):assert v['minMaxState']==0;return v['scalar']
i=s['InitialModule'];e=s['EmissionModule'];v=s['VelocityModule'];rotation=s['RotationModule']
assert s['moveWithTransform']==0 and s['scalingMode']==1 and s['simulationSpeed']==1 and not s['looping'] and scalar(s['startDelay'])==0
assert i['size3D']==1 and i['rotation3D']==1 and i['maxNumParticles']==2 and scalar(i['startSpeed'])==0 and scalar(i['gravityModifier'])==0 and i['randomizeRotationDirection']==0
assert [scalar(i[k]) for k in ['startRotationX','startRotationY','startRotation']]==[0,0,0]
assert scalar(e['rateOverTime'])==scalar(e['rateOverDistance'])==0 and e['m_BurstCount']==1
burst=e['m_Bursts'][0];assert burst['time']==0 and scalar(burst['countCurve'])==2 and burst['cycleCount']==1 and burst['probability']==1
assert not v['inWorldSpace'] and rotation['separateAxes']==1
velocity=[scalar(v[k]) for k in ['x','y','z']];angular=[scalar(rotation[k]) for k in ['x','y','curve']]
assert velocity==[0,0,3.5] and angular==[0,0,-6.283185]
assert all(scalar(v[k])==0 for k in ['orbitalX','orbitalY','orbitalZ','orbitalOffsetX','orbitalOffsetY','orbitalOffsetZ','radial']) and scalar(v['speedModifier'])==1
mesh=docs(read('对象002_0.asset'))[4300000][1]['Mesh'];vd=mesh['m_VertexData'];raw=bytes.fromhex(vd['_typelessdata'])
assert vd['m_VertexCount']==72 and len(raw)==72*48 and mesh['m_IndexFormat']==0
assert [(c['offset'],c['dimension']) for c in vd['m_Channels'] if c['dimension']]==[(0,3),(12,3),(24,4),(40,2)]
vertices=[list(struct.unpack_from('<12f',raw,i*48)) for i in range(72)];indices=list(struct.unpack('<180H',bytes.fromhex(mesh['m_IndexBuffer'])))
assert max(indices)<72 and len(mesh['m_SubMeshes'])==1 and mesh['m_SubMeshes'][0]['topology']==0
mat=docs(read('达摩武经A_0.mat'))[2100000][1]['Material'];tex=mat['m_SavedProperties']['m_TexEnvs'][0]['_MainTex']
assert mat['m_Shader']['guid']=='90273b91ae034497a243136ba05af062' and tex['m_Texture']['guid']=='932fd79cecee4d04883b7dd3a76a50f1'
assert vec(tex['m_Scale'],'xy')==[1,1] and vec(tex['m_Offset'],'xy')==[0,0] and mat['m_SavedProperties']['m_Colors']==[]
b=a.skills.read_bytes();assert oid(b)=='0dd5cde58559f31d53077998bb5fbb8b4c1670a0'
row=next(x for x in json.loads(b)['skills'] if x['native']['spellID']==11038);cast=row['casts'];assert len(cast)==1 and cast[0]['casterType']==0 and cast[0]['sfxGo']=='sfx_sl_skr1006_sf|true'
profile=dict(Version=1,UnitySpellId=11038,Effect='sfx_sl_skr1006_sf',Layer='tiaodai',LayerFileId=str(go),SupportedLayers=1,VisibleSourceLayers=6,CasterType=0,SfxGo=cast[0]['sfxGo'],EffectDuration=fx['m_fDuration'],ParticleLifetime=scalar(i['startLifetime']),BurstCount=2,Position=vec(tr['m_LocalPosition']),Rotation=vec(tr['m_LocalRotation'],'xyzw'),StartSize=[scalar(i[k]) for k in ['startSize','startSizeY','startSizeZ']],LocalVelocity=velocity,AngularVelocity=angular[2],Mesh=dict(Guid=r['m_Mesh']['guid'],Vertices=vertices,Indices=indices),Texture='达摩武经A_0.png',SourceGitBlobs=pins)
out=(json.dumps(profile,ensure_ascii=False,separators=(',',':'),allow_nan=False)+'\n').encode()
if a.check:assert a.output.read_bytes()==out,'derived_profile_drift'
else:a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_bytes(out)
print(json.dumps(dict(profileSha256=hashlib.sha256(out).hexdigest(),bytes=len(out),meshVertices=72,meshIndices=180,supportedLayers=1,visibleSourceLayers=6,check=a.check)))
