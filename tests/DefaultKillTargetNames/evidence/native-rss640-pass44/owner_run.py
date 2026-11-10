import pathlib,os,fcntl,subprocess,time,signal,json,sys
assert len(sys.argv)==3
mode,tag=sys.argv[1:]
assert (mode,tag)==('rss640','names-native-rss640-first01')
r=pathlib.Path('/workspace/scratch/82170c2f696a'); s=r/'main-integration-validation-20261109/default-kill-target-names-native-20261110'
assert pathlib.Path(__file__).resolve().parent==s.resolve()
assert pathlib.Path.cwd().resolve()==s.resolve()
assert str(s) in (s/"run.sh").read_text()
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
 for suffix in ('.log','.log.result.json','.disk.json'):
  assert not (s/(tag+suffix)).exists(), 'prior_output:'+suffix
 assert not (s/('started-'+tag)).exists(), 'prior_started'
 assert (s/'build').is_dir(), 'original_build_missing'
 assert (s/'.godot').is_dir(), 'original_native_output_missing'
 assert (s/'started-names-native-first01').is_file(), 'original_started_missing'
 prior=json.loads((s/'names-native-first01.log.result.json').read_text());assert prior['bounded_failure']=='process_rss_limit' and prior['exit']==-15
 import hashlib
 old=s/'names-native-first01-preserved';pins=json.loads((old/'sha256.json').read_text());assert len(pins)+1==69
 for name,digest in pins.items():assert hashlib.sha256((old/name).read_bytes()).hexdigest()==digest,name
 assert (s/'started-names-native-fixed01').is_file(), 'fixed_started_missing'
 fixed=json.loads((s/'names-native-fixed01.log.result.json').read_text());assert fixed['bounded_failure']=='process_rss_limit' and fixed['exit']==-15
 fixed_saved=s/'names-native-fixed01-preserved';fixed_pins=json.loads((fixed_saved/'sha256.json').read_text());assert len(fixed_pins)+1==84
 for name,digest in fixed_pins.items():assert hashlib.sha256((fixed_saved/name).read_bytes()).hexdigest()==digest,name
 with open(s/('reserved-'+tag),'x') as marker: marker.write('single authorized process-RSS640 retry; all other guards unchanged\n')
 rec={'free_before':free(),'minimum_free':free(),'peak_output_bytes':0,'peak_tmp_bytes':0,'peak_total_bytes':0,'limits':{'preflight':2415919104,'disk_stop':2281701376,'total_output':50331648,'build_logs':50331648,'tmp':50331648}}
 if rec['free_before']<2415919104: rec['stopped']='preflight'; (s/(tag+'.disk.json')).write_text(json.dumps(rec,indent=2)); raise SystemExit(2)
 guard=r/'inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py'
 child=subprocess.Popen(['python',str(guard),'--timeout','60','--total-mib','768','--process-mib','640','--log',str(s/(tag+'.log')),'--','bash',str(s/'run.sh'),mode,tag],cwd=s,start_new_session=True)
 while child.poll() is None:
  total,tmp=sizes(); f=free(); rec['minimum_free']=min(rec['minimum_free'],f);rec['peak_total_bytes']=max(rec['peak_total_bytes'],total);rec['peak_output_bytes']=max(rec['peak_output_bytes'],total-tmp);rec['peak_tmp_bytes']=max(rec['peak_tmp_bytes'],tmp)
  if f<2281701376 or total>50331648 or total-tmp>50331648 or tmp>50331648:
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
