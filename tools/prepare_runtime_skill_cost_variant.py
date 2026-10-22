#!/usr/bin/env python3
"""Two fresh deployments from one final binary directory; no compiler or old saves."""
import argparse,hashlib,json,pathlib,re,shutil
p=argparse.ArgumentParser();p.add_argument('--binaries',required=True,type=pathlib.Path);p.add_argument('--output',required=True,type=pathlib.Path);p.add_argument('--variant',action='store_true');a=p.parse_args()
if a.output.exists():raise SystemExit('fresh-deployment-required')
shutil.copytree(a.binaries,a.output)
f=a.output/'config/runtime-skill-costs.json';m=json.loads(f.read_text())
if m['sourceProfile']!='original-gs':raise SystemExit('original-base-required')
if a.variant:
 for skill,cost in {107:9,110:7,24:6}.items():
  row=next(r for r in m['rows'] if r['sourceSkillId']==skill);source=row['source'];s=a.output/'config/runtime-skill-sources'/source['localPath'];raw=s.read_bytes()
  pattern=rb'("cost_mana_point"\s*,\s*\{\{1,)\d+(\})'
  raw,n=re.subn(pattern,lambda x:x[1]+str(cost).encode()+x[2],raw)
  if n!=1:raise SystemExit('variant-source-anchor')
  s.write_bytes(raw);source.update(bytes=len(raw),sha256=hashlib.sha256(raw).hexdigest(),gitBlob=hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest());row['manaCost']=cost
 m['sourceProfile']='NEW-test-variant';m['description']='NEW isolated cost-only source derivatives: GS107 L1=9, GS110 L1=7, GS24 L1=6. Not original GS bytes; damage sources unchanged.'
 f.write_text(json.dumps(m,ensure_ascii=False,indent=2)+'\n')
# Inventory every managed executable/library: the deployment has no generator/compiler step.
ledger={str(x.relative_to(a.output)):hashlib.sha256(x.read_bytes()).hexdigest() for x in sorted(a.output.rglob('*')) if x.is_file() and x.suffix in {'.dll','.exe'}}
(a.output/'binary-ledger.json').write_text(json.dumps(ledger,indent=2)+'\n')
print(json.dumps(dict(variant=a.variant,identity=hashlib.sha256(f.read_bytes()).hexdigest().upper(),binaries=len(ledger),costs={r['sourceSkillId']:r['manaCost'] for r in m['rows']})))
