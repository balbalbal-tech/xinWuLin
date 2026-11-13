"""Pure exact two-hunk View guard; never writes production."""
from pathlib import Path
import argparse,hashlib,json
R=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
def derive(before,b):
 assert sha(before.encode())==b["before"]["sha256"],"exact before View required"
 s=before
 for old,new in b["replacements"]:
  assert s.count(old)==1 and new not in s
  s=s.replace(old,new,1)
 assert sha(s.encode())==b["production"]["sha256"]
 return s
def check(candidate,b):
 assert sha(candidate.encode())==b["production"]["sha256"],"exact tested View required"
 s=candidate
 for old,new in reversed(b["replacements"]):
  assert s.count(new)==1;s=s.replace(new,old,1)
 assert derive(s,b)==candidate
 return s
def selftest(b,candidate):
 before=check(candidate,b);assert derive(before,b)==candidate
 bad=[before+"\n",candidate]+[before.replace(o,o+"\n"+o,1) for o,n in b["replacements"]]
 for v in bad:
  try:derive(v,b)
  except AssertionError:pass
  else:raise AssertionError("invalid before accepted")
 bad2=[candidate+"\n",before]+[candidate.replace(n,o,1) for o,n in b["replacements"]]
 for v in bad2:
  try:check(v,b)
  except AssertionError:pass
  else:raise AssertionError("invalid candidate accepted")
 return {"positive_relations":2,"negative_relations":len(bad)+len(bad2)}
if __name__=="__main__":
 p=argparse.ArgumentParser();p.add_argument("view",type=Path);p.add_argument("--before",action="store_true");a=p.parse_args()
 b=json.loads((R/"SOURCE-BINDINGS.json").read_text());s=a.view.read_text()
 print(json.dumps({"status":"EXACT_TWO_HUNK_RELATION","sha256":sha((derive(s,b) if a.before else check(s,b)).encode())}))
