#!/usr/bin/env python3
"""Independent comparison against frozen source-first golden traces. No SDK invocation."""
from pathlib import Path
import argparse,json,hashlib
p=argparse.ArgumentParser();p.add_argument('actual',type=Path);a=p.parse_args();h=Path(__file__).resolve().parent
freeze=json.loads((h/'ORACLE_FREEZE.json').read_text())
for f in freeze['files']:
 assert hashlib.sha256((h/f['path']).read_bytes()).hexdigest()==f['sha256'],f"frozen oracle drift: {f['path']}"
expected=json.loads((h/'EXPECTED_RAW_TRACES.json').read_text())['cases'];actual_root=json.loads(a.actual.read_text());actual=actual_root['cases']
assert len({x['id'] for x in actual})==len(actual),'duplicate actual case id'
byid={x['id']:x for x in actual};failures=[];results=[]
if set(byid)!={x['id'] for x in expected}:failures.append({'issue':'case-set mismatch','actual':sorted(byid),'expected':sorted(x['id'] for x in expected)})
for e in expected:
 x=byid.get(e['id']);problems=[]
 if x is None:problems.append({'issue':'missing case'})
 else:
  term=x.get('termination',x.get('outcome'))
  if term!=e['termination']:problems.append({'issue':'termination','actual':term,'expected':e['termination']})
  if x.get('packetHexAfter',x.get('packetHex'))!=e['packetHexAfter']:problems.append({'issue':'packet after differs','actual':x.get('packetHexAfter',x.get('packetHex')),'expected':e['packetHexAfter']})
  if x.get('bufferIdentityVerified') is not True:problems.append({'issue':'buffer backing identity was not independently verified true'})
  act=x.get('events',[]);exp=e['events']
  if len(act)!=len(exp):problems.append({'issue':'event count','actual':len(act),'expected':len(exp)})
  mismatches=[]
  for i,(u,v) in enumerate(zip(act,exp)):
   if u!=v:
    mismatches.append({'index':i,'actual':u,'expected':v})
    if len(mismatches)>=4:break
  if mismatches:problems.append({'issue':'raw read/send order/value mismatch','first_mismatches':mismatches})
 results.append({'id':e['id'],'status':'FAIL' if problems else 'PASS','expected_events':len(e['events']),'expected_sends':sum(q['kind']=='Send' for q in e['events']),'problems':problems})
 if problems:failures.append({'id':e['id'],'problems':problems})
out={'status':'PASS' if not failures else 'FAIL','scope':'Independent frozen source-first 12-case raw read/send trace comparison; not original GS/network/bridge execution','oracle_freeze_sha256':hashlib.sha256((h/'ORACLE_FREEZE.json').read_bytes()).hexdigest(),'actual_path':str(a.actual),'actual_sha256':hashlib.sha256(a.actual.read_bytes()).hexdigest(),'case_count':len(expected),'total_expected_events':sum(len(e['events']) for e in expected),'total_expected_sends':sum(q['kind']=='Send' for e in expected for q in e['events']),'cases':results,'failures':failures}
print(json.dumps(out,ensure_ascii=False,indent=2));raise SystemExit(bool(failures))
