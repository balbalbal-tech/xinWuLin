from pathlib import Path
import hashlib,json,shutil,sys,xml.etree.ElementTree as ET,glob
repo=Path(__file__).resolve().parents[2];stage=Path(sys.argv[1]);here=Path(__file__).parent;h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
m=json.loads((stage/'manifest.json').read_text());assert h(stage/'Program.cs')==m['generated_program_sha256']
snapshot=stage/'before-read-error-feedback-20261109';assert not snapshot.exists();snapshot.mkdir()
for name in ['Program.cs','Test.csproj','manifest.json']:shutil.copy2(stage/name,snapshot/name)
(snapshot/'snapshot-sha256.json').write_text(json.dumps({p.name:h(p) for p in snapshot.iterdir()},indent=2)+'\n')
project=ET.parse(stage/'Test.csproj')
for group in project.getroot():
 for el in list(group):
  if el.tag=='Compile' and el.get('Include','').endswith('/RebindTaskCancelledOpen/Baseline.cs'):group.remove(el)
group=ET.SubElement(project.getroot(),'ItemGroup')
for p in [here/'Stubs.cs',repo/'client/UI/NewRebindSourceTaskEntry.cs']:ET.SubElement(group,'Compile',Include=str(p))
project.write(stage/'Test.csproj',encoding='unicode');shutil.copy2(here/'Program.cs',stage/'Program.cs')
sources={}
for el in project.findall('.//Compile'):
 for name in glob.glob(str(stage/el.get('Include'))):
  p=Path(name);sources[str(p)]=h(p)
(stage/'manifest.json').write_text(json.dumps({'fixture':'actual readonly adapter and entry with non-rendering Godot doubles; no visual claim','generated_program_sha256':h(stage/'Program.cs'),'sources':sources},indent=2)+'\n')
print('PREPARED_READ_ERROR_FEEDBACK')
