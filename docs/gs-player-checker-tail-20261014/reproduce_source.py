#!/usr/bin/env python3
"""Source-only regeneration in fresh output; production and original GS never run."""
from pathlib import Path
import argparse,hashlib,json,os,shutil,subprocess
P=Path(__file__).resolve().parent
import sys
sys.dont_write_bytecode = True
from output_safety import guard
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);a=ap.parse_args();R=a.root.resolve();O=guard(R,a.out,P);O.mkdir(parents=True,exist_ok=True);(O/"RESULT.json").write_text(json.dumps({"status":"RUNNING","entry":'reproduce_source.py'})+"\n");F=P/'independent'
assert P == R/"docs/gs-player-checker-tail-20261014", "formal script and source must share repository root"
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
env=dict(os.environ,PYTHONDONTWRITEBYTECODE='1')
subprocess.run(['python3',str(P/'verify_preflight.py'),'--root',str(R),'--output',str(O/'PREFLIGHT.json')],env=env,check=True)
shutil.copyfile(F/'build_oracle.py',O/'build_oracle.py')
subprocess.run(['python3',str(O/'build_oracle.py')],env=env,check=True)
s=(F/'build_composition_oracle.py').read_text();historical="OLD=pathlib.Path('/tmp/jianxia-restored-20261014/network-repo/docs/gs-checker-composition-20261013/oracle-root')";assert s.count(historical)==1
relocated=s.replace(historical,'OLD=pathlib.Path('+repr(str(R/'docs/gs-checker-composition-20261013/oracle-root'))+')')
(O/'build_composition_relocated.py').write_text(relocated)
subprocess.run(['python3',str(O/'build_composition_relocated.py')],env=env,check=True)
rows=[]
for n in ['INPUTS.json','EXPECTED.json','COMPOSITION_INPUTS.json','COMPOSITION_EXPECTED.json']:
 assert (O/n).read_bytes()==(F/n).read_bytes(),n;rows.append({'path':n,'sha256':sha(O/n),'byteIdentical':True})
(O/'RESULT.json').write_text(json.dumps({'status':'PASS','files':rows,'pathRelocationOnly':True,'originalBuilderSha256':sha(F/'build_composition_oracle.py'),'relocatedBuilderSha256':sha(O/'build_composition_relocated.py'),'newProductionExecuted':False,'originalGsExecutedOrEmulated':False},indent=2)+'\n')
print('PASS independent source-only regeneration; all four frozen input/expected files byte-identical')
