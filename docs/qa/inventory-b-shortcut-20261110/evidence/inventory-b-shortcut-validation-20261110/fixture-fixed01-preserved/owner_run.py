import pathlib,os,fcntl,subprocess,time,signal,json,sys
assert len(sys.argv)==3, "exact mode and tag required"
mode=sys.argv[1]; tag=sys.argv[2] if len(sys.argv)>2 else mode
r=pathlib.Path('/workspace/scratch/82170c2f696a'); s=pathlib.Path('/workspace/scratch/82170c2f696a/inventory-b-shortcut-validation-20261110')
# Fail closed before lock, marker, or subprocess: this runner belongs only here.
assert s.resolve()==pathlib.Path(__file__).resolve().parent==pathlib.Path.cwd().resolve(), 'runner/cwd target mismatch'
assert mode=='corrected' and tag=='fixture-fixed01', 'unapproved or reused attempt tag'
subprocess.run([sys.executable,str(s/'verify_target_binding.py')],cwd=s,check=True)
for suffix in ('.log','.log.result.json','.disk.json','.started'):
 assert not (s/(tag+suffix)).exists(), 'attempt already exists'
assert (s/'first01-preserved/sha256.json').is_file(), 'first failed inputs must be preserved'
assert json.loads((s/'first01.log.result.json').read_text())['exit']==1, 'expected first compile failure'
def free():
 st=os.statvfs(r); return st.f_bavail*st.f_frsize
def sizes():
 total=tmp=0
 for p in s.rglob('*'):
  if p.is_file() and not p.is_symlink():
   n=p.stat().st_blocks*512; total+=n
   if s/'tmp' in p.parents: tmp+=n
 return total,tmp
with open(r/'recovery-2350/runtime.lock','a') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 for suffix in ('.log','.log.result.json','.disk.json','.started'):
  assert not (s/(tag+suffix)).exists(), 'attempt already exists under lock'
 assert (s/'first01-preserved/sha256.json').is_file(), 'first evidence missing under lock'
 with (s/(tag+'.started')).open('x') as marker: marker.write(json.dumps({'target':str(s.resolve()),'runner':str(pathlib.Path(__file__).resolve()),'mode':mode,'tag':tag,'time':time.time()}))
 rec={'free_before':free(),'minimum_free':free(),'peak_output_bytes':0,'peak_tmp_bytes':0,'peak_total_bytes':0,'limits':{'preflight':2415919104,'disk_stop':2281701376,'total_output':8388608,'build_logs':8388608,'tmp':8388608}}
 if rec['free_before']<2415919104: rec['stopped']='preflight'; (s/(tag+'.disk.json')).write_text(json.dumps(rec,indent=2)); raise SystemExit(2)
 guard=r/'inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py'
 child=subprocess.Popen(['python',str(guard),'--timeout','60','--total-mib','512','--process-mib','384','--log',str(s/(tag+'.log')),'--','bash',str(s/'run.sh'),mode,tag],cwd=s,start_new_session=True)
 while child.poll() is None:
  total,tmp=sizes(); f=free(); rec['minimum_free']=min(rec['minimum_free'],f);rec['peak_total_bytes']=max(rec['peak_total_bytes'],total);rec['peak_output_bytes']=max(rec['peak_output_bytes'],total-tmp);rec['peak_tmp_bytes']=max(rec['peak_tmp_bytes'],tmp)
  if f<2281701376 or total>8388608 or total-tmp>8388608 or tmp>8388608:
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

raise SystemExit(2 if rec.get("stopped") else rec["exit"])
