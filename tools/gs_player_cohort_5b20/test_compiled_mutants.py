#!/usr/bin/env python3
"""Fresh, bounded source copies; builds mutated managed code, never native input."""
import argparse,hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 a=argparse.ArgumentParser();a.add_argument('--output',required=True,type=Path);args=a.parse_args();dest=args.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh output required; no deletion')
 deps=json.loads((ROOT/'docs/gs-foundation/player-cohort-5b20/evidence/delivery-whitelist.json').read_text())['dependencies']
 files=[r['path'] for r in deps]+[str(p.relative_to(ROOT)) for scope in ['server/GS/PlayerCohort5b20','tests/GsFoundation.PlayerCohort5b20','docs/gs-foundation/player-cohort-5b20'] for p in (ROOT/scope).rglob('*') if p.is_file()]
 source='server/GS/PlayerCohort5b20/Recovered_Player5b20Members.cs';original=(ROOT/source).read_text();results=[]
 mutations=[
 ('CLR zeros reported known','if((known![offset/64]&(1UL<<(offset%64)))==0)return default;','if((known![offset/64]&(1UL<<(offset%64)))==0)return new(Recovered_Player5b20ByteKind.Scalar,0,null);'),
 ('skip distinct vector reset','s.Store(w);s.constructionStores++;','if(w.Site!=0x53954c)s.Store(w);s.constructionStores++;'),
 ('wrong function identity slot','functions![w.Offset/16]=token;','functions![w.Offset/16]=Player5b20Facts.FunctionIdentities[0];'),
 ('skip actual scalar write','scalar![off]=w.Width>8?(byte)0:unchecked((byte)((ulong)w.Value>>(8*b)));','scalar![off]=0;'),
 ('cleanup only claims stores','foreach(var w in Player5b20Facts.Cleanup[profile]){Store(w);cleanupStores++;}','foreach(var w in Player5b20Facts.Cleanup[profile]){cleanupStores++;}'),
 ('wrong completed-member release order','for(int i=completed-1;i>=0;i--)','for(int i=0;i<completed;i++)'),
 ('missing retained-view lifetime','if(disposed)throw new ObjectDisposedException(nameof(Recovered_Player5b20Member));','if(disposed && profile<0)throw new ObjectDisposedException(nameof(Recovered_Player5b20Member));'),
 ('borrowed child disposes itself','if(ownedByCohort)throw new InvalidOperationException("NEW lifetime: dispose the owning cohort.");','if(ownedByCohort && profile<0)throw new InvalidOperationException("NEW lifetime: dispose the owning cohort.");')]

 for index,(name,before,after) in enumerate(mutations):
  if original.count(before)!=1:raise ValueError('mutation match '+name)
  root=dest/f'{index+1:02d}'
  for rel in dict.fromkeys(files):p=root/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,p)
  (root/source).write_text(original.replace(before,after))
  env=dict(os.environ);env['DOTNET_CLI_TELEMETRY_OPTOUT']='1';dotnet=env['DOTNET']
  build=subprocess.run([dotnet,'build','tests/GsFoundation.PlayerCohort5b20/GsFoundation.PlayerCohort5b20.Tests.csproj','-c','Release','-m:1'],cwd=root,capture_output=True,text=True,env=env)
  (root/'build.txt').write_text(build.stdout+build.stderr)
  if build.returncode:raise ValueError('mutant did not compile '+name+' '+str(build.returncode))
  run=subprocess.run([dotnet,'runtime/gs-foundation/player-cohort-5b20/bin/tests/Release/net8.0/GsFoundation.PlayerCohort5b20.Tests.dll'],cwd=root,capture_output=True,text=True,env=env)
  (root/'test.txt').write_text(run.stdout+run.stderr)
  if run.returncode==0 or 'Unhandled exception. System.Exception:' not in run.stderr:raise ValueError('mutant not killed by assertion '+name)
  results.append(dict(name=name,buildExit=build.returncode,testExit=run.returncode,diagnostic=run.stderr.splitlines()[0]))
  print('PASS mutation:',name,run.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n')
 print('PASS:',len(results),'compiled behavioral mutants rejected')
if __name__=='__main__':main()
