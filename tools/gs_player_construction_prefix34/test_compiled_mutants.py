#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];SOURCE='server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs'
MUTANTS=[
 ('old factory silently extended','return Construct(globals,false,null);','return Construct(globals,true,null);'),
 ('new factory incorrectly stops at33','return Construct(globals,true,null);','return Construct(globals,false,null);'),
 ('new source call skipped','33=>Recovered_PlayerChild872e8.Recovered_ConstructAt4f42e0(),','33=>Recovered_Player87220Member.Recovered_ConstructAt4f4248(),'),
 ('same-self replaced by separate root','Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(this)','Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(new New_PlayerConstructionPrefix(globals!,false))'),
 ('old call history next site upgraded incorrectly','completed<PlayerPrefixSourceFacts.Calls.Length?PlayerPrefixSourceFacts.Calls[completed].Site:0x4d92a2','completed<33?PlayerPrefixSourceFacts.Calls[completed].Site:0x4d92a2'),
 ('new pending stage claims old stop','s.stage=includeChild872e8?New_PlayerPrefixStage.PendingMemberAt4d92a2:New_PlayerPrefixStage.PendingMemberAt4d9290;','s.stage=New_PlayerPrefixStage.PendingMemberAt4d9290;'),
 ('last held member never cleaned','for(int i=completed-1;i>=0;i--)','for(int i=Math.Min(completed-1,32);i>=0;i--)'),
 ('failed last resource reference discarded','catch(Exception e){(errors??=[]).Add(e);}','catch(Exception e){held[i]=null;(errors??=[]).Add(e);}'),
 ('new member observation fabricates source zero','var b10=c.ObserveRelativeByte(r);','var b10=new Recovered_Player872e8Byte(Recovered_Player872e8ByteKind.Scalar,0,null);'),
 ('borrowed rules destroyed by local dispose','globals=null;closing=false;','globals?.Dispose();globals=null;closing=false;')]
def main():
 p=argparse.ArgumentParser();p.add_argument('--settings',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh mutant directory required')
 dest.mkdir(parents=True);root=dest/'source';paths=[]
 for top in ['server','tests/GsFoundation.PlayerConstructionPrefix34']:
  paths.extend(p for p in (ROOT/top).rglob('*') if p.is_file() and p.suffix in ['.cs','.csproj'])
 paths.append(ROOT/'docs/gs-foundation/momentum-specified/evidence/original-result.json')
 for p in paths:
  q=root/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
 source=(ROOT/SOURCE).read_text()
 for name,before,after in MUTANTS:
  if source.count(before)!=1:raise ValueError('unique selector '+name)
 records=[]
 def run(label):
  b=subprocess.run([os.environ['DOTNET'],'build','tests/GsFoundation.PlayerConstructionPrefix34/GsFoundation.PlayerConstructionPrefix34.Tests.csproj','-c','Release','-m:1'],cwd=root,text=True,capture_output=True);(dest/(label+'-build.txt')).write_text((b.stdout+b.stderr).replace(str(root),'<mutant>'))
  if b.returncode:raise ValueError('mutant compilation '+label+'\n'+b.stdout[-1600:])
  t=subprocess.run([os.environ['DOTNET'],'runtime/gs-foundation/player-construction-prefix34/bin/tests/Release/net8.0/GsFoundation.PlayerConstructionPrefix34.Tests.dll',str(a.settings.resolve()),'docs/gs-foundation/momentum-specified/evidence/original-result.json','runtime/result.json'],cwd=root,text=True,capture_output=True);(dest/(label+'-test.txt')).write_text((t.stdout+t.stderr).replace(str(root),'<mutant>'));return b,t
 b,t=run('baseline')
 if t.returncode:raise ValueError('baseline failed '+t.stderr[-1600:])
 records.append(dict(name='baseline',buildExit=0,testExit=0,diagnostic=t.stdout.strip()))
 try:
  for i,(name,before,after) in enumerate(MUTANTS,1):
   (root/SOURCE).write_text(source.replace(before,after,1));b,t=run(f'{i:02}')
   if t.returncode==0 or 'Unhandled exception.' not in t.stderr:raise ValueError('survived/nonbehavioral '+name)
   records.append(dict(name=name,buildExit=0,testExit=t.returncode,diagnostic=t.stderr.splitlines()[0]));print('PASS mutant:',name,flush=True)
 finally:(root/SOURCE).write_text(source)
 (dest/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS: baseline and10 compiled behavioral mutants rejected')
if __name__=='__main__':main()
