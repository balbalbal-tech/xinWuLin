#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];SOURCE='server/GS/Configuration/Recovered_KIniResources.cs'
MUTANTS=[
 ('clear-head', '            Head=null;Memory.At("after-head-null",this);Arena.Clear();','            Memory.At("after-head-null",this);Arena.Clear();'),
 ('clear-cursor', '            Head=null;Memory.At("after-head-null",this);Arena.Clear();','            Head=null;Cursor=0;Memory.At("after-head-null",this);Arena.Clear();'),
 ('clear-block-size','        Used=0;memory.At("after-used-zero",owner);','        BlockSize=65536;Used=0;memory.At("after-used-zero",owner);'),
 ('drop-without-scrub','Array.Clear(Bytes);Bytes=null;}if(Known','Bytes=null;}if(Known'),
 ('drop-keeps-array','Array.Clear(Bytes);Bytes=null;}if(Known','Array.Clear(Bytes);}if(Known'),
 ('early-reuse-reset','s.Generation=checked(s.Generation+1);s.Leased=true;','s.Cursor=0;s.Generation=checked(s.Generation+1);s.Leased=true;'),
 ('recreate-cache-hit','        if(body is null){memory.At','        if(body is not null){Destroy(body);body=null;}\n        if(body is null){memory.At'),
 ('cache-three','for(int i=0;i<4;i++)if(Volatile.Read(ref slots[i]) is null)','for(int i=0;i<3;i++)if(Volatile.Read(ref slots[i]) is null)'),
 ('lose-displaced','carry=Interlocked.Exchange(ref slots[i],carry);','Interlocked.Exchange(ref slots[i],carry);carry=null;'),
 ('omit-full-delete','try{Destroy(carry);}catch','try{}catch'),
 ('no-block-growth','        if(BlockSize<request)BlockSize=request;','        if(BlockSize<request)BlockSize=65536;'),
 ('section-node-size','var node=Arena.Allocate(56);','var node=Arena.Allocate(32);'),
 ('key-node-size','var node=Arena.Allocate(32);','var node=Arena.Allocate(24);'),
 ('duplicate-scrub','else{NominalFree(key.Value);var bytes=','else{key.Value.Span.Clear();NominalFree(key.Value);var bytes='),
 ('load-without-clear','        Clear();var raw=Arena.Allocate','        var raw=Arena.Allocate'),
 ('nominal-releases','        _=pointer;NominalFreeCalls++;','        pointer.Span.Clear();NominalFreeCalls++;'),
 ('missing-repeated-arena-clear','s.Clear();s.Arena.Clear();s.SymbolicVptr','s.Clear();s.SymbolicVptr'),
 ('free-after-slot-null','memory.Free(block);\n            memory.At("after-block-free",owner);Blocks[i]=null;','memory.Free(block);\n            Blocks[i]=null;memory.At("after-block-free",owner);'),
 ('stop-drain-after-first-delete-failure','firstFailure??=error;}finally{slots[i]=null;}','firstFailure??=error;break;}finally{slots[i]=null;}')]
def main():
 p=argparse.ArgumentParser();p.add_argument('--settings',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args();out=a.output.resolve();out.relative_to((ROOT/'runtime').resolve())
 if out.exists():raise ValueError('fresh mutant directory required')
 source=(ROOT/SOURCE).read_text()
 for name,before,after in MUTANTS:
  if source.count(before)!=1:raise ValueError('selector not unique: '+name)
 files=[p for scope in ['server/GS/Configuration','server/GS/Files','server/GS/Pak','tests/GsFoundation.IniClearRecycle'] for p in (ROOT/scope).rglob('*') if p.is_file()]
 results=[]
 for name,before,after in MUTANTS:
  dest=out/name
  for f in files:q=dest/f.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(f,q)
  (dest/SOURCE).write_text(source.replace(before,after,1))
  b=subprocess.run([os.environ['DOTNET'],'build','tests/GsFoundation.IniClearRecycle/GsFoundation.IniClearRecycle.Tests.csproj','-c','Release','-m:1'],cwd=dest,text=True,capture_output=True);(dest/'build.txt').write_text(b.stdout+b.stderr)
  if b.returncode:raise ValueError('mutant did not compile: '+name)
  t=subprocess.run([os.environ['DOTNET'],str(dest/'runtime/gs-foundation/ini-clear-recycle/bin/tests/Release/net8.0/GsFoundation.IniClearRecycle.Tests.dll'),str(a.settings.resolve()),str(dest/'original.json')],cwd=dest,text=True,capture_output=True);(dest/'test.txt').write_text(t.stdout+t.stderr)
  if t.returncode==0 or ('FAIL:' not in t.stderr and 'Expected ' not in t.stderr):raise ValueError('not killed by an assertion: '+name+' '+t.stderr[:250])
  results.append(dict(name=name,buildExit=b.returncode,testExit=t.returncode));print(name+f': build0 test{t.returncode}',flush=True)
 (out/'results.json').write_text(json.dumps(results,indent=2)+'\n');print(f'PASS:{len(results)} compiled behavioral mutants')
if __name__=='__main__':main()
