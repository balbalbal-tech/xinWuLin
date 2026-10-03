#!/usr/bin/env python3
from pathlib import Path
import argparse,json,shutil
from compatibility import contract,validate_after,historical_bytes,MANIFEST
p=argparse.ArgumentParser();p.add_argument('--output-dir',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);c=contract(repo);before=validate_after(repo,c);row={'path':c['path'],'sha256':c['beforeSha256']};results=[]
def fixture(name,source=None,part=True,manifest=True):
 root=out/name;root.mkdir(parents=True,exist_ok=True)
 for path in [c['path']]+([r['path']for r in c['requiredNewFiles']]if part else [])+([MANIFEST]if manifest else []):
  dst=root/path;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(source if path==c['path'] and source is not None else (repo/path).read_bytes())
 return root
def expect(name,root,accept):
 try:
  data=historical_bytes(root,row,c);ok=data==before
 except (ValueError,FileNotFoundError):ok=False
 if ok!=accept:raise AssertionError(name)
 results.append({'case':name,'accepted':ok})
expect('exact original without new partial or manifest',fixture('before',before,False,False),True)
expect('exact reviewed integrated after',fixture('after'),True)
root=fixture('old-function-mutation');p=root/c['path'];p.write_bytes(p.read_bytes().replace(b'_b0 + 40UL',b'_b0 + 41UL',1));expect('old function mutation rejected',root,False)
root=fixture('unknown-declaration');p=root/c['path'];p.write_bytes(p.read_bytes().replace(b'public sealed partial class Recovered_TableOwner',b'public partial class Recovered_TableOwner',1));expect('unknown variant rejected',root,False)
expect('required partial missing',fixture('missing-part',part=False),False)
root=fixture('changed-part');p=root/c['requiredNewFiles'][0]['path'];p.write_bytes(p.read_bytes()+b'\n');expect('required partial changed',root,False)
expect('required manifest missing',fixture('missing-manifest',manifest=False),False)
root=fixture('changed-manifest');p=root/MANIFEST;p.write_bytes(p.read_bytes()+b' ');expect('required manifest changed',root,False)
root=fixture('extra-after');(root/c['path']).parent.joinpath('Unexpected.cs').write_text('class Unexpected {}');expect('extra current assembly source rejected',root,False)
root=fixture('extra-before',before,False,False);(root/c['path']).parent.joinpath('Unexpected.cs').write_text('class Unexpected {}');expect('extra historical assembly source rejected',root,False)
(out/'results.json').write_text(json.dumps({'status':'EXACT_COMPATIBILITY_PASS','cases':results},indent=2)+'\n');print('EXACT_COMPATIBILITY_PASS: '+str(len(results))+' cases')
