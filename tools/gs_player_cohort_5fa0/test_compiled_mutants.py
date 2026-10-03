#!/usr/bin/env python3
"""Fresh, bounded source copies; builds mutated managed code, never native input."""
import argparse,hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 a=argparse.ArgumentParser();a.add_argument('--output',required=True,type=Path);args=a.parse_args();dest=args.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh output required; no deletion')
 deps=json.loads((ROOT/'docs/gs-foundation/player-cohort-5fa0/evidence/delivery-whitelist.json').read_text())['dependencies']
 files=[r['path'] for r in deps]+[str(p.relative_to(ROOT)) for scope in ['server/GS/PlayerCohort5fa0','tests/GsFoundation.PlayerCohort5fa0','docs/gs-foundation/player-cohort-5fa0'] for p in (ROOT/scope).rglob('*') if p.is_file()]
 source='server/GS/PlayerCohort5fa0/Recovered_Player5fa0Members.cs';original=(ROOT/source).read_text();results=[]
 mutations=[
 ('unknown padding zeroed','if(offset<0x7a0)return default;','if(offset<0x7a0)return Scalar(0,0);'),
 ('repeated zero is fake successful no-op','internal void Zero(){Array.Clear(bytes!);sourceKnown=true;zeroOperations++;}','internal void Zero(){if(!sourceKnown)Array.Clear(bytes!);sourceKnown=true;zeroOperations++;}'),
 ('first event cleanup vptr not stored','currentVptr=0x1c20d30;RecordVptr(currentVptr);','RecordVptr(currentVptr);'),
 ('recipe cleanup uses life vptr','RecordVptr(recipe!.RewriteVptr(0x1c20db0));','RecordVptr(recipe!.RewriteVptr(0x1c20dd0));'),
 ('physical backing clear skipped','internal int NewClearBacking(){if(bytes is null)return 0;Array.Clear(bytes);bytes=null;return count;}','internal int NewClearBacking(){if(bytes is null)return 0;bytes=null;return count;}'),
 ('retained view keeps cleared backing','Array.Clear(bytes);bytes=null;return count;','Array.Clear(bytes);return count;'),
 ('constant program silently altered','s.Store(w.Offset,w.Width,w.Value);','s.Store(w.Offset,w.Width,w.Value+1);'),
 ('failure returns incomplete object','catch{s.NewFailureCleanup(f);throw;}','catch{s.NewFailureCleanup(f);return s;}'),
 ('borrowed child destroys owner state','if(cohortOwned)throw new InvalidOperationException("NEW lifetime: dispose owning cohort.");','if(cohortOwned && profile<0)throw new InvalidOperationException("NEW lifetime: dispose owning cohort.");')]


 for index,(name,before,after) in enumerate(mutations):
  if original.count(before)!=1:raise ValueError('mutation match '+name)
  root=dest/f'{index+1:02d}'
  for rel in dict.fromkeys(files):p=root/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,p)
  (root/source).write_text(original.replace(before,after))
  env=dict(os.environ);env['DOTNET_CLI_TELEMETRY_OPTOUT']='1';dotnet=env['DOTNET']
  build=subprocess.run([dotnet,'build','tests/GsFoundation.PlayerCohort5fa0/GsFoundation.PlayerCohort5fa0.Tests.csproj','-c','Release','-m:1'],cwd=root,capture_output=True,text=True,env=env)
  (root/'build.txt').write_text(build.stdout+build.stderr)
  if build.returncode:raise ValueError('mutant did not compile '+name+' '+str(build.returncode))
  run=subprocess.run([dotnet,'runtime/gs-foundation/player-cohort-5fa0/bin/tests/Release/net8.0/GsFoundation.PlayerCohort5fa0.Tests.dll'],cwd=root,capture_output=True,text=True,env=env)
  (root/'test.txt').write_text(run.stdout+run.stderr)
  if run.returncode==0 or 'Unhandled exception. System.Exception:' not in run.stderr:raise ValueError('mutant not killed by assertion '+name)
  results.append(dict(name=name,buildExit=build.returncode,testExit=run.returncode,diagnostic=run.stderr.splitlines()[0]))
  print('PASS mutation:',name,run.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n')
 print('PASS:',len(results),'compiled behavioral mutants rejected')
if __name__=='__main__':main()
