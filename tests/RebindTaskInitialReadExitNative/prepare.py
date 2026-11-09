from pathlib import Path
import hashlib,json,shutil,sys,subprocess,glob,xml.etree.ElementTree as ET
repo=Path(__file__).resolve().parents[2];here=Path(__file__).parent;stage=Path(sys.argv[1]);h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
prior=json.loads((stage/'entry-exit-final-manifest.json').read_text());assert h(stage/'Probe.cs')==prior['sources'][str(stage/'Probe.cs')]
baseline=subprocess.check_output(['git','show','899da8b6e:client/UI/NewRebindSourceTaskEntry.cs'],cwd=repo,text=True)
assert (here/'Baseline.cs').read_text()=='// Exact 899da8b6e entry source; only class name differs for the native control.\n'+baseline.replace('NewRebindSourceTaskEntry','TaskInitialExitBaseline')
snap=stage/'before-initial-read-exit-20261109';assert not snap.exists();snap.mkdir()
for name in ['Probe.cs','NativeTask.csproj','entry-exit-final-manifest.json']:shutil.copy2(stage/name,snap/(name+'.saved'))
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n')
shutil.copy2(here/'Probe.cs',stage/'Probe.cs');project=ET.parse(stage/'NativeTask.csproj')
for el in project.findall('.//Compile'):
 if el.get('Include','').endswith('/RebindTaskExitNative/Baseline.cs'):el.set('Include',str(here/'Baseline.cs'))
project.write(stage/'NativeTask.csproj',encoding='unicode');sources={str(stage/'Probe.cs'):h(stage/'Probe.cs')}
for el in project.findall('.//Compile'):
 for f in glob.glob(el.get('Include').replace('$(Repository)',str(repo))):sources[f]=h(Path(f))
(stage/'initial-read-exit-manifest.json').write_text(json.dumps({'sources':sources,'old_logs':prior['old_logs'],'assets':prior['assets'],'assemblies':prior['assemblies']},indent=2)+'\n')
print('PREPARED_NATIVE_INITIAL_READ_EXIT')
