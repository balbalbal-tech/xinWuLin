import unittest,json,copy,hashlib
import validate_result as v
C=v.CONTRACT
PRODUCER={'Path':'/isolated/tree/client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll','Sha256':'a'*64,'Mvid':'12345678-1234-1234-1234-123456789abc','DiskMvid':'12345678-1234-1234-1234-123456789abc','LoadKind':'godot-byte-loaded-mvid-verified'}
SHA=C['input']['exactSha256']
def standard(group,phase='receipt'):
    o={k:None for k in v.STANDARD};o.update(group=group,phase=phase,stage='wenshu-human-1',sourceClientSkillId=11073,targetId=105004,targetGeneration=1,firstEvent=1,lastEvent=4,cast=True,impact=True,hurt=True,death=False,damageText=True,missText=False,diagnostic='original_visuals_from_saved_instant_result',ChantCount=1,ImpactCount=1,HitSoundCount=1,HurtCount=1,DeathCount=0,DamageTextCount=1,MissTextCount=0,ActiveVisualCount=2,activeSound=1,soundPlaying=True,streamLength=.4092517,soundPath='assets/audio/wscyt.ogg',owner=1,ownerExitBound=True,impactAge=0,actors=[{'id':105004,'instance':'101','model':'res://assets/characters/monster_10019.gltf','clip':'hurt','dead':False,'position':[0,0,0]}]);return o
def fixture(mode='main'):
    cfg=C['modes'][mode];obs=[]
    if mode=='main':
        obs+=[standard('human_nonlethal'),dict(group='human_nonlethal',phase='natural_tail',chantAge=1.,impactAge=1.51,chantDone=True,impactDone=True,soundFinished=True,maxLayers=4,wallMs=1900,hurtStart=[0,0,0,1],hurtMiddle=[.1,0,0,.99],castStart=[0,0,0,1],castMiddle=[.2,0,0,.98],activeVisual=0,activeSound=0,activeText=0)]
        lethal=standard('human_lethal');lethal.update(death=True,hurt=False);obs+=[lethal,standard('human_lethal','after_death'),dict(group='human_lethal',phase='lethal_tail',endAge=1.51,first=[0,0,0,1],middle=[.1,0,0,.99],activeVisual=0,activeSound=0)]
        miss=standard('human_miss');miss.update(impact=False,hurt=False,damageText=False,missText=True,HitSoundCount=0);obs +=[miss,standard('human_miss','miss_tail')]
        multi=standard('three_humanoids');multi['actors']=[{'id':105000+i,'instance':str(100+i),'model':'res://assets/characters/'+('monster_10025.gltf' if i in [1,2,3,5] else 'monster_10019.gltf'),'clip':'idle','dead':False,'position':[0,0,0]} for i in range(1,41)]
        obs +=[multi,standard('three_humanoids','isolated_instances'),dict(group='three_humanoids',phase='three_pose',ids=[105004,105006,105007],actors=['1','2','3'],animations=['4','5','6'],before=[[0,0,0,1]]*3,after=[[.1,0,0,.99],[0,0,0,1],[0,0,0,1]])]
        obs.append(dict(group='three_humanoids',phase='view_respawn',oldId='123',newId='456',activeSound=0,soundPlaying=False,impactFinished=True,sameAdapter=True,unchangedOtherActors=39,generation=2))
        obs +=[standard('replay_retirement') for _ in range(7)]+[standard('replay_retirement','explicit_retirement')]
        for who in ['target','caster']:
            cb=standard('replay_retirement','stale_callback_after_new_owner');cb['HitSoundCount']=2;obs.append(cb)
            ex=standard('replay_retirement',who+'_same_frame_exit');ex.update(activeSound=0,soundPlaying=False,ownerExitBound=False,ActiveVisualCount=0);obs.append(ex)
        anchor=standard('anchor_negative');anchor.update(impact=False,HitSoundCount=0)
        obs +=[copy.deepcopy(anchor) for _ in range(7)]+[standard('anchor_negative',p) for p in ['rabbit_offset','missing_socket','reparented_socket','scaled_target','changed_projection']]
        female=standard('female_negative');female.update(cast=False,impact=False,HitSoundCount=0);obs.append(female)
    else:
        fail=standard('sound_negative');fail.update(impact=False,HitSoundCount=0,activeSound=0,soundPlaying=False,streamLength=None,diagnostic='source_impact_failed:invalid ogg');tail=copy.deepcopy(fail);tail.update(phase='sound_failure_tail',ActiveVisualCount=0);obs=[fail,tail]
    labels=cfg['orderedLabels'];groups=['input']*2+[g for g in cfg['groups'] for _ in C['groups'][g]]+['cleanup']
    return dict(schema=C['producerSchema'],mode=mode,passed=True,error=None,checks=len(labels),assertions=labels,attempts=[dict(group=g,label=l,passed=True) for g,l in zip(groups,labels)],groups=[dict(name=g,passed=True,cleanupComplete=True,error=None) for g in cfg['groups']],observations=obs,failures=[],inputSha256=SHA,producer=PRODUCER,**v.FLAGS)
def raw(x):return json.dumps(x,allow_nan=True).encode()
def run(x,mode='main'):return v.validate(raw(x),mode,SHA,PRODUCER)
class Tests(unittest.TestCase):
    def test_three_positive_modes(self):
        for mode in C['modes']:self.assertTrue(run(fixture(mode),mode)['passed'])
    def test_all_modes_and_original_regression_aggregate(self):
        results={k:run(fixture(k),k) for k in C['modes']};a=results['main'];self.assertTrue(v.aggregate(results,dict(passed=True,checks=30,clientSha256=a['clientSha256'],mvid=a['mvid'],inputSha256=SHA))['passed'])
    def reject(self,change,mode='main'):
        x=fixture(mode);change(x)
        with self.assertRaises(v.Invalid):run(x,mode)
    def test_false_result(self):self.reject(lambda x:x.update(passed=False))
    def test_integer_pass_not_bool(self):self.reject(lambda x:x.update(passed=1))
    def test_partial_labels(self):self.reject(lambda x:x['assertions'].pop())
    def test_reordered_labels(self):self.reject(lambda x:x.update(assertions=list(reversed(x['assertions']))))
    def test_duplicate_labels(self):self.reject(lambda x:x['assertions'].__setitem__(1,x['assertions'][0]))
    def test_failed_attempt(self):self.reject(lambda x:x['attempts'][4].update(passed=False))
    def test_dirty_cleanup(self):self.reject(lambda x:x['groups'][0].update(cleanupComplete=False))
    def test_missing_group(self):self.reject(lambda x:x['groups'].pop())
    def test_other_host_input(self):self.reject(lambda x:x.update(inputSha256='b'*64))
    def test_other_producer(self):
        x=fixture();x['producer']=dict(PRODUCER,Sha256='b'*64)
        with self.assertRaises(v.Invalid):run(x)
    def test_pixel_claim(self):self.reject(lambda x:x.update(renderedPixelsCaptured=True))
    def test_audible_claim(self):self.reject(lambda x:x.update(audibilityVerified=True))
    def test_tcp_claim(self):self.reject(lambda x:x.update(tcp=True))
    def test_infinity(self):self.reject(lambda x:x['observations'][0].update(streamLength=float('inf')))
    def test_nan(self):self.reject(lambda x:x['observations'][1].update(chantAge=float('nan')))
    def test_duplicate_json(self):
        b=raw(fixture()).replace(b'"passed": true',b'"passed": false,"passed": true',1)
        with self.assertRaises(v.Invalid):v.validate(b,'main',SHA,PRODUCER)
    def test_invalid_utf8(self):
        with self.assertRaises(v.Invalid):v.validate(b'\xff','main',SHA,PRODUCER)
    def test_oversized_input(self):
        with self.assertRaises(v.Invalid):v.validate(b' '*4194305,'main',SHA,PRODUCER)
    def test_mismatched_sourceid(self):self.reject(lambda x:x['observations'][0].update(sourceClientSkillId=11070))
    def test_borrowed_sound(self):self.reject(lambda x:x['observations'][0].update(soundPath='assets/audio/lhq.ogg'))
    def test_sound_not_playing(self):self.reject(lambda x:x['observations'][0].update(soundPlaying=False))
    def test_no_actual_stream(self):self.reject(lambda x:x['observations'][0].update(streamLength=None))
    def test_early_impact_tail(self):self.reject(lambda x:x['observations'][1].update(impactAge=.5))
    def test_early_chant_tail(self):self.reject(lambda x:x['observations'][1].update(chantAge=.4))
    def test_unfinished_audio(self):self.reject(lambda x:x['observations'][1].update(soundFinished=False))
    def test_three_layers_only(self):self.reject(lambda x:x['observations'][1].update(maxLayers=3))
    def test_constant_caster_pose(self):self.reject(lambda x:x['observations'][1].update(castMiddle=x['observations'][1]['castStart']))
    def test_constant_hurt_pose(self):self.reject(lambda x:x['observations'][1].update(hurtMiddle=x['observations'][1]['hurtStart']))
    def test_lethal_claims_hurt(self):self.reject(lambda x:x['observations'][2].update(hurt=True))
    def test_miss_has_hit(self):self.reject(lambda x:x['observations'][5].update(impact=True))
    def test_extra_unreviewed_observation(self):self.reject(lambda x:x['observations'].append(dict(group='human_miss',phase='new')))
    def test_missing_observation(self):self.reject(lambda x:x['observations'].pop())
    def test_shared_actor_alias(self):self.reject(lambda x:x['observations'][7]['actors'][1].update(instance=x['observations'][7]['actors'][0]['instance']))
    def test_boolean_actor_id(self):self.reject(lambda x:x['observations'][0]['actors'][0].update(id=True))
    def test_control_pose_mutated(self):self.reject(lambda x:x['observations'][9]['after'].__setitem__(1,[.1,0,0,.99]))
    def test_respawn_sound_survives(self):self.reject(lambda x:next(o for o in x['observations'] if o['phase']=='view_respawn').update(soundPlaying=True))
    def test_respawn_actor_not_replaced(self):self.reject(lambda x:next(o for o in x['observations'] if o['phase']=='view_respawn').update(newId='123'))
    def test_respawn_replaces_bystander(self):self.reject(lambda x:next(o for o in x['observations'] if o['phase']=='view_respawn').update(unchangedOtherActors=38))
    def test_anchor_fails_open(self):self.reject(lambda x:next(o for o in x['observations'] if o['group']=='anchor_negative').update(impact=True))
    def test_same_frame_sound_survives(self):self.reject(lambda x:next(o for o in x['observations'] if o['phase']=='target_same_frame_exit').update(activeSound=1))
    def test_old_callback_stops_new_owner(self):self.reject(lambda x:next(o for o in x['observations'] if o['phase']=='stale_callback_after_new_owner').update(soundPlaying=False))
    def test_female_borrows_male(self):self.reject(lambda x:x['observations'][-1].update(cast=True))
    def test_bad_sound_blocks_feedback(self):self.reject(lambda x:x['observations'][0].update(hurt=False),'sound-invalid')
    def test_bad_sound_partial_impact(self):self.reject(lambda x:x['observations'][0].update(impact=True),'sound-invalid')
    def test_mode_swap(self):
        with self.assertRaises(v.Invalid):run(fixture('sound-missing'),'sound-invalid')
    def test_aggregate_missing_mode(self):
        with self.assertRaises(v.Invalid):v.aggregate({}, {})
    def test_aggregate_no_original30(self):
        with self.assertRaises(v.Invalid):v.aggregate({k:run(fixture(k),k) for k in C['modes']},{})
if __name__=='__main__':unittest.main()
