"""Compare two actual full-file C# output matrices. Pure JSON, no CLR/engine."""
from pathlib import Path
import argparse,json
BITS=(False,True);CODES=("", "target_not_navigable", "unknown_fixture_code")
OPTIONS={"empty":[], "single_ready":[("a",True,"")], "single_blocked":[("a",False,"target_not_navigable")], "mixed":[("a",False,"target_not_navigable"),("b",True,"")], "all_blocked":[("a",False,"target_not_navigable"),("b",False,"source_map_unknown")], "all_ready":[("a",True,""),("b",True,"")]}
OLD_SELECTED="[已请求] 等待服务器切图";OLD_OTHER="[等待] 已有传送请求处理中"
CHANGES={OLD_SELECTED:"[处理中] 等待服务器切图，请勿重复操作",OLD_OTHER:"[处理中] 已有传送请求；等待服务器切图，请勿重复操作"}
OUTPUT={"Text","Color","CanConfirm","CanCancel"}
def inputs():
 rows=[]
 def row(i,k,c=False,a=False,s=False,t=False,m=False,code="",sel=None,g=""):
  return dict(Id=i,Kind=k,Current=c,Available=a,Selected=s,Sent=t,Multiple=m,Code=code,Selection=sel,Group=g)
 n=0
 for c in BITS:
  for a in BITS:
   for s in BITS:
    for t in BITS:
     for m in BITS:
      for code in CODES:rows.append(row("read:%03d"%n,"Read",c,a,s,t,m,code));n+=1
 n=0
 for g in OPTIONS:
  for c in BITS:
   for t in BITS:
    for sel in [None,"a","b","missing"]:rows.append(row("group:%03d"%n,"ReadGroup",c,t=t,sel=sel,g=g));n+=1
 rows.append(row("group:poison","ReadGroup",t=True,g="poison"))
 n=0
 for s in BITS:
  for t in BITS:rows.append(row("cancel:%03d"%n,"CanCancelIntent",s=s,t=t));n+=1
 assert len(rows)==197;return rows
def sent_before(row):
 if not row["Current"]or not row["Sent"]:return None
 if row["Kind"]=="Read":return OLD_SELECTED if row["Selected"]else OLD_OTHER
 if row["Kind"]=="ReadGroup"and row["Group"]not in ("empty","poison"):
  return OLD_SELECTED if any(x[0]==row["Selection"]for x in OPTIONS[row["Group"]])else OLD_OTHER
 return None
def validate(value,mode):
 assert set(value)=={"Schema","Mode","Count","Rows"}and value["Schema"]=="portal-feedback-full-file-matrix-v1"and value["Mode"]==mode and type(value["Count"])is int and value["Count"]==197
 expected=inputs();assert type(value["Rows"])is list and len(value["Rows"])==197
 for actual,source in zip(value["Rows"],expected):
  assert set(actual)==set(source)|OUTPUT and {k:actual[k]for k in source}==source,"ordered input matrix"
  for k in ["Current","Available","Selected","Sent","Multiple","CanConfirm"]:assert type(actual[k])is bool
  assert type(actual["Text"])is str and type(actual["Color"])is str
  if actual["Kind"]=="CanCancelIntent":
   assert type(actual["CanCancel"])is bool and actual["CanCancel"]==(actual["Selected"]and not actual["Sent"])and (actual["Text"],actual["Color"],actual["CanConfirm"])==("","",False)
  else:
   assert actual["CanCancel"]is None and actual["Color"]in ["ffffff","e1b36b","a8ffbb","72dfff"]
   if not actual["Current"]or actual["Kind"]=="ReadGroup"and actual["Group"]=="empty":assert (actual["Text"],actual["Color"],actual["CanConfirm"])==("","ffffff",False)
   elif actual["Sent"]:assert actual["Color"]=="ffffff"and actual["CanConfirm"]is False
   if actual["Kind"]=="Read":assert actual["CanConfirm"]==(actual["Current"]and actual["Available"]and not actual["Selected"]and not actual["Sent"])
 return value["Rows"]
def compare(before,after):
 b=validate(before,"baseline");a=validate(after,"candidate");changed=[]
 for old,new in zip(b,a):
  assert {k:v for k,v in old.items()if k!="Text"}=={k:v for k,v in new.items()if k!="Text"},"non-text output/input change"
  pending=sent_before(old)
  if pending is not None:
   assert old["Text"]==pending and new["Text"]==CHANGES[pending],"exact pending text relation";changed.append(old["Id"])
  else:assert old["Text"]==new["Text"],"unrequested text change"
 assert len(changed)==44,"24 scalar plus 20 grouped pending rows"
 return dict(status="ACTUAL_FEEDBACK_BASELINE_CANDIDATE_MATRICES_ACCEPTED",rows_each=197,scalar_rows=96,group_rows=97,cancel_rows=4,changed_text_rows=44,allowed_literal_changes=CHANGES,non_text_results_equal=True,changed_ids=changed,Godot=False,Main_runtime=False,loaded_MVID_observed=False)
def read(path):
 b=Path(path).read_bytes();assert len(b)<=1048576 and b.endswith(b"\n")and b.count(b"\n")==1,"one complete bounded JSON line"
 return json.loads(b)
if __name__=="__main__":
 a=argparse.ArgumentParser();a.add_argument("baseline");a.add_argument("candidate");x=a.parse_args();print(json.dumps(compare(read(x.baseline),read(x.candidate)),ensure_ascii=False,indent=2))
