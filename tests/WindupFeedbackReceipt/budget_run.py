import pathlib,subprocess,sys,time
root=pathlib.Path(__file__).resolve().parents[2]
paths=[root/'tests/WindupFeedbackReceipt',root/'docs/field-windup-feedback-20261109',root/'shared/bin',root/'shared/obj']
def used():return sum(p.stat().st_size for folder in paths if folder.exists() for p in folder.rglob('*') if p.is_file() and not (p.name=="simhei.ttf" and p.samefile(root/"client/assets/fonts/simhei.ttf")))+131072
limit=25*1024*1024
if used()>limit:raise SystemExit('budget before run exceeded')
p=subprocess.Popen(sys.argv[1:])
while p.poll() is None:
 if used()>limit:p.terminate();print('DISK_BUDGET_EXCEEDED',used(),flush=True);raise SystemExit(73)
 time.sleep(.1)
print('DISK_BUDGET_BYTES',used(),flush=True);raise SystemExit(p.returncode)
