#!/usr/bin/env python3
from pathlib import Path
import argparse,json
from compatibility import contract,validate_foundation,MANIFEST
p=argparse.ArgumentParser();p.add_argument('--historical',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];historical=Path(a.historical);out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);c=contract(repo);results=[]
def fixture(name,after=True):
 root=out/name;paths={r['path']for r in c['baselineSources']+c['changes']}
 if after:paths|={r['path']for r in c['requiredNewSources']+c['requiredEvidence']}|{MANIFEST}
 for path in paths:
  src=repo/path if after and(repo/path).exists()else historical/path;dst=root/path;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(src.read_bytes())
 return root
def expect(name,root,want):
 try:validate_foundation(root,c);accepted=True
 except(ValueError,FileNotFoundError):accepted=False
 if accepted!=want:raise AssertionError(name)
 results.append({'case':name,'accepted':accepted})
expect('exact historical',fixture('before',False),True);expect('exact reviewed after',fixture('after'),True)
for i,r in enumerate(c['baselineSources']+c['requiredNewSources']):
 root=fixture('source-'+str(i));p=root/r['path'];p.write_bytes(p.read_bytes()+b'\n');expect('changed source '+r['path'],root,False)
for i,path in enumerate([MANIFEST]+[r['path']for r in c['requiredEvidence']]):
 root=fixture('evidence-'+str(i));p=root/path;p.write_bytes(p.read_bytes()+b' ');expect('changed exact evidence '+path,root,False)
root=fixture('missing-manifest');(root/MANIFEST).rename(root/'unused');expect('missing manifest',root,False)
root=fixture('old-declaration');p=root/c['changes'][0]['path'];p.write_bytes((historical/c['changes'][0]['path']).read_bytes());expect('new partial with old declaration',root,False)
root=fixture('missing-partial');(root/c['requiredNewSources'][0]['path']).rename(root/'unused');expect('new declaration missing required actual partial',root,False)
for after in [False,True]:
 root=fixture('unknown-'+str(after),after);(root/c['assemblyDirectory']/'Unknown.cs').write_text('class Unknown {}');expect('unknown assembly source '+str(after),root,False)
(out/'results.json').write_text(json.dumps({'status':'STACK_PUSH_EXACT_COMPATIBILITY_PASS','cases':results},indent=2)+'\n');print('STACK_PUSH_EXACT_COMPATIBILITY_PASS: '+str(len(results))+' cases')
