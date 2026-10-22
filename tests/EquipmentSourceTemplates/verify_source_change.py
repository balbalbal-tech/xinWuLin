"""Synthetic isolated source-row change proves generated templates consume original columns."""
import argparse,hashlib,json,os,pathlib,shutil,subprocess,sys,tempfile
R=pathlib.Path(__file__).resolve().parents[2]
CONFIG='config/ordinary/weapon-source-templates.v1.json';SOURCE='server-business/Online/CombatTestItems/Resources/original/settings/item/weapon.txt';GENERATED='server-business/Online/MobileWeaponSourceTemplates.Generated.cs'
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--evidence',type=pathlib.Path,required=True);a=p.parse_args();a.evidence.mkdir(parents=True,exist_ok=True);dotnet=shutil.which('dotnet')
 if not dotnet:raise RuntimeError('dotnet SDK required')
 with tempfile.TemporaryDirectory(prefix='weapon-source-probe-') as tmp:
  root=pathlib.Path(tmp)
  for relative in ('server/GS/EquipmentAttackSource','tests/EquipmentSourceTemplates'):shutil.copytree(R/relative,root/relative,ignore=shutil.ignore_patterns('bin','obj','__pycache__'))
  for relative in (CONFIG,SOURCE,GENERATED,'server-business/Online/GsWeaponSourceCatalog.cs','scripts/generate_weapon_source_templates.py'):
   (root/relative).parent.mkdir(parents=True,exist_ok=True);shutil.copy2(R/relative,root/relative)
  source=(root/SOURCE).read_bytes();lines=source.decode('gbk').splitlines(keepends=True);c=lines[97].rstrip('\r\n').split('\t');assert c[0]=='戒刀' and c[9]=='20;40';c[9]='21;40';lines[97]='\t'.join(c)+'\r\n';changed=''.join(lines).encode('gbk');(root/SOURCE).write_bytes(changed)
  data=json.loads((root/CONFIG).read_bytes());data['sourceSha256']=hashlib.sha256(changed).hexdigest();(root/CONFIG).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n')
  env=dict(os.environ,HOME=str(root/'home'),DOTNET_CLI_HOME=str(root/'home'),XDG_DATA_HOME=str(root/'xdg'),XDG_CACHE_HOME=str(root/'cache'),DOTNET_GENERATE_ASPNET_CERTIFICATE='false',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1')
  for k in ('HOME','XDG_DATA_HOME','XDG_CACHE_HOME'):pathlib.Path(env[k]).mkdir(parents=True,exist_ok=True)
  subprocess.run([sys.executable,str(root/'scripts/generate_weapon_source_templates.py')],check=True,env=env)
  project=root/'tests/EquipmentSourceTemplates/EquipmentSourceTemplates.csproj'
  b=subprocess.run([dotnet,'build',str(project),'-c','Release','-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],env=env,capture_output=True,text=True);(a.evidence/'template-source-change-build.log').write_text(b.stdout+b.stderr);b.check_returncode()
  t=subprocess.run([dotnet,str(project.parent/'bin/Release/net8.0/EquipmentSourceTemplates.dll'),'--source-probe'],env=env,capture_output=True,text=True);(a.evidence/'template-source-change-tests.log').write_text(t.stdout+t.stderr);t.check_returncode()
  assert (root/'tests/EquipmentSourceTemplates/Program.cs').read_bytes()==(R/'tests/EquipmentSourceTemplates/Program.cs').read_bytes()
  (a.evidence/'template-source-change-proof.json').write_text(json.dumps(dict(result='PASS',synthetic=True,shipped=False,sourceLine=98,sourceColumn=9,oldCell='20;40',newCell='21;40',handwrittenRuntimeUnchanged=True,output=t.stdout.strip()),indent=2)+'\n');print(t.stdout.strip())
if __name__=='__main__':main()
