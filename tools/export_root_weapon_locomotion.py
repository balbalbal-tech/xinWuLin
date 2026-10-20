#!/usr/bin/env python3
"""Restore the existing named stick/spear locomotion bundle format from fixed Unity clips.
Original full keys/tangents are preserved; the existing runtime performs its declared 30Hz bake.
Usage: export_root_weapon_locomotion.py UNITY_ROOT OUTPUT_LOCOMOTION_DIR [--check]
"""
import argparse,re,json,yaml,hashlib,gzip
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('source',type=Path);p.add_argument('output',type=Path);p.add_argument('--check',action='store_true');a=p.parse_args()
pins={'gun_stand2_m1':'6133e3f0dd699b0b6ee8a610e124ebb5dbf09363','gun_move_m1':'b99f2b146e07ac64aba801b1a98294c313644b5d','gun_walk_m1':'6338c0139936594aec4de0ff6e60df5af68f54f7','q_stand2_m1':'ea4e67f29c895dfcb65a5ae1151721d2a73aeb84','q_move_m1':'1a6225644e24db255e50a09f7225921238b5637f','q_walk_m1':'c784d22ec03731af95264f5d653e9e9db6cb5359'}
audit=[]
for group,prefix in [('stick','gun'),('spear','q')]:
 clips=[]
 for state in ['stand2','move','walk']:
  name=prefix+'_'+state+'_m1';b=(a.source/'Assets/Resources'/(name+'.anim')).read_bytes()
  assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==pins[name]
  c=yaml.safe_load(re.sub(r'^--- !u!74 &7400000\n','',re.sub(r'^%.*\n','',b.decode(),flags=re.M),flags=re.M))['AnimationClip']
  assert c['m_Name']==name and c['m_WrapMode']==2 and c['m_SampleRate']==30 and c['m_Events']==[]
  tracks=[]
  for field,kind,axes in [('m_RotationCurves','rotation','xyzw'),('m_PositionCurves','position','xyz'),('m_ScaleCurves','scale','xyz')]:
   for tr in c[field]:
    keys=[]
    for k in tr['curve']['m_Curve']:
     assert k['weightedMode']==0
     keys.append([k['time'],[k['value'][x]for x in axes],[k['inSlope'][x]for x in axes],[k['outSlope'][x]for x in axes]])
    tracks.append(dict(path=tr['path'],kind=kind,keys=keys))
  expected=129 if name in ['gun_stand2_m1','gun_move_m1'] else 123
  assert len(tracks)==expected and len({(t['path'],t['kind'])for t in tracks})==expected
  duration=max(k[0]for t in tracks for k in t['keys']);assert 0<duration<3
  clips.append(dict(name=name,duration=duration,rate=30,tracks=tracks))
  audit.append(dict(name=name,gitBlob=pins[name],sourceSha256=hashlib.sha256(b).hexdigest(),tracks=len(tracks),keys=sum(len(t['keys'])for t in tracks),keyExtent=duration,serializedStop=c['m_AnimationClipSettings']['m_StopTime'],sourceLegacyWrap=2))
 raw=(json.dumps(dict(version=1,clips=clips),ensure_ascii=False,separators=(',',':'),allow_nan=False)+'\n').encode();output=gzip.compress(raw,mtime=0)
 assert len(raw)<=512*1024 and len(output)<=128*1024
 target=a.output/(group+'-clips.json.gz')
 if a.check:assert target.read_bytes()==output
 else:target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(output)
 audit.append(dict(bundle=target.name,rawBytes=len(raw),bytes=len(output),sha256=hashlib.sha256(output).hexdigest(),check=a.check))
print(json.dumps(audit,ensure_ascii=False,indent=2))
