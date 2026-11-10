import pathlib,os,fcntl,subprocess,time,signal,json,sys
tag='diagnostic'
r=pathlib.Path('/workspace/scratch/82170c2f696a'); s=r/'xinwulin-clean-clone-20261108/tests/WorldMapCuratedNpcKeyboardNative'
def free():
 st=os.statvfs(r); return st.f_bavail*st.f_frsize
def sizes():
 total=tmp=0
 for p in list(s.rglob('*'))+list((r/'xinwulin-clean-clone-20261108/tests/WorldMapCuratedNpcNative').rglob('*'))+list((r/'xinwulin-clean-clone-20261108/tests/WorldMapCuratedNpcPure').rglob('*')):
  if p.is_file() and not p.is_symlink():
   n=p.stat().st_blocks*512; total+=n
   if s/'tmp' in p.parents: tmp+=n
 return total,tmp
with open(r/'recovery-2350/runtime.lock','a') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 rec={'free_before':free(),'minimum_free':free(),'peak_output_bytes':0,'peak_tmp_bytes':0,'peak_total_bytes':0,'limits':{'preflight':2415919104,'disk_stop':2281701376,'total_output':33554432,'build_logs':33554432,'tmp':33554432}}
 if rec['free_before']<2415919104: rec['stopped']='preflight'; (s/(tag+'.disk.json')).write_text(json.dumps(rec,indent=2)); raise SystemExit(2)
 guard=r/'inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py'
 child=subprocess.Popen(['python',str(guard),'--timeout','60','--total-mib','768','--process-mib','512','--log',str(s/(tag+'.log')),'--','bash',str(s/'run-diagnostic.sh')],cwd=s,start_new_session=True)
 while child.poll() is None:
  total,tmp=sizes(); f=free(); rec['minimum_free']=min(rec['minimum_free'],f);rec['peak_total_bytes']=max(rec['peak_total_bytes'],total);rec['peak_output_bytes']=max(rec['peak_output_bytes'],total-tmp);rec['peak_tmp_bytes']=max(rec['peak_tmp_bytes'],tmp)
  if f<2281701376 or total>33554432 or total-tmp>33554432 or tmp>33554432:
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
 rec['exit']=child.wait();rec['free_after']=free();rec['final_sizes']=sizes();(s/(tag+'.disk.json')).write_text(json.dumps(rec,indent=2));print(json.dumps(rec))
