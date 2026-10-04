#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);g=p.add_mutually_exclusive_group();g.add_argument('--new-only',action='store_true');g.add_argument('--attribute-only',action='store_true');a=p.parse_args();out=ROOT/('runtime/checks-attribute' if a.attribute_only else 'runtime/checks');out.mkdir(parents=True,exist_ok=True);rows=[]
 def run(cmd,label):
  x=subprocess.run([str(s) for s in cmd],cwd=ROOT,text=True,capture_output=True);s=(x.stdout+x.stderr).replace(str(ROOT),'<candidate>');(out/(label+'.txt')).write_text(s);tail='\n'.join(s.rstrip().splitlines()[-4:]);rows.append(dict(check=label,exit=x.returncode,tail=tail));print(label+':\n'+tail,flush=True)
  if x.returncode:raise ValueError(label)
 for flags in ([] if a.attribute_only else [[],['--negative']]):run([sys.executable,'-B','tools/gs_player_cohort_875a8/verify_elf.py','--elf',a.elf.resolve(),*flags],'static'+('-negative' if flags else ''))
 if not a.attribute_only:run([sys.executable,'-B','tools/gs_player_cohort_875a8/check_shared_delta.py'],'shared-delta')
 if not a.new_only:run([sys.executable,'-B','tools/gs_attribute_construction/verify_elf.py','--elf',a.elf.resolve()],'unchanged-attribute-static')
 for cfg in ['Debug','Release']:
  for name,component in ([] if a.attribute_only else [('PlayerCohort875a8','player-cohort-875a8')])+([] if a.new_only else [('AttributeConstruction','attribute-construction')]):
   project=f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj';run([os.environ['DOTNET'],'build',project,'-c',cfg,'-m:1'],name+'-build-'+cfg);run([os.environ['DOTNET'],f'runtime/gs-foundation/{component}/bin/tests/{cfg}/net8.0/GsFoundation.{name}.Tests.dll'],name+'-'+cfg)
 (out/'results.json').write_text(json.dumps(rows,indent=2)+'\n');print('PASS:',len(rows),'finite checks; serial; only new cohort and necessary Attribute regression')
if __name__=='__main__':main()
