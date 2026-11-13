"""Full expected snapshots, not a native event model."""
from pathlib import Path
import json,copy
S=Path(__file__).resolve().parent
def expected(g):return json.loads((S/('EXPECTED-'+g+'.json')).read_text())
def read(p):
 b=Path(p).read_bytes();assert b.endswith(b'\n')and b.count(b'\n')==9
 return [json.loads(x)for x in b.decode().splitlines()]
def compare(b,c):
 assert b==expected('baseline')and c==expected('candidate'),'full oracle mismatch'
 assert all(x['BeforeAction']==y['BeforeAction']and x['AfterAction']==y['AfterAction']for x,y in zip(b,c))
 changed=[x['Case']for x,y in zip(b,c)if x!=y]
 assert changed==['self-new-position','self-same-position']
 return dict(flows_each=9,snapshots_each=27,changed_cases=changed,full_oracle_equal=True,baseline_is_owner42=True,full_View=False,native=False,network=False)
def models():
 b=expected('baseline');c=expected('candidate');bad=[(b[:-1],c),(b,c[:-1]),(list(reversed(b)),c)]
 for i in [1,2]:
  x=copy.deepcopy(c);x[i]['AfterDeferred']=b[i]['AfterDeferred'];bad.append((b,x))
 for i in [3,4,5,6]:
  x=copy.deepcopy(c);x[i]['AfterDeferred']['Ui']['MarkerVisible']=False;bad.append((b,x))
 for key in ['Selected','Owner','Generation']:
  x=copy.deepcopy(c);x[0]['AfterDeferred']['Ui'][key]=999;bad.append((b,x))
 for a,z in bad:
  try:compare(a,z)
  except AssertionError:pass
  else:raise AssertionError('bad complete snapshot accepted')
 return dict(synthetic_negative_models=len(bad))
if __name__=='__main__':
 import sys
 b,c=(read(sys.argv[1]),read(sys.argv[2]))if len(sys.argv)>1 else(expected('baseline'),expected('candidate'))
 print(json.dumps(dict(comparison=compare(b,c),models=models()),ensure_ascii=False,indent=2))
