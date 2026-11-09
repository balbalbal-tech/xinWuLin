from pathlib import Path
import hashlib,json,shutil,sys,glob,subprocess,xml.etree.ElementTree as ET
repo=Path(__file__).resolve().parents[2];here=Path(__file__).parent;stage=Path(sys.argv[1]);h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
prior=json.loads((stage/'selector-manifest.json').read_text());assert h(stage/'Probe.cs')==prior['sources'][str(stage/'Probe.cs')]
for n in ['NewRebindGuideDialogueView.cs','NewRebindGuideDialogueView.Lifetime.cs']:
 source=subprocess.check_output(['git','show','29211d1ca:client/UI/'+n],cwd=repo,text=True)
 assert (here/n.replace('NewRebindGuideDialogueView','OldDialogueView')).read_text()=='// Exact 29211d1ca view source, class name changed only for control.\n'+source.replace('NewRebindGuideDialogueView','OldDialogueView')
snap=stage/'before-dialogue-dismiss-20261109';assert not snap.exists();snap.mkdir()
for name in ['Probe.cs','NativeTask.csproj','selector-manifest.json']:shutil.copy2(stage/name,snap/(name+'.saved'))
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n')
shutil.copy2(here/'Probe.cs',stage/'Probe.cs');project=ET.parse(stage/'NativeTask.csproj');group=ET.SubElement(project.getroot(),'ItemGroup')
for p in [repo/'client/UI/NewRebindGuideDialogueView.cs',repo/'client/UI/NewRebindGuideDialogueView.Lifetime.cs',repo/'client/UI/NewQuest1201ConditionAssets.cs',here/'OldDialogueView.cs',here/'OldDialogueView.Lifetime.cs']:ET.SubElement(group,'Compile',Include=str(p))
project.write(stage/'NativeTask.csproj',encoding='unicode');sources={str(stage/'Probe.cs'):h(stage/'Probe.cs')}
for el in project.findall('.//Compile'):
 for f in glob.glob(el.get('Include').replace('$(Repository)',str(repo))):sources[f]=h(Path(f))
(stage/'dialogue-dismiss-manifest.json').write_text(json.dumps({'sources':sources,'old_logs':prior['old_logs'],'assets':prior['assets'],'assemblies':prior['assemblies']},indent=2)+'\n')
print('PREPARED_NATIVE_DIALOGUE_DISMISS')
