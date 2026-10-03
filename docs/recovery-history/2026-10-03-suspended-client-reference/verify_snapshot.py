#!/usr/bin/env python3
"""Verify inert snapshot reconstruction; never execute archived project code."""
import hashlib,json,pathlib,subprocess,tempfile
HERE=pathlib.Path(__file__).resolve().parent
ROOT=pathlib.Path(subprocess.check_output(['git','-C',str(HERE),'rev-parse','--show-toplevel'],text=True).strip())
m=json.loads((HERE/'manifest.json').read_text()); patch=HERE/'suspended-work.patch.txt'
assert hashlib.sha256(patch.read_bytes()).hexdigest()==m['patchSha256']
with tempfile.TemporaryDirectory(prefix='jx-inert-checkpoint-') as tmp:
 p=pathlib.Path(tmp)
 subprocess.run(['git','init','-q',str(p)],check=True)
 for f in m['files']:
  name=pathlib.PurePosixPath(f['path']);assert not name.is_absolute() and '..' not in name.parts and '.git' not in name.parts
  if f['status']=='modified':
   dest=p/name;dest.parent.mkdir(parents=True,exist_ok=True)
   dest.write_bytes(subprocess.check_output(['git','-C',str(ROOT),'show',m['baseCommit']+':'+str(name)]))
 subprocess.run(['git','-C',str(p),'apply','--check',str(patch)],check=True)
 subprocess.run(['git','-C',str(p),'apply',str(patch)],check=True)
 for f in m['files']:
  b=(p/f['path']).read_bytes();assert len(b)==f['bytes'] and hashlib.sha256(b).hexdigest()==f['sha256'],f['path']
print(json.dumps({'check':'inert-patch-byte-reconstruction','passed':len(m['files']),'baseCommit':m['baseCommit'],'patchSha256':m['patchSha256'],'archivedSoftwareExecuted':False},indent=2))
