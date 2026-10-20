#!/usr/bin/env python3
"""Deterministically preserve the original2336 action including all42 source paths; requires PyYAML.
Usage: export_qiongtu_action.py ORIGINAL.anim OUTPUT.json [--check]
No coordinate conversion, key reduction, resampling, PUA-node omission, or gameplay timing inference.
"""
import argparse, hashlib, json, re
from pathlib import Path
import yaml
p=argparse.ArgumentParser(); p.add_argument('source',type=Path); p.add_argument('output',type=Path); p.add_argument('--check',action='store_true'); a=p.parse_args()
b=a.source.read_bytes(); oid=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
specs={'c622559a00a1a255fa2ef1c2365b61f97098a298':(2336,11802,'skill_gb_2004_m1',973,.8333334,[0,166,166,266],166,598)}
if oid not in specs: raise ValueError('wrong_original_anim')
gs,client,clip,keycount,tail,stages,castoffset,nominalend=specs[oid]
s=re.sub(r'^%.*\n','',b.decode(),flags=re.M); s=re.sub(r'^--- !u!74 &7400000\n','',s,flags=re.M)
c=yaml.safe_load(s)['AnimationClip']; assert c['m_Name']==clip
tracks=[]
for field,kind,axes in [('m_PositionCurves','Position','xyz'),('m_RotationCurves','Rotation','xyzw'),('m_ScaleCurves','Scale','xyz')]:
 for r in c[field]:
  curve=r['curve']; keys=[]
  for k in curve['m_Curve']:
   vec=lambda field:[k[field][x] for x in axes]
   keys.append([k['time'],vec('value'),vec('inSlope'),vec('outSlope'),k['weightedMode'],vec('inWeight'),vec('outWeight'),k['tangentMode']])
  tracks.append(dict(Path=r['path'],Kind=kind,PreInfinity=curve['m_PreInfinity'],PostInfinity=curve['m_PostInfinity'],RotationOrder=curve['m_RotationOrder'],Keys=keys))
assert len(tracks)==126 and len({t['Path'] for t in tracks})==42 and sum(len(t['Keys']) for t in tracks)==keycount
assert max(k[0] for t in tracks for k in t['Keys'])==tail
settings=c['m_AnimationClipSettings']; assert settings['m_StopTime']==1 and settings['m_LoopTime']==0 and c['m_Events']==[]
assert any(t['Path']=='\u3000\ue813\ue811' for t in tracks), 'original_PUA_mesh_path_must_not_be_dropped'
d=dict(Version=1,UnitySpellId=client,GsRootId=gs,AppearanceId=1011,Gender='male',UnitySizeId=1,Clip=c['m_Name'],ModelPath='res://assets/characters/player_unity_1011.gltf',SkeletonName='skeleton_m1',ClipKeyExtent=tail,SerializedClipStopTime=1,PlaybackDurationSeconds=tail,AnimationRatePolicy='CANDIDATE_ONLY NEW 1x full original key extent; source166/166/266 stages do not truncate833.3334ms action; no shared registration or real casting admission yet.',DefaultStageDurationsMs=stages,DefaultNominalCastOffsetMs=castoffset,DefaultNominalEndMs=nominalend,RuntimeStageOverrideVerified=False,CoordinateMapping='Unity position [x,y,z] -> Godot [x,y,-z]; quaternion [x,y,z,w] -> normalize([-x,-y,z,w]); scale unchanged.',OriginalSampleRate=c['m_SampleRate'],OriginalWrapMode=c['m_WrapMode'],OriginalClipSettings=settings,OriginalEvents=c['m_Events'],Tracks=tracks)
out=(json.dumps(d,ensure_ascii=False,separators=(',',':'),allow_nan=False)+'\n').encode()
if a.check: assert a.output.read_bytes()==out,'derived_profile_drift'
else: a.output.parent.mkdir(parents=True,exist_ok=True); a.output.write_bytes(out)
print(json.dumps(dict(originalGitBlob=oid,originalSha256=hashlib.sha256(b).hexdigest(),derivedSha256=hashlib.sha256(out).hexdigest(),bytes=len(out),tracks=126,keys=keycount,check=a.check)))
