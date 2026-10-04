#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];R=ROOT/'runtime/ini-clear-recycle-checks'
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--packages',type=Path,required=True);p.add_argument('--loose-npcs',type=Path,required=True);p.add_argument('--configuration',choices=['Debug','Release','both'],default='both');a=p.parse_args();R.mkdir(parents=True,exist_ok=True);logs=[];dn=os.environ['DOTNET']
 def run(cmd,label):
  r=subprocess.run([str(x) for x in cmd],cwd=ROOT,text=True,capture_output=True);out=(r.stdout+r.stderr).replace(str(ROOT),'<staging>');(R/(label+'.txt')).write_text(out);tail='\n'.join(out.rstrip().splitlines()[-8:]);print(label+f' exit{r.returncode}:\n'+tail,flush=True);logs.append(dict(check=label,exit=r.returncode,tail=tail))
  if r.returncode:raise ValueError(label)
 run([sys.executable,'-B','tools/gs_ini_clear_recycle/verify_elf.py','--elf',a.elf.resolve()],'static')
 run([sys.executable,'-B','tools/gs_ini_clear_recycle/test_static_contract.py','--elf',a.elf.resolve()],'static-negatives')
 for config in ['Debug','Release'] if a.configuration=='both' else [a.configuration]:
  for project,name,dll,args in [
   ('GsFoundation.IniClearRecycle','resource','ini-clear-recycle',[a.packages.resolve()/'settings_s.pak',R/('original-'+config+'.json')]),
   ('GsFoundation.TabIntegerGetter','tab-strict','tab-integer-getter',[a.packages.resolve()/'settings_s.pak',a.loose_npcs.resolve()]),
   ('GsFoundation.TabAsciiEqualsTail','tab-ascii-tail','tab-ascii-equals-tail',[a.packages.resolve()/'settings_s.pak',a.loose_npcs.resolve(),R/('npcs-'+config+'.txt')])]:
   run([dn,'build',f'tests/{project}/{project}.Tests.csproj','-c',config,'-m:1'],name+'-build-'+config)
   run([dn,f'runtime/gs-foundation/{dll}/bin/tests/{config}/net8.0/{project}.Tests.dll',*args],name+'-'+config)
  if (R/('original-'+config+'.json')).read_bytes()!=(ROOT/'docs/gs-foundation/ini-clear-recycle/evidence/original-resource-result.json').read_bytes():raise ValueError('original resource JSON mismatch')
 run([sys.executable,'-B','tools/gs_momentum_specified/run_checks.py','--elf',a.elf.resolve(),'--packages',a.packages.resolve(),'--configuration',a.configuration],'unchanged-specified-plus-six-suites')
 (R/'results.json').write_text(json.dumps(logs,indent=2)+'\n');print('PASS: resource plus9 unchanged suites, current KIni after + pinned KTab78ac')
if __name__=='__main__':main()
