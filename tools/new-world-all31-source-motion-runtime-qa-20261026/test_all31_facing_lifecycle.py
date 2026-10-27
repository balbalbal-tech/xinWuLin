import copy,json,math
from pathlib import Path
import test_replay_all31_motion_poses as b
import verify_all31_motion_facing as face
import verify_all31_motion_lifecycle as life
checks=[]
facing={'motionFacingObservations':[]}
for key in b.ordered:
 c=b.commits[key];r=c['result'];q=c['request'];full=b.complete[(key[0],r['mapId'],r['mapEpoch'],r['combatInstanceId'],r['combatRevision'])]
 # Non-identity, nonuniform basis columns. Local target=(1,0,1).
 desired=-3*math.pi/4;before=desired+1;after=desired+.1
 facing['motionFacingObservations'].append({'session':key[0],'request':key[1],'entity':q['entityId'],'cancelledLateReceipt':key==b.ordered[9],'beforeWireSeq':c['seq']-1,'afterWireSeq':full[0],'parentBasis':[[0,0,-2],[0,3,0],[4,0,0]],'parentOrigin':[5,6,7],'targetGlobal':[9,6,5],'targetLocal':[1,0,1],'heroLocal':[0,0,0],'desiredHeading':desired,'facingBefore':[0,before,0],'facingAfter':[0,after,0],'beforeAngularError':1,'afterAngularError':.1,'actualFacingNodePath':'/root/Hero/SourceProjectionPose/Facing'})
lifecycle={'motionPoseSamples':[],'motionAnimationFinishedEvents':[],'checks':[{'name':n,'passed':True} for n in ['unrelated_respawn_full_HP_snapshot_preserves_active_same_life_corpse','respawned_life_remains_visible_after_old_corpse_timer_and_owner_retire']]}
for j,entity in enumerate([100046423,100013349]):
 key=next(k for k in b.ordered if b.commits[k]['request']['entityId']==entity and b.complete[(k[0],b.commits[k]['result']['mapId'],b.commits[k]['result']['mapEpoch'],b.commits[k]['result']['combatInstanceId'],b.commits[k]['result']['combatRevision'])][1][entity]['hp']==0)
 shown=[]
 for i,t in enumerate([.1,.3]):
  s=b.sample(key,False,t);s.update(actorInstanceId=entity+1,observationOrder=j*100+i+1,t=1000*j+int(t*1000),frame=j*100+i+1);s['animation']['playerInstanceId']=entity+2;shown.append(s)
 hidden=copy.deepcopy(shown[-1]);hidden.update(actorVisible=False,visibilityTransition=True,observationOrder=j*100+5,t=1000*j+1200,frame=j*100+5);hidden['animation'].update(playing=False,name='',position=0)
 event={k:hidden[k] for k in life.OWNER};event.update(event='animation_finished',actorEntity=entity,playerInstanceId=entity+2,clip='death',source='die_267',cancelled=False,deadAtSignal=True,actorVisibleAtSignal=True,playingAtSignal=False,wireSeq=hidden['wireSeq'],observationOrder=j*100+4,t=1000*j+1100,frame=j*100+4,runtimeTracks=25,sourceClipLength=1)
 lifecycle['motionPoseSamples']+=shown+[hidden];lifecycle['motionAnimationFinishedEvents'].append(event)
def positive(name,fn,r):fn(r,b.rows);checks.append(name)
def bad(name,fn,r,mutate):
 q=copy.deepcopy(r);mutate(q)
 try:fn(q,b.rows)
 except (AssertionError,ValueError,KeyError,TypeError):checks.append(name);return
 raise AssertionError('accepted '+name)
positive('nonidentity_basis_actual_heading_positive',face.verify,facing);positive('same_stringlife_finish_before_hide_positive',life.verify,lifecycle)
bad('wrong_inverse_parent_basis',face.verify,facing,lambda r:r['motionFacingObservations'][0]['parentBasis'][0].__setitem__(2,-1))
bad('invented_heading',face.verify,facing,lambda r:r['motionFacingObservations'][0].__setitem__('desiredHeading',0))
bad('nonconvergent_actual_facing',face.verify,facing,lambda r:r['motionFacingObservations'][0].update(facingAfter=[0,0,0],afterAngularError=3*math.pi/4))
bad('wrong_cancel_ordinal',face.verify,facing,lambda r:r['motionFacingObservations'][0].__setitem__('cancelledLateReceipt',True))
bad('metadata_node_wrong',face.verify,facing,lambda r:r['motionFacingObservations'][0].__setitem__('actualFacingNodePath','metadata'))
for field,value in [('motionLife',1),('motionMapId',36),('motionCombatInstanceId','0'*32),('motionCheckpoint','0'*64),('motionGeneration',2),('playerInstanceId',999),('actorVisibleAtSignal',False),('playingAtSignal',True),('cancelled',True),('observationOrder',9999)]:bad('bad_finish_'+field,life.verify,lifecycle,lambda r,k=field,v=value:r['motionAnimationFinishedEvents'][0].__setitem__(k,v))
bad('empty_animation_not_finish_proof',life.verify,lifecycle,lambda r:r.__setitem__('motionAnimationFinishedEvents',[]))
bad('hide_while_playing',life.verify,lifecycle,lambda r:r['motionPoseSamples'][2]['animation'].__setitem__('playing',True))
bad('cancelled_hide_not_natural',life.verify,lifecycle,lambda r:r['motionPoseSamples'][2].__setitem__('cancelled',True))
bad('unrelated_HP_check_missing',life.verify,lifecycle,lambda r:r.__setitem__('checks',r['checks'][1:]))
bad('duplicate_finished_event',life.verify,lifecycle,lambda r:r['motionAnimationFinishedEvents'].append(copy.deepcopy(r['motionAnimationFinishedEvents'][0])))
result={'status':'PASS','count':len(checks),'checks':checks,'syntheticNotRuntimeEvidence':True};Path(__file__).with_name('all31-facing-lifecycle-tests.json').write_text(json.dumps(result,indent=2)+'\n');print('PASS',len(checks))
