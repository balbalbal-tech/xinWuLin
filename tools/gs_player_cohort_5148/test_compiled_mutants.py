#!/usr/bin/env python3
"""Fresh, bounded source copies; builds mutated managed code, never native input."""
import argparse,hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 a=argparse.ArgumentParser();a.add_argument('--output',required=True,type=Path);args=a.parse_args();dest=args.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh output required; no deletion')
 deps=json.loads((ROOT/'docs/gs-foundation/player-cohort-5148/evidence/delivery-whitelist.json').read_text())['dependencies']
 files=[r['path'] for r in deps]+[str(p.relative_to(ROOT)) for scope in ['server/GS/PlayerCohort5148','tests/GsFoundation.PlayerCohort5148','docs/gs-foundation/player-cohort-5148'] for p in (ROOT/scope).rglob('*') if p.is_file()]
 source='server/GS/PlayerCohort5148/Recovered_PlayerCohort5148.cs';original=(ROOT/source).read_text();results=[]
 mutations=[
 ('skip distinct fresh reset','s.small.ResetAt743df2();',''),
 ('wrong root constant','s.at40=1;','s.at40=0;'),
 ('invent unknown prefix','if(o>=8&&o<12)return','if(o<8)return Observation.Scalar(0,0);\n  if(o>=8&&o<12)return'),
 ('skip symbolic destructor write','vtableAddressPoint=0x1c20bd0;}','vtableAddressPoint=0;}'),
 ('omit list cleanup guard','if(!lists[i]!.Fresh)throw','if(lists.Length<0)throw'),
 ('reverse wrong failure cleanup','for(int i=completed-1;i>=0;i--)','for(int i=0;i<completed;i++)'),
 ('skip lifetime guard','if(disposed)throw new ObjectDisposedException(nameof(Recovered_PlayerChild51c8));','if(disposed && lists.Length<0)throw new ObjectDisposedException(nameof(Recovered_PlayerChild51c8));')]
 for index,(name,before,after) in enumerate(mutations):
  if original.count(before)!=1:raise ValueError('mutation match '+name)
  root=dest/f'{index+1:02d}'
  for rel in dict.fromkeys(files):p=root/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,p)
  (root/source).write_text(original.replace(before,after))
  env=dict(os.environ);env['DOTNET_CLI_TELEMETRY_OPTOUT']='1';dotnet=env['DOTNET']
  build=subprocess.run([dotnet,'build','tests/GsFoundation.PlayerCohort5148/GsFoundation.PlayerCohort5148.Tests.csproj','-c','Release','-m:1'],cwd=root,capture_output=True,text=True,env=env)
  (root/'build.txt').write_text(build.stdout+build.stderr)
  if build.returncode:raise ValueError('mutant did not compile '+name+' '+str(build.returncode))
  run=subprocess.run([dotnet,'runtime/gs-foundation/player-cohort-5148/bin/tests/Release/net8.0/GsFoundation.PlayerCohort5148.Tests.dll'],cwd=root,capture_output=True,text=True,env=env)
  (root/'test.txt').write_text(run.stdout+run.stderr)
  if run.returncode==0 or 'Unhandled exception. System.Exception:' not in run.stderr:raise ValueError('mutant not killed by assertion '+name)
  results.append(dict(name=name,buildExit=build.returncode,testExit=run.returncode,diagnostic=run.stderr.splitlines()[0]))
  print('PASS mutation:',name,run.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n')
 print('PASS:',len(results),'compiled behavioral mutants rejected')
if __name__=='__main__':main()
