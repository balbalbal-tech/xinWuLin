"""Artificial consumer fixtures only. Never runtime or Host acceptance evidence."""
import copy,json,unittest
import validate_luohan_jiaye as v
P={'Path':'/artificial/client/Jianxia2.Client.dll','Sha256':'b'*64,'Mvid':'12345678-1234-1234-1234-123456789abc','DiskMvid':'12345678-1234-1234-1234-123456789abc','LoadKind':'godot-byte-loaded-mvid-verified'}
SHA='a'*64
def fixture():
    c=v.CONTRACT;r={'schema':c['producerSchema'],'passed':True,'error':None,'checks':104,'assertions':c['orderedLabels'][:],'attempts':[{'group':x.split('.')[0],'label':x,'passed':True} for x in c['orderedLabels']], 'groups':[{'name':g,'passed':True,'cleanupComplete':True,'error':None} for g in c['groups']],'observations':[],'failures':[],'inputSha256':SHA,'producer':P.copy(),**c['scope']};stage=0
    for g in c['groups']:
        k=int(g[2:4]);kind=g[5:];receipt=0;old_id=None;stage+=1
        for phase in v.PHASES[kind]:
            if phase=='original_audio':o={'group':g,'phase':phase,'path':v.SOUND[k][0],'sha256':v.SOUND[k][1],'length':.36,'actualLength':.36,'playing':True}
            elif phase=='natural_tail':o={'group':g,'phase':phase,'impactEnd':1.51,'chantEnd':.4666667 if k==35 else .6,'soundDone':True,'particles':8 if k==35 else 6,'start':[0,0,0,1],'middle':[.1,0,0,.99],'castStart':[0,0,0,1],'castMiddle':[.2,0,0,.98],'activeVisual':0,'activeSound':0,'activeText':0,'targetDead':kind=='human_lethal','targetClip':'death' if kind=='human_lethal' else 'idle'}
            elif phase=='new_life':o={'group':g,'phase':phase,'oldInstance':old_id,'newInstance':str(stage*10+3),'generation':2,'hitSoundCount':2,'activeSound':1,'sameAdapter':True,'syntheticGenerationSnapshot':True}
            else:
                if phase=='receipt':
                    receipt+=1
                    if receipt==2 and kind!='generation_retirement':stage+=1
                positive=kind not in ('human_miss','wrong_socket_position','wrong_socket_parent','female_boundary');new_life=kind=='generation_retirement' and receipt==2
                target=str(stage*10+(3 if new_life else 2));old_id=old_id or target
                o={key:None for key in v.STANDARD};o.update(group=g,phase=phase,skill=k,stage=f'luohan-jiaye-human-{stage}',sourceClientSkillId=(11069 if k==35 else 11070) if phase in ('receipt','stale_owner_callback') else None,targetGeneration=(2 if new_life else 1) if phase in ('receipt','stale_owner_callback') else None,firstEvent=5 if new_life else 1,lastEvent=8 if new_life else 4,
                    soundPath=v.SOUND[k][0],socketPath='$hit/0' if k==35 else '$hit/1',casterInstance=str(stage*10+1),targetInstance=target,casterModel=v.FEMALE if kind=='female_boundary' else v.MALE,targetModel=v.RABBIT if kind=='rabbit_regression' else v.HUMAN,targetId=105001 if kind=='rabbit_regression' else 105004,targetDead=kind=='human_lethal',targetClip='death' if kind=='human_lethal' else 'idle',soundPlaying=False,impactOwnSocket=False)
                o.update({n:0 for n in v.COUNTS})
                if phase in ('receipt','stale_owner_callback'):
                    o.update(cast=kind!='female_boundary',impact=positive,hurt=kind not in ('human_miss','human_lethal'),death=kind=='human_lethal',damageText=kind!='human_miss',missText=kind=='human_miss',HitSoundCount=2 if new_life else int(positive),activeSound=int(positive),soundPlaying=positive,ownerExitCount=int(positive))
                    if positive:
                        o.update(impactAge=0,impactOwnSocket=True,socketParent='$hit',placement=f'gs{k}-monster10019-original-hit{0 if k==35 else 1}-v1',impactPosition=[0,0,0],socketPosition=[0,0,0] if k==35 else [0,.642,0],streamLength=.36)
                        if kind=='rabbit_regression':o.update(placement='new-monster10025-hit-anchor-v1' if k==35 else 'new-gs36-rabbit-hit1-anchor-v1',impactPosition=[-.7100001,-.37,.050000012] if k==35 else [0,-.30000004,.208],socketPosition=[0,.0076,-.0255] if k==35 else [0,.0394,0])
                if phase=='after_natural_audio':o.update(ownerExitCount=1,impactAge=.4,impactOwnSocket=True)
            r['observations'].append(o)
    return r
def dump(r):return json.dumps(r).encode()
def first(r,phase,kind=None):return next(o for o in r['observations'] if o['phase']==phase and (kind is None or o['group'].endswith(kind)))
class ConsumerTests(unittest.TestCase):
    def test_positive_artificial_fixture(self):self.assertEqual(v.validate(dump(fixture()),SHA,P)['checks'],104)
    def test_counterexamples(self):
        def change(key,value):return lambda r:r.__setitem__(key,value)
        def obs(phase,key,value,kind=None):return lambda r:first(r,phase,kind).__setitem__(key,value)
        mutations=[change('passed',False),change('checks',103),change('checks',True),change('inputSha256','c'*64),change('tcp',True),change('audibilityVerified',True),change('practice10001RuntimeVerified',True),change('failures',['oops']),change('error','oops'),lambda r:r['assertions'].reverse(),lambda r:r['attempts'].pop(),lambda r:r['groups'].pop(),lambda r:r['groups'][0].__setitem__('cleanupComplete',False),lambda r:r['producer'].__setitem__('Mvid','0'*36),lambda r:r['observations'].reverse(),lambda r:r['observations'].pop(),obs('receipt','sourceClientSkillId',11073),obs('receipt','targetGeneration',True),obs('receipt','HitSoundCount',2),obs('receipt','impactPosition',[0,.1,0]),obs('receipt','impactOwnSocket',False),obs('receipt','targetModel',v.RABBIT),obs('receipt','casterModel',v.MALE,'female_boundary'),obs('receipt','soundPlaying',True,'human_miss'),obs('receipt','impact',True,'wrong_socket_parent'),obs('original_audio','sha256','c'*64),obs('original_audio','actualLength',.5),obs('natural_tail','particles',4),obs('natural_tail','impactEnd',1.4),obs('natural_tail','soundDone',False),obs('new_life','sameAdapter',False),obs('new_life','syntheticGenerationSnapshot',False),obs('stale_owner_callback','soundPlaying',False),obs('after_natural_audio','ownerExitCount',0),obs('after_audio_same_frame_exit','ActiveVisualCount',1),obs('receipt','placement','gs35-monster10019-original-hit0-v1','rabbit_regression')]
        for i,mutate in enumerate(mutations):
            with self.subTest(index=i):
                r=fixture();mutate(r)
                with self.assertRaises(v.Invalid):v.validate(dump(r),SHA,P)
        self.assertEqual(len(mutations),36)
    def test_duplicate_key(self):
        raw=dump(fixture()).replace(b'{',b'{"passed":false,',1)
        with self.assertRaises(v.Invalid):v.validate(raw,SHA,P)
    def test_nonfinite(self):
        r=fixture();first(r,'natural_tail')['impactEnd']=float('nan')
        with self.assertRaises(v.Invalid):v.validate(dump(r),SHA,P)
    def test_wrong_expected_producer(self):
        p=P.copy();p['Sha256']='c'*64
        with self.assertRaises(v.Invalid):v.validate(dump(fixture()),SHA,p)
if __name__=='__main__':unittest.main()
