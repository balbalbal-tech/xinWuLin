#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--packages',required=True,type=Path);p.add_argument('--configuration',choices=['Debug','Release','both'],default='both');a=p.parse_args();out=ROOT/'runtime/vfs-checks';out.mkdir(parents=True,exist_ok=True);dn=os.environ['DOTNET'];records=[]
 def run(cmd,name):
  t=subprocess.run([str(v) for v in cmd],cwd=ROOT,text=True,capture_output=True);s=(t.stdout+t.stderr).replace(str(ROOT),'<staging>');(out/(name+'.txt')).write_text(s);tail='\n'.join(s.rstrip().splitlines()[-5:]);print(name+f' exit{t.returncode}:\n'+tail,flush=True);records.append(dict(name=name,exit=t.returncode,tail=tail))
  if t.returncode:raise ValueError(name)
 run([sys.executable,'-B','tools/gs_vfs_pack_open/verify_elf.py','--elf',a.elf.resolve()],'static')
 run([sys.executable,'-B','tools/gs_vfs_pack_open/test_static_contract.py','--elf',a.elf.resolve()],'static-negatives')
 run([sys.executable,'-B','tools/gs_vfs_pack_open/check_shared_delta.py'],'shared-delta')
 for cfg in ['Debug','Release'] if a.configuration=='both' else [a.configuration]:
  suites=[('vfs','tests/GsFoundation.VfsPackOpen/GsFoundation.VfsPackOpen.Tests.csproj','vfs-pack-open','GsFoundation.VfsPackOpen.Tests.dll',[a.packages.resolve()/'settings_s.pak',out/('original-'+cfg+'.json')]),('cache','tests/GsFoundation.PackageMemberCache/GsFoundation.PackageMemberCache.Tests.csproj','package-member-cache','GsFoundation.PackageMemberCache.Tests.dll',[a.packages.resolve()/'settings_s.pak',out/('cache-'+cfg+'.json')]),('files','tests/GsFoundation.Files/Recovered.GsFiles.Tests.csproj','files','Recovered.GsFiles.Tests.dll',[a.packages.resolve(),out/('files-'+cfg+'.json')]),('pack-release','tests/GsFoundation.PackFileRelease/GsFoundation.PackFileRelease.Tests.csproj','packfile-release','GsFoundation.PackFileRelease.Tests.dll',[a.packages.resolve(),out/('pack-release-'+cfg)]),('pak','tests/GsFoundation.Pak/Recovered.GsPak.Tests.csproj','pak','Recovered.GsPak.Tests.dll',[a.packages.resolve(),out/('pak-'+cfg+'.json')])]
  for name,project,directory,dll,args in suites:
   run([dn,'build',project,'-c',cfg,'-m:1'],name+'-build-'+cfg);run([dn,f'runtime/gs-foundation/{directory}/bin/tests/{cfg}/net8.0/{dll}',*args],name+'-'+cfg)
  if (out/('original-'+cfg+'.json')).read_bytes()!=(ROOT/'docs/gs-foundation/vfs-pack-open/evidence/original-result.json').read_bytes():raise ValueError('original result differs')
  if (out/('cache-'+cfg+'.json')).read_bytes()!=(ROOT/'docs/gs-foundation/package-member-cache/evidence/original-result.json').read_bytes():raise ValueError('unchanged cache original result differs')
 (out/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS: current VFS and four unchanged behavioral suites with default references')
if __name__=='__main__':main()
