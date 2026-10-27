from pathlib import Path
import json,hashlib,yaml,struct,math
import numpy as np
T=Path(__file__).resolve().parents[1];R=T.parent;A=R/'new-world-quest1201-host-20261026/build/client/assets/characters'
expected={'act_k1_m1.anim':'dcdd486c768f17b29bb9867cc4d79f8b9d748761','hit_181.anim':'b909b349442bac6d564148cbc49272ebd0aa7c50','die_267.anim':'574fdfbb350a8b0d11165035654855442dfee66a','act_274.anim':'effaee2a2c99cb2b7c5f828b2eae82e9f3dad11f'}
blob=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest();sha=lambda b:hashlib.sha256(b).hexdigest()
sources={};pins=[]
for name,want in expected.items():
 p=T/'source'/name;b=p.read_bytes()
 if blob(b)!=want and blob(b[:-1])==want:p.write_bytes(b[:-1]);b=b[:-1]
 assert blob(b)==want,name
 sources[name]=yaml.safe_load(b.decode().split('\n',3)[3])['AnimationClip'];pins.append({'path':'Assets/Resources/'+name,'gitBlob':want,'sha256':sha(b),'bytes':len(b),'sourceCommit':'10997606fbcb870f23762487239e6a5fa9f7db72'})
x=sources['act_k1_m1.anim'];tracks=[]
for field,kind,dims in [('m_PositionCurves','Position','xyz'),('m_RotationCurves','Rotation','xyzw'),('m_ScaleCurves','Scale','xyz')]:
 for row in x[field]:
  c=row['curve'];keys=[]
  for k in c['m_Curve']:
   keys.append([k['time']]+[[k[f][a] for a in dims] for f in ['value','inSlope','outSlope']]+[k['weightedMode']]+[[k[f][a] for a in dims] for f in ['inWeight','outWeight']]+[k['tangentMode']])
  tracks.append({'Path':row['path'],'Kind':kind,'PreInfinity':c['m_PreInfinity'],'PostInfinity':c['m_PostInfinity'],'RotationOrder':c['m_RotationOrder'],'Keys':keys})
assert len(tracks)==123 and len({t['Path'] for t in tracks})==41
assert max(k[0] for t in tracks for k in t['Keys'])==1.0666667
model=json.loads((A/'player_unity_1011.gltf').read_text());nodeNames={n.get('name') for n in model['nodes']}
assert all(t['Path'].split('/')[-1] in nodeNames for t in tracks)
idle=next(a for a in model['animations'] if a['name']=='idle'); idleBindings={(model['nodes'][c['target']['node']]['name'],c['target']['path']) for c in idle['channels']}; sourceBindings={(t['Path'].split('/')[-1],{'Position':'translation','Rotation':'rotation','Scale':'scale'}[t['Kind']]) for t in tracks}; assert idleBindings==sourceBindings and len(idle['channels'])==123
assert all(c['target']['node'] not in model['scenes'][model.get('scene',0)]['nodes'] for c in idle['channels'])
data={'Version':1,'UnitySpellId':11001,'AppearanceId':1011,'Clip':'act_k1_m1','SourceKeyExtent':1.0666667,'SerializedStopTime':1,'SampleRate':30,'OriginalGameplayRestored':False,'DefaultStageDurationsMs':[0,667,400,0],'ChannelSound':'quan','PositiveHurtSound':'yjpfqB','OriginalEvents':x['m_Events'],'OriginalClipSettings':x['m_AnimationClipSettings'],'Tracks':tracks}
out=T/'overlay/client/SkillVisual/NewWorldCombat/Source/unarmed-m1.json';old=R/'endurance-camp-host/checkout/client/SkillVisual/Unarmed/Source/unarmed-m1.json'; prior=json.loads(old.read_text()); assert sorted(prior['Tracks'],key=lambda t:(t['Path'],t['Kind']))==sorted(data['Tracks'],key=lambda t:(t['Path'],t['Kind'])); assert all(prior[k]==v for k,v in data.items() if k!='Tracks'); out.write_bytes(old.read_bytes())
# Prove actual GLTF channels change poses, are bounded, and bind to existing nodes/joints; no engine launched.
reports=[];resourcePins=[]
for name in ['player_unity_1011','monster_10019']:
 p=A/(name+'.gltf');g=json.loads(p.read_text());buffers=[(A/b['uri']).read_bytes() for b in g['buffers']]
 for rel in [name+'.gltf']+[b['uri'] for b in g['buffers']]+[im['uri'] for im in g.get('images',[])]:
  b=(A/rel).read_bytes();resourcePins.append({'resource':'res://assets/characters/'+rel,'source':str((A/rel).relative_to(R)),'bytes':len(b),'sha256':sha(b)})
 def access(i):
  a=g['accessors'][i];v=g['bufferViews'][a['bufferView']];dtype={5126:'<f4',5123:'<u2',5125:'<u4'}[a['componentType']];dim={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}[a['type']];base=v.get('byteOffset',0)+a.get('byteOffset',0);stride=v.get('byteStride',np.dtype(dtype).itemsize*dim)
  arr=np.ndarray((a['count'],dim),dtype=dtype,buffer=buffers[v['buffer']],offset=base,strides=(stride,np.dtype(dtype).itemsize)).copy();assert np.isfinite(arr).all();return arr
 joints=set(j for skin in g['skins'] for j in skin['joints'])
 for alias in ['attack','hurt','death']:
  anim=next(a for a in g['animations'] if a['name']==alias);moving=[];bound=[];duration=0;maxDelta=0
  for ch in anim['channels']:
   sampler=anim['samplers'][ch['sampler']];times=access(sampler['input']).flatten();values=access(sampler['output']);node=ch['target']['node'];assert node<len(g['nodes']) and len(times)==len(values) and (np.diff(times)>=0).all();assert sampler.get('interpolation','LINEAR') in ['LINEAR','STEP'];assert g['nodes'][node].get('name','').startswith('Bip001') or g['nodes'][node].get('name','') in ['$wing','$youshou','$zuoshou']
   delta=float(np.max(np.abs(values-values[0])));duration=max(duration,float(times[-1]));maxDelta=max(maxDelta,delta);bound.append(g['nodes'][node]['name'])
   if delta>1e-5:moving.append({'node':g['nodes'][node]['name'],'path':ch['target']['path'],'maxDelta':delta})
  assert moving and duration>0
  reports.append({'model':name,'alias':alias,'tracks':len(anim['channels']),'boundNodes':len(set(bound)),'duration':duration,'changingChannels':len(moving),'maxChannelDelta':maxDelta,'changingExamples':moving[:8],'heroAttackAliasExcludedFromNewUnarmedPlayback':name=='player_unity_1011' and alias=='attack'})
for rel in ['assets/characters/manifest.json','assets/fonts/simhei.ttf']:
 p=A.parents[1]/rel;b=p.read_bytes();resourcePins.append({'resource':'res://'+rel,'source':str(p.relative_to(R)),'bytes':len(b),'sha256':sha(b)})
resourcePins.append({'resource':'res://SkillVisual/NewWorldCombat/Source/unarmed-m1.json','source':str(out.relative_to(R)),'bytes':out.stat().st_size,'sha256':sha(out.read_bytes())})
# Compare Wulai source paths with actual retained skeleton, including explicit missing Nub paths.
w=json.loads((A/'monster_10019.gltf').read_text());names={n.get('name') for n in w['nodes']};missing={}
for clip in ['act_274.anim','hit_181.anim','die_267.anim']:
 paths={r['path'] for f in ['m_PositionCurves','m_RotationCurves','m_ScaleCurves'] for r in sources[clip][f]};missing[clip]=sorted(p for p in paths if p.split('/')[-1] not in names)
assert not missing['act_274.anim'] and len(missing['hit_181.anim'])==7 and len(missing['die_267.anim'])==7
(T/'evidence/source-audit.json').write_text(json.dumps({'sourcePins':pins,'unarmedTracks':123,'unarmedPaths':41,'unarmedAllPathsOnActualRig':True,'unarmedIdleTemplateBijection123':True,'unarmedBindingsExcludeSceneRoot':True,'unarmedKeyExtent':1.0666667,'serializedStopTime':1,'gltfPoseChecks':reports,'wulaiSourceTiming':{name:{'serializedStop':sources[name]['m_AnimationClipSettings']['m_StopTime'],'lastKey':max(k['time'] for field in ['m_PositionCurves','m_RotationCurves','m_ScaleCurves'] for row in sources[name][field] for k in row['curve']['m_Curve'])} for name in ['act_274.anim','hit_181.anim','die_267.anim']},'wulaiUnmatchedSourcePaths':missing,'notes':['No animation event drives damage/death.','Existing sword attack alias is NOT used as empty-hand attack.','Wulai hit/death omit7 Nub paths/21 tracks; retained99 realtracks only.','GLTF pose verification is offline channel/bone evidence, not engine playback.']},ensure_ascii=False,indent=2)+'\n')
(T/'evidence/runtime-resource-pins.json').write_text(json.dumps(resourcePins,indent=2)+'\n')
print('PASS pinned4Unityclips;123originalunarmedcurves map41actualmale1011bones;6GLTFactions dynamic/bound;Wulai7missingNubs explicit;12runtimefilepins')
