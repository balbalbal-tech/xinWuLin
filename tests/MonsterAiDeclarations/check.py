import copy,importlib.util,json,pathlib
root=pathlib.Path(__file__).resolve().parents[2];spec=importlib.util.spec_from_file_location('projection',root/'tools/monster_ai_declarations.py');m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
r=m.load(m.PACKAGE/'config/registry.v1.json');s=m.load(m.PACKAGE/'config/source-support.json');before=json.dumps([r,s],sort_keys=True);p=m.projection(r,s);checks=0
def check(value):
 global checks
 assert value;checks+=1
def rejects(action):
 try:action()
 except (ValueError,KeyError):return True
 return False
check(p['runtimeEnabled'] is False);check(p['coverage']=={'rows':6097,'prototypes':64,'maps':31});check(len(p['prototypes'])==64)
original={x['charTypeId']:x for x in s['prototypeRows']}
for row in p['prototypes']:
 source=original[row['prototypeId']]
 for name in m.FIELDS:check(row['declarations'][name]==source[name] and type(row['declarations'][name]) is type(source[name]))
 check(row['sourceOutCombatRevive']==source['charFlags']['isOutCombatRevive'])
q=next(x for x in p['prototypes'] if x['prototypeId']==1183)
check(q['declarations']==dict(aiScriptId=457,senseRadius=0.0,combatRadius=12.0,speedWalk=0.5,speedRun=1.0,minRespawnTime=2000,maxRespawnTime=2000))
for row in r['monsters']:
 observed=m.describe_entity(r,p,row['entityId']);check(observed['spawnRespawn']==row['respawn']);check(observed['prototype']['sourceOutCombatRevive']==row['sourceOutCombatRevive'])
check(any(row['respawn'] and not row['sourceOutCombatRevive'] for row in r['monsters']))
check(rejects(lambda:m.describe_entity(r,p,0)))
changed=copy.deepcopy(s);changed['prototypeRows'][0]['senseRadius']+=1;check(rejects(lambda:m.projection(r,changed)))
changed=copy.deepcopy(r);changed['monsters'][0]['canonicalDecodedPrototypeSha256']='0'*64;check(rejects(lambda:m.describe_entity(changed,p,changed['monsters'][0]['entityId'])))
changed=copy.deepcopy(s);changed['worlddbSha256']='0'*64;check(rejects(lambda:m.projection(r,changed)))
check(json.dumps([r,s],sort_keys=True)==before);check(m.projection(r,s)==p)
print(json.dumps({'passed':True,'checks':checks,'scope':'read-only source declarations and entity linkage; no source decode replay, runtime policy, Host or VM execution'},indent=2))
