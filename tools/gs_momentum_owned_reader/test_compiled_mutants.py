#!/usr/bin/env python3
import argparse,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);p.add_argument('--settings',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh output required')
 paths=[str(p.relative_to(ROOT)) for scope in ['Configuration','Pak','Files','MomentumGeneral','IdentityRegistry','IdentityRegistryNodes','MomentumSpecified'] for p in (ROOT/'server/GS'/scope).glob('*') if p.suffix in ['.cs','.csproj']]
 paths += [str(p.relative_to(ROOT)) for p in (ROOT/'tests/GsFoundation.MomentumOwnedReader').glob('*')]
 paths += ['docs/gs-foundation/momentum-specified/evidence/original-result.json']
 source='server/GS/MomentumSpecified/New_MomentumSpecified.cs';original=(ROOT/source).read_text()
 cases=[
 ('real Release omitted',[('try{lease.Dispose();}','try{_ = lease;}')]),
 ('stopped loop leaks lease',[('try{lease.Dispose();}','try{if(owner?.stage!=New_MomentumSpecifiedStage.Stopped)lease.Dispose();}')]),
 ('Release error swallowed',[('catch{owner?.Dispose();throw;} // No result escapes a failed real Release.','catch{owner?.Dispose();} // mutated')]),
 ('unpublished owner survives Release error',[('catch{owner?.Dispose();throw;} // No result escapes a failed real Release.','catch{throw;} // mutated')]),
 ('unexpected loop leaves owned result live',[('catch{owner?.Dispose();throw;}\n            return owner!;','catch{throw;}\n            return owner!;')]),
 ('query loop omitted only for owned entry',[('owner.RunParsedReader(lease,limits,faults);','owner.stage=New_MomentumSpecifiedStage.LoopEnded;')]),
 ('owned General second pair write lost',[('ref values![i+6]);','ref values![i]);')],'server/GS/MomentumGeneral/Recovered_MomentumGeneral.cs'),
 ('Specified first fallback skipped',[('temporary[query]=general.Recovered_ReadDword(query*4);','_ = general.Recovered_ReadDword(query*4);')]),
 ('map overwrite successful noop',[('worlds.Store(entry,vector!.Count-1);writes++;','writes++;')]),
 ('next section before mapping',[('At(New_MomentumSpecifiedStage.ReadWorldId,faults);','section++;At(New_MomentumSpecifiedStage.ReadWorldId,faults);'),('At(New_MomentumSpecifiedStage.NextSection,faults);section++;','At(New_MomentumSpecifiedStage.NextSection,faults);')]),
 ('vector Dispose drops without scrub',[('if(backing is not null){Array.Clear(backing);backing=null;}','if(backing is not null){backing=null;}')]),
 ('false full native completion',[('public bool WholeNativeLoaderCompleted=>false;','public bool WholeNativeLoaderCompleted=>true;')])]
 results=[]
 for i,row in enumerate(cases):
  name,replacements,*override=row;path=override[0] if override else source;old=(ROOT/path).read_text();changed=old
  for before,after in replacements:
   if changed.count(before)!=1:raise ValueError('selector '+name+' '+before)
   changed=changed.replace(before,after,1)
  root=dest/f'{i+1:02d}'
  for rel in paths:q=root/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/rel,q)
  (root/path).write_text(changed);dn=os.environ['DOTNET'];project='tests/GsFoundation.MomentumOwnedReader/GsFoundation.MomentumOwnedReader.Tests.csproj'
  b=subprocess.run([dn,'build',project,'-c','Release','-m:1'],cwd=root,text=True,capture_output=True);(root/'build.txt').write_text(b.stdout+b.stderr)
  if b.returncode:raise ValueError('mutant build '+name)
  r=subprocess.run([dn,'runtime/gs-foundation/momentum-owned-reader/bin/tests/Release/net8.0/GsFoundation.IniClearRecycle.Tests.dll',str(a.settings.resolve()),'docs/gs-foundation/momentum-specified/evidence/original-result.json','runtime/result.json'],cwd=root,text=True,capture_output=True);(root/'test.txt').write_text(r.stdout+r.stderr)
  if r.returncode==0 or 'Unhandled exception. System.Exception:' not in r.stderr:raise ValueError('not assertion-killed '+name+'\n'+r.stderr[:600])
  results.append(dict(name=name,buildExit=b.returncode,testExit=r.returncode,diagnostic=r.stderr.splitlines()[0]));print('PASS mutant:',name,r.returncode,flush=True)
 (dest/'results.json').write_text(json.dumps(results,indent=2)+'\n');print(f'PASS: {len(results)} compiled behavioral mutants assertion-killed')
if __name__=='__main__':main()
