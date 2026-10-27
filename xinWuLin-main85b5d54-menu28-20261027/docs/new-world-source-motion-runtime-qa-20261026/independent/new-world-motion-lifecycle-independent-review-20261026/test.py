from pathlib import Path
import importlib.util,copy,json,hashlib
R=Path(__file__).resolve().parent.parent;source=R/'new-world-source-motion-runtime-qa-20261026/verify_motion_lifecycle.py';spec=importlib.util.spec_from_file_location('lifecycle',source);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
def fixture():
 rows=[]
 for e in (100046423,100013349):
  for t,p,visible,playing in [(0,.1,True,True),(500,.6,True,True),(1000,1.,False,False)]:rows.append({'actorEntity':e,'source':'die_267','cancelled':False,'dead':True,'actorVisible':visible,'visibilityTransition':not visible,'t':t,'motionDiagnostic':'source_death','animation':{'name':'death','position':p,'length':1.,'playing':playing}})
 return {'motionPoseSamples':rows,'checks':[{'name':n,'passed':True} for n in ('unrelated_respawn_full_HP_snapshot_preserves_active_same_life_corpse','respawned_life_remains_visible_after_old_corpse_timer_and_owner_retire')]}
checks=[]
def run(name,mutate,expect):
 r=fixture();mutate(r)
 try:m.verify(r);accepted=True;error=''
 except (AssertionError,KeyError,TypeError) as e:accepted=False;error=str(e)
 checks.append({'name':name,'expectedAccept':expect,'accepted':accepted,'passed':accepted==expect,'error':error})
run('baseline',lambda r:None,True)
run('cancelled hidden cannot replace natural',lambda r:[s.update(cancelled=True) for s in r['motionPoseSamples'] if not s['actorVisible']],False)
run('metadata only no visible playback',lambda r:[s['animation'].update(playing=False) for s in r['motionPoseSamples']],False)
run('playing at end still reject',lambda r:[s['animation'].update(playing=True) for s in r['motionPoseSamples'] if not s['actorVisible']],False)
run('visible only after hidden reject',lambda r:[s.update(t=2000) for s in r['motionPoseSamples'] if s['actorVisible']],False)
run('missing unrelated HP check',lambda r:r['checks'].pop(0),False)
run('missing respawn retained check',lambda r:r['checks'].pop(),False)
run('known death stopped before end reject',lambda r:[s['animation'].update(position=.2) for s in r['motionPoseSamples'] if not s['actorVisible']],False)
run('empty reset name before end MUST reject',lambda r:[s['animation'].update(name='',position=0.,length=0.) for s in r['motionPoseSamples'] if not s['actorVisible']],False)
run('idle replacement before end MUST reject',lambda r:[s['animation'].update(name='idle',position=0.,length=1.) for s in r['motionPoseSamples'] if not s['actorVisible']],False)
x={'verifierSha256':hashlib.sha256(source.read_bytes()).hexdigest(),'checks':checks,'passed':sum(c['passed'] for c in checks),'failed':sum(not c['passed'] for c in checks),'scope':'Independent synthetic mutation tests, not engine execution'};(Path(__file__).parent/'results.json').write_text(json.dumps(x,indent=2));print(json.dumps(x,indent=2))
