import copy,json,sys,tempfile
from pathlib import Path
from coverage import OUT,CLIENT,load_inputs,derive,write,require
from verify import load_fixture,verify_map,verify_all,verify_resource_manifest
f=load_fixture();cases=[]
def good(name,fn):fn();cases.append(dict(name=name,outcome='PASS'))
def bad(name,fn):
    try:fn()
    except (ValueError,KeyError,FileNotFoundError) as e:cases.append(dict(name=name,outcome='REJECTED_AS_REQUIRED',reason=str(e)));return
    raise AssertionError('negative accepted:'+name)
obs=[dict(mapId=m['mapId'],runtimeMapId=m['runtimeMapId'],actorEntityIds=m['expectedActorEntityIds'][:],portalCarrierSpawnIds=m['expectedPortalCarrierSpawnIds'][:],hpEntityIds=m['eligibleEntityIds'][:],healthEntityIds=m['eligibleEntityIds'][:],healthPageCount=m['healthPageCount']) for m in f['maps']]
good('31 exact synthetic scene observations (test fixture NOT actual runtime)',lambda:verify_all(obs,f))
for o in obs:good('exact map '+str(o['mapId']),lambda o=o:verify_map(o,f))
x=copy.deepcopy(obs);x.pop();bad('omit one map',lambda:verify_all(x,f))
x=copy.deepcopy(obs);x.append(x[0]);bad('duplicate map',lambda:verify_all(x,f))
x=copy.deepcopy(obs);x[0]['actorEntityIds'].remove(f['maps'][0]['sourceNpcEntityIds'][0]);bad('delete source NPC but keep counts elsewhere',lambda:verify_all(x,f))
x=copy.deepcopy(obs)
for o,m in zip(x,f['maps']):o['actorEntityIds']=[i for i in o['actorEntityIds'] if i not in m['readonlyEntityIds']]
bad('omit all nine readonly monsters',lambda:verify_all(x,f))
x=copy.deepcopy(obs);x[22]['actorEntityIds'].remove(f['maps'][22]['sourceMonsterEntityIds'][0]);bad('map67 cannot masquerade as sourceMonster0',lambda:verify_all(x,f))
x=copy.deepcopy(obs);x[0]['hpEntityIds'].append(f['maps'][0]['readonlyEntityIds'][0]);bad('readonly monster HP control forbidden',lambda:verify_all(x,f))
x=copy.deepcopy(obs);x[17]['healthEntityIds'].pop();bad('map36 missing health row',lambda:verify_all(x,f))
x=copy.deepcopy(obs);x[17]['healthPageCount']=29;bad('map36 not thirty pages',lambda:verify_all(x,f))
x=copy.deepcopy(obs);x[1]['healthPageCount']=0;bad('eligible0 still one empty page',lambda:verify_all(x,f))
x=copy.deepcopy(obs);x[0]['actorEntityIds'].append(x[0]['actorEntityIds'][0]);bad('duplicate actor node',lambda:verify_all(x,f))
x=copy.deepcopy(obs);x[0]['actorEntityIds'].remove(f['maps'][0]['newGuideEntityIds'][0]);bad('missing NEW guide actor',lambda:verify_all(x,f))
x=copy.deepcopy(obs);x[1]['portalCarrierSpawnIds'].pop(0);bad('missing source portal carrier',lambda:verify_all(x,f))
c,p,r,_,_=load_inputs();good('independent population registry recalculation',lambda:derive(c,p,r))
rc=copy.deepcopy(r);rc['maps'].pop();bad('registry deleted map',lambda:derive(c,p,rc))
pc=copy.deepcopy(p);pc['entities']=[e for e in pc['entities'] if e['entityId']!=f['maps'][0]['sourceNpcEntityIds'][0]];bad('population deleted sourceNPC',lambda:derive(c,pc,r))
rc=copy.deepcopy(r);ro={i for m in f['maps'] for i in m['readonlyEntityIds']};rc['monsters']=[e for e in rc['monsters'] if e['entityId'] not in ro];bad('registry omitted readonly9',lambda:derive(c,p,rc))
rc=copy.deepcopy(r);rc['monsters'][0]['respawn']=not rc['monsters'][0]['respawn'];bad('registry respawn mismatch population',lambda:derive(c,p,rc))
closure=json.loads((OUT/'resource-closure.json').read_text());good('actual physical dependency rehash',lambda:verify_resource_manifest(closure,CLIENT))
x=copy.deepcopy(closure);x['maps'].pop();bad('closure deleted map',lambda:verify_resource_manifest(x,CLIENT))
with tempfile.TemporaryDirectory(prefix='all31-coverage-negative-',dir='/tmp') as d:bad('missing staged dependency is a staging failure',lambda:verify_resource_manifest(closure,d))
write(OUT/'results/tests.json',dict(status='PASS',cases=len(cases),positive=sum(x['outcome']=='PASS' for x in cases),negative=sum(x['outcome']!='PASS' for x in cases),tests=cases,engineRun=False))
print('PASS',len(cases),'cases')
