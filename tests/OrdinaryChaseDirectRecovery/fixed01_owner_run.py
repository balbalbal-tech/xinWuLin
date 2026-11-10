import pathlib,os,fcntl,subprocess,time,signal,json,sys,hashlib
s=pathlib.Path(__file__).resolve().parent
expected=pathlib.Path('/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/OrdinaryChaseDirectRecovery')
assert s==expected and sys.argv[1:]==['candidate','fixed01'],'fixed first target/arguments required'
repo=s.parents[1];r=repo.parent
assert pathlib.Path.cwd().resolve()==repo,'invoke wrapper from exact repository root; verifier uses repo-relative paths'
guard=r/'inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py'
pins=json.loads((s/'input-pins.json').read_text())
for p in [pathlib.Path(__file__).resolve(),s/'fixed01_run.sh',guard]:assert hashlib.sha256(p.read_bytes()).hexdigest()==pins[str(p)],str(p)
def free():
 st=os.statvfs(r);return st.f_bavail*st.f_frsize
def sizes():
 total=tmp=0
 for p in s.rglob('*'):
  if p.is_file() and not p.is_symlink():
   n=p.stat().st_blocks*512;total+=n
   if s/'tmp' in p.parents:tmp+=n
 return total,tmp
with open(r/'recovery-2350/runtime.lock','a') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 old=json.loads((s/'first.log.result.json').read_text());assert old['exit']==134 and old['bounded_failure'] is None
 assert json.loads((s/'baseline-checks.json').read_text())['checks']==59,'immutable baseline evidence required'
 assert (s/'first-candidate-preserved/Probe.cs').is_file(),'failed candidate preserved'
 assert not any(s.glob('fixed01.started')) and not any(s.glob('fixed01.log*')) and not any(s.glob('fixed01.disk.json')),'fixed01 already attempted'
 assert not (s/'runtime').exists(),'no private runtime permitted'
 assert sizes()[0]<16777216,'same cumulative target16MiB exhausted'
 record={'tag':'fixed01','target':str(s),'self':str(pathlib.Path(__file__).resolve()),'cwd':str(repo),'guard':str(guard),'input_pins_sha256':hashlib.sha256((s/'input-pins.json').read_bytes()).hexdigest(),'expected_guard_managed_heap':'0x18000000'}
 with open(s/'fixed01.started','x') as started:started.write(json.dumps(record,indent=2)+'\n')
 rec={**record,'free_before':free(),'minimum_free':free(),'peak_output_bytes':0,'peak_tmp_bytes':0,'peak_total_bytes':0,'limits':{'preflight':2415919104,'disk_stop':2281701376,'total_output':16777216,'build_logs':16777216,'tmp':16777216,'private_runtime':0}}
 if rec['free_before']<2415919104:rec['stopped']='preflight';(s/'fixed01.disk.json').write_text(json.dumps(rec,indent=2));raise SystemExit(2)
 child=subprocess.Popen(['python',str(guard),'--timeout','60','--total-mib','768','--process-mib','512','--log',str(s/'fixed01.log'),'--','bash',str(s/'fixed01_run.sh')],cwd=repo,start_new_session=True)
 while child.poll() is None:
  total,tmp=sizes();f=free();rec['minimum_free']=min(rec['minimum_free'],f);rec['peak_total_bytes']=max(rec['peak_total_bytes'],total);rec['peak_output_bytes']=max(rec['peak_output_bytes'],total-tmp);rec['peak_tmp_bytes']=max(rec['peak_tmp_bytes'],tmp)
  runtime_bytes=sum(p.stat().st_blocks*512 for p in (s/'runtime').rglob('*') if p.is_file() and not p.is_symlink());rec['peak_runtime_bytes']=max(rec.get('peak_runtime_bytes',0),runtime_bytes)
  if total>16777216 or f<2281701376 or tmp>16777216 or runtime_bytes>0:
   rec['stopped']='disk_or_output_limit';ids={child.pid}
   for _ in range(8):
    for p in pathlib.Path('/proc').iterdir():
     if not p.name.isdigit():continue
     try:
      st=(p/'stat').read_text().split(') ',1)[1].split()
      if int(st[1]) in ids:ids.add(int(p.name))
     except (FileNotFoundError,ProcessLookupError,PermissionError):pass
   for pid in ids:
    try:os.kill(pid,signal.SIGTERM)
    except ProcessLookupError:pass
   break
  time.sleep(.05)
 rec['exit']=child.wait();rec['free_after']=free();rec['final_sizes']=sizes();(s/'fixed01.disk.json').write_text(json.dumps(rec,indent=2));print(json.dumps(rec));raise SystemExit(rec['exit'] or (2 if rec.get('stopped') else 0))
