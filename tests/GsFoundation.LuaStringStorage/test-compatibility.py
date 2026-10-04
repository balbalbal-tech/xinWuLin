#!/usr/bin/env python3
from pathlib import Path
import argparse,json
from compatibility import contract,validate_foundation,MANIFEST
p=argparse.ArgumentParser();p.add_argument('--historical',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];historical=Path(a.historical);out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);c=contract(repo);results=[]
def fixture(name,after=True):
 root=out/name;paths={r['path']for r in c['baselineSources']+c['changes']}
 if after:paths|={r['path']for r in c['requiredNewSources']+c['requiredEvidence']}|{MANIFEST}
 for path in paths:
  src=repo/path if after and ((repo/path).exists())else historical/path
  dst=root/path;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(src.read_bytes())
 return root
def expect(name,root,want):
 try:validate_foundation(root,c);accepted=True
 except (ValueError,FileNotFoundError):accepted=False
 if accepted!=want:raise AssertionError(name)
 results.append({'case':name,'accepted':accepted})
expect('exact before',fixture('before',False),True);expect('exact reviewed after',fixture('after'),True)
for i,row in enumerate(c['baselineSources']+c['requiredNewSources']):
 root=fixture('source-'+str(i));p=root/row['path'];p.write_bytes(p.read_bytes()+b'\n');expect('changed source '+row['path'],root,False)
for i,path in enumerate([c['changes'][1]['path'],MANIFEST]+[r['path']for r in c['requiredEvidence']]):
 root=fixture('evidence-'+str(i));p=root/path;p.write_bytes(p.read_bytes()+b' ');expect('changed reviewed file '+path,root,False)
root=fixture('missing-manifest');(root/MANIFEST).rename(root/'unused.json');expect('missing exact manifest',root,False)
root=fixture('mixed-project');p=root/c['changes'][1]['path'];p.write_bytes((historical/c['changes'][1]['path']).read_bytes());expect('new source with old project dependency',root,False)
root=fixture('missing-new');(root/c['requiredNewSources'][0]['path']).rename(root/'unused-source.txt');expect('new shared changes without actual partial',root,False)
for after in [False,True]:
 root=fixture('extra-'+str(after),after);(root/c['assemblyDirectory']/'Unknown.cs').write_text('class Unknown {}');expect('extra unreviewed source '+str(after),root,False)
(out/'results.json').write_text(json.dumps({'status':'STRING_EXACT_COMPATIBILITY_PASS','cases':results},indent=2)+'\n');print('STRING_EXACT_COMPATIBILITY_PASS: '+str(len(results))+' cases')
