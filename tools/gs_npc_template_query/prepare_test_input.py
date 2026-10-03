#!/usr/bin/env python3
"""Read only the authorized GS settings package; extract one inert table to runtime."""
import argparse,hashlib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def extract(package,dependency_root):
    reader=dependency_root/'docs/gs-foundation/pak/gs_pak.py'
    manifest=json.loads((ROOT/'docs/gs-foundation/npc-template-query/evidence/source-manifest.json').read_text())
    expected=next(x['sha256']for x in manifest['dependencies']if x['path']=='docs/gs-foundation/pak/gs_pak.py')
    if hashlib.sha256(reader.read_bytes()).hexdigest()!=expected:raise ValueError('Static reader mismatch')
    raw=package.read_bytes()
    if hashlib.sha256(raw).hexdigest()!='3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0':raise ValueError('Package pin')
    s=importlib.util.spec_from_file_location('template_pak_reader',reader);m=importlib.util.module_from_spec(s);sys.modules[s.name]=m;s.loader.exec_module(m)
    a=m.PakArchive(raw);b=a.extract(a.by_id[0x38ebcb17])
    if hashlib.sha256(b).hexdigest()!='2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a':raise ValueError('Table pin')
    out=ROOT/'runtime/gs-foundation/npc-template-query/pack-npcs.txt';out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(b)
    print('Verified inert table:',len(b),'bytes ->',out)
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--settings',type=Path,required=True);p.add_argument('--dependency-root',type=Path,default=ROOT);a=p.parse_args();extract(a.settings,a.dependency_root)
