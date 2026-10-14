#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json,os,subprocess
import sys
sys.dont_write_bytecode = True
from output_safety import guard
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--lock-root',type=Path,required=True);ap.add_argument('--healthy-actual',type=Path,required=True);a=ap.parse_args();R=a.root.resolve();S=a.sdk.resolve();O=guard(R,a.out,P,[S,a.healthy_actual]);O.mkdir(parents=True,exist_ok=True)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
protected=[p for p in P.rglob('*') if p.is_file() and '__pycache__' not in p.parts];before={str(p):sha(p) for p in protected};rows=[]
for entry in ['reproduce.py','reproduce_source.py','run_mutants.py','run_shadow_mutant.py','run_failclosed.py']:
 for target in [P/'independent',R/'server/GS/PlayerCheckerTail',R,R.parent]+([S] if entry!='reproduce_source.py' else []):
  command=['python3',str(P/entry),'--root',str(R),'--out',str(target)]
  if entry!='reproduce_source.py':command+=['--sdk',str(S),'--lock-root',str(a.lock_root)]
  if entry=='run_failclosed.py':command+=['--healthy-actual',str(a.healthy_actual)]
  q=subprocess.run(command,text=True,capture_output=True,env=dict(os.environ,PYTHONDONTWRITEBYTECODE='1'));assert q.returncode!=0 and 'output overlaps protected' in q.stderr,(entry,str(target),q.stdout,q.stderr)
  rows.append({'entry':entry,'target':str(target),'exitCode':q.returncode,'rejectedBeforeWrite':True})
assert {str(p):sha(p) for p in protected}==before
(O/'RESULT.json').write_text(json.dumps({'status':'PASS','negativeProbes':len(rows),'allSourceHashesUnchanged':True,'rows':rows},indent=2)+'\n')
print('PASS',len(rows),'real output overlap rejections before any task writes')
