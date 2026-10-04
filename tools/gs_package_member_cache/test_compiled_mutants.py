#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh mutant output required')
 source='server/GS/PackageMemberCache/Recovered_PackageMemberCache.cs';old=(ROOT/source).read_text()
 files=[str(p.relative_to(ROOT)) for scope in ['server/GS/Pak','server/GS/PackageMemberCache','tests/GsFoundation.PackageMemberCache'] for p in (ROOT/scope).glob('*') if p.suffix in ['.cs','.csproj']]
 mutations=[
 ('metadata selection decodes before Read',[('int directory=archive.Entries.IndexOf(entry);','_ = archive.Extract(entry);int directory=archive.Entries.IndexOf(entry);')]),
 ('initial flag store omitted',[('gate=new object();initializeFlag=1;','gate=new object();initializeFlag=0;')]),
 ('initial package index invented minus1',[('new PackageCacheSlot()).ToArray()','new PackageCacheSlot{PackageIndex=-1}).ToArray()')]),
 ('warm cache keyed by requested archive instead of ID',[('if(hint>=0){var s=slots[hint];','if(hint>=0&&slots[hint].PackageIndex==packageIndex){var s=slots[hint];')]),
 ('hit usage reset missing',[('slots[hint].Usage=uint.MaxValue;','slots[hint].Usage=0;'),('slots[i].Usage=uint.MaxValue;','slots[i].Usage=0;')]),
 ('full-cache ties choose later slot',[('slots[i].Usage<slots[selected].Usage','slots[i].Usage<=slots[selected].Usage')]),
 ('usage decrement wraps zero',[('if(slots[i].Usage!=0)slots[i].Usage--;','unchecked{slots[i].Usage--;}')]),
 ('source Clear destroys retained directory ordinal',[('s.Id=0;At("clear-id");','s.DirectoryIndex=0;s.Id=0;At("clear-id");')]),
 ('decoded pending backing leaked on insertion failure',[('if(pending is not null){Drop(pending);pending=null;}\n    if(inserting)','if(pending is not null){pending=null;}\n    if(inserting)')]),
 ('partial publication accepted as reusable',[('if(inserting)terminal=true;','if(inserting)terminal=false;')]),
 ('package mismatch ignored',[('slot.PackageIndex!=member.PackageIndex||','')]),
 ('cursor advances by request instead of copied count',[('member.Cursor=checked(member.Cursor+length);','member.Cursor=checked(member.Cursor+requested);')]),
 ('unread target tail silently zero filled',[('slot.Data.Bytes.AsSpan(member.Cursor,length).CopyTo(destination);','destination.Clear();slot.Data.Bytes.AsSpan(member.Cursor,length).CopyTo(destination);')]),
 ('package EOF uses local-buffer requested-count behavior',[('At("eof-cursor-length",member);return 0;','At("eof-cursor-length",member);return requested;')]),
 ('member release wrongly clears cache',[('m.Released=true;','if(m.Hint>=0)ClearSlot(m.Hint);m.Released=true;')]),
 ('freed backing not physically cleared',[('Array.Clear(b.Bytes);b.Bytes=null;','b.Bytes=null;')]),
 ('shutdown leaves actual count',[('count=0;At("shutdown-count-zero");','At("shutdown-count-zero");')]),
 ('shutdown leaves actual initialized flag',[('initializeFlag=0;At("shutdown-flag-zero");','At("shutdown-flag-zero");')])]
 for name,reps in mutations:
  for before,after in reps:
   if old.count(before)!=1:raise ValueError('unique selector '+name+' '+before)
 results=[]
 for i,(name,reps) in enumerate(mutations):
  root=dest/f'{i+1:02d}'
  for rel in files:q=root/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/rel,q)
  text=old
  for before,after in reps:text=text.replace(before,after,1)
  (root/source).write_text(text);dn=os.environ['DOTNET'];b=subprocess.run([dn,'build','tests/GsFoundation.PackageMemberCache/GsFoundation.PackageMemberCache.Tests.csproj','-c','Release','-m:1'],cwd=root,text=True,capture_output=True);(root/'build.txt').write_text(b.stdout+b.stderr)
  if b.returncode:raise ValueError('mutant compile '+name)
  t=subprocess.run([dn,'runtime/gs-foundation/package-member-cache/bin/tests/Release/net8.0/GsFoundation.PackageMemberCache.Tests.dll',str(a.settings.resolve()),'runtime/result.json'],cwd=root,text=True,capture_output=True);(root/'test.txt').write_text(t.stdout+t.stderr)
  if t.returncode==0 or 'Unhandled exception. System.Exception:' not in t.stderr:raise ValueError('not assertion-killed '+name+'\n'+t.stderr[:700])
  results.append(dict(name=name,buildExit=b.returncode,testExit=t.returncode,diagnostic=t.stderr.splitlines()[0]));print('PASS mutant:',name,t.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n');print(f'PASS:{len(results)} compiled behavioral mutants assertion-killed')
if __name__=='__main__':main()
