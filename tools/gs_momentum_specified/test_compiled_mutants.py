#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh output directory required')
 scopes=['server/GS/'+x for x in ['Configuration','Pak','Files','MomentumGeneral','IdentityRegistry','IdentityRegistryNodes','MomentumSpecified']]+['tests/GsFoundation.MomentumSpecified']
 files=[str(p.relative_to(ROOT)) for d in scopes for p in (ROOT/d).glob('*') if p.suffix in ['.cs','.csproj']]
 source='server/GS/MomentumSpecified/New_MomentumSpecified.cs';original=(ROOT/source).read_text()
 mutations=[
 ('temporary actual clears omitted',[('Array.Clear(temporary,clear*6,clear==2?2:6);','')]),
 ('partial temp falsely all known',[('temporaryKnown=0;faults?.CaptureTemporary(temporary);','temporaryKnown=0x3fff;faults?.CaptureTemporary(temporary);')]),
 ('missing no-comma fallback',[('if(status==0)','if(status<0)')]),
 ('second fallback missing',[('temporary[query+6]=general.Recovered_ReadDword((query+6)*4);','_ = general.Recovered_ReadDword((query+6)*4);')]),
 ('growth new row DWORD omitted',[('pending[Count*14+pair*2+1]=rule[pair*2+1];','pending[Count*14+pair*2+1]=0;')]),
 ('old vector backing not cleared',[('faults?.CaptureOld(backing);Array.Clear(backing);','faults?.CaptureOld(backing);')]),
 ('in-capacity end not advanced',[('Count++;\n            }','\n            }')]),
 ('mapped value successful noop',[('worlds.Store(entry,vector!.Count-1);writes++;','writes++;')]),
 ('default-binding boundary delayed until after mapped store',[('var entry=worlds!.GetOrInsertZero(id);At(New_MomentumSpecifiedStage.MapBindingReturned,faults);','var entry=worlds!.GetOrInsertZero(id);'),('worlds.Store(entry,vector!.Count-1);writes++;','worlds.Store(entry,vector!.Count-1);At(New_MomentumSpecifiedStage.MapBindingReturned,faults);writes++;')]),
 ('WorldID capacity wrong',[('"WorldID"u8,[],512)','"WorldID"u8,[],511)')]),
 ('range left prefix eight instead of seven',[('token[..Math.Min(hyphen,7)]','token[..Math.Min(hyphen,8)]')]),
 ('inclusive range last ID skipped',[('for(int id=left;id<=right;id++)','for(int id=left;id<right;id++)')]),
 ('section index advanced before WorldID',[('At(New_MomentumSpecifiedStage.ReadWorldId,faults);','section++;At(New_MomentumSpecifiedStage.ReadWorldId,faults);'),('At(New_MomentumSpecifiedStage.NextSection,faults);section++;','At(New_MomentumSpecifiedStage.NextSection,faults);')]),
 ('registry owned node release skipped',[('worlds?.Dispose();worlds=null;','worlds=null;')]),
 ('held WorldID byte cleanup omitted',[('if(worldBytes is not null){Array.Clear(worldBytes);worldBytes=null;}','if(worldBytes is not null){worldBytes=null;}')]),
 ('false native loader completion',[('public bool WholeNativeLoaderCompleted=>false;','public bool WholeNativeLoaderCompleted=>true;')])]
 for name,replacements in mutations:
  for before,after in replacements:
   if original.count(before)!=1:raise ValueError('unique selector before any compilation: '+name+' '+before)
 results=[]
 for i,(name,replacements) in enumerate(mutations):
  root=dest/f'{i+1:02d}'
  for rel in files:q=root/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,q)
  changed=original
  for before,after in replacements:changed=changed.replace(before,after)
  (root/source).write_text(changed);dotnet=os.environ['DOTNET'];build=subprocess.run([dotnet,'build','tests/GsFoundation.MomentumSpecified/GsFoundation.MomentumSpecified.Tests.csproj','-c','Release','-m:1'],cwd=root,capture_output=True,text=True);(root/'build.txt').write_text(build.stdout+build.stderr)
  if build.returncode:raise ValueError('mutant compilation failed '+name)
  run=subprocess.run([dotnet,'runtime/gs-foundation/momentum-specified/bin/tests/Release/net8.0/GsFoundation.MomentumSpecified.Tests.dll',str(a.settings.resolve()),str(root/'runtime/result.json')],cwd=root,capture_output=True,text=True);(root/'test.txt').write_text(run.stdout+run.stderr)
  if run.returncode==0 or 'Unhandled exception. System.Exception:' not in run.stderr:raise ValueError('mutant not assertion-killed '+name)
  results.append(dict(name=name,buildExit=build.returncode,testExit=run.returncode,diagnostic=run.stderr.splitlines()[0]));print('PASS mutant:',name,run.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n');print('PASS: 16 compiled behavioral mutants assertion-killed')
if __name__=='__main__':main()
