#!/usr/bin/env python3
"""Verify independent original/NEW deployments use the exact same final binaries."""
import argparse,hashlib,json,pathlib
from runtime_skill_cost_manifest import read as read_manifest
p=argparse.ArgumentParser();p.add_argument('original',type=pathlib.Path);p.add_argument('variant',type=pathlib.Path);a=p.parse_args()
def read(d):
 ledger=json.loads((d/'binary-ledger.json').read_text())
 actual={str(x.relative_to(d)):hashlib.sha256(x.read_bytes()).hexdigest() for x in sorted(d.rglob('*')) if x.is_file() and x.suffix in {'.dll','.exe'}}
 if actual!=ledger:raise SystemExit('binary-ledger-no-longer-current')
 raw,manifest=read_manifest(d/'config/runtime-skill-costs.json')
 return actual,manifest,hashlib.sha256(raw).hexdigest().upper()
x,m,sha=read(a.original);y,n,newsha=read(a.variant)
if x!=y or not {'Jianxia2.Shared.dll','Jianxia2.BusinessHost.dll','Jianxia2.Client.dll'}.issubset(x):raise SystemExit('same-final-host-client-shared-binaries-not-proven')
if sha==newsha or m['sourceProfile']!='original-gs' or n['sourceProfile']!='NEW-test-variant':raise SystemExit('explicit-two-content-identities-required')
print(json.dumps({'sameBinaries':len(x),'originalIdentity':sha,'variantIdentity':newsha,'hostSha256':x['Jianxia2.BusinessHost.dll'],'clientSha256':x['Jianxia2.Client.dll'],'sharedSha256':x['Jianxia2.Shared.dll'],'originalCosts':{r['sourceSkillId']:r['cost'] for r in m['rows']},'NEWCosts':{r['sourceSkillId']:r['cost'] for r in n['rows']}},indent=2))
