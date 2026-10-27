from pathlib import Path
import xml.etree.ElementTree as E,shutil,json,hashlib
T=Path(__file__).resolve().parents[1];R=T.parent;src=R/'new-world-all31-integrated-host-20261026/build/client';dst=T/'build/client';dst.mkdir(parents=True,exist_ok=True);tree=E.parse(src/'Client.csproj');root=tree.getroot();pins=[];known=set()
for node in root.findall('.//Compile')+root.findall('.//EmbeddedResource'):
 old=Path(node.attrib['Include']);old=old if old.is_absolute() else src/old;rel=node.findtext('Link') or node.attrib['Include'];rel=old.name if Path(rel).is_absolute() else rel
 use=T/'overlay/client'/rel if(T/'overlay/client'/rel).exists() else old;target=dst/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(use,target);node.set('Include',rel);known.add(rel)
 pins.append({'path':rel,'source':str(use),'sha256':hashlib.sha256(target.read_bytes()).hexdigest()})
g=E.SubElement(root,'ItemGroup')
for p in (T/'overlay/client').rglob('*.cs'):
 rel=p.relative_to(T/'overlay/client').as_posix()
 if rel in known:continue
 q=dst/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q);E.SubElement(g,'Compile',Include=rel);pins.append({'path':rel,'source':str(p),'sha256':hashlib.sha256(q.read_bytes()).hexdigest()})
for node in root.findall('.//HintPath'):
 if node.text and not Path(node.text).is_absolute():
  ref=(src/node.text).resolve();local=T/'build/references'/ref.name;local.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ref,local);node.text=str(local)
 if 'Jianxia2.Shared.dll' in (node.text or ''):node.text=str(R/'new-world-all31-combat-host-20261026/build/shared/bin/Release/net8.0/Jianxia2.Shared.dll')
for node in root.findall('.//CompilerGeneratedFilesOutputPath'):node.text=str(T/'build/generated')
for node in root.findall('.//WriteLinesToFile'):node.set('File',str(T/'build'/Path(node.attrib['File']).name))
for node in root.findall('.//ProjectReference'):
 p=Path(node.attrib['Include']);node.set('Include',str((src/p).resolve()) if not p.is_absolute() else str(p))
tree.write(dst/'Client.csproj',encoding='utf-8',xml_declaration=True);shutil.copyfile(src/'project.godot',dst/'project.godot');shutil.copyfile(R/'new-world-combat-source-motion-20261026/compile/NuGet.Config',T/'build/NuGet.Config');(T/'build/source-pins.json').write_text(json.dumps(pins,indent=2)+'\n');print('physical compiled C# sources',len(pins))
