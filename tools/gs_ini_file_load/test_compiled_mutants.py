#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
L='server/GS/IniFileLoad/New_IniFileLoad.cs';I='server/GS/Configuration/Recovered_KIniResources.cs';V='server/GS/VfsPackOpen/New_ClosedGsVfs.cs'
MUTANTS=[
 ('skip actual Clear',L,'At(New_IniFileLoadStage.Clear,ini,file);state.Clear();','At(New_IniFileLoadStage.Clear,ini,file);'),
 ('premature parser cursor reset',L,'At(New_IniFileLoadStage.Length,ini,file);','state.Cursor=0;At(New_IniFileLoadStage.Length,ini,file);'),
 ('wrong arena extent',L,'checked((int)length+4)','checked((int)length+1)'),
 ('Read writes a separate array',L,'file.Recovered_Read(raw.Span[..(int)length],(int)length)','file.Recovered_Read(new byte[(int)length],(int)length)'),
 ('claim entire allocation known',L,'raw.Block.Mark(32+raw.Offset,count);','raw.Block.Mark(32+raw.Offset,raw.Length);'),
 ('omit last known written byte',L,'raw.Block.Mark(32+raw.Offset,count);','raw.Block.Mark(32+raw.Offset,Math.Max(0,count-1));'),
 ('parse a real short read',L,'if(count!=(int)length)','if(count<0)'),
 ('skip actual empty Parse',L,'state.ParseFilledSlice(raw,(int)length);','if(length!=0)state.ParseFilledSlice(raw,(int)length);'),
 ('second Clear and allocation through LoadPlain',L,'state.ParseFilledSlice(raw,(int)length);','state.Load(raw.Span[..(int)length].ToArray());'),
 ('empty file becomes false',L,'if(count!=(int)length)','if(count==0||count!=(int)length)'),
 ('skip normal file release',L,'file.Dispose();file=null;','file=null;'),
 ('skip normal short-read INI release',L,'ini.Dispose();ini=null;','ini=null;'),
 ('skip actual emergency INI cleanup',L,'ini.New_DrainUnpublishedLease(pool);','_ = pool;'),
 ('skip actual emergency file cleanup',L,'files.New_DrainUnpublishedLease(file);','_ = files;'),
 ('INI stale cleanup generation accepted',I,'if(s.Generation!=generation)throw new ObjectDisposedException("NEW stale INI cleanup generation");','if(s.Generation<generation)throw new ObjectDisposedException("NEW stale INI cleanup generation");'),
 ('file stale cleanup generation accepted',V,'if(b.Generation!=lease.Generation)throw new ObjectDisposedException("NEW stale file cleanup generation");','if(b.Generation<lease.Generation)throw new ObjectDisposedException("NEW stale file cleanup generation");'),
 ('released current-generation file drain skipped',V,'   var b=lease.Body;\n   if(b.Generation!=lease.Generation)','   if(lease.Released)return;var b=lease.Body;\n   if(b.Generation!=lease.Generation)'),
 ('current cached INI body not removed',I,'for(int i=0;i<4;i++)if(ReferenceEquals(slots[i],body))slots[i]=null;','for(int i=0;i<4;i++)if(ReferenceEquals(slots[i],body))break;'),
 ('exception falsely reports returned count',L,'CountObservation=New_IniReadCountObservation.Unobserved','CountObservation=New_IniReadCountObservation.Returned'),
 ('single exception wrapped rather than preserved',L,'ExceptionDispatchInfo.Capture(primary).Throw();','throw new AggregateException(primary);'),
 ('multiple error order reversed',L,'primary,iniError,fileError);','primary,fileError,iniError);'),
 ('direct live foreign owner refused',L,'var state=ini.New_StateForFileLoad();file.Observe();','if(!ReferenceEquals(file.Owner,files))throw new InvalidOperationException("foreign direct owner");var state=ini.New_StateForFileLoad();file.Observe();')]
def main():
 p=argparse.ArgumentParser();p.add_argument('--settings',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh mutant directory required')
 files=[str(p.relative_to(ROOT)) for p in (ROOT/'server/GS').rglob('*') if p.is_file() and p.suffix in ['.cs','.csproj']]+['tests/GsFoundation.IniFileLoad/Program.cs','tests/GsFoundation.IniFileLoad/GsFoundation.IniFileLoad.Tests.csproj','docs/gs-foundation/momentum-specified/evidence/original-result.json']
 for name,rel,before,after in MUTANTS:
  if (ROOT/rel).read_text().count(before)!=1:raise ValueError('unique selector '+name)
 records=[]
 for n,(name,rel,before,after) in enumerate(MUTANTS):
  root=dest/f'{n+1:02d}'
  for relfile in files:q=root/relfile;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/relfile,q)
  q=root/rel;q.write_text(q.read_text().replace(before,after,1));dn=os.environ['DOTNET']
  b=subprocess.run([dn,'build','tests/GsFoundation.IniFileLoad/GsFoundation.IniFileLoad.Tests.csproj','-c','Release','-m:1'],cwd=root,text=True,capture_output=True);(root/'build.txt').write_text(b.stdout+b.stderr)
  if b.returncode:raise ValueError('mutant compilation '+name+'\n'+b.stdout[-1400:])
  t=subprocess.run([dn,'runtime/gs-foundation/ini-file-load/bin/tests/Release/net8.0/GsFoundation.IniFileLoad.Tests.dll',str(a.settings.resolve()),'docs/gs-foundation/momentum-specified/evidence/original-result.json','runtime/result.json'],cwd=root,text=True,capture_output=True);(root/'test.txt').write_text(t.stdout+t.stderr)
  if t.returncode==0 or 'Unhandled exception.' not in t.stderr:raise ValueError('survived or non-behavioral failure '+name)
  records.append(dict(name=name,buildExit=b.returncode,testExit=t.returncode,diagnostic=t.stderr.splitlines()[0]));print('PASS mutant:',name,t.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(records,indent=2)+'\n');print(f'PASS: {len(records)} compiled behavioral mutants rejected')
if __name__=='__main__':main()
