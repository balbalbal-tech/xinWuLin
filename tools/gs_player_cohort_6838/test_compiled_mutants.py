#!/usr/bin/env python3
"""Fresh, bounded source copies; builds mutated managed code, never native input."""
import argparse,hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 a=argparse.ArgumentParser();a.add_argument('--output',required=True,type=Path);args=a.parse_args();dest=args.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh output required; no deletion')
 deps=json.loads((ROOT/'docs/gs-foundation/player-cohort-6838/evidence/delivery-whitelist.json').read_text())['dependencies']
 files=[r['path'] for r in deps]+[str(p.relative_to(ROOT)) for scope in ['server/GS/PlayerCohort6838','tests/GsFoundation.PlayerCohort6838','docs/gs-foundation/player-cohort-6838'] for p in (ROOT/scope).rglob('*') if p.is_file()]
 source='server/GS/PlayerCohort6838/Recovered_Player6838Members.cs';original=(ROOT/source).read_text();results=[]
 mutations=[
 ('sparse unknown prefix zeroed','if(offset>=0x40010)return (knownMask&8)!=0&&ownerIdentity is null?(byte)0:null;\n  return null;','if(offset>=0x40010)return (knownMask&8)!=0&&ownerIdentity is null?(byte)0:null;\n  return 0;'),
 ('knownness invented on allocation','private bool sourceKnown;','private bool sourceKnown=true;'),
 ('clear replaced by successful counter only','internal void Zero(){Array.Clear(bytes!);sourceKnown=true;zeroOperations++;}','internal void Zero(){sourceKnown=true;zeroOperations++;}'),
 ('repeat flag write skipped','s.flagAt40800=0;s.flag00Writes++;f?.At(profile,9,s);','s.flag00Writes++;f?.At(profile,9,s);'),
 ('vector pointer assignment skipped','if(slot==0)begin=null;','if(slot==0){}'),
 ('native cleanup guessed for sparse member','New_Player6838ReleaseMode.NewDropOnlyNativeDestructorUnproved,reads,0,cleared','New_Player6838ReleaseMode.ExactEmptySourceCleanupThenNewDrop,reads,0,cleared'),
 ('backing clear skipped','Array.Clear(bytes);bytes=null;return count;','bytes=null;return count;'),
 ('retained view keeps backing','Array.Clear(bytes);bytes=null;return count;','Array.Clear(bytes);return count;'),
 ('failure returns incomplete object','catch{int cleared=s.Drop();f?.FailureDrop(cleared);throw;}','catch{int cleared=s.Drop();f?.FailureDrop(cleared);return s;}'),
 ('borrowed child destroys owner','if(cohortOwned)throw new InvalidOperationException("NEW lifetime: dispose owning cohort.");','if(cohortOwned && profile<0)throw new InvalidOperationException("NEW lifetime: dispose owning cohort.");')]


 for index,(name,before,after) in enumerate(mutations):
  if original.count(before)!=1:raise ValueError('mutation match '+name)
  root=dest/f'{index+1:02d}'
  for rel in dict.fromkeys(files):p=root/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,p)
  (root/source).write_text(original.replace(before,after))
  env=dict(os.environ);env['DOTNET_CLI_TELEMETRY_OPTOUT']='1';dotnet=env['DOTNET']
  build=subprocess.run([dotnet,'build','tests/GsFoundation.PlayerCohort6838/GsFoundation.PlayerCohort6838.Tests.csproj','-c','Release','-m:1'],cwd=root,capture_output=True,text=True,env=env)
  (root/'build.txt').write_text(build.stdout+build.stderr)
  if build.returncode:raise ValueError('mutant did not compile '+name+' '+str(build.returncode))
  run=subprocess.run([dotnet,'runtime/gs-foundation/player-cohort-6838/bin/tests/Release/net8.0/GsFoundation.PlayerCohort6838.Tests.dll'],cwd=root,capture_output=True,text=True,env=env)
  (root/'test.txt').write_text(run.stdout+run.stderr)
  if run.returncode==0 or 'Unhandled exception. System.Exception:' not in run.stderr:raise ValueError('mutant not killed by assertion '+name)
  results.append(dict(name=name,buildExit=build.returncode,testExit=run.returncode,diagnostic=run.stderr.splitlines()[0]))
  print('PASS mutation:',name,run.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n')
 print('PASS:',len(results),'compiled behavioral mutants rejected')
if __name__=='__main__':main()
