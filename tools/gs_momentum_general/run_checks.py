#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];R=ROOT/'runtime/momentum-general-checks'
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--packages',required=True,type=Path);a=p.parse_args();R.mkdir(parents=True,exist_ok=True);env=dict(os.environ);dotnet=env['DOTNET'];logs=[]
 def run(cmd,name):
  x=subprocess.run([str(v) for v in cmd],cwd=ROOT,env=env,capture_output=True,text=True);out=(x.stdout+x.stderr).replace(str(ROOT),'<staging>');(R/(name+'.txt')).write_text(out);tail='\n'.join(out.rstrip().splitlines()[-6:]);print(name+f' exit {x.returncode}:\n'+tail,flush=True);logs.append(dict(check=name,exit=x.returncode,tail=tail))
  if x.returncode:raise ValueError(name)
 run([sys.executable,'-B','tools/gs_momentum_general/verify_elf.py','--elf',a.elf.resolve()],'static')
 run([sys.executable,'-B','tools/gs_momentum_general/test_static_contract.py','--elf',a.elf.resolve()],'static-negative')
 for config in ['Debug','Release']:
  for project,label,dll,args in [
   ('tests/GsFoundation.MomentumGeneral/GsFoundation.MomentumGeneral.Tests.csproj','new-general',f'runtime/gs-foundation/momentum-general/bin/tests/{config}/net8.0/GsFoundation.MomentumGeneral.Tests.dll',[a.packages.resolve()/'settings_s.pak',R/('original-'+config+'.json')]),
   ('tests/GsFoundation.IniMomentumGetters/GsFoundation.IniMomentumGetters.Tests.csproj','old-getters',f'runtime/gs-foundation/ini-momentum-getters/bin/tests/{config}/net8.0/GsFoundation.IniMomentumGetters.Tests.dll',[]),
   ('tests/GsFoundation.Configuration/Recovered.GsConfiguration.Tests.csproj','old-config',f'runtime/gs-foundation/config/bin/tests/{config}/net8.0/Recovered.GsConfiguration.Tests.dll',['tests/GsFoundation.Configuration/reference-vectors.json']),
   ('tests/GsFoundation.Files/Recovered.GsFiles.Tests.csproj','old-files',f'runtime/gs-foundation/files/bin/tests/{config}/net8.0/Recovered.GsFiles.Tests.dll',[a.packages.resolve(),R/('files-'+config+'.json')])]:
   run([dotnet,'build',project,'-c',config,'-m:1'],label+'-build-'+config);run([dotnet,dll,*args],label+'-'+config)
  if (R/('original-'+config+'.json')).read_bytes()!=(ROOT/'docs/gs-foundation/momentum-general/evidence/original-general-result.json').read_bytes():raise ValueError('real General result differs')
 (R/'results.json').write_text(json.dumps(logs,indent=2)+'\n');print('PASS: actual General result exactly reproduced; Debug/Release new and three unchanged managed suites')
if __name__=='__main__':main()
