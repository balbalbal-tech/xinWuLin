import copy,json,unittest
from pathlib import Path
from validate_nodes import validate,strict
C=json.loads((Path(__file__).resolve().parent/'NODES_CONTRACT.json').read_text())
def sample():
    o=[{'phase':'before_assertion','frame':0,'data':{'label':x,'value':True}} for x in C['orderedLabels']]
    for p,b,c in [('male',1011,'act_j2_m1'),('female',10212,'act_j2_w1')]:
        phases={
          'started':{'body':b,'model':f'res://assets/characters/player_unity_{b}.gltf','clip':c,'tracks':123,'vertices':90,'indices':348,'soundCount':1,'soundPlaying':True,'streamType':'AudioStreamOggVorbis','streamLength':.7},
          'early':{'age':.21,'callbacks':0,'first':[0,0,0,1],'middle':[0,.2,0,.98],'startWorld':[0,0,0],'endWorld':[0,1,0]},
          'cast_point':{'castAge':.67,'age':.67,'callbacks':1,'CastDue':True},
          'tail':{'animationEnd':1,'animationFinished':True,'trailAge':1.01,'trailFinished':True,'activeNodes':0,'callbacks':1,'retirements':0,'clip':'idle'},
          'exit':{'Active':False,'SoundPlaying':False,'ActiveNodeCount':0,'callbacks':1,'retirements':1}}
        for n,d in phases.items():o.append({'phase':p+'_'+n,'frame':0,'data':d})
    o.append({'phase':'trail_native_complete','frame':0,'data':{'checks':9,'actualActor':True,'controlledPoseDeltas':True}})
    return dict(schema='zhanmo-source-nodes-v1',passed=True,error=None,checks=85,assertions=C['orderedLabels'][:],observations=o,**C['scope'])
def raw(r):return json.dumps(r,separators=(',',':')).encode()
def phase(r,n):return next(x['data'] for x in r['observations'] if x['phase']==n)
class Tests(unittest.TestCase):
    def reject(self,change):
        r=sample();change(r)
        with self.assertRaises((ValueError,TypeError,KeyError)):validate(raw(r),C)
    def test_positive(self):self.assertTrue(validate(raw(sample()),C)['passed'])
    def test_failed(self):self.reject(lambda r:r.update(passed=False))
    def test_error(self):self.reject(lambda r:r.update(error='x'))
    def test_scope(self):
        for k,v in C['scope'].items():
            with self.subTest(k=k):self.reject(lambda r:r.update({k:not v}))
    def test_missing_scope(self):self.reject(lambda r:r.pop('actualWire'))
    def test_count_bool(self):self.reject(lambda r:r.update(checks=True))
    def test_labels(self):self.reject(lambda r:r['assertions'].reverse())
    def test_omitted_label(self):self.reject(lambda r:r['assertions'].pop())
    def test_duplicate_label(self):self.reject(lambda r:r['assertions'].__setitem__(1,r['assertions'][0]))
    def test_false_raw_assert(self):self.reject(lambda r:r['observations'][0]['data'].update(value=False))
    def test_raw_assert_order(self):self.reject(lambda r:r['observations'].insert(0,r['observations'].pop(1)))
    def test_missing_phase(self):self.reject(lambda r:r['observations'].pop(85))
    def test_duplicate_phase(self):self.reject(lambda r:r['observations'].append(r['observations'][85]))
    def test_frame_order(self):self.reject(lambda r:r['observations'][0].update(frame=4))
    def test_frame_bool(self):self.reject(lambda r:r['observations'][0].update(frame=True))
    def test_body(self):self.reject(lambda r:phase(r,'female_started').update(body=1011))
    def test_clip(self):self.reject(lambda r:phase(r,'female_started').update(clip='act_j2_m1'))
    def test_vertices(self):self.reject(lambda r:phase(r,'male_started').update(vertices=3))
    def test_sound_false(self):self.reject(lambda r:phase(r,'male_started').update(soundPlaying=False))
    def test_sound_zero(self):self.reject(lambda r:phase(r,'male_started').update(streamLength=0))
    def test_sound_infinite(self):self.reject(lambda r:phase(r,'male_started').update(streamLength=float('inf')))
    def test_nonfinite_pose(self):self.reject(lambda r:phase(r,'male_early').update(middle=[0,float('nan'),0,1]))
    def test_static_pose(self):self.reject(lambda r:phase(r,'male_early').update(middle=[0,0,0,1]))
    def test_early_cast(self):self.reject(lambda r:phase(r,'male_cast_point').update(castAge=.1))
    def test_late_cast(self):self.reject(lambda r:phase(r,'male_cast_point').update(castAge=4))
    def test_short_tail(self):self.reject(lambda r:phase(r,'male_tail').update(animationEnd=.5))
    def test_sound_survives_exit(self):self.reject(lambda r:phase(r,'male_exit').update(SoundPlaying=True))
    def test_callback_repeats(self):self.reject(lambda r:phase(r,'male_exit').update(callbacks=2))
    def test_lifecycle_control(self):self.reject(lambda r:phase(r,'trail_native_complete').update(actualActor=False))
    def test_dup_json(self):
        with self.assertRaises(ValueError):strict(b'{"passed":false,"passed":true}')
    def test_utf8(self):
        with self.assertRaises(ValueError):strict(b'\xff')
    def test_bounded(self):
        with self.assertRaises(ValueError):strict(b' '*(8*1024*1024+1))
if __name__=='__main__':unittest.main()
