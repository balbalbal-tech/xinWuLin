#!/usr/bin/env python3
"""Fresh schema-2 deployments from final binaries, without compilation or old saves.
Optional hardlinks are for immutable DLL/EXE/PDB only; all configuration is private.
Never compile into a hardlinked test deployment or modify its binary files in place.
"""
import argparse,hashlib,json,os,pathlib,shutil
from runtime_skill_cost_manifest import read,require
p=argparse.ArgumentParser();p.add_argument('--binaries',required=True,type=pathlib.Path);p.add_argument('--output',required=True,type=pathlib.Path);p.add_argument('--variant',action='store_true');p.add_argument('--binary-copy-mode',choices=['copy','hardlink'],default='copy');p.add_argument('--variant-kind',choices=['mp','table-gas'],default='mp');a=p.parse_args()
require(not a.output.exists(),'fresh-deployment-required');_,m=read(a.binaries/'config/runtime-skill-costs.json');require(m['sourceProfile']=='original-gs','original-base-required')
def copy(source,target):
 if a.binary_copy_mode=='hardlink' and pathlib.Path(source).suffix in {'.dll','.exe','.pdb'}:return os.link(source,target)
 return shutil.copy2(source,target)
shutil.copytree(a.binaries,a.output,copy_function=copy)
f=a.output/'config/runtime-skill-costs.json'
if a.variant:
 from runtime_skill_cost_variant import change
 m=change(f,a.output/'config/runtime-skill-sources',a.variant_kind)
ledger={str(x.relative_to(a.output)):hashlib.sha256(x.read_bytes()).hexdigest() for x in sorted(a.output.rglob('*')) if x.is_file() and x.suffix in {'.dll','.exe'}}
(a.output/'binary-ledger.json').write_text(json.dumps(ledger,indent=2)+'\n')
print(json.dumps(dict(variant=a.variant,identity=hashlib.sha256(f.read_bytes()).hexdigest().upper(),binaries=len(ledger),binaryCopyMode=a.binary_copy_mode,costs={r['sourceSkillId']:r['cost'] for r in m['rows']})))
