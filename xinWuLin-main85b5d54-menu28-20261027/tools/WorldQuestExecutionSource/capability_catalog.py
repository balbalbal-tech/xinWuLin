#!/usr/bin/env python3
"""Pinned quest fields and capability gaps. Not a generic quest executor or Host admission list."""
from pathlib import Path
from collections import Counter,defaultdict
import argparse,gzip,hashlib,importlib.util,io,json,math,re,sys
ROOT=Path(__file__).resolve().parent
WORKSPACE=ROOT.parent
MATRIX='4672be1e3ae007fc0204d841a3896c2204b6163bb1a203ebf10bc3aa089e0515'
RUNTIME='320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10'
POLICY='84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7'
SOURCE_PINS='f9df5e139234287cad54087a311fddde959bbdc65a3f400883d28492a0f4791c'
MATRIX_TOOL='7ee6f0b05a6b232ec2f1bd0a334c67cfe2c126b33e83b7c282e578c1f3071420'
SCENES='b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8'
CURRENT='cbfb4bfba34a4481995b7c17e011d27d86aa5959'
class Rejected(ValueError):pass
def require(ok,why):
 if not ok:raise Rejected(why)
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def canonical(v):return json.dumps(v,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False).encode()
def pairs(rows):
 d={}
 for k,v in rows:require(k not in d,'duplicate_key:'+k);d[k]=v
 return d
def parse(raw):return json.loads(raw,object_pairs_hook=pairs,parse_constant=lambda _:(_ for _ in ()).throw(Rejected('nonfinite_json')))
def read(path,expected=None):
 p=Path(path);require(p.is_file() and not p.is_symlink(),'input_missing_or_link:'+str(p))
 with p.open('rb') as f:raw=f.read(32*1024*1024+1)
 require(len(raw)<=32*1024*1024,'input_budget')
 if expected:require(sha(raw)==expected,'input_pin:'+str(p))
 return raw
def read_document(path):
 raw=read(path)
 if str(path).endswith('.gz'):
  with gzip.GzipFile(fileobj=io.BytesIO(raw)) as f:raw=f.read(32*1024*1024+1)
  require(len(raw)<=32*1024*1024,'expanded_document_budget')
 return parse(raw)
def obj(v,keys,label):require(type(v) is dict and set(v)==set(keys),'object_fields:'+label)
def uint(v,bits=32):require(type(v) is int and 0<=v<(1<<bits),'uint'+str(bits))
def boolean(v):require(type(v) is bool,'bool')
def seq(v,validator):
 require(v is None or type(v) is list,'nullable_list')
 for x in v or []:validator(x)
def text(v):require(v is None or type(v) is str,'nullable_string')
def enum_source(s):
 body=re.search(r'public enum \w+\s*\{([^}]+)\}',s,re.S);require(body is not None,'enum_body');out={};value=-1
 for part in body.group(1).split(','):
  part=part.strip()
  if not part:continue
  m=re.fullmatch(r'(\w+)(?:\s*=\s*(-?\d+))?',part);require(m is not None,'enum_syntax');value=int(m.group(2)) if m.group(2) is not None else value+1;require(m.group(1) not in out,'duplicate_enum');out[m.group(1)]=value
 return out

UINT_FIELDS='questTypeID questShow questClass questSubClass questReferActvt questTimeMax questSameAsID questRepeatType questRepeatMax questLimitMapType questLimitMapID questReqMinLv questReqMaxLv questReqSect questReqCareer questReqGender questReqCamp questSkipCostID questSkipCost questCancelCostID questCancelCost questSortOrder questLeftId'.split()
FLAGS='isWatchStatus isAutoAccept isAutoSubmit isStoryMode isEnterSceneAeap isLeaveSceneAeap isCantArchive isCantCancel isPendReqQuest isAnyReqQuest isAnyCondition isCancelFailed isRemoveFailed isDescForever isShowSubmit isHideTracker isCantSfxHint isNeedJoinGuild isSkippable isHeadless isCheckOnlyActvtJoinable isReferActvtWhenSubmit isCantAcceptFullable isCantSubmitFullable isCantAcceptChequeFullable isMapLimitHave isCycleRemove isPrivate'.split()
SCRIPT_FIELDS='questReqExtra questInitExtra questRewardExtra questSubmitTest questSubmitRevise questWatchPlay'.split()
OBJECT_FIELDS=['questPublisher','questVerifier','questGuider']
LIST_FIELDS=['questReqQuests','questReqCheques','questReqItems','questInitCheques','questInitItems','questRewardCheques','questRewardItems','questConditions','questScripts','questBeforeDialogues','questAfterDialogues']
def reference(v):
 obj(v,['objType','objID'],'reference');uint(v['objType']);uint(v['objID']);require(v['objType']<6,'obj_type_enum')
def script(v):
 obj(v,['scriptIDs','scriptArgs'],'script');seq(v['scriptIDs'],uint);seq(v['scriptArgs'],text)
def condition(v):
 obj(v,['conditionType','conditionIds','conditionNum','conditionArgs','conditionFlags','forNavInfo'],'condition');uint(v['conditionType']);uint(v['conditionNum'],64);seq(v['conditionIds'],uint);seq(v['conditionArgs'],uint);seq(v['conditionFlags'],boolean);reference(v['forNavInfo'])
def cheque(v,kind):
 extra={'Req':['isCost','isRefund'],'Init':['isRetrieve'],'Reward':['isExtra','chance']}[kind];obj(v,['chequeType','chequeValue']+extra,'cheque'+kind);uint(v['chequeType'],8);uint(v['chequeValue'],64)
 for k in extra:
  if k=='chance':require(type(v[k]) is float and math.isfinite(v[k]),'finite_float')
  else:boolean(v[k])
def item(v,kind):
 extra={'Req':['isDestroy','isRefund','isBinding'],'Init':['isBinding','isRetrieve'],'Reward':['isExtra','isBinding','chance']}[kind];keys=['itemTypeID','itemCount','reqCareer','reqGender'];obj(v,keys+extra,'item'+kind)
 for k in keys:uint(v[k])
 for k in extra:
  if k=='chance':require(type(v[k]) is float and math.isfinite(v[k]),'finite_float')
  else:boolean(v[k])
def validate_quest_fields(q,enums):
 obj(q,UINT_FIELDS+['questFlags','questReqQuestion']+OBJECT_FIELDS+SCRIPT_FIELDS+LIST_FIELDS,'quest')
 for k in UINT_FIELDS:uint(q[k])
 obj(q['questFlags'],FLAGS,'flags')
 for v in q['questFlags'].values():boolean(v)
 for k in OBJECT_FIELDS:reference(q[k])
 for k in SCRIPT_FIELDS:script(q[k])
 seq(q['questReqQuests'],uint)
 for kind in ['Req','Init','Reward']:
  seq(q['quest'+kind+'Cheques'],lambda v:cheque(v,kind));seq(q['quest'+kind+'Items'],lambda v:item(v,kind))
 obj(q['questReqQuestion'],['questionId','optionId'],'question');uint(q['questReqQuestion']['questionId']);uint(q['questReqQuestion']['optionId'],8)
 seq(q['questConditions'],condition);require(type(q['questScripts']) is list and len(q['questScripts'])==5,'scripts_stage_array');seq(q['questScripts'],script)
 for k in ['questBeforeDialogues','questAfterDialogues']:require(type(q[k]) is list and len(q[k])==5,'dialogue_stage_array');seq(q[k],uint)
 unknown=[]
 if q['questRepeatType'] not in set(enums['QuestRepeatType'].values())-{enums['QuestRepeatType']['Count']}:unknown.append('questRepeatType')
 for i,c in enumerate(q['questConditions'] or []):
  if c['conditionType'] not in set(enums['QuestConditionType'].values())-{enums['QuestConditionType']['Count']}:unknown.append(f'questConditions[{i}].conditionType')
 for kind in ['Req','Init','Reward']:
  for i,c in enumerate(q['quest'+kind+'Cheques'] or []):
   if c['chequeType'] not in set(enums['ChequeType'].values())-{enums['ChequeType']['Max']}:unknown.append(f'quest{kind}Cheques[{i}].chequeType')
 return unknown

def inputs():
 base=WORKSPACE/'population-task-acceptance-matrix-20261026';module=base/'acceptance_catalog.py';read(module,MATRIX_TOOL)
 sys.dont_write_bytecode=True;spec=importlib.util.spec_from_file_location('quest_pinned_acceptance',module);a=importlib.util.module_from_spec(spec);sys.modules[spec.name]=a;spec.loader.exec_module(a);a.WORKSPACE=WORKSPACE
 matrix=a.read_catalog(base/'config/population-task-acceptance.v1.json.gz');read(base/'config/population-task-acceptance.v1.json.gz',MATRIX);a.validate_catalog(matrix)
 runtime=parse(gzip.decompress(read(base/'runtime-source-v1/npc-readonly-source.v1.json.gz',RUNTIME)))
 policy=parse(read(ROOT/'config/quest1201-new-policy.v1.json',POLICY))
 contracts=parse(read(ROOT/'evidence/current-new-profile-contracts.json','cc81c8b188eb348e53d521259bf4cd8162a6c38ff301dd82cb61c830a550b23c'))
 for row in contracts:
  raw=read(WORKSPACE/row['path']);require((len(raw),sha(raw),blob(raw))==(row['bytes'],row['sha256'],row['gitBlob']),'current_profile_contract_pin')
 current=parse(read(ROOT/'evidence/current-new-save-cbfb.fetch.json'))['structuredContent'];raw=current['content'].encode()
 require(blob(raw)==current['sha']=='a41a3e224ff4ce4d963c1476ea0ec8f21b5c237e','current_save_remote_blob');require('/blob/'+CURRENT+'/' in current['display_url'],'current_save_commit_ref')
 require(raw==read(WORKSPACE/contracts[0]['path']),'current_save_local_equals_remote')
 root=ROOT/'source-chain-review';pins=parse(read(root/'source-pins.json',SOURCE_PINS));sources={}
 for row in pins['files']:
  raw=read(root/'sources'/row['path']);require((len(raw),sha(raw),blob(raw))==(row['bytes'],row['sha256'],row['gitBlob']),'original_source_pin:'+row['path']);sources[row['path']]=raw.decode()
 extra=parse(read(ROOT/'evidence/reward-repeat-enums.json'))+[parse(read(ROOT/'evidence/quest-status-enum.json'))]
 extra_pins={'ChequeType.cs':'526930792174f356173b3e77107e4663c43375f3','QuestRepeatType.cs':'3ccc627fa68ba762cade3fc4aa3c1ee5095a3e2e','QuestStatusAddType.cs':'86b5ac33e4c27d2fdc549b51ce38e8fde0b51e66','QUEST_STATUS.cs':'5863ee3a0b34fa7b92efdf1e43b61a4ab177ab74'}
 require({x['name'] for x in extra}==set(extra_pins),'extra_enum_set')
 for row in extra:
  require(blob(row['content'].encode())==row['gitBlob']==extra_pins[row['name']],'extra_enum_pin');sources[row['name']]=row['content']
 enums={name:enum_source(sources[name+'.cs']) for name in ['QuestConditionType','QuestRepeatType','ChequeType','QUEST_STATUS','PlayerCareer']}
 require(enums['QuestConditionType']['TalkNPC']==1 and enums['ChequeType']['Exp']==1 and enums['QUEST_STATUS']['QMGR_QUEST_AVAILABLE']==4,'critical_enum')
 raw=read(WORKSPACE/'map170-main-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json',SCENES);scenes=parse(raw)
 admitted=sorted(x['clientMapId'] for x in scenes['maps'] if x['availability']=='NativeNavigationAvailable' or x['clientMapId'] in [168,170] and x.get('experimentalNavigation',{}).get('kind')=='NEW-source-road-point-navigation-v1');require(len(admitted)==31,'scene_profile_count')
 return a,matrix,runtime,policy,enums,admitted

def build_catalog():
 a,matrix,runtime,policy,enums,admitted=inputs();npcs=runtime['npcs'];byspawn={n['spawnId']:n for n in npcs};byproto=defaultdict(list)
 for n in npcs:byproto[n['prototypeId']].append(n)
 tasks={q['questId']:q['sourceFields'] for q in matrix['quests']};names={c['sourceId']:c['label'] for n in npcs for c in n['choices'] if c['kind']=='Quest'}
 # Decode source strings/dialogue again so unbound/headless tasks and conditional dialogue IDs are not invented.
 _,buffers=a.checked_inputs();tables,_,_=a.decode_sources(buffers);texts={x['stringID']:x for x in tables['string_text_list']};ordered=sorted(tables['quest_dialogue'],key=lambda r:r['dialogueId'])
 def targets(ref):return [byspawn[ref['objID']]] if ref['objType']==2 and ref['objID'] in byspawn else byproto.get(ref['objID'],[]) if ref['objType']==4 else []
 def target_summary(ns):return [dict(entityId=n['entityId'],spawnId=n['spawnId'],prototypeId=n['prototypeId'],mapId=n['mapId'],admittedMap=n['mapId'] in admitted,sourceRecordSha256=n['sourceRecordSha256']) for n in ns]
 def group_status(gid):
  seq=[]
  for r in ordered:
   if r['dialogueId']<gid:continue
   if r['groupId']!=gid:break
   seq.append(r)
  if not gid:return 'NOT_CONFIGURED'
  if not seq:return 'MISSING_SOURCE_GROUP'
  return 'SOURCE_TEXT_PRESENT' if all((texts.get((32<<32)+r['dialogueId']) or {}).get('stringCN') for r in seq) else 'MISSING_SOURCE_TEXT'
 rows=[]
 condition_names={v:k for k,v in enums['QuestConditionType'].items()};cheque_names={v:k for k,v in enums['ChequeType'].items()}
 for qid,q in sorted(tasks.items()):
  unknown=validate_quest_fields(q,enums);dependencies=defaultdict(list)
  def need(cap,field):dependencies[cap].append(field)
  for cap in ['fresh-quest-enabled-save-schema','trusted-player-identity','quest-journal-and-optimistic-revision','atomic-XP-journal-receipt-commit','server-map-epoch-generation-contact-authority','eligibility-policy-not-client-watch-status']:need(cap,'all quests')
  acceptance={k:q[k] for k in ['questReqMinLv','questReqMaxLv','questReqSect','questReqCareer','questReqGender','questReqCamp','questReqQuests','questReqCheques','questReqItems','questReqQuestion','questReqExtra','questRepeatType','questRepeatMax','questSameAsID','questTimeMax','questLimitMapType','questLimitMapID','questReferActvt']}
  for key in ['questReqMinLv','questReqMaxLv']:
   if q[key]:need('trusted-player-level-and-bound-sentinel-policy',key)
  for key in ['questReqSect','questReqCareer','questReqGender','questReqCamp']:
   if q[key]:need('trusted-player-'+key.removeprefix('questReq').lower()+'-and-match-policy',key)
  for key in ['questReqQuests','questSameAsID','questRepeatType','questRepeatMax']:
   if q[key]:need('prerequisite-history-repeat-and-alias-policy',key)
  if q['questReqQuestion']['questionId'] or q['questReqQuestion']['optionId']:need('question-answer-or-explicit-zero-sentinel-policy','questReqQuestion')
  for key in ['questTimeMax','questLimitMapType','questLimitMapID','questReferActvt']:
   if q[key]:need('activity-clock-map-lifecycle-policy',key)
  for key in ['questReqCheques','questInitCheques','questRewardCheques']:
   if q[key]:need('authoritative-cheque-ledger-and-exact-kind-policy',key)
  for key in ['questReqItems','questInitItems','questRewardItems']:
   if q[key]:need('inventory-item-definitions-capacity-binding-and-atomicity',key)
  for key in SCRIPT_FIELDS:
   if q[key]['scriptIDs'] or q[key]['scriptArgs']:need('unsupported-source-script-runtime',key)
  for i,s in enumerate(q['questScripts']):
   if s['scriptIDs'] or s['scriptArgs']:need('unsupported-source-script-runtime',f'questScripts[{i}]')
  for key,value in q['questFlags'].items():
   if value:need('explicit-flag-semantics:'+key,'questFlags.'+key)
  if q['questCancelCost'] or q['questCancelCostID']:need('cancel-cost-kind-sentinel-policy','questCancelCostID/questCancelCost')
  if q['questSkipCost'] or q['questSkipCostID']:need('skip-cost-kind-sentinel-policy','questSkipCostID/questSkipCost')
  conditions=[]
  for index,c in enumerate(q['questConditions'] or []):
   t=c['conditionType'];ids=c['conditionIds'] or [];args=c['conditionArgs'] or [];identity='NOT_STATIC_NPC_IDENTITY_KIND';ts=[];dialogue=None
   if t in [1,8]:
    if ids and args and args[0] in [2,4]:
     matches=[targets(dict(objType=args[0],objID=oid)) for oid in ids]
     for match in matches:ts+=match
     identity='EXPLICIT_NPC_TARGETS_RESOLVED' if all(matches) else 'EXPLICIT_NPC_TARGETS_MISSING'
    else:identity='DYNAMIC_OR_UNSUPPORTED_OBJECT_IDENTITY'
    need('authoritative-npc-condition-progress-and-context',f'questConditions[{index}]')
    if t==1 and len(args)>1:dialogue=dict(groupId=args[1],sourceStatus=group_status(args[1]),kind='CLIENT_TALK_DIALOGUE_ARGUMENT')
   elif t in [2,3]:need('server-combat-kill-credit-and-respawn-generations',f'questConditions[{index}]')
   elif t in [4,5,6,7]:need('server-inventory-or-cheque-condition-transaction',f'questConditions[{index}]')
   else:need('unsupported-condition:'+condition_names.get(t,'UNKNOWN'),f'questConditions[{index}]')
   conditions.append(dict(index=index,sourceFields=c,typeName=condition_names.get(t,'UNKNOWN_ENUM'),identityStatus=identity,targets=target_summary(ts),conditionDialogue=dialogue,originalServerProgressEvaluatorRecovered=False))
  reward=[]
  for i,c in enumerate(q['questRewardCheques'] or []):reward.append(dict(index=i,sourceFields=c,chequeTypeName=cheque_names.get(c['chequeType'],'UNKNOWN_ENUM'),originalProbabilitySemantics='NOT_PROVEN',originalServerGrantImplementation='NOT_RECOVERED'))
  pub=targets(q['questPublisher']);ver=targets(q['questVerifier']);both_admitted=bool(pub and ver) and all(n['mapId'] in admitted for n in pub+ver)
  single_talk=len(conditions)==1 and conditions[0]['sourceFields']['conditionType']==1
  explicit_talk=single_talk and conditions[0]['identityStatus']=='EXPLICIT_NPC_TARGETS_RESOLVED'
  shape='SINGLE_EXPLICIT_TALK_NPC' if explicit_talk else 'SINGLE_CONTEXTUAL_OR_UNSUPPORTED_TALK_NPC' if single_talk else 'NO_STATIC_CONDITIONS' if not conditions else 'OTHER_OR_MIXED_CONDITIONS'
  name_row=texts.get((15<<32)+qid);name=name_row['stringCN'] if name_row else None
  rows.append(dict(questId=qid,name=name,sourceQuestSha256=sha(canonical(q)),sourceShape=shape,fieldShapeValidation='PASS',unknownEnumFields=unknown,sourceHeadless=q['questFlags']['isHeadless'],sourcePrivatePrototype=q['questFlags']['isPrivate'],serverMayOverridePrototype=True,publisher=dict(source=q['questPublisher'],targets=target_summary(pub)),verifier=dict(source=q['questVerifier'],targets=target_summary(ver)),bothRoleTargetsInCurrent31Maps=both_admitted,acceptanceFields=acceptance,activeFlags={k:v for k,v in q['questFlags'].items() if v},conditions=conditions,rewards=dict(cheques=reward,items=q['questRewardItems'],extra=q['questRewardExtra'],itemDefinitionsResolvedInThisScope=False),requiredCapabilities=[dict(id=k,sourceFields=sorted(set(v)),currentNewHostStatus='NOT_IMPLEMENTED_FOR_WORLDDB_QUESTS') for k,v in sorted(dependencies.items())],originalServerSemanticClosure=False,hostExecutionEnabled=False,newPureModelPolicy='quest1201-only-explicit-NEW-policy' if qid==1201 else None,defaultDecision='DENY_HOST_EXECUTION'))
 require(len(rows)==844,'quest_count');require(sha(canonical(tasks[1201]))==policy['source']['questRowSha256'],'candidate_source_row');require(policy['sourceQuest']==tasks[1201],'candidate_fields');require(policy['runtimeExecutionEnabled'] is False and policy['newPolicy']['hostIntegrationEnabled'] is False,'candidate_host_gate')
 counts=dict(quests=len(rows),conditionRows=sum(len(x['conditions']) for x in rows),sourceShapeCounts=dict(Counter(x['sourceShape'] for x in rows)),bothRoleTargetsInCurrent31Maps=sum(x['bothRoleTargetsInCurrent31Maps'] for x in rows),headlessTasks=sum(x['sourceHeadless'] for x in rows),unknownEnumFieldCount=sum(len(x['unknownEnumFields']) for x in rows),originalServerExecutableQuests=0,hostEnabledQuests=0,explicitNewPureModelPolicies=1)
 return dict(schemaVersion=1,profile='NEW-worlddb-quest-execution-capability-preparation-v1',sourceContextCommit=a.CURRENT,currentSceneProfileCommit=CURRENT,sourceRevision=a.SCHEMA,worlddbSha256=a.WORLD,acceptanceMatrixGzipSha256=MATRIX,runtimeSourceGzipSha256=RUNTIME,candidatePolicySha256=POLICY,admittedMapIds=admitted,policy=dict(hostExecutionEnabled=False,noGenericTalkNpcAdmission=True,noLegacyGsRegistryTransfer=True,noOldSaveImportOrMigration=True,freshQuestEnabledSaveRequired=True,originalServerSemanticsRecovered=False,unknownParametersFailClosed=True),enums=enums,counts=counts,quests=rows)
def validate_catalog(doc):
 expected=build_catalog();require(canonical(doc)==canonical(expected),'catalog_differs_from_pinned_source');return dict(status='PASS',**expected['counts'],engineStarted=False,hostModified=False)
def host_decision(doc,quest_id):
 validate_catalog(doc);row=next((q for q in doc['quests'] if q['questId']==quest_id),None);require(row is not None,'unknown_quest');return dict(questId=quest_id,decision='DENY_HOST_EXECUTION',newPureModelPolicy=row['newPureModelPolicy'],missingCapabilities=row['requiredCapabilities'],freshQuestEnabledSaveRequired=True)
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--audit-workspace',type=Path);p.add_argument('command',choices=['build','validate','host-decision']);p.add_argument('file',nargs='?');p.add_argument('--quest-id',type=int);args=p.parse_args()
 if args.audit_workspace:WORKSPACE=args.audit_workspace.resolve()
 try:
  if args.command=='build':require(args.file is None,'unexpected_input');result=build_catalog()
  else:
   require(args.file is not None,'input_required');doc=read_document(args.file);result=validate_catalog(doc) if args.command=='validate' else host_decision(doc,args.quest_id)
  print(json.dumps(result,ensure_ascii=False,separators=(',',':'),allow_nan=False))
 except (ValueError,OSError) as e:print(json.dumps(dict(status='FAIL',reason=str(e))),file=sys.stderr);sys.exit(2)
