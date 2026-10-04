#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
import prepare_history as h
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);p.add_argument('--elf',type=Path,required=True);p.add_argument('--packages',type=Path,required=True);a=p.parse_args();dest=a.output.resolve();h.prepare(dest);logs=[];dn=os.environ['DOTNET']
 def run(cmd,name,cwd):
  r=subprocess.run([str(x) for x in cmd],cwd=cwd,text=True,capture_output=True);out=(r.stdout+r.stderr).replace(str(ROOT),'<staging>');(dest/(name+'.txt')).write_text(out);tail='\n'.join(out.rstrip().splitlines()[-6:]);print(name+f' exit{r.returncode}:\n'+tail,flush=True);logs.append(dict(check=name,exit=r.returncode,tail=tail))
  if r.returncode:raise ValueError(name)
 s=dest/'specified';run([sys.executable,'-B','tools/gs_momentum_specified/run_checks.py','--elf',a.elf.resolve(),'--packages',a.packages.resolve()],'historical-specified-seven-suites',s)
 general=s/'runtime/general-history';run([sys.executable,'-B','tools/gs_momentum_specified/prepare_historical_general.py','--output',general],'strict-general-32-files',s)
 for config in ['Debug','Release']:
  for cwd,proj,dll,args,name in [
   (dest/'config','tests/GsFoundation.Configuration/Recovered.GsConfiguration.Tests.csproj',f'runtime/gs-foundation/config/bin/tests/{config}/net8.0/Recovered.GsConfiguration.Tests.dll',['tests/GsFoundation.Configuration/reference-vectors.json'],'original-config'),
   (general,'tests/GsFoundation.MomentumGeneral/GsFoundation.MomentumGeneral.Tests.csproj',f'runtime/gs-foundation/momentum-general/bin/tests/{config}/net8.0/GsFoundation.MomentumGeneral.Tests.dll',[a.packages.resolve()/'settings_s.pak',dest/('old-general-'+config+'.json')],'historical-general')]:
   run([dn,'build',proj,'-c',config,'-m:1'],name+'-build-'+config,cwd);run([dn,dll,*args],name+'-'+config,cwd)
 run(['sha256sum','-c','docs/gs-foundation/config-dotnet/FROZEN.sha256'],'strict-original-config',dest/'config')
 (dest/'results.json').write_text(json.dumps(logs,indent=2)+'\n');print('PASS:strict historical manifests and original assertion suites, separate from current source')
if __name__=='__main__':main()
