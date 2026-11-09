import os,sys,time,subprocess,pathlib
root=pathlib.Path(__file__).resolve().parents[2]
paths=[root/'tests/FieldWindupInterruptHostClosure',root/'docs/field-windup-hit-interrupt-20261109']
def used():
 return sum(p.stat().st_size for folder in paths for p in folder.rglob('*') if p.is_file())+65536 # conservatively include production diff and directory overhead
limit=12*1024*1024
if used()>limit:raise SystemExit('budget before run exceeded')
p=subprocess.Popen(sys.argv[1:])
while p.poll() is None:
 if used()>limit:
  p.terminate();print('DISK_BUDGET_EXCEEDED',used(),flush=True);raise SystemExit(73)
 time.sleep(.1)
print('DISK_BUDGET_BYTES',used(),flush=True)
raise SystemExit(p.returncode)
