#!/usr/bin/env python3
"""Fail-closed probes against independent oracle comparator; never edit baseline or oracle."""
from pathlib import Path
import argparse,copy,json,subprocess,tempfile,hashlib
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('actual',type=Path);ap.add_argument('--output',type=Path,required=True);a=ap.parse_args()
base=json.loads(a.actual.read_text());sendcase=next(i for i,c in enumerate(base['cases']) if any(e['kind']=='Send' for e in c['events']))
def missing_case(x):x['cases'].pop()
def duplicate_case(x):x['cases'].append(copy.deepcopy(x['cases'][0]))
def wrong_read(x):next(e for e in x['cases'][0]['events'] if e['kind']=='Read64')['value']='0xffff'
def skipped_head(x):x['cases'][0]['events'].pop(7)
def wrong_send(x):next(e for e in x['cases'][sendcase]['events'] if e['kind']=='Send')['link']=-12345
def false_identity(x):x['cases'][sendcase]['bufferIdentityVerified']=False
def changed_packet(x):x['cases'][sendcase]['packetHexAfter']='00'
def wrong_termination(x):x['cases'][0]['termination']='UnsupportedModifier'
rows=[]
with tempfile.TemporaryDirectory(prefix='aoi34-comparator-',dir=str(a.output.parent)) as d:
 for name,mut in [('missing_case',missing_case),('duplicate_case',duplicate_case),('wrong_read',wrong_read),('skipped_head',skipped_head),('wrong_send',wrong_send),('false_buffer_identity',false_identity),('changed_packet',changed_packet),('wrong_termination',wrong_termination)]:
  x=copy.deepcopy(base);mut(x);f=Path(d)/(name+'.json');f.write_text(json.dumps(x))
  p=subprocess.run(['python3',str(P/'source/compare_actual.py'),str(f)],capture_output=True,text=True)
  assert p.returncode!=0,'comparator accepted '+name
  assert 'Traceback' not in p.stderr or 'duplicate actual case id' in p.stderr,'unexpected comparator infrastructure failure '+p.stderr
  rows.append({'probe':name,'exit':p.returncode,'status':'REJECTED'})
a.output.write_text(json.dumps({'status':'PASS','actual_sha256':hashlib.sha256(a.actual.read_bytes()).hexdigest(),'count':len(rows),'probes':rows},indent=2)+'\n')
print('PASS',len(rows),'oracle-comparator fail-closed probes')
