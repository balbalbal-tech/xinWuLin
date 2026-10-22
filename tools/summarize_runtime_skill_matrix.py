#!/usr/bin/env python3
"""Read only: summarize completed real-TCP logs; reject partial or missing roots."""
import argparse,json,pathlib
p=argparse.ArgumentParser();p.add_argument('original',type=pathlib.Path);p.add_argument('variant',type=pathlib.Path);a=p.parse_args();required={24,25,27,28,31,107,110,2359,2360};out={}
for name,path in [('original',a.original),('NEW',a.variant)]:
 text=path.read_text();casts=[json.loads(l[len('SAFE_CAST '):]) for l in text.splitlines() if l.startswith('SAFE_CAST ')];final=[int(l.rsplit(' ',1)[1]) for l in text.splitlines() if l.startswith('FINALPASS RuntimeSkillConfigurationTcp ')]
 if len(final)!=1 or 'EXIT_CODE=0' not in text or {x['Source'] for x in casts}!=required or text.count('PASS exact durable replay no second debit')!=len(casts):raise SystemExit('incomplete-tcp-proof:'+name)
 rows=[]
 for skill in sorted(required):
  values=[x for x in casts if x['Source']==skill]
  if any(x['Before']-x['After']!=x['Cost'] or x['World']!=56 or x['Catalog']!=46 for x in values) or not any(x['Damage']>0 for x in values):raise SystemExit('invalid-debit-or-no-real-hit:'+str(skill))
  for label in ['PASS cold pending cancels without refund second charge or impact '+str(skill),'PASS cold pending no RNG damage or outgoing recast '+str(skill)]:
   if label not in text:raise SystemExit('missing-proof:'+label)
  rows.append({'sourceSkillId':skill,'attempts':values,'positiveDamageObserved':True,'replayNoSecondDebit':True,'preImpactColdCancelNoRefundNoSecondDebitNoDamage':True})
 out[name]={'checks':final[0],'catalog':46,'world':56,'rows':rows}
print(json.dumps(out,indent=2)+'\n')
