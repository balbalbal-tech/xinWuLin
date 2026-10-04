#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
import prepare_history
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);p.add_argument('--elf',required=True,type=Path);a=p.parse_args();out=a.output.resolve();prepare_history.prepare(out);records=[];dn=os.environ['DOTNET']
 def run(cmd,label,root):
  x=subprocess.run([str(v) for v in cmd],cwd=root,text=True,capture_output=True);text=(x.stdout+x.stderr).replace(str(ROOT),'<staging>');(out/(label+'.txt')).write_text(text);tail='\n'.join(text.rstrip().splitlines()[-3:]);print(label+f' exit{x.returncode}: '+tail,flush=True);records.append(dict(check=label,exit=x.returncode,tail=tail))
  if x.returncode:raise ValueError(label)
 for stage,project,dll,arguments in [
  ('ini-file-load','GsFoundation.IniFileLoad','GsFoundation.IniFileLoad.Tests.dll',[a.settings.resolve(),'docs/gs-foundation/momentum-specified/evidence/original-result.json','runtime/original.json']),
  ('momentum-owned-reader','GsFoundation.MomentumOwnedReader','GsFoundation.IniClearRecycle.Tests.dll',[a.settings.resolve(),'docs/gs-foundation/momentum-specified/evidence/original-result.json','runtime/original.json']),
  ('momentum-specified','GsFoundation.MomentumSpecified','GsFoundation.MomentumSpecified.Tests.dll',[a.settings.resolve(),'runtime/original.json'])]:
  root=out/stage
  run([sys.executable,'-B',f'tools/gs_{stage.replace("-","_")}/verify_elf.py','--elf',a.elf.resolve()],stage+'-static',root)
  for cfg in ['Debug','Release']:
   run([dn,'build',f'tests/{project}/{project}.Tests.csproj','-c',cfg,'-m:1'],stage+'-build-'+cfg,root)
   run([dn,f'runtime/gs-foundation/{stage}/bin/tests/{cfg}/net8.0/{dll}',*arguments],stage+'-'+cfg,root)
   expected='original-resource-result.json' if stage=='ini-clear-recycle' else 'original-result.json'
   if (root/'runtime/original.json').read_bytes()!=(root/f'docs/gs-foundation/{stage}/evidence/{expected}').read_bytes():raise ValueError('historical original JSON '+stage)
 (out/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS: three exact historical manifests and unchanged original suites in both configurations')
if __name__=='__main__':main()
