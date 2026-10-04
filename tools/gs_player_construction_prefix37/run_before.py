#!/usr/bin/env python3
"""Finite original33/34 comparison on the exact restored stage baseline; no ancestor matrix."""
import argparse,hashlib,json,os,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--root',required=True,type=Path);p.add_argument('--elf',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);a=p.parse_args();root=a.root.resolve();out=ROOT/'runtime/before-results';out.mkdir(parents=True,exist_ok=True);records=[]
 for x in json.loads((ROOT/'docs/gs-foundation/player-construction-prefix37/evidence/shared-delta.json').read_text())['changedFiles']:
  if hashlib.sha256((root/x['path']).read_bytes()).hexdigest()!=x['oldSha256']:raise ValueError('exact baseline before '+x['path'])
 def run(cmd,label):
  r=subprocess.run([str(s) for s in cmd],cwd=root,text=True,capture_output=True);s=(r.stdout+r.stderr).replace(str(root),'<before>');(out/(label+'.txt')).write_text(s);tail='\n'.join(s.rstrip().splitlines()[-4:]);records.append(dict(check=label,exit=r.returncode,tail=tail));print(label+':\n'+tail,flush=True)
  if r.returncode:raise ValueError(label)
 run([sys.executable,'-B','tools/gs_player_construction_prefix34/verify_elf.py','--elf',a.elf.resolve()],'baseline-fixed34-static')
 for cfg in ['Debug','Release']:
  for name,component in [('PlayerConstructionPrefix','player-construction-prefix'),('PlayerConstructionPrefix34','player-construction-prefix34')]:
   run([os.environ['DOTNET'],'build',f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj','-c',cfg,'-m:1'],name+'-build-'+cfg);result=out/(name+'-'+cfg+'.json')
   run([os.environ['DOTNET'],f'runtime/gs-foundation/{component}/bin/tests/{cfg}/net8.0/GsFoundation.{name}.Tests.dll',a.settings.resolve(),root/'docs/gs-foundation/momentum-specified/evidence/original-result.json',result],name+'-'+cfg)
   if result.read_bytes()!=(root/f'docs/gs-foundation/{component}/evidence/original-result.json').read_bytes():raise ValueError('before original JSON')
 (out/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS:',len(records),'exact-baseline checks; original33/34 only')
if __name__=='__main__':main()
