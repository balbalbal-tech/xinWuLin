"""Pure QA verifier. Compare actual scene nodes and full admitted health observations, not metadata claims."""
from pathlib import Path
import json
from coverage import require, canonical, digest, MAP_IDS
DEFAULT=Path(__file__).resolve().parents[1]/'expected-coverage.json'

def load_fixture(path=DEFAULT):
    f=json.loads(Path(path).read_text());require(f['schema']=='NEW-all31-independent-source-coverage-v1','fixture_schema')
    require(f['mapIds']==MAP_IDS and [x['mapId'] for x in f['maps']]==MAP_IDS,'fixture_map_scope')
    return f

def exact_ids(actual,expected,label):
    require(isinstance(actual,list) and all(type(v)==int and v>0 for v in actual),label+':integer_id_list_required')
    require(len(actual)==len(set(actual)),label+':duplicate_ids')
    a=set(actual);e=set(expected)
    require(a==e,label+':set_mismatch:missing='+str(sorted(e-a)[:16])+':extra='+str(sorted(a-e)[:16]))

def verify_map(observation,fixture=None):
    """Required: mapId/runtimeMapId/actorEntityIds/portalCarrierSpawnIds/hpEntityIds/healthEntityIds/healthPageCount.
    Actor ids include hero1, all source NPC/Monster including readonly9, and one NEW guide.
    hpEntityIds means actors with an existing admitted combat HP control, not current visible/HP>0 set.
    healthEntityIds must come from a fully admitted 63029 page set. Does not replace wire hash validation.
    """
    f=fixture or load_fixture();mid=observation['mapId'];rows=[m for m in f['maps'] if m['mapId']==mid]
    require(len(rows)==1,'observation_unknown_map');m=rows[0]
    require(observation['runtimeMapId']==m['runtimeMapId'],'runtime_map_identity')
    for actual,expected in [('actorEntityIds','expectedActorEntityIds'),('portalCarrierSpawnIds','expectedPortalCarrierSpawnIds'),('hpEntityIds','eligibleEntityIds'),('healthEntityIds','eligibleEntityIds')]:exact_ids(observation[actual],m[expected],f'map{mid}:{actual}')
    require(type(observation['healthPageCount'])==int and observation['healthPageCount']==m['healthPageCount'],'health_page_count')
    # Extra role observations, when supplied, are exact and cannot silently weaken mandatory raw node checks.
    for key in ['sourceNpcEntityIds','sourceMonsterEntityIds','sourcePortalSpawnIds','newGuideEntityIds','eligibleEntityIds','readonlyEntityIds','respawnEntityIds']:
        if key in observation:exact_ids(observation[key],m[key],f'map{mid}:{key}')
    return dict(status='PASS',mapId=mid,actors=len(m['expectedActorEntityIds']),sourceNpc=len(m['sourceNpcEntityIds']),sourceMonster=len(m['sourceMonsterEntityIds']),readonly=len(m['readonlyEntityIds']),healthPages=m['healthPageCount'])

def verify_all(observations,fixture=None):
    f=fixture or load_fixture();require(isinstance(observations,list),'observations_array')
    exact_ids([x['mapId'] for x in observations],MAP_IDS,'observed_maps')
    return [verify_map(x,f) for x in observations]

def verify_resource_manifest(closure,project_root):
    """Re-hash every consumed file under a physical client root. No source-existence claims."""
    root=Path(project_root).resolve();checked={}
    require([m['mapId'] for m in closure['maps']]==MAP_IDS,'closure_map_scope')
    for m in closure['maps']:
        require(digest(canonical(m['files']))==m['closureSha256'],'closure_digest')
        for row in m['files']:
            rel=row['resource'];require(rel.startswith('res://assets/') and '..' not in rel and '\\' not in rel,'closure_resource_path')
            if rel in checked:require(checked[rel]==row,'closure_conflicting_file');continue
            p=root/rel[6:];require(p.is_file() and not p.is_symlink(),'staging_dependency_missing:'+rel)
            b=p.read_bytes();require(len(b)==row['bytes'] and digest(b)==row['sha256'],'staging_dependency_pin:'+rel);checked[rel]=row
    return dict(status='PASS_STATIC_PHYSICAL_DEPENDENCIES',uniqueFiles=len(checked),engineAcceptance='NOT_RUN')

if __name__=='__main__':
    import argparse
    parser=argparse.ArgumentParser();parser.add_argument('observations',type=Path);a=parser.parse_args()
    print(json.dumps(verify_all(json.loads(a.observations.read_text())),indent=2))
