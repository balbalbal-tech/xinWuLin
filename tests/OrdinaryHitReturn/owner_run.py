import pathlib,os,fcntl,subprocess,time,signal,json,sys
mode=sys.argv[1]; tag=sys.argv[2] if len(sys.argv)>2 else mode
r=pathlib.Path('/workspace/scratch/82170c2f696a'); s=r/'xinwulin-clean-clone-20261108/tests/OrdinaryHitReturn'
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
 rec={'free_before':free(),'minimum_free':free(),'peak_output_bytes':0,'peak_tmp_bytes':0,'peak_total_bytes':0,'limits':{'preflight':2415919104,'disk_stop':2281701376,'total_output':25165824,'build_logs':25165824,'tmp':25165824,'incremental_target':25165824}}
 if rec['free_before']<2415919104: rec['stopped']='preflight'; (s/(tag+'.disk.json')).write_text(json.dumps(rec,indent=2)); raise SystemExit(2)
 budget=s/'search-budget.json'
 if tag=='fixed03':
  assert budget.read_bytes()==(s/'fixed02-inputs/search-budget.json').read_bytes(),'prior cumulative budget changed'
  assert json.loads(budget.read_text())=={'Commits':0,'ElapsedMilliseconds':16,'StartedUtcMilliseconds':0}
  assert json.loads((s/'fixed02.disk.json').read_text())['exit']==134
  assert 'NEW_ordinary_proximity_clock' in (s/'fixed02.log').read_text()
  assert not (s/'runtime/fixed03').exists(),'new fixture path already used'
  assert not (s/'fixed03.log').exists(),'fixed03 already attempted'
 elif tag=='fixed02':
  expected={'Commits':0,'ElapsedMilliseconds':0,'StartedUtcMilliseconds':0}
  assert json.loads(budget.read_text())==expected,'nonzero or active original search budget'
  assert budget.read_bytes()==(s/'first-inputs/search-budget.json').read_bytes(),'original budget changed'
  assert not (s/'runtime').exists(),'unexpected root/credential/lease from failed fixture'
  assert json.loads((s/'fixed01.disk.json').read_text())['exit']==134
  assert 'ordinary_character_directory_existing_durable_parent_required' in (s/'fixed01.log').read_text()
  assert not (s/'fixed02.log').exists(),'fixed02 already attempted'
 elif tag=='fixed01':
  expected={'Commits':0,'ElapsedMilliseconds':0,'StartedUtcMilliseconds':0}
  assert json.loads(budget.read_text())==expected,'nonzero or active original search budget'
  assert budget.read_bytes()==(s/'first-inputs/search-budget.json').read_bytes(),'original budget bytes changed'
  assert not (s/'runtime').exists(),'unexpected prior runtime'
  assert json.loads((s/'first.disk.json').read_text())['exit']==1
  assert 'error CS1525' in (s/'first.log').read_text(),'first was not preserved compile failure'
  assert not (s/'fixed01.log').exists(),'fixed01 already attempted'
 else:
  with budget.open('x') as out: json.dump({'Commits':0,'ElapsedMilliseconds':0,'StartedUtcMilliseconds':0},out)
 guard=r/'inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py'
 child=subprocess.Popen(['python',str(guard),'--timeout','120','--total-mib','1024','--process-mib','768','--log',str(s/(tag+'.log')),'--','bash',str(s/'run.sh'),mode,tag],cwd=s.parents[1],start_new_session=True)
 while child.poll() is None:
  total,tmp=sizes(); f=free(); rec['minimum_free']=min(rec['minimum_free'],f);rec['peak_total_bytes']=max(rec['peak_total_bytes'],total);rec['peak_output_bytes']=max(rec['peak_output_bytes'],total-tmp);rec['peak_tmp_bytes']=max(rec['peak_tmp_bytes'],tmp)
  runtime_bytes=sum(p.stat().st_blocks*512 for p in (s/'runtime').rglob('*') if p.is_file() and not p.is_symlink())
  rec['peak_runtime_bytes']=max(rec.get('peak_runtime_bytes',0),runtime_bytes)
  try:
   b=json.loads(budget.read_text()); search_ms=b['ElapsedMilliseconds']+(max(0,int(time.time()*1000)-b['StartedUtcMilliseconds']) if b['StartedUtcMilliseconds'] else 0)
  except (json.JSONDecodeError,KeyError): search_ms=45000 # corrupt accounting must fail closed
  if total>25165824 or f<2281701376 or total-tmp>25165824 or tmp>25165824 or runtime_bytes>=12582912 or search_ms>=45000:
   rec['stopped']='fixture_not_covered_runtime_or_search_budget' if runtime_bytes>=12582912 or search_ms>=45000 else 'disk_or_output_limit'; ids={child.pid}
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
