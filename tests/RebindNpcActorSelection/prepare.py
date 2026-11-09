from pathlib import Path
import os,re,json,hashlib,xml.etree.ElementTree as E
root=Path(__file__).resolve().parents[2]; here=Path(__file__).resolve().parent
texts={p:re.sub(r'//[^\n]*|/\*.*?\*/|"(?:\\.|[^"\\])*"',' ',p.read_text(),flags=re.S) for p in (root/'client').rglob('*.cs') if 'obj' not in p.parts and 'bin' not in p.parts}
defs={}
for p,s in texts.items():
 for m in re.finditer(r'\b(?:class|struct|enum|interface|record(?:\s+struct)?)\s+(\w+)',s):
  before=s[:m.start()]
  if before.count('{')==before.count('}'):defs.setdefault(m[1],set()).add(p)
selected=set((root/'client').rglob('ActorView*.cs'));assert len(selected)==47
for _ in range(20):
 words=set(re.findall(r'\b\w+\b','\n'.join(texts[p] for p in selected)))
 nxt=selected|set().union(*(defs.get(w,set()) for w in words))
 if nxt==selected:break
 selected=nxt
assert len(selected)<300 and not any(p.name=='Main.cs' for p in selected)
(here/'source-pins.json').write_text(json.dumps({str(p.relative_to(root)):hashlib.sha256(p.read_bytes()).hexdigest() for p in sorted(selected)},indent=2)+'\n')
project=E.Element('Project',Sdk='Godot.NET.Sdk/4.6.3');props=E.SubElement(project,'PropertyGroup')
for k,v in {'TargetFramework':'net8.0','EnableDynamicLoading':'true','ImplicitUsings':'enable','Nullable':'enable','EnableDefaultCompileItems':'false'}.items():E.SubElement(props,k).text=v
items=E.SubElement(project,'ItemGroup')
for p in sorted(selected):E.SubElement(items,'Compile',Include=str(p))
E.SubElement(items,'Compile',Include='Probe.cs')
E.SubElement(items,'Compile',Include='WindupProbe.cs')
E.SubElement(items,'Compile',Include='NpcPickProbe.cs')
E.SubElement(items,'Compile',Include=os.environ.get('NPC_SELECTION_SOURCE','/workspace/scratch/82170c2f696a/npc-journal-selection-20261108/client/Business/NewRebindNpcActorSelection.cs'))
for p in [os.environ.get('ACTOR_SHARED_PATH','../../shared/bin/Release/net8.0/Jianxia2.Shared.dll'),'/workspace/scratch/82170c2f696a/map-coordinate-native-thin-stage-r2-20261109/assemblies/MobileWorldProtocol.dll','/workspace/scratch/82170c2f696a/map-coordinate-native-thin-stage-r2-20261109/assemblies/MobileAttributeProtocol.dll']:
 ref=E.SubElement(items,'Reference',Include=Path(p).stem);E.SubElement(ref,'HintPath').text=p;E.SubElement(ref,'Private').text='false'
for e in E.parse(root/'client/Jianxia2.Client.csproj').iter('EmbeddedResource'):
 E.SubElement(items,'EmbeddedResource',Include=str((root/'client'/e.attrib['Include']).resolve()),LogicalName=e.attrib['LogicalName'])
E.indent(project);E.ElementTree(project).write(here/'ActorViewThinBaseline.csproj',encoding='unicode')
print('STATIC CANDIDATE',len(selected),'sources; 47 Actor partials; zero Client DLL reference. Compiler closure not yet proven.')
