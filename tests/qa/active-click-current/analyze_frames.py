"""Read-only QA measurements. Not authority, no acceptance threshold changes."""
import json,math,pathlib,sys
p=pathlib.Path(sys.argv[1]);f=json.loads((p/'monster-render-frames.json').read_text());r=json.loads((p/'main-result.json').read_text());steps=[];zeros=0;moving=0;lag=[];speeds=[];run=0;runzero=0;heads=[]
def owner(x):return(x['player']['MapEpoch'],x['lifeSequence'],x['pose']['Generation'],x['pose']['LifeId'])
for x in f:
 heads.append(abs((x['actor']['heading']-x['pose']['Heading']+180)%360-180))
 if x['playerHp']>0:
  lag.append(math.hypot(x['actor']['X']-x['pose']['X'],x['actor']['Z']+x['pose']['Z']))
  if x['pose']['Moving']:moving+=1
  if x['actor']['clip']=='run':run+=1
for a,b in zip(f,f[1:]):
 if owner(a)!=owner(b):continue
 step=math.dist([a['actor'][k] for k in ['X','Y','Z']],[b['actor'][k] for k in ['X','Y','Z']]);steps.append(step)
 if b['delta']>0:speeds.append(step/b['delta'])
 if b['playerHp']>0 and step<1e-6:
  if b['pose']['Moving']:zeros+=1
  if b['actor']['clip']=='run':runzero+=1
out={'passed':r['passed'],'checks':len(r['checks']),'frames':len(f),'movingAliveFrames':moving,'movingAliveZeroStepFrames':zeros,'visibleRunAliveFrames':run,'visibleRunAliveZeroStepFrames':runzero,'sameOwnerFramePairs':len(steps),'maxSameOwnerRenderStep':max(steps,default=0),'maxStepDividedByObservedDelta':max(speeds,default=0),'meanSameOwnerRenderStep':sum(steps)/len(steps) if steps else 0,'maxDisplayedHorizontalDistanceFromLatestAdmittedEndpoint':max(lag,default=0),'maxActorVsLatestAuthoritativeHeadingDegrees':max(heads,default=0),'scopeExclusion':'epoch/lifeSequence/entityGeneration/LifeId changes excluded from step statistics','note':'Actual process samples; no artificial latency; input policy identical but live scheduling/packet timing not bit-identical. Lag/zero startup preserved. Raw pose is authority, displayed segment position is presentation only.'}
(p/'monster-frame-analysis.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out,indent=2))
