#!/usr/bin/env python3
"""An explicit published KTab bridge, never silent replacement of the old strict General baseline."""
import argparse,difflib,hashlib,importlib.util,json,shutil,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/momentum-specified/evidence'
def sha(b):return hashlib.sha256(b).hexdigest()
def prepare(dest):
 data=json.loads((E/'upstream-compatibility.json').read_text());before=(ROOT/data['beforeCopy']).read_bytes();after=(ROOT/data['afterCopy']).read_bytes()
 if sha(before)!=data['historicalSha256'] or sha(after)!=data['currentSha256'] or (ROOT/data['path']).read_bytes()!=after:raise ValueError('exact historical/current bridge identity')
 diff=''.join(difflib.unified_diff(before.decode().splitlines(True),after.decode().splitlines(True),fromfile='historical/'+data['path'],tofile='current/'+data['path']))
 if (E/'KTabFile.upstream.diff').read_text()!=diff:raise ValueError('exact upstream diff')
 if dest.exists():raise ValueError('fresh historical output required')
 dest.resolve().relative_to((ROOT/'runtime').resolve())
 manifest='docs/gs-foundation/momentum-general/evidence/delivery-whitelist.json';m=json.loads((ROOT/manifest).read_text())
 for row in m['newFiles']+m['dependencies']+[dict(path=manifest)]:
  rel=row['path'];content=before if rel==data['path'] else (ROOT/rel).read_bytes()
  if 'sha256' in row and sha(content)!=row['sha256']:raise ValueError('historical manifest identity '+rel)
  q=dest/rel;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(content)
 s=importlib.util.spec_from_file_location('h',dest/'tools/gs_momentum_general/check_whitelist.py');h=importlib.util.module_from_spec(s);s.loader.exec_module(h);h.verify(dest,dest)
 print('PASS: exact32-file historical General snapshot; old KTab10d and current78ac bridge independently pinned')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);a=p.parse_args();prepare(a.output.resolve())
