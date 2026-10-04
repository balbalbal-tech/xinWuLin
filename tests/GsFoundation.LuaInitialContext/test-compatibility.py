#!/usr/bin/env python3
from pathlib import Path
import argparse,json
from compatibility import contract,validate_foundation,MANIFEST
p=argparse.ArgumentParser();p.add_argument('--historical',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];old=Path(a.historical);out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);c=contract(repo);cases=[]
def fixture(name,after=True):
 root=out/name;paths={r['path']for r in c['baselineSources']+c['baselineFiles']}
 if after:paths|={r['path']for r in c['requiredNewSources']+c['requiredEvidence']}|{MANIFEST}
 for path in paths:
  src=repo/path if after and(repo/path).exists()else old/path;dst=root/path;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(src.read_bytes())
 return root
def expect(name,root,want):
 try:validate_foundation(root,c);ok=True
 except(ValueError,FileNotFoundError):ok=False
 assert ok==want,name;cases.append({'case':name,'accepted':ok})
expect('exact before',fixture('before',False),True);expect('exact after',fixture('after'),True)
for i,row in enumerate(c['baselineSources']+c['baselineFiles']+c['requiredNewSources']+c['requiredEvidence']):
 root=fixture('mutate'+str(i));p=root/row['path'];p.write_bytes(p.read_bytes()+b'\n');expect('modified '+row['path'],root,False)
root=fixture('manifest');p=root/MANIFEST;p.write_bytes(p.read_bytes()+b' ');expect('altered exact manifest',root,False)
root=fixture('missing');(root/MANIFEST).rename(root/'not-manifest');expect('missing manifest',root,False)
for directory in c['assemblyDirectories']:
 for after in [False,True]:
  root=fixture('extra'+directory.split('/')[-1]+str(after),after);(root/directory/'Unknown.cs').write_text('class Unknown {}');expect('unknown source '+directory+' '+str(after),root,False)
(out/'results.json').write_text(json.dumps({'status':'INITIAL_CONTEXT_EXACT_COMPATIBILITY_PASS','cases':cases},indent=2)+'\n');print('INITIAL_CONTEXT_EXACT_COMPATIBILITY_PASS: '+str(len(cases))+' cases')
