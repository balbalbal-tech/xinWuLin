"""Run the small, pinned production-source gate without copying original tables."""
from pathlib import Path
import argparse, hashlib, json, os, shutil, subprocess, sys, time

def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

ap=argparse.ArgumentParser(description=__doc__)
ap.add_argument('--dotnet', required=True)
ap.add_argument('--repo-root', type=Path, required=True)
ap.add_argument('--work-dir', type=Path, required=True)
a=ap.parse_args()
here=Path(__file__).resolve().parent
repo=a.repo_root.resolve(); work=a.work_dir.resolve(); dotnet=Path(a.dotnet).resolve()
if work.exists() or work==here or work==repo or here in work.parents or repo in work.parents:
    raise SystemExit('Use a new output directory outside both source roots; existing evidence is never replaced.')
if not dotnet.is_file(): raise SystemExit('Explicit dotnet executable was not found.')
pins=json.loads((here/'SOURCE_PINS.json').read_text())

def verify():
    for base, rows in [(here,pins['candidateInputs']),(repo,pins['productionFiles']+pins['resourceFiles'])]:
        for f in rows:
            b=(base/f['path']).read_bytes()
            if len(b)!=f['bytes'] or hashlib.sha256(b).hexdigest()!=f['sha256']:
                raise SystemExit('Pinned input mismatch: '+f['path'])
    return {str(p.relative_to(here)):digest(p) for p in here.rglob('*') if p.is_file() and '__pycache__' not in p.parts}

before=verify(); work.mkdir(parents=True)
copy=work/'source'; copy.mkdir()
for name in before:
    target=copy/name; target.parent.mkdir(parents=True,exist_ok=True); shutil.copyfile(here/name,target)
env={'PATH':str(dotnet.parent)+os.pathsep+os.defpath,'DOTNET_ROOT':str(dotnet.parent),
     'DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_NOLOGO':'1','DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1',
     'DOTNET_GENERATE_ASPNET_CERTIFICATE':'false','DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE':'true',
     'DOTNET_CLI_UI_LANGUAGE':'en-US','MSBUILDDISABLENODEREUSE':'1','PYTHONDONTWRITEBYTECODE':'1'}
for key,folder in {'HOME':'home','USERPROFILE':'home','DOTNET_CLI_HOME':'cli','XDG_DATA_HOME':'data',
                   'XDG_CONFIG_HOME':'config','XDG_CACHE_HOME':'cache','XDG_STATE_HOME':'state',
                   'TMPDIR':'tmp','TEMP':'tmp','TMP':'tmp','NUGET_PACKAGES':'nuget',
                   'NUGET_HTTP_CACHE_PATH':'nuget-http','NUGET_SCRATCH':'nuget-scratch'}.items():
    path=work/folder; path.mkdir(exist_ok=True); env[key]=str(path)
for key in ['SystemRoot','WINDIR']:
    if key in os.environ: env[key]=os.environ[key]
steps={}
def run(name,args,timeout=90):
    started=time.monotonic()
    with (work/(name+'.log')).open('wb') as stream:
        result=subprocess.run([str(x) for x in args],cwd=copy,env=env,stdout=stream,stderr=subprocess.STDOUT,timeout=timeout)
    steps[name]={'exit':result.returncode,'seconds':time.monotonic()-started}
    (work/(name+'.exit')).write_text(str(result.returncode)+'\n')
    if result.returncode: raise SystemExit(result.returncode)

online=repo/'server-business/Online'; resources=online/'CombatTestItems/Resources'
policy=next(f for f in pins['productionFiles'] if f['path'].endswith('/CombatTestItemPolicy.cs'))
generated=work/'generated/PolicyConstants.g.cs'
run('extract',[sys.executable,copy/'tests/extract-policy-constants.py',repo/policy['path'],generated,policy['sha256']])
run('bridge-tests',[sys.executable,copy/'tests/test-extractor.py',copy/'tests/extract-policy-constants.py',repo/policy['path'],work/'bridge-fixtures'])
run('version',[dotnet,'--version'])
run('build',[dotnet,'build',copy/'tests/FullItemCatalogProbe.csproj','-c','Release','--artifacts-path',work/'artifacts',
             '--configfile',copy/'tests/NuGet.Config','--disable-build-servers','-m:1','-p:OnlineRoot='+str(online),
             '-p:GeneratedPolicyConstants='+str(generated),'-p:UseSharedCompilation=false','-p:NuGetAudit=false',
             '-p:EnableNETAnalyzers=true','-p:RunAnalyzersDuringBuild=true','-v:minimal'])
dll=work/'artifacts/bin/FullItemCatalogProbe/release/FullItemCatalogProbe.dll'
run('tests',[dotnet,dll,copy,resources],30)
after=verify()
if after!=before: raise SystemExit('Candidate source changed during execution.')
for name,value in before.items():
    if digest(copy/name)!=value: raise SystemExit('Executed copy changed: '+name)
result={'sdkVersion':(work/'version.log').read_text().strip(),'dotnetSha256':digest(dotnet),'steps':steps,
        'candidateInputs':before,'productionAndResourcePins':pins['productionFiles']+pins['resourceFiles'],
        'generatedPolicyConstantsSha256':digest(generated),'dllSha256':digest(dll),'pdbSha256':digest(dll.with_suffix('.pdb')),
        'inputsUnchanged':True,'fullHostBuild':False,'policyGameplayTested':False,'runtimeActivation':False}
(work/'RESULT.json').write_text(json.dumps(result,indent=2)+'\n')
print('PASS: pinned source regression gate; inspect build/tests/bridge-tests logs for counts and boundaries.')
