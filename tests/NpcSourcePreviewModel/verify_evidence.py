"""Read-only historical evidence check. Never runs C# or native code."""
from pathlib import Path
import json,hashlib,copy,ast,xml.etree.ElementTree as ET
T=Path(__file__).resolve().parent;R=T.parents[1]
sha=lambda b:hashlib.sha256(b).hexdigest()
def get(p):return json.loads(p.read_bytes())
def check(x):
 d=(R/x["path"]).read_bytes();assert len(d)==x["bytes"] and sha(d)==x["sha256"],x["path"];return d
r=get(T/"evidence/controlled.json");b=get(T/"evidence/source-binding.json");tc=get(T/"evidence/toolchain.json")
assert sha((T/"evidence/controlled.json").read_bytes())=="84c43bb4ef8beec225660c9ce750f0d422081ba93472938360c96f6933040569"
assert sha((T/"evidence/source-binding.json").read_bytes())=="18e2a0ff9955f93f49f934e03448f3e78e8db266a8b862699607f6f529d0599e"
assert sha((T/"evidence/toolchain.json").read_bytes())=="ec43ccb9450d13c4f2083e7da42a65b4f430c35b2a55e74e5df80bd504435f64"
def gate(a):
 assert a["status"]=="CONTROLLED_MODEL2_PASSED" and a["groups"]==2 and a["production_changes"]==0 and a["pins"]==431
 assert a["source_base"]=="de33811062d6742238868eb204fc007ee06fbf55" and a["historical_89156"]=="UNKNOWN_AFTER_ENVIRONMENT_LOSS"
 assert a["scope_flags"]=={"View":False,"native":False,"catalog":False,"Main":False,"network":False,"server_Pages_change_accepted":False}
 assert 0<a["seconds"]<=90 and len(a["source_files"])==5
 assert [x["name"] for x in a["commands"]]==["compile","model"]
 for x,limit in zip(a["commands"],[30,15]):
  assert type(x["exit_code"]) is int and x["exit_code"]==0 and x["termination_reason"] is None and x["process_group_closed"] is True and 0<=x["seconds"]<=limit
 assert len(a["artifacts"])==2 and all(x["bytes"]>0 and len(x["sha256"])==64 for x in a["artifacts"])
 assert a["commands"][1]["executed_input_sha256"]==a["artifacts"][0]["sha256"]
gate(r)
for x in r["source_files"]:check(x)
assert b["production_changes"]==0 and b["fixture_is_unmodified_whole_model"] is True
assert b["current_production_regression_claim"] is False and b["source_base"]==r["source_base"]
for x in b["whole_source_identities"]:
 d=check(x)
 assert hashlib.sha1(b"blob "+str(len(d)).encode()+b"\0"+d).hexdigest()==x["git_blob"]
assert check(b["model"]).decode().startswith("using Jianxia2.Shared.ConfiguredWorld;")
assert b["model"]["sha256"]=="06d5325de7380307564e02dc0eb4e2fa912d88b8f6e3309d54f623fd08f13eb8"
line=b["constant_line"]
assert line in check(b["constant_provenance"]).decode().splitlines()
assert check(next(x for x in r["source_files"] if x["path"].endswith("/TalkFamilyLimitSlice.cs"))).decode()==(
 "// Exact declaration-line slice only; not the full TalkFamily implementation.\nnamespace Jianxia2.Shared.ConfiguredWorld;\npublic static class NewConfiguredTalkFamily\n{\n"+line+"\n}\n")
logs={x["stage"]+"."+x["stream"]:check(x) for x in r["logs"]}
assert len(logs)==4 and len(logs["compile.stdout"])==129 and logs["compile.stderr"]==logs["model.stderr"]==b""
assert b"Microsoft (R) Visual C# Compiler version 4.11.0-3.25569.22" in logs["compile.stdout"]
assert logs["model.stdout"]==("\n".join(r["expected_lines"])+"\n").encode() and len(logs["model.stdout"])==143
assert r["expected_lines"]==["CHECK source_preview_page_edges_back_and_pending","CHECK source_preview_replacement_and_invalid_page_contract","PASS 2 SOURCE_PREVIEW_MODEL_CHECKS"]
assert all(x["projection"]=="byte-identical" and x["sha256"]==x["raw_sha256"] for x in r["logs"])
assert len(tc["compiler_and_BCL_pins"])==400 and sum("/ref/net8.0/" in x["path"] for x in tc["compiler_and_BCL_pins"])==163
project=ET.fromstring((T/"ModelPagingChecks.csproj").read_bytes())
assert project.find("./PropertyGroup/EnableDefaultCompileItems").text=="false"
assert sorted("tests/NpcSourcePreviewModel/"+x.attrib["Include"] for x in project.findall("./ItemGroup/Compile"))==sorted(x["path"] for x in r["source_files"])
assert not project.findall(".//ProjectReference") and not project.findall(".//PackageReference")
bad=[]
for key,value in [("groups",3),("seconds",91),("production_changes",1)]:
 x=copy.deepcopy(r);x[key]=value;bad.append(x)
x=copy.deepcopy(r);x["scope_flags"]["server_Pages_change_accepted"]=True;bad.append(x)
x=copy.deepcopy(r);x["commands"][0]["exit_code"]=False;bad.append(x)
x=copy.deepcopy(r);x["commands"][1]["process_group_closed"]=False;bad.append(x)
for x in bad:
 try:gate(x)
 except AssertionError:pass
 else:raise AssertionError("invalid evidence accepted")
for name in ["prepare.py","verify_evidence.py"]:
 tree=ast.parse((T/name).read_text())
 assert not any(isinstance(n,(ast.Import,ast.ImportFrom)) and any(a.name.split(".")[0] in ["subprocess","os","socket"] for a in n.names) for n in ast.walk(tree))
for p in [*T.rglob("*.json"),*T.rglob("*.md"),*T.rglob("*.log")]:assert (b"/"+b"workspace/") not in p.read_bytes()
print(json.dumps({"status":"MODEL2_HISTORICAL_EVIDENCE_CONSISTENT","sources":5,"groups":2,"production_changes":0,"record_negatives":6,"runtime_executed_by_reader":False},sort_keys=True))
