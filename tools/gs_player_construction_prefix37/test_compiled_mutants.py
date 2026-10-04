#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];SOURCE='server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs'
MUTANTS=[
 ('old34 silently extends to37','return Construct(globals,FixedPrefix.Calls34,null);','return Construct(globals,FixedPrefix.Calls37,null);'),
 ('new37 incorrectly stops at34','return Construct(globals,FixedPrefix.Calls37,null);','return Construct(globals,FixedPrefix.Calls34,null);'),
 ('wrong first added factory','34=>Recovered_Player87328Member.Recovered_ConstructAt4f2a98(),','34=>Recovered_Player87328Member.Recovered_ConstructAtA2491c(),'),
 ('same-self replaced by another root','Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(this)','Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(new New_PlayerConstructionPrefix(globals!,FixedPrefix.Calls33))'),
 ('old34 next-site overwritten','completed<PlayerPrefixSourceFacts.Calls.Length?PlayerPrefixSourceFacts.Calls[completed].Site:0x4d92d8','completed<34?PlayerPrefixSourceFacts.Calls[completed].Site:0x4d92d8'),
 ('37 published as34 stage','FixedPrefix.Calls37=>New_PlayerPrefixStage.PendingMemberAt4d92d8','FixedPrefix.Calls37=>New_PlayerPrefixStage.PendingMemberAt4d92a2'),
 ('last added member omitted from cleanup','for(int i=completed-1;i>=0;i--)','for(int i=Math.Min(completed-1,35);i>=0;i--)'),
 ('failed added member ownership discarded','catch(Exception e){(errors??=[]).Add(e);}','catch(Exception e){held[i]=null;(errors??=[]).Add(e);}'),
 ('new observations fabricated from zero','var b11=c.ObserveRelativeByte(r);','var b11=new Recovered_Player87328Byte(Recovered_Player87328ByteKind.Scalar,0,null,null,null);'),
 ('local disposal destroys shared rules','globals=null;closing=false;','globals?.Dispose();globals=null;closing=false;')]
def main():
 p=argparse.ArgumentParser();p.add_argument('--settings',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();d=a.output.resolve();d.relative_to((ROOT/'runtime').resolve())
 if d.exists():raise ValueError('fresh mutant directory required')
 d.mkdir(parents=True);root=d/'source';paths=[]
 for top in ['server','tests/GsFoundation.PlayerConstructionPrefix37']:
  paths.extend(p for p in (ROOT/top).rglob('*') if p.is_file() and p.suffix in ['.cs','.csproj'])
 paths.extend([ROOT/'docs/gs-foundation/momentum-specified/evidence/original-result.json',ROOT/'docs/gs-foundation/player-cohort-87328/evidence/contract.json'])
 for p in paths:
  q=root/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
 source=(ROOT/SOURCE).read_text()
 for name,before,after in MUTANTS:
  if source.count(before)!=1:raise ValueError('unique selector '+name)
 records=[]
 def run(label):
  b=subprocess.run([os.environ['DOTNET'],'build','tests/GsFoundation.PlayerConstructionPrefix37/GsFoundation.PlayerConstructionPrefix37.Tests.csproj','-c','Release','-m:1'],cwd=root,text=True,capture_output=True);(d/(label+'-build.txt')).write_text((b.stdout+b.stderr).replace(str(root),'<mutant>'))
  if b.returncode:raise ValueError('compilation failed '+label+'\n'+b.stdout[-1600:])
  t=subprocess.run([os.environ['DOTNET'],'runtime/gs-foundation/player-construction-prefix37/bin/tests/Release/net8.0/GsFoundation.PlayerConstructionPrefix37.Tests.dll',str(a.settings.resolve()),'docs/gs-foundation/momentum-specified/evidence/original-result.json','runtime/result.json'],cwd=root,text=True,capture_output=True);(d/(label+'-test.txt')).write_text((t.stdout+t.stderr).replace(str(root),'<mutant>'));return t
 t=run('baseline')
 if t.returncode:raise ValueError('baseline failed '+t.stderr[-1400:])
 records.append(dict(name='baseline',buildExit=0,testExit=0,diagnostic=t.stdout.strip()))
 try:
  for i,(name,before,after) in enumerate(MUTANTS,1):
   (root/SOURCE).write_text(source.replace(before,after,1));t=run(f'{i:02}')
   if t.returncode==0 or 'Unhandled exception.' not in t.stderr:raise ValueError('survived/nonbehavioral '+name)
   records.append(dict(name=name,buildExit=0,testExit=t.returncode,diagnostic=t.stderr.splitlines()[0]));print('PASS mutant:',name,flush=True)
 finally:(root/SOURCE).write_text(source)
 (d/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS: baseline and10 compiled behavioral mutants rejected')
if __name__=='__main__':main()
