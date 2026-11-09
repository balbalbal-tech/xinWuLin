import fcntl,os,pathlib,subprocess,time,json,signal
root=pathlib.Path('/workspace/scratch/82170c2f696a');tree=root/'equipment-source-snapshot-20261108';out=root/'equipment-worldsync-validation-20261108'
def free():
 s=os.statvfs(root);return s.f_bavail*s.f_frsize
with open(root/'recovery-2350/runtime.lock','a') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX)
 before=free();record={'budget_origin':'Explicit NEW independent WorldSync budget approved by parent; not a historical guard or scene replacement','free_before':before,'minimum_free':before,'disk_stop_bytes':2281701376,'output_budget_bytes':134217728}
 if before<2415919104:
  record['stopped']='preflight_below_2.25GiB';(out/'closure-fixed-disk.json').write_text(json.dumps(record,indent=2));print(record);raise SystemExit(2)
 cmd=['python',str(tree/'tests/qa/active-click-current/run_bounded.py'),'--timeout','180','--total-mib','2048','--process-mib','1536','--log',str(out/'closure-fixed.txt'),'--','bash','-c','dotnet restore tests/CombatTestWorldSyncClient/CombatTestWorldSyncClient.csproj --configfile tests/CombatTestItemUnavailableText/NuGet.Config --disable-parallel && dotnet run --no-restore --project tests/CombatTestWorldSyncClient/CombatTestWorldSyncClient.csproj -p:UseSharedCompilation=false -p:BuildInParallel=false -m:1']
 child=subprocess.Popen(cmd,cwd=tree,start_new_session=True)
 while child.poll() is None:
  current=free();record['minimum_free']=min(record['minimum_free'],current)
  if current<2281701376 or before-current>134217728:
   record['stopped']='disk_threshold'; descendants={child.pid}
   for _ in range(8):
    for p in pathlib.Path('/proc').iterdir():
     if not p.name.isdigit():continue
     try:
      st=(p/'stat').read_text().split(') ',1)[1].split()
      if int(st[1]) in descendants:descendants.add(int(p.name))
     except (FileNotFoundError,ProcessLookupError,PermissionError):pass
   for pid in descendants:
    try:os.kill(pid,signal.SIGTERM)
    except ProcessLookupError:pass
   break
  time.sleep(.1)
 record['exit']=child.wait();record['free_after']=free();(out/'closure-fixed-disk.json').write_text(json.dumps(record,indent=2));print(record)
