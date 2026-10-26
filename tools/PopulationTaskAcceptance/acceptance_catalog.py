#!/usr/bin/env python3
"""Pinned static preparation, not a NEW Host runtime registration or quest executor.

build prints a versioned data-only catalog. validate rebuilds pinned source truth.
No engine/listener/save/Git mutation, no source Lua/C# execution, no guessed IDs.
"""
from __future__ import annotations
from collections import Counter,defaultdict
from pathlib import Path
import argparse,base64,gzip,hashlib,importlib.util,io,json,re,sys
ROOT=Path(__file__).resolve().parent
WORKSPACE=ROOT.parent
PROJECT=Path('semantic-integration-20261025/src')
CURRENT='561a84f4f59c36fcabc4d3a54ef41080042a53d5'
WORLD='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
SCHEMA='28a9d045635b830e32b03ef55364de13c1c4f6d8'
class Rejected(ValueError):pass
def require(ok,why):
 if not ok:raise Rejected(why)
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def unique(pairs):
 out={}
 for k,v in pairs:require(k not in out,'duplicate_json_key:'+k);out[k]=v
 return out
def parse(b):return json.loads(b,object_pairs_hook=unique,parse_constant=lambda _:(_ for _ in ()).throw(Rejected('nonfinite_json')))
def canonical(v):return json.dumps(v,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False).encode()
def bounded(path,limit=32*1024*1024):
 with Path(path).open('rb') as f:b=f.read(limit+1)
 require(len(b)<=limit,'read_budget');return b
def read_catalog(path):
 b=bounded(path)
 if str(path).endswith('.gz'):
  with gzip.GzipFile(fileobj=io.BytesIO(b)) as f:b=f.read(32*1024*1024+1)
  require(len(b)<=32*1024*1024,'catalog_expansion_budget')
 return parse(b)
def checked_inputs():
 pins=parse(bounded(ROOT/'input-pins.json'));buffers={}
 for root,rows in [(WORKSPACE,pins['workspaceInputs']),(ROOT,pins['localInputs'])]:
  for row in rows:
   p=root/row['path'];require(p.is_file() and not p.is_symlink(),'missing_or_symlink:'+row['path']);b=bounded(p)
   require((len(b),sha(b),blob(b))==(row['bytes'],row['sha256'],row['gitBlob']),'input_pin:'+row['path']);buffers[str(p)]=b
 return pins,buffers
def get(buffers,relative):return buffers[str(WORKSPACE/relative)]
def by_unique(rows,key):
 d={}
 for row in rows:require(row[key] not in d,'duplicate_source_key:'+key);d[row[key]]=row
 return d

def decode_sources(buffers):
 decoder=WORKSPACE/'map-source-linkage-20261025/decoder.py'
 require(blob(buffers[str(decoder)])=='55d4d00c5d26bab549cc598d2a311576e3bec233','decoder_pin')
 sys.dont_write_bytecode=True;spec=importlib.util.spec_from_file_location('acceptance_pinned_decoder',decoder);m=importlib.util.module_from_spec(spec);sys.modules[spec.name]=m;spec.loader.exec_module(m)
 schema=m.Schemas(ROOT/'schema-root');world=get(buffers,'map-source-linkage-20261025/inputs/worlddb.bin');require(sha(world)==WORLD and len(world)==3607550,'world_pin')
 wanted={'map_info','creature_spawn','char_prototype','staticobject_spawn','sobj_prototype','teleport_point','string_text_list','auto_npc_function','quest_prototype','quest_dialogue'}
 tables={};proof=[];hashes={}
 for block in m.indexed_blocks(world):
  name=block['name']
  if name not in wanted:continue
  require(name not in tables,'duplicate_table');s=schema.tables[name];rows,receipt=m.decode_table(block['data'],s,schema,name);tables[name]=rows
  proof.append(dict(table=name,offset=block['offset'],storedSha256=sha(block['data']),**receipt))
  if name in {'creature_spawn','staticobject_spawn'}:
   raw,_=m.decompress(block['data'],name);reader=m.Reader(raw);require(reader.uint7()==len(rows),'row_count');hashes[name]={}
   for row in rows:
    start=reader.pos;require(schema.read(s,reader)==row,'row_reread');hashes[name][row[s.key]]=sha(raw[start:reader.pos])
   reader.eof()
 require(set(tables)==wanted,'source_tables_missing')
 return tables,proof,hashes

def unwrap_population(buffers):
 envelope=parse(get(buffers,PROJECT/'config/new-configured-world/population.packed.v1.json'))
 require(envelope['format']=='NEW-configured-population-packed-v1' and envelope['encoding']=='gzip-base64','packed_profile')
 c=base64.b64decode(envelope['data'],validate=True);require((len(c),sha(c))==(envelope['compressedBytes'],envelope['compressedSha256']),'compressed_pin')
 raw=gzip.decompress(c);require((len(raw),sha(raw))==(envelope['decodedBytes'],envelope['decodedSha256']),'decoded_pin')
 doc=parse(raw);require(doc['inputSha256']==WORLD and doc['sourceSchemaRevision']==SCHEMA,'population_source_pin')
 return doc,sha(raw)

def role_targets(ref,by_spawn,by_proto):
 """Source Locatable: NPC=2 -> spawn ID; NPCPt=4 -> prototype entry. Never names."""
 require(type(ref['objType']) is int and type(ref['objID']) is int,'invalid_reference_types')
 if ref['objID']==0:return []
 if ref['objType']==2:return [by_spawn[ref['objID']]] if ref['objID'] in by_spawn else []
 if ref['objType']==4:return list(by_proto.get(ref['objID'],[]))
 raise Rejected('unsupported_nonzero_role_type:'+str(ref['objType']))

def build_catalog():
 pins,buffers=checked_inputs();tables,proof,record_hashes=decode_sources(buffers);population,popsha=unwrap_population(buffers)
 maps=by_unique(tables['map_info'],'Id');chars=by_unique(tables['char_prototype'],'charTypeId');spawns=by_unique(tables['creature_spawn'],'spawnId');static=by_unique(tables['staticobject_spawn'],'spawnId');sprotos=by_unique(tables['sobj_prototype'],'sobjTypeId');points=by_unique(tables['teleport_point'],'Id');names={x['stringID']:x['stringCN'] for x in tables['string_text_list']}
 require(len(maps)==189 and len(spawns)==29896,'source_denominators')
 entities=population['entities'];by_entity=by_unique(entities,'entityId');by_spawn={};by_proto=defaultdict(list);expected_creatures=set();excluded=[]
 for s in spawns.values():
  if s['map_id'] not in maps:excluded.append(dict(sourceId=s['spawnId'],sourceTable='creature_spawn',reason='SOURCE_MAP_ABSENT',clientMapId=s['map_id']));continue
  if s['entry'] not in chars:excluded.append(dict(sourceId=s['spawnId'],sourceTable='creature_spawn',reason='SOURCE_PROTOTYPE_ABSENT',prototypeId=s['entry']));continue
  expected_creatures.add(s['spawnId'])
 for e in entities:
  table=e['sourceTable'];s=(spawns if table=='creature_spawn' else static)[e['sourceId']];p=(chars if table=='creature_spawn' else sprotos)[s['entry']]
  require(e['entityId']==(100000000 if table=='creature_spawn' else 200000000)+s['spawnId'],'entity_namespace')
  require(e['sourceRecordSha256']==record_hashes[table][s['spawnId']],'source_record_hash')
  require(e['clientMapId']==s['map_id'] and e['prototypeId']==s['entry'] and e['modelId']==p['modelId'],'entity_foreign_keys')
  require(all(e[a]==s[b] for a,b in [('x','x'),('y','y'),('z','z'),('heading','o'),('sourceMapType','map_type')]),'placement_fields')
  require(e['provenance']==f'NEW-authoring:retained-worlddb:{WORLD}:{table}:{s["spawnId"]}','provenance')
  if table=='creature_spawn':
   role='Npc' if p['charElite']==1 or p['charRace']==3 else 'Monster' if p['charElite'] in [2,3,4,5,6,7] else 'Npc'
   require(e['role']==role and e['sourceElite']==p['charElite'] and e['sourceRace']==p['charRace'],'role_projection')
   require(e['name']==names[(9<<32)+s['entry']],'name_identity');require(e['respawn']==(bool(s['flags']['isRespawn']) if role=='Monster' else False),'respawn_projection')
   by_spawn[e['sourceId']]=e;by_proto[e['prototypeId']].append(e)
  else:
   require(e['role']=='Portal' and bool(p['teleportPointID'] or p['sobjFlags']['isTransfer']),'portal_projection')
   a=points.get(p['teleportPointID']);require(e['destinationMapId']==(a['map_id'] if a else None),'portal_destination')
 require(set(by_spawn)==expected_creatures and len(excluded)==14,'source_projection_coverage')
 role_counts=Counter(e['role'] for e in entities);require(role_counts=={'Npc':1152,'Monster':28730,'Portal':295},'population_counts')
 expected_portals={s['spawnId'] for s in static.values() if s['entry'] in sprotos and (sprotos[s['entry']]['teleportPointID'] or sprotos[s['entry']]['sobjFlags']['isTransfer']) and s['map_id'] in maps and (not points.get(sprotos[s['entry']]['teleportPointID']) or points[sprotos[s['entry']]['teleportPointID']]['map_id'] in maps)}
 require({e['sourceId'] for e in entities if e['role']=='Portal'}==expected_portals,'portal_source_coverage')
 configmaps=by_unique(parse(get(buffers,PROJECT/'config/configured-world/maps.v1.json'))['maps'],'clientMapId');require(set(configmaps)==set(maps),'map_configuration_set')
 coverage=by_unique(population['coverage'],'clientMapId');require(set(coverage)==set(maps),'population_coverage_set')
 prior=parse(get(buffers,'configured-world-integration-20261026/map-batch-summary-current.json'));prior_maps=by_unique(prior['maps'],'mapId');require(prior['status']=='PASS_ALL_29_NATIVE_HEADLESS' and len(prior_maps)==29,'historical_baseline')
 require(prior['expectedClientDllSha256']=='8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991','historical_binary_pin')
 tasks=by_unique(tables['quest_prototype'],'questTypeID');functions=by_unique(tables['auto_npc_function'],'Id');require(len(tasks)==844 and len(functions)==193 and len(tables['quest_dialogue'])==3194,'quest_denominators')
 function_by_proto=defaultdict(list)
 for f in functions.values():
  require(not f['spawnIDs'],'nonempty_function_spawn_filter_needs_new_review')
  for pid in f['protoIDs'] or []:function_by_proto[pid].append(f['Id'])
 bindings=[];unmatched=[];npc_roles=defaultdict(lambda:defaultdict(list));quests=[];dialogue_groups=Counter(x['groupId'] for x in tables['quest_dialogue'])
 for qid,q in sorted(tasks.items()):
  local=[]
  for role in ['questPublisher','questVerifier']:
   ref=q[role];targets=role_targets(ref,by_spawn,by_proto)
   if ref['objID'] and not targets:unmatched.append(dict(questId=qid,role=role,sourceReference=ref,reason='SOURCE_REFERENCE_NO_PROJECTED_CREATURE'))
   for e in targets:
    require(e['role']=='Npc','role_target_is_not_new_npc')
    binding=dict(questId=qid,role=role,entityId=e['entityId'],sourceSpawnId=e['sourceId'],prototypeId=e['prototypeId'],clientMapId=e['clientMapId'],sourceObjectType=ref['objType'],sourceObjectId=ref['objID'],joinField='sourceSpawnId' if ref['objType']==2 else 'prototypeId',headless=q['questFlags']['isHeadless'],sourceStatus='EXACT_RETAINED_SOURCE_REFERENCE',newHostBindingStatus='UNBOUND',newHostImplementationStatus='NOT_IMPLEMENTED_IN_INSPECTED_PROFILE',interactionTestStatus='NOT_RUN')
    bindings.append(binding);local.append(len(bindings)-1);npc_roles[e['entityId']][role].append(qid)
  groups=sorted(set(q['questBeforeDialogues']+q['questAfterDialogues'])-{0})
  quests.append(dict(questId=qid,sourceStatus='DECODED_PINNED_WORLDDB_ROW',roleBindingIndices=local,roleReferenceStatus='EXACT_TARGETS_RESOLVED' if local else 'NO_EXPLICIT_NONZERO_PUBLISHER_VERIFIER_REFERENCE',sourceFields=q,referencedDialogueGroups=[dict(groupId=g,sourceRowCount=dialogue_groups[g],status='SOURCE_PRESENT' if dialogue_groups[g] else 'SOURCE_GROUP_MISSING') for g in groups],eligibilityEvaluated=False,conditionsImplementedInNewHost=False,rewardExecutionEnabled=False,scriptExecutionEnabled=False,liveInteractionTestStatus='NOT_RUN'))
 legacy=parse(get(buffers,PROJECT/'server-business/Online/StarterStory/Resources/task-runtime-bindings.json'));legacy_by=defaultdict(list)
 for role in legacy['npcRoles']:
  if role.get('enabledForMobile'):
   e=by_spawn.get(role['sourceSpawnId']);require(e is not None and e['clientMapId']==role['mapId'] and e['prototypeId']==role['entryId'] and e['modelId']==role['modelId'],'legacy_identity_only_match');legacy_by[e['entityId']].append(role['key'])
 npcs=[]
 for e in sorted((e for e in entities if e['role']=='Npc'),key=lambda e:(e['clientMapId'],e['entityId'])):
  s=spawns[e['sourceId']];p=chars[e['prototypeId']];rr=npc_roles[e['entityId']];roles={k:sorted(set(rr[k])) for k in ['questPublisher','questVerifier']};source_tasks=sorted(set(roles['questPublisher']+roles['questVerifier']))
  npcs.append(dict(entityId=e['entityId'],sourceSpawnId=e['sourceId'],prototypeId=e['prototypeId'],clientMapId=e['clientMapId'],name=e['name'],modelId=e['modelId'],position=dict(x=e['x'],y=e['y'],z=e['z'],heading=e['heading']),sourceRecordSha256=e['sourceRecordSha256'],sourceSpawnGates=dict(flags=s['flags'],stageIndex=s['stageIndex'],trait=s['trait'],mapType=s['map_type']),sourceCharacterFlags=p['charFlags'],sourcePlayScriptIds=p['playScriptIds'],sourcePlayScriptArgs=p['playScriptArgs'],sourceTaskIds=source_tasks,roleTaskIds=roles,sourceFunctionIds=sorted(function_by_proto[e['prototypeId']]),sourceTaskReferenceStatus='SOURCE_PRESENT_EXACT_ROLE_BINDINGS' if source_tasks else 'NO_EXPLICIT_PUBLISHER_VERIFIER_EDGE_NOT_A_MISSING_TASK_PROOF',newHostBindingStatus='UNBOUND',newHostImplementationStatus='NOT_IMPLEMENTED_IN_INSPECTED_PROFILE',interactionTestStatus='NOT_RUN',legacyOtherProfileSemanticRoleKeys=legacy_by[e['entityId']],legacyOtherProfileDoesNotGrantNewHostCapability=True))
 bymap=defaultdict(list);npcbymap=defaultdict(list)
 for e in entities:bymap[e['clientMapId']].append(e)
 for e in npcs:npcbymap[e['clientMapId']].append(e)
 map_rows=[]
 for mid,m in sorted(maps.items()):
  es=sorted(bymap[mid],key=lambda e:e['entityId']);count=Counter(e['role'] for e in es);cov=coverage[mid]
  for role in ['Npc','Monster','Portal']:require(count[role]==cov['configured'+role+'Count'],'coverage_counts')
  require(cov['originalNpcCount'] is None and cov['originalMonsterCount'] is None,'original_population_unknown')
  old=prior_maps.get(mid)
  if old:require(old['matchedNpcNodes']==count['Npc'] and old['matchedMonsterNodes']==count['Monster'],'old_render_counts_vs_source')
  identities=[dict(entityId=e['entityId'],sourceId=e['sourceId'],sourceTable=e['sourceTable'],clientMapId=e['clientMapId'],prototypeId=e['prototypeId'],modelId=e['modelId'],name=e['name'],role=e['role'],sourceRecordSha256=e['sourceRecordSha256']) for e in es]
  gate_counts=dict(placeholder=sum(bool(spawns[e['sourceId']]['flags']['isPlaceholder']) for e in es if e['sourceTable']=='creature_spawn'),nonzeroStage=sum(spawns[e['sourceId']]['stageIndex']!=0 for e in es if e['sourceTable']=='creature_spawn'),nonzeroTrait=sum(spawns[e['sourceId']]['trait']!=0 for e in es if e['sourceTable']=='creature_spawn'))
  map_rows.append(dict(clientMapId=mid,displayName=configmaps[mid]['displayName'],sceneAvailabilityAtPinnedMain=configmaps[mid]['availability'],sourcePopulationStatus='RETAINED_ROWS_PROJECTED_UNDER_NEW_POLICY' if es else 'NO_RETAINED_POPULATION_ROWS_NOT_ORIGINAL_EMPTY_PROOF',expectedCounts={role:count[role] for role in ['Npc','Monster','Portal']},expectedEntityIds={role:[e['entityId'] for e in es if e['role']==role] for role in ['Npc','Monster','Portal']},expectedIdentityDigest=sha(canonical(identities)),sourceSpawnGateCounts=gate_counts,originalGsNpcCount=None,originalGsMonsterCount=None,npcsWithExplicitRoleTasks=sum(bool(e['sourceTaskIds']) for e in npcbymap[mid]),uniqueRoleTaskIds=sorted({q for e in npcbymap[mid] for q in e['sourceTaskIds']}),historicalHeadlessNodeCountEvidence=None if not old else dict(worldCodeCommit='703a35ef583f58390e02f07d037593750535a3ee',clientDllSha256=prior['expectedClientDllSha256'],sourceRun=old['sourceRun'],matchedNpcNodes=old['matchedNpcNodes'],matchedMonsterNodes=old['matchedMonsterNodes'],taskInteractionTested=False,gpuPixelsTested=False),acceptance=dict(sceneGate='PRESERVE_OLD_NATIVE_BASELINE' if old else 'WAIT_FOR_SCENE_ACCEPTANCE',populationGate='HISTORICAL_NODE_COUNTS_MATCH_SOURCE' if old else 'NOT_RUNTIME_TESTED',npcTaskSourceGate='STATIC_SOURCE_INDEX_READY',npcTaskRuntimeGate='UNBOUND_NOT_IMPLEMENTED',npcTaskInteractionGate='NOT_RUN',allScenesPlayable=False,runtimeRegistrationEnabled=False)))
 host=get(buffers,PROJECT/'server-business/Online/New_ConfiguredWorldHost.cs').decode();contract=get(buffers,PROJECT/'shared/New_ConfiguredWorldContract.cs').decode();client=get(buffers,'world-map-count-clarity-20261026/overlay/client/Business/New_ConfiguredWorldMain.cs').decode()
 require('configured_world_opcode_rejected' in host and 'packet.Opcode==NewConfiguredWorldContract.MoveRequest' in host and 'packet.Opcode==NewConfiguredWorldContract.TravelRequest' in host,'inspected_host_route_shape')
 require('JoinRequest=63000,JoinResult=63001,MoveRequest=63002,State=63003,TravelRequest=63004,Rejected=63005,Roster=63006' in contract,'inspected_protocol_shape')
 require('presentation.TryPickPortal' in client and 'NewConfiguredWorldContract.MoveRequest' in client,'inspected_client_shape')
 return dict(schemaVersion=1,profile='NEW-population-task-acceptance-preparation-v1',sourceContextCommit=CURRENT,worlddbSha256=WORLD,sourceSchemaRevision=SCHEMA,policy=dict(dataOnly=True,sourceLuaExecuted=False,sourceCSharpExecuted=False,engineStarted=False,listenerStarted=False,productionMutation=False,saveMutation=False,runtimeRegistrationEnabled=False,questRoutingEnabled=False,noSourceEntityFabrication=True,noTaskIdJoinToGsTaskDatabase=True,populationAuthority='NEW-retained-client-data-not-original-authority',spawnGatePolicy='NEW-preview-all-spawns; original stage/trait/activity gates not executed'),denominators=dict(mapInfoRows=len(maps),creatureSourceRows=len(spawns),projectedNpcRows=role_counts['Npc'],projectedMonsterRows=role_counts['Monster'],projectedPortalRows=role_counts['Portal'],mapsWithPopulation=sum(bool(bymap[mid]) for mid in maps),mapsWithoutPopulation=sum(not bymap[mid] for mid in maps),questPrototypeRows=len(tasks),questDialogueRows=len(tables['quest_dialogue']),npcFunctionRows=len(functions),publisherVerifierBindingEdges=len(bindings),npcsWithPublisherVerifierBindings=sum(bool(e['sourceTaskIds']) for e in npcs),tasksWithPublisherVerifierBindings=sum(bool(q['roleBindingIndices']) for q in quests),unmatchedNonzeroRoleReferences=len(unmatched),newHostTaskBindingsImplemented=0,newHostTaskInteractionsTested=0),populationSource=dict(profile=population['profile'],decodedSha256=popsha,repositoryPath='config/new-configured-world/population.packed.v1.json',identityDigestRule='SHA256 of UTF-8 canonical JSON: sort_keys true, compact separators, ensure_ascii false; selected identity rows in ascending entityId'),sourceTableReceipts=proof,sourcePins=pins,maps=map_rows,npcs=npcs,questRoleBindings=bindings,quests=quests,npcFunctionRows=tables['auto_npc_function'],unmatchedRoleReferences=unmatched,excludedSourceCreatureRows=excluded,implementation=dict(profile='new-configured-world-v1',currentNewHostNpcQuestOpcode=None,currentNewHostTaskBindingStatus='UNBOUND_NOT_IMPLEMENTED',legacySemanticContactsProfile='NEW-reconstruction-semantic-bindings',legacySemanticContactsCount=sum(len(x) for x in legacy_by.values()),legacyCapabilityTransferred=False,taskRoleJoinRules={'2':'creature_spawn.spawnId','4':'char_prototype.charTypeId / creature_spawn.entry'},conditionBindings='Raw questConditions retained. Runtime eligibility, generic TalkNPC/SubmitItem context and kill/reward semantics are not enabled or inferred from a role edge.',headlessRule='Original NpcFunctionTools.AddNpcRelationQuest suppresses isHeadless; source role edges are not automatic visible choices.'),requiredExecutionChecks=['Scene accepted first; preserve current map chain and exact source pin','Compare roster EntityId/SourceId/PrototypeId/map ownership set and counts to this catalog; no invented entities on zero-source maps','Verify each node model/name/fallback provenance and reachable interaction approach; count-only and visual-only checks are insufficient','Bind exact spawn/prototype quest references with epoch/generation/distance authorization; do not reuse legacy profile capability without integration','Exercise eligible and ineligible NPC task menus, accept/progress/submit, requirements, inventory capacity and reward-once behavior','Reject stale map/epoch/entity generations, replayed choices and disconnect-after-request; verify persistence in an isolated test save','Do not mark tested until real client event→NEW Host route→authoritative quest state→client UI evidence exists'])

def validate_catalog(doc):
 require(isinstance(doc,dict),'document_required');expected=build_catalog();require(canonical(doc)==canonical(expected),'catalog_differs_from_pinned_source_truth')
 return dict(status='PASS',schemaVersion=1,sourceContextCommit=CURRENT,**expected['denominators'],newRuntimeAdmissions=0,engineStarted=False)
def main(argv=None):
 global WORKSPACE
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--audit-workspace',type=Path,default=ROOT.parent,help='existing root of exact external audit inputs');p.add_argument('command',choices=['build','validate']);p.add_argument('file',nargs='?');a=p.parse_args(argv);WORKSPACE=a.audit_workspace.absolute()
 try:
  require((a.command=='validate')==(a.file is not None),'validate_requires_file_build_takes_no_file')
  result=build_catalog() if a.command=='build' else validate_catalog(read_catalog(a.file))
  print(json.dumps(result,ensure_ascii=False,indent=2,allow_nan=False));return 0
 except (ValueError,OSError) as e:print(json.dumps(dict(status='FAIL',reason=str(e)),ensure_ascii=False),file=sys.stderr);return 2
if __name__=='__main__':sys.exit(main())
