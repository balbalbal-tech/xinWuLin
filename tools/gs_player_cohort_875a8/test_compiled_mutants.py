#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];MEMBER='server/GS/PlayerCohort875a8/Recovered_Player875a8Members.cs';GROUP='server/GS/PlayerCohort875a8/New_OwnedPlayer875a8Members.cs'
MUTANTS=[
 ('four clear calls reduced to three',MEMBER,'for(int i=0;i<4;i++)','for(int i=0;i<3;i++)'),
 ('one source clear shortened',MEMBER,'Array.Clear(s.raw,i*0x2588,0x2588);','Array.Clear(s.raw,i*0x2588,0x2587);'),
 ('all raw bytes prematurely known',MEMBER,'s.knownRawSegments|=1<<i;','s.knownRawSegments=31;'),
 ('final counter wrong',MEMBER,'WriteUInt32LittleEndian(s.raw.AsSpan(0x9620,4),0)','WriteUInt32LittleEndian(s.raw.AsSpan(0x9620,4),1)'),
 ('unknown placement bytes fabricated zero',MEMBER,'if(offset>=RepresentedExtent)return default;','if(offset>=RepresentedExtent)return Scalar(0);'),
 ('wrong saved function identity',MEMBER,'s.functions[i]=Player875a8Facts.Functions[i];','s.functions[i]=Player875a8Facts.Functions[(i+1)%22];'),
 ('source identities made callable',MEMBER,'public bool NativeCallable => false;','public bool NativeCallable => true;'),
 ('circular source read replaced by self',MEMBER,'var next=h.LinkAt00;','var next=h.Sentinel;'),
 ('failed circular owner discarded',MEMBER,'var next=h.LinkAt00;','circular=null;var next=h.LinkAt00;'),
 ('tree root read replaced by null',MEMBER,'var root=t.RootAt10;','Recovered_TreeHeaderSentinel? root=null;'),
 ('vector capacity read replaced by null',MEMBER,'var capacity=header.PointerAt10;','object? capacity=null;'),
 ('actual byte release clear skipped',MEMBER,'Array.Clear(raw);cleared+=raw.Length;','_ = raw;cleared+=raw.Length;'),
 ('saved function references not cleared',MEMBER,'Array.Clear(functions);functions=null;','_ = functions;functions=null;'),
 ('cohort cleanup order reversed',GROUP,'for (int i = completed - 1; i >= 0; i--)','for (int i = 0; i < completed; i++)')]

def main():
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);a=p.parse_args();d=a.output.resolve();d.relative_to((ROOT/'runtime').resolve())
 if d.exists():raise ValueError('fresh directory required')
 d.mkdir(parents=True);root=d/'source'
 for top in ['server','tests/GsFoundation.PlayerCohort875a8','docs/gs-foundation/player-cohort-875a8/evidence']:
  for p in (ROOT/top).rglob('*'):
   if p.is_file():q=root/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
 originals={rel:(ROOT/rel).read_text() for rel in [MEMBER,GROUP]}
 for name,rel,before,after in MUTANTS:
  if originals[rel].count(before)!=1:raise ValueError('unique selector '+name)
 records=[]
 def run(label):
  b=subprocess.run([os.environ['DOTNET'],'build','tests/GsFoundation.PlayerCohort875a8/GsFoundation.PlayerCohort875a8.Tests.csproj','-c','Release','-m:1'],cwd=root,text=True,capture_output=True);(d/(label+'-build.txt')).write_text((b.stdout+b.stderr).replace(str(root),'<mutant>'))
  if b.returncode:raise ValueError('compilation failed '+label+'\n'+b.stdout[-1600:])
  t=subprocess.run([os.environ['DOTNET'],'runtime/gs-foundation/player-cohort-875a8/bin/tests/Release/net8.0/GsFoundation.PlayerCohort875a8.Tests.dll'],cwd=root,text=True,capture_output=True);(d/(label+'-test.txt')).write_text((t.stdout+t.stderr).replace(str(root),'<mutant>'));return t
 t=run('baseline')
 if t.returncode:raise ValueError('baseline failed '+t.stderr[-1400:])
 records.append(dict(name='baseline',buildExit=0,testExit=0,diagnostic=t.stdout.strip()))
 try:
  for i,(name,rel,before,after) in enumerate(MUTANTS,1):
   for f,s in originals.items():(root/f).write_text(s)
   (root/rel).write_text(originals[rel].replace(before,after,1));t=run(f'{i:02}')
   if t.returncode==0 or 'Unhandled exception.' not in t.stderr:raise ValueError('survived/nonbehavioral '+name)
   records.append(dict(name=name,buildExit=0,testExit=t.returncode,diagnostic=t.stderr.splitlines()[0]));print('PASS mutant:',name,flush=True)
 finally:
  for f,s in originals.items():(root/f).write_text(s)
 (d/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS: baseline and',len(MUTANTS),'compiled behavioral mutants rejected')
if __name__=='__main__':main()
