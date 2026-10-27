#!/usr/bin/env python3
"""Independent source comparison using pinned schema decoder; never runs game code.
Requires retained original workspace inputs. The decoder is shared, comparisons are independent.
"""
import hashlib, importlib.util, json, pathlib, sys
sys.dont_write_bytecode=True
HERE=pathlib.Path(__file__).resolve().parent;ROOT=HERE.parent
p=ROOT/'population-task-acceptance-matrix-20261026/acceptance_catalog.py'
assert hashlib.sha256(p.read_bytes()).hexdigest()=='7ee6f0b05a6b232ec2f1bd0a334c67cfe2c126b33e83b7c282e578c1f3071420'
spec=importlib.util.spec_from_file_location('independent_source_decode',p);a=importlib.util.module_from_spec(spec);sys.modules[spec.name]=a;spec.loader.exec_module(a)
pins,buffers=a.checked_inputs();tables,decode_proof,binary_hashes=a.decode_sources(buffers);population,popsha=a.unwrap_population(buffers)
qs={q['questTypeID']:q for q in tables['quest_prototype']};spawns={r['spawnId']:r for r in tables['creature_spawn']};chars={r['charTypeId']:r for r in tables['char_prototype']};texts={r['stringID']:r for r in tables['string_text_list']};entities={r['entityId']:r for r in population['entities']};byspawn={r['sourceId']:r for r in population['entities'] if r['sourceTable']=='creature_spawn'}
matrix=json.loads((ROOT/'new-world-next-quest-admission-20261026/admission-matrix.json').read_text());facts=json.loads((ROOT/'new-world-quest1202-source-preparation-20261026/evidence/source-facts.json').read_text());checks=[]
def check(name,value,details=None):
 checks.append({'name':name,'passed':bool(value),**({'details':details}if details is not None else{})})
def h(v):return hashlib.sha256(a.canonical(v)).hexdigest()
check('pinned_worlddb_and_844_quests',len(qs)==844 and a.WORLD==matrix['worlddbSha256']==facts['worlddbSha256'])
# Explicit NPC references require both source argument tag and resolved NPC role.
def targets(tag,identity):
 rows=[r for r in spawns.values() if (r['spawnId']==identity if tag==2 else r['entry']==identity)] if tag in (2,4) else []
 return [byspawn[r['spawnId']] for r in rows if r['spawnId'] in byspawn and byspawn[r['spawnId']]['role']=='Npc']
explicit=[]
for q in qs.values():
 cs=q['questConditions'] or []
 if len(cs)!=1 or cs[0]['conditionType']!=1:continue
 c=cs[0];args=c['conditionArgs'] or [];ids=c['conditionIds'] or []
 if args and args[0]in(2,4) and ids and all(targets(args[0],i)for i in ids):explicit.append(q['questTypeID'])
check('exact_28_explicit_candidates',sorted(explicit)==sorted(x['questId']for x in matrix['quests']) and len(explicit)==28)
for x in matrix['quests']:
 q=qs[x['questId']];check('quest_full_row_'+str(x['questId']),q==x['sourceFields'] and h(q)==x['sourceQuestSha256'])
 for role,key in [('publisher','questPublisher'),('verifier','questVerifier')]:
  expected=targets(q[key]['objType'],q[key]['objID']);actual=x['rolesAndConditionTargets'][role]
  check(str(x['questId'])+'_'+role+'_spawn_map_identity',sorted((r['sourceId'],r['prototypeId'],r['clientMapId'])for r in expected)==sorted((r['spawnId'],r['prototypeId'],r['mapId'])for r in actual))
 c=q['questConditions'][0];expected=[r for i in c['conditionIds']for r in targets(c['conditionArgs'][0],i)];actual=x['rolesAndConditionTargets']['condition']
 check(str(x['questId'])+'_condition_spawn_map_identity',sorted((r['sourceId'],r['prototypeId'],r['clientMapId'])for r in expected)==sorted((r['spawnId'],r['prototypeId'],r['mapId'])for r in actual))
old=json.loads((ROOT/'new-world-next-quest-admission-20261026/inputs/explicit-talk-candidates.json').read_text())
check('old27_omits_only686',len(old)==27 and set(explicit)-{r['id']for r in old}=={686})
q400=next(r for r in matrix['quests']if r['questId']==400)
check('400_roles36_condition42_not_admitted',q400['roleMapsAdmitted'] and not q400['allContactMapsAdmitted'] and q400['blockedMapIds']==[42])
for row in facts['quests']:
 q=qs[row['questId']];check('chain_quest_full_row_'+str(row['questId']),q==row['sourceFields'] and h(q)==row['sourceQuestSha256'])
 for g in row['dialogueGroups']:
  expected=sorted((d for d in tables['quest_dialogue']if d['groupId']==g['groupId']),key=lambda d:d['dialogueId'])
  check('dialogue_exact_group_'+str(g['groupId']),expected==[p['sourceFields']for p in g['pages']])
  check('dialogue_CN_text_'+str(g['groupId']),all(texts[(32<<32)+p['sourceFields']['dialogueId']]['stringCN']==p['bodyCN'] for p in g['pages']))
rows=[s for s in spawns.values()if s['entry']==1087];got={r['sourceFields']['spawnId']:r for r in facts['creatureSpawns1087']}
check('all210_original_monster_rows',len(rows)==len(got)==210 and all(got[s['spawnId']]['sourceFields']==s for s in rows))
hashrows=[]
for s in sorted(rows,key=lambda r:r['spawnId']):
 e=byspawn[s['spawnId']];canonical=h(s);binary=binary_hashes['creature_spawn'][s['spawnId']]
 assert e['role']=='Monster'and e['sourceRecordSha256']==binary and got[s['spawnId']]['rawSourceRowSha256']==canonical
 hashrows.append({'spawnId':s['spawnId'],'entityId':e['entityId'],'sourceTable':'creature_spawn','role':e['role'],'prototypeId':e['prototypeId'],'mapId':e['clientMapId'],'binarySerializedSpawnRowSha256':binary,'canonicalDecodedSpawnRowSha256':canonical,'runtimeEntitySourceRecordSha256':e['sourceRecordSha256']})
check('binary_row_hash_equals_runtime_identity_all210',all(r['binarySerializedSpawnRowSha256']==r['runtimeEntitySourceRecordSha256']for r in hashrows))
check('canonical_json_hash_is_distinct_all210',all(r['canonicalDecodedSpawnRowSha256']!=r['binarySerializedSpawnRowSha256']for r in hashrows))
check('prototype1087_exact_full_row',chars[1087]==facts['prototype1087'] and h(chars[1087])==facts['prototype1087Sha256'])
collision=[s for s in tables['staticobject_spawn']if s['entry']==1087]
check('portal201_collision_original_and_projection',collision==facts['staticObjectPrototypeIdCollisions'] and len(collision)==1 and collision[0]['spawnId']==201 and entities[200000201]['role']=='Portal' and entities[200000201]['clientMapId']==3)
q2,q3=qs[1202],qs[1203]
check('1202_exact_chain_target_count',q2['questReqQuests']==[1201] and q2['questConditions'][0]['conditionType']==2 and q2['questConditions'][0]['conditionIds']==[1087] and q2['questConditions'][0]['conditionNum']==3)
check('1203_explorer2_is_not_map2',q3['questReqQuests']==[1202] and q3['questConditions'][0]['conditionType']==8 and q3['questConditions'][0]['conditionIds']==[2] and q3['questConditions'][0]['forNavInfo']=={'objType':1,'objID':2})
(HERE/'source-identity-hash-matrix.json').write_text(json.dumps({'sourceWorlddbSha256':a.WORLD,'schemaRevision':a.SCHEMA,'populationDecodedSha256':popsha,'hashSemantics':'Runtime identity is original serialized binary row hash, not canonical JSON or projected/composite entity hash.','rows':hashrows},ensure_ascii=False,indent=2)+'\n')
result={'status':'PASS'if all(c['passed']for c in checks)else'FAIL','passed':sum(c['passed']for c in checks),'failed':sum(not c['passed']for c in checks),'decoderSharedWithSourceExtraction':True,'comparisonImplementationIndependent':True,'worlddbSha256':a.WORLD,'schemaRevision':a.SCHEMA,'checks':checks,'decodeProof':decode_proof,'runtimeCombatVerified':False}
(HERE/'source-audit.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items()if k not in('checks','decodeProof')}));raise SystemExit(bool(result['failed']))
