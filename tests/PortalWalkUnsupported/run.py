"""Build separate before/after portal-control tests against an explicit facade double."""
import argparse, hashlib, json, os, shutil, subprocess, time
from pathlib import Path
ap=argparse.ArgumentParser(description=__doc__)
ap.add_argument('--dotnet',type=Path,required=True);ap.add_argument('--baseline-root',type=Path,required=True);ap.add_argument('--work-dir',type=Path,required=True)
a=ap.parse_args();here=Path(__file__).resolve().parent;repo=here.parents[1];base=a.baseline_root.resolve();work=a.work_dir.resolve();dotnet=a.dotnet.resolve()
relative='client/Networking/MobileBootstrap/MobilePortalWalkControl.cs'
hashes={'baseline':'67863b8c43ae62911781ddf11ef950dfe03440c5d9f60b3e0486aa2e81d09b04','candidate':'86d84a98d00699cdd730301ba253d484c0b4f97b49dab435558f6bc805776130'}
def sha(b):return hashlib.sha256(b).hexdigest()
inputs=[here/x for x in ['Program.cs','FacadeTestDouble.cs','NuGet.Config','PortalUnsupported.csproj','run.py','VALIDATION.md']]+[repo/relative,base/relative]
def inventory():return {str(p):{'bytes':p.stat().st_size,'sha256':sha(p.read_bytes())}for p in inputs}
before=inventory()
for label,source in [('baseline',base/relative),('candidate',repo/relative)]:
    if sha(source.read_bytes())!=hashes[label]:raise SystemExit('Wrong '+label+' production identity; do not silently substitute another source.')
if work.exists()or any(work==p or p in work.parents for p in [repo,base]):raise SystemExit('Use a fresh work directory outside both input checkouts.')
if not dotnet.is_file():raise SystemExit('Explicit dotnet executable not found.')
work.mkdir(parents=True);(work/'inputs-before.json').write_text(json.dumps(before,indent=2)+'\n')
env={'PATH':str(dotnet.parent)+os.pathsep+os.defpath,'DOTNET_ROOT':str(dotnet.parent),'DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_NOLOGO':'1','DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_GENERATE_ASPNET_CERTIFICATE':'false','MSBUILDDISABLENODEREUSE':'1','PYTHONDONTWRITEBYTECODE':'1'}
for key,name in {'HOME':'home','DOTNET_CLI_HOME':'cli','XDG_DATA_HOME':'data','XDG_CONFIG_HOME':'config','XDG_CACHE_HOME':'cache','XDG_STATE_HOME':'state','TMPDIR':'tmp','NUGET_PACKAGES':'nuget','NUGET_HTTP_CACHE_PATH':'nuget-http','NUGET_SCRATCH':'nuget-scratch'}.items():
    p=work/name;p.mkdir();env[key]=str(p)
steps=[];status='FAIL';error=None
def run(label,args,cwd):
    start=time.monotonic()
    with(work/(label+'.log')).open('wb')as output:r=subprocess.run([str(x)for x in args],cwd=cwd,env=env,stdout=output,stderr=subprocess.STDOUT,timeout=180)
    steps.append({'name':label,'exit':r.returncode,'seconds':time.monotonic()-start});(work/(label+'.exit')).write_text(str(r.returncode)+'\n')
    if r.returncode:raise RuntimeError(label+' failed')
try:
    run('sdk-version',[dotnet,'--version'],work)
    for label,source in [('baseline',base/relative),('candidate',repo/relative)]:
        isolated=work/label;test=isolated/'tests/PortalWalkUnsupported';test.mkdir(parents=True);dest=isolated/relative;dest.parent.mkdir(parents=True);shutil.copyfile(source,dest)
        for name in ['Program.cs','FacadeTestDouble.cs','NuGet.Config','PortalUnsupported.csproj']:shutil.copyfile(here/name,test/name)
        args=[dotnet,'build',test/'PortalUnsupported.csproj','--configfile',test/'NuGet.Config','--disable-build-servers','-m:1','-p:UseSharedCompilation=false','-p:NuGetAudit=false','-p:EnableNETAnalyzers=true','-p:RunAnalyzersDuringBuild=true','-p:TreatWarningsAsErrors=true','-v:minimal']
        if label=='baseline':args+=['-p:DefineConstants=BASELINE']
        run(label+'-build',args,test)
        log=(work/(label+'-build.log')).read_text()
        if '0 Warning(s)'not in log or'0 Error(s)'not in log:raise ValueError('Build summary did not establish 0W0E')
        run(label+'-tests',[dotnet,test/'bin/Debug/net8.0/PortalUnsupported.dll'],test)
        expected=4 if label=='baseline'else 31
        if 'PASS '+str(expected)+' production-linked portal control checks'not in(work/(label+'-tests.log')).read_text():raise ValueError('Unexpected assertion count')
        for name in ['Program.cs','FacadeTestDouble.cs','NuGet.Config','PortalUnsupported.csproj']:
            if (test/name).read_bytes()!=(here/name).read_bytes():raise ValueError('Test input changed')
        if dest.read_bytes()!=source.read_bytes():raise ValueError('Production input changed')
    status='PASS'
except Exception as exc:error=str(exc)
finally:
    after=inventory();unchanged=after==before;(work/'inputs-after.json').write_text(json.dumps(after,indent=2)+'\n')
    if not unchanged:status='FAIL';error='Original inputs changed'
    (work/'RESULT.json').write_text(json.dumps({'status':status,'steps':steps,'error':error,'inputsUnchanged':unchanged,'baselineReproductionChecks':4,'candidateChecks':31,'facadeDouble':True,'nativeGuiOrProtocolTested':False,'capabilityEnabled':False},indent=2)+'\n')
if status!='PASS':raise SystemExit(1)
print('PASS baseline 4 / candidate 31; explicit facade double, not a live GUI/protocol test')
