#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];SOURCE='server/GS/PlayerChild872e8/Recovered_PlayerChild872e8.cs';FACTS='server/GS/PlayerChild872e8/Player872e8Facts.cs'
MUTANTS=[
 ('unknown bytes falsely zero',SOURCE,'return offset >= 40 ? Scalar(header.CountAt28, offset - 40) : default;','return offset >= 40 ? Scalar(header.CountAt28, offset - 40) : Scalar(0, 0);'),
 ('observation returns canned zero',SOURCE,'return Scalar(unchecked((uint)header.DwordAt08), offset - 8);','return Scalar(0, offset - 8);'),
 ('cleanup never reads actual root',SOURCE,'var root = header.RootAt10;','Recovered_TreeHeaderSentinel? root = null;'),
 ('refused cleanup loses held header',SOURCE,'var root = header.RootAt10;','tree = null; var root = header.RootAt10;'),
 ('lifetime read guard removed',SOURCE,'if (stage != New_Player872e8Stage.Live)','if ((int)stage < 0)'),
 ('NEW reference drop mislabeled source store',SOURCE,'cleanup = new(true, 1, 0, true, partialFailure);','cleanup = new(true, 1, 1, true, partialFailure);'),
 ('repeat dispose overwrites completed source cleanup',SOURCE,'if (stage == New_Player872e8Stage.Disposed) return;','_ = stage;'),
 ('original native call falsely names reused factory',FACTS,'new(0x4f42f3,0x4f6882)','new(0x4f42f3,0x4f3ebe)'),
 ('retained retry loses partial failure provenance',SOURCE,'partialFailure |= constructionFailed;','_ = constructionFailed;'),
 ('placement gap incorrectly represented',SOURCE,'if (offset >= RepresentedExtent) return default;','if (offset >= RepresentedExtent) return Scalar(0, 0);')]
def main():
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh directory required')
 dest.mkdir(parents=True);root=dest/'source';paths=[]
 for top in ('server','tests','docs'):
  paths.extend(p for p in (ROOT/top).rglob('*') if p.is_file())
 for p in paths:
  out=root/p.relative_to(ROOT);out.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,out)
 originals={p:(ROOT/p).read_text() for p in (SOURCE,FACTS)}
 for name,rel,before,after in MUTANTS:
  if originals[rel].count(before)!=1:raise ValueError('unique selector '+name)
 records=[]
 def run(label):
  command=[os.environ['DOTNET'],'build','tests/GsFoundation.PlayerChild872e8/GsFoundation.PlayerChild872e8.Tests.csproj','-c','Release','-m:1']
  b=subprocess.run(command,cwd=root,text=True,capture_output=True);(dest/(label+'-build.txt')).write_text((b.stdout+b.stderr).replace(str(root),'<mutant>'))
  if b.returncode:raise ValueError('compilation failed '+label+'\n'+b.stdout[-1700:])
  t=subprocess.run([os.environ['DOTNET'],'runtime/gs-foundation/player-child-872e8/bin/tests/Release/net8.0/GsFoundation.PlayerChild872e8.Tests.dll'],cwd=root,text=True,capture_output=True);(dest/(label+'-test.txt')).write_text((t.stdout+t.stderr).replace(str(root),'<mutant>'));return b,t
 b,t=run('baseline')
 if t.returncode:raise ValueError('baseline failed '+t.stderr[-1700:])
 records.append(dict(name='baseline',buildExit=0,testExit=0,diagnostic=t.stdout.strip()))
 try:
  for i,(name,rel,before,after) in enumerate(MUTANTS,1):
   for p,s in originals.items():(root/p).write_text(s)
   (root/rel).write_text(originals[rel].replace(before,after,1));b,t=run(f'{i:02}')
   if t.returncode==0 or 'Unhandled exception.' not in t.stderr:raise ValueError('survived/nonbehavioral '+name)
   records.append(dict(name=name,buildExit=0,testExit=t.returncode,diagnostic=t.stderr.splitlines()[0]));print('PASS mutant:',name,flush=True)
 finally:
  for p,s in originals.items():(root/p).write_text(s)
 (dest/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS: baseline and10 compiled behavioral mutants; serial isolated source tree')
if __name__=='__main__':main()
