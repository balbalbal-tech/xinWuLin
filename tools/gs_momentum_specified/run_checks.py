#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];R=ROOT/'runtime/momentum-specified-checks'
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--packages',required=True,type=Path);p.add_argument('--configuration',choices=['Debug','Release','both'],default='both');a=p.parse_args();R.mkdir(parents=True,exist_ok=True);logs=[];dotnet=os.environ['DOTNET']
 def run(cmd,name):
  x=subprocess.run([str(v) for v in cmd],cwd=ROOT,capture_output=True,text=True);out=(x.stdout+x.stderr).replace(str(ROOT),'<staging>');(R/(name+'.txt')).write_text(out);tail='\n'.join(out.rstrip().splitlines()[-6:]);print(name+f' exit {x.returncode}:\n'+tail,flush=True);logs.append(dict(check=name,exit=x.returncode,tail=tail))
  if x.returncode:raise ValueError(name)
 run([sys.executable,'-B','tools/gs_momentum_specified/verify_elf.py','--elf',a.elf.resolve()],'static')
 run([sys.executable,'-B','tools/gs_momentum_specified/test_static_contract.py','--elf',a.elf.resolve()],'static-negatives')
 for config in ['Debug','Release'] if a.configuration=='both' else [a.configuration]:
  for project,label,dll,args in [
   ('GsFoundation.MomentumSpecified/GsFoundation.MomentumSpecified.Tests.csproj','specified',f'momentum-specified/bin/tests/{config}/net8.0/GsFoundation.MomentumSpecified.Tests.dll',[a.packages.resolve()/'settings_s.pak',R/('original-'+config+'.json')]),
   ('GsFoundation.MomentumGeneral/GsFoundation.MomentumGeneral.Tests.csproj','general',f'momentum-general/bin/tests/{config}/net8.0/GsFoundation.MomentumGeneral.Tests.dll',[a.packages.resolve()/'settings_s.pak',R/('general-'+config+'.json')]),
   ('GsFoundation.IniMomentumGetters/GsFoundation.IniMomentumGetters.Tests.csproj','getters',f'ini-momentum-getters/bin/tests/{config}/net8.0/GsFoundation.IniMomentumGetters.Tests.dll',[]),
   ('GsFoundation.Configuration/Recovered.GsConfiguration.Tests.csproj','configuration',f'config/bin/tests/{config}/net8.0/Recovered.GsConfiguration.Tests.dll',['tests/GsFoundation.Configuration/reference-vectors.json']),
   ('GsFoundation.Files/Recovered.GsFiles.Tests.csproj','files',f'files/bin/tests/{config}/net8.0/Recovered.GsFiles.Tests.dll',[a.packages.resolve(),R/('files-'+config+'.json')]),
   ('GsFoundation.IdentityRegistry/GsFoundation.IdentityRegistry.Tests.csproj','registry',f'identity-registry/bin/tests/{config}/net8.0/GsFoundation.IdentityRegistry.Tests.dll',[]),
   ('GsFoundation.IdentityRegistryNodes/GsFoundation.IdentityRegistryNodes.Tests.csproj','registry-nodes',f'identity-registry-nodes/bin/tests/{config}/net8.0/GsFoundation.IdentityRegistryNodes.Tests.dll',[])]:
   run([dotnet,'build','tests/'+project,'-c',config,'-m:1'],label+'-build-'+config);run([dotnet,'runtime/gs-foundation/'+dll,*args],label+'-'+config)
  if (R/('original-'+config+'.json')).read_bytes()!=(ROOT/'docs/gs-foundation/momentum-specified/evidence/original-result.json').read_bytes():raise ValueError('actual original loop result differs')
  if (R/('general-'+config+'.json')).read_bytes()!=(ROOT/'docs/gs-foundation/momentum-general/evidence/original-general-result.json').read_bytes():raise ValueError('old General result differs')
 (R/'results.json').write_text(json.dumps(logs,indent=2)+'\n');print('PASS: real16 rules/464 bindings exact JSON and six unchanged suites')
if __name__=='__main__':main()
