from pathlib import Path
import hashlib,json,shutil,sys,subprocess,glob,xml.etree.ElementTree as ET
repo=Path(__file__).resolve().parents[2];here=Path(__file__).parent;stage=Path(sys.argv[1]);h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
assert 'PASS TOTAL 20 ACTUAL_SESSION_LIFETIME_GODOT_TLS' in (stage/'native.log').read_text()
assert 'PASS actual UI read cold root unchanged' in (stage/'server.log').read_text()
baseline=subprocess.check_output(['git','show','267c4c258:client/UI/NewRebindSourceTaskEntry.cs'],cwd=repo,text=True)
assert (here/'Baseline.cs').read_text()=='// Exact pre-fix source with class name changed only. Test-only.\n'+baseline.replace('NewRebindSourceTaskEntry','TaskExitBaseline')
snap=stage/'before-entry-exit-20261109';assert not snap.exists();snap.mkdir()
for name in ['Probe.cs','NativeTask.csproj','manifest.json','project.godot']:shutil.copy2(stage/name,snap/(name+'.saved'))
old_logs={n:h(stage/n) for n in ['native.log','server.log']}
(snap/'hashes.json').write_text(json.dumps({'snapshots':{p.name:h(p) for p in snap.iterdir()},'old_logs':old_logs},indent=2)+'\n')
shutil.copy2(here/'Probe.cs',stage/'Probe.cs');project=ET.parse(stage/'NativeTask.csproj');ET.SubElement(ET.SubElement(project.getroot(),'ItemGroup'),'Compile',Include=str(here/'Baseline.cs'));project.write(stage/'NativeTask.csproj',encoding='unicode')
sources={str(stage/'Probe.cs'):h(stage/'Probe.cs')}
for el in project.findall('.//Compile'):
 for f in glob.glob(el.get('Include').replace('$(Repository)',str(repo))):sources[f]=h(Path(f))
(stage/'entry-exit-manifest.json').write_text(json.dumps({'sources':sources,'old_logs':old_logs,'assets':{str(p.relative_to(stage)):h(p) for p in (stage/'assets').rglob('*') if p.is_file()},'assemblies':{p.name:h(p) for p in (stage/'assemblies').iterdir()}},indent=2)+'\n')
print('PREPARED_NATIVE_ENTRY_EXIT_NO_TLS_OR_SAVE')
