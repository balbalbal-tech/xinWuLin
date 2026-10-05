#!/usr/bin/env python3
"""Reproduce ancestor-runtime bug and verify strict production traversal, Python only."""
import argparse,json,subprocess,sys,tempfile
from pathlib import Path

def main():
 p=argparse.ArgumentParser();p.add_argument('--root',type=Path,required=True);a=p.parse_args();root=a.root.resolve();doc=root/'docs/gs-foundation/mixed-accept';here=doc/'evidence/parent-validator-correction'
 baseline=json.loads((doc/'baseline.json').read_text());relative=[r['path'] for r in baseline['dependencies']]+baseline['permittedProductionNew']
 old=(here/'before-verify_scope.py').read_bytes();new=(root/'tools/gs_mixed_accept/verify_scope.py').read_bytes();rows=[]
 with tempfile.TemporaryDirectory(prefix='gs-mixed-path-proof-') as temporary:
  copy=Path(temporary)/'runtime'/'mixed-parent-source';copy.mkdir(parents=True)
  for name in relative+[str(Path('docs/gs-foundation/mixed-accept/before')/r['path']) for r in baseline['dependencies']]+['docs/gs-foundation/mixed-accept/baseline.json']:
   dest=copy/name;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes((root/name).read_bytes())
  script=copy/'tools/gs_mixed_accept/verify_scope.py';script.parent.mkdir(parents=True)
  def run(label,expected):
   proc=subprocess.run([sys.executable,'-B',str(script)],cwd=copy,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
   if expected=='pass':assert proc.returncode==0,proc.stdout
   else:assert proc.returncode!=0 and 'exact production source/project whitelist' in proc.stdout,proc.stdout
   rows.append({'case':label,'exit':proc.returncode,'expectation':expected,'output':proc.stdout})
  script.write_bytes(old);run('original absolute-filter verifier under runtime ancestor','whitelist rejection')
  script.write_bytes(new);run('one-line fixed verifier in SAME runtime-ancestor copy','pass')
  output=copy/'runtime/build-output/NotAnInput.cs';output.parent.mkdir(parents=True);output.write_text('// Root output artifact fixture, never compiled.\n')
  run('ROOT/runtime artifact lies outside server/GS traversal','pass')
  internal=copy/'server/GS/runtime/extra.cs';internal.parent.mkdir(parents=True);internal.write_text('// Extra production input under an internal directory named runtime.\n')
  run('extra server/GS/runtime .cs is rejected','whitelist rejection')
  internal.unlink()
  extra=copy/'server/GS/UnlistedSource.cs';extra.write_text('// Other unlisted production source fixture, never compiled.\n')
  run('extra ordinary server/GS .cs is rejected','whitelist rejection')
  extra.unlink();run('removing extra production inputs restores pass with ROOT/runtime remaining','pass')
 print(json.dumps({'dotnetExecuted':False,'productionEdited':False,'csharpTestsEdited':False,'cases':rows},indent=2))
if __name__=='__main__':main()
