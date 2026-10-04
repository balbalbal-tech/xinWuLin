#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
V='server/GS/VfsPackOpen/New_ClosedGsVfs.cs';B='server/GS/PackageMemberCache/Recovered_PackageMemberDescriptorBridge.cs'
MUTANTS=[
 ('all-miss hint not stored',B,[('if(destination is not null)destination.Hint=checked((short)hint);','if(destination is not null&&hint>=0)destination.Hint=checked((short)hint);')]),
 ('warm origin incorrectly uses requested archive',B,[('destination.PackageIndex=checked((short)s.PackageIndex);','destination.PackageIndex=checked((short)packageIndex);')]),
 ('cold cursor cleared before length',B,[('destination.Length=entry.DecodedSize;','destination.Cursor=0;destination.Length=entry.DecodedSize;')]),
 ('hot cursor cleared before directory',B,[('destination.DirectoryIndex=s.DirectoryIndex;','destination.Cursor=0;destination.DirectoryIndex=s.DirectoryIndex;')]),
 ('metadata decodes too early',B,[('int directory=archive.Entries.IndexOf(entry);','_ = archive.Extract(entry);int directory=archive.Entries.IndexOf(entry);')]),
 ('origin uses first mount instead of selected descriptor',V,[('var chosen=mounts[selected.PackageIndex];','var chosen=mounts[0];')]),
 ('package copy overwrites unwritten target padding',V,[('d.Length=s.Length;At("pack-move-d18",dst);','dst.PaddingAt1c=src.PaddingAt1c;d.Length=s.Length;At("pack-move-d18",dst);')]),
 ('moved source hint retained instead of cleared',V,[('s.Hint=0;At("pack-source-hint",src);','At("pack-source-hint",src);')]),
 ('moved source directory not cleared',V,[('s.DirectoryIndex=0;At("pack-source-directory",src);','s.DirectoryIndex=123;At("pack-source-directory",src);')]),
 ('Close clears retained directory',V,[('d.Id=0;At("pack-close-id",b);','d.DirectoryIndex=-9;d.Id=0;At("pack-close-id",b);')]),
 ('Read substitutes materialized requested count',V,[('if(b.Package)return cache.Recovered_ReadAtF831b0(b.Descriptor!,destination,requested);','if(b.Package){cache.Recovered_ReadAtF831b0(b.Descriptor!,destination,requested);return requested;}')]),
 ('release incorrectly disposes global cache',V,[('active.Remove(b);lease.Released=true;','cache.Dispose();active.Remove(b);lease.Released=true;')]),
 ('lowercase matching disabled',V,[('if(lower[i] is >=65 and <=90)lower[i]+=32;','if(lower[i]==255)lower[i]+=0;')]),
 ('same-byte lowercase retry skipped',V,[('At("loose-lowercase-attempt",temp);found=loose.TryGetValue(openedHex,out entry);','if(!lower.AsSpan().SequenceEqual(normalized))At("loose-lowercase-attempt",temp);found=loose.TryGetValue(openedHex,out entry);')]),
 ('Length does not restore prior position',V,[('h.Position=saved;At("loose-length-restore",b);','At("loose-length-restore",b);')]),
 ('loose unread target tail zero-filled',V,[('bytes.AsSpan(h.Position,n).CopyTo(destination);','destination.Clear();bytes.AsSpan(h.Position,n).CopyTo(destination);')]),
 ('loose cursor moves by requested length',V,[('h.Position=checked(h.Position+n);','h.Position=checked(h.Position+requested);')]),
 ('shared uncommitted handle counted twice',V,[('if(b.Handle.Entry is not null){b.Handle.Drop();handles--;}','{b.Handle.Drop();handles--;}')]),
 ('namespace does not scrub retained backing',V,[('Array.Clear(e.Bytes);e.Bytes=null;','e.Bytes=null;')]),
 ('namespace does not drop retained entry backing',V,[('Array.Clear(e.Bytes);e.Bytes=null;','Array.Clear(e.Bytes);')]),
 ('retained views ignore generation',V,[('b.Generation!=generation||','')]),
 ('package mode initializer omitted',V,[('packageRecycleMode=1;for(int i=0;i<4;i++)packSlots[i]=null;','packageRecycleMode=0;for(int i=0;i<4;i++)packSlots[i]=null;')]),
 ('full recycle skips deleting destructor',V,[('Destroy(candidate);}','EmergencyRetire(candidate);}')]),
 ('partial popped destination leaks',V,[('EmergencyRetire(destination??LastDestinationForTest);','EmergencyRetire(destination);')])]
def main():
 p=argparse.ArgumentParser();p.add_argument('--settings',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh mutant directory required')
 files=[str(p.relative_to(ROOT)) for scope in ['server/GS/Pak','server/GS/Files','server/GS/PackageMemberCache','server/GS/VfsPackOpen','tests/GsFoundation.VfsPackOpen'] for p in (ROOT/scope).glob('*') if p.suffix in ['.cs','.csproj']]
 for name,rel,reps in MUTANTS:
  text=(ROOT/rel).read_text()
  for before,after in reps:
   if text.count(before)!=1:raise ValueError('non-unique selector '+name+': '+before)
 results=[]
 for i,(name,rel,reps) in enumerate(MUTANTS):
  root=dest/f'{i+1:02d}'
  for f in files:q=root/f;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/f,q)
  text=(root/rel).read_text()
  for before,after in reps:text=text.replace(before,after,1)
  (root/rel).write_text(text);dn=os.environ['DOTNET'];b=subprocess.run([dn,'build','tests/GsFoundation.VfsPackOpen/GsFoundation.VfsPackOpen.Tests.csproj','-c','Release','-m:1'],cwd=root,text=True,capture_output=True);(root/'build.txt').write_text(b.stdout+b.stderr)
  if b.returncode:raise ValueError('mutant compile '+name+'\n'+b.stdout[-1200:])
  t=subprocess.run([dn,'runtime/gs-foundation/vfs-pack-open/bin/tests/Release/net8.0/GsFoundation.VfsPackOpen.Tests.dll',str(a.settings.resolve()),'runtime/result.json'],cwd=root,text=True,capture_output=True);(root/'test.txt').write_text(t.stdout+t.stderr)
  if t.returncode==0:raise ValueError('SURVIVED '+name)
  # Some mutants intentionally break a concrete lifecycle call before a later assertion; tests
  # must fail with a managed unhandled exception, never a compiler/loader/crash-only failure.
  if 'Unhandled exception.' not in t.stderr:raise ValueError('not a managed behavioral failure '+name)
  results.append(dict(name=name,buildExit=b.returncode,testExit=t.returncode,diagnostic=t.stderr.splitlines()[0]));print('PASS mutant:',name,t.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n');print(f'PASS: {len(results)} compiled mutants rejected by managed behavior tests')
if __name__=='__main__':main()
