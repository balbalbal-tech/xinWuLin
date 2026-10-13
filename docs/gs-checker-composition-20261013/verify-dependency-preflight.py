#!/usr/bin/env python3
"""Prove missing/changed current-repository dependencies fail before SDK invocation."""
from pathlib import Path
import argparse,json,hashlib,subprocess
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);a=ap.parse_args();a.out.mkdir(parents=True,exist_ok=True)
manifest=json.loads((P/'DEPENDENCIES.json').read_text());row=next(x for x in manifest['files'] if 'gs-slot3-caller-core' in x['path'] and x['path'].endswith('source_scenarios.json.gz'));file=a.root/row['path'];original=file.read_bytes();assert hashlib.sha256(original).hexdigest()==row['sha256'];results=[]
for label,data in [('missing-current-dependency',None),('changed-current-dependency',bytes([original[0]^1])+original[1:])]:
 hold=file.with_name(file.name+'.repack-hold');assert not hold.exists();file.rename(hold)
 try:
  if data is not None:file.write_bytes(data)
  output=a.out/label;cp=subprocess.run(['python3',str(P/'reproduce.py'),'--formal','--root',str(a.root),'--overlay',str(a.root),'--sdk',str(a.sdk),'--out',str(output),'--mode','compile'],capture_output=True,text=True)
  (a.out/(label+'.log')).write_text(cp.stdout+cp.stderr);assert cp.returncode!=0 and 'CSC ' not in cp.stdout and not list(output.glob('*.dll')),(label,cp.stdout);results.append({'case':label,'exitCode':cp.returncode,'sdkNotInvoked':True,'formalOnly':True,'target':row['path']})
 finally:
  if file.exists():file.unlink()
  hold.rename(file)
 assert file.read_bytes()==original
(a.out/'RESULT.json').write_text(json.dumps({'result':'PASS','cases':results,'restoredDependencySha256':row['sha256']},indent=2)+'\n');print('PASS same-repository missing/changed prerequisite rejection')
