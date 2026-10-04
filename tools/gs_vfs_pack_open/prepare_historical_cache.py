#!/usr/bin/env python3
import argparse,hashlib,json,shutil,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];MANIFEST='docs/gs-foundation/package-member-cache/evidence/delivery-whitelist.json';REL='server/GS/PackageMemberCache/Recovered_PackageMemberCache.cs'
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh historical directory required')
 m=json.loads((ROOT/MANIFEST).read_text());files={r['path'] for k in ['newFiles','dependencies'] for r in m[k]}|{MANIFEST}
 for rel in files:
  src=ROOT/rel if rel!=REL else ROOT/'docs/gs-foundation/vfs-pack-open/evidence/cache-before.cs.txt';q=dest/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,q)
 subprocess.run([sys.executable,'-B',str(dest/'tools/gs_package_member_cache/check_whitelist.py'),'--published-root',str(a.published_root.resolve())],check=True)
 print(f'PASS: {len(files)} historical source files; original strict manifest and checker unchanged')
