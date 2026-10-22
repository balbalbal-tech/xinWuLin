"""Reproduce the inert configured-body planner from exact source witnesses."""
import argparse, gzip, hashlib, json, os, shutil, subprocess, sys, time, zipfile
from pathlib import Path, PurePosixPath

def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def safe(base,relative):
    q=PurePosixPath(relative)
    if q.is_absolute() or '..' in q.parts:raise ValueError('unsafe relative input')
    return base/relative
def check(base,row):
    data=safe(base,row['path']).read_bytes()
    if len(data)!=row['bytes']or sha(data)!=row['sha256']or('gitBlob'in row and blob(data)!=row['gitBlob']):raise ValueError('input pin mismatch: '+row['path'])
    return data

ap=argparse.ArgumentParser(description=__doc__)
ap.add_argument('--dotnet',type=Path,required=True);ap.add_argument('--repo-root',type=Path,required=True)
ap.add_argument('--witness-root',type=Path,required=True);ap.add_argument('--work-dir',type=Path,required=True)
ap.add_argument('--trusted-manifest-sha256',required=True);ap.add_argument('--trusted-profile-id',required=True)
a=ap.parse_args();here=Path(__file__).resolve().parent;repo=a.repo_root.resolve();witness=a.witness_root.resolve();work=a.work_dir.resolve();dotnet=a.dotnet.resolve()
if work.exists()or any(work==p or p in work.parents for p in [here,repo,witness]):raise SystemExit('Use a fresh work directory outside all input roots.')
if not dotnet.is_file():raise SystemExit('Explicit dotnet executable not found.')
requirements=json.loads((here/'SOURCE_REQUIREMENTS.json').read_text())
pin=json.loads((here/'configuration/deployment-pin.json').read_text())
if (a.trusted_manifest_sha256,a.trusted_profile_id)!=(pin['manifestSha256'],pin['profileId']):raise SystemExit('Independently supplied deployment identity does not match the frozen entry.')
def verify():
    for row in requirements['seedBaseline']['files']+requirements['dependencyBaseline']['files']:check(repo,row)
    for row in requirements['selectedBodyProvenanceSources']:check(witness/('unity-source'if row['repo'].endswith('/jianxia2')else'xin-source'),row)
    return {str(f.relative_to(here)):sha(f.read_bytes())for f in here.rglob('*')if f.is_file()and'__pycache__'not in f.parts}
before=verify();work.mkdir(parents=True);package=work/'repo/tools/gs-fixed-npc-config-display';package.mkdir(parents=True)
for relative in before:
    dest=safe(package,relative);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(here/relative,dest)
for row in requirements['seedBaseline']['files']:
    dest=safe(work/'repo',row['path']);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(check(repo,row))
for row in requirements['dependencyBaseline']['files']:
    dest=safe(package/'dependencies',row['path']);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(check(repo,row))
for row in requirements['selectedBodyProvenanceSources']:
    family='unity-source'if row['repo'].endswith('/jianxia2')else'xin-source'
    dest=safe(package.parent/'fixed-npc-real-evidence'/family,row['path']);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(check(witness/family,row))
seed=work/'repo/tests/SourceFixedNpcSeeds/fixtures';manifest_bytes=(seed/'source-inputs.json').read_bytes();manifest=json.loads(manifest_bytes);expected={x['file']for x in manifest['pins']}
if len(manifest['pins'])!=42 or len(expected)!=41:raise ValueError('expected 42 pins with one identical-byte alias')
with zipfile.ZipFile(seed/'source-fixtures.zip')as z:
    names=z.namelist()
    if len(names)!=len(set(names))or set(names)!=expected or sum(x.file_size for x in z.infolist())>1048576 or z.testzip()is not None:raise ValueError('fixture archive membership/integrity')
    for name in names:
        if PurePosixPath(name).parts[0]!='fixtures':raise ValueError('unexpected fixture prefix')
        dest=safe(package,name);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(z.read(name))
(package/'fixtures/source-inputs.json').write_bytes(manifest_bytes)
for row in manifest['pins']:
    data=safe(package,row['file']).read_bytes()
    if row.get('gzip'):data=gzip.decompress(data)
    if len(data)!=row['bytes']or sha(data)!=row['sha256']or blob(data)!=row['gitBlob']:raise ValueError('fixture witness mismatch')
for name in ['logs','evidence']:(package/name).mkdir(exist_ok=True)
env={'PATH':str(dotnet.parent)+os.pathsep+os.defpath,'DOTNET_ROOT':str(dotnet.parent),'DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_NOLOGO':'1','DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_GENERATE_ASPNET_CERTIFICATE':'false','DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE':'true','MSBUILDDISABLENODEREUSE':'1','PYTHONDONTWRITEBYTECODE':'1'}
for key,name in {'HOME':'home','DOTNET_CLI_HOME':'cli','XDG_DATA_HOME':'data','XDG_CONFIG_HOME':'config','XDG_CACHE_HOME':'cache','XDG_STATE_HOME':'state','TMPDIR':'tmp','NUGET_PACKAGES':'nuget','NUGET_HTTP_CACHE_PATH':'nuget-http','NUGET_SCRATCH':'nuget-scratch'}.items():
    path=work/name;path.mkdir();env[key]=str(path)
steps=[]
def run(name,args,timeout=120):
    start=time.monotonic()
    with(work/(name+'.log')).open('wb')as out:result=subprocess.run([str(x)for x in args],cwd=package,env=env,stdout=out,stderr=subprocess.STDOUT,timeout=timeout)
    steps.append({'name':name,'exit':result.returncode,'seconds':time.monotonic()-start});(work/(name+'.exit')).write_text(str(result.returncode)+'\n')
    if result.returncode:raise RuntimeError('failed '+name)
status='FAIL';error=None
try:
    run('membership-before',[sys.executable,package/'verify-build-membership.py'])
    run('membership-adversaries-before',[sys.executable,package/'test-build-membership.py'])
    run('sdk-version',[dotnet,'--version'])
    common=['--configfile',package/'tests/NuGet.Config','--disable-build-servers','-m:1','-noAutoResponse','-p:EnableDefaultItems=false','-p:EnableDefaultCompileItems=false','-p:ImportDirectoryBuildProps=false','-p:ImportDirectoryBuildTargets=false','-p:ImportDirectoryPackagesProps=false','-p:UseSharedCompilation=false','-p:NuGetAudit=false','-p:EnableNETAnalyzers=true','-p:RunAnalyzersDuringBuild=true','-v:minimal']
    run('dependencies-build',[dotnet,'build',package/'build-projects/SourceSpawnCatalog/New.GsSourceSpawnCatalog.csproj',*common])
    dll_dir=package/'build-projects/SourceSpawnCatalog/bin/Debug/net8.0'
    libraries=[]
    for name in ['New.GsSourceSpawnCatalog.dll','Recovered.GsFiles.dll','Recovered.GsPak.dll']:
        data=(dll_dir/name).read_bytes();libraries.append({'name':name,'bytes':len(data),'sha256':sha(data)})
    (work/'actual-dependency-assemblies.json').write_text(json.dumps(libraries,indent=2)+'\n')
    run('tests-build',[dotnet,'build',package/'tests/FixedNpcDisplay.Tests.csproj',*common,'-p:BuildProjectReferences=false','-p:CatalogDllDir='+str(dll_dir)])
    run('managed-tests',[dotnet,package/'tests/bin/Debug/net8.0/FixedNpcDisplay.Tests.dll',package,a.trusted_manifest_sha256,a.trusted_profile_id],30)
    run('membership-after',[sys.executable,package/'verify-build-membership.py'])
    run('membership-adversaries-after',[sys.executable,package/'test-build-membership.py'])
    result=json.loads((package/'evidence/test-result.json').read_text());static=json.loads((package/'evidence/membership-test-result.json').read_text())
    if not(result['checks']==592 and result['rejections']==187 and result['blockedChecks']==55 and result['realReady']==0 and result['realBodyValidated']==1 and result['realBlocked']==37 and static['checks']==18):raise ValueError('unexpected acceptance boundary')
    status='PASS'
except Exception as exc:error=str(exc)
finally:
    unchanged=verify()==before
    if not unchanged:status='FAIL';error='input byte drift'
    (work/'RESULT.json').write_text(json.dumps({'status':status,'steps':steps,'error':error,'inputsUnchanged':unchanged,'runtimeAdmission':False,'originalGsExecuted':False,'guiTested':False},indent=2)+'\n')
if status!='PASS':raise SystemExit(1)
print('PASS configured fixed-NPC planner; 592 managed checks (187 rejection/55 blocker subsets); 18 membership checks; runtime ready 0')
