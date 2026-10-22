#!/usr/bin/env python3
"""Source-only export precedes Host compilation; v1 artifacts are never overwritten."""
import argparse,subprocess,tempfile
from pathlib import Path
from generate_blade_mana_v2 import generate
def main():
 root=Path(__file__).resolve().parents[1];p=argparse.ArgumentParser();p.add_argument('--dotnet',default='dotnet');p.add_argument('--check',action='store_true');a=p.parse_args()
 project=root/'tests/ExportBladeManaV2/ExportBladeManaV2.csproj'
 subprocess.run([a.dotnet,'build',str(project),'-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],check=True)
 with tempfile.TemporaryDirectory() as temp:
  snapshot=Path(temp)/'costs.json';subprocess.run([a.dotnet,str(project.parent/'bin/Debug/net8.0/Jianxia2.BusinessScripts.Tests.dll'),str(root),str(snapshot)],check=True)
  raw=snapshot.read_bytes();shared,tokens=generate(raw)
  artifacts={'config/blade-mana-v2.generated.json':raw,'shared/MobileBladeManaV2.Generated.cs':shared.encode(),'server/GS/WalkStep/ConfiguredSkillManaDebit.V2.Generated.cs':tokens.encode()}
  if a.check:
   for name,data in artifacts.items():
    if (root/name).read_bytes()!=data:raise SystemExit('mana_v2_stale:'+name)
  else:
   for name,data in artifacts.items():(root/name).parent.mkdir(parents=True,exist_ok=True);(root/name).write_bytes(data)
 # Host consumes the newly generated shared costs, not the other way round.
 subprocess.run([a.dotnet,'build',str(root/'server-business/Online/Jianxia2.BusinessHost.csproj'),'-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],check=True)
 project=root/'tests/BladeManaV2/BladeManaV2.csproj'
 subprocess.run([a.dotnet,'build',str(project),'-m:1','--disable-build-servers','-p:UseSharedCompilation=false','-p:BuildProjectReferences=false'],check=True)
 subprocess.run([a.dotnet,str(project.parent/'bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll')],check=True)
 print('PASS original source -> shared/token generation -> actual Host definition validation')
if __name__=='__main__':main()
