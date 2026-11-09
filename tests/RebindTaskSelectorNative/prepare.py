from pathlib import Path
import hashlib,json,shutil,sys,glob,xml.etree.ElementTree as ET
repo=Path(__file__).resolve().parents[2];here=Path(__file__).parent;stage=Path(sys.argv[1]);h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
prior=json.loads((stage/'initial-read-exit-manifest.json').read_text());assert h(stage/'Probe.cs')==prior['sources'][str(stage/'Probe.cs')]
snap=stage/'before-task-selector-20261109';assert not snap.exists();snap.mkdir()
for name in ['Probe.cs','NativeTask.csproj','initial-read-exit-manifest.json']:shutil.copy2(stage/name,snap/(name+'.saved'))
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n')
shutil.copy2(here/'Probe.cs',stage/'Probe.cs');project=ET.parse(stage/'NativeTask.csproj')
for group in project.getroot():
 for el in list(group):
  if el.tag=='Compile' and el.get('Include','').endswith('/RebindTaskInitialReadExitNative/Baseline.cs'):group.remove(el)
ET.SubElement(ET.SubElement(project.getroot(),'ItemGroup'),'Compile',Include=str(repo/'client/UI/NewRebindTaskSelectorView.cs'));project.write(stage/'NativeTask.csproj',encoding='unicode');sources={str(stage/'Probe.cs'):h(stage/'Probe.cs')}
for el in project.findall('.//Compile'):
 for f in glob.glob(el.get('Include').replace('$(Repository)',str(repo))):sources[f]=h(Path(f))
(stage/'selector-manifest.json').write_text(json.dumps({'sources':sources,'old_logs':prior['old_logs'],'assets':prior['assets'],'assemblies':prior['assemblies']},indent=2)+'\n')
assert not (stage/'selector-fresh-save-20261109').exists()
print('PREPARED_NATIVE_SELECTOR_FRESH_TLS_ROOT')
