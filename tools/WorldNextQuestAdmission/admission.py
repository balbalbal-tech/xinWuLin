#!/usr/bin/env python3
"""Offline source coverage / implementation priorities. Never a runtime admission registry."""
import collections,hashlib,json,pathlib,sys
ROOT=pathlib.Path(__file__).resolve().parent
PINS={'quest-execution-capabilities.v1.json': 'bfaa1c405e73e5f3f337a7c98060e4d1c12b96c73e54c6a864e00d931f98481b', 'population-task-acceptance.v1.json': 'ed5e1dc497bfea2848c703c54de245a3b5d476b60cb45ef0e441b7466b5f8fa3', 'explicit-talk-candidates.json': '511b783c720cf0d676301c6bc0b2f2bbb71577ae2e2fbd38e7aa13a05e8d8c67'}
class Rejected(ValueError):pass
def require(ok,why):
 if not ok:raise Rejected(why)
def unique_pairs(pairs):
 d={}
 for k,v in pairs:
  require(k not in d,'duplicate JSON key');d[k]=v
 return d
def canonical(x):return json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False).encode()
def read_inputs(directory):
 out={}
 for name,pin in PINS.items():
  p=pathlib.Path(directory)/name;require(p.is_file() and not p.is_symlink(),'input must be regular: '+name)
  with p.open('rb') as f:raw=f.read(24*1024*1024+1)
  require(len(raw)<=24*1024*1024 and hashlib.sha256(raw).hexdigest()==pin,'input pin: '+name)
  out[name]=json.loads(raw,object_pairs_hook=unique_pairs,parse_constant=lambda _:(_ for _ in ()).throw(Rejected('nonfinite JSON')))
 return out

def prerequisites(qid,quests):
 seen=set();missing=set();cycles=[]
 def visit(i,path):
  if i in path:cycles.append(path+[i]);return
  if i in seen:return
  if i not in quests:missing.add(i);return
  seen.add(i)
  for parent in quests[i]['acceptanceFields']['questReqQuests'] or []:visit(parent,path+[i])
 visit(qid,[])
 seen.discard(qid)
 return {'ids':sorted(seen),'missingIds':sorted(missing),'cycles':cycles,'count':len(seen),
 'sourceShapes':dict(sorted(collections.Counter(quests[i]['sourceShape'] for i in seen).items())),
 'requiredConditionTypes':sorted({c['typeName'] for i in seen for c in quests[i]['conditions']})}

def build(inputs):
 cat=inputs['quest-execution-capabilities.v1.json'];matrix=inputs['population-task-acceptance.v1.json'];old=inputs['explicit-talk-candidates.json']
 require(cat['worlddbSha256']==matrix['worlddbSha256']=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7','worlddb identity')
 quests={q['questId']:q for q in cat['quests']};raws={q['questId']:q['sourceFields'] for q in matrix['quests']}
 require(len(quests)==len(cat['quests'])==844 and len(raws)==844,'unique quest denominator')
 admitted=set(cat['admittedMapIds']);require(len(admitted)==31,'admitted map denominator')
 explicit=sorted(q for q in quests if quests[q]['sourceShape']=='SINGLE_EXPLICIT_TALK_NPC')
 require(len(explicit)==28,'canonical explicit denominator')
 oldids=[q['id'] for q in old];require(len(oldids)==len(set(oldids)),'duplicate old candidate')
 rows=[]
 for qid in explicit:
  q=quests[qid];raw=raws[qid];a=q['acceptanceFields'];cs=q['conditions'];require(len(cs)==1 and cs[0]['sourceFields']['conditionType']==1,'single Talk invariant')
  require(hashlib.sha256(canonical(raw)).hexdigest()==q['sourceQuestSha256'],'source row hash')
  condition=cs[0];require(raw['questConditions']==[condition['sourceFields']],'condition source equality')
  for k,v in a.items():require(raw[k]==v,'acceptance source equality: '+k)
  require(raw['questRewardCheques']==[r['sourceFields'] for r in q['rewards']['cheques']],'reward source equality')
  roles={label:q[label]['targets'] for label in ('publisher','verifier')};roles['condition']=condition['targets']
  for label,targets in roles.items():
   require(targets,'resolved '+label)
   for t in targets:require(t['admittedMap']==(t['mapId'] in admitted),'stale admitted marker')
  allmaps=sorted({t['mapId'] for ts in roles.values() for t in ts});blockedmaps=sorted(set(allmaps)-admitted)
  closure=prerequisites(qid,quests);reward=raw['questRewardCheques'] or [];rewardkinds=sorted({r['chequeType'] for r in reward})
  scripts={k:raw[k] for k in ('questReqExtra','questInitExtra','questRewardExtra','questSubmitTest','questSubmitRevise','questWatchPlay') if raw[k]['scriptIDs'] or raw[k]['scriptArgs']}
  if any(v['scriptIDs'] or v['scriptArgs'] for v in raw['questScripts']):scripts['questScripts']=raw['questScripts']
  flags={k:v for k,v in raw['questFlags'].items() if v}
  blockers=[]
  if blockedmaps:blockers.append('map-content-not-admitted')
  if len(roles['publisher'])!=1 or len(roles['verifier'])!=1 or len(roles['condition'])!=1:blockers.append('multiple-source-target-policy-needed')
  if a['questReqQuests']:blockers.append('multi-quest-prerequisite-history-needed')
  if closure['missingIds'] or closure['cycles']:blockers.append('prerequisite-source-closure-failed')
  if a['questReqMinLv']>1:blockers.append('authoritative-level-progression-needed')
  if rewardkinds!=[1]:blockers.append('non-XP-cheque-ledger-needed')
  if raw['questRewardItems']:blockers.append('item-definition-and-atomic-grant-needed')
  if condition['conditionDialogue']['sourceStatus']!='SOURCE_TEXT_PRESENT':blockers.append('condition-dialogue-policy-missing')
  if scripts:blockers.append('source-script-mechanism-needed')
  if raw['questReqItems'] or raw['questReqCheques']:blockers.append('cost-and-requirement-ledger-needed')
  if raw['questInitItems'] or raw['questInitCheques']:blockers.append('initial-grant-ledger-needed')
  if a['questRepeatType'] or a['questSameAsID'] or a['questTimeMax']:blockers.append('repeat-alias-timer-policy-needed')
  baseline=quests[1201]['acceptanceFields']
  similar=not blockers and all(a[k]==v for k,v in baseline.items() if k!='questReqCareer') and raw['questRewardCheques']==raws[1201]['questRewardCheques'] and flags=={k:v for k,v in raws[1201]['questFlags'].items() if v}
  career=a['questReqCareer'];career_enum=career.bit_length()-1 if career>0 and career&(career-1)==0 else None
  rows.append({'questId':qid,'name':q['name'],'sourceQuestSha256':q['sourceQuestSha256'],'sourceFields':raw,'rolesAndConditionTargets':roles,'allReferencedMapIds':allmaps,'blockedMapIds':blockedmaps,'roleMapsAdmitted':q['bothRoleTargetsInCurrent31Maps'],'allContactMapsAdmitted':not blockedmaps,'conditionDialogue':condition['conditionDialogue'],'prerequisiteClosure':closure,'knownSource':{'levelBounds':[a['questReqMinLv'],a['questReqMaxLv']],'careerMask':career,'newMaskPolicyCandidateCareerEnum':career_enum,'careerEnumIsProposedNEWPolicyNotOriginalServerProof':True,'sect':a['questReqSect'],'gender':a['questReqGender'],'camp':a['questReqCamp'],'rewardChequeKinds':rewardkinds,'rewardCheques':reward,'rewardItems':raw['questRewardItems'],'scriptHooks':scripts,'activeFlags':flags},'beyond1201Mechanisms':blockers,'priorityClass':'BASELINE_1201' if qid==1201 else ('SAME_SHAPE_CAREER_VARIANT' if similar else 'BLOCKED_STORY_CHAIN'),'runtimeAdmission':'DENY_NOT_A_RUNTIME_REGISTRY','originalServerSemanticsRecovered':False,'engineInteractionVerified':False,'universalGates':['exact-per-quest-source-policy-and-allowlist','multi-quest-state-and-receipt-isolation','authenticated-current-career-selection','native-contact-path-and-UI-engine-verification','reward-chance0-semantics-explicit-NEW-policy','existing-save-schema-must-not-be-silently-migrated']})
 byid={q['questId']:q for q in rows};nextid=min(q['questId'] for q in rows if q['priorityClass']=='SAME_SHAPE_CAREER_VARIANT')
 successors=[]
 for qid in (1202,1203):
  q=quests[qid];successors.append({'questId':qid,'name':q['name'],'prerequisites':q['acceptanceFields']['questReqQuests'],'conditions':q['conditions'],'rewards':q['rewards'],'notEquivalentToCareerVariant':True})
 return {'schemaVersion':1,'profile':'OFFLINE-next-quest-admission-analysis-NOT-RUNTIME','worlddbSha256':cat['worlddbSha256'],'sourceRevision':cat['sourceRevision'],'inputPins':PINS,'admittedMapIds':sorted(admitted),'counts':{'canonicalExplicitSingleTalkTasks':len(rows),'legacyCandidateRows':len(old),'uniqueQuestIds':len(byid),'roleMapsAdmitted':sum(r['roleMapsAdmitted'] for r in rows),'allContactMapsAdmitted':sum(r['allContactMapsAdmitted'] for r in rows),'sameShapeNewCareerVariants':sum(r['priorityClass']=='SAME_SHAPE_CAREER_VARIANT' for r in rows),'blockedStoryChains':sum(r['priorityClass']=='BLOCKED_STORY_CHAIN' for r in rows),'runtimeTasksEnabledByThisTool':0},'errata':{'legacyListMissingQuestIds':sorted(set(explicit)-set(oldids)),'legacyListExtraQuestIds':sorted(set(oldids)-set(explicit)),'roleMapClosureIsNotConditionMapClosureQuestIds':[r['questId'] for r in rows if r['roleMapsAdmitted'] and not r['allContactMapsAdmitted']],'frozenHistoricalPacketUnmodified':True},'safestNextIndependentAcceptanceChain':{'questId':nextid,'reason':'Lowest ID with same explicit single-Talk, level1, no prerequisite and fixed source Exp70 shape as1201. This is a different career variant, NOT quest1201 continuation.','requiredCareerEnumUnderNEWBitMaskPolicy':byid[nextid]['knownSource']['newMaskPolicyCandidateCareerEnum'],'sourceQuestSha256':byid[nextid]['sourceQuestSha256'],'executionStillDenied':True},'actual1201SourceContinuation':successors,'quests':rows}

def main():
 result=build(read_inputs(ROOT/'inputs'))
 (ROOT/'admission-matrix.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
 print(json.dumps({'counts':result['counts'],'errata':result['errata'],'next':result['safestNextIndependentAcceptanceChain']},ensure_ascii=False,indent=2))
if __name__=='__main__':main()
