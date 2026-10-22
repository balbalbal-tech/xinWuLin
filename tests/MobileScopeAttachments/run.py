"""Run the small attachment regression without modifying either source checkout."""
from pathlib import Path
import argparse,hashlib,json,os,shutil,subprocess,sys,time
p=argparse.ArgumentParser()
p.add_argument('--dotnet',required=True,type=Path)
p.add_argument('--project-root',required=True,type=Path)
p.add_argument('--baseline-root',required=True,type=Path)
p.add_argument('--work-dir',required=True,type=Path)
a=p.parse_args();source=a.project_root.resolve();baseline=a.baseline_root.resolve();work=a.work_dir.resolve();sdk=a.dotnet.resolve()
work.mkdir(parents=True,exist_ok=False);test=work/'tests';test.mkdir()
inputs=[]
for f in Path(__file__).resolve().parent.iterdir():
    if f.suffix in ('.cs','.csproj') or f.name in ('NuGet.Config','extract-production-methods.py'):
        shutil.copyfile(f,test/f.name);inputs.append({'name':f.name,'sha256':hashlib.sha256(f.read_bytes()).hexdigest()})
subprocess.run([sys.executable,str(test/'extract-production-methods.py'),'--source-root',str(source),'--baseline-root',str(baseline),'--output-root',str(work)],check=True)
env=dict(os.environ)
for key,leaf in {'HOME':'home','XDG_DATA_HOME':'data','XDG_CONFIG_HOME':'config','XDG_CACHE_HOME':'cache','XDG_STATE_HOME':'state','DOTNET_CLI_HOME':'cli','NUGET_HTTP_CACHE_PATH':'nuget-http','NUGET_PACKAGES':'nuget','NUGET_SCRATCH':'nuget-scratch'}.items():
    path=work/leaf;path.mkdir();env[key]=str(path)
env.update(DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_GENERATE_ASPNET_CERTIFICATE='false',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1')
for key in ('DOTNET_GCHeapHardLimit','COMPlus_GCHeapHardLimit'):env.pop(key,None)
version=subprocess.run([str(sdk),'--version'],env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,check=True).stdout.strip()
start=time.monotonic();cmd=[str(sdk),'build',str(test/'ScopeAttachments.csproj'),'--configfile',str(test/'NuGet.Config'),'-p:CandidateRoot='+str(source),'-p:BaselineRoot='+str(baseline),'-v:minimal']
build=subprocess.run(cmd,env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True);(work/'build.log').write_text(build.stdout);print(build.stdout)
result={'sdkVersion':version,'buildExit':build.returncode,'buildSeconds':time.monotonic()-start,'inputs':inputs,'fullClientBuild':False,'nativeGodotRun':False}
code=build.returncode
if code==0:
    run=subprocess.run([str(sdk),str(test/'bin/Debug/net8.0/ScopeAttachments.dll')],env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True);(work/'tests.log').write_text(run.stdout);print(run.stdout);result['testExit']=code=run.returncode
(work/'RESULT.json').write_text(json.dumps(result,indent=2)+'\n');sys.exit(code)
