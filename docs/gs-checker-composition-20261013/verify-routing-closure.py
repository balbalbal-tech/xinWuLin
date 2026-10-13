#!/usr/bin/env python3
"""Pure-Python exact runtime dependency scope and genuine pre-SDK rejection checks."""
import argparse,hashlib,json,os,runpy,shutil,subprocess,sys,traceback
from pathlib import Path
sys.dont_write_bytecode=True
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);a=ap.parse_args();R=a.root.resolve();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def info(p):return {'path':str(p),'bytes':p.stat().st_size,'sha256':sha(p)}
def save(p,obj):p.write_text(json.dumps(obj,indent=2)+'\n')
m=json.loads((P/'DEPENDENCIES.json').read_text());old=json.loads((P/'provenance/HISTORICAL_DEPENDENCIES_507.json').read_text());c=json.loads((P/'ROUTING_INPUT_CLOSURE.json').read_text());entries=c['retained']
assert len(m['files'])==281 and len(old['files'])==507 and len(entries)==36
new={d['path']:d for d in m['files']};previous={d['path']:d for d in old['files']}
assert all(previous[k]==d for k,d in new.items())
removed=set(previous)-set(new);assert len(removed)==226 and all(not (R/p).exists() for p in removed)
for d in m['files']:
 p=R/d['path'];assert p.stat().st_size==d['bytes'] and sha(p)==d['sha256'],p
# The unmodified real runner performs all archive checks, then is stopped exactly
# at subprocess invocation. This is a read/preflight trace, never a harness run.
runner=R/'docs/gs-checker-routing-20261013/run_oracle.py';fixtures=runner.parent/'source';reads=[];attempt=[]
def audit(event,args):
 if event=='open' and isinstance(args[0],str):reads.append(str(Path(args[0]).resolve()))
sys.addaudithook(audit)
original=subprocess.run
class StopBeforeExecution(Exception):pass
def intercept(cmd,*args,**kwargs):attempt.append(list(map(str,cmd)));raise StopBeforeExecution()
subprocess.run=intercept
priorargv=sys.argv;sys.argv=[str(runner),'--dotnet','/NO_SDK_EXECUTION_ALLOWED','--harness','/NO_HARNESS_EXECUTION_ALLOWED','--fixtures',str(fixtures),'--out',str(O/'trace-output')]
try:
 try:runpy.run_path(str(runner),run_name='__main__')
 except StopBeforeExecution:pass
finally:subprocess.run=original;sys.argv=priorargv
archive=json.loads((fixtures/'MANIFEST.json').read_text());required={str((fixtures/d['path']).resolve()) for d in archive['files']}|{str((fixtures/'MANIFEST.json').resolve())}
assert len(archive['files'])==28 and required<=set(reads) and len(attempt)==1 and attempt[0][0]=='/NO_SDK_EXECUTION_ALLOWED'
save(O/'routing-runner-read-trace.json',{'result':'PASS','scope':'Unmodified runner source archive and frozen stream preflight; stopped before first subprocess; no SDK or harness run','runner':info(runner),'readSourceArchiveFiles':sorted(required),'interceptedNotExecutedCommands':attempt})
# Every retained routing input receives missing and corruption tests against the
# real unchanged composition orchestrator, with an absent SDK sentinel.
fault=O/'fault-repository';assert not fault.exists(),'choose a fresh output directory';fault.mkdir()
for d in m['files']:
 dst=fault/d['path'];dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(R/d['path'],dst)
results=[];env=dict(os.environ,PYTHONDONTWRITEBYTECODE='1');sentinel=O/'ABSENT-SDK-SENTINEL';assert not sentinel.exists()
paths=[d['path'] for d in entries]
for i,rel in enumerate(paths):
 target=fault/rel;raw=target.read_bytes()
 for mutation in ['missing','corrupt']:
  if mutation=='missing':target.unlink()
  else:target.write_bytes(raw+b'\nCORRUPT-INPUT\n')
  cmd=[sys.executable,str(P/'reproduce.py'),'--root',str(fault),'--overlay',str(R),'--sdk',str(sentinel),'--out',str(O/'preflight-view'),'--formal','--mode','compile']
  try:
   cp=original(cmd,capture_output=True,text=True,env=env);log=O/f'{i:02d}-{mutation}.log';log.write_text(cp.stdout+cp.stderr)
   assert cp.returncode!=0 and rel in cp.stderr and str(sentinel) not in cp.stderr and 'CSC ' not in cp.stdout,(rel,mutation,cp.stdout,cp.stderr)
   assert ('FileNotFoundError' in cp.stderr if mutation=='missing' else 'prior dependency identity changed' in cp.stderr),cp.stderr
   results.append({'target':rel,'mutation':mutation,'exitCode':cp.returncode,'log':info(log),'command':cmd,'failedBeforeSdk':True})
  finally:target.write_bytes(raw)
 print(i+1,len(paths),rel,flush=True)
# Independently exercise the standard entry on source, test and archive inputs.
for i,rel in enumerate([p for p in paths if p.endswith('Recovered_CheckerRoutingSource.cs') or p.endswith('tests/GsCheckerRouting/Program.cs') or p.endswith('source/MANIFEST.json')]):
 target=fault/rel;raw=target.read_bytes()
 for mutation in ['missing','corrupt']:
  if mutation=='missing':target.unlink()
  else:target.write_bytes(raw+b'\nCORRUPT-INPUT\n')
  cmd=[sys.executable,str(P/'reproduce-standard.py'),'--root',str(fault),'--sdk',str(sentinel),'--out',str(O/'standard-preflight-view')]
  try:
   cp=original(cmd,capture_output=True,text=True,env=env);log=O/f'standard-{i:02d}-{mutation}.log';log.write_text(cp.stdout+cp.stderr)
   assert cp.returncode!=0 and rel in cp.stderr and 'same-repository dependency identity' in cp.stderr and str(sentinel) not in cp.stderr,(rel,mutation,cp.stderr)
   results.append({'target':rel,'mutation':mutation,'entry':'standard','exitCode':cp.returncode,'log':info(log),'command':cmd,'failedBeforeSdk':True})
  finally:target.write_bytes(raw)
save(O/'RESULT.json',{'result':'PASS','scope':'Runtime dependency closure and genuine pre-SDK failure checks only; no SDK execution','currentDependencyCount':281,'retainedRoutingCount':36,'otherUnchangedCount':245,'removedHistoricalCount':226,'removedPathsAbsent':True,'newEntriesEqualOriginalEntries':True,'orchestrator':info(P/'reproduce.py'),'standardOrchestrator':info(P/'reproduce-standard.py'),'dependencyManifest':info(P/'DEPENDENCIES.json'),'sourceTrace':info(O/'routing-runner-read-trace.json'),'faultCases':results})
print('PASS 36 retained inputs x missing/corrupt plus standard preflight checks',flush=True)
