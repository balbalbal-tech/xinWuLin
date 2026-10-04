#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh output required; no deletion')
 files=[str(p.relative_to(ROOT)) for scope in ['server/GS/Configuration','server/GS/Pak','server/GS/Files','server/GS/MomentumGeneral','tests/GsFoundation.MomentumGeneral'] for p in (ROOT/scope).glob('*') if p.suffix in ['.cs','.csproj']]
 source='server/GS/MomentumGeneral/Recovered_MomentumGeneral.cs';original=(ROOT/source).read_text();results=[]
 mutations=[
 ('first actual constructor clear skipped','Array.Clear(rule.values!,0,6);',''),
 ('second constructor clear wrong extent','Array.Clear(rule.values!,6,6);','Array.Clear(rule.values!,6,5);'),
 ('final constructor clear skipped','Array.Clear(rule.values!,12,2);',''),
 ('reapply invents zero priors','busy=true;completed=0;','Array.Clear(values!);busy=true;completed=0;'),
 ('pair output directions swapped','ref values![i],ref values![i+6]','ref values![i+6],ref values![i]'),
 ('source six pair order changed','MomentumGeneralFacts.Key(i),ref values![i]','MomentumGeneralFacts.Key(5-i),ref values![i]'),
 ('scalar default invented','MomentumGeneralFacts.Key(i),0);','MomentumGeneralFacts.Key(i),360);'),
 ('final query omitted','for(int i=0;i<8;i++)','for(int i=0;i<7;i++)'),
 ('partial failure resets held data','outcome=New_MomentumGeneralOutcome.NewGetterDomainRejected;failure=error.Message;','Array.Clear(values!);outcome=New_MomentumGeneralOutcome.NewGetterDomainRejected;failure=error.Message;'),
 ('dispose clear omitted','Array.Clear(values);values=null;','values=null;'),
 ('dispose retains array','Array.Clear(values);values=null;','Array.Clear(values);'),
 ('owned read buffer not cleared','if(read is not null)Array.Clear(read.Bytes);',''),
 ('same-real-value key remapped', '3=>"ChangeWhenKilledByPlayerTimes"u8', '3=>"ChangeWhenKilledByNpcTimes"u8'),
 ('fabricated whole loader completion','public bool WholeMomentumLoaderCompleted => false;','public bool WholeMomentumLoaderCompleted => true;')]
 for i,(name,before,after) in enumerate(mutations):
  if original.count(before)!=1:raise ValueError('unique mutation match: '+name)
  root=dest/f'{i+1:02d}'
  for rel in files:q=root/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,q)
  (root/source).write_text(original.replace(before,after));dotnet=os.environ['DOTNET']
  build=subprocess.run([dotnet,'build','tests/GsFoundation.MomentumGeneral/GsFoundation.MomentumGeneral.Tests.csproj','-c','Release','-m:1'],cwd=root,capture_output=True,text=True);(root/'build.txt').write_text(build.stdout+build.stderr)
  if build.returncode:raise ValueError('mutant compile failed '+name)
  run=subprocess.run([dotnet,'runtime/gs-foundation/momentum-general/bin/tests/Release/net8.0/GsFoundation.MomentumGeneral.Tests.dll',str(a.settings.resolve()),str(root/'runtime/result.json')],cwd=root,capture_output=True,text=True);(root/'test.txt').write_text(run.stdout+run.stderr)
  if run.returncode==0 or 'Unhandled exception. System.Exception:' not in run.stderr:raise ValueError('not killed by behavioral assertion '+name)
  results.append(dict(name=name,buildExit=build.returncode,testExit=run.returncode,diagnostic=run.stderr.splitlines()[0]));print('PASS:',name,run.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n');print('PASS: 14 compiled behavioral mutants rejected')
if __name__=='__main__':main()
