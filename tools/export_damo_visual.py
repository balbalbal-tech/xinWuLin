#!/usr/bin/env python3
"""Deterministically preserve original skill_sl_1006_m1 curves; requires PyYAML.
Usage: export_damo_visual.py ORIGINAL.anim OUTPUT.json [--check]
No coordinate conversion, key reduction, resampling, or gameplay timing inference.
"""
import argparse, hashlib, json, re
from pathlib import Path
import yaml
p=argparse.ArgumentParser(); p.add_argument('source',type=Path); p.add_argument('output',type=Path); p.add_argument('--check',action='store_true'); a=p.parse_args()
b=a.source.read_bytes(); oid=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
if oid!='09af7a36e8f6dd31cb5b520025872c2bc807bf0a': raise ValueError('wrong_original_anim')
s=re.sub(r'^%.*\n','',b.decode(),flags=re.M); s=re.sub(r'^--- !u!74 &7400000\n','',s,flags=re.M)
c=yaml.safe_load(s)['AnimationClip']; assert c['m_Name']=='skill_sl_1006_m1'
tracks=[]
for field,kind,axes in [('m_PositionCurves','Position','xyz'),('m_RotationCurves','Rotation','xyzw'),('m_ScaleCurves','Scale','xyz')]:
 for r in c[field]:
  curve=r['curve']; keys=[]
  for k in curve['m_Curve']:
   vec=lambda field:[k[field][x] for x in axes]
   keys.append([k['time'],vec('value'),vec('inSlope'),vec('outSlope'),k['weightedMode'],vec('inWeight'),vec('outWeight'),k['tangentMode']])
  tracks.append(dict(Path=r['path'],Kind=kind,PreInfinity=curve['m_PreInfinity'],PostInfinity=curve['m_PostInfinity'],RotationOrder=curve['m_RotationOrder'],Keys=keys))
assert len(tracks)==123 and len({t['Path'] for t in tracks})==41 and sum(len(t['Keys']) for t in tracks)==1308
assert max(k[0] for t in tracks for k in t['Keys'])==1.3000001
settings=c['m_AnimationClipSettings']; assert settings['m_StopTime']==1 and settings['m_LoopTime']==0 and c['m_Events']==[]
d=dict(Version=1,UnitySpellId=11038,GsRootId=31,AppearanceId=1011,Gender='male',UnitySizeId=1,Clip=c['m_Name'],ModelPath='res://assets/characters/player_unity_1011.gltf',SkeletonName='skeleton_m1',ClipKeyExtent=1.3000001,SerializedClipStopTime=1,PlaybackDurationSeconds=1.3000001,AnimationRatePolicy='NEW 1x source sampling through the preserved1.3000001-second key extent; serializedStop1 is recorded separately and does not truncate the tail. Actual matching197 may retire the action; no local hit or stage callback.',DefaultStageDurationsMs=[0,466,400,433],DefaultNominalCastOffsetMs=466,DefaultNominalEndMs=1299,RuntimeStageOverrideVerified=False,CoordinateMapping='Unity position [x,y,z] -> Godot [x,y,-z]; quaternion [x,y,z,w] -> normalize([-x,-y,z,w]); scale unchanged.',OriginalSampleRate=c['m_SampleRate'],OriginalWrapMode=c['m_WrapMode'],OriginalClipSettings=settings,OriginalEvents=c['m_Events'],Tracks=tracks)
out=(json.dumps(d,ensure_ascii=False,separators=(',',':'),allow_nan=False)+'\n').encode()
if a.check: assert a.output.read_bytes()==out,'derived_profile_drift'
else: a.output.parent.mkdir(parents=True,exist_ok=True); a.output.write_bytes(out)
print(json.dumps(dict(originalGitBlob=oid,originalSha256=hashlib.sha256(b).hexdigest(),derivedSha256=hashlib.sha256(out).hexdigest(),bytes=len(out),tracks=123,keys=1308,check=a.check)))
