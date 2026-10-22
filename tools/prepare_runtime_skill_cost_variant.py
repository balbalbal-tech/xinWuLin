#!/usr/bin/env python3
"""Two fresh deployments from one final binary directory; no compiler or old saves."""
import argparse,hashlib,json,pathlib,re,shutil
p=argparse.ArgumentParser();p.add_argument('--binaries',required=True,type=pathlib.Path);p.add_argument('--output',required=True,type=pathlib.Path);p.add_argument('--variant',action='store_true');a=p.parse_args()
if a.output.exists():raise SystemExit('fresh-deployment-required')
shutil.copytree(a.binaries,a.output)
f=a.output/'config/runtime-skill-costs.json';m=json.loads(f.read_text())
if m['sourceProfile']!='original-gs':raise SystemExit('original-base-required')
if a.variant:
 from runtime_skill_cost_variant import change
 m=change(f,a.output/'config/runtime-skill-sources')
# Inventory every managed executable/library: the deployment has no generator/compiler step.
ledger={str(x.relative_to(a.output)):hashlib.sha256(x.read_bytes()).hexdigest() for x in sorted(a.output.rglob('*')) if x.is_file() and x.suffix in {'.dll','.exe'}}
(a.output/'binary-ledger.json').write_text(json.dumps(ledger,indent=2)+'\n')
print(json.dumps(dict(variant=a.variant,identity=hashlib.sha256(f.read_bytes()).hexdigest().upper(),binaries=len(ledger),costs={r['sourceSkillId']:r['manaCost'] for r in m['rows']})))
