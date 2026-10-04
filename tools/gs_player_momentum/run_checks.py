#!/usr/bin/env python3
import argparse,json,os,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--packages',required=True,type=Path);p.add_argument('--loose-npcs',required=True,type=Path);p.add_argument('--configuration',choices=['Debug','Release','both'],default='both');p.add_argument('--new-only',action='store_true');a=p.parse_args();out=ROOT/'runtime/player-momentum-checks';out.mkdir(parents=True,exist_ok=True);records=[];dn=os.environ['DOTNET'];packs=a.packages.resolve();npcs=a.loose_npcs.resolve()
 def run(cmd,label):
  x=subprocess.run([str(v) for v in cmd],cwd=ROOT,text=True,capture_output=True);text=(x.stdout+x.stderr).replace(str(ROOT),'<staging>');(out/(label+'.txt')).write_text(text);tail='\n'.join(text.rstrip().splitlines()[-5:]);print(label+f' exit{x.returncode}:\n'+tail,flush=True);records.append(dict(check=label,exit=x.returncode,tail=tail))
  if x.returncode:raise ValueError(label)
 run([sys.executable,'-B','tools/gs_player_momentum/check_shared_delta.py'],'shared-delta')
 for module in ['gs_player_momentum'] if a.new_only else ['gs_player_momentum','gs_ini_file_load','gs_ini_clear_recycle','gs_vfs_pack_open']:
  for script in ['verify_elf.py','test_static_contract.py']:run([sys.executable,'-B',f'tools/{module}/{script}','--elf',a.elf.resolve()],module+'-'+script)
 for cfg in ['Debug','Release'] if a.configuration=='both' else [a.configuration]:
  suites=[('player-momentum','GsFoundation.PlayerMomentum/GsFoundation.PlayerMomentum.Tests.csproj','GsFoundation.PlayerMomentum.Tests.dll',[packs/'settings_s.pak',ROOT/'docs/gs-foundation/momentum-specified/evidence/original-result.json',out/('gate-'+cfg+'.json')])]
  if not a.new_only:suites += [('ini-file-load','GsFoundation.IniFileLoad/GsFoundation.IniFileLoad.Tests.csproj','GsFoundation.IniFileLoad.Tests.dll',[packs/'settings_s.pak',ROOT/'docs/gs-foundation/momentum-specified/evidence/original-result.json',out/('original-'+cfg+'.json')])]
  if not a.new_only:suites += [
   ('momentum-owned-reader','GsFoundation.MomentumOwnedReader/GsFoundation.MomentumOwnedReader.Tests.csproj','GsFoundation.IniClearRecycle.Tests.dll',[packs/'settings_s.pak',ROOT/'docs/gs-foundation/momentum-specified/evidence/original-result.json',out/('owned-'+cfg+'.json')]),
   ('ini-clear-recycle','GsFoundation.IniClearRecycle/GsFoundation.IniClearRecycle.Tests.csproj','GsFoundation.IniClearRecycle.Tests.dll',[packs/'settings_s.pak',out/('resource-'+cfg+'.json')]),
   ('vfs-pack-open','GsFoundation.VfsPackOpen/GsFoundation.VfsPackOpen.Tests.csproj','GsFoundation.VfsPackOpen.Tests.dll',[packs/'settings_s.pak',out/('vfs-'+cfg+'.json')]),
   ('package-member-cache','GsFoundation.PackageMemberCache/GsFoundation.PackageMemberCache.Tests.csproj','GsFoundation.PackageMemberCache.Tests.dll',[packs/'settings_s.pak',out/('cache-'+cfg+'.json')]),
   ('packfile-release','GsFoundation.PackFileRelease/GsFoundation.PackFileRelease.Tests.csproj','GsFoundation.PackFileRelease.Tests.dll',[packs,out/('packrelease-'+cfg)]),
   ('pak','GsFoundation.Pak/Recovered.GsPak.Tests.csproj','Recovered.GsPak.Tests.dll',[packs,out/('pak-'+cfg+'.json')]),
   ('tab-integer-getter','GsFoundation.TabIntegerGetter/GsFoundation.TabIntegerGetter.Tests.csproj','GsFoundation.TabIntegerGetter.Tests.dll',[packs/'settings_s.pak',npcs]),
   ('tab-ascii-equals-tail','GsFoundation.TabAsciiEqualsTail/GsFoundation.TabAsciiEqualsTail.Tests.csproj','GsFoundation.TabAsciiEqualsTail.Tests.dll',[packs/'settings_s.pak',npcs,out/('npcs-'+cfg+'.txt')]),
   ('momentum-specified','GsFoundation.MomentumSpecified/GsFoundation.MomentumSpecified.Tests.csproj','GsFoundation.MomentumSpecified.Tests.dll',[packs/'settings_s.pak',out/('specified-'+cfg+'.json')]),
   ('momentum-general','GsFoundation.MomentumGeneral/GsFoundation.MomentumGeneral.Tests.csproj','GsFoundation.MomentumGeneral.Tests.dll',[packs/'settings_s.pak',out/('general-'+cfg+'.json')]),
   ('ini-momentum-getters','GsFoundation.IniMomentumGetters/GsFoundation.IniMomentumGetters.Tests.csproj','GsFoundation.IniMomentumGetters.Tests.dll',[]),
   ('config','GsFoundation.Configuration/Recovered.GsConfiguration.Tests.csproj','Recovered.GsConfiguration.Tests.dll',['tests/GsFoundation.Configuration/reference-vectors.json']),
   ('files','GsFoundation.Files/Recovered.GsFiles.Tests.csproj','Recovered.GsFiles.Tests.dll',[packs,out/('files-'+cfg+'.json')]),
   ('identity-registry','GsFoundation.IdentityRegistry/GsFoundation.IdentityRegistry.Tests.csproj','GsFoundation.IdentityRegistry.Tests.dll',[]),
   ('identity-registry-nodes','GsFoundation.IdentityRegistryNodes/GsFoundation.IdentityRegistryNodes.Tests.csproj','GsFoundation.IdentityRegistryNodes.Tests.dll',[])]
  for name,project,dll,args in suites:
   run([dn,'build','tests/'+project,'-c',cfg,'-m:1'],name+'-build-'+cfg);run([dn,f'runtime/gs-foundation/{name}/bin/tests/{cfg}/net8.0/{dll}',*args],name+'-'+cfg)
  for prefix,relative in ([('gate','player-momentum/evidence/original-result.json')] if a.new_only else [('gate','player-momentum/evidence/original-result.json'),('original','ini-file-load/evidence/original-result.json'),('owned','momentum-owned-reader/evidence/original-result.json'),('resource','ini-clear-recycle/evidence/original-resource-result.json'),('vfs','vfs-pack-open/evidence/original-result.json'),('cache','package-member-cache/evidence/original-result.json'),('specified','momentum-specified/evidence/original-result.json'),('general','momentum-general/evidence/original-general-result.json')]):
   if (out/(prefix+'-'+cfg+'.json')).read_bytes()!=(ROOT/'docs/gs-foundation'/relative).read_bytes():raise ValueError('frozen original output mismatch '+prefix)
 (out/'results.json').write_text(json.dumps(records,indent=2)+'\n');print('PASS: actual shared gate/local52B and16 unchanged current default-reference behavioral suites')
if __name__=='__main__':main()
