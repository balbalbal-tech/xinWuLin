#!/usr/bin/env python3
"""Small isolated managed-test runner. Not an OS/cgroup sandbox or legacy meter."""
import hashlib, json, os, signal, subprocess, sys, time
from pathlib import Path
def digest(p): return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def within(p, root): return Path(p).resolve().is_relative_to(root)
plan_path=Path(sys.argv[1]).resolve()
assert digest(plan_path)==sys.argv[2], "plan identity changed"
plan=json.loads(plan_path.read_text())
root=Path(plan["window_root"]).resolve()
assert root.is_dir() and within(plan_path, root), "plan/window mismatch"
receipt=root/"MANAGED-RECEIPT.json"
assert not receipt.exists(), "window already attempted"
dotnet=str(Path(plan["sdk_dotnet"]).resolve())
inputs={str(Path(x["path"]).resolve()):x for x in plan["inputs"]}
assert dotnet in inputs, "dotnet not pinned"
def verify():
 for p,x in inputs.items():
  b=Path(p).read_bytes()
  assert hashlib.sha256(b).hexdigest()==x["sha256"] and len(b)==x["bytes"], "input changed: "+p
verify()
env=plan["environment"]
for k in ("HOME","DOTNET_CLI_HOME","XDG_CONFIG_HOME","XDG_DATA_HOME","XDG_CACHE_HOME","XDG_RUNTIME_DIR","TMPDIR","TMP","TEMP"):
 assert k in env and within(env[k],root), "environment path outside window: "+k
 Path(env[k]).mkdir(parents=True,exist_ok=True)
assert env.get("MSBUILDDISABLENODEREUSE")=="1"
assert env.get("DOTNET_CLI_TELEMETRY_OPTOUT")=="1"
assert env.get("DOTNET_EnableDiagnostics")=="0"
assert all(isinstance(k,str) and isinstance(v,str) for k,v in env.items())
whole=float(plan["whole_timeout_seconds"]);assert 0<whole<=180
commands=plan["commands"];assert 0<len(commands)<=8
names=set()
for c in commands:
 assert c["name"] not in names and c["name"].replace("-","").replace("_","").isalnum()
 names.add(c["name"])
 argv=c["argv"];assert len(argv)>=2 and argv[0]==dotnet
 target=str(Path(argv[1]).resolve())
 if Path(target).name=="csc.dll":
  assert target in inputs, "compiler not pinned"
 else:
  assert within(target,root) and target.endswith(".dll"), "not a window fixture"
 assert 0<float(c["timeout_seconds"])<=90
 for ext in ("stdout.log","stderr.log"):
  assert not (root/(c["name"]+"."+ext)).exists(), "stage already attempted"
expected_outputs={str(Path(p).resolve()) for p in plan["expected_outputs"]}
for p in expected_outputs:
 assert within(p,root) and not Path(p).exists() and p not in inputs, "output already exists/is input"
for c in commands:
 target=str(Path(c["argv"][1]).resolve())
 if Path(target).name!="csc.dll": assert target in expected_outputs, "fixture is not a new declared output"
report={"status":"RUNNING","scope":plan.get("scope","controlled managed fixture only"),
 "plan_sha256":digest(plan_path),"runner_sha256":digest(__file__),
 "started_utc":time.strftime("%Y-%m-%dT%H:%M:%SZ",time.gmtime()),"commands":[],
 "limits":"wall-clock per-stage/whole timeout and 8 MiB log cap; no RSS/disk/cgroup quota claimed"}
def save(): receipt.write_text(json.dumps(report,indent=2)+"\n")
save(); started=time.monotonic(); active=None
stop_requested=None
def cancelled(signum,frame):
 global stop_requested
 if stop_requested is None: stop_requested=signum
signal.signal(signal.SIGTERM,cancelled)
signal.signal(signal.SIGHUP,cancelled)
def group_alive(pid):
 try: os.killpg(pid,0);return True
 except ProcessLookupError:return False
def stop_group(proc):
 try: os.killpg(proc.pid,signal.SIGKILL)
 except ProcessLookupError:pass
 proc.wait(timeout=5)
 for _ in range(50):
  if not group_alive(proc.pid): return True
  time.sleep(.02)
 return not group_alive(proc.pid)
try:
 for c in commands:
  assert stop_requested is None,"cancelled before stage"
  verify()
  remaining=whole-(time.monotonic()-started);assert remaining>0,"whole timeout before stage"
  out=root/(c["name"]+".stdout.log");err=root/(c["name"]+".stderr.log")
  stage={"name":c["name"],"argv":c["argv"],"stdout":str(out),"stderr":str(err),
   "executed_input_sha256":digest(c["argv"][1])}
  report["commands"].append(stage);save()
  if Path(c["argv"][1]).name!="csc.dll":
   assert any(Path(x["argv"][1]).name=="csc.dll" and x.get("exit_code")==0 for x in report["commands"][:-1]), "fixture before compilation"
  t=time.monotonic();limit=min(float(c["timeout_seconds"]),remaining);reason=None
  with out.open("xb") as so,err.open("xb") as se:
   active=subprocess.Popen(c["argv"],cwd=root,env=env,stdout=so,stderr=se,start_new_session=True)
   stage["pid"]=active.pid;save()
   while active.poll() is None:
    if stop_requested is not None:reason="cancel_signal_"+str(stop_requested);break
    if time.monotonic()-t>limit:reason="timeout";break
    if out.stat().st_size+err.stat().st_size>8*1024*1024:reason="log_cap";break
    time.sleep(.05)
   if stop_requested is not None and reason is None:reason="cancel_signal_"+str(stop_requested)
   if reason:closed=stop_group(active)
   else:
    active.wait()
    closed=not group_alive(active.pid)
    if not closed:reason="descendant_after_parent_exit";closed=stop_group(active)
   if out.stat().st_size+err.stat().st_size>8*1024*1024 and reason is None: reason="log_cap_at_exit"
   stage.update(exit_code=active.returncode,seconds=round(time.monotonic()-t,3),
    termination_reason=reason,process_group_closed=closed,
    stdout_sha256=digest(out),stderr_sha256=digest(err),
    stdout_bytes=out.stat().st_size,stderr_bytes=err.stat().st_size)
   active=None
  save()
  assert stage["exit_code"]==0 and reason is None and closed,"stage failed: "+c["name"]
 verify()
 report["protected_inputs_unchanged"]=True
 report["outputs"]=[{"path":str(p),"bytes":Path(p).stat().st_size,"sha256":digest(p)} for p in plan["expected_outputs"]]
 assert stop_requested is None,"cancelled during final verification"
 assert time.monotonic()-started<=whole,"whole deadline during final verification"
 report["status"]="PASSED"
except BaseException as exc:
 report["status"]="FAILED";report["error"]=repr(exc)
 if active is not None:
  try:report["emergency_process_group_closed"]=stop_group(active)
  except BaseException as cleanup:report["cleanup_error"]=repr(cleanup)
finally:
 if stop_requested is not None and report["status"]=="PASSED":
  report["status"]="FAILED";report["error"]="cancelled before receipt"
 elapsed=time.monotonic()-started
 if elapsed>whole and report["status"]=="PASSED":
  report["status"]="FAILED";report["error"]="whole deadline before receipt"
 report["seconds"]=round(elapsed,3)
 report["completed_utc"]=time.strftime("%Y-%m-%dT%H:%M:%SZ",time.gmtime())
 save()
print(json.dumps({"status":report["status"],"receipt":str(receipt),"sha256":digest(receipt),"seconds":report["seconds"]}))
sys.exit(0 if report["status"]=="PASSED" else 1)
