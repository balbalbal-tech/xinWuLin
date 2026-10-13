#!/usr/bin/env python3
"""Validate standalone standard-project entry checks its original source freeze before SDK."""
from pathlib import Path
import argparse,json,hashlib,subprocess
P=Path(__file__).resolve().parent
from fixture_transport import materialize_tree
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);a=ap.parse_args();a.out.mkdir(parents=True,exist_ok=True)
sentinel=a.out/'NONEXISTENT_SDK_SENTINEL';assert not sentinel.exists()
F=P/('oracle-root/gs-checker-composition-oracle-20261013' if 'composition' in P.name else 'independent');file=F/'source.inputs.jsonl.gz';original=file.read_bytes();results=[]
for label,data in [('missing-original-input',None),('changed-original-input',bytes([original[0]^1])+original[1:])]:
 output=a.out/label;materialize_tree(P,output/'transport-docs');assert (output/'transport-docs'/file.relative_to(P)).read_bytes()==original
 hold=file.with_name(file.name+'.repack-hold');assert not hold.exists();file.rename(hold)
 try:
  if data is not None:file.write_bytes(data)
  output=a.out/label;cp=subprocess.run(['python3',str(P/'reproduce-standard.py'),'--root',str(a.root),'--sdk',str(sentinel),'--out',str(output)],capture_output=True,text=True)
  (a.out/(label+'.log')).write_text(cp.stdout+cp.stderr);assert 'source.inputs.jsonl.gz' in cp.stderr,(label,cp.stderr)
  assert cp.returncode!=0 and 'restore PASS' not in cp.stdout and not (output/'restore.log').exists() and not list(output.glob('*.dll')),(label,cp.stdout);results.append({'case':label,'exitCode':cp.returncode,'sdkNotInvoked':True,'previousHealthyMaterializedViewSeeded':True,'target':str(file.relative_to(a.root)),'testedEntrypointSha256':hashlib.sha256((P/'reproduce-standard.py').read_bytes()).hexdigest(),'inputSha256':hashlib.sha256(data).hexdigest() if data is not None else None,'stderr':cp.stderr,'stdout':cp.stdout,'sdkSentinelPath':str(sentinel)})
 finally:
  if file.exists():file.unlink()
  hold.rename(file)
 assert file.read_bytes()==original
(a.out/'RESULT.json').write_text(json.dumps({'result':'PASS','cases':results,'transportHelperSha256':hashlib.sha256((P/'fixture_transport.py').read_bytes()).hexdigest(),'testHarnessSha256':hashlib.sha256(Path(__file__).read_bytes()).hexdigest(),'restoredOriginalInputSha256':hashlib.sha256(original).hexdigest()},indent=2)+'\n');print('PASS standalone standard entry original-input freeze rejection')
