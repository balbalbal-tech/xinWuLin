#!/usr/bin/env python3
"""Read-only recorded fixture evidence; optionally verify exact repository source binding."""
from pathlib import Path
import argparse,json,hashlib,xml.etree.ElementTree as ET
R=Path(__file__).resolve().parent
h=lambda b:hashlib.sha256(b).hexdigest()
get=lambda p:json.loads(p.read_bytes())
def main():
 p=argparse.ArgumentParser();p.add_argument("--repo-root",type=Path);a=p.parse_args()
 rec=get(R/"RECORDED.json");binding=get(R/"SOURCE-BINDINGS.json")
 assert rec["status"]=="PASSED_CONTROLLED8_ONLY" and len(rec["compiled_sources"])==10
 for x in rec["compiled_sources"]+rec["logs"]:
  b=(R/x["path"]).read_bytes();assert len(b)==x["bytes"] and h(b)==x["sha256"],x["path"]
 assert sorted(x.attrib["Include"] for x in ET.parse(R/"NpcApproachNoticeChecks.csproj").findall("./ItemGroup/Compile"))==sorted(x["path"] for x in rec["compiled_sources"])
 cases=get(R/"CASES.json");assert len(cases["groups"])==8
 assert (R/"evidence/notice.stdout.log").read_bytes()==("\n".join(cases["expected_output"])+"\n").encode()
 assert len(cases["expected_output"])==9 and sum(x.startswith("CHECK ") for x in cases["expected_output"])==8
 assert rec["stage_exits"]==[0,0] and rec["same_window_process_groups_closed"]==[True,True]
 assert rec["known_Client_compile"]=="PASSED_KNOWN_SOURCE_COMPILE_ONLY" and rec["real_Main_native_network_catalog"] is False
 assert rec["old_fullClient_89156"]=="UNKNOWN_AFTER_ENVIRONMENT_LOSS"
 for out in binding["fragment_outputs"]:
  expected=out["prefix"]+"\n\n".join(x["text"] for x in out["fragments"])+out["suffix"]
  assert (R/out["path"]).read_text()==expected
 for x in binding["whole_files"]:
  assert h((R/x["compiled"]).read_bytes())==x["sha256"]
 if a.repo_root:
  for x in binding["whole_files"]:
   assert (a.repo_root/x["repo_path"]).read_bytes()==(R/x["compiled"]).read_bytes()
  for x in binding["fragment_sources"]:
   b=(a.repo_root/x["repo_path"]).read_bytes();assert h(b)==x["current_source_sha256"],x["repo_path"]
   t=b.decode()
   for f in x["fragments"]:
    assert t[f["current_start_char"]:f["current_end_char"]]==f["text"] and h(f["text"].encode())==f["sha256"]
 c=get(R/"evidence/known-client.json")
 assert c["status"]=="PASSED_KNOWN_SOURCE_COMPILE_ONLY"
 assert c["stage_count"]==1 and c["exit_code"]==0 and c["process_group_closed"] is True
 assert c["compile_base"]=="f75f73c9c05a37b211e080657a943261e416431e"
 assert c["known_client_sources"]==1531 and c["compiler_support_sources"]==1 and c["pinned_inputs"]==2305
 assert c["generated_count"]==2480 and c["warnings"]==0 and c["errors"]==0 and c["info_count"]==12
 assert c["resource_complete_build"] is False and c["result_DLL_executed"] is False and c["later_MapLoader_copy_compiled"] is False
 assert c["original_receipt_sha256"]=="30228f6040f0753c9d85de2fb9815ec8b84a855daf114cfe36ff6b6bee244c88"
 for x in c["logs"]:
  b=(R/x["path"]).read_bytes();assert len(b)==x["projected_bytes"] and h(b)==x["projected_sha256"]
 assert (R/"evidence/known-client.stderr.log").read_bytes()==b""
 text=(R/"evidence/known-client.stdout.log").read_text()
 assert len(text.splitlines())==12 and all("info CS9258:" in line for line in text.splitlines())
 assert all(line.startswith("client/") for line in text.splitlines())
 assert not any(x in text for x in ["warning CS","error CS"])
 print(json.dumps({"status":"RECORDED_EVIDENCE_VERIFIED","compiled_sources":10,"logs":4,"controlled_groups":8,"source_binding_checked":bool(a.repo_root),"SDK_executed":False,"artifact_bytes_recomputed":False}))
if __name__=="__main__":main()
