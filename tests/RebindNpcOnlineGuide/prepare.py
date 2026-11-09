from pathlib import Path
import json,hashlib,shutil,xml.etree.ElementTree as E,subprocess
repo=Path(__file__).resolve().parents[2];base=repo.parent;stage=base/'rebind-task-lifetime-native-stage-04';here=Path(__file__).parent
h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2415919104
plan=json.loads((here/'source-plan.json').read_text())
snap=stage/'before-npc-online-guide-20261109';assert not snap.exists();snap.mkdir()
for name in ['Probe.cs','RootGuide.cs','NativeTask.csproj','project.godot','root-guide-r2-manifest.json']:shutil.copy2(stage/name,snap/name)
oldbin=stage/'.godot/mono/temp/bin/Debug';(snap/'outputs').mkdir()
for name in ['Jianxia2.BusinessHost.Tests.dll','Jianxia2.BusinessHost.Tests.pdb','Jianxia2.BusinessHost.Tests.deps.json','Jianxia2.Shared.dll','Jianxia2.Shared.pdb','MobileWorldProtocol.dll','MobileAttributeProtocol.dll']:
 if (oldbin/name).exists():shutil.copy2(oldbin/name,snap/'outputs'/name)
(snap/'hashes.json').write_text(json.dumps({str(p.relative_to(snap)):h(p) for p in snap.rglob('*') if p.is_file()},indent=2)+'\n')
project=E.parse(snap/'NativeTask.csproj');root=project.getroot()
for group in root:
 for el in list(group):
  if el.tag in ['Compile','Reference']:group.remove(el)
props=next(root.iter('PropertyGroup'));E.SubElement(props,'AssemblySearchPaths').text='{HintPathFromItem};{RawFileName};{TargetFrameworkDirectory}'
group=E.SubElement(root,'ItemGroup')
E.SubElement(group,'Reference',Include='$(HostAssemblyDirectory)/*.dll',Exclude=';'.join('$(HostAssemblyDirectory)/'+s for s in plan['host_wildcard_exclude']))
for p,sha in plan['unique_references'].items():
 assert h(Path(p))==sha
 el=E.SubElement(group,'Reference',Include=Path(p).stem);E.SubElement(el,'HintPath').text=p;E.SubElement(el,'Private').text='true'
paths=set(plan['sources']);paths.remove(str(repo/'client/Business/NewRebindQueuedSessionRoot.cs'))
# Exact published root only, not the stopped login scene's unverified accessor.
(stage/'RootGuide.cs').write_bytes(subprocess.check_output(['git','show','HEAD:client/Business/NewRebindQueuedSessionRoot.cs'],cwd=repo))
paths.update([str(stage/'RootGuide.cs'),str(stage/'Probe.cs')])
for p in sorted(paths):E.SubElement(group,'Compile',Include=p)
actor=E.parse(repo/'tests/RebindNpcActorSelection/ActorViewThinBaseline.csproj')
for n in actor.iter('EmbeddedResource'):E.SubElement(group,'EmbeddedResource',**n.attrib)
project.write(stage/'NativeTask.csproj',encoding='unicode')
source=(snap/'Probe.cs').read_text();start=source.index('service.Dispose();entered.Dispose();game.Dispose();');end=source.index('\n}\n}\nsealed class Clock:',start)
(stage/'Probe.cs').write_text(source[:start]+(here/'Body.cs.txt').read_text()+source[end:])
assets={};characters=repo/'client/assets/characters';target=stage/'assets/characters';assert not target.exists();target.mkdir()
files=['manifest.json']
for name in ['npc_10019','npc_10036','npc_10037']:
 files += [name+'.gltf',name+'.bin']
 for image in json.loads((characters/(name+'.gltf')).read_text()).get('images',[]):files.append(image['uri'])
for name in sorted(set(files)):
 src=characters/name;dest=target/name;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dest);assert h(src)==h(dest);assets[str(dest)]=h(dest)
manifest={'base':subprocess.check_output(['git','rev-parse','HEAD'],cwd=repo,text=True).strip(),'scope':'NEW real TLS NPC source -> actual root Actor camera input -> guide, not login scene','sources':{p:h(Path(p)) for p in sorted(paths)},'references':plan['unique_references'],'assets':assets,'embedded':{n.attrib['Include']:h(Path(n.attrib['Include'])) for n in actor.iter('EmbeddedResource')},'preserved':json.loads((snap/'hashes.json').read_text())}
(stage/'npc-online-guide-manifest.json').write_text(json.dumps(manifest,indent=2)+'\n')
print('PREPARED',len(paths),'sources',sum((target/n).stat().st_size for n in set(files)),'asset bytes')
