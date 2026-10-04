#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];MEMBER='server/GS/PlayerCohort87328/Recovered_Player87328Members.cs';GROUP='server/GS/PlayerCohort87328/New_OwnedPlayer87328Members.cs'
MUTANTS=[
 ('unknown KAntiPlugin+08 falsely initialized',MEMBER,'s.vptr = 0x1c20d70;','s.vptr = 0x1c20d70; s.pointer08Known = true;'),
 ('wrong source vptr identity',MEMBER,'s.vptr = 0x1c20d70;','s.vptr = 0x1c20d60;'),
 ('original cleanup null write omitted',MEMBER,'pointer08 = null; pointer08Known = true; cleanupWrites = 2;','_ = pointer08; pointer08Known = true; cleanupWrites = 2;'),
 ('circular cleanup reads canned self',MEMBER,'var next = h.LinkAt00;','var next = h.Sentinel;'),
 ('failed header ownership discarded',MEMBER,'var next = h.LinkAt00;','header = null; var next = h.LinkAt00;'),
 ('nonfresh instances accepted without actual cleanup',MEMBER,'if (instance is not null) throw','if (profile < 0 && instance is not null) throw'),
 ('creator identity falsely declared callable',MEMBER,'public bool NativeCallable => false;','public bool NativeCallable => true;'),
 ('actual byte cleanup skipped',MEMBER,'Array.Clear(bytes); cleared = bytes.Length;','_ = bytes; cleared = bytes.Length;'),
 ('reference array cleanup skipped',MEMBER,'Array.Clear(functions); functions = null;','_ = functions; functions = null;'),
 ('cohort cleanup order forward',GROUP,'for (int i = completed - 1; i >= 0; i--)','for (int i = 0; i < completed; i++)')]
def main():
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);a=p.parse_args();d=a.output.resolve();d.relative_to((ROOT/'runtime').resolve())
 if d.exists():raise ValueError('fresh directory required')
 d.mkdir(parents=True);root=d/'source'
 for top in ['server','tests/GsFoundation.PlayerCohort87328','docs/gs-foundation/player-cohort-87328/evidence']:
  for p in (ROOT/top).rglob('*'):
   if p.is_file():q=root/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
 originals={rel:(ROOT/rel).read_text() for rel in [MEMBER,GROUP]}
 for name,rel,before,after in MUTANTS:
  if originals[rel].count(before)!=1:raise ValueError('unique selector '+name)
 records=[]
 def run(label):
  b=subprocess.run([os.environ['DOTNET'],'build','tests/GsFoundation.PlayerCohort87328/GsFoundation.PlayerCohort87328.Tests.csproj','-c','Release','-m:1'],cwd=root,text=True,capture_output=True);(d/(label+'-build.txt')).write_text((b.stdout+b.stderr).replace(str(root),'<mutant>'))
  if b.returncode:raise ValueError('compilation failed '+label+'\n'+b.stdout[-1600:])
  t=subprocess.run([os.environ['DOTNET'],'runtime/gs-foundation/player-cohort-87328/bin/tests/Release/net8.0/GsFoundation.PlayerCohort87328.Tests.dll'],cwd=root,text=True,capture_output=True);(d/(label+'-test.txt')).write_text((t.stdout+t.stderr).replace(str(root),'<mutant>'));return t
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
 (d/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS: baseline and10 compiled behavioral mutants rejected')
if __name__=='__main__':main()
