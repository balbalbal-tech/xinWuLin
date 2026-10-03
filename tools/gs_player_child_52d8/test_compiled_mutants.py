#!/usr/bin/env python3
"""Fresh, bounded source copies; builds mutated managed code, never native input."""
import argparse,hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 a=argparse.ArgumentParser();a.add_argument('--output',required=True,type=Path);args=a.parse_args();dest=args.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh output required; no deletion')
 deps=json.loads((ROOT/'docs/gs-foundation/player-child-52d8/evidence/delivery-whitelist.json').read_text())['dependencies']
 files=[r['path'] for r in deps]+[str(p.relative_to(ROOT)) for scope in ['server/GS/PlayerChild52d8','tests/GsFoundation.PlayerChild52d8','docs/gs-foundation/player-child-52d8'] for p in (ROOT/scope).rglob('*') if p.is_file()]
 source='server/GS/PlayerChild52d8/New_OwnedPlayer52d8.cs';original=(ROOT/source).read_text();results=[]
 mutations=[
 ('wrong second DWORD value','s.backing.WriteNextDword(i*8+4,i);','s.backing.WriteNextDword(i*8+4,i+1);'),
 ('skip actual backing store','BinaryPrimitives.WriteInt32LittleEndian(bytes!.AsSpan(offset,4),value);','_ = value;'),
 ('CLR physical bytes treated as known','return writtenDwords*4;','return bytes!.Length;'),
 ('skip physical clear','Array.Clear(bytes!);','_ = bytes!.Length;'),
 ('skip owned backing drop','bytes=null;dropped=true;','dropped=true;'),
 ('failure returns empty object','catch {s.NewFailureCleanup(faults);throw;}','catch {s.NewFailureCleanup(faults);return s;}'),
 ('early root knownness','faults?.Capture(1,s);','s.at00=null;s.rootOrigin=New_Player52d8Origin.RootPointer868274;faults?.Capture(1,s);'),
 ('wrong capacity provenance','s.capacity=40;s.capacityOrigin=New_Player52d8Origin.CapacityF61028;','s.capacity=40;s.capacityOrigin=New_Player52d8Origin.HeaderCapacity4a27c3;')]

 for index,(name,before,after) in enumerate(mutations):
  if original.count(before)!=1:raise ValueError('mutation match '+name)
  root=dest/f'{index+1:02d}'
  for rel in dict.fromkeys(files):p=root/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,p)
  (root/source).write_text(original.replace(before,after))
  env=dict(os.environ);env['DOTNET_CLI_TELEMETRY_OPTOUT']='1';dotnet=env['DOTNET']
  build=subprocess.run([dotnet,'build','tests/GsFoundation.PlayerChild52d8/GsFoundation.PlayerChild52d8.Tests.csproj','-c','Release','-m:1'],cwd=root,capture_output=True,text=True,env=env)
  (root/'build.txt').write_text(build.stdout+build.stderr)
  if build.returncode:raise ValueError('mutant did not compile '+name+' '+str(build.returncode))
  run=subprocess.run([dotnet,'runtime/gs-foundation/player-child-52d8/bin/tests/Release/net8.0/GsFoundation.PlayerChild52d8.Tests.dll'],cwd=root,capture_output=True,text=True,env=env)
  (root/'test.txt').write_text(run.stdout+run.stderr)
  if run.returncode==0 or 'Unhandled exception. System.Exception:' not in run.stderr:raise ValueError('mutant not killed by assertion '+name)
  results.append(dict(name=name,buildExit=build.returncode,testExit=run.returncode,diagnostic=run.stderr.splitlines()[0]))
  print('PASS mutation:',name,run.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n')
 print('PASS:',len(results),'compiled behavioral mutants rejected')
if __name__=='__main__':main()
