"""Reproduce the inert fixed-NPC display planner against pinned parent sources."""
from pathlib import Path, PurePosixPath
import argparse, gzip, hashlib, json, os, shutil, subprocess, sys, time, zipfile

def sha(b): return hashlib.sha256(b).hexdigest()
def blob(b): return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
ap=argparse.ArgumentParser(description=__doc__)
ap.add_argument('--dotnet',required=True); ap.add_argument('--repo-root',type=Path,required=True)
ap.add_argument('--work-dir',type=Path,required=True); a=ap.parse_args()
here=Path(__file__).resolve().parent; repo=a.repo_root.resolve(); work=a.work_dir.resolve(); dotnet=Path(a.dotnet).resolve()
if work.exists() or work==here or work==repo or here in work.parents or repo in work.parents:
    raise SystemExit('Use a new output directory outside the candidate and repository roots.')
if not dotnet.is_file(): raise SystemExit('Explicit dotnet executable not found.')
pins=json.loads((here/'SOURCE_PINS.json').read_text())
def verify():
    for base,rows in [(here,pins['candidateInputs']),(repo,pins['seedFiles']+pins['dependencyFiles'])]:
        for f in rows:
            b=(base/f['path']).read_bytes()
            if len(b)!=f['bytes'] or sha(b)!=f['sha256'] or ('gitBlob' in f and blob(b)!=f['gitBlob']):
                raise SystemExit('Pinned source mismatch: '+f['path'])
    return {str(p.relative_to(here)):sha(p.read_bytes()) for p in here.rglob('*') if p.is_file() and '__pycache__' not in p.parts}
before=verify(); work.mkdir(parents=True); copy=work/'source'; copy.mkdir()
for name in before:
    out=copy/name; out.parent.mkdir(parents=True,exist_ok=True); shutil.copyfile(here/name,out)
evidence=copy/'evidence'; evidence.mkdir()
manifest_bytes=(repo/pins['fixtures']['manifestPath']).read_bytes(); manifest=json.loads(manifest_bytes)
expected={x['file']for x in manifest['pins']}
if len(expected)!=41 or len(manifest['pins'])!=42: raise SystemExit('Unexpected fixture witness set.')
with zipfile.ZipFile(repo/pins['fixtures']['archivePath']) as z:
    names=z.namelist()
    if len(names)!=len(set(names)) or set(names)!=expected or sum(x.file_size for x in z.infolist())>1024*1024 or z.testzip() is not None:
        raise SystemExit('Fixture archive membership or integrity mismatch.')
    for name in names:
        q=PurePosixPath(name)
        if q.is_absolute() or '..' in q.parts or q.parts[0]!='fixtures': raise SystemExit('Unsafe fixture member.')
        out=copy/q; out.parent.mkdir(parents=True,exist_ok=True); out.write_bytes(z.read(name))
(copy/'fixtures/source-inputs.json').write_bytes(manifest_bytes)
witnesses=[]
for row in manifest['pins']:
    b=(copy/row['file']).read_bytes()
    if row.get('gzip'): b=gzip.decompress(b)
    if len(b)!=row['bytes'] or sha(b)!=row['sha256'] or blob(b)!=row['gitBlob']: raise SystemExit('Fixture witness mismatch.')
    witnesses.append({'sourcePath':row['path'],'file':row['file'],'bytes':len(b),'sha256':sha(b),'gitBlob':blob(b),'gzip':row.get('gzip',False)})
seed=[{**f,'path':str(repo/f['path'])} for f in pins['seedFiles']]
(evidence/'source-recovery.json').write_text(json.dumps({'checkpoint':pins['parentCommit'],'restoredCheckpointFiles':seed,'witnesses':witnesses},indent=2)+'\n')
dependencies=[]
for f in pins['dependencyFiles']:
    out=copy/'dependencies'/f['path']; out.parent.mkdir(parents=True,exist_ok=True); shutil.copyfile(repo/f['path'],out)
    dependencies.append({**f,'originalPath':str(repo/f['path']),'copyPath':str(out)})
(evidence/'dependency-sources.json').write_text(json.dumps({'sourceCommit':pins['dependencyObservedCommit'],'sourceFiles':dependencies},indent=2)+'\n')
env={'PATH':str(dotnet.parent)+os.pathsep+os.defpath,'DOTNET_ROOT':str(dotnet.parent),'DOTNET_CLI_TELEMETRY_OPTOUT':'1',
     'DOTNET_NOLOGO':'1','DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_GENERATE_ASPNET_CERTIFICATE':'false',
     'DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE':'true','DOTNET_CLI_UI_LANGUAGE':'en-US',
     'MSBUILDDISABLENODEREUSE':'1','PYTHONDONTWRITEBYTECODE':'1'}
for key,folder in {'HOME':'home','USERPROFILE':'home','DOTNET_CLI_HOME':'cli','XDG_DATA_HOME':'data','XDG_CONFIG_HOME':'config',
                   'XDG_CACHE_HOME':'cache','XDG_STATE_HOME':'state','TMPDIR':'tmp','TEMP':'tmp','TMP':'tmp',
                   'NUGET_PACKAGES':'nuget','NUGET_HTTP_CACHE_PATH':'nuget-http','NUGET_SCRATCH':'nuget-scratch'}.items():
    out=work/folder; out.mkdir(exist_ok=True); env[key]=str(out)
for key in ['SystemRoot','WINDIR']:
    if key in os.environ: env[key]=os.environ[key]
steps={}
def run(name,args,timeout=120):
    started=time.monotonic()
    with (work/(name+'.log')).open('wb')as stream:
        r=subprocess.run([str(x)for x in args],cwd=copy,env=env,stdout=stream,stderr=subprocess.STDOUT,timeout=timeout)
    steps[name]={'exit':r.returncode,'seconds':time.monotonic()-started}; (work/(name+'.exit')).write_text(str(r.returncode)+'\n')
    if r.returncode: raise SystemExit(r.returncode)
run('static-before',[sys.executable,copy/'verify-static.py'])
run('version',[dotnet,'--version'])
run('build',[dotnet,'build',copy/'tests/FixedNpcDisplay.Tests.csproj','-c','Release','--artifacts-path',work/'artifacts',
             '--configfile',copy/'tests/NuGet.Config','--disable-build-servers','-m:1','-p:RepositoryRoot='+str(repo),
             '-p:UseSharedCompilation=false','-p:NuGetAudit=false','-p:EnableNETAnalyzers=true','-p:RunAnalyzersDuringBuild=true','-v:minimal'])
binary=work/'artifacts/bin/FixedNpcDisplay.Tests/release/FixedNpcDisplay.Tests.dll'
run('tests',[dotnet,binary,copy],30)
run('static-after',[sys.executable,copy/'verify-static.py'])
after=verify()
if after!=before: raise SystemExit('Candidate source changed during execution.')
for name,value in before.items():
    if sha((copy/name).read_bytes())!=value: raise SystemExit('Executed source copy changed: '+name)
assemblies=[{'name':p.name,'sha256':sha(p.read_bytes())}for p in sorted(binary.parent.glob('*.dll'))]
result={'sdkVersion':(work/'version.log').read_text().strip(),'dotnetSha256':sha(dotnet.read_bytes()),'steps':steps,
        'candidateInputs':before,'parentInputs':pins['seedFiles']+pins['dependencyFiles'],'inputsUnchanged':True,'assemblies':assemblies,
        'managedResult':json.loads((evidence/'test-result.json').read_text()),'staticResult':json.loads((evidence/'static-result.json').read_text()),
        'fullProductBuild':False,'runtimeWorldActivation':False,'realModelOrGuiTest':False}
(work/'RESULT.json').write_text(json.dumps(result,indent=2)+'\n')
print('PASS isolated fixed-NPC planner reproduction; real instances remain blocked and synthetic results grant no runtime permission.')
