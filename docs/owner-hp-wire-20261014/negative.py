from pathlib import Path
import subprocess,os,json,hashlib
R=Path(__file__).resolve().parent;S=R/'source';D='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet'
client='client/Networking/MobileBootstrap/MobileBootstrapClient.cs';state='client/Networking/MobileBootstrap/MobileAttributeState.cs';presentation='client/Networking/MobileBootstrap/MobileBootstrapPresentation.cs'
guard='''                if (Phase != MobileBootstrapPhase.InMap || !attributes.Active ||
                    !ReferenceEquals(HeroAttributes, attributes) || !ReferenceEquals(Presentation.Hero, currentHero) ||
                    attributes.Scope.FacadeId != InstanceId || attributes.Scope.ConnectionGeneration != ConnectionGeneration ||
                    attributes.Scope.MapEpoch != ScopeEpoch || !ReferenceEquals(attributes.Scope.CreationIdentity, currentHero)) return;'''
mutations=[
 ('notify-before-write',state,'values[value.Index]=value.RawBits;\n                PropertyChanged?.Invoke(1000u+value.Index);','PropertyChanged?.Invoke(1000u+value.Index);\n                values[value.Index]=value.RawBits;','raw state written before1003'),
 ('retire-noop',state,'public void Retire() => Active=false;','public void Retire() { }','retired raw overlay unreadable'),
 ('callback-republishes-retired',client,guard,'                // MUTATION omits post-callback revalidation','callback disconnect cannot republish retired creation'),
 ('HUD-uses-initial-HP',presentation,'? checked((long)attributes.ReadRaw(3)) : hero.Hp;','? hero.Hp : hero.Hp;','presentation HP reads applied overlay'),
 ('HP-highbit-admitted',client,' || update.Values[0].RawBits > int.MaxValue','','strict HP85 admission rejects high-bit before writes'),
 ('profile-without-schema',client,'enableOwnerHpAdmission && (!requireGodotPresentation || enableOnePath || enableRepeatedPath)','enableOwnerHpAdmission && (enableOnePath || enableRepeatedPath)','HP fixture requires actual presentation schema')]
originals={p:(S/p).read_bytes() for _,p,_,_,_ in mutations};env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(R/'dotnet-home'),NUGET_PACKAGES=str(R/'nuget-packages'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',LD_LIBRARY_PATH='/tmp/jianxia-runtime-dependencies-20261014/native-build')
results=[]
try:
 for name,path,before,after,expected in mutations:
  for p,b in originals.items():(S/p).write_bytes(b)
  source=originals[path].decode();assert source.count(before)==1,(name,source.count(before));(S/path).write_text(source.replace(before,after))
  with (R/f'logs/negative-{name}-build.log').open('w') as f:
   build=subprocess.run([D,'build','source/tests/MobileAttributeAdmission/MobileAttributeAdmission.csproj','-c','Debug','--configfile','source/NuGet.Config','-m:1','-nr:false','-p:UseSharedCompilation=false'],cwd=R,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  assert build==0,(name,'build')
  dll=S/'tests/MobileAttributeAdmission/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'
  with (R/f'logs/negative-{name}-run.log').open('w') as f:
   run=subprocess.run([D,str(dll),str(S),'/tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak',str(R/f'results-negative-final-{name}')],cwd=R,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  log=(R/f'logs/negative-{name}-run.log').read_text();assert run!=0 and f'InvalidOperationException: {expected}' in log,(name,run,log[-1000:])
  results.append({'mutation':name,'path':path,'expectedFailure':expected,'buildExit':build,'runExit':run,'mutatedSourceSha256':hashlib.sha256((S/path).read_bytes()).hexdigest(),'testDllSha256':hashlib.sha256(dll.read_bytes()).hexdigest()})
  (R/'logs/negatives.json').write_text(json.dumps(results,indent=2)+'\n');print('KILLED',name,flush=True)
finally:
 for p,b in originals.items():(S/p).write_bytes(b)
print('restored original source after',len(results),'mutations')
