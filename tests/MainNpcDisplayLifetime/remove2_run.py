import pathlib,os,fcntl,subprocess,time,signal,json
r=pathlib.Path('/workspace/scratch/82170c2f696a'); s=r/'main-integration-validation-20261109/display-main-preparation'
native=r/'rebind-task-lifetime-native-stage-04'
baseline=json.loads((s/'native-baseline.json').read_text())
def free():
 st=os.statvfs(r); return st.f_bavail*st.f_frsize
def sizes():
 total=tmp=0
 for p in s.rglob('*'):
  if p.is_file() and not p.is_symlink():
   n=p.stat().st_blocks*512; total+=n
   if s/'tmp' in p.parents: tmp+=n
 for p in native.rglob("*"):
  if p.is_file() and not p.is_symlink(): total+=max(0,p.stat().st_blocks*512-baseline.get(str(p.relative_to(native)),{}).get("blocks",0))
 return total,tmp
with open(r/'recovery-2350/runtime.lock','a') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 rec={'free_before':free(),'minimum_free':free(),'peak_output_bytes':0,'peak_tmp_bytes':0,'peak_total_bytes':0,'limits':{'preflight':2415919104,'disk_stop':2281701376,'total_output':25165824,'build_logs':25165824,'tmp':25165824}}
 if rec['free_before']<2415919104: rec['stopped']='preflight'; (s/'remove-02-disk.json').write_text(json.dumps(rec,indent=2)); raise SystemExit(2)
 guard=r/'inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py'
 child=subprocess.Popen(['python',str(guard),'--timeout','120','--total-mib','1024','--process-mib','768','--log',str(s/'remove-02-complete.log'),'--','bash',str(s/'execute-remove2.sh')],cwd=s,start_new_session=True)
 while child.poll() is None:
  total,tmp=sizes(); f=free(); rec['minimum_free']=min(rec['minimum_free'],f);rec['peak_total_bytes']=max(rec['peak_total_bytes'],total);rec['peak_output_bytes']=max(rec['peak_output_bytes'],total-tmp);rec['peak_tmp_bytes']=max(rec['peak_tmp_bytes'],tmp)
  if f<2281701376 or total>25165824 or total-tmp>25165824 or tmp>25165824:
   rec['stopped']='disk_or_output_limit'; ids={child.pid}
   for _ in range(8):
    for p in pathlib.Path('/proc').iterdir():
     if not p.name.isdigit(): continue
     try:
      st=(p/'stat').read_text().split(') ',1)[1].split()
      if int(st[1]) in ids: ids.add(int(p.name))
     except (FileNotFoundError,ProcessLookupError,PermissionError): pass
   for pid in ids:
    try: os.kill(pid,signal.SIGTERM)
    except ProcessLookupError: pass
   break
  time.sleep(.05)
 rec['exit']=child.wait();rec['free_after']=free();rec['final_sizes']=sizes();(s/'remove-02-disk.json').write_text(json.dumps(rec,indent=2));print(json.dumps(rec))
