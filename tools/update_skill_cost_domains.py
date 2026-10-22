#!/usr/bin/env python3
"""Source-only Lua export first, then shared/runtime generation, then optional real Host verification.
Published cost domains are immutable. Source changes here create a new isolated
candidate, not a hot migration or permission to reinterpret existing receipts.
"""
raise SystemExit("Retired compiled-cost generator: current root schema loads config/runtime-skill-costs.json at startup. Use matching source/config deployments, not regenerated C#.")
import argparse,pathlib,subprocess,tempfile
from generate_skill_cost_domains import generate
p=argparse.ArgumentParser();p.add_argument('--root',type=pathlib.Path,default=pathlib.Path(__file__).resolve().parents[1]);p.add_argument('--dotnet',required=True);p.add_argument('--source-root',type=pathlib.Path);p.add_argument('--check',action='store_true');p.add_argument('--verify-host',action='store_true');a=p.parse_args();root=a.root.resolve()
def run(*args):subprocess.run([a.dotnet,*map(str,args)],check=True,cwd=root)
with tempfile.TemporaryDirectory(prefix='skill-cost-domains-') as tmp:
 out=pathlib.Path(tmp)/'export.json'
 run('build',root/'tests/ExportSkillCostDomains/ExportSkillCostDomains.csproj','-m:1','--disable-build-servers','-p:UseSharedCompilation=false')
 run(root/'tests/ExportSkillCostDomains/bin/Debug/net8.0/Jianxia2.BusinessScripts.Tests.dll',root,out,*([a.source_root.resolve()] if a.source_root else []))
 raw=out.read_bytes();shared,runtime=generate(raw)
 outputs={'config/ordinary-mp-domains.generated.json':raw,'shared/MobileSkillCostDomains.Generated.cs':shared.encode(),'server/GS/WalkStep/ConfiguredSkillManaDebit.Domains.Generated.cs':runtime.encode()}
 if a.check:
  for name,data in outputs.items():
   if not (root/name).exists() or (root/name).read_bytes()!=data:raise SystemExit('generated drift: '+name)
  print('PASS source-only export/generation check; production outputs unchanged')
 else:
  for name,data in outputs.items():(root/name).write_bytes(data)
  print('UPDATED generated cost candidates; no historical save is migrated')
 if a.verify_host:
  run('build',root/'tests/VerifySkillCostDomains/VerifySkillCostDomains.csproj','-m:1','--disable-build-servers','-p:UseSharedCompilation=false')
  run(root/'tests/VerifySkillCostDomains/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll',root)
