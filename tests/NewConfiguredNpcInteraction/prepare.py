from pathlib import Path
import xml.etree.ElementTree as E,json,hashlib,shutil,os
here=Path(__file__).resolve().parent; overlay=here.parents[1];task=overlay.parent;root=task.parent;baseline=root/'experimental-road170-profile-integration-20261026';build=task/'build';build.mkdir(exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
proof={}
for part,project,over in [('shared','Jianxia2.Shared.csproj','shared'),('server','Jianxia2.BusinessHost.csproj','server-business/Online'),('client','Client.csproj','client')]:
 srcproj=baseline/'build'/part/project;tree=E.parse(srcproj);r=tree.getroot();target=build/part;target.mkdir(exist_ok=True)
 inputs={}
 for g in r.findall('ItemGroup'):
  for item in list(g):
   if item.tag=='Compile':
    src=(srcproj.parent/item.attrib['Include']).resolve();rel=item.attrib.get('Link') or item.findtext('Link') or item.attrib['Include'];inputs[rel]=src;g.remove(item)
 for p in (overlay/over).rglob('*.cs'):inputs[p.relative_to(overlay/over).as_posix()]=p
 for e in r.iter('HintPath'):
  if e.text.endswith('Jianxia2.Shared.dll'):e.text=str(build/'shared/bin/Release/net8.0/Jianxia2.Shared.dll')
 for e in r.iter('CompilerGeneratedFilesOutputPath'):e.text=str(build/'client-generated')
 for e in r.iter('WriteLinesToFile'):
  if 'File' in e.attrib:e.set('File',str(build/Path(e.attrib['File']).name))
 for e in r.iter('EmbeddedResource'):
  old=(srcproj.parent/e.attrib['Include']).resolve()
  if part=='client':
   new=target/'resources'/old.name;new.parent.mkdir(exist_ok=True);shutil.copyfile(old,new);e.set('Include',str(new.relative_to(target)))
  else:e.set('Include',str(old))
 g=E.SubElement(r,'ItemGroup');rows=[]
 for rel,src in sorted(inputs.items()):
  if part=='client':
   dst=target/rel;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst);E.SubElement(g,'Compile',Include=rel)
  else:dst=src;E.SubElement(g,'Compile',Include=str(src),Link=rel)
  rows.append({'source':str(src),'compilePath':str(dst),'link':rel,'sha256':sha(src),'physicalSha256':sha(dst)})
 E.indent(r);tree.write(target/project,encoding='utf-8',xml_declaration=True);proof[part]=rows
(task/'source-inputs.json').write_text(json.dumps(proof,indent=2)+'\n')
(build/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
# All future runtime asset directories must be real; only regular files are hardlinked.
# Do not ever mutate a linked asset: overlay replacements must unlink then copy.
for name in ['project.godot','BusinessMain.tscn','BusinessMain.cs.uid']:
 src=baseline/'build/client'/name
 if src.is_file():shutil.copyfile(src,build/'client'/name)
print(json.dumps({k:len(v) for k,v in proof.items()}))
