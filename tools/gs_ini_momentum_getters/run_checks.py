#!/usr/bin/env python3
"""Separate historical static reconstruction from current composed C# regressions."""
import argparse,json,os,shutil,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];R=ROOT/'runtime/ini-momentum-validation'
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);p.add_argument('--loose-npcs',required=True,type=Path);a=p.parse_args();R.mkdir(parents=True,exist_ok=True);env=dict(os.environ);dotnet=env['DOTNET'];logs=[]
 def run(cmd,name,cwd=ROOT):
  result=subprocess.run([str(x) for x in cmd],cwd=cwd,env=env,capture_output=True,text=True);out=(result.stdout+result.stderr).replace(str(ROOT),'<staging>');(R/(name+'.txt')).write_text(out);tail='\n'.join(out.rstrip().splitlines()[-6:]);print(name+f' exit {result.returncode}:\n'+tail,flush=True);logs.append(dict(check=name,exit=result.returncode,tail=tail))
  if result.returncode:raise ValueError(name+' failed')
 elf=a.elf.resolve();run([sys.executable,'-B','tools/gs_ini_momentum_getters/verify_elf.py','--elf',elf],'getter-static');run([sys.executable,'-B','tools/gs_ini_momentum_getters/test_static_contract.py','--elf',elf],'getter-static-negatives')
 h=R/'historical';h.mkdir(exist_ok=False)
 for row in json.loads((ROOT/'docs/gs-foundation/ini-momentum-getters/evidence/delivery-whitelist.json').read_text())['dependencies']:
  out=h/row['path'];out.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/row['path'],out)
 for src,dst in [('docs/gs-foundation/ini-momentum-getters/evidence/KIniFile.before.cs.txt','server/GS/Configuration/KIniFile.cs'),('docs/gs-foundation/tab-integer-getter/evidence/KTabFile.before.cs.txt','server/GS/Configuration/KTabFile.cs')]:
  out=h/dst;out.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/src,out)
 run(['sha256sum','-c','docs/gs-foundation/config-dotnet/FROZEN.sha256'],'historical-frozen',h)
 run([sys.executable,'-B','docs/gs-server-authority/config-loading/verify_evidence.py','--elf',elf],'historical-static',h)
 for config in ['Debug','Release']:
  for project,label,dll,args in [
   ('tests/GsFoundation.IniMomentumGetters/GsFoundation.IniMomentumGetters.Tests.csproj','getters','runtime/gs-foundation/ini-momentum-getters/bin/tests/'+config+'/net8.0/GsFoundation.IniMomentumGetters.Tests.dll',[]),
   ('tests/GsFoundation.Configuration/Recovered.GsConfiguration.Tests.csproj','old-config','runtime/gs-foundation/config/bin/tests/'+config+'/net8.0/Recovered.GsConfiguration.Tests.dll',['tests/GsFoundation.Configuration/reference-vectors.json']),
   ('tests/GsFoundation.TabIntegerGetter/GsFoundation.TabIntegerGetter.Tests.csproj','current-tab','runtime/gs-foundation/tab-integer-getter/bin/tests/'+config+'/net8.0/GsFoundation.TabIntegerGetter.Tests.dll',[a.settings.resolve(),a.loose_npcs.resolve()])]:
   run([dotnet,'build',project,'-c',config,'-m:1'],label+'-build-'+config);run([dotnet,dll,*args],label+'-'+config)
 (R/'results.json').write_text(json.dumps(logs,indent=2)+'\n');print('PASS: historical before hashes/static proof and current new/old/tab behavior kept separate')
if __name__=='__main__':main()
