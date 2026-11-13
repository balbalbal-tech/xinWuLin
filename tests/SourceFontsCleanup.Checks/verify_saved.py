#!/usr/bin/env python3
"""Read saved evidence only. Does not launch a compiler, runtime or engine."""
from pathlib import Path
import argparse,hashlib,json,re
ROOT=Path(__file__).resolve().parent
def need(x,m):
 if not x: raise AssertionError(m)
def digest(b): return hashlib.sha256(b).hexdigest()
def verify(root=ROOT, asset_file=None):
 b=json.loads((root/"source-binding.json").read_text())
 for e in b["included_sources"]:
  p=(root/e["relative"]).resolve(); raw=p.read_bytes()
  need(len(raw)==e["bytes"] and digest(raw)==e["sha256"],"source:"+e["relative"])
 asset=asset_file or root.parents[1]/"client/World/AssetFile.cs"
 if asset.exists():
  raw=asset.read_bytes(); e=b["asset_validator"]
  need(len(raw)==e["bytes"] and digest(raw)==e["sha256"],"AssetFile source")
 labels=b["ordered_checks"]
 need(len(labels)==21 and len(set(labels))==21,"labels")
 block=(root/"Program.cs").read_text().split("private static readonly string[] Expected=",1)[1].split("};",1)[0]
 need(re.findall(r'"([^"]+)"',block)==labels,"source labels")
 run=json.loads((root/"observed-run.json").read_text())
 need(run["status"]=="PASSED" and run["native_executed"] is False,"scope/status")
 need(run["source_hashes"]=={x["role"]:x["sha256"] for x in b["included_sources"]}|{"asset_validator":b["asset_validator"]["sha256"]},"run source binding")
 names=["official-api-csc","baseline-csc","baseline-run","candidate-csc","candidate-run"]
 need([c["name"] for c in run["commands"]]==names,"five stages")
 need(len(run["outputs"])==8 and len({e["name"] for e in run["outputs"]})==8,"eight output identities")
 for c in run["commands"]:
  need(c["exit_code"]==0 and c["termination_reason"] is None and c["process_group_closed"] is True,"termination")
  for stream in ("stdout","stderr"):
   raw=(root/"logs"/(c["name"]+"."+stream+".log")).read_bytes()
   need(len(raw)==c[stream+"_bytes"] and digest(raw)==c[stream+"_sha256"],"log identity")
   if stream=="stderr" or c["name"].endswith("csc"):need(raw==b"","diagnostics")
 for mode,status in [("baseline","BASELINE_CLEANUP_GAP_OBSERVED"),("candidate","CANDIDATE_MANAGED_CONTRACT_PASSED")]:
  raw=(root/(mode+"-result.json")).read_bytes(); r=json.loads(raw)
  o=next(e for e in run["outputs"] if e["name"]==mode+"-result.json")
  need(len(raw)==o["bytes"] and digest(raw)==o["sha256"],"result identity")
  need(r["schema"]==1 and r["mode"]==mode and r["status"]==status and r["error"] is None,"result status")
  need(r["check_count"]==21 and r["checks"]==labels,"ordered checks")
  need(r["native_executed"] is False and r["cache_count"]==4,"native/cache")
  need(r["constructor_attempts"]==16 and len(r["fonts"])==15,"construction")
  need(r["file_opens"]==21 and r["file_disposals"]==19,"file accounting")
  attempts=([1]*9+[0]*3+[1,1,0]) if mode=="candidate" else [0]*15
  disposed=([True]*9+[False]*6) if mode=="candidate" else [False]*15
  need([f["ordinal"] for f in r["fonts"]]==list(range(15)),"ordinal")
  need([f["path"] for f in r["fonts"]]==b["font_paths"],"font path")
  need([f["dispose_attempts"] for f in r["fonts"]]==attempts,"dispose attempts")
  need([f["disposed"] for f in r["fonts"]]==disposed,"disposal result")
  need([f["fallback_count"] for f in r["fonts"]]==[0]*10+[1,0,0,0,1],"borrowed fallback")
  expected="\n".join(["PASS "+x for x in labels]+["RESULT "+status+" 21"])+"\n"
  need((root/"logs"/(mode+"-run.stdout.log")).read_text()==expected,"ordered log")
 return {"status":"SAVED_EVIDENCE_CONSISTENT","observations":42,"native_executed":False,"asset_file_checked":asset.exists()}
if __name__=="__main__":
 p=argparse.ArgumentParser();p.add_argument("--asset-file",type=Path);a=p.parse_args()
 print(json.dumps(verify(asset_file=a.asset_file)))
