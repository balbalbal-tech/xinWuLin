import pathlib,os,fcntl,subprocess,time,signal,json,sys,stat
assert len(sys.argv)==3, "exact mode and tag required"
mode=sys.argv[1]; tag=sys.argv[2] if len(sys.argv)>2 else mode
r=pathlib.Path('/workspace/scratch/82170c2f696a'); s=pathlib.Path('/workspace/scratch/82170c2f696a/training-rejection-guidance-validation-20261110')
# Fail closed before lock, marker, or subprocess: this runner belongs only here.
assert s.resolve()==pathlib.Path(__file__).resolve().parent==pathlib.Path.cwd().resolve(), 'runner/cwd target mismatch'
assert mode=='first' and tag=='first01', 'unapproved or reused attempt tag'
subprocess.run([sys.executable,str(s/'verify_inputs.py')],cwd=s,check=True)

for suffix in ('.log','.log.result.json','.disk.json','.started','-donor-before.json','-donor-after.json'):
 assert not (s/(tag+suffix)).exists(), 'attempt already exists'
assert not (s/'bin').exists() and not (s/'obj').exists(), 'first build already exists'
assert not (s/'directory-first01').exists() and not (s/'observations.json').exists(), 'uncertain prior result exists'
def free():
 st=os.statvfs(r); return st.f_bavail*st.f_frsize
# Only transient tool caches in this target may disappear during a sample.
volatile={'tmp','user-cache','nuget-http-cache','nuget-scratch','nuget-plugins-cache','nuget-packages'}
def may_disappear(p):
 try:return p.relative_to(s).parts[0] in volatile
 except (ValueError,IndexError):return False
def walk_error(error):
 if isinstance(error,FileNotFoundError) and error.filename and may_disappear(pathlib.Path(error.filename)):return
 raise error
def sizes():
 total=tmp=0
 for root in (s,s.parent/'training-rejection-guidance-preparation-20261110'):
  for base,dirs,files in os.walk(root,followlinks=False,onerror=walk_error):
   for name in files:
    p=pathlib.Path(base)/name
    try:info=p.lstat()
    except FileNotFoundError:
     if may_disappear(p):continue
     raise
    if stat.S_ISREG(info.st_mode):
     n=info.st_blocks*512;total+=n
     if s/'tmp' in p.parents:tmp+=n
 return total,tmp
def proc_info(pid):
 try:
  f=pathlib.Path('/proc',str(pid),'stat').read_text().split(') ',1)[1].split()
  return int(f[1]),int(f[19]),f[0],int(f[2]),int(f[3])
 except (FileNotFoundError,ProcessLookupError,PermissionError):return None
owned={}
def capture_owned(child):
 info=proc_info(child.pid)
 if info:owned.setdefault(child.pid,info[1])
 rows={}
 for p in pathlib.Path('/proc').iterdir():
  if p.name.isdigit():
   info=proc_info(int(p.name))
   if info:rows[int(p.name)]=info
 for _ in range(16):
  changed=False
  for pid,(ppid,start,state,pgid,sid) in rows.items():
   if ppid in owned and ppid in rows and rows[ppid][1]==owned[ppid] and pid not in owned:owned[pid]=start;changed=True
  if not changed:break
def live_owned():
 return [pid for pid,start in owned.items() if (info:=proc_info(pid)) and info[1]==start and info[2]!='Z']
def stop_owned(child):
 capture_owned(child)
 for sig in (signal.SIGTERM,signal.SIGKILL):
  # Signal the isolated process group only while an identity-checked owned process
  # still attests that both PGID and session equal this Popen's new-session PID.
  if any((info:=proc_info(pid)) and info[1]==owned[pid] and info[3]==child.pid and info[4]==child.pid for pid in live_owned()):
   try:os.killpg(child.pid,sig)
   except ProcessLookupError:pass
  for pid in live_owned():
   try:os.kill(pid,sig)
   except ProcessLookupError:pass
  until=time.monotonic()+2
  while live_owned() and time.monotonic()<until:time.sleep(.05)
 child.wait(timeout=3)
 return live_owned()
with open(r/'recovery-2350/runtime.lock','a') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 for suffix in ('.log','.log.result.json','.disk.json','.started','-donor-before.json','-donor-after.json'):
  assert not (s/(tag+suffix)).exists(), 'attempt already exists under lock'
 assert not (s/'bin').exists() and not (s/'obj').exists(), 'first build already exists under lock'
 assert not (s/'directory-first01').exists() and not (s/'observations.json').exists(), 'uncertain prior result under lock'
 with (s/(tag+'.started')).open('x') as marker: marker.write(json.dumps({'target':str(s.resolve()),'runner':str(pathlib.Path(__file__).resolve()),'mode':mode,'tag':tag,'time':time.time()}))
 rec={'free_before':free(),'minimum_free':free(),'peak_output_bytes':0,'peak_tmp_bytes':0,'peak_total_bytes':0,'limits':{'preflight':2415919104,'disk_stop':2281701376,'total_output':8388608,'build_logs':8388608,'tmp':8388608}}
 if rec['free_before']<2415919104: rec['stopped']='preflight'; (s/(tag+'.disk.json')).write_text(json.dumps(rec,indent=2)); raise SystemExit(2)
 guard=r/'inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py'
 child=subprocess.Popen(['python',str(guard),'--timeout','60','--total-mib','512','--process-mib','384','--log',str(s/(tag+'.log')),'--','bash',str(s/'run.sh'),mode,tag],cwd=s,start_new_session=True)
 try:
  while child.poll() is None:
   capture_owned(child)
   total,tmp=sizes();f=free();rec['minimum_free']=min(rec['minimum_free'],f);rec['peak_total_bytes']=max(rec['peak_total_bytes'],total);rec['peak_output_bytes']=max(rec['peak_output_bytes'],total-tmp);rec['peak_tmp_bytes']=max(rec['peak_tmp_bytes'],tmp)
   if f<2281701376 or total>8388608 or total-tmp>8388608 or tmp>8388608:
    rec.setdefault('stopped','disk_or_output_limit');break
   time.sleep(.05)
 except BaseException as error:
  rec.setdefault('stopped','monitor_exception');rec['monitor_error']=repr(error)
 finally:
  if child.poll() is None or live_owned():
   rec.setdefault('stopped','owned_process_remained_after_guard')
   try:
    rec['remaining_owned']=stop_owned(child)
    if rec['remaining_owned']:rec['cleanup_error']='owned_processes_still_live';rec.setdefault('stopped','cleanup_failure')
   except BaseException as error:rec['cleanup_error']=repr(error);rec.setdefault('stopped','cleanup_failure')
  rec['exit']=child.poll()
  try:
   rec['free_after']=free();rec['final_sizes']=sizes()
   if rec['free_after']<2281701376 or rec['final_sizes'][0]>8388608 or rec['final_sizes'][1]>8388608:rec.setdefault('stopped','final_disk_or_output_limit')
  except BaseException as error:
   rec.setdefault('stopped','final_measurement_failure');rec['final_measurement_error']=repr(error)
  (s/(tag+'.disk.json')).write_text(json.dumps(rec,indent=2));print(json.dumps(rec))
raise SystemExit(2 if rec.get('stopped') else rec['exit'])
