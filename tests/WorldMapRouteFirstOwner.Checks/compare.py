"""Compare complete before/candidate queue observations; read-only."""
from pathlib import Path
import json,copy
S=Path(__file__).resolve().parent
def expected(g):return json.loads((S/('EXPECTED-'+g+'.json')).read_text())
def read(p):
 b=Path(p).read_bytes();assert b.endswith(b"\n")and b.count(b"\n")==16
 return [json.loads(x)for x in b.decode().splitlines()]
def compare(before,after):
 assert before==expected('baseline')and after==expected('candidate'),'full oracle mismatch'
 assert all(a['Before']==b['Before']for a,b in zip(before,after))
 changed=[a['Case']for a,b in zip(before,after)if a!=b]
 assert changed==['portal-B','entity-C','same-point-new-target','invalid-portal-clear','filter-clear','center-B','consume-once']
 return dict(flows_each=16,snapshots_each=32,changed_cases=changed,full_oracle_equal=True,
 full_View=False,native=False,network=False,duplicate_callback_is_artificial=True)
def models():
 b=expected('baseline');c=expected('candidate');bad=[(b[:-1],c),(b,c[:-1]),(list(reversed(b)),c)]
 for case in ['portal-B','entity-C','same-point-new-target','invalid-portal-clear','filter-clear','center-B','consume-once']:
  x=copy.deepcopy(c);i=next(i for i,r in enumerate(x)if r['Case']==case);x[i]['After']=copy.deepcopy(b[i]['After']);bad.append((b,x))
 for key,value in [('Selected',8),('Owner',99),('Generation',999),('ClearCalls',999)]:
  x=copy.deepcopy(c);x[0]['After'][key]=value;bad.append((b,x))
 x=copy.deepcopy(c);x[7]['After']=copy.deepcopy(x[7]['Before']);bad.append((b,x))
 for left,right in bad:
  try:compare(left,right)
  except AssertionError:pass
  else:raise AssertionError('bad comparison accepted')
 return dict(synthetic_negative_models=len(bad))
if __name__=='__main__':
 import sys
 b,c=(read(sys.argv[1]),read(sys.argv[2]))if len(sys.argv)>1 else(expected('baseline'),expected('candidate'))
 print(json.dumps(dict(comparison=compare(b,c),models=models()),ensure_ascii=False,indent=2))
