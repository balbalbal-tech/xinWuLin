#!/usr/bin/env python3
"""Verify every exact -text resource through a real autocrlf=true Git checkout."""
import argparse, hashlib, json, shlex, subprocess, tempfile
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('root',type=Path);p.add_argument('report',type=Path);a=p.parse_args();root=a.root.resolve()
sha=lambda b:hashlib.sha256(b).hexdigest()
paths=[]
for line in (root/'.gitattributes').read_text().splitlines():
 fields=shlex.split(line,comments=True)
 if not fields:continue
 assert len(fields)==2 and fields[1]=='-text',('unexpected attribute rule',line)
 rel=fields[0].removeprefix('/')
 assert fields[0].startswith('/') and not any(c in rel for c in '*?[]') and '..' not in Path(rel).parts,('not exact path',line)
 assert (root/rel).is_file(),rel
 if rel not in paths:paths.append(rel)
assert '.gitattributes' in paths
expected={rel:sha((root/rel).read_bytes())for rel in paths}
with tempfile.TemporaryDirectory(prefix='second-gameplay-byte-test-') as td:
 dest=Path(td)
 def git(*cmd):return subprocess.check_output(['git','-c','core.autocrlf=true','-c','core.safecrlf=false','-c','user.name=IntegrationTest','-c','user.email=integration@example.invalid',*cmd],cwd=dest,stderr=subprocess.PIPE)
 git('init','--quiet')
 for rel in paths:
  f=dest/rel;f.parent.mkdir(parents=True,exist_ok=True);f.write_bytes((root/rel).read_bytes())
 git('add','.');git('commit','--quiet','-m','Verify exact protected paths')
 for rel in paths:(dest/rel).unlink()
 git('checkout','HEAD','--','.')
 for rel,want in expected.items():assert sha((dest/rel).read_bytes())==want,rel
 fields=git('check-attr','-z','text','--',*paths).decode().split('\0');assert all(fields[i+2]=='unset'for i in range(0,len(fields)-1,3))
report={'passed':True,'actualGitAutocrlfTrue':True,'nativeWindowsTested':False,'resourceCount':len(paths)-1,'attributesRoundTripExact':True,'sha256':expected}
a.report.parent.mkdir(parents=True,exist_ok=True);a.report.write_text(json.dumps(report,indent=2)+'\n');print(json.dumps({k:v for k,v in report.items()if k!='sha256'}))
