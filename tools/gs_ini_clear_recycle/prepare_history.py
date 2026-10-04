#!/usr/bin/env python3
"""Reconstruct unchanged strict manifests; never silently repin them to new KIni source."""
import argparse,hashlib,importlib.util,json,shutil,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/ini-clear-recycle/evidence'
def sha(b):return hashlib.sha256(b).hexdigest()
def prepare(dest):
 dest.resolve().relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh historical output required')
 before=(E/'KIniFile.before.cs.txt').read_bytes()
 if sha(before)!='247aa751d87165264a44c9ae6f6c70c73dd074a9e849c95b82577a694d10dbd6':raise ValueError('old KIni identity')
 manifest='docs/gs-foundation/momentum-specified/evidence/delivery-whitelist.json';m=json.loads((ROOT/manifest).read_text());old=dest/'specified'
 for row in m['newFiles']+m['dependencies']+[dict(path=manifest)]:
  rel=row['path'];data=before if rel=='server/GS/Configuration/KIniFile.cs' else (ROOT/rel).read_bytes()
  if 'sha256' in row and sha(data)!=row['sha256']:raise ValueError('historical manifest hash '+rel)
  q=old/rel;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(data)
 spec=importlib.util.spec_from_file_location('specified_history_checker',old/'tools/gs_momentum_specified/check_whitelist.py');c=importlib.util.module_from_spec(spec);spec.loader.exec_module(c);c.verify(old,old)
 frozen='docs/gs-foundation/config-dotnet/FROZEN.sha256';historic=dest/'config'
 replacements={'server/GS/Configuration/KIniFile.cs':ROOT/'docs/gs-foundation/ini-momentum-getters/evidence/KIniFile.before.cs.txt','server/GS/Configuration/KTabFile.cs':ROOT/'docs/gs-foundation/tab-integer-getter/evidence/KTabFile.before.cs.txt'}
 for line in (ROOT/frozen).read_text().splitlines():
  expected,rel=line.split(None,1);data=replacements.get(rel,ROOT/rel).read_bytes()
  if sha(data)!=expected:raise ValueError('strict original Config identity '+rel)
  q=historic/rel;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(data)
 q=historic/frozen;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes((ROOT/frozen).read_bytes())
 print('PASS:102-file strict historical Specified with KIni247aa/KTab78ac; original Config FROZEN remains exact; General10d bridge remains inside historical Specified')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);a=p.parse_args();prepare(a.output.resolve())
