"""Read recorded data only. No compiler, runtime or subprocess."""
from pathlib import Path
import argparse,copy,hashlib,json
import narrow_guard
R=Path(__file__).resolve().parent
def sha(b):return hashlib.sha256(b).hexdigest()
def safe(root,name):
 p=Path(name);assert not p.is_absolute() and ".." not in p.parts
 return root/p
def stage(x,root):
 assert x["exit_code"]==0 and x["termination_reason"] is None and x["process_group_closed"] is True
 for k in ["stdout","stderr"]:
  f=x[k];b=safe(root,f["path"]).read_bytes()
  assert len(b)==f["bytes"] and sha(b)==f["sha256"],f["path"]
  if k=="stderr":assert b==b""
def verify(root=R,repo=None,record=None):
 manifest=json.loads((root/"MANIFEST.json").read_text())
 for x in manifest["files"]:
  b=safe(root,x["path"]).read_bytes()
  assert len(b)==x["bytes"] and sha(b)==x["sha256"],x["path"]
 binding=json.loads((root/"SOURCE-BINDINGS.json").read_text())
 for x in binding["fixtures"]:
  b=safe(root,x["path"]).read_bytes();assert len(b)==x["bytes"] and sha(b)==x["sha256"]
 assert len(binding["compile_sources"])==9
 actual=json.loads((root/"RECORDED.json").read_text()) if record is None else record
 c=actual["controlled"];a=actual["api"]
 assert c["status"]=="PASSED" and c["groups"]==8 and c["sources"]==9 and c["BCL_refs"]==163
 assert c["original_receipt_sha256"]=="295065b0d793eeec89ac6a8735cae577eebc4bf141e7e75db89939ebddca449a"
 assert [x["name"] for x in c["stages"]]==["compile","notice"]
 for x in c["stages"]:stage(x,root)
 assert c["artifacts"]==[
  {"path":"NpcReadPendingHeaderChecks.dll","bytes":38400,"sha256":"c724675037a5ccf23962244c23eb269401ea62b4aed384752db0a8754e344f75"},
  {"path":"NpcReadPendingHeaderChecks.pdb","bytes":26784,"sha256":"b349d358bd0e2b3495f59cdbcf837dcb7bec408a8db9b41f4e7a8c2282b8a75d"}]
 assert c["stages"][1]["executed_input_sha256"]==c["artifacts"][0]["sha256"]
 lines=(root/"logs/notice.stdout.log").read_text().splitlines()
 assert lines==c["expected_lines"] and len(lines)==9 and lines[-1]=="PASS 8 NPC_READ_PENDING_HEADER_CHECKS"
 program=(root/"fixtures/Program.cs").read_text()
 for line in lines[:-1]:assert line.startswith("CHECK ") and program.count('Check("'+line[6:]+'",()=>')==1
 assert (root/"logs/compile.stdout.log").stat().st_size==129
 assert sha((root/"logs/compile.stdout.log").read_bytes())=="639a1057553b3150953e279df02edd43540a82579258eb5b22909aac2a0df95f"
 bf=(root/"fixtures/BeforeFacade.cs").read_text();cf=(root/"fixtures/CandidateFacade.cs").read_text()
 assert binding["tail_before"] in bf and binding["tail_after"] in cf
 assert (root/"fixtures/BeforeHeaderStatusOwnership.cs").read_text()==(root/"fixtures/HeaderStatusOwnership.cs").read_text().replace("namespace Jianxia2.Client.Business;","namespace Before;")
 assert a["status"]=="PASSED_COMPILE_ONLY" and a["fixed_base"]=="5246461b7d861ad968caa92a8900a1adea98e744"
 assert a["known_files"]==1844 and a["Client_component_sources"]==1538 and a["compiler_wrapper_sources"]==1 and a["references"]==167
 assert a["original_receipt_sha256"]=="08d02aa411dc3c82c64a1959ba5b8bfda959589199d61f21d490d1a95b03df37"
 assert a["diagnostics"]=={"info":12,"warnings":0,"errors":0}
 assert a["roles"]=={"GodotPluginsInitializerGenerator":1,"ScriptMethodsGenerator":418,"ScriptPathAttributeGenerator":389,"ScriptPropertiesGenerator":418,"ScriptPropertyDefValGenerator":418,"ScriptSerializationGenerator":418,"ScriptSignalsGenerator":418,"ScriptRegistrarGenerator":0}
 assert sum(a["roles"].values())==2480 and a["output_DLL_executed"] is False
 assert a["Cancel29_included"] is False and a["full_resource_completeness"] is False
 stage(a["stage"],root)
 log=(root/"logs/api.stdout.log").read_text()
 assert len([l for l in log.splitlines() if ": info CS9258:" in l])==12
 assert ": warning " not in log and ": error " not in log
 assert not any(s in log for s in ["/workspace/","/home/"])
 assert a["artifacts"]==[
  {"path":"Jianxia2.Client.dll","bytes":17021440,"sha256":"9941178904f7947b7be124f459c7a59175ee9b53f8d0c11e802c30a25ffb622c"},
  {"path":"Jianxia2.Client.pdb","bytes":9291056,"sha256":"5dcc9ca55af6e01fd6aec36165e983cbde457907a914a6be74c0932b66f4d8b0"}]
 methods=a["generated_excerpts"]["Main_methods"]
 for name,args,call in [("ReadNpc",2,"@ReadNpc(global::Godot.NativeInterop.VariantUtils.ConvertTo<string>(args[0]), global::Godot.NativeInterop.VariantUtils.ConvertTo<int>(args[1]));"),("RefreshNpcReadPendingNotice",0,"@RefreshNpcReadPendingNotice();")]:
  text=methods[name]
  expected='if (method == MethodName.@'+name+' && args.Count == '+str(args)+') {\n            '+call+'\n            ret = default;\n            return true;\n        }'
  assert text==expected
 assert '[ScriptPathAttribute("res://UI/NewConfiguredNpcReadView.cs")]' in a["generated_excerpts"]["Npc_View_ScriptPath"]
 assert actual["scope"]["Main_or_native_or_network_executed"] is False
 assert actual["scope"]["earlier_89156"]=="UNKNOWN_AFTER_ENVIRONMENT_LOSS"
 relation=None
 if repo is not None:
  for x in binding["production"]:
   b=(repo/x["path"]).read_bytes();assert len(b)==x["bytes"] and sha(b)==x["sha256"],"historical production identity: "+x["path"]
  candidate=(repo/binding["production"][0]["path"]).read_text()
  relation=narrow_guard.selftest(binding,candidate)
  for x in binding["unchanged_dependencies"]:assert sha((repo/x["path"]).read_bytes())==x["sha256"]
 return {"status":"RECORDED_NPC_HEADER_EVIDENCE_VERIFIED","controlled_groups":8,"API_compile_only":True,"generated_recorded":2480,"source_relation":relation,"new_SDK_execution":False,"unattached_binary_hashes_recomputed":False}
def selftest(root):
 original=json.loads((root/"RECORDED.json").read_text());bad=[]
 for field,value in [("exit_code",1),("process_group_closed",False),("termination_reason","timeout")]:
  x=copy.deepcopy(original);x["controlled"]["stages"][1][field]=value;bad.append(x)
 for k,v in [("groups",9),("original_receipt_sha256","0"*64)]:
  x=copy.deepcopy(original);x["controlled"][k]=v;bad.append(x)
 for k,v in [("Cancel29_included",True),("output_DLL_executed",True),("known_files",1843)]:
  x=copy.deepcopy(original);x["api"][k]=v;bad.append(x)
 x=copy.deepcopy(original);x["api"]["roles"]["ScriptMethodsGenerator"]-=1;bad.append(x)
 for old,new in [("args.Count == 0","args.Count == 1"),("@RefreshNpcReadPendingNotice();","@Wrong();"),("return true;","return false;")]:
  x=copy.deepcopy(original);m=x["api"]["generated_excerpts"]["Main_methods"];m["RefreshNpcReadPendingNotice"]=m["RefreshNpcReadPendingNotice"].replace(old,new);bad.append(x)
 for x in bad:
  try:verify(root,record=x)
  except AssertionError:pass
  else:raise AssertionError("bad record accepted")
 return {"rejected_record_models":len(bad)}
if __name__=="__main__":
 p=argparse.ArgumentParser();p.add_argument("--repo-root",type=Path);p.add_argument("--self-test",action="store_true");a=p.parse_args()
 result=verify(R,a.repo_root)
 if a.self_test:result.update(selftest(R))
 print(json.dumps(result,indent=2,sort_keys=True))
