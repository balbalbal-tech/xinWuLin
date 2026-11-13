"""Pure exact-base three-hunk guard. No file changes."""
from pathlib import Path
import argparse,hashlib,json
R=Path(__file__).resolve().parent
def sha(b):return hashlib.sha256(b).hexdigest()
def derive(before,binding):
 assert sha(before.encode())==binding["main_before"]["sha256"],"exact before Main required"
 text=before
 for old,new in binding["main_replacements"]:
  assert text.count(old)==1 and new not in text,"one original hunk, not already patched"
  text=text.replace(old,new,1)
 assert sha(text.encode())==binding["production"][0]["sha256"],"exact three-hunk result"
 return text
def check(candidate,binding):
 assert sha(candidate.encode())==binding["production"][0]["sha256"],"exact tested Main"
 text=candidate
 for old,new in reversed(binding["main_replacements"]):
  assert text.count(new)==1
  text=text.replace(new,old,1)
 assert derive(text,binding)==candidate
 return text
def selftest(binding,candidate):
 before=check(candidate,binding);assert derive(before,binding)==candidate
 bad=[before+"\n",candidate,before.replace(binding["main_replacements"][0][0],"",1)]
 bad += [before.replace(o,o+"\n"+o,1) for o,n in binding["main_replacements"]]
 for value in bad:
  try:derive(value,binding)
  except AssertionError:pass
  else:raise AssertionError("invalid before accepted")
 for value in [candidate+"\n",before,candidate.replace(binding["main_replacements"][0][1],binding["main_replacements"][0][0],1)]:
  try:check(value,binding)
  except AssertionError:pass
  else:raise AssertionError("invalid candidate accepted")
 return {"positive_relations":2,"negative_relations":len(bad)+3}
if __name__=="__main__":
 p=argparse.ArgumentParser();p.add_argument("main",type=Path);p.add_argument("--before",action="store_true");a=p.parse_args()
 b=json.loads((R/"SOURCE-BINDINGS.json").read_text())
 text=a.main.read_text()
 print(json.dumps({"status":"EXACT_NARROW_RELATION_VERIFIED","candidate_sha256":sha(derive(text,b).encode())} if a.before else {"status":"EXACT_NARROW_RELATION_VERIFIED","before_sha256":sha(check(text,b).encode())},sort_keys=True))
