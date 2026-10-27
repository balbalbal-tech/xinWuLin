from pathlib import Path
import xml.etree.ElementTree as E,shutil,json,hashlib
R=Path(__file__).resolve().parents[2];T=Path(__file__).resolve().parents[1];BASE=R/'new-world-combat-client-20261026/build';H=R/'new-world-quest1203-host-20261026/overlay';C=T/'overlay';allPins={}
for kind,project in [('shared','Jianxia2.Shared.csproj'),('client','Client.csproj')]:
 src=BASE/kind;dst=T/'build'/kind;dst.mkdir(parents=True,exist_ok=True);tree=E.parse(src/project);root=tree.getroot();sources=[]
 for g in root.findall('ItemGroup'):
  for node in list(g):
   if node.tag=='Compile':
    old=Path(node.attrib['Include']);old=old if old.is_absolute() else src/old
    link=node.findtext('Link') or (node.attrib['Include'] if not Path(node.attrib['Include']).is_absolute() else old.name)
    if '..' in Path(link).parts:raise ValueError(link)
    key=('shared/' if kind=='shared' else 'client/')+link;use=C/key if(C/key).exists() else H/key if(H/key).exists() else old
    target=dst/link;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(use,target);node.set('Include',link)
    for child in list(node):node.remove(child)
    sources.append((link,use))
   elif node.tag=='EmbeddedResource':
    old=Path(node.attrib['Include']);old=old if old.is_absolute() else src/old
    if not Path(node.attrib['Include']).is_absolute():
     target=dst/node.attrib['Include'];target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(old,target)
 known={x[0] for x in sources};g=E.SubElement(root,'ItemGroup')
 for overlay in [H/('shared' if kind=='shared' else 'client'),C/('shared' if kind=='shared' else 'client'),R/'new-world-quest1203-ui-20261026/overlay'/('shared' if kind=='shared' else 'client')]:
  if not overlay.exists():continue
  for p in overlay.rglob('*.cs'):
   rel=p.relative_to(overlay).as_posix()
   if rel in known:continue
   known.add(rel);target=dst/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,target);E.SubElement(g,'Compile',Include=rel);sources.append((rel,p))
 for hint in root.findall('.//HintPath'):
  if hint.text and '/new-world-combat-client-20261026/build/shared/' in hint.text:hint.text=hint.text.replace('/new-world-combat-client-20261026/build/shared/','/new-world-quest1203-client-20261026/build/shared/')
 for node in root.findall('.//CompilerGeneratedFilesOutputPath'):node.text=str(T/'build'/f'{kind}-generated')
 for node in root.findall('.//WriteLinesToFile'):
  node.set('File',str(T/'build'/Path(node.attrib['File']).name))
 for node in root.findall('.//ProjectReference'):
  v=node.attrib['Include'];node.set('Include',str((src/v).resolve()) if not Path(v).is_absolute() else v)
 tree.write(dst/project,encoding='utf-8',xml_declaration=True)
 if kind=='client':shutil.copyfile(src/'project.godot',dst/'project.godot')
 allPins[kind]=[{'link':rel,'source':str(p),'sha256':hashlib.sha256((dst/rel).read_bytes()).hexdigest()} for rel,p in sources]
(T/'build/source-snapshot.json').write_text(json.dumps(allPins,indent=2)+'\n');shutil.copyfile(BASE/'NuGet.Config',T/'build/NuGet.Config');print({k:len(v) for k,v in allPins.items()})
