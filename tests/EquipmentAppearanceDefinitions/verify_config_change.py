"""Compile production selectors against a temporary config-only presentation addition."""
import argparse,copy,hashlib,json,os,pathlib,shutil,subprocess,sys,tempfile
ROOT=pathlib.Path(__file__).resolve().parents[2];DATA=pathlib.Path('client/Business/Data/EquipmentAppearance.v1.json');GENERATED=pathlib.Path('client/Business/CombatTestEquipmentAppearance.cs');ORDINARY=pathlib.Path('client/Business/OrdinaryPlayerEquipmentAppearance.cs')
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--evidence',type=pathlib.Path,required=True);a=p.parse_args();a.evidence.mkdir(parents=True,exist_ok=True);dotnet=shutil.which('dotnet')
 if not dotnet:raise RuntimeError('dotnet SDK required')
 sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();before=sha(ROOT/ORDINARY)
 with tempfile.TemporaryDirectory(prefix='equipment-config-probe-') as tmp:
  root=pathlib.Path(tmp)
  for relative in ('shared','client/Business','scripts','tests/EquipmentAppearanceDefinitions'):shutil.copytree(ROOT/relative,root/relative,ignore=shutil.ignore_patterns('bin','obj','__pycache__'))
  shutil.copy2(ROOT/'tests/EquipmentAppearanceResources.targets',root/'tests/EquipmentAppearanceResources.targets')
  shutil.copy2(ROOT/'tests/EquipmentLocomotionResources.targets',root/'tests/EquipmentLocomotionResources.targets')
  (root/'client/World').mkdir(parents=True,exist_ok=True)
  shutil.copy2(ROOT/'client/World/SourceEquippedLocomotion.cs',root/'client/World/SourceEquippedLocomotion.cs')
  (root/'config/combat-test').mkdir(parents=True,exist_ok=True)
  shutil.copy2(ROOT/'config/combat-test/equipment-visual-aliases.v1.json',root/'config/combat-test/equipment-visual-aliases.v1.json')
  shutil.copy2(ROOT/'config/runtime-skill-costs.json',root/'config/runtime-skill-costs.json')
  d=json.loads((root/DATA).read_text());r=copy.deepcopy(d['weapons'][0]);r.update(symbol='ConfigurationOnlyProbe',unityItem=900001,particular=900001,name='Synthetic presentation fixture',combatTestLookup=False);d['weapons'].append(r);(root/DATA).write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n')
  env=dict(os.environ,DOTNET_CLI_HOME=str(root/'dotnet-home'),DOTNET_GENERATE_ASPNET_CERTIFICATE='false',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1')
  subprocess.run([sys.executable,str(root/'scripts/generate_equipment_appearance.py')],check=True,env=env)
  assert (ROOT/GENERATED).read_bytes()==(root/GENERATED).read_bytes() and sha(root/ORDINARY)==before
  project=root/'tests/EquipmentAppearanceDefinitions/EquipmentAppearanceDefinitions.csproj'
  build=subprocess.run([dotnet,'build',str(project),'-c','Release','-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],env=env,capture_output=True,text=True);(a.evidence/'configuration-change-build.log').write_text(build.stdout+build.stderr);build.check_returncode()
  run=subprocess.run([dotnet,str(project.parent/'bin/Release/net8.0/EquipmentAppearanceDefinitions.dll'),'--configuration-probe'],env=env,capture_output=True,text=True);(a.evidence/'configuration-change-run.log').write_text(run.stdout+run.stderr);run.check_returncode()
  (a.evidence/'configuration-change-proof.json').write_text(json.dumps(dict(result='PASS',syntheticUnityType=900001,shipped=False,changedInputs=[str(DATA)],unchangedRuntimeReader=str(GENERATED),ordinarySelectorSha256=before,handwrittenConsumerUnchanged=True,output=run.stdout.strip(),scope='Presentation only; no server admission or GPU claim.'),indent=2)+'\n');print(run.stdout.strip())
if __name__=='__main__':main()
