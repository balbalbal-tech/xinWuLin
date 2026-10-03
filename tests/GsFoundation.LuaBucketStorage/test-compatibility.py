#!/usr/bin/env python3
from pathlib import Path
import argparse,json
from compatibility import contract,validate_foundation,MANIFEST
p=argparse.ArgumentParser();p.add_argument('--historical',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];historical=Path(a.historical);out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);c=contract(repo);results=[]
def fixture(name,after=True):
 root=out/name
 for row in c['baselineSources']+(c['requiredNewSources']if after else []):
  dst=root/row['path'];dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(((repo if row in c['requiredNewSources']else historical)/row['path']).read_bytes())
 if after:
  dst=root/MANIFEST;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes((repo/MANIFEST).read_bytes())
 return root
def expect(name,root,accepted):
 try:validate_foundation(root,c);ok=True
 except (ValueError,FileNotFoundError):ok=False
 if ok!=accepted:raise AssertionError(name)
 results.append({'case':name,'accepted':ok})
expect('exact published stack assembly',fixture('before',False),True);expect('exact new bucket assembly',fixture('after'),True)
root=fixture('changed-fresh');p=root/c['baselineSources'][0]['path'];p.write_bytes(p.read_bytes()+b'\n');expect('old source changed',root,False)
root=fixture('changed-tag');p=root/c['baselineSources'][2]['path'];p.write_bytes(p.read_bytes()+b'\n');expect('old tag changed',root,False)
root=fixture('changed-prior-stack');p=root/c['baselineSources'][1]['path'];p.write_bytes(p.read_bytes()+b'\n');expect('old stack changed',root,False)
root=fixture('changed-bucket');p=root/c['requiredNewSources'][0]['path'];p.write_bytes(p.read_bytes()+b'\n');expect('new bucket changed',root,False)
root=fixture('changed-manifest');p=root/MANIFEST;p.write_bytes(p.read_bytes()+b' ');expect('manifest changed',root,False)
root=fixture('missing-manifest');(root/MANIFEST).rename(root/'unused-manifest.json');expect('manifest missing',root,False)
root=fixture('extra-after');(root/c['assemblyDirectory']/'Unknown.cs').write_text('class Unknown {}');expect('extra source after',root,False)
root=fixture('extra-before',False);(root/c['assemblyDirectory']/'Unknown.cs').write_text('class Unknown {}');expect('extra source before',root,False)
(out/'results.json').write_text(json.dumps({'status':'BUCKET_EXACT_COMPATIBILITY_PASS','cases':results},indent=2)+'\n');print('BUCKET_EXACT_COMPATIBILITY_PASS: '+str(len(results))+' cases')
