#!/usr/bin/env python3
import argparse,difflib,hashlib,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
E=ROOT/'docs/gs-foundation/template-twelve-integers/evidence'
CHANGED='server/GS/NpcTemplateQuery/New_NpcTemplateQueryFragment.cs'
def sha(b):return hashlib.sha256(b).hexdigest()
def collect(root):
    m=json.loads((E/'baseline-files.json').read_text());d=json.loads((E/'shared-delta.json').read_text())
    if len(d['changes'])!=1 or d['changes'][0]['path']!=CHANGED:raise ValueError('Exactly one changed source required')
    c=d['changes'][0];before=(ROOT/c['beforeCopy']).read_bytes();after=(ROOT/CHANGED).read_bytes()
    if sha(before)!=c['beforeSha256'] or sha(after)!=c['afterSha256']:raise ValueError('Source delta identity')
    expected=''.join(difflib.unified_diff(before.decode().splitlines(True),after.decode().splitlines(True),fromfile='before/'+CHANGED,tofile='after/'+CHANGED))
    if (E/'query.cs.diff').read_text()!=expected:raise ValueError('Exact diff evidence')
    rows=[]
    for x in m['files']:
        p=x['path'];actual=(root/p).read_bytes()
        if p==CHANGED:
            if sha(actual) not in[c['beforeSha256'],c['afterSha256']] or sha(before)!=x['sha256']:raise ValueError('Unapproved query source')
            rows.append((p,before,after))
        else:
            if sha(actual)!=x['sha256']:raise ValueError('Unapproved second-file change '+p)
            rows.append((p,actual,actual))
    return rows
def prepare(root):
    rows=collect(root)
    for p,before,after in rows:
        for mode,b in [('historical',before),('current',after)]:
            out=ROOT/'runtime/gs-foundation/template-twelve-integers'/mode/p;out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(b)
    print('Verified',len(rows),'baseline files; one exact query additive compatibility entry; KTab/INI/ByteContract unchanged')
if __name__=='__main__':
    a=argparse.ArgumentParser();a.add_argument('--dependency-root',type=Path,required=True);p=a.parse_args();prepare(p.dependency_root)
