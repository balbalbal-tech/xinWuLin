#!/usr/bin/env python3
"""Read-only Unity scene AudioSource extraction using existing audio-manifest aliases.
No source code executes; no clips are copied, replaced or re-encoded.
"""
from __future__ import annotations
import argparse, collections, functools, hashlib, json, math
from pathlib import Path
import numpy as np
from convert_characters import COMMIT, guid_index, unity_docs

MAPS=(10009,10027,10039,10041,10086)
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def transform(d):
 q=np.array([d['m_LocalRotation'][k] for k in 'xyzw'],float)
 scale=np.array([d['m_LocalScale'][k] for k in 'xyz'],float)
 position=np.array([d['m_LocalPosition'][k] for k in 'xyz'],float)
 if not all(np.isfinite(v).all() for v in (q,scale,position)):
  raise ValueError('Ambient transform rotation, scale and position must be finite')
 # Scale before normalization to avoid overflow/underflow for finite quaternions.
 magnitude=np.max(np.abs(q))
 if magnitude==0:raise ValueError('Ambient transform rotation must have nonzero length')
 q/=magnitude;q/=np.linalg.norm(q);x,y,z,w=q
 r=np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
 m=np.eye(4);m[:3,:3]=r@np.diag(scale);m[:3,3]=position;return m

def extract_scene(path,source,guids,audio_root,audio_manifest):
 docs=unity_docs(path);go={i:d for i,(t,d) in docs.items() if t==1};trs={i:d for i,(t,d) in docs.items() if t==4};go_transform={d['m_GameObject']['fileID']:i for i,d in trs.items()}
 @functools.lru_cache(None)
 def world(i):
  t=trs[i];parent=t['m_Father']['fileID'];return world(parent)@transform(t) if parent else transform(t)
 @functools.lru_cache(None)
 def active(i):
  t=trs[i];parent=t['m_Father']['fileID'];return bool(go[t['m_GameObject']['fileID']]['m_IsActive']) and (active(parent) if parent else True)
 @functools.lru_cache(None)
 def hierarchy(i):
  t=trs[i];parent=t['m_Father']['fileID'];return (hierarchy(parent)+'/' if parent else '')+go[t['m_GameObject']['fileID']]['m_Name']
 aliases={p:item for item in audio_manifest['files'] for p in [item['source'],*item.get('sourceAliases',[])]};records=[]
 for fid,(typ,d) in docs.items():
  if typ!=82:continue
  gid=d['m_GameObject']['fileID'];tid=go_transform[gid];m=world(tid);pos=m[:3,3].tolist();clipref=d.get('m_audioClip',d.get('m_AudioClip',{}));guid=clipref.get('guid');clip=None;status='empty'
  if guid:
   if guid not in guids:raise ValueError(f'{path.name} AudioSource {fid}: unknown clip GUID {guid}')
   cp=guids[guid];relative=str(cp.relative_to(source));entry=aliases.get(relative)
   if entry is None:raise ValueError(f'Clip not represented by current audio manifest: {relative}')
   output=audio_root/entry['filename'];original_hash=sha(cp);output_hash=sha(output)
   if original_hash!=output_hash or original_hash!=entry['sha256']:raise ValueError(f'Clip hash mismatch: {relative}')
   clip={'guid':guid,'source':relative,'sourceSha256':original_hash,'path':'res://assets/audio/'+entry['filename'],'deliveredSha256':output_hash,'bytes':output.stat().st_size,'isAlias':relative!=entry['source']};status='verified'
  enabled=bool(d.get('m_Enabled',1));isactive=active(tid)
  record={'sourceId':fid,'gameObjectId':gid,'name':go[gid]['m_Name'],'hierarchy':hierarchy(tid),'activeSelf':bool(go[gid]['m_IsActive']),'activeInHierarchy':isactive,'enabled':enabled,'playOnAwake':bool(d.get('m_PlayOnAwake',1)),'mute':bool(d.get('Mute',0)),'loop':bool(d.get('Loop',0)),'volume':float(d.get('m_Volume',1)),'pitch':float(d.get('m_Pitch',1)),'unityWorldPosition':pos,'godotWorldPosition':[pos[0],pos[1],-pos[2]],'worldMatrix':m.ravel().tolist(),'clipStatus':status,'clip':clip,'eligibleOnLoad':bool(enabled and isactive and d.get('m_PlayOnAwake',1) and clip),'spatial':{'minDistance':float(d.get('MinDistance',1)),'maxDistance':float(d.get('MaxDistance',500)),'rolloffMode':int(d.get('rolloffMode',0)),'pan2D':float(d.get('Pan2D',0)),'spatialize':bool(d.get('Spatialize',0)),'spatializePostEffects':bool(d.get('SpatializePostEffects',0)),'dopplerLevel':float(d.get('DopplerLevel',1)),'priority':int(d.get('Priority',128)),'rolloffCurve':d.get('rolloffCustomCurve',{}),'spatialBlendCurve':d.get('panLevelCustomCurve',{}),'spreadCurve':d.get('spreadCustomCurve',{}),'reverbZoneMixCurve':d.get('reverbZoneMixCustomCurve',{})},'sourceComponent':d}
  records.append(record)
 records.sort(key=lambda r:r['sourceId'])
 return {'schemaVersion':1,'sourceCommit':COMMIT,'mapId':int(path.stem.split('_')[0]),'sourceScene':str(path.relative_to(source)),'sourceSceneSha256':sha(path),'coordinateSystem':{'position':'(Unity X, Unity Y, -Unity Z)','runtimeDistance':'XZ player-ground distance; listener/render Y excluded'},'statistics':{'sourceAudioSources':len(records),'verifiedClips':sum(r['clip'] is not None for r in records),'activeEnabled':sum(r['enabled'] and r['activeInHierarchy'] for r in records),'eligibleOnLoad':sum(r['eligibleOnLoad'] for r in records),'muted':sum(r['mute'] for r in records),'looping':sum(r['loop'] for r in records),'inactive':sum(not(r['enabled'] and r['activeInHierarchy']) for r in records)},'sources':records}

def self_test():
 import tempfile, yaml
 with tempfile.TemporaryDirectory(prefix='jianxia-ambient-parser-') as tmp:
  root=Path(tmp);source=root/'source';audio=root/'audio';(source/'Assets/Audio').mkdir(parents=True);audio.mkdir()
  clip=source/'Assets/Audio/original.ogg';clip.write_bytes(b'provenance-fixture-only');dest=audio/'canonical.ogg';dest.write_bytes(clip.read_bytes());guid='1'*32
  manifest={'files':[{'source':'Assets/Audio/canonical.ogg','sourceAliases':['Assets/Audio/original.ogg'],'filename':'canonical.ogg','sha256':sha(clip)}]}
  q={'x':0,'y':2**-.5,'z':0,'w':2**-.5};identity={'x':0,'y':0,'z':0,'w':1}
  curve={'m_Curve':[{'time':0,'value':1,'inSlope':0,'outSlope':0},{'time':1,'value':0,'inSlope':-1,'outSlope':-1}]}
  components=[(1,1,'GameObject',{'m_Name':'Parent','m_IsActive':0}),(1,2,'GameObject',{'m_Name':'Emitter','m_IsActive':1}),
   (4,10,'Transform',{'m_GameObject':{'fileID':1},'m_Father':{'fileID':0},'m_LocalPosition':{'x':10,'y':2,'z':20},'m_LocalRotation':q,'m_LocalScale':{'x':2,'y':2,'z':2}}),
   (4,20,'Transform',{'m_GameObject':{'fileID':2},'m_Father':{'fileID':10},'m_LocalPosition':{'x':3,'y':4,'z':5},'m_LocalRotation':identity,'m_LocalScale':{'x':1,'y':1,'z':1}}),
   (82,30,'AudioSource',{'m_GameObject':{'fileID':2},'m_Enabled':1,'m_audioClip':{'guid':guid,'fileID':8300000},'m_PlayOnAwake':1,'m_Volume':.4,'m_Pitch':1.25,'Loop':1,'Mute':1,'MinDistance':1,'MaxDistance':10,'rolloffMode':2,'rolloffCustomCurve':curve})]
  scene=source/'10009_fixture.unity'
  def run():
   scene.write_text('%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n'+''.join(f'--- !u!{typ} &{fid}\n'+yaml.safe_dump({name:data},sort_keys=False) for typ,fid,name,data in components))
   return extract_scene(scene,source,{guid:clip},audio,manifest)['sources'][0]
  record=run();assert not record['activeInHierarchy'] and not record['eligibleOnLoad'];assert record['activeSelf'];assert np.allclose(record['unityWorldPosition'],[20,10,14]);assert np.allclose(record['godotWorldPosition'],[20,10,-14]);assert record['clip']['isAlias'];assert record['mute'] and record['loop'];assert record['volume']==.4 and record['pitch']==1.25;assert record['spatial']['rolloffCurve']==curve
  components[0][3]['m_IsActive']=1;assert run()['eligibleOnLoad']
  components[-1][3]['m_Enabled']=0;assert not run()['eligibleOnLoad'];components[-1][3]['m_Enabled']=1
  components[-1][3]['m_PlayOnAwake']=0;assert not run()['eligibleOnLoad']
  dest.write_bytes(b'tampered')
  try:run()
  except ValueError as e:assert 'hash mismatch' in str(e)
  else:raise AssertionError('Corrupt delivered alias accepted')
 print('AMBIENT_PARSER_TEST_OK hierarchy rotation/scale/position, inactive ancestor, disabled/play-on-awake, volume/pitch/mute/loop, curves, alias hash/tamper')

def main():
 import sys
 if "--self-test" in sys.argv:self_test();return
 p=argparse.ArgumentParser();p.add_argument('--source',type=Path,required=True);p.add_argument('--audio-root',type=Path,required=True);p.add_argument('--maps',nargs='*',type=int,default=MAPS);args=p.parse_args();source=args.source.resolve();audio=args.audio_root.resolve();manifest=json.loads((audio/'manifest.json').read_text())
 if manifest['sourceCommit']!=COMMIT:raise ValueError('Audio manifest source commit differs')
 guids=guid_index(source);out=audio/'maps';out.mkdir(exist_ok=True);summary=[]
 for mapid in args.maps:
  paths=list((source/'Assets/AssetUse/Scene').glob(f'{mapid}_*.unity'))
  if len(paths)!=1:raise ValueError(f'Expected one source scene for {mapid}, got {len(paths)}')
  result=extract_scene(paths[0],source,guids,audio,manifest);(out/f'{mapid}.json').write_text(json.dumps(result,ensure_ascii=False,indent=2,allow_nan=False)+'\n');summary.append({'mapId':mapid,**result['statistics']})
 print(json.dumps(summary,indent=2))
if __name__=='__main__':main()
