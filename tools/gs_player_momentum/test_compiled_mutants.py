#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];G='server/GS/PlayerMomentum/Recovered_PlayerMomentum.cs';S='server/GS/MomentumSpecified/New_MomentumSpecified.cs'
MUTANTS=[
 ('gate compares only zero',G,'if(attempt!=1)','if(attempt==0)'),
 ('flag written before helper',G,'LoadAtA8d3d4();normalLoaderReturns++;','attempt=1;LoadAtA8d3d4();normalLoaderReturns++;'),
 ('normal null does not set flag',G,'attempt=1;flagStores++;','if(lastFileLoadReturnedNull==false)attempt=1;flagStores++;'),
 ('local write precedes gate',G,'At(New_PlayerMomentumStage.ReadAttempt,member);','member.StoreNull();At(New_PlayerMomentumStage.ReadAttempt,member);'),
 ('actual INI Release skipped',G,'try{ini.Dispose();ini=null;At(New_PlayerMomentumStage.HolderReleased);}','try{ini=null;At(New_PlayerMomentumStage.HolderReleased);}'),
 ('failed INI emergency drain skipped',G,'ini.New_DrainUnpublishedLease(pool);','_ = pool;'),
 ('shared strict refusal swallowed',S,'catch(Exception error){failure=error.Message;stage=New_MomentumSpecifiedStage.Stopped;throw;}','catch(Exception error){failure=error.Message;stage=New_MomentumSpecifiedStage.Stopped;return;}'),
 ('source section reset omitted',S,'section=0; // a8d631:','// a8d631:'),
 ('old section index used for mapping',S,'worlds.Store(entry,vector!.Count-1);','worlds.Store(entry,section);'),
 ('General reconstructed instead of retained',S,'sharedBusy=true;section=-1;','general!.Dispose();general=New_OwnedMomentumGeneralRule.Recovered_ConstructAtA940d0();sharedBusy=true;section=-1;'),
 ('shared prefix vector reset on retry',S,'sharedBusy=true;section=-1;','vector!.Dispose();vector=new();sharedBusy=true;section=-1;'),
 ('terminal old policy incorrectly forbids shared retry',S,'ArgumentNullException.ThrowIfNull(ini);Live();','ArgumentNullException.ThrowIfNull(ini);Live();if(stage==New_MomentumSpecifiedStage.Stopped)throw new InvalidOperationException("wrong terminal shared profile");'),
 ('failed per-call temporary retained physically',S,'if(temporary is not null){Array.Clear(temporary);temporary=null;temporaryKnown=0;}\n            sharedBusy=false;','if(temporary is not null){temporary=null;temporaryKnown=0;}\n            sharedBusy=false;'),
 ('diagnostic records facts without prefix copy',G,'"Failed to load file: "u8.CopyTo(diagnostic);','_ = diagnostic;'),
 ('diagnostic extent changed',G,'diagnostic=new byte[50];','diagnostic=new byte[51];'),
 ('local plusC loses ten',G,'member.StoreDword(12,10);','member.StoreDword(12,0);'),
 ('memset incorrectly covers whole local object',G,'Array.Clear(backing!,28,24);','Array.Clear(backing!,0,52);'),
 ('CLR zeros incorrectly become source known',G,'backing=new byte[52];known=0;','backing=new byte[52];known=(1UL<<52)-1;'),
 ('failed local allocation not actually disposed',G,'member?.Dispose();throw;','throw;'),
 ('local member incorrectly owns shared state',G,'known=0;globals=null;','known=0;globals?.Dispose();globals=null;'),
 ('shared diagnostic backing not dropped',G,'Array.Clear(diagnostic);diagnostic=null;','Array.Clear(diagnostic);'),
 ('cleanup error incorrectly becomes normal return',G,'if(releaseError is not null)ExceptionDispatchInfo.Capture(releaseError).Throw();','if(releaseError is not null)_ = releaseError;')]
def main():
 p=argparse.ArgumentParser();p.add_argument('--settings',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh mutant directory required')
 files=[str(p.relative_to(ROOT)) for p in (ROOT/'server/GS').rglob('*') if p.is_file() and p.suffix in ['.cs','.csproj']]+['tests/GsFoundation.PlayerMomentum/Program.cs','tests/GsFoundation.PlayerMomentum/GsFoundation.PlayerMomentum.Tests.csproj','docs/gs-foundation/momentum-specified/evidence/original-result.json']
 for name,rel,before,after in MUTANTS:
  if (ROOT/rel).read_text().count(before)!=1:raise ValueError('unique selector '+name)
 records=[]
 for i,(name,rel,before,after) in enumerate(MUTANTS):
  root=dest/f'{i+1:02d}'
  for f in files:q=root/f;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/f,q)
  q=root/rel;q.write_text(q.read_text().replace(before,after,1));dn=os.environ['DOTNET']
  b=subprocess.run([dn,'build','tests/GsFoundation.PlayerMomentum/GsFoundation.PlayerMomentum.Tests.csproj','-c','Release','-m:1'],cwd=root,text=True,capture_output=True);(root/'build.txt').write_text(b.stdout+b.stderr)
  if b.returncode:raise ValueError('mutant compilation '+name+'\n'+b.stdout[-1400:])
  t=subprocess.run([dn,'runtime/gs-foundation/player-momentum/bin/tests/Release/net8.0/GsFoundation.PlayerMomentum.Tests.dll',str(a.settings.resolve()),'docs/gs-foundation/momentum-specified/evidence/original-result.json','runtime/result.json'],cwd=root,text=True,capture_output=True);(root/'test.txt').write_text(t.stdout+t.stderr)
  if t.returncode==0 or 'Unhandled exception.' not in t.stderr:raise ValueError('survived or non-behavioral failure '+name)
  records.append(dict(name=name,buildExit=b.returncode,testExit=t.returncode,diagnostic=t.stderr.splitlines()[0]));print('PASS mutant:',name,t.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(records,indent=2)+'\n');print(f'PASS: {len(records)} compiled behavioral mutants rejected')
if __name__=='__main__':main()
