from pathlib import Path
import hashlib,json,shutil,sys,xml.etree.ElementTree as ET,subprocess
repo=Path(__file__).resolve().parents[2];stage=Path(sys.argv[1]);here=Path(__file__).parent;h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
m=json.loads((stage/'manifest.json').read_text());assert h(stage/'Program.cs')==m['generated_program_sha256']
snapshot=stage/'before-cancelled-open-20261109';assert not snapshot.exists();snapshot.mkdir()
for name in ['Program.cs','Test.csproj','manifest.json']:shutil.copy2(stage/name,snapshot/name)
(snapshot/'snapshot-sha256.json').write_text(json.dumps({p.name:h(p) for p in snapshot.iterdir()},indent=2)+'\n')
baseline=subprocess.check_output(['git','show','8885cb585:client/Business/NewRebindTaskFormAdapter.cs'],cwd=repo,text=True)
assert (here/'Baseline.cs').read_text()=='// Exact pre-fix source; only class name changes for isolated comparison.\n'+baseline.replace('NewRebindTaskFormAdapter','CancelledOpenBaseline')
project=ET.parse(stage/'Test.csproj');assert 'StrongBaseline' not in (stage/'Test.csproj').read_text();ET.SubElement(ET.SubElement(project.getroot(),'ItemGroup'),'Compile',Include=str(here/'Baseline.cs'));project.write(stage/'Test.csproj',encoding='unicode')
shutil.copy2(here/'Program.cs',stage/'Program.cs')
(stage/'manifest.json').write_text(json.dumps({'fixture':'precancelled task open; no network or saves','generated_program_sha256':h(stage/'Program.cs'),'sources':{str(p.relative_to(repo)):h(p) for p in [here/'Program.cs',here/'Baseline.cs',repo/'client/Business/NewRebindTaskFormAdapter.cs']}},indent=2)+'\n')
print('PREPARED_CANCELLED_OPEN_CONTROL_AND_FIX')
