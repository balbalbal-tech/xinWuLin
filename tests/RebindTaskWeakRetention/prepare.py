from pathlib import Path
import hashlib,json,shutil,sys,xml.etree.ElementTree as ET,subprocess
repo=Path(__file__).resolve().parents[2]; stage=Path(sys.argv[1]); here=Path(__file__).parent
h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert stage.is_dir()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
old=json.loads((stage/'manifest.json').read_text());assert h(stage/'Program.cs')==old['generated_program_sha256']
snapshot=stage/'before-weak-retention-20261109';assert not snapshot.exists();snapshot.mkdir()
for name in ['Program.cs','Test.csproj','manifest.json']:shutil.copy2(stage/name,snapshot/name)
(snapshot/'snapshot-sha256.json').write_text(json.dumps({p.name:h(p) for p in snapshot.iterdir()},indent=2)+'\n')
baseline=subprocess.check_output(['git','show','13d923e6a:client/Business/NewRebindTaskFormAdapter.cs'],cwd=repo,text=True)
assert (here/'StrongBaseline.cs').read_text()=='// Exact pre-fix production source; only class name changed for the control.\n'+baseline.replace('NewRebindTaskFormAdapter','StrongBaselineTaskFormAdapter')
shutil.copy2(here/'Program.cs',stage/'Program.cs')
project=ET.parse(stage/'Test.csproj');group=ET.SubElement(project.getroot(),'ItemGroup');ET.SubElement(group,'Compile',Include=str(here/'StrongBaseline.cs'));project.write(stage/'Test.csproj',encoding='unicode')
(stage/'manifest.json').write_text(json.dumps({'fixture':'pure weak retention; no network or saves','generated_program_sha256':h(stage/'Program.cs'),'baseline_commit':'13d923e6a','sources':{str(p.relative_to(repo)):h(p) for p in [here/'Program.cs',here/'StrongBaseline.cs',repo/'client/Business/NewRebindTaskFormAdapter.cs',repo/'client/UI/NewSourceTaskFormContract.cs']}},indent=2)+'\n')
print('PREPARED_SOURCE_RETENTION_BASELINE_AND_FIX')
