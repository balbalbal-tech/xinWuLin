#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--packages',required=True,type=Path);p.add_argument('--configuration',choices=['Debug','Release','both'],default='both');a=p.parse_args();d=ROOT/'runtime/package-cache-checks';d.mkdir(parents=True,exist_ok=True);dn=os.environ['DOTNET'];logs=[]
 def run(cmd,name):
  t=subprocess.run([str(v) for v in cmd],cwd=ROOT,text=True,capture_output=True);out=(t.stdout+t.stderr).replace(str(ROOT),'<staging>');(d/(name+'.txt')).write_text(out);tail='\n'.join(out.rstrip().splitlines()[-6:]);print(name+f' exit{t.returncode}:\n'+tail,flush=True);logs.append(dict(name=name,exit=t.returncode,tail=tail))
  if t.returncode:raise ValueError(name)
 run([sys.executable,'-B','tools/gs_package_member_cache/verify_elf.py','--elf',a.elf.resolve()],'static')
 run([sys.executable,'-B','tools/gs_package_member_cache/test_static_contract.py','--elf',a.elf.resolve()],'static-negatives')
 for cfg in ['Debug','Release'] if a.configuration=='both' else [a.configuration]:
  run([dn,'build','tests/GsFoundation.PackageMemberCache/GsFoundation.PackageMemberCache.Tests.csproj','-c',cfg,'-m:1'],'cache-build-'+cfg)
  run([dn,f'runtime/gs-foundation/package-member-cache/bin/tests/{cfg}/net8.0/GsFoundation.PackageMemberCache.Tests.dll',a.packages.resolve()/'settings_s.pak',d/('original-'+cfg+'.json')],'cache-'+cfg)
  if (d/('original-'+cfg+'.json')).read_bytes()!=(ROOT/'docs/gs-foundation/package-member-cache/evidence/original-result.json').read_bytes():raise ValueError('original cache result differs')
  run([dn,'build','tests/GsFoundation.Pak/Recovered.GsPak.Tests.csproj','-c',cfg,'-m:1'],'unchanged-pak-build-'+cfg)
  run([dn,f'runtime/gs-foundation/pak/bin/tests/{cfg}/net8.0/Recovered.GsPak.Tests.dll',a.packages.resolve(),d/('pak-'+cfg+'.json')],'unchanged-pak-'+cfg)
 (d/'results.json').write_text(json.dumps(logs,indent=2)+'\n');print('PASS: new package cache and unchanged complete two-archive Pak regressions')
if __name__=='__main__':main()
