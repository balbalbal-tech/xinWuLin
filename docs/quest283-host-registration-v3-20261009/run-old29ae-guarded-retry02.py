from pathlib import Path
import hashlib,importlib.util,json,os,resource,sys
r=Path(__file__).resolve().parent
spec=importlib.util.spec_from_file_location("guard",r/"guard_3072_session.py");g=importlib.util.module_from_spec(spec);spec.loader.exec_module(g);g.ROOT=r.parent
resource.setrlimit(resource.RLIMIT_CORE,(0,0))
os.environ.update(DOTNET_GCHeapHardLimit="0x10000000",DOTNET_PROCESSOR_COUNT="1",DOTNET_gcServer="0")
def unchanged():
 for dirname,manifest in [("tree","RUN04_INPUTS_BEFORE.json"),("red-ticket-tree","RED_TICKET_INPUTS.json")]:
  for x in json.loads((r/manifest).read_text())["files"]:
   assert hashlib.sha256((r/dirname/x["path"]).read_bytes()).hexdigest()==x["sha256"],x["path"]
ok=g.run(["bash",str(r/"run-old29ae-final04-retry.sh")],r/"guard-old29ae-retry02",unchanged,300)
print((r/"guard-old29ae-retry02/result.json").read_text(),flush=True)
sys.exit(0 if ok else 1)
