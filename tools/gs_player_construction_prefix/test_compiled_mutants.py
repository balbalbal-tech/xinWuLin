#!/usr/bin/env python3
"""Bounded behavioral negatives for this composition only; shared source stays unchanged."""
import argparse,hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
SOURCE='server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs'
PROJECT='tests/GsFoundation.PlayerConstructionPrefix/GsFoundation.PlayerConstructionPrefix.Tests.csproj'
DLL='runtime/gs-foundation/player-construction-prefix/bin/tests/Release/net8.0/GsFoundation.PlayerConstructionPrefix.Tests.dll'
MUTANTS=[
 ('later constructor moved ahead of momentum',
  '29=>globals!.Recovered_ConstructAtA8d350(),\n  30=>Recovered_Player87220Member.Recovered_ConstructAt4e8970(),',
  '29=>Recovered_Player87220Member.Recovered_ConstructAt4e8970(),\n  30=>globals!.Recovered_ConstructAtA8d350(),'),
 ('wrong final tree factory',
  '31=>Recovered_Player87220Member.Recovered_ConstructAt4f4248(),',
  '31=>Recovered_Player87220Member.Recovered_ConstructAt4f2db6(),'),
 ('child268 receives different prefix owner',
  'Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(this)',
  'Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(new New_PlayerConstructionPrefix(globals!))'),
 ('derived vptr not written', 's.playerVptr=true;', 's.playerVptr=false;'),
 ('derived vptr written before base call returns',
  's.held[i]=s.ConstructOne(i);', 'if(i==0)s.playerVptr=true;s.held[i]=s.ConstructOne(i);'),
 ('actual cleanup skipped', 'if(child is IDisposable d)d.Dispose();', 'if(child is IDisposable d)_=d;'),
 ('cleanup in forward order', 'for(int i=completed-1;i>=0;i--)', 'for(int i=0;i<completed;i++)'),
 ('failed child reference discarded',
  'catch(Exception e){(errors??=[]).Add(e);}', 'catch(Exception e){held[i]=null;(errors??=[]).Add(e);}'),
 ('cleanup stops at first exception',
  'catch(Exception e){(errors??=[]).Add(e);}', 'catch(Exception e){(errors??=[]).Add(e);break;}'),
 ('borrowed shared owner disposed locally', 'globals=null;closing=false;', 'globals?.Dispose();globals=null;closing=false;'),
 ('unknown hole advertised as zero', 'if(r>=call.RepresentedExtent)return default;', 'if(r>=call.RepresentedExtent)return Scalar(0);'),
 ('momentum observation fabricates constructor bytes',
  'case Recovered_KPlayerMomentum c:return Scalar(c.ObserveLogicalByte(r).Value);',
  'case Recovered_KPlayerMomentum c:_=c;return Scalar((byte)(r==12?10:0));'),
 ('operation and cleanup error order reversed',
  'operation,cleanup);', 'cleanup,operation);'),
 ('prefix lifetime guard removed',
  'void Live(){if(stage is New_PlayerPrefixStage.Disposed or New_PlayerPrefixStage.CleanupIncomplete||closing)throw new ObjectDisposedException(nameof(New_PlayerConstructionPrefix));}',
  'void Live(){}')]
def main():
 p=argparse.ArgumentParser();p.add_argument('--settings',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh mutant directory required')
 original=(ROOT/SOURCE).read_text()
 for name,before,after in MUTANTS:
  if original.count(before)!=1:raise ValueError('unique selector '+name)
 dest.mkdir(parents=True);root=dest/'source';files=[]
 for top in ('server/GS','tests/GsFoundation.PlayerConstructionPrefix'):
  files.extend(str(p.relative_to(ROOT)) for p in (ROOT/top).rglob('*') if p.is_file() and p.suffix in ('.cs','.csproj'))
 files.append('docs/gs-foundation/momentum-specified/evidence/original-result.json')
 for rel in files:
  q=root/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/rel,q)
 dn=os.environ['DOTNET'];records=[]
 def run(label):
  b=subprocess.run([dn,'build',PROJECT,'-c','Release','-m:1'],cwd=root,text=True,capture_output=True)
  (dest/(label+'-build.txt')).write_text((b.stdout+b.stderr).replace(str(root),'<mutant>'))
  if b.returncode:raise ValueError('compilation failed '+label+'\n'+b.stdout[-2000:])
  t=subprocess.run([dn,DLL,str(a.settings.resolve()),'docs/gs-foundation/momentum-specified/evidence/original-result.json','runtime/result.json'],cwd=root,text=True,capture_output=True)
  (dest/(label+'-test.txt')).write_text((t.stdout+t.stderr).replace(str(root),'<mutant>'))
  return b,t
 b,t=run('baseline')
 if t.returncode:raise ValueError('baseline behavior failed '+t.stderr[-1600:])
 records.append(dict(name='baseline',buildExit=b.returncode,testExit=t.returncode,diagnostic=t.stdout.strip()))
 try:
  for i,(name,before,after) in enumerate(MUTANTS,1):
   (root/SOURCE).write_text(original.replace(before,after,1));b,t=run(f'{i:02}')
   if t.returncode==0 or 'Unhandled exception.' not in t.stderr:raise ValueError('survived or nonbehavioral failure '+name)
   records.append(dict(name=name,sourceSha256=hashlib.sha256((root/SOURCE).read_bytes()).hexdigest(),buildExit=b.returncode,testExit=t.returncode,diagnostic=t.stderr.splitlines()[0]));print('PASS mutant:',name,flush=True)
 finally:(root/SOURCE).write_text(original)
 (dest/'results.json').write_text(json.dumps(records,indent=2)+'\n');print(f'PASS: baseline and {len(MUTANTS)} compiled behavioral mutants; one serial isolated tree, unchanged dependencies')
if __name__=='__main__':main()
