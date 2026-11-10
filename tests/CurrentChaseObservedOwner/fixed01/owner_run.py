import pathlib,os,fcntl,subprocess,time,signal,json,sys,hashlib
s=pathlib.Path(__file__).resolve().parent
expected=pathlib.Path('/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/CurrentChaseObservedOwner/fixed01')
assert s==expected and sys.argv[1:]==['candidate','fixed01'],'fixed first target/arguments required'
repo=s.parents[2];r=repo.parent
assert pathlib.Path.cwd().resolve()==repo,'invoke wrapper from exact repository root; verifier uses repo-relative paths'
guard=r/'inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py'
pins=json.loads((s.parent/'input-pins.json').read_text());pins.update(json.loads((s/'delta-pins.json').read_text()))
for p in [pathlib.Path(__file__).resolve(),s/'run.sh',guard]:assert hashlib.sha256(p.read_bytes()).hexdigest()==pins[str(p)],str(p)
def free():
 st=os.statvfs(r);return st.f_bavail*st.f_frsize
def sizes():
 total=tmp=0
 for p in list(s.parent.rglob('*')):
  if p.is_file() and not p.is_symlink():
   n=p.stat().st_blocks*512;total+=n
   if s/'tmp' in p.parents:tmp+=n
 return total,tmp
with open(r/'recovery-2350/runtime.lock','a') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 stale=[p for p in s.rglob('*') if (p.is_file() and (p.name.endswith(('.log','.log.txt','.result.json','.disk.json','.started')) or p.name in {'official-sdk-items.json','isolated-sdk-items.json','identity-receipt.json','host.identity.json'})) or (p.is_dir() and p.name in {'bin','obj','cache','tmp','runtime'})]
 assert not stale,'refusing old output/cache/started before guard: '+','.join(str(p) for p in stale)
 assert 167936+sum(p.stat().st_blocks*512 for p in s.rglob('*') if p.is_file())<=262144,'cumulative first and fixed preparation exceeds256KiB'
 subprocess.run(['python',str(s/'verify_fixed.py')],check=True,cwd=repo)
 record={'tag':'fixed01','target':str(s),'self':str(pathlib.Path(__file__).resolve()),'cwd':str(repo),'guard':str(guard),'input_pins_sha256':hashlib.sha256((s/'delta-pins.json').read_bytes()).hexdigest(),'expected_guard_managed_heap':'0x20000000'}
 with open(s/'fixed01.started','x') as started:started.write(json.dumps(record,indent=2)+'\n')
 rec={**record,'free_before':free(),'minimum_free':free(),'peak_output_bytes':0,'peak_tmp_bytes':0,'peak_total_bytes':0,'limits':{'preflight':2415919104,'disk_stop':2281701376,'total_output':33554432,'build_logs':33554432,'tmp':33554432,'private_runtime':6291456}}
 if rec['free_before']<2415919104:rec['stopped']='preflight';(s/'fixed01.disk.json').write_text(json.dumps(rec,indent=2));raise SystemExit(2)
 child=subprocess.Popen(['python',str(guard),'--timeout','90','--total-mib','1024','--process-mib','768','--log',str(s/'fixed01.log'),'--','bash',str(s/'run.sh')],cwd=repo,start_new_session=True)
 while child.poll() is None:
  total,tmp=sizes();f=free();rec['minimum_free']=min(rec['minimum_free'],f);rec['peak_total_bytes']=max(rec['peak_total_bytes'],total);rec['peak_output_bytes']=max(rec['peak_output_bytes'],total-tmp);rec['peak_tmp_bytes']=max(rec['peak_tmp_bytes'],tmp)
  runtime_bytes=sum(p.stat().st_blocks*512 for p in (s.parent/'runtime').rglob('*') if p.is_file() and not p.is_symlink());rec['peak_runtime_bytes']=max(rec.get('peak_runtime_bytes',0),runtime_bytes)
  if total>33554432 or f<2281701376 or tmp>33554432 or runtime_bytes>=6291456:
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
