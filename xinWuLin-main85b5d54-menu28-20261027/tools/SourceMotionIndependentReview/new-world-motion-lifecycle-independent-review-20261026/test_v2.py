from pathlib import Path
import importlib.util,json,hashlib
R=Path(__file__).resolve().parent.parent;source=R/'new-world-source-motion-runtime-qa-20261026/verify_motion_lifecycle_v2.py';spec=importlib.util.spec_from_file_location('v2',source);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
def fixture():
 rows=[];events=[]
 for e in (100046423,100013349):
  owner={'actorEntity':e,'actorInstanceId':e+10,'request':1,'motionLife':1,'motionMapEpoch':2,'motionConnection':1}
  for t,pos,visible,playing,order in [(0,.1,True,True,1),(500,.6,True,True,2),(1000,1.,False,False,4)]:rows.append(owner|{'source':'die_267','cancelled':False,'dead':True,'actorVisible':visible,'visibilityTransition':not visible,'t':t,'frame':order,'observationOrder':order,'animation':{'playerInstanceId':e+20,'name':'death','position':pos,'length':1.,'playing':playing}})
  events.append(owner|{'event':'animation_finished','clip':'death','source':'die_267','cancelled':False,'deadAtSignal':True,'actorVisibleAtSignal':True,'playerInstanceId':e+20,'t':990,'frame':3,'observationOrder':3,'sourceClipLength':1.,'runtimeTracks':25})
 return {'motionPoseSamples':rows,'motionAnimationFinishedEvents':events,'checks':[{'name':n,'passed':True} for n in ('unrelated_respawn_full_HP_snapshot_preserves_active_same_life_corpse','respawned_life_remains_visible_after_old_corpse_timer_and_owner_retire')]}
out=[]
def run(n,fn,expected=False):
 r=fixture();fn(r)
 try:m.verify(r);ok=True;err=''
 except (AssertionError,KeyError,TypeError) as e:ok=False;err=str(e)
 out.append({'name':n,'passed':ok==expected,'accepted':ok,'expected':expected,'error':err})
run('genuine finish baseline',lambda r:None,True)
for name in ('','idle'):
 def change(r,name=name):
  r['motionAnimationFinishedEvents']=[]
  for s in r['motionPoseSamples']:
   if not s['actorVisible']:s['animation'].update(name=name,position=0,length=0)
 run('reset no finish '+repr(name),change)
run('wrong life',lambda r:[e.update(motionLife=2) for e in r['motionAnimationFinishedEvents']])
run('finish after hidden',lambda r:[e.update(observationOrder=5,frame=5,t=1100) for e in r['motionAnimationFinishedEvents']])
run('already hidden at real finish',lambda r:[e.update(actorVisibleAtSignal=False) for e in r['motionAnimationFinishedEvents']])
run('cancelled finish',lambda r:[e.update(cancelled=True) for e in r['motionAnimationFinishedEvents']])
run('wrong player',lambda r:[e.update(playerInstanceId=0) for e in r['motionAnimationFinishedEvents']])
run('duplicate finish',lambda r:r['motionAnimationFinishedEvents'].append(r['motionAnimationFinishedEvents'][0].copy()))
run('still playing at tail',lambda r:[s['animation'].update(playing=True) for s in r['motionPoseSamples'] if not s['actorVisible']])
x={'verifierSha256':hashlib.sha256(source.read_bytes()).hexdigest(),'checks':out,'passed':sum(x['passed'] for x in out),'failed':sum(not x['passed'] for x in out),'scope':'Independent synthetic fixture; real observer signal still requires actual engine run'};(Path(__file__).parent/'results-v2.json').write_text(json.dumps(x,indent=2));print(json.dumps(x,indent=2));assert all(x['passed'] for x in out)
