"""Compare one actual JSON document against the 30-row planned oracle. No process launch."""
from pathlib import Path
import copy,json,sys
ROOT=Path(__file__).resolve().parent
def decode(text):
 def pairs(items):
  d={}
  for k,v in items:
   if k in d:raise AssertionError("duplicate JSON key")
   d[k]=v
  return d
 return json.loads(text,object_pairs_hook=pairs)
def equal(a,b):
 assert type(a)is type(b),"type"
 if isinstance(a,dict):
  assert set(a)==set(b),"keys"
  for k in a:equal(a[k],b[k])
 elif isinstance(a,list):
  assert len(a)==len(b),"length"
  for x,y in zip(a,b):equal(x,y)
 else:assert a==b,"value"
def compare(actual):
 expected=decode((ROOT/"EXPECTED.json").read_text())
 equal(actual,expected)
 return dict(status="EXACT_PORTAL_INTENT_PROJECTION_ORACLE_MATCH",rows=30,all_window_state_reads_unchanged=True,
  source_owner_and_catalog_cases=True,Main_View_Godot_transport=False)
def selftest():
 expected=decode((ROOT/"EXPECTED.json").read_text());compare(expected);bad=[]
 for field,value in [("Text","wrong target"),("OwnerEpoch",99),("StateUnchanged",False),("IsOpen",1)]:
  x=copy.deepcopy(expected);x["Rows"][3][field]=value;bad.append(x)
 x=copy.deepcopy(expected);x["Rows"].pop();bad.append(x)
 x=copy.deepcopy(expected);x["Rows"][0],x["Rows"][1]=x["Rows"][1],x["Rows"][0];bad.append(x)
 x=copy.deepcopy(expected);x["Extra"]=True;bad.append(x)
 for x in bad:
  try:compare(x)
  except AssertionError:pass
  else:raise AssertionError("bad matrix accepted")
 try:decode('{"Checks":30,"Checks":30}')
 except AssertionError:pass
 else:raise AssertionError("duplicate accepted")
 return dict(status="SYNTHETIC_ORACLE_MODELS_ONLY",negative_models=len(bad)+1,planned_rows=30,new_CSharp_execution=False)
if __name__=="__main__":
 if sys.argv[1:]==["--self-test"]:r=selftest()
 else:
  assert len(sys.argv)==2
  r=compare(decode(Path(sys.argv[1]).read_text()))
 print(json.dumps(r,indent=2))
