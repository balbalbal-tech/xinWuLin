from pathlib import Path
import os,json,subprocess,sys,time,signal,shutil
here=Path(__file__).resolve().parent;plan=json.loads((here/'budget.json').read_text())
def size():
 total=0
 for root in plan['roots']:
  for parent,dirs,files in os.walk(root):
   for name in files:
    try:total+=os.stat(os.path.join(parent,name)).st_size
    except FileNotFoundError:pass
 return total
assert shutil.disk_usage(plan['roots'][0]).free>=2415919104
child=subprocess.Popen(sys.argv[1:]);peak=0
while child.poll() is None:
 growth=size()-plan['baseline'];peak=max(peak,growth)
 if growth>24*1024*1024 or shutil.disk_usage(plan['roots'][0]).free<2*1024**3:
  (here/'budget-result.json').write_text(json.dumps({'peak_growth':peak,'failure':'disk_budget'},indent=2))
  os.killpg(os.getpgrp(),signal.SIGTERM)
 time.sleep(.25)
peak=max(peak,size()-plan['baseline']);(here/'budget-result.json').write_text(json.dumps({'peak_growth':peak,'exit':child.returncode,'failure':None},indent=2)+'\n');print('NEW_ALLOCATION_BYTES',peak);sys.exit(child.returncode)
