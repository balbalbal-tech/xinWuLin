#!/usr/bin/env python3
"""Recheck full current actual observations against frozen source using historical
review equations. This rerun is implementation verification, not independent review.
"""
import argparse,hashlib,json
from pathlib import Path
from source_io import D,load_json,verify_frozen,sha,decoded_bytes

def check(actual,case):
 exp=case['expected'];events=exp['observable_reads']
 assert actual['id']==case['id'] and actual['result']=='PASS'
 assert actual['observable_read_count']==len(events),case['id']
 expected=hashlib.sha256(json.dumps(events,separators=(',',':'),ensure_ascii=True).encode()).hexdigest()
 assert actual['observable_reads_sha256']==expected,case['id']
 assert actual['final_checker_sha256']==exp['final_state']['checker_sha256'],case['id']
 assert actual['final_count']==exp['final_state']['count'] and actual['consumed']==exp['consumed'],case['id']
def main():
 p=argparse.ArgumentParser();p.add_argument('--actual',type=Path,required=True);a=p.parse_args();verify_frozen();result=load_json(a.actual);assert result['result']=='PASS'
 oracle=D/'source/oracle';count=0
 for key,name,n in [('scenarios','source_scenarios.json',355),('linked_scenarios','linked_scenarios.json',84),('chained_scenarios','chained_scenarios.json',2),('reset_scenarios','reset_scenarios.json',8)]:
  cases=load_json(oracle/name)['scenarios'];actual=result[key];assert len(cases)==len(actual)==n
  for x,y in zip(actual,cases):
   assert x['id']==y['id'] and x['result']=='PASS'
   if key=='scenarios':check(x,y);count+=1
   elif key=='chained_scenarios':
    assert len(x['calls'])==len(y['calls'])==3
    for xx,yy in zip(x['calls'],y['calls']):check(xx,yy);count+=1
   else:
    check(x['first'],y['first']);check(x['second'],y['second']);count+=2
    if key=='reset_scenarios':assert x['actual_reset_checker_sha256']==y['between_calls']['expected_state']['checker_sha256']
 assert count==545 and result['new_guard_cases']==20 and result['assertions']==9355
 for name,value in result['oracle_file_sha256'].items():assert hashlib.sha256(__import__('source_io').decoded_bytes(oracle/name)).hexdigest()==value
 assert hashlib.sha256(decoded_bytes(a.actual)).hexdigest()=='25b2457331a3ec2e931e271e79a5aeef760e58165c4caf34dd743c29cddcaebb'
 print(json.dumps(dict(result='PASS',scope='Current runtime output rechecked with historical review equations; not independent review',caller_invocations=545,reset_boundaries=8,new_guard_cases=20,assertions=9355,decoded_bytes=len(decoded_bytes(a.actual)),decoded_sha256=hashlib.sha256(decoded_bytes(a.actual)).hexdigest(),stored_bytes=a.actual.stat().st_size,stored_sha256=sha(a.actual)),indent=2))
if __name__=='__main__':main()
