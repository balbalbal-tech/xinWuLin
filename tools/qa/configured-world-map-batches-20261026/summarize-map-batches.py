"""Read-only batch evidence aggregation. Prints JSON; never edits logs or product files.
A map is counted only from a complete planned batch with all checks and a clean
engine exit/log. Failed attempts remain in the output even after successful retry.
"""
from pathlib import Path
from collections import defaultdict
import argparse,hashlib,json,os,re
P=Path(__file__).resolve().parent
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument("--plan",type=Path,default=P/"qa/map_batches/batch-plan.json")
parser.add_argument("--runs",type=Path,default=P/"runtime-logs/map-batches")
parser.add_argument("--display-root",type=Path,default=P)
args=parser.parse_args()
def shown(path):return os.path.relpath(path,args.display_root)
planpath=args.plan;plan=json.loads(planpath.read_text());planhash=hashlib.sha256(planpath.read_bytes()).hexdigest()
expected={b['id']:[int(x) for x in b['route']] for b in plan['batches']}
runs=[]
for f in sorted(args.runs.glob('batch-*.json')):
 stem=f.with_suffix('');log=Path(str(stem)+'.log')
 try:r=json.loads(f.read_text())
 except json.JSONDecodeError:
  runs.append({'file':shown(f),'classification':'INCOMPLETE_JSON_WRITE','accepted':False});continue
 if not isinstance(r,dict) or 'batchId' not in r or 'maps' not in r:continue
 def text(suffix):
  p=Path(str(stem)+suffix);return p.read_text().strip() if p.exists() else None
 lines=log.read_text().splitlines() if log.exists() else []
 errors=[{'line':i+1,'text':line} for i,line in enumerate(lines) if re.match(r'^(ERROR:|SCRIPT ERROR:)',line)]
 batch=str(r['batchId']);route=[int(x) for x in r.get('plannedRoute',[])]
 completed=text('.log.end') is not None
 clean=completed and text('.log.exit-code')=='0' and text('.log.engine-exit-code')=='0' and not errors
 shape=batch in expected and route==expected[batch] and [int(m['mapId']) for m in r['maps']]==route
 checks=all(x.get('passed') is True for x in r.get('checks',[])) and all(m.get('status')=='PASS' and m.get('checks') and all(c.get('passed') is True for c in m['checks']) for m in r['maps'])
 identity=r.get('planSha256')==planhash and r.get('expectedClientDllSha256')==plan['expectedClientDllSha256'] and r.get('configurationSha256')==plan['configSha256'] and r.get('populationPackedSha256')==plan['populationPackedSha256']
 accepted=bool(clean and shape and checks and identity and r.get('status')=='PASS' and r.get('exitCode')==0 and r.get('elapsedMilliseconds',75001)<=75000)
 classification='PASS' if accepted else 'TIMEOUT' if text('.log.exit-code') in ('124','137') else 'ENGINE_ERRORS' if errors else 'PROBE_FAILED' if r.get('status')=='FAIL' else 'IN_PROGRESS_OR_UNACCEPTED'
 result={'batchId':batch,'runId':r.get('runId'),'file':shown(f),'reportSha256':hashlib.sha256(f.read_bytes()).hexdigest(),'log':shown(log),'logSha256':hashlib.sha256(log.read_bytes()).hexdigest() if log.exists() else None,'startUtc':text('.log.start'),'endUtc':text('.log.end'),'classification':classification,'accepted':accepted,'probeElapsedMilliseconds':r.get('elapsedMilliseconds'),'plannedRoute':route,'engineExitCode':text('.log.engine-exit-code'),'wrapperExitCode':text('.log.exit-code'),'engineErrors':errors,'failedMapId':r.get('failedMapId'),'failedCheck':r.get('failedCheck'),'failureDetail':r.get('failureDetail'),'productStatusLabels':r.get('productStatusLabels',[]),'lastPhase':r.get('phase'),'maps':r['maps']}
 runs.append(result)
selected={}
for run in runs:
 if run['accepted']:selected[run['batchId']]=run
maps={}
for batch,run in selected.items():
 for m in run['maps']:
  mid=int(m['mapId']);maps[mid]={'mapId':mid,'name':m['name'],'sourceBatch':batch,'sourceRun':run['runId'],'elapsedMilliseconds':m.get('elapsedMilliseconds'),'meshInstances':m.get('mapMeshInstances'),'declaredDraws':m.get('declaredMapDraws'),'meshCountEqualsDeclaredDraws':m.get('meshCountEqualsDeclaredDraws'),'matchedNpcNodes':m.get('declaredNpcNodesMatched'),'matchedMonsterNodes':m.get('declaredMonsterNodesMatched'),'identityLabelsIncludingNewGuide':m.get('entityIdentityLabels'),'modelMeshInstances':m.get('entityModelMeshInstances'),'portalCarriersIncludingNewGuide':m.get('portalCarrierNodes'),'localPngSize':m.get('localTexturePixelSize'),'detailNpcListRows':m.get('detailNpcListRows'),'passedChecks':len(m.get('checks',[]))}
missing=sorted(set(plan['uniqueMapsIncludingStart'])-set(maps))
for run in runs:
 run['supersededByCleanSameBatchRun']=run.get('batchId') in selected and not run['accepted']
summary={'status':'PASS_ALL_29_NATIVE_HEADLESS' if not missing and len(selected)==6 else 'INCOMPLETE','scope':'Real Mono/TCP ordinary NEW-guide map traversal; only clean complete batches counted','planSha256':planhash,'expectedClientDllSha256':plan['expectedClientDllSha256'],'selectedSuccessfulBatches':{b:r['runId'] for b,r in selected.items()},'successfulBatchCount':len(selected),'requiredBatchCount':6,'uniqueMapsPassed':len(maps),'requiredUniqueMaps':29,'missingMapIds':missing,'uniqueMatchedNpcNodes':sum(m['matchedNpcNodes'] or 0 for m in maps.values()),'uniqueMatchedMonsterNodes':sum(m['matchedMonsterNodes'] or 0 for m in maps.values()),'uniqueIdentityLabelsIncludingNewGuides':sum(m['identityLabelsIncludingNewGuide'] or 0 for m in maps.values()),'uniquePortalCarriersIncludingNewGuides':sum(m['portalCarriersIncludingNewGuide'] or 0 for m in maps.values()),'gpuPixelsVerified':False,'originalGsPairingRecovered':False,'originalPortalFxRecovered':False,'combatVerified':False,'hostExitReviewedByThisScript':False,'maps':[maps[i] for i in sorted(maps)],'allAttemptsIncludingFailures':runs}
print(json.dumps(summary,ensure_ascii=False,indent=2))
