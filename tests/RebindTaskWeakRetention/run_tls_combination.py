"""Re-run the unchanged queued TLS suite with a strict additional disk ceiling."""
from pathlib import Path
import fcntl,hashlib,json,os,shutil,signal,subprocess,sys,time
repo=Path(__file__).resolve().parents[2];root=repo.parent
stage=root/'task-queued-inspect-stage-03-20261108';evidence=repo/'docs/qa/task-weak-retention-tls-20261109'
snapshot=stage/'before-weak-retention-tls-20261109';fresh=stage/'weak-retention-tls-fresh-root-20261109'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
with (root/'recovery-2350/runtime.lock').open('a') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 assert not snapshot.exists() and not fresh.exists() and not evidence.exists(),'new_run_required'
 before=shutil.disk_usage(root).free
 assert before>=2*1024**3+256*1024**2,'original_preparation_reserve'
 ceiling=8*1024**2;minimum=before;trigger=None
 old=json.loads((stage/'manifest.json').read_text());assert sha(stage/'Program.cs')==old['generated_program_sha256']
 prior=json.loads((repo/'docs/qa/task-queued-source-local-refusal-20261109/manifest.json').read_text())
 expected='622c96e0d8c9de9f918f8f79a77b39e4bddb5fa5cdedb4d4282e2687eb6605b3'
 adapter=repo/'client/Business/NewRebindTaskFormAdapter.cs';assert sha(adapter)==expected
 subprocess.run([sys.executable,str(repo/'tests/RebindQueuedHandoff/prepare.py'),str(stage),'--reuse-existing',snapshot.name],check=True,cwd=repo)
 assert sha(stage/'Program.cs')==prior['generated_program_sha256']
 assert sha(stage/'Test.csproj')=='a16532d52a6c4a176862f45bb924ab5b1d0050f9298946efd5a958559d48c677'
 assert 'StrongBaseline' not in (stage/'Test.csproj').read_text()
 changed=[]
 for name,digest in prior['compiled_source_sha256'].items():
  p=Path(name);p=p if p.is_absolute() else repo/p
  if sha(p)!=digest:changed.append(name)
 assert changed==['client/Business/NewRebindTaskFormAdapter.cs'],changed
 evidence.mkdir()
 assert before-shutil.disk_usage(root).free<ceiling
 command=[sys.executable,'tests/qa/active-click-current/run_bounded.py','--timeout','120','--total-mib','1024','--process-mib','768','--log',str(evidence/'runtime.log'),'--','bash','tests/RebindQueuedHandoff/run.sh',str(stage),str(fresh)]
 guard=subprocess.Popen(command,cwd=repo)
 # The unchanged guard creates an independent process group for this command.
 # A disk stop kills only that direct child's group; the guard writes its result.
 while guard.poll() is None:
  free=shutil.disk_usage(root).free;minimum=min(minimum,free)
  if before-free>ceiling or free<2*1024**3:
   trigger='incremental_8MiB_ceiling' if before-free>ceiling else '2GiB_reserve'
   for p in Path('/proc').iterdir():
    if not p.name.isdigit():continue
    try:
     fields=(p/'stat').read_text().split(') ',1)[1].split()
     if int(fields[1])==guard.pid and int(fields[2])==int(p.name):os.killpg(int(p.name),signal.SIGTERM)
    except (FileNotFoundError,ProcessLookupError,PermissionError):pass
  time.sleep(.1)
 code=guard.wait();after=shutil.disk_usage(root).free;minimum=min(minimum,after)
 report={'exit':code,'disk_failure':trigger,'before':before,'after':after,'minimum_sampled_free':minimum,'peak_increment_bytes':before-minimum,'increment_limit_bytes':ceiling,'changed_compiled_source_since_389':changed,'adapter_sha256':sha(adapter),'generated_program_sha256':sha(stage/'Program.cs'),'project_sha256':sha(stage/'Test.csproj')}
 (evidence/'disk-budget.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report),flush=True)
 if trigger:sys.exit(124)
 sys.exit(code)
