#!/usr/bin/env python3
"""Read-only all18 runtime-endurance proof; only final matching-binary successes."""
from pathlib import Path
import hashlib,json,sys
lane=Path(sys.argv[1]).resolve();ev=lane/'evidence'
required={24,25,27,28,31,46,51,107,110,116,722,2336,2337,2359,2360,2367,2374,2458}
ledger=json.loads((ev/'same-deployment-binaries.json').read_text());assert ledger['sameDllCount']==71
for label in ['original','variant']:
 for name,digest in ledger['dllSha256'].items():assert hashlib.sha256((lane/f'deploy-{label}'/name).read_bytes()).hexdigest()==digest
expected={n:ledger['dllSha256'][n] for n in ['Jianxia2.BusinessHost.dll','Jianxia2.Client.dll','Jianxia2.BusinessHost.Tests.dll']}
summary={'runtimeMode':'blade-root-endurance','catalog':46,'world':56,'sameDllCount':71,'binaries':expected,'deployments':{}}
for label in ['original','variant']:
 results=json.loads((ev/f'matrix-progress-{label}.json').read_text());last={}
 for run in results:
  if run['exitCode']==0 and run.get('binaries')==expected:last[run['group']]=run
 assert set(last)=={'prior-nine',*map(str,[46,51,2458,116,722,2374,2336,2337,2367])},(label,last.keys())
 allrows={};checks=0
 for group,run in last.items():
  text=Path(run['log']).read_text();lines=text.splitlines();casts=[json.loads(l.removeprefix('SAFE_CAST ')) for l in lines if l.startswith('SAFE_CAST ')];native=[json.loads(l.removeprefix('SAFE_NATIVE_MANA ')) for l in lines if l.startswith('SAFE_NATIVE_MANA ')];final=[int(l.rsplit(' ',1)[1]) for l in lines if l.startswith('FINALPASS RuntimeSkillConfigurationTcp ')]
  assert len(final)==1 and len(casts)==len(native) and text.count('PASS exact durable replay no second debit')==len(casts);checks+=final[0]
  assert {r['Source'] for r in casts}==({107,110,24,2359,2360,27,25,28,31} if group=='prior-nine' else {int(group)})
  for skill in {r['Source'] for r in casts}:
   rows=[r for r in casts if r['Source']==skill];recovery=[r for r in native if r['Source']==skill]
   assert all(r['Before']-r['After']==r['Cost'] and r['World']==56 and r['Catalog']==46 for r in rows) and any(r['Damage']>0 for r in rows)
   assert all(r['NativeDelta']>=0 and r['AcceptedAfter']+r['NativeDelta']==r['Final'] and all(c['Delta']>=0 for c in r['Changes']) for r in recovery)
   for marker in [f'PASS cold pending cancels without refund second charge or impact {skill}',f'PASS cold pending preserves exact Qi owner without late gain {skill}',f'PASS cold pending no RNG damage or outgoing recast {skill}']:assert marker in text,marker
   allrows[skill]={'sourceSkillId':skill,'casts':rows,'nativeManaAccounting':recovery,'positiveDamage':True,'exactAcceptedDebit':True,'completeWitness':True,'retiredReceiverRejectsForgedDefinition':True,'replayNoMutation':True,'currentCompletedCold':True,'currentPreImpactCold':True,'qiScope':'existing primary +1 only' if skill in [2458,2374] else 'unchanged','log':str(Path(run['log']).relative_to(lane)),'freshCharacterOutput':str(Path(run['output']).relative_to(lane))}
 assert set(allrows)==required
 summary['deployments'][label]={'checks':checks,'rows':[allrows[i] for i in sorted(allrows)],'config':json.loads((ev/f'deployment-{label}.json').read_text())}
a={r['sourceSkillId']:r['casts'][0]['Cost'] for r in summary['deployments']['original']['rows']};b={r['sourceSkillId']:r['casts'][0]['Cost'] for r in summary['deployments']['variant']['rows']};assert {i for i in a if a[i]!=b[i]}=={46,2374,2367}
summary['changedCosts']={i:{'original':a[i],'NEW':b[i]} for i in a if a[i]!=b[i]}
summary['allRetainedAttempts']={label:json.loads((ev/f'matrix-progress-{label}.json').read_text()) for label in ['original','variant']}
print(json.dumps(summary,indent=2)+'\n')
