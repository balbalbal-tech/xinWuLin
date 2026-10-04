#!/usr/bin/env python3
import argparse,json,os,subprocess,sys,xml.etree.ElementTree as ET
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);p.add_argument('--configuration',choices=['Debug','Release','both'],default='both');p.add_argument('--new-only',action='store_true');a=p.parse_args();out=ROOT/'runtime/player-prefix-checks';out.mkdir(parents=True,exist_ok=True);records=[];dn=os.environ['DOTNET']
 def run(cmd,label):
  r=subprocess.run([str(x) for x in cmd],cwd=ROOT,text=True,capture_output=True);s=(r.stdout+r.stderr).replace(str(ROOT),'<staging>');(out/(label+'.txt')).write_text(s);tail='\n'.join(s.rstrip().splitlines()[-4:]);records.append(dict(check=label,exit=r.returncode,tail=tail));print(label+f' exit{r.returncode}:\n'+tail,flush=True)
  if r.returncode:raise ValueError(label)
 for script in ['verify_elf.py','test_static_contract.py']:run([sys.executable,'-B','tools/gs_player_construction_prefix/'+script,'--elf',a.elf.resolve()],script)
 suites=['PlayerConstructionPrefix']+([] if a.new_only else ['CharacterConstruction','PlayerConstructionPrerequisites','PlayerChildC0','PlayerChild1a0','PlayerChild268','PlayerChild2e0','OwnedByteString','PlayerChild3a8','PlayerChild50f8','PlayerCohort5148','PlayerChild52d8','PlayerCohort5b20','PlayerCohort5f00','PlayerCohort5fa0','PlayerCohort6838','PlayerIndependent87220','PlayerMomentum'])
 for cfg in ['Debug','Release'] if a.configuration=='both' else [a.configuration]:
  for name in suites:
   proj=next((ROOT/'tests'/('GsFoundation.'+name)).glob('*.csproj'));xml=ET.parse(proj).getroot();assembly=next((e.text for e in xml.iter('AssemblyName')),proj.stem);base=next(e.text for e in xml.iter('BaseOutputPath')).replace('$(MSBuildThisFileDirectory)',str(proj.parent)+'/');dll=Path(base).resolve()/cfg/'net8.0'/(assembly+'.dll')
   run([dn,'build',proj,'-c',cfg,'-m:1'],name+'-build-'+cfg)
   args=[a.settings.resolve(),ROOT/'docs/gs-foundation/momentum-specified/evidence/original-result.json',out/(name+'-'+cfg+'.json')] if name in ['PlayerConstructionPrefix','PlayerMomentum'] else []
   run([dn,dll,*args],name+'-'+cfg)
   if name=='PlayerMomentum' and (out/(name+'-'+cfg+'.json')).read_bytes()!=(ROOT/'docs/gs-foundation/player-momentum/evidence/original-result.json').read_bytes():raise ValueError('unchanged momentum original JSON')
  golden=ROOT/'docs/gs-foundation/player-construction-prefix/evidence/original-result.json'
  if (out/('PlayerConstructionPrefix-'+cfg+'.json')).read_bytes()!=golden.read_bytes():raise ValueError('prefix original JSON')
 (out/'results.json').write_text(json.dumps(records,indent=2)+'\n');print(f'PASS: {len(records)} steps; actual prefix and{len(suites)-1} unchanged component suites; serial default references')
if __name__=='__main__':main()
