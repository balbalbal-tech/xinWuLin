"""Read-only recorded-evidence reader. Does not compile or load a DLL."""
from pathlib import Path
import argparse,copy,hashlib,json,ast
import narrow_guard
R=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
def safe(root,name):
 p=Path(name);assert not p.is_absolute() and ".." not in p.parts;return root/p
def checked(root,x):
 b=safe(root,x["path"]).read_bytes();assert len(b)==x["bytes"] and sha(b)==x["sha256"],x["path"];return b
def stage(root,s):
 assert s["exit_code"]==0 and s["termination_reason"] is None and s["process_group_closed"] is True
 for k in ["stdout","stderr"]:
  b=checked(root,s[k])
  if k=="stderr":assert b==b""
def verify(root=R,repo=None,record=None):
 m=json.loads((root/"MANIFEST.json").read_text())
 for x in m["files"]:checked(root,x)
 b=json.loads((root/"SOURCE-BINDINGS.json").read_text())
 assert len(b["compile_sources"])==10 and len(b["fixtures"])==10
 for x in b["fixtures"]:checked(root,x)
 candidate=(root/"fixtures/NewRecordedQuestJournalView.cs").read_text()
 relation=narrow_guard.selftest(b,candidate);before=narrow_guard.check(candidate,b)
 assert (root/"fixtures/BeforeView.cs").read_text()==before.replace("namespace Jianxia2.Client.UI;","using Jianxia2.Client.UI;\nnamespace Before;")
 assert b["controlled_base"]=="11a7272396c3af9a31af766ad5b3c8ca80c68a12"
 assert b["api_base"]=="48bd3320c8618d1750d2b0df22069da374cd4103"
 a=json.loads((root/"RECORDED.json").read_text()) if record is None else record
 c=a["controlled"];api=a["api"]
 assert c["status"]=="PASSED" and (c["groups"],c["sources"],c["BCL_refs"])==(6,10,163)
 assert c["original_receipt_sha256"]=="3e0f3b22db285e924efb9f35f4f450652edbb2b7a3de194dbf2413816a65c98c"
 assert [s["name"] for s in c["stages"]]==["compile","reset"]
 for s in c["stages"]:stage(root,s)
 assert c["artifacts"]==[{"path":"JournalFilterResetChecks.dll","bytes":86528,"sha256":"7fc0f4f5241de18135f31b26ca92c47b2513b72c527d2d000c3c8e040d81c4a6"},{"path":"JournalFilterResetChecks.pdb","bytes":54568,"sha256":"4143838e24e5ac9c8748f332845aaa096dd8d4543b6a29b1dfa9ab98e283b832"}]
 assert c["stages"][1]["executed_input_sha256"]==c["artifacts"][0]["sha256"]
 lines=(root/"logs/reset.stdout.log").read_text().splitlines()
 assert lines==c["expected_lines"] and len(lines)==7
 assert lines[-1]=="PASS 6 controlled journal filter-reset groups; whole before/candidate View with managed facade; no native/Main/network"
 program=(root/"fixtures/Program.cs").read_text()
 for line in lines[:-1]:assert line.startswith("CHECK ") and program.count('Group("'+line[6:]+'",()=>')==1
 assert sha((root/"logs/compile.stdout.log").read_bytes())=="639a1057553b3150953e279df02edd43540a82579258eb5b22909aac2a0df95f"
 assert api["status"]=="PASSED_COMPILE_ONLY" and api["fixed_base"]==b["api_base"]
 assert (api["known_files"],api["Client_component_sources"],api["wrapper_sources"],api["references"],api["pins"])==(1844,1538,1,167,7961)
 assert api["original_receipt_sha256"]=="793a376bd0ba42f1bb1d0fefa726d16276e13ef5fdf07504b3f1ad3e6999fd9e"
 assert api["diagnostics"]=={"info":12,"warnings":0,"errors":0}
 assert api["roles"]=={"GodotPluginsInitializerGenerator":1,"ScriptMethodsGenerator":418,"ScriptPathAttributeGenerator":389,"ScriptPropertiesGenerator":418,"ScriptPropertyDefValGenerator":418,"ScriptSerializationGenerator":418,"ScriptSignalsGenerator":418,"ScriptRegistrarGenerator":0}
 assert sum(api["roles"].values())==2480 and not api["output_DLL_executed"]
 assert api["NPC27_Cancel29_Observed39_included"] and not api["later_Map_Capacity_SkillSync_included"]
 stage(root,api["stage"])
 log=(root/"logs/api.stdout.log").read_text()
 assert len(log.splitlines())==12 and all(": info CS9258:" in l for l in log.splitlines())
 assert not any(t in log for t in ["/"+ "workspace/","/"+ "home/",": warning ",": error "])
 assert api["artifacts"]==[{"path":"Jianxia2.Client.dll","bytes":17022464,"sha256":"49c7aab1313171547323d5b333ce7e8f19800df120ad20c90ef7db452eb72edc"},{"path":"Jianxia2.Client.pdb","bytes":9291808,"sha256":"6aa90ae7e9bfe387fb83ac4cd17fc6597c71b74b7d3652bd6c7587fbe600f32c"}]
 expected='if (method == MethodName.@_UnhandledKeyInput && args.Count == 1) {\n            @_UnhandledKeyInput(global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.InputEvent>(args[0]));\n            ret = default;\n            return true;\n        }'
 assert api["generated_excerpts"]["Journal_method"]==expected
 assert api["generated_excerpts"]["Journal_method_field"]=='StringName @_UnhandledKeyInput = "_UnhandledKeyInput";'
 assert '[ScriptPathAttribute("res://UI/NewRecordedQuestJournalView.cs")]' in api["generated_excerpts"]["Journal_ScriptPath"]
 assert a["scope"]=={"NEW_design":True,"native_keyboard_dispatch":False,"Main_network_task_action_executed":False,"earlier_89156":"UNKNOWN_AFTER_ENVIRONMENT_LOSS"}
 if repo is not None:
  assert checked(repo,b["production"])==candidate.encode()
  for x in b["unchanged_dependencies"]:checked(repo,x)
 for name in ["prepare.py","verify_evidence.py","narrow_guard.py"]:
  tree=ast.parse((root/name).read_text())
  assert not any(isinstance(n,(ast.Import,ast.ImportFrom)) and any(x.name.split(".")[0] in ["subprocess","os","socket"] for x in n.names) for n in ast.walk(tree))
 return {"status":"RECORDED_RESET6_EVIDENCE_VERIFIED","controlled_groups":6,"API_compile_only":True,"source_relation":relation,"new_SDK_execution":False,"unattached_binaries_rehashed":False}
def selftest(root):
 orig=json.loads((root/"RECORDED.json").read_text());bad=[]
 for k,v in [("exit_code",1),("process_group_closed",False),("termination_reason","timeout")]:
  x=copy.deepcopy(orig);x["controlled"]["stages"][1][k]=v;bad.append(x)
 for k,v in [("groups",7),("original_receipt_sha256","0"*64)]:
  x=copy.deepcopy(orig);x["controlled"][k]=v;bad.append(x)
 for k,v in [("known_files",1843),("output_DLL_executed",True),("later_Map_Capacity_SkillSync_included",True),("NPC27_Cancel29_Observed39_included",False)]:
  x=copy.deepcopy(orig);x["api"][k]=v;bad.append(x)
 x=copy.deepcopy(orig);x["api"]["roles"]["ScriptMethodsGenerator"]-=1;bad.append(x)
 for old,new in [("args.Count == 1","args.Count == 2"),("ConvertTo<global::Godot.InputEvent>","ConvertTo<bool>"),("return true;","return false;")]:
  x=copy.deepcopy(orig);x["api"]["generated_excerpts"]["Journal_method"]=x["api"]["generated_excerpts"]["Journal_method"].replace(old,new);bad.append(x)
 for x in bad:
  try:verify(root,record=x)
  except AssertionError:pass
  else:raise AssertionError("bad record accepted")
 return {"negative_record_models":len(bad)}
if __name__=="__main__":
 p=argparse.ArgumentParser();p.add_argument("--repo-root",type=Path);p.add_argument("--self-test",action="store_true");a=p.parse_args()
 r=verify(R,a.repo_root)
 if a.self_test:r.update(selftest(R))
 print(json.dumps(r,indent=2,sort_keys=True))
