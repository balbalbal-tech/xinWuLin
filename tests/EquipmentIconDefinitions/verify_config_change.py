"""Isolated positive configuration remap and negative name/tuple/source provenance probes."""
import argparse,json,pathlib,shutil,tempfile,subprocess,os
R=pathlib.Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser();p.add_argument('--evidence',type=pathlib.Path,required=True);a=p.parse_args();a.evidence.mkdir(parents=True,exist_ok=True)
 for mode in ('remap','name','tuple','source'):
  with tempfile.TemporaryDirectory(prefix='equipment-icon-probe-') as tmp:
   r=pathlib.Path(tmp)
   for f in ('shared','client/Business','scripts','tests/EquipmentIconDefinitions'):
    shutil.copytree(R/f,r/f,ignore=shutil.ignore_patterns('bin','obj','__pycache__'))
   config=r/'client/Business/Data/EquipmentAppearance.v1.json';d=json.loads(config.read_bytes());blade=next(x for x in d['weapons'] if x['unityItem']==1001)
   if mode=='remap':blade['unityItem']=900001
   elif mode=='name':blade['name']='unproven'
   elif mode=='tuple':blade['particular']=999999
   else:d['source']['weaponSourceSha256']='0'*64
   config.write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n')
   subprocess.run(['python',str(r/'scripts/generate_equipment_appearance.py')],check=True)
   env=dict(os.environ,HOME=str(r/'home'),DOTNET_CLI_HOME=str(r/'home'),XDG_DATA_HOME=str(r/'xdg'),XDG_CACHE_HOME=str(r/'cache'))
   for k in ('HOME','XDG_DATA_HOME','XDG_CACHE_HOME'):pathlib.Path(env[k]).mkdir()
   b=subprocess.run(['dotnet','build',str(r/'tests/EquipmentIconDefinitions/EquipmentIconDefinitions.csproj'),'-c','Release','-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],capture_output=True,text=True,env=env);(a.evidence/f'icon-probe-{mode}-build.log').write_text(b.stdout+b.stderr);b.check_returncode()
   t=subprocess.run(['dotnet',str(r/'tests/EquipmentIconDefinitions/bin/Release/net8.0/EquipmentIconDefinitions.dll'),'--config-probe' if mode=='remap' else '--reject-blade'],capture_output=True,text=True,env=env);(a.evidence/f'icon-probe-{mode}-tests.log').write_text(t.stdout+t.stderr);t.check_returncode()
   assert (r/'client/Business/CombatTestItemIconCatalog.cs').read_bytes()==(R/'client/Business/CombatTestItemIconCatalog.cs').read_bytes()
   print(mode,t.stdout.strip(),flush=True)
if __name__=='__main__':main()
