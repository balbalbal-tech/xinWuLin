#!/usr/bin/env python3
"""Recheck the frozen persistence package without overwriting earlier evidence."""
import argparse, datetime, hashlib, json, os, pathlib, subprocess, sys
HERE=pathlib.Path(__file__).resolve().parent
ROOT=HERE.parent
WORKSPACE=ROOT.parent
parser=argparse.ArgumentParser()
parser.add_argument('--policy', required=True, type=pathlib.Path)
POLICY=parser.parse_args().policy.resolve()
if hashlib.sha256(POLICY.read_bytes()).hexdigest() != '84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7': raise ValueError('Unexpected policy bytes')
DOTNET=os.environ.get('DOTNET','dotnet')
PRODUCTION=[p for folder in ('model','storage','authority','durability') for p in (ROOT/folder).glob('*') if p.suffix in ('.cs','.csproj')]
def pin(p):
 b=p.read_bytes()
 return dict(path=str(p.relative_to(ROOT)),bytes=len(b),sha256=hashlib.sha256(b).hexdigest(),gitBlob=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest())
before=[pin(p) for p in sorted(PRODUCTION)]
stamp=datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%dT%H%M%SZ')
output=HERE/'runs'/stamp
output.mkdir(parents=True,exist_ok=False)
env=os.environ|{'DOTNET_CLI_HOME':str(HERE/'build-home'),'DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_GENERATE_ASPNET_CERTIFICATE':'false'}
checks=[]
for name,project,dll,policy_needed in [('storage','storage-tests/StorageTests.csproj','StorageTests',True),('authority','authority/tests/QuestAuthority.Tests.csproj','QuestAuthority.Tests',True),('durability','durability/tests/QuestStoreDurability.Tests.csproj','QuestStoreDurability.Tests',False)]:
 with (output/(name+'-build.log')).open('w') as log:
  subprocess.run(['flock',str(ROOT/'build-artifacts/build.lock'),DOTNET,'build',str(ROOT/project),'--configfile',str(ROOT/'NuGet.Config'),'--nologo','-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],env=env,stdout=log,stderr=subprocess.STDOUT,check=True)
 args=[DOTNET,str(ROOT/'build-artifacts/bin'/dll/'Debug/net8.0'/(dll+'.dll'))]
 if policy_needed: args.append(str(POLICY))
 args.append(str(output/'fixtures'/name))
 with (output/(name+'-tests.json')).open('w') as log:
  run=subprocess.run(args,env=env,stdout=log,stderr=subprocess.STDOUT)
 result=json.loads((output/(name+'-tests.json')).read_text())
 checks.append(dict(name=name,exitCode=run.returncode,status=result.get('status', 'PASS' if result.get('failed') == 0 and run.returncode == 0 else 'FAIL'),passed=result.get('passed'),failed=result.get('failed')))
 if run.returncode: raise RuntimeError(name+' failed')
after=[pin(p) for p in sorted(PRODUCTION)]
receipt=dict(schemaVersion=1,status='PASS' if before==after else 'FAIL_SOURCE_CHANGED',runUtc=stamp,checks=checks,sourceUnchanged=before==after,sourcePins=after,policySha256=hashlib.sha256(POLICY.read_bytes()).hexdigest(),windowsNativeExecution='NOT_RUN',engineExecution='NOT_RUN',powerLossClaim=False)
(output/'receipt.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+'\n')
(HERE/'latest.json').write_text(json.dumps({'run':str(output.relative_to(ROOT)),'receiptSha256':hashlib.sha256((output/'receipt.json').read_bytes()).hexdigest()},indent=2)+'\n')
print(json.dumps(receipt,ensure_ascii=False,indent=2))
sys.exit(0 if receipt['status']=='PASS' else 1)
