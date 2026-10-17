#!/usr/bin/env python3
"""Read pinned Unity YAML as data, export all original curves without a gameplay timer."""
from pathlib import Path
import argparse, hashlib, json, math, re, yaml
BLOB='dcdd486c768f17b29bb9867cc4d79f8b9d748761'
SHA='3ab5cadd0cf3ee363ad4221257e38dbd9b7b315169c24b56ebe372b3a1b484e1'
def export(root):
 raw=(root/'client/SkillVisual/Unarmed/Source/act_k1_m1.anim.source').read_bytes()
 assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==BLOB
 assert hashlib.sha256(raw).hexdigest()==SHA
 text=re.sub(r'^%.*\n','',raw.decode(),flags=re.M)
 text=re.sub(r'^--- !u!74 &7400000','---',text,flags=re.M)
 clip=yaml.safe_load(text)['AnimationClip'];settings=clip['m_AnimationClipSettings']
 assert (clip['m_Name'],clip['m_Legacy'],clip['m_SampleRate'],settings['m_StopTime'],settings['m_LoopTime'])==('act_k1_m1',1,30,1,0)
 assert not clip['m_Events']
 tracks=[]
 for field,kind,axes in [('m_RotationCurves','Rotation','xyzw'),('m_PositionCurves','Position','xyz'),('m_ScaleCurves','Scale','xyz')]:
  for c in clip[field]:
   curve=c['curve'];keys=[]
   assert (curve['m_PreInfinity'],curve['m_PostInfinity'],curve['m_RotationOrder'])==(2,2,4)
   for k in curve['m_Curve']:
    assert k['weightedMode']==0 and k['tangentMode']==0
    v=[[float(k[prop][a]) for a in axes] for prop in ['value','inSlope','outSlope','inWeight','outWeight']]
    assert math.isfinite(k['time']) and all(math.isfinite(n) for g in v for n in g)
    keys.append([k['time'],*v[:3],k['weightedMode'],*v[3:],k['tangentMode']])
   assert keys[0][0]==0 and all(a[0]<b[0] for a,b in zip(keys,keys[1:]))
   tracks.append({'Path':c['path'],'Kind':kind,'Keys':keys,'PreInfinity':2,'PostInfinity':2,'RotationOrder':4})
 assert len(tracks)==123 and len({(t['Path'],t['Kind']) for t in tracks})==123
 assert len({t['Path'] for t in tracks})==41 and max(k[0] for t in tracks for k in t['Keys'])==1.0666667
 out={'Version':1,'UnitySpellId':11001,'AppearanceId':1011,'Clip':'act_k1_m1','SourceKeyExtent':1.0666667,'SerializedStopTime':1,'SampleRate':30,'OriginalGameplayRestored':False,'DefaultStageDurationsMs':[0,667,400,0],'ChannelSound':'quan','PositiveHurtSound':'yjpfqB','Tracks':tracks,'OriginalClipSettings':settings,'OriginalEvents':clip['m_Events']}
 return (json.dumps(out,ensure_ascii=False,separators=(',',':'),allow_nan=False)+'\n').encode()
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--root',type=Path,default=Path(__file__).resolve().parents[2]);p.add_argument('--check',action='store_true');a=p.parse_args();b=export(a.root);out=a.root/'client/SkillVisual/Unarmed/Source/unarmed-m1.json'
 if a.check: assert out.read_bytes()==b,'source export drift'
 else: out.write_bytes(b)
 print(json.dumps({'passed':True,'originalTracks':123,'keyExtent':1.0666667,'sourceBlob':BLOB,'jsonSha256':hashlib.sha256(b).hexdigest(),'checkOnly':a.check}))
