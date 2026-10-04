#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);a=p.parse_args();out=ROOT/'runtime/checks34';out.mkdir(parents=True,exist_ok=True);records=[]
 def run(command,label):
  x=subprocess.run([str(s) for s in command],cwd=ROOT,text=True,capture_output=True);s=(x.stdout+x.stderr).replace(str(ROOT),'<candidate>');(out/(label+'.txt')).write_text(s);tail='\n'.join(s.rstrip().splitlines()[-4:]);records.append(dict(check=label,exit=x.returncode,tail=tail));print(label+':\n'+tail,flush=True)
  if x.returncode:raise ValueError(label)
 for flags in [[],['--negative']]:run([sys.executable,'-B','tools/gs_player_construction_prefix34/verify_elf.py','--elf',a.elf.resolve(),*flags],'static'+('-negative' if flags else ''))
 run([sys.executable,'-B','tools/gs_player_construction_prefix34/check_shared_delta.py'],'shared-delta')
 for cfg in ['Debug','Release']:
  for name,component,golden in [('PlayerConstructionPrefix','player-construction-prefix','player-construction-prefix'),('PlayerConstructionPrefix34','player-construction-prefix34','player-construction-prefix34')]:
   project=f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj'
   run([os.environ['DOTNET'],'build',project,'-c',cfg,'-m:1'],name+'-build-'+cfg)
   result=out/(name+'-'+cfg+'.json');run([os.environ['DOTNET'],f'runtime/gs-foundation/{component}/bin/tests/{cfg}/net8.0/GsFoundation.{name}.Tests.dll',a.settings.resolve(),ROOT/'docs/gs-foundation/momentum-specified/evidence/original-result.json',result],name+'-'+cfg)
   if result.read_bytes()!=(ROOT/f'docs/gs-foundation/{golden}/evidence/original-result.json').read_bytes():raise ValueError('original result drift '+name)
 (out/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS:',len(records),'finite current checks; original33 and new34 only; serial builds')
if __name__=='__main__':main()
