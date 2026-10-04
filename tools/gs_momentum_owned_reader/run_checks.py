#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--packages',required=True,type=Path);p.add_argument('--loose-npcs',required=True,type=Path);p.add_argument('--configuration',choices=['Debug','Release','both'],default='both');p.add_argument('--new-only',action='store_true');a=p.parse_args();d=ROOT/'runtime/owned-reader-checks';d.mkdir(parents=True,exist_ok=True);logs=[];dn=os.environ['DOTNET']
 def run(cmd,name):
  r=subprocess.run([str(x) for x in cmd],cwd=ROOT,text=True,capture_output=True);out=(r.stdout+r.stderr).replace(str(ROOT),'<staging>');(d/(name+'.txt')).write_text(out);tail='\n'.join(out.rstrip().splitlines()[-6:]);print(name+f' exit{r.returncode}:\n'+tail,flush=True);logs.append(dict(name=name,exit=r.returncode,tail=tail))
  if r.returncode:raise ValueError(name)
 run([sys.executable,'-B','tools/gs_momentum_owned_reader/verify_elf.py','--elf',a.elf.resolve()],'static')
 run([sys.executable,'-B','tools/gs_momentum_owned_reader/test_static_contract.py','--elf',a.elf.resolve()],'static-negative')
 for cfg in ['Debug','Release'] if a.configuration=='both' else [a.configuration]:
  run([dn,'build','tests/GsFoundation.MomentumOwnedReader/GsFoundation.MomentumOwnedReader.Tests.csproj','-c',cfg,'-m:1'],'new-build-'+cfg)
  run([dn,f'runtime/gs-foundation/momentum-owned-reader/bin/tests/{cfg}/net8.0/GsFoundation.IniClearRecycle.Tests.dll',a.packages.resolve()/'settings_s.pak','docs/gs-foundation/momentum-specified/evidence/original-result.json',d/('original-'+cfg+'.json')],'new-'+cfg)
  if (d/('original-'+cfg+'.json')).read_bytes()!=(ROOT/'docs/gs-foundation/momentum-owned-reader/evidence/original-result.json').read_bytes():raise ValueError('actual full original result differs')
 if not a.new_only:run([sys.executable,'-B','tools/gs_ini_clear_recycle/run_checks.py','--elf',a.elf.resolve(),'--packages',a.packages.resolve(),'--loose-npcs',a.loose_npcs.resolve(),'--configuration',a.configuration],'current-resource-plus-nine-regressions')
 (d/'results.json').write_text(json.dumps(logs,indent=2)+'\n');print('PASS: owned reader composition with current default project references')
if __name__=='__main__':main()
