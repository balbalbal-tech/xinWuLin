from pathlib import Path
import json,hashlib,xml.etree.ElementTree as E
repo=Path(__file__).resolve().parents[2];stage=repo.parent/'rebind-task-lifetime-native-stage-04';h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
project=E.parse(stage/'NativeTask.csproj');removed=[]
for group in project.getroot():
 for el in list(group):
  if el.tag=='Compile' and el.attrib['Include'].endswith(('/client/Business/All31/Registry.cs','/client/Business/All31/Contracts.cs')):
   p=Path(el.attrib['Include']);other=repo.parent/'cloud-build-validation-20261108/source/server-business/All31MonsterRegistry/src'/p.name;assert h(p)==h(other);removed.append({'duplicate':str(p),'host_source':str(other),'sha256':h(p)});group.remove(el)
assert len(removed)==2;project.write(stage/'NativeTask.csproj',encoding='unicode')
body=Path(__file__).with_name('Body.cs.txt');s=body.read_text().replace('var serverPose=selectedGame.Game.WorldSave.Position;','var serverPose=selectedGame.Game.WorldSave.Aggregate.Read().Position;');body.write_text(s)
program=(stage/'before-npc-online-guide-20261109/Probe.cs').read_text();start=program.index('service.Dispose();entered.Dispose();game.Dispose();');end=program.index('\n}\n}\nsealed class Clock:',start);program=program[:start]+s+program[end:]
program='using System.Reflection.Metadata;\nusing System.Reflection.PortableExecutable;\n'+program
(stage/'Probe.cs').write_text(program)
manifest=json.loads((stage/'npc-online-guide-manifest.json').read_text());manifest['sources']={n.attrib['Include']:h(Path(n.attrib['Include'])) for n in project.iter('Compile')};manifest['deduplicated_registry']=removed
host=repo.parent/'cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0'
manifest['registry_identity']={str(host/n):h(host/n) for n in ['All31MonsterRegistry.dll','All31MonsterRegistry.pdb']};(stage/'npc-online-guide-r2-manifest.json').write_text(json.dumps(manifest,indent=2)+'\n');print('PREPARED',len(manifest['sources']),'sources; real registry identity',manifest['registry_identity'])
