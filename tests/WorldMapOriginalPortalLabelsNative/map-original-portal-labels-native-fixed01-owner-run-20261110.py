import pathlib,os,fcntl,subprocess,time,signal,json,sys
assert len(sys.argv)==1 and pathlib.Path(__file__).resolve()==pathlib.Path('/workspace/scratch/82170c2f696a/map-original-portal-labels-native-fixed01-owner-run-20261110.py'), 'unexpected wrapper or arguments'
tag='fixed-01'
r=pathlib.Path('/workspace/scratch/82170c2f696a'); s=r/'xinwulin-clean-clone-20261108/tests/WorldMapOriginalPortalLabelsNative'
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
 for name in [tag+'.started',tag+'.log',tag+'.log.result.json',tag+'.disk.json','PASS.json','identity.json','failure.txt','.godot','fixture.json','compiled-source','preparation.receipt.json','fixed-01-preserved']:
  assert not(s/name).exists(), 'prior corrected attempt or unknown output exists: '+name
 import hashlib
 assert (s/'first-01.started').is_file()
 for name,h in json.loads((s/'first-01-preserved/manifest.json').read_text()).items():
  assert hashlib.sha256((s/'first-01-preserved'/name).read_bytes()).hexdigest()==h,name
 for manifest in ['source-pins.json','fixture-pins.json','input-pins.json']:
  for path,h in json.loads((s/manifest).read_text()).items():assert hashlib.sha256(pathlib.Path(path).read_bytes()).hexdigest()==h,path
 with open(s/(tag+'.started'),'x') as marker: marker.write('single approved fixed-file input-cap retry; old preparation retained\n')
 rec={'free_before':free(),'minimum_free':free(),'peak_output_bytes':0,'peak_tmp_bytes':0,'peak_total_bytes':0,'limits':{'preflight':2415919104,'disk_stop':2281701376,'total_output':67108864,'build_logs':67108864,'tmp':67108864}}
 if rec['free_before']<2415919104: rec['stopped']='preflight'; (s/(tag+'.disk.json')).write_text(json.dumps(rec,indent=2)); raise SystemExit(2)
 guard=r/'inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py'
 child=subprocess.Popen(['python',str(guard),'--timeout','60','--total-mib','768','--process-mib','512','--log',str(s/(tag+'.log')),'--','bash',str(s/'fixed-01-run.sh')],cwd=s,start_new_session=True)
 while child.poll() is None:
  total,tmp=sizes(); f=free(); rec['minimum_free']=min(rec['minimum_free'],f);rec['peak_total_bytes']=max(rec['peak_total_bytes'],total);rec['peak_output_bytes']=max(rec['peak_output_bytes'],total-tmp);rec['peak_tmp_bytes']=max(rec['peak_tmp_bytes'],tmp)
  if f<2281701376 or total>67108864 or total-tmp>67108864 or tmp>67108864:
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

raise SystemExit(rec['exit'] or (2 if rec.get('stopped') else 0))
