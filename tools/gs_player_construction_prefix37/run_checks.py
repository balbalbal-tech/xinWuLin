#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);p.add_argument('--new-only',action='store_true');a=p.parse_args();out=ROOT/'runtime/checks37';out.mkdir(parents=True,exist_ok=True);records=[]
 def run(cmd,label):
  x=subprocess.run([str(s) for s in cmd],cwd=ROOT,text=True,capture_output=True);s=(x.stdout+x.stderr).replace(str(ROOT),'<candidate>');(out/(label+'.txt')).write_text(s);tail='\n'.join(s.rstrip().splitlines()[-4:]);records.append(dict(check=label,exit=x.returncode,tail=tail));print(label+':\n'+tail,flush=True)
  if x.returncode:raise ValueError(label)
 for flags in [[],['--negative']]:run([sys.executable,'-B','tools/gs_player_construction_prefix37/verify_elf.py','--elf',a.elf.resolve(),*flags],'static'+('-negative' if flags else ''))
 run([sys.executable,'-B','tools/gs_player_construction_prefix37/check_shared_delta.py'],'shared-delta')
 suites=[] if a.new_only else [('PlayerConstructionPrefix','player-construction-prefix'),('PlayerConstructionPrefix34','player-construction-prefix34')]
 suites.append(('PlayerConstructionPrefix37','player-construction-prefix37'))
 for cfg in ['Debug','Release']:
  for name,component in suites:
   project=f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj';run([os.environ['DOTNET'],'build',project,'-c',cfg,'-m:1'],name+'-build-'+cfg);output=out/(name+'-'+cfg+'.json')
   run([os.environ['DOTNET'],f'runtime/gs-foundation/{component}/bin/tests/{cfg}/net8.0/GsFoundation.{name}.Tests.dll',a.settings.resolve(),ROOT/'docs/gs-foundation/momentum-specified/evidence/original-result.json',output],name+'-'+cfg)
   if output.read_bytes()!=(ROOT/f'docs/gs-foundation/{component}/evidence/original-result.json').read_bytes():raise ValueError('original result mismatch '+name)
 (out/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS:',len(records),'finite checks; fixed prefix suites only; serial builds')
if __name__=='__main__':main()
