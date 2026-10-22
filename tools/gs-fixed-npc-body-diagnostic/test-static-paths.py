#!/usr/bin/env python3
"""Small isolated path adversaries for the actual Python static verifier. No SDK or engine."""
from pathlib import Path
import runpy,tempfile,json,sys
r=Path(__file__).absolute().parent
module=runpy.run_path(str(r/'verify-static.py'));no_links=module['no_links'];checks=rejects=0
def ok(value):
 global checks
 assert value;checks+=1
def reject(path):
 global checks,rejects
 try:no_links(path)
 except ValueError:checks+=1;rejects+=1;return
 raise AssertionError('accepted symlink '+str(path))
output=no_links(Path(sys.argv[1])) if len(sys.argv)>1 else no_links(r/'logs')
if output!=r/'logs' and r/'logs' not in output.parents:raise ValueError('test output outside logs')
with tempfile.TemporaryDirectory(prefix='static-path-cases-',dir=output) as temp:
 p=Path(temp);target=p/'target';target.mkdir();f=target/'file';f.write_text('synthetic')
 ok(no_links(f)==f);ok(no_links(target/'future-output')==target/'future-output')
 inner=target/'inner';inner.mkdir();ok(no_links(inner/'..'/'file')==f)
 filelink=p/'filelink';filelink.symlink_to(f);reject(filelink)
 link=p/'link';link.symlink_to(target,target_is_directory=True);reject(link/'file');reject(link/'..'/'target'/'file')
 broken=p/'broken';broken.symlink_to(p/'missing');reject(broken)
 output=p/'output';output.symlink_to(target,target_is_directory=True);reject(output/'future-output')
print(json.dumps({'status':'PASS_STATIC_LEXICAL_PATH_ADVERSARIES','checks':checks,'rejects':rejects,'sdkRun':False,'godotRun':False}))
