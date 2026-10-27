from pathlib import Path
import xml.etree.ElementTree as E,shutil,json,hashlib
T=Path(__file__).resolve().parents[1];R=T.parent;src=R/'new-world-quest1203-client-20261026/build/client';dst=T/'compile/client';dst.mkdir(parents=True,exist_ok=True);tree=E.parse(src/'Client.csproj');root=tree.getroot();pins=[]
for node in root.findall('.//Compile')+root.findall('.//EmbeddedResource'):
 old=Path(node.attrib['Include']);old=old if old.is_absolute() else src/old
 rel=node.findtext('Link') or node.attrib['Include'];rel=old.name if Path(rel).is_absolute() else rel
 target=dst/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(old,target);node.set('Include',rel)
 pins.append({'path':rel,'sha256':hashlib.sha256(target.read_bytes()).hexdigest()})
g=E.SubElement(root,'ItemGroup')
for p in (T/'overlay/client').rglob('*.cs'):
 rel=p.relative_to(T/'overlay/client');q=dst/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q);E.SubElement(g,'Compile',Include=str(rel))
for node in root.findall('.//CompilerGeneratedFilesOutputPath'):node.text=str(T/'compile/generated')
for node in root.findall('.//WriteLinesToFile'):node.set('File',str(T/'compile'/Path(node.attrib['File']).name))
for node in root.findall('.//ProjectReference'):
 p=Path(node.attrib['Include']);node.set('Include',str((src/p).resolve()) if not p.is_absolute() else str(p))
tree.write(dst/'Client.csproj',encoding='utf-8',xml_declaration=True);shutil.copyfile(src/'project.godot',dst/'project.godot');shutil.copyfile(src.parent/'NuGet.Config',T/'compile/NuGet.Config');(T/'compile/baseline-pins.json').write_text(json.dumps(pins,indent=2)+'\n')
