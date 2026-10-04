#!/usr/bin/env python3
import argparse,hashlib,json,shutil
from pathlib import Path
import check_whitelist as w
p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();m=w.verify(w.ROOT,a.published_root);d=a.output.resolve();d.mkdir(parents=True,exist_ok=False)
for x in m['dependencies']+m['changedFiles']:
 rel=x['path'];src=w.ROOT/x.get('beforePath',rel);p=d/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,p);expected=x.get('oldSha256',x.get('sha256'))
 if hashlib.sha256(p.read_bytes()).hexdigest()!=expected:raise ValueError('before identity '+rel)
print('PASS:',len(m['dependencies'])+len(m['changedFiles']),'exact original Attribute source/evidence files; shared before restored; no cache')
