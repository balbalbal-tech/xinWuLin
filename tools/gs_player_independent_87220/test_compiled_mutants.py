#!/usr/bin/env python3
"""Fresh, bounded source copies; builds mutated managed code, never native input."""
import argparse,hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 a=argparse.ArgumentParser();a.add_argument('--output',required=True,type=Path);args=a.parse_args();dest=args.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh output required; no deletion')
 deps=json.loads((ROOT/'docs/gs-foundation/player-independent-87220/evidence/delivery-whitelist.json').read_text())['dependencies']
 files=[r['path'] for r in deps]+[str(p.relative_to(ROOT)) for scope in ['server/GS/PlayerIndependent87220','tests/GsFoundation.PlayerIndependent87220','docs/gs-foundation/player-independent-87220'] for p in (ROOT/scope).rglob('*') if p.is_file()]
 source='server/GS/PlayerIndependent87220/Recovered_Player87220Members.cs';original=(ROOT/source).read_text();results=[]
 mutations=[
 ('source function assignment missing','s.functions[i]=Player87220Facts.Identities[i];','s.functions[i]=null;'),
 ('scalar zeros replaced by knownness only','Array.Clear(bytes!,offset,count);',''),
 ('tree padding invented','if(offset>=40)return Scalar(tree.CountAt28,offset-40);return default;','if(offset>=40)return Scalar(tree.CountAt28,offset-40);return Scalar(0,0);'),
 ('function identity becomes callable','public bool NativeCallable=>false;','public bool NativeCallable=>true;'),
 ('cohort pretends preceding config closed','public bool PrecedingPlayerConfigBoundaryClosed=>false;\n private New_OwnedIndependentPlayer87220Members()','public bool PrecedingPlayerConfigBoundaryClosed=>true;\n private New_OwnedIndependentPlayer87220Members()'),
 ('backing clear skipped','Array.Clear(bytes);cleared=bytes.Length;bytes=null;','cleared=bytes.Length;bytes=null;'),
 ('owner retains backing','Array.Clear(bytes);cleared=bytes.Length;bytes=null;','Array.Clear(bytes);cleared=bytes.Length;'),
 ('symbolic references retained','Array.Clear(functions);functions=null;','functions=null;'),
 ('failure returns partial member','f?.FailureCleanup(reads,cleared);throw;','f?.FailureCleanup(reads,cleared);return s;'),
 ('borrowed member destroys set','if(adopted)throw new InvalidOperationException("NEW lifetime: dispose owning independent set.");','if(adopted && profile<0)throw new InvalidOperationException("NEW lifetime: dispose owning independent set.");')]


 for index,(name,before,after) in enumerate(mutations):
  if original.count(before)!=1:raise ValueError('mutation match '+name)
  root=dest/f'{index+1:02d}'
  for rel in dict.fromkeys(files):p=root/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,p)
  (root/source).write_text(original.replace(before,after))
  env=dict(os.environ);env['DOTNET_CLI_TELEMETRY_OPTOUT']='1';dotnet=env['DOTNET']
  build=subprocess.run([dotnet,'build','tests/GsFoundation.PlayerIndependent87220/GsFoundation.PlayerIndependent87220.Tests.csproj','-c','Release','-m:1'],cwd=root,capture_output=True,text=True,env=env)
  (root/'build.txt').write_text(build.stdout+build.stderr)
  if build.returncode:raise ValueError('mutant did not compile '+name+' '+str(build.returncode))
  run=subprocess.run([dotnet,'runtime/gs-foundation/player-independent-87220/bin/tests/Release/net8.0/GsFoundation.PlayerIndependent87220.Tests.dll'],cwd=root,capture_output=True,text=True,env=env)
  (root/'test.txt').write_text(run.stdout+run.stderr)
  if run.returncode==0 or 'Unhandled exception. System.Exception:' not in run.stderr:raise ValueError('mutant not killed by assertion '+name)
  results.append(dict(name=name,buildExit=build.returncode,testExit=run.returncode,diagnostic=run.stderr.splitlines()[0]))
  print('PASS mutation:',name,run.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n')
 print('PASS:',len(results),'compiled behavioral mutants rejected')
if __name__=='__main__':main()
