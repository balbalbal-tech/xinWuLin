#!/usr/bin/env python3
"""Perturb the genuine packaged fixture names after healthy baseline; restore
original bytes/inodes, never touch source-review originals or manufacture passes."""
from pathlib import Path
import argparse,os,json,hashlib,subprocess,fcntl,gzip,shutil
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--overlay',type=Path,default=P.parents[1]);a=ap.parse_args()
R=a.root.resolve();O=a.out.resolve();SDK=a.sdk.resolve();F=P/'oracle-root/gs-checker-composition-oracle-20261013';L=O/'logs/failclosed';L.mkdir(exist_ok=True)
from fixture_transport import materialize_tree,dependency_transports
P=materialize_tree(P,O/'transport-docs');F=P/'oracle-root/gs-checker-composition-oracle-20261013'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
original={n:sha(F/n) for n in ['source.inputs.jsonl.gz','source.expected.jsonl.gz','instrumentation.inputs.jsonl.gz']};pe=sha(O/'GsFoundation.CheckerComposition.dll');results=[]
cmd=['python3',str(P/'reproduce.py'),'--root',str(R),'--formal','--sdk',str(SDK),'--out',str(O),'--overlay',str(a.overlay.resolve()),'--mode','composition','--log-name','unreachable-health.compile.json']
for name,file,payload in [('missing_real_input','source.inputs.jsonl.gz',None),('corrupt_real_input','source.inputs.jsonl.gz',b'broken gzip'),('empty_real_input','instrumentation.inputs.jsonl.gz',gzip.compress(b'',mtime=0)),('missing_real_expected','source.expected.jsonl.gz',None),('truncated_real_expected','source.expected.jsonl.gz',(F/'source.expected.jsonl.gz').read_bytes()[:128])]:
 path=F/file;hold=F/(file+'.health-hold');assert not hold.exists();path.rename(hold)
 try:
  if payload is not None:path.write_bytes(payload)
  cp=subprocess.run(cmd,text=True,capture_output=True);(L/(name+'.preflight.log')).write_text(cp.stdout+cp.stderr)
  assert cp.returncode!=0,'preflight must reject unhealthy fixture';assert sha(O/'GsFoundation.CheckerComposition.dll')==pe
  harnessCode=None
  if file.endswith('inputs.jsonl.gz'):
   lock=open(Path(os.environ.get('GS_SDK_LOCK_ROOT',str(R)))/'.sdk-owner.lock','a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode!=0
   cp2=subprocess.run([str(SDK/'dotnet'),str(O/'GsCheckerComposition.dll'),str(path),str(L/(name+'.actual.jsonl.gz')),original[file]],text=True,capture_output=True)
   fcntl.flock(lock,fcntl.LOCK_UN);lock.close();harnessCode=cp2.returncode;(L/(name+'.harness.log')).write_text(cp2.stdout+cp2.stderr);assert cp2.returncode!=0
  results.append({'case':name,'actualFixturePath':str(path),'preflightExit':cp.returncode,'inputHarnessExit':harnessCode,'sdkBuildNotInvoked':True})
 finally:
  if path.exists():path.unlink()
  hold.rename(path)
 assert sha(path)==original[file],'restoration hash failure'
assert all(sha(F/n)==h for n,h in original.items())
# Comparator negative: alter one observed checker byte in a COPY of healthy actual.
healthy=O/'logs/source.actual.jsonl.gz';saved=L/'healthy.actual.jsonl.gz';shutil.copyfile(healthy,saved)
altered=L/'altered.actual.jsonl.gz'
with gzip.open(healthy,'rt') as src,gzip.open(altered,'wt') as dst:
 first=True
 for line in src:
  if first:
   row=json.loads(line);ev=next(e for step in row['steps'] for e in step['events'] if e['event']=='read');checker=next(iter(ev['state']['checkers']));b=bytearray.fromhex(ev['state']['checkers'][checker]);b[0]^=1;ev['state']['checkers'][checker]=b.hex();line=json.dumps(row,separators=(',',':'))+'\n';first=False
  dst.write(line)
for name,path,wanted in [('altered_actual',altered,False),('healthy_actual_copy',saved,True)]:
 cp=subprocess.run(['python3',str(P/'compare_exact.py'),str(F/'source.expected.jsonl.gz'),str(path),'--output',str(L/(name+'.comparison.json'))],text=True,capture_output=True)
 (L/(name+'.log')).write_text(cp.stdout+cp.stderr);assert (cp.returncode==0)==wanted
 results.append({'case':name,'actualPath':str(path),'comparisonExit':cp.returncode,'expectedPass':wanted})
assert sha(healthy)==sha(saved),'negative test changed healthy actual'
(L/'RESULT.json').write_text(json.dumps({'result':'PASS','healthyBaseline':'Prior all-baseline run on these exact fixture identities','restoredHashes':original,'cases':results,'requiresFinalRestoredFullRerun':True},indent=2)+'\n');print(json.dumps({'result':'PASS','cases':len(results),'restored':True}))
