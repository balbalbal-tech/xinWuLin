"""Read the two 50-line controlled outputs; no process or engine execution."""
from pathlib import Path
import copy,json,sys
P=Path(__file__).resolve().parent
def load(mode):return json.loads((P/('EXPECTED-'+mode+'.json')).read_text())
def same(a,b):
 assert type(a)is type(b),'JSON type'
 if isinstance(a,dict):
  assert a.keys()==b.keys(),'keys'
  for k in a:same(a[k],b[k])
 elif isinstance(a,list):
  assert len(a)==len(b),'length'
  for x,y in zip(a,b):same(x,y)
 else:assert a==b,'value'
def compare(base,new):
 same(base,load('baseline'));same(new,load('candidate'))
 changes=[(a['Case'],a['Step'])for a,b in zip(base,new)if a!=b]
 cells=[(a['Case'],a['Step'],k)for a,b in zip(base,new)for k in a['State']if a['State'][k]!=b['State'][k]]
 assert len(changes)==33 and len(cells)==66 and {x[2]for x in cells}=={'VisibleKeys','Count'}
 return {'status':'EXACT_CONTROLLED_REBUILD_MATRIX','flows_each':17,'snapshots_each':50,'changed_snapshots':33,'changed_state_fields':66,'changed_fields':['VisibleKeys','Count'],'scope':'real filter/draft/state methods; UI and BuildControlled doubles; no full View/Godot/Main/network'}
def no_duplicates(pairs):
 d={}
 for k,v in pairs:assert k not in d,'duplicate JSON key';d[k]=v
 return d
def read(p):
 b=Path(p).read_bytes();assert b.endswith(b'\n') and b.count(b'\n')==50 and b'\r'not in b
 return [json.loads(x,object_pairs_hook=no_duplicates)for x in b.decode().splitlines()]
def models():
 b=load('baseline');c=load('candidate');compare(b,c);n=0
 def reject(bb,cc):
  nonlocal n
  try:compare(bb,cc)
  except AssertionError:n+=1;return
  raise AssertionError('bad controlled matrix accepted')
 reject(b[:-1],c);reject(b,c+[c[0]]);reject(b,list(reversed(c)))
 for field,value in [('Query',''),('VisibleKeys',['B']),('Count','wrong'),('ResetDisabled',1),('IsOpen',False),('CurrentMapId',2),('SelectedMapId',2),('OwnerEpoch',8),('ViewGeneration',99),('HandlersDuringBuild',1),('RefreshPasses',2),('EntityDraft',''),('CoordinateXDraft',''),('CoordinateZDraft','')]:
  bad=copy.deepcopy(c);bad[1]['State'][field]=value;reject(b,bad)
 bad=copy.deepcopy(b);bad[0]=c[0];reject(bad,c)
 try:no_duplicates([('x',1),('x',2)])
 except AssertionError:n+=1
 else:raise AssertionError('duplicate key accepted')
 return {'synthetic_negative_models':n,'new_CSharp_execution':False}
if __name__=='__main__':
 if sys.argv[1:]==['--models']:print(json.dumps(models(),indent=2))
 else:
  assert len(sys.argv)==3
  print(json.dumps(compare(read(sys.argv[1]),read(sys.argv[2])),ensure_ascii=False,indent=2))
