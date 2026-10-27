#!/usr/bin/env python3
"""Rebuild frozen authority tests against Ordinal-inventory backend, without changing old reports."""
import datetime,hashlib,json,os,pathlib,subprocess,sys
here=pathlib.Path(__file__).resolve().parent;root=here.parent
policy=root.parent/'new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json'
dotnet=os.environ.get('DOTNET','dotnet')
paths=[root/'storage/FreshQuestStateStore.cs',root/'storage/QuestStoreContracts.cs',root/'storage/QuestStore.csproj',root/'durability/QuestStoreDurability.cs',root/'durability/QuestStoreDurability.csproj',root/'model/QuestModel.cs',root/'model/Quest1201FrozenModel.csproj',root/'authority/QuestAuthority.cs',root/'authority/QuestAuthority.csproj',root/'authority/tests/Program.cs',root/'authority/tests/FilesystemScenarios.cs',root/'authority/tests/QuestAuthority.Tests.csproj',policy,root/'authority/delivery-manifest.json',root/'authority/results/build.log',root/'authority/results/tests.json']
def pins():
 result=[]
 for p in paths:
  b=p.read_bytes();result.append({'path':str(p.relative_to(root.parent)), 'sha256':hashlib.sha256(b).hexdigest(),'gitBlob':hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest(),'bytes':len(b)})
 return result
before=pins();stamp=datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%dT%H%M%SZ')
env=os.environ|{'DOTNET_CLI_HOME':str(here/'build-artifacts/dotnet-home'),'DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_GENERATE_ASPNET_CERTIFICATE':'false'}
pathlib.Path(env['DOTNET_CLI_HOME']).mkdir(parents=True,exist_ok=True)
with (here/'build.log').open('w') as log:
 subprocess.run(['flock',str(root/'build-artifacts/build.lock'),dotnet,'build',str(root/'authority/tests/QuestAuthority.Tests.csproj'),'--configfile',str(root/'NuGet.Config'),'--nologo','-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],env=env,stdout=log,stderr=subprocess.STDOUT,check=True)
fixture=here/'filesystem-fixtures'/('run-'+stamp)
with (here/'tests.json').open('w') as log:
 run=subprocess.run([dotnet,str(root/'build-artifacts/bin/QuestAuthority.Tests/Debug/net8.0/QuestAuthority.Tests.dll'),str(policy),str(fixture)],env=env,stdout=log,stderr=subprocess.STDOUT)
after=pins();result=json.loads((here/'tests.json').read_text());unchanged=before==after
changed=[a['path'] for a,b in zip(before,after) if a!=b]
frozen_unchanged=not any('/authority/' in p for p in changed)
receipt={'schemaVersion':1,'runUtc':stamp,'reason':'Frozen authority 68 tests against backend-hardpinned store with UTF16 Ordinal inventory converter and shared durability helper','status':'PASS' if run.returncode==0 and unchanged else 'FAIL','sourceUnchangedDuringRun':unchanged,'frozenAuthorityReportsUnchanged':frozen_unchanged,'changedPathsDuringRun':changed,'sourcePinsBefore':before,'windowsNativeExecution':'NOT_RUN','engineExecution':'NOT_RUN','powerLossClaim':False,'fixtureDirectory':str(fixture),'sourcePins':after,'testResult':result,'buildLogSha256':hashlib.sha256((here/'build.log').read_bytes()).hexdigest(),'testLogSha256':hashlib.sha256((here/'tests.json').read_bytes()).hexdigest()}
(here/'receipt.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({'status':receipt['status'],'sourceUnchangedDuringRun':unchanged,'result':result},ensure_ascii=False,indent=2))
sys.exit(0 if receipt['status']=='PASS' else 1)
