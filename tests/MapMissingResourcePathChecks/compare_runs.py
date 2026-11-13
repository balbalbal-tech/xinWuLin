"""Read two actual BCL documents, or test synthetic expected matrices only."""
from pathlib import Path
import json,copy,sys
SITES=[("asset","Configured-world asset is missing","terrain.png"),("map","Converted map is missing","map.json"),("navigation","Source-native navigation is missing","navigation.json.gz"),("ground","Source ground colliders are missing","ground.json.gz"),("rendering","Unflattened source renderer geometry is missing","rendering.json.gz")]
def expected(mode):
 rows=[]
 for name,base,filename in SITES:
  for variant in ["ascii","unicode"]:
   path=("res://assets/maps/map1/"if variant=="ascii"else"res://assets/maps/中文 地图/")+filename
   message=base if mode=="baseline"else base+": "+path
   rows.append(dict(Id=name+":"+variant,Path=path,Message=message,FileName=path,ExceptionType="System.IO.FileNotFoundException",
    HResult=-2147024894,InnerExceptionIsNull=True,Recoverable=True,Diagnostic="NEW 世界未就绪："+"数据被拒绝："+message))
 return dict(Schema="map-missing-resource-message-v1",Mode=mode,Rows=rows)
def read(path):
 def pairs(items):
  d={}
  for k,v in items:
   if k in d:raise AssertionError("duplicate JSON key")
   d[k]=v
  return d
 return json.loads(Path(path).read_text(),object_pairs_hook=pairs)
def compare(b,a):
 assert b==expected("baseline"),"exact baseline"
 assert a==expected("candidate"),"exact candidate"
 fields=[]
 for x,y in zip(b["Rows"],a["Rows"]):
  changed=[k for k in x if x[k]!=y[k]]
  assert changed==["Message","Diagnostic"]
  assert x["Path"]not in x["Message"]and y["Path"]in y["Message"]
  fields.extend(changed)
 return dict(status="BCL_MISSING_PATH_MATRICES_MATCH",sites=5,rows_each=10,path_visible_messages=10,
  changed_text_cells=len(fields),type_filename_hresult_recoverable_unchanged=True,
  Godot_or_Main_or_resource_IO=False,diagnostic_field="source-bound concatenation, not actual UI")
def selftest():
 b=expected("baseline");a=expected("candidate");compare(b,a)
 bad=[]
 for key,value in [("Message","wrong"),("FileName","wrong"),("HResult",0),("ExceptionType","System.Exception"),("Recoverable",False)]:
  x=copy.deepcopy(a);x["Rows"][0][key]=value;bad.append(x)
 x=copy.deepcopy(a);x["Rows"].pop();bad.append(x)
 for x in bad:
  try:compare(b,x)
  except AssertionError:pass
  else:raise AssertionError("bad candidate accepted")
 x=copy.deepcopy(b);x["Rows"][0]["Message"]=a["Rows"][0]["Message"]
 try:compare(x,a)
 except AssertionError:pass
 else:raise AssertionError("bad baseline accepted")
 return dict(synthetic_negative_models=len(bad)+1,planned_rows=10,new_CSharp_execution=False)
if __name__=="__main__":
 if sys.argv[1:]==["--self-test"]:result=selftest()
 else:
  assert len(sys.argv)==3
  result=compare(read(sys.argv[1]),read(sys.argv[2]))
 print(json.dumps(result,indent=2))
