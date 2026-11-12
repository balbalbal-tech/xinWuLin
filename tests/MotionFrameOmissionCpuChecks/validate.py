from pathlib import Path
import json,hashlib
P=Path(__file__).resolve().parent
h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
m=json.loads((P/'FILES.json').read_text())
for n,x in m.items():assert (P/n).stat().st_size==x['bytes'] and h(P/n)==x['sha256'],n
r=json.loads((P/'ACTUAL-REPORT.json').read_text());i=json.loads((P/'RAW-IDENTITY-PROJECTION.json').read_text());a=json.loads((P/'ACTUAL-RECEIPT-PROJECTION.json').read_text())
assert (P/'ACTUAL-RUN.log').read_text().splitlines()==['CHECK '+x for x in r['labels']]+['PASS motion_omission_counterexample 4']
assert len(r['labels'])==4 and r['fixed_revision']==20 and not r['observe_position_executed'] and not r['actual_travel_reproduced'] and not r['actual_main'] and not r['production_patch_approved']
assert r['observations']==[dict(label=l,command=c,route_active=ra,hold_run=False,terminal=t,arrived=ar) for l,c,ra,t,ar in zip(r['labels'],[1,0,1,2],[False,False,True,False],[True,False,False,True],[True,False,False,False])]
assert [s['exit_code'] for s in a['stages']]==[0,0] and a['outer_exit']==0 and a['cleanup']['scans']==[[],[],[]] and a['cleanup']['original_pid_start_gone'] and a['cleanup']['flock_acquired_released']
for n,v in i['documents'].items():assert h(P/n)==v
assert r['shared_mvid']==i['shared']['mvid']
assert 'CS0246' in (P/'PRIOR-COMPILE-FAILURE.log').read_text()
print('PASS static evidence only; no SDK')
