from pathlib import Path
import json,sys
for name in sys.argv[1:]:
 b=Path('recovery-2350/client/wild-ai-production-run1')/name;m=json.loads((b/'main-result.json').read_text());t=json.loads((b/'traffic-observer.json').read_text());assert t['complete'];e=m['events'];boundary=next(x['value']['utc'] for x in e if x['kind']=='explicit-attack-boundary');attacks=[x for x in t['events'] if x.get('direction')=='client-to-host' and x.get('opcode')==63028];assert len(attacks)==t['outgoingAttackFrames']==1 and all(x['unixMs']>=boundary for x in attacks)
 windows=[]
 for label in ('five-metre','near-contact'):
  start=next(x for x in e if x['kind']=='passive-window-start' and x['value']['label']==label);end=next(x for x in e if x['kind']=='passive-window-end' and x['value']['label']==label);samples=[x['value'] for x in e if x['kind']=='passive-sample' and x['value']['label']==label]
  assert end['at']-start['at']>=7.999 and end['value']['utc']-start['value']['utc']>=7900 and len(samples)>=20
  first=samples[0]
  for s in samples:assert s['requests']==0 and s['Life']['Hp']==100 and s['Hp']['Hp']==100 and s['Pose']==first['Pose'] and not s['Pose']['Moving'] and s['nativeSegmentClear'] and s['clip']=='idle'
  assert not any(start['value']['utc']<=x['unixMs']<=end['value']['utc'] for x in attacks)
  windows.append({'label':label,'elapsedMilliseconds':end['value']['utc']-start['value']['utc'],'engineSeconds':round(end['at']-start['at'],3),'samples':len(samples),'actualDistance':first['actualDistance'],'target':first['Pose']['EntityId'],'generation':first['Pose']['Generation'],'hp100AndIdle':True,'outgoingAttackFrames':0})
 result={'passiveBoundaryAuditPassed':True,'mainPassed':m['passed'],'run':str(b),'observerComplete':True,'windows':windows,'attackFramesBeforeExplicitBoundary':0,'attackFramesAfterExplicitBoundary':1,'scope':'Full completed transparent relay observation plus UTC Main passive windows; failed overall Main attempt remains failed. This proves passive baseline only for tested source target/positions/durations.'};Path('recovery-2350/store/wild-production-entry-audit',name+'-PASSIVE_AUDIT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
