from pathlib import Path
import json,subprocess,sys,time
root=Path(__file__).resolve().parents[2];base=json.loads((Path(__file__).parent/'allocation-start.json').read_text())
def used():
 return 262144+sum(max(0,sum(f.lstat().st_size for f in (root/s).rglob('*') if f.is_file() and not f.is_symlink())-n) for s,n in base.items())
if used()>16*1024*1024:raise SystemExit('allocation exceeded before run')
p=subprocess.Popen(sys.argv[1:])
while p.poll() is None:
 if used()>16*1024*1024:p.terminate();print('ALLOCATION_EXCEEDED',used(),flush=True);raise SystemExit(73)
 time.sleep(.1)
print('NEW_ALLOCATION_BYTES',used(),flush=True);raise SystemExit(p.returncode)
