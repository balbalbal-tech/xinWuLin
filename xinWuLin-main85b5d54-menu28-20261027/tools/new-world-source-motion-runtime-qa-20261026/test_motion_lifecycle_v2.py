import copy,json
from verify_motion_lifecycle_v2 import verify
r={'motionPoseSamples':[],'motionAnimationFinishedEvents':[],'checks':[{'name':n,'passed':True} for n in ('unrelated_respawn_full_HP_snapshot_preserves_active_same_life_corpse','respawned_life_remains_visible_after_old_corpse_timer_and_owner_retire')]}
for e in (100046423,100013349):
 base=dict(actorEntity=e,actorInstanceId=e,source='die_267',cancelled=False,dead=True,request=e,motionLife=1,motionMapEpoch=2,motionConnection=1)
 for t,order in ((.2,1),(.6,2),(1.01,4)):
  r['motionPoseSamples'].append(dict(base,actorVisible=t<1,t=t,frame=order,observationOrder=order,visibilityTransition=t>1,animation=dict(name='death' if t<1 else '',position=t if t<1 else 0,length=1 if t<1 else 0,playing=t<1,playerInstanceId=e)))
 r['motionAnimationFinishedEvents'].append(dict(base,event='animation_finished',clip='death',sourceClipLength=1,runtimeTracks=25,actorVisibleAtSignal=True,deadAtSignal=True,playerInstanceId=e,t=1,frame=3,observationOrder=3))
checks=[]
def test(name,change=None):
 x=copy.deepcopy(r)
 if change:change(x)
 try:verify(x);passed=change is None
 except (AssertionError,KeyError,ValueError,TypeError):passed=change is not None
 checks.append(dict(name=name,passed=passed));assert passed,name
test('real_signal_before_empty_current_animation_hide')
test('empty_animation_no_signal_rejected',lambda x:x.update(motionAnimationFinishedEvents=[]))
test('idle_after_stop_no_signal_rejected',lambda x:(x.update(motionAnimationFinishedEvents=[]),x['motionPoseSamples'][2]['animation'].update(name='idle')))
for key,value in [('motionLife',2),('actorInstanceId',9),('request',9),('motionMapEpoch',3),('motionConnection',2),('playerInstanceId',9),('clip','hurt'),('source','hit_181'),('cancelled',True),('deadAtSignal',False),('actorVisibleAtSignal',False),('observationOrder',5),('frame',5),('t',2),('sourceClipLength',.8),('runtimeTracks',99)]:test('wrong_signal_'+key,lambda x,k=key,v=value:x['motionAnimationFinishedEvents'][0].update({k:v}))
test('still_playing_hidden',lambda x:x['motionPoseSamples'][2]['animation'].update(name='death',playing=True,position=.6,length=1))
test('stopped_death_before_tail',lambda x:x['motionPoseSamples'][2]['animation'].update(name='death',position=.6,length=1))
test('duplicate_finish_ambiguous',lambda x:x['motionAnimationFinishedEvents'].append(copy.deepcopy(x['motionAnimationFinishedEvents'][0])))
print(json.dumps({'status':'PASS','count':len(checks),'checks':checks,'actualEngineProof':False},indent=2))
