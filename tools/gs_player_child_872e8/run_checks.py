#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--new-only',action='store_true');a=p.parse_args();out=ROOT/'runtime/checks';out.mkdir(parents=True,exist_ok=True);records=[]
 def run(command,label):
  x=subprocess.run([str(s) for s in command],cwd=ROOT,text=True,capture_output=True);s=(x.stdout+x.stderr).replace(str(ROOT),'<candidate>');(out/(label+'.txt')).write_text(s);tail='\n'.join(s.rstrip().splitlines()[-4:]);records.append(dict(check=label,exit=x.returncode,tail=tail));print(label+':\n'+tail,flush=True)
  if x.returncode:raise ValueError(label)
 for mode in [[],['--negative']]:run([sys.executable,'-B','tools/gs_player_child_872e8/verify_elf.py','--elf',a.elf.resolve(),*mode],'static'+('-negative' if mode else ''))
 for config in ['Debug','Release']:
  for name,component in [('PlayerChild872e8','player-child-872e8')]+([] if a.new_only else [('CharacterConstruction','character-construction')]):
   project=f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj';run([os.environ['DOTNET'],'build',project,'-c',config,'-m:1'],name+'-build-'+config)
   run([os.environ['DOTNET'],f'runtime/gs-foundation/{component}/bin/tests/{config}/net8.0/GsFoundation.{name}.Tests.dll'],name+'-'+config)
 (out/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS:',len(records),'finite checks; serial builds; no historical recursion')
if __name__=='__main__':main()
