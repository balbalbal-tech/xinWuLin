"""Synthetic comparison-contract models only, not actual C# output."""
from pathlib import Path
import runpy,copy,json
G=Path(__file__).resolve().parent;v=runpy.run_path(str(G/"compare_matrices.py"))
def scalar(c,a,s,t,m,code):
 if not c:return ("","ffffff",False)
 if t:return (v["OLD_SELECTED"]if s else v["OLD_OTHER"],"ffffff",False)
 if not a:return ("[不可通行] "+{"target_not_navigable":"目标地图/到达点导航未通过","source_map_unknown":"入口地图未识别"}.get(code,"点击查看不可用原因"),"e1b36b",False)
 if s:return ("[靠近中] Esc取消传送意图","a8ffbb",False)
 return ("[可交互] 点击选择目的地"if m else"[可通行] 点击靠近后请求传送","72dfff",True)
rows=[]
for x in v["inputs"]():
 x=dict(x);cancel=None
 if x["Kind"]=="CanCancelIntent":out=("","",False);cancel=x["Selected"]and not x["Sent"]
 elif x["Kind"]=="Read":out=scalar(x["Current"],x["Available"],x["Selected"],x["Sent"],x["Multiple"],x["Code"])
 else:
  opts=v["OPTIONS"].get(x["Group"],[])
  chosen=next((r for r in opts if r[0]==x["Selection"]),None)
  if not x["Current"]or not opts:out=("","ffffff",False)
  elif chosen:out=scalar(True,chosen[1],True,x["Sent"],len(opts)>1,chosen[2])
  elif x["Sent"]:out=scalar(True,False,False,True,len(opts)>1,"")
  elif len(opts)>1 and not any(r[1]for r in opts):out=("[不可通行] 所有目的地均不可用","e1b36b",False)
  else:out=scalar(True,any(r[1]for r in opts),False,False,len(opts)>1,opts[0][2]if len(opts)==1 else"")
 x.update(Text=out[0],Color=out[1],CanConfirm=out[2],CanCancel=cancel);rows.append(x)
before=dict(Schema="portal-feedback-full-file-matrix-v1",Mode="baseline",Count=197,Rows=rows);after=copy.deepcopy(before);after["Mode"]="candidate"
for x in after["Rows"]:x["Text"]=v["CHANGES"].get(x["Text"],x["Text"])
assert v["compare"](before,after)["changed_text_rows"]==44
bad=[]
def reject(name,b,a):
 try:v["compare"](b,a)
 except (AssertionError,KeyError,TypeError):bad.append(name)
 else:raise AssertionError("accepted "+name)
for name,change in [
 ("wrong_mode",lambda x:x.update(Mode="baseline")),("missing_row",lambda x:x["Rows"].pop()),
 ("duplicate_row",lambda x:x["Rows"].__setitem__(1,copy.deepcopy(x["Rows"][0]))),
 ("wrong_count",lambda x:x.update(Count=196)),("added_field",lambda x:x.update(Fake=True)),
 ("input_mutation",lambda x:x["Rows"][0].update(Current=True)),
 ("retired_text",lambda x:x["Rows"][0].update(Text="stale")),
 ("color_change",lambda x:x["Rows"][50].update(Color="000000")),
 ("confirmation_change",lambda x:x["Rows"][60].update(CanConfirm=True)),
 ("cancel_change",lambda x:x["Rows"][-2].update(CanCancel=False)),
 ("unexpected_nonsent_text",lambda x:x["Rows"][48].update(Text="replacement")),
 ("pending_wrong_text",lambda x:x["Rows"][54].update(Text="wrong pending")),
 ("bool_as_integer",lambda x:x["Rows"][0].update(Current=0))]:
 a=copy.deepcopy(after);change(a);reject(name,before,a)
b=copy.deepcopy(before);b["Rows"][54]["Text"]="forged baseline";reject("wrong_before_pending",b,after)
print(json.dumps(dict(status="SYNTHETIC_COMPARISON_CONTRACT_MODELS_ONLY",positive_model_rows=197,negative_models=bad,negative_count=len(bad),actual_CSharp_outputs=False,SDK=False),indent=2))
