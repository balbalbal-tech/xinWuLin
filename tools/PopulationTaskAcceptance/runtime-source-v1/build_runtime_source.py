#!/usr/bin/env python3
"""Read-only NPC source bundle, never a quest executor or eligibility evaluator."""
from pathlib import Path
import hashlib,json,gzip,sys,re
ROOT=Path(__file__).resolve().parent;PARENT=ROOT.parent
sys.path.insert(0,str(PARENT));import acceptance_catalog as a
MATRIX_SHA='4672be1e3ae007fc0204d841a3896c2204b6163bb1a203ebf10bc3aa089e0515'
PINS={'QuestWhenType.cs':'df6753449d8d5aeaedc28997c7992bf664c65ebe','STRING_TEXT_TYPE.cs':'bce16437a6dff653e0a08054c87d4d1fc2112027','TextMgr.cs':'2256e4fcea9b972b06941f97a19c2974b80f598c','StringDef.cs':'31c0b5375add2b5c39b1097a28c48bd48a236f17'}
def checked_extra_sources():
 rows=json.loads((ROOT/'evidence/text-stage-sources.json').read_text())+[json.loads((ROOT/'evidence/string-def-source.json').read_text())];out={}
 for r in rows:
  raw=r['content'].encode();a.require(a.blob(raw)==PINS[r['name']]==r['gitBlob'],'extra_source_pin:'+r['name']);out[r['name']]=r['content']
 a.require(set(out)==set(PINS),'extra_source_set');return out

def source_text(strings,kind,sid):
 key=(kind<<32)+sid;row=strings.get(key);text=None if row is None else row['stringCN']
 status='PRESENT' if isinstance(text,str) and len(text)>0 else 'MISSING_SOURCE_ROW' if row is None else 'EMPTY_SOURCE_CN'
 return text,dict(table='string_text_list',stringId=str(key),languageField='stringCN',sha256=a.sha(text.encode()) if isinstance(text,str) else None,status=status)

def build_bundle():
 source=checked_extra_sources();phase_names=re.search(r'\{([^}]+)\}',source['QuestWhenType.cs']).group(1);phases=[x.strip() for x in phase_names.split(',') if x.strip()];a.require(phases==['Accept','Finish','Failed','Cancel','Submit','Count'],'stage_enum')
 text_enum=[x.strip() for x in re.search(r'\{([^}]+)\}',source['STRING_TEXT_TYPE.cs']).group(1).split(',') if x.strip()];a.require(text_enum.index('QUEST_NAME')==15 and text_enum.index('DIALOGUE')==32 and text_enum.index('CHAR_NAME')==9,'text_type_enum')
 a.require('GetText(questTypeID, STRING_TEXT_TYPE.QUEST_NAME)' in source['TextMgr.cs'] and 'GetText(dialogueId, STRING_TEXT_TYPE.DIALOGUE)' in source['TextMgr.cs'],'text_manager_binding')
 a.require('case 1:' in source['StringDef.cs'] and 'return entry.stringCN;' in source['StringDef.cs'],'cn_language')
 raw=(PARENT/'config/population-task-acceptance.v1.json.gz').read_bytes();a.require(a.sha(raw)==MATRIX_SHA,'matrix_pin');matrix=a.read_catalog(PARENT/'config/population-task-acceptance.v1.json.gz');a.validate_catalog(matrix)
 pins,buffers=a.checked_inputs();tables,proof,_=a.decode_sources(buffers);strings=a.by_unique(tables['string_text_list'],'stringID');tasks=a.by_unique(tables['quest_prototype'],'questTypeID');funcs=a.by_unique(tables['auto_npc_function'],'Id');groups={}
 # Original DialogueForm iterates the sorted dialogueId table beginning at lower_bound(groupId),
 # stopping at the first different group. Preserve that exact bounded sequence, not all same-ID rows.
 ordered=sorted(tables['quest_dialogue'],key=lambda x:x['dialogueId']);diags={r['dialogueId']:r for r in ordered}
 def group(gid,timing,index):
  result=dict(timing=timing,phase=phases[index],index=index,groupId=gid,status='NOT_CONFIGURED' if gid==0 else 'PRESENT',lines=[],executionStatus='unsupported-read-only')
  if gid==0:return result
  seq=[]
  for r in ordered:
   if r['dialogueId']<gid:continue
   if r['groupId']!=gid:break
   seq.append(r)
  if not seq:result['status']='MISSING_SOURCE_GROUP';return result
  for r in seq:
   text,origin=source_text(strings,32,r['dialogueId']);who_name,who_source=source_text(strings,9,r['who']) if r['who'] else (None,None)
   result['lines'].append(dict(dialogueId=r['dialogueId'],text=text,textSource=origin,type=r['type'],typeName={0:'Normal',1:'Bubble',2:'Transition',3:'Cutscene',4:'Movie'}.get(r['type'],'UNKNOWN'),who=r['who'],whoName=who_name,whoNameSource=who_source,keep=r['keep'],param=r['param'],sourceTitle=r['title'],sourceTitleNotUsedAsText=True,placeholdersExpanded=False,behaviorExecutionEnabled=False))
  if any(x['textSource']['status']!='PRESENT' for x in result['lines']):result['status']='MISSING_OR_EMPTY_SOURCE_TEXT'
  return result
 def quest_choice(qid,role):
  q=tasks[qid];label,origin=source_text(strings,15,qid)
  return dict(key=f'quest:{qid}:{role}',kind='Quest',sourceId=qid,role=role,label=label,labelSource=origin,headless=q['questFlags']['isHeadless'],executionStatus='unsupported-read-only',eligibilityEvaluated=False,sourceFields=q,dialogueGroups=[group(gid,timing,i) for timing,field in [('before','questBeforeDialogues'),('after','questAfterDialogues')] for i,gid in enumerate(q[field])])
 npcs=[]
 for n in matrix['npcs']:
  choices=[];suppressed=[]
  for src,role in [('questPublisher','publisher'),('questVerifier','verifier')]:
   for qid in n['roleTaskIds'][src]:
    q=tasks[qid]
    if q['questFlags']['isHeadless']:suppressed.append(dict(questId=qid,role=role,reason='SOURCE_IS_HEADLESS',sourceObject=q[src]));continue
    choices.append(quest_choice(qid,role))
  for fid in n['sourceFunctionIds']:
   f=funcs[fid];choices.append(dict(key=f'function:{fid}',kind='Function',sourceId=fid,role='function',label=f'来源功能声明 #{fid}（只读）',labelSource=dict(kind='NEW-audit-label',status='NOT_ORIGINAL_MENU_LABEL'),headless=False,executionStatus='unsupported-read-only',eligibilityEvaluated=False,sourceFields=f,dialogueGroups=[]))
  a.require(len({x['key'] for x in choices})==len(choices),'duplicate_choice')
  npcs.append(dict(entityId=n['entityId'],spawnId=n['sourceSpawnId'],prototypeId=n['prototypeId'],mapId=n['clientMapId'],name=n['name'],sourceRecordSha256=n['sourceRecordSha256'],sourcePosition=n['position'],choices=choices,suppressedQuestReferences=suppressed,taskExecutionEnabled=False,rewardExecutionEnabled=False,readOnlySourceInspection=True))
 all_choices=[c for n in npcs for c in n['choices']];lines=[line for c in all_choices for g in c['dialogueGroups'] for line in g['lines']]
 global_gaps=[]
 for qid,q in sorted(tasks.items()):
  for timing,field in [('before','questBeforeDialogues'),('after','questAfterDialogues')]:
   for index,gid in enumerate(q[field]):
    g=group(gid,timing,index)
    if g['status'].startswith('MISSING'):global_gaps.append(dict(questId=qid,timing=timing,phase=phases[index],index=index,groupId=gid,status=g['status'],hasNpcRoleBinding=any(x['questId']==qid for x in matrix['questRoleBindings'])))
 return dict(schemaVersion=1,profile='NEW-configured-world-npc-readonly-source-v1',sourceRevision=a.SCHEMA,sourceContextCommit=a.CURRENT,worlddbSha256=a.WORLD,populationDecodedSha256=matrix['populationSource']['decodedSha256'],acceptanceMatrixGzipSha256=MATRIX_SHA,language=dict(languageField='stringCN',sourceLanguageEnumValue=1,selectionPolicy='NEW explicit Chinese source preview; no claim about original current UI language'),sourceTextTypes=dict(questName=15,dialogue=32,characterName=9),questWhenTypes={x:i for i,x in enumerate(phases[:-1])},taskRoleJoinRules=matrix['implementation']['taskRoleJoinRules'],executionPolicy=dict(readOnly=True,questExecutionEnabled=False,rewardExecutionEnabled=False,acceptSubmitCancelEnabled=False,eligibilityEvaluated=False,scriptExecutionEnabled=False,functionExecutionEnabled=False,noSourceTitleFallback=True,noMissingTextFabrication=True,noPlayerNameSubstitution=True,headlessChoicesSuppressed=True,allDialogueGroupsAreSourcePreviewsNotAutomaticallyCurrentConversation=True),counts=dict(npcs=len(npcs),choices=len(all_choices),questChoices=sum(x['kind']=='Quest' for x in all_choices),functionChoices=sum(x['kind']=='Function' for x in all_choices),suppressedHeadlessRoleEdges=sum(len(n['suppressedQuestReferences']) for n in npcs),maximumChoicesPerNpc=max(len(n['choices']) for n in npcs),questNamesMissing=sum(c['kind']=='Quest' and c['labelSource']['status']!='PRESENT' for c in all_choices),sourceDialogueLineOccurrences=len(lines),uniqueSourceDialogueIds=len({x['dialogueId'] for x in lines}),sourceDialogueTextGaps=sum(x['textSource']['status']!='PRESENT' for x in lines),globalDialogueReferenceGaps=len(global_gaps)),npcs=npcs,globalDialogueReferenceGaps=global_gaps,sourceProof=dict(extraGitBlobs=PINS,sourceTableReceipts=proof,dialogueSequenceRule='sorted dialogueId lower_bound(groupId), contiguous group equality, matching original DialogueForm.GetDialogueMsgStrs',ordinaryType0OnlyExecutesNothing=True,dialogueWhoParamAndOtherTypeBehaviorNotExecuted=True))

def validate_bundle(doc):
 expected=build_bundle();a.require(a.canonical(doc)==a.canonical(expected),'runtime_source_bundle_differs_from_pinned_truth');return dict(status='PASS',**expected['counts'],taskExecutionEnabled=False,engineStarted=False)
if __name__=='__main__':
 import argparse
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--audit-workspace',type=Path);p.add_argument('command',choices=['build','validate']);p.add_argument('file',nargs='?');args=p.parse_args()
 if args.audit_workspace is not None:a.WORKSPACE=args.audit_workspace.resolve()
 try:
  a.require((args.command=='validate')==(args.file is not None),'validate_requires_file')
  result=build_bundle() if args.command=='build' else validate_bundle(a.read_catalog(args.file))
  print(json.dumps(result,ensure_ascii=False,separators=(',',':'),allow_nan=False))
 except (ValueError,OSError) as error:print(json.dumps(dict(status='FAIL',reason=str(error))),file=sys.stderr);sys.exit(2)
