#!/usr/bin/env python3
from pathlib import Path
import argparse,gzip,json,hashlib,subprocess,fcntl,os
p=argparse.ArgumentParser();p.add_argument('--root',type=Path,required=True);p.add_argument('--sdk',type=Path,required=True);p.add_argument('--out',type=Path,required=True);p.add_argument('--fixtures',type=Path,required=True);a=p.parse_args();D=Path(__file__).resolve().parent;R=a.root.resolve();SDK=a.sdk.resolve();O=a.out.resolve();F=a.fixtures.resolve();N=O/'logs/failclosed';N.mkdir(exist_ok=True)
from fixture_transport import materialize_tree
SOURCE_D=D;D=materialize_tree(D,O/'transport-docs')
if F==SOURCE_D/'independent':F=D/'independent'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def write(name,rows):
 file=N/(name+'.inputs.jsonl.gz')
 with file.open('wb') as f,gzip.GzipFile(fileobj=f,mode='wb',mtime=0) as z:
  for r in rows:z.write((json.dumps(r,separators=(',',':'))+'\n').encode())
 return file
with gzip.open(F/'source.inputs.jsonl.gz','rt') as i:row=json.loads(next(i))
with gzip.open(F/'source.expected.jsonl.gz','rt') as i:expected=json.loads(next(i))
empty=write('empty',[]);duplicate=write('duplicate',[row,row]);valid=write('hash-mismatch',[row]);unknown=json.loads(json.dumps(row));unknown['steps'][0]['op']='not-a-known-operation';unknown=write('unknown-op',[unknown]);missing=N/'missing.inputs.jsonl.gz';assert not missing.exists()
cases=[('missing',missing,'0'*64),('hash-mismatch',valid,'0'*64),('empty',empty,sha(empty)),('duplicate',duplicate,sha(duplicate)),('unknown-op',unknown,sha(unknown))]
results=[];env=dict(os.environ,DOTNET_ROOT=str(SDK),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_NOLOGO='1')
with open(Path(os.environ.get('GS_SDK_LOCK_ROOT',str(R)))/'.sdk-owner.lock','a') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 assert subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode!=0
 for name,inp,hash in cases:
  out=N/(name+'.actual.jsonl.gz');cmd=[str(SDK/'dotnet'),str(O/'GsInplaceAttributeCallers.dll'),str(inp),str(out),hash];r=subprocess.run(cmd,env=env,capture_output=True,text=True)
  assert r.returncode!=0,f'negative unexpectedly succeeded {name}'
  (N/(name+'.log')).write_text(r.stdout+r.stderr)
  results.append({'name':name,'exitCode':r.returncode,'command':cmd,'firstError':r.stderr.splitlines()[0] if r.stderr else None,'inputSha256':sha(inp) if inp.exists() else None})
result={'result':'PASS','failClosedCases':len(results),'harnessSha256':sha(O/'GsInplaceAttributeCallers.dll'),'candidateSha256':sha(O/'GsInplaceCallers.Candidate.dll'),'cases':results};(N/'RESULTS.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
