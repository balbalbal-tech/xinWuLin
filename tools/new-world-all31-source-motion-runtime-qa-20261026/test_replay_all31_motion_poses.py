import copy,json
from pathlib import Path
import replay_all31_motion_poses as m
import source_pose_math as math
rows=[json.loads(x) for x in (m.ROOT/'new-world-all31-normal-input-qa-20261026/runs/20261026T224532Z/fresh/wire.jsonl').read_text().splitlines()]
f,_=math.load_fixture();commits,ordered,complete,rejected=m.correlate(rows)
def sample(key,hero,t):
 c=commits[key];r=c['result'];req=c['request'];seq,h,snap=complete[(key[0],r['mapId'],r['mapEpoch'],r['combatInstanceId'],r['combatRevision'])];row=h[req['entityId']];source='act_k1_m1' if hero else 'die_267' if row['hp']==0 else 'hit_181';clip=f['clips'][source];bones={}
 for (name,kind),v in math.expected_pose(clip,t,hero).items():bones.setdefault(name,{'name':name})[kind]=v
 return {'session':key[0],'source':source,'request':key[1],'actorEntity':1 if hero else req['entityId'],'wireSeq':max(seq,c['seq']),'logicalPosition':[0,0,0],'scale':[1,1,1],'cancelled':False,'sampler':{'age':t,'boundTracks':123,'finished':False} if hero else None,'animation':{} if hero else {'name':clip['importedAlias'],'playing':True,'tracks':math.import_contract()['clips'][clip['importedAlias']]['tracks'],'channels':copy.deepcopy(math.import_contract()['clips'][clip['importedAlias']]['channels']),'position':t,'length':1},'skeletons':[{'bones':list(bones.values())}],'nodes':[],'health':{} if hero else row,'dead':False if hero else row['hp']==0,'actorVisible':True,'motionLife':row['lifeId'],'motionGeneration':row['generation'],'motionMapId':req['mapId'],'motionRuntimeMapId':1000000+req['mapId'],'motionMapEpoch':req['mapEpoch'],'motionCombatInstanceId':r['combatInstanceId'],'motionCheckpoint':r['checkpoint'],'motionCombatRevision':r['combatRevision'],'motionConnection':1}
report={'motionPoseSamples':[sample(k,hero,t) for k in ordered if k!=ordered[9] for hero in (True,False) for t in (.1,.3)],'motionLogicalInvariants':[{k:[0,0,0] for k in ['heroBefore','heroAfter','targetBefore','targetAfter']} for _ in range(13)]}
checks=[];m.verify(report,rows);checks.append('synthetic_poses_real_all31_wire_positive')
def bad(name,fn):
 r=copy.deepcopy(report);fn(r)
 try:m.verify(r,rows)
 except (AssertionError,ValueError,KeyError,TypeError):checks.append(name);return
 raise AssertionError('mutation accepted:'+name)
for key,value in [('motionLife',1),('motionGeneration',2),('motionMapId',36),('motionRuntimeMapId',1000036),('motionMapEpoch',999),('motionCombatInstanceId','0'*32),('motionCheckpoint','f'*64),('motionCombatRevision',999),('wireSeq',1),('request',999)]:bad('reject_'+key,lambda r,k=key,v=value:r['motionPoseSamples'][0].__setitem__(k,v))
bad('cancel_tenth_late_receipt_no_owner',lambda r:r['motionPoseSamples'].extend([sample(ordered[9],True,.1),sample(ordered[9],True,.3)]))
bad('metadata_without_real_pose',lambda r:r['motionPoseSamples'][0].__setitem__('skeletons',[]))
bad('forged_health',lambda r:r['motionPoseSamples'][2]['health'].__setitem__('hp',100))
bad('root_position_changed',lambda r:r['motionLogicalInvariants'][0]['heroAfter'].__setitem__(0,.1))
bad('missing_fourth_monster_pose',lambda r:r.__setitem__('motionPoseSamples',[s for s in r['motionPoseSamples'] if s['request']!=ordered[0][1]]))
bad('cancelled_target_cannot_hide_active_clip',lambda r:r['motionPoseSamples'][2].__setitem__('cancelled',True))
out={'status':'PASS','count':len(checks),'checks':checks,'syntheticNotRuntimeEvidence':True};Path(__file__).with_name('all31-motion-oracle-tests.json').write_text(json.dumps(out,indent=2)+'\n');print('PASS',len(checks))
