#!/usr/bin/env python3
"""Only complete clean six-batch runs count toward unique31 acceptance."""
from pathlib import Path
import json,hashlib
from validate_run import validate
H=Path(__file__).resolve().parent;plan=json.loads((H/'qa/plan.json').read_text());digest=hashlib.sha256((H/'qa/plan.json').read_bytes()).hexdigest();attempts=[];selected={}
for directory in sorted((H/'runs').glob('*')) if (H/'runs').exists() else []:
 process=directory/'process-result.json'
 if not process.exists():attempts.append(dict(run=directory.name,status='INCOMPLETE_NO_TERMINAL_PROCESS_RESULT'));continue
 r=json.loads(process.read_text());item=dict(run=directory.name,batchId=r.get('batchId'),status=r['status'],error=r.get('error'))
 nodes=directory/'population-nodes.json'
 if nodes.exists():
  n=json.loads(nodes.read_text());item['mapStatuses']=[{k:m.get(k) for k in ['mapId','status','phase','failedCheck']} for m in n.get('maps',[])];item['failedCheck']=n.get('failedCheck')
 if r['status']=='PASS':
  try:
   assert r['allOwnedProcessesStopped'] and r['frozenInputsUnchanged'] and r['preflight']['planSha256']==digest
   audit=validate(directory,plan);assert audit['status']=='PASS';item['qualifiedCompleteBatch']=True;selected[audit['batchId']]=(directory,audit)
  except Exception as ex:item['status']='INVALID_PASS_EVIDENCE';item['error']=str(ex)
 attempts.append(item)
unique={}
for directory,audit in selected.values():
 for row in audit['maps']:unique[row['clientMapId']]=row|dict(sourceRun=directory.name,sourceBatch=audit['batchId'])
missing=sorted(set(plan['mapIds'])-unique.keys());complete=len(selected)==6 and not missing
out=dict(status='PASS_ALL31_SOURCE_POPULATION_WIRE_AND_NODE_ACCEPTANCE' if complete else 'NOT_COMPLETE_NO_FULL31_CREDIT',planSha256=digest,baselineMainCommit=plan['baselineMainCommit'],selectedSuccessfulBatches={k:v[0].name for k,v in selected.items()},requiredBatches=6,successfulBatches=len(selected),requiredUniqueMapIds=plan['mapIds'],uniquePassedMaps=len(unique),missingMapIds=missing,sourceEntityCountAcrossUniquePassedMaps=sum(r['sourceEntityCount'] for r in unique.values()),sourceRoleCountsAcrossUniquePassedMaps={role:sum(r['roleCounts'][role] for r in unique.values()) for role in ['Npc','Monster','Portal']},newGuideCarriersAcrossUniquePassedMaps=len(unique),newGuidesAreNotSourcePopulation=True,gpuPixelsVerified=False,aiCombatVerified=False,questInteractionsVerified=False,originalGsAuthorityRecovered=False,maps=[unique[k] for k in sorted(unique)],allAttemptsIncludingFailures=attempts)
(H/'runtime-aggregate.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:v for k,v in out.items() if k not in ['maps','allAttemptsIncludingFailures']},ensure_ascii=False,indent=2))
