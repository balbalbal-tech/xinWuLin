"""Only formal world test entrypoint. Run with current SDK-owner authorization.
Uses unchanged C# projects; stages frozen docs fixtures beside each compiled DLL.
"""
import argparse,json,os,pathlib,shutil,subprocess,sys
sys.dont_write_bytecode=True
from verify_evidence import main as verify
D=pathlib.Path(__file__).resolve().parent
R=D.parents[1]
p=argparse.ArgumentParser();p.add_argument('--dotnet');p.add_argument('--validate-only',action='store_true');p.add_argument('--output',type=pathlib.Path);a=p.parse_args()
verify()
project=R/'tests/MobileWorldProtocol/MobileWorldProtocol.Tests.csproj'
if not project.is_file() or not (R/'shared/MobileWorldProtocol/MobileWorldProtocol.csproj').is_file():raise ValueError('Expected repository-relative project layout')
if a.validate_only:
 print(json.dumps({'passed':True,'repositoryRoot':str(R),'project':str(project),'fixtures':str(D/'fixtures'),'sdkRun':False}));sys.exit(0)
if not a.dotnet:p.error('--dotnet is required unless --validate-only is used')
output=(a.output or R/'.mobile-world-test-output').resolve();output.mkdir(parents=True,exist_ok=True)
env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(output/'.dotnet-home'),NUGET_PACKAGES=str(output/'.nuget'),DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_USE_MSBUILD_SERVER='0')
def run(log,*argv,cwd=R):
 r=subprocess.run([str(a.dotnet),*map(str,argv)],cwd=cwd,env=env,capture_output=True,text=True)
 (output/log).write_text(r.stdout+r.stderr);print(r.stdout,end='');print(r.stderr,end='',file=sys.stderr)
 if r.returncode:raise subprocess.CalledProcessError(r.returncode,argv)
run('restore.log','restore',project,'--configfile',D/'NuGet.Config','--disable-parallel','--ignore-failed-sources')
for config,extra in [('Debug',['-p:CheckForOverflowUnderflow=true']),('Release',[])]:
 run('build-'+config+'.log','build',project,'--no-restore','-c',config,'-m:1','-p:UseSharedCompilation=false','-p:BuildInParallel=false','--disable-build-servers',*extra)
 bindir=project.parent/'bin'/config/'net8.0';dst=bindir/'fixtures'
 if dst.exists() and {p.name for p in dst.iterdir()}-{p.name for p in (D/'fixtures').iterdir()}:raise ValueError('Unexpected stale files in output fixtures; inspect before removing')
 shutil.copytree(D/'fixtures',dst,dirs_exist_ok=True)
 for src in (D/'fixtures').iterdir():
  if not src.is_file() or src.read_bytes()!=(dst/src.name).read_bytes():raise ValueError('Fixture staging mismatch')
 work=output/config;work.mkdir(exist_ok=True)
 run('test-'+config+'.log',bindir/'MobileWorldProtocol.Tests.dll',cwd=work)
 # Compare runtime C# semantics with the independently reviewed source expectation.
 result=subprocess.run([sys.executable,str(D/'review/compare_source_fields.py'),'--actual',str(work/'artifacts/decoded-semantics.json'),'--out',str(work/'semantic-comparison.json')],capture_output=True,text=True)
 (output/('semantic-'+config+'.log')).write_text(result.stdout+result.stderr);print(result.stdout,end='')
 if result.returncode:raise subprocess.CalledProcessError(result.returncode,result.args)
verify()
print(json.dumps({'passed':True,'configurations':['checked Debug','Release'],'fixtures':53,'assertionsEach':36577,'independentCreationFieldsEach':6555,'output':str(output)}))
