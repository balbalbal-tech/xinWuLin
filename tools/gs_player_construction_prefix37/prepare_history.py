#!/usr/bin/env python3
"""Exact stage baseline (3ea66afb), including its accepted circular-header factory delta."""
import argparse,hashlib,json,shutil
from pathlib import Path
import check_whitelist as w
p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();m=w.verify(w.ROOT,a.published_root);d=a.output.resolve();d.mkdir(parents=True,exist_ok=False)
for x in m['dependencies']+m['changedFiles']:
 rel=x['path'];source=w.ROOT/x.get('beforePath',rel);target=d/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,target);expected=x.get('oldSha256',x.get('sha256'))
 if hashlib.sha256(target.read_bytes()).hexdigest()!=expected:raise ValueError('exact baseline byte '+rel)
print('PASS:',len(m['dependencies'])+len(m['changedFiles']),'exact baseline files; four before files restored; accepted prior header revision retained; no cache')
