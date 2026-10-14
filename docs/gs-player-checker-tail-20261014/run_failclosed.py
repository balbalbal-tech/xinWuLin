#!/usr/bin/env python3
"""Fault actual copied formal fixture paths, restore exact bytes, and verify rejection."""
from pathlib import Path
import argparse,copy,fcntl,hashlib,json,os,shutil,subprocess
P=Path(__file__).resolve().parent
import sys
sys.dont_write_bytecode = True
from output_safety import guard
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--lock-root',type=Path,required=True);ap.add_argument('--healthy-actual',type=Path,required=True);a=ap.parse_args()
R=a.root.resolve();S=a.sdk.resolve();O=guard(R,a.out,P,[S,a.healthy_actual]);O.mkdir(parents=True,exist_ok=True);(O/"RESULT.json").write_text(json.dumps({"status":"RUNNING","entry":'run_failclosed.py'})+"\n")
assert P==R/'docs/gs-player-checker-tail-20261014'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
V=O/'formal-repo';D=V/'docs/gs-player-checker-tail-20261014';shutil.copytree(P,D,dirs_exist_ok=True,ignore=shutil.ignore_patterns('__pycache__'))
for x in json.loads((P/'DEPENDENCIES.json').read_text())['files']:
 q=V/x['path'];q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(R/x['path'],q)
F=D/'independent';freeze=json.loads((F/'FREEZE.json').read_text());originalHash={p.name:sha(p) for p in F.iterdir() if p.is_file()};rows=[]
dll=R/'tests/GsPlayerCheckerTail/bin/Release/net8.0/GsPlayerCheckerTail.dll'
with (a.lock_root/'.sdk-owner.lock').open('a') as owner:
 fcntl.flock(owner,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode!=0
 env=dict(os.environ,DOTNET_ROOT=str(S),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',PYTHONDONTWRITEBYTECODE='1')
 def check(label,args,success=False):
  q=subprocess.run(list(map(str,args)),cwd=V,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(O/(label+'.log')).write_text(q.stdout)
  assert (q.returncode==0)==success,(label,q.stdout[-2000:]);rows.append({'label':label,'exitCode':q.returncode,'required':'PASS' if success else 'REJECT','command':list(map(str,args))})
 pre=['python3',D/'verify_preflight.py','--root',V]
 check('healthy-preflight',pre,True)
 for fault,filename,replacement in [('missing-input','INPUTS.json',None),('corrupt-input','INPUTS.json',b'{CORRUPTED'),('empty-input','INPUTS.json',b'{"schema":"player-checker-tail-v1","cases":[]}\n'),('missing-expected','EXPECTED.json',None),('truncated-expected','EXPECTED.json',b'{"schema":')]:
  p=F/filename;backup=p.with_suffix(p.suffix+'.held');p.rename(backup)
  try:
   if replacement is not None:p.write_bytes(replacement)
   check(fault+'-preflight',pre)
   if filename=='INPUTS.json':
    check(fault+'-harness',[S/'dotnet',dll,p,O/(fault+'.actual.json'),freeze['standaloneInputSha256']])
    if fault=='empty-input':check('empty-input-structural-harness',[S/'dotnet',dll,p,O/'empty-selfhash.actual.json',sha(p)])
   else:check(fault+'-comparator',['python3',D/'compare_exact.py',p,a.healthy_actual])
  finally:
   if p.exists():p.unlink()
   backup.rename(p)
   assert sha(p)==originalHash[filename]
 healthy=json.loads(a.healthy_actual.read_text())
 check('healthy-comparator',['python3',D/'compare_exact.py',F/'EXPECTED.json',a.healthy_actual],True)
 mutations={}
 x=copy.deepcopy(healthy);x['cases'].reverse();mutations['reordered-actual']=x
 x=copy.deepcopy(healthy);x['cases']=[];mutations['empty-actual']=x
 x=copy.deepcopy(healthy);x['cases'].append(copy.deepcopy(x['cases'][0]));mutations['duplicate-actual']=x
 x=copy.deepcopy(healthy);x['cases'].pop();mutations['missing-actual-row']=x
 x=copy.deepcopy(healthy);z=copy.deepcopy(x['cases'][0]);z['id']='EXTRA_CASE';x['cases'].append(z);mutations['extra-actual-row']=x
 x=copy.deepcopy(healthy);state=x['cases'][0]['visits'][0]['events'][0]['state'];state['checkerBytesHex']=('00' if state['checkerBytesHex'][:2]!='00' else 'ff')+state['checkerBytesHex'][2:];mutations['altered-event-checker-byte']=x
 for label,value in mutations.items():
  p=O/(label+'.json');p.write_text(json.dumps(value)+'\n');check(label,['python3',D/'compare_exact.py',F/'EXPECTED.json',p])
 for name,h in originalHash.items():assert sha(F/name)==h,name
 check('restored-preflight',pre,True)
 check('restored-harness',[S/'dotnet',dll,F/'INPUTS.json',O/'restored.actual.json',freeze['standaloneInputSha256']],True)
 check('restored-comparator',['python3',D/'compare_exact.py',F/'EXPECTED.json',O/'restored.actual.json'],True)
 (O/'RESULT.json').write_text(json.dumps({'status':'PASS','fixtureFaultKinds':5,'comparatorMutationKinds':6,'rejections':sum(x['required']=='REJECT' for x in rows),'allOriginalFixtureHashesRestored':True,'rows':rows},indent=2)+'\n')
 print('PASS fail-closed actual fixture faults, comparator changes, exact restoration and healthy rerun')
