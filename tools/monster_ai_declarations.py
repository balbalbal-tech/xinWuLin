"""Read-only retained source declarations. Never a runtime admission or behavior policy."""
import argparse,hashlib,importlib.util,json,math,pathlib
ROOT=pathlib.Path(__file__).resolve().parents[1]
PACKAGE=ROOT/'server-business/All31MonsterRegistry'
_spec=importlib.util.spec_from_file_location('_monster_source_validation',PACKAGE/'tools/validate_source.py')
_validation=importlib.util.module_from_spec(_spec);_spec.loader.exec_module(_validation)
FIELDS=('aiScriptId','senseRadius','combatRadius','speedWalk','speedRun','minRespawnTime','maxRespawnTime')
def projection(registry,support):
    if registry["worlddbSha256"]!=support["worlddbSha256"]:raise ValueError("source_world_mismatch")
    coverage=_validation.validate(registry,support)
    rows=[]
    for p in sorted(support['prototypeRows'],key=lambda x:x['charTypeId']):
        values={name:p[name] for name in FIELDS}
        for name,value in values.items():
            if type(value) not in (int,float) or not math.isfinite(value):raise ValueError('nonfinite_or_nonnumeric:'+name)
        for name in ('aiScriptId','minRespawnTime','maxRespawnTime'):
            if type(values[name]) is not int or not 0<=values[name]<=0xffffffff:raise ValueError('source_uint32:'+name)
        flag=p['charFlags']['isOutCombatRevive']
        if type(flag) is not bool:raise ValueError('source_bool:isOutCombatRevive')
        rows.append(dict(prototypeId=p['charTypeId'],binaryPrototypeRowSha256=support['binaryPrototypeRowHashes'][str(p['charTypeId'])],canonicalDecodedPrototypeSha256=_validation.sha(p),declarations=values,sourceOutCombatRevive=flag))
    return dict(version=1,kind='source-declarations-only-not-runtime',runtimeEnabled=False,coverage=coverage,worlddbSha256=registry["worlddbSha256"],registryCanonicalSha256=_validation.sha(registry),
        units='No conversion inferred for source radius, speed or respawn-time fields.',
        boundaries='aiScriptId is an identifier, not an executed script; OutCombatRevive is distinct from spawn Respawn; no attack, chase, cooldown or respawn policy changes.',
        prototypes=rows)
def describe_entity(registry,projected,entity_id):
    matches=[r for r in registry['monsters'] if r['entityId']==entity_id]
    if len(matches)!=1:raise ValueError('unknown_or_ambiguous_source_entity')
    row=matches[0];p=next(p for p in projected['prototypes'] if p['prototypeId']==row['prototypeId'])
    if row['canonicalDecodedPrototypeSha256']!=p['canonicalDecodedPrototypeSha256'] or row['binaryPrototypeRowSha256']!=p['binaryPrototypeRowSha256']:raise ValueError('entity_projection_source_mismatch')
    return dict(kind=projected['kind'],runtimeEnabled=False,units=projected['units'],boundaries=projected['boundaries'],entityId=entity_id,mapId=row['mapId'],spawnId=row['spawnId'],spawnRespawn=row['respawn'],prototype=p)
def unique(pairs):
    result={}
    for k,v in pairs:
        if k in result:raise ValueError('duplicate_json_key')
        result[k]=v
    return result
def load(path):
    with path.open('rb') as f:data=f.read(16*1024*1024+1)
    if len(data)>16*1024*1024:raise ValueError('NEW_diagnostic_input_budget')
    return json.loads(data,object_pairs_hook=unique,parse_constant=lambda x:(_ for _ in ()).throw(ValueError('nonfinite_json')))
def main():
    p=argparse.ArgumentParser();p.add_argument('--entity',type=int);args=p.parse_args()
    registry=load(PACKAGE/'config/registry.v1.json');support=load(PACKAGE/'config/source-support.json')
    result=projection(registry,support)
    if args.entity is not None:result=describe_entity(registry,result,args.entity)
    print(json.dumps(result,ensure_ascii=False,sort_keys=True,indent=2,allow_nan=False))
if __name__=='__main__':main()
