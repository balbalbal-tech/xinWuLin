#!/usr/bin/env python3
"""Check bad fixture files, executable inputs and semantic comparator rejection."""
import argparse,copy,fcntl,gzip,hashlib,importlib.util,json,os,pathlib,shutil,subprocess,sys
P=pathlib.Path(__file__).resolve().parent

def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def rows(p):
 with gzip.open(p,'rt') as f:return [json.loads(x) for x in f]
def packed(p,data):
 with gzip.open(p,'wt') as f:
  for x in data:f.write(json.dumps(x,separators=(',',':'))+'\n')
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--positive',required=True,type=pathlib.Path);ap.add_argument('--sdk',required=True,type=pathlib.Path);ap.add_argument('--out',required=True,type=pathlib.Path);ap.add_argument('--lock-root',required=True,type=pathlib.Path);a=ap.parse_args();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True);F=P/'oracle';S=a.sdk.resolve();positive=a.positive.resolve();report=[]
 def reject(name,args):
  r=subprocess.run(list(map(str,args)),text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,env=env);(O/(name+'.log')).write_text(r.stdout);assert r.returncode!=0,('BAD FIXTURE ACCEPTED',name);report.append({'name':name,'exit_code':r.returncode,'rejected':True})
 subprocess.run([sys.executable,str(F/'verify_oracle.py'),'--fixtures-only','--integrity-only'],check=True)
 env=dict(os.environ,DOTNET_ROOT=str(S),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_NOLOGO='1',MSBUILDDISABLENODEREUSE='1',PYTHONDONTWRITEBYTECODE='1')
 # Independent verifier checks the original frozen identity before any comparison.
 for name,filename,action in [('missing-input','source.inputs.jsonl.gz','missing'),('corrupt-input','source.inputs.jsonl.gz','corrupt'),('truncated-input','source.inputs.jsonl.gz','truncate'),('empty-input','source.inputs.jsonl.gz','empty'),('missing-expected','source.expected.jsonl.gz','missing'),('corrupt-expected','source.expected.jsonl.gz','corrupt')]:
  D=O/name;B=D/'oracle';shutil.copytree(F,B,dirs_exist_ok=True);p=B/filename
  for script in ['reproduce.py','DEPENDENCIES.json','SDK_REFERENCES.json']:shutil.copyfile(P/script,D/script)
  if action=='missing':p.unlink()
  elif action=='corrupt':b=bytearray(p.read_bytes());b[len(b)//2]^=1;p.write_bytes(b)
  elif action=='truncate':p.write_bytes(p.read_bytes()[:20])
  else:packed(p,[])
  reject('verify-'+name,[sys.executable,B/'verify_oracle.py','--fixtures-only','--integrity-only'])
  reject('standard-preflight-'+name,[sys.executable,D/'reproduce.py','--root',positive/'repository','--sdk',S,'--out',D/'standard-preflight','--lock-root',a.lock_root])
  assert not (D/'standard-preflight/repository').exists(),'bad own fixture reached build-tree materialization'
 # Only input data, never expected, is supplied to the real executable.
 fixture=rows(F/'source.inputs.jsonl.gz')[0];exe=positive/'repository/tests/GsCheckerAoi34Integration/bin/Release/net8.0/GsCheckerAoi34Integration.dll';assert exe.is_file()
 with (a.lock_root/'.sdk-owner.lock').open('a') as owner:
  fcntl.flock(owner,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode!=0
  for name,data in [('empty',[]),('duplicate',[fixture,fixture]),('expected-poison',[dict(fixture,expected={'forbidden':True})])]:
   p=O/(name+'.inputs.jsonl.gz');packed(p,data);reject('runner-'+name,[S/'dotnet',exe,p,O/(name+'.actual.jsonl.gz'),sha(p)])
  p=F/'source.inputs.jsonl.gz';reject('runner-wrong-hash',[S/'dotnet',exe,p,O/'wrong-hash.actual.jsonl.gz','0'*64]);reject('runner-missing',[S/'dotnet',exe,O/'absent.jsonl.gz',O/'missing.actual.jsonl.gz','0'*64])
  p=O/'truncated-hash-valid.inputs.jsonl.gz';p.write_bytes((F/'source.inputs.jsonl.gz').read_bytes()[:20]);reject('runner-truncated-hash-valid',[S/'dotnet',exe,p,O/'truncated.actual.jsonl.gz',sha(p)])
 # Comparator receives independently recorded positive actual; mutate only that output.
 spec=importlib.util.spec_from_file_location('compare',F/'verify_oracle.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
 originals=rows(positive/'source.actual.jsonl.gz');assert len(originals)>1
 altered=copy.deepcopy(originals);altered[0]['steps'][0]['after']['checkers'][altered[0]['steps'][0]['checker']]='00'
 typed=copy.deepcopy(originals);typed[0]['steps'][0]['index']=False
 extra=copy.deepcopy(originals);extra[0]['injected_extra']=1
 for name,rr in [('empty',[]),('missing-row',originals[:-1]),('extra-row',originals+[originals[0]]),('duplicate-row',[originals[0]]+originals),('reordered',[originals[1],originals[0]]+originals[2:]),('changed-state',altered),('wrong-type',typed),('extra-field',extra)]:
  p=O/('compare-'+name+'.jsonl.gz');packed(p,rr)
  try:v.compare(F/'source.expected.jsonl.gz',p)
  except (AssertionError,ValueError,EOFError,OSError) as ex:report.append({'name':'comparator-'+name,'rejected':True,'reason':str(ex)[:500]})
  else:raise AssertionError(('COMPARATOR ACCEPTED',name))
 report.append({'name':'comparator-missing-file','rejected':False})
 try:v.compare(F/'source.expected.jsonl.gz',O/'absent-actual.jsonl.gz')
 except FileNotFoundError:report[-1]['rejected']=True
 assert all(x['rejected'] for x in report)
 (O/'RESULT.json').write_text(json.dumps({'result':'PASS','checks':report},indent=2)+'\n');print('PASS',len(report),'fail-closed checks')
if __name__=='__main__':main()
