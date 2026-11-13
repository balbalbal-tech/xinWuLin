"""Compare actual before/candidate controlled matrices. No compiler, UI or process launch."""
from pathlib import Path
import json,copy,sys
ROOT=Path(__file__).resolve().parent
def decode(text):
 def pairs(items):
  out={}
  for k,v in items:
   assert k not in out,'duplicate key';out[k]=v
  return out
 return json.loads(text,object_pairs_hook=pairs)
def equal(a,b):
 assert type(a)is type(b),'type'
 if isinstance(a,dict):
  assert set(a)==set(b),'keys'
  for k in a:equal(a[k],b[k])
 elif isinstance(a,list):
  assert len(a)==len(b),'length'
  for x,y in zip(a,b):equal(x,y)
 else:assert a==b,'value'
def compare(before,after):
 equal(before,decode((ROOT/'EXPECTED-baseline.json').read_text()))
 equal(after,decode((ROOT/'EXPECTED-candidate.json').read_text()))
 changes=[]
 allowed={'zoom-keep','fit-keep','sort-keep','refresh-keep','latest-write','same-word-new-write','spaces-preserved','numeric'}
 for a,b in zip(before['Rows'],after['Rows']):
  assert a['Id']==b['Id'];fields=[k for k in a if a[k]!=b[k]]
  if a['Id']in allowed:assert set(fields)=={'Query','VisibleKeys','Count','ResetDisabled'}
  else:assert not fields
  changes.extend((a['Id'],k)for k in fields)
 return {'status':'EXACT_CONTROLLED_BEFORE_AFTER_MATCH','cases_each':30,'changed_rows':8,'changed_cells':len(changes),'only_filter_text_visibility_count_reset_changed':True,'real_Godot_Main_transport':False}
def models():
 a=decode((ROOT/'EXPECTED-baseline.json').read_text());b=decode((ROOT/'EXPECTED-candidate.json').read_text());compare(a,b)
 bad=[]
 for key,value in [('Query','stale'),('ViewGeneration',999),('HandlersDuringBuild',1),('IsOpen',1)]:
  x=copy.deepcopy(b);x['Rows'][0][key]=value;bad.append((a,x))
 x=copy.deepcopy(b);x['Rows'].pop();bad.append((a,x))
 x=copy.deepcopy(a);x['Rows'][0]['Query']='少林';bad.append((x,b))
 x=copy.deepcopy(b);x['Godot_Main_Transport']=True;bad.append((a,x))
 for x,y in bad:
  try:compare(x,y)
  except AssertionError:pass
  else:raise AssertionError('bad controlled matrix accepted')
 try:decode('{"Cases":30,"Cases":30}')
 except AssertionError:pass
 else:raise AssertionError('duplicate accepted')
 return {'status':'SYNTHETIC_MATRIX_MODELS_ONLY','negative_models':8,'planned_cases_each':30,'new_CSharp_execution':False}
if __name__=='__main__':
 if sys.argv[1:]==['--self-test']:out=models()
 else:
  assert len(sys.argv)==3
  out=compare(decode(Path(sys.argv[1]).read_text()),decode(Path(sys.argv[2]).read_text()))
 print(json.dumps(out,ensure_ascii=False,indent=2))
